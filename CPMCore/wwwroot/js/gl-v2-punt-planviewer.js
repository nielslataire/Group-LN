// gl-v2 — planweergave voor Punten (design-handoff 40b/40c/40k): een PDF-plan (pdf.js) met pins in statuskleur.
// Gebruik:  var v = PuntPlanViewer.create(containerEl, { onPlace(page, x, y), onPick(pin), onPage(page, total) });
//           v.load(url, page) · v.setPins([{id, page, x, y, status, label, selected, movable}]) · v.setMarker({page, x, y} | null) · v.refresh()
// Gebaren: slepen = scrollen (native), twee vingers = pinch-zoom (met touch-events: pointer-events breekt Safari af zodra het zelf wil scrollen), pin lang indrukken en slepen = verplaatsen (opts.onMove(pin, page, x, y) -> Promise<{ok}> | undefined).
// Opties voor een schermvullende weergave (pagina "Op plan"): bar:false (eigen knoppen via zoomBy/fit/goto + onZoom), wheelZoom (scrollwiel = zoomen),
// mousePan (slepen met de muis = verschuiven), mouseDrag (pin met de muis meteen slepen, zonder lang indrukken), onMarkerMove(page, x, y) (de nieuwe pin
// van setMarker is dan versleepbaar, met vergrootglas op een aanraakscherm), instantDrag (verplaatsbare pins meteen slepen, ook met de vinger), onView() (na zoomen, schuiven of hertekenen; markerRect() geeft de plaats). Padding op .gl-v2-pv-scroll telt niet mee
// voor "100% = het hele plan past", zodat zwevende knoppen het plan niet bedekken.
// Canvas-resolutie is begrensd (MAX_SIDE / MAX_PIXELS) zodat zware plannen (A0) iPhone en iPad niet laten crashen. Is het plan daardoor
// onscherp (sterk ingezoomd), dan tekent een tweede canvas enkel het zichtbare stuk op de echte schermresolutie ("detail"), zodat je ver kunt inzoomen.
// x en y zijn genormaliseerd (0..1) ten opzichte van de pagina, dus onafhankelijk van zoom of schermgrootte.
(function () {
    "use strict";
    var WORKER = "/lib/vendor/pdfjs-3.11.174/pdf.worker.min.js";
    var MAX_SIDE = 4096, MAX_PIXELS = 12e6;       // grens op de canvas-afmeting in echte pixels (iOS: ~16,7 M pixels per canvas)
    var MIN_ZOOM = 0.5, MAX_ZOOM = 12, LONG_PRESS_MS = 420, MOVE_TOLERANCE = 8;

    // Echte canvas-pixels per CSS-pixel: schermdichtheid, maar nooit voorbij de grens.
    function outScaleFor(cw, ch) {
        var dpr = Math.min(window.devicePixelRatio || 1, 3);
        return Math.max(0.05, Math.min(dpr, MAX_SIDE / Math.max(cw, ch, 1), Math.sqrt(MAX_PIXELS / Math.max(cw * ch, 1))));
    }

    var LOUPE = 132, LOUPE_ZOOM = 2.2;

    function el(tag, cls, html) { var e = document.createElement(tag); if (cls) e.className = cls; if (html) e.innerHTML = html; return e; }

    function create(host, opts) {
        opts = opts || {};
        var lib = window.pdfjsLib || window["pdfjs-dist/build/pdf"];
        host.innerHTML = "";
        host.classList.add("gl-v2-pv");

        var bar = el("div", "gl-v2-pv-bar");
        var prev = el("button", "gl-v2-pv-btn", '<i class="ph ph-caret-left" aria-hidden="true"></i>'); prev.type = "button"; prev.setAttribute("aria-label", "Vorige pagina");
        var pageLbl = el("span", "gl-v2-pv-page", "—");
        var next = el("button", "gl-v2-pv-btn", '<i class="ph ph-caret-right" aria-hidden="true"></i>'); next.type = "button"; next.setAttribute("aria-label", "Volgende pagina");
        var spacer = el("span", "gl-v2-pv-spacer");
        var zout = el("button", "gl-v2-pv-btn", '<i class="ph ph-minus" aria-hidden="true"></i>'); zout.type = "button"; zout.setAttribute("aria-label", "Uitzoomen");
        var zLbl = el("span", "gl-v2-pv-zoom", "100%");
        var zin = el("button", "gl-v2-pv-btn", '<i class="ph ph-plus" aria-hidden="true"></i>'); zin.type = "button"; zin.setAttribute("aria-label", "Inzoomen");
        [prev, pageLbl, next, spacer, zout, zLbl, zin].forEach(function (n) { bar.appendChild(n); });

        var scroll = el("div", "gl-v2-pv-scroll");
        var stage = el("div", "gl-v2-pv-stage");
        var canvas = el("canvas", "gl-v2-pv-canvas");
        var detail = el("canvas", "gl-v2-pv-detail");
        detail.style.display = "none";
        var layer = el("div", "gl-v2-pv-pins");
        var msg = el("div", "gl-v2-pv-msg", "Kies een plan.");
        stage.appendChild(canvas); stage.appendChild(detail); stage.appendChild(layer); scroll.appendChild(stage); scroll.appendChild(msg);
        if (opts.bar !== false) host.appendChild(bar);
        host.appendChild(scroll);

        // beschikbare ruimte voor het plan (zonder de padding van het scrollvlak)
        function room() {
            var cs = window.getComputedStyle(scroll);
            var px = (parseFloat(cs.paddingLeft) || 0) + (parseFloat(cs.paddingRight) || 0), py = (parseFloat(cs.paddingTop) || 0) + (parseFloat(cs.paddingBottom) || 0);
            return { w: (scroll.clientWidth || host.clientWidth || 600) - px, h: scroll.clientHeight ? scroll.clientHeight - py : 0 };
        }

        var pdf = null, isImage = false, imgEl = null, page = 1, zoom = 1, pins = [], marker = null, renderToken = 0;
        var cur = null;            // wat het basiscanvas nu toont: { pg, scale, cw, ch, os } (cw/ch in CSS-pixels)
        var reg = null, detailTask = null, detailToken = 0, detailTimer = null;   // reg = het stuk (CSS-pixels van de pagina) dat het detailcanvas scherp toont

        function hideDetail() {
            detailToken++;
            if (detailTask) { try { detailTask.cancel(); } catch (e) { } detailTask = null; }
            reg = null; detail.style.display = "none";
        }

        // enkel het zichtbare deel (met wat marge) op echte schermresolutie; alleen nodig als het basiscanvas onscherp is
        function renderDetail() {
            if (!cur) return;
            var dpr = Math.min(window.devicePixelRatio || 1, 3);
            if (cur.os >= dpr * 0.95) { hideDetail(); return; }
            var box = scroll.getBoundingClientRect(), r = stage.getBoundingClientRect();
            var vx = Math.max(0, box.left - r.left), vy = Math.max(0, box.top - r.top);
            var vr = Math.min(cur.cw, box.right - r.left), vb = Math.min(cur.ch, box.bottom - r.top);
            if (vr <= vx || vb <= vy) return;
            if (reg && vx >= reg.x && vy >= reg.y && vr <= reg.x + reg.w && vb <= reg.y + reg.h) return;   // dit stuk is al scherp
            var padX = (vr - vx) * 0.25, padY = (vb - vy) * 0.25;
            var x0 = Math.max(0, vx - padX), y0 = Math.max(0, vy - padY), x1 = Math.min(cur.cw, vr + padX), y1 = Math.min(cur.ch, vb + padY);
            var w = x1 - x0, h = y1 - y0;
            var d = Math.min(dpr, MAX_SIDE / Math.max(w, h), Math.sqrt(MAX_PIXELS / Math.max(w * h, 1)));
            var pw = Math.max(1, Math.floor(w * d)), ph = Math.max(1, Math.floor(h * d));
            var token = ++detailToken;
            if (detailTask) { try { detailTask.cancel(); } catch (e) { } detailTask = null; }
            var off = document.createElement("canvas"); off.width = pw; off.height = ph;
            var g = off.getContext("2d");
            function done() {
                if (token !== detailToken) return;
                detailTask = null;
                detail.width = pw; detail.height = ph;
                detail.getContext("2d").drawImage(off, 0, 0);
                detail.style.left = x0 + "px"; detail.style.top = y0 + "px"; detail.style.width = w + "px"; detail.style.height = h + "px";
                detail.style.display = "block"; reg = { x: x0, y: y0, w: w, h: h };
            }
            if (cur.pg) {
                g.fillStyle = "#fff"; g.fillRect(0, 0, pw, ph);
                detailTask = cur.pg.render({ canvasContext: g, viewport: cur.pg.getViewport({ scale: cur.scale * d }), transform: [1, 0, 0, 1, -x0 * d, -y0 * d] });
                detailTask.promise.then(done, function () { });
            } else if (imgEl) {
                var nw = imgEl.naturalWidth, nh = imgEl.naturalHeight;
                g.drawImage(imgEl, x0 / cur.cw * nw, y0 / cur.ch * nh, w / cur.cw * nw, h / cur.ch * nh, 0, 0, pw, ph);
                done();
            }
        }
        function scheduleDetail() { clearTimeout(detailTimer); detailTimer = setTimeout(renderDetail, 120); }

        function status(t) { msg.textContent = t; msg.hidden = !t; stage.style.visibility = t ? "hidden" : "visible"; }

        var lastGesture = 0;   // tijdstip van de laatste pinch/sleep: dat is geen tik om te plaatsen of te kiezen
        var cancels = [];      // lopende sleepacties van pins; een pinch breekt ze af

        function pointOnStage(clientX, clientY) {
            var r = stage.getBoundingClientRect();
            return { x: Math.max(0, Math.min(1, (clientX - r.left) / r.width)), y: Math.max(0, Math.min(1, (clientY - r.top) / r.height)) };
        }

        // vergrootglas boven de vinger: het stuk plan rond de punt van de pin, met een kruisje op de exacte plaats
        var loupe = null;
        function showLoupe(q, cx, cy) {
            if (!loupe) {
                loupe = el("canvas", "gl-v2-pv-loupe"); loupe.width = LOUPE * 2; loupe.height = LOUPE * 2;
                document.body.appendChild(loupe);
            }
            var g = loupe.getContext("2d");
            g.fillStyle = "#fff"; g.fillRect(0, 0, loupe.width, loupe.height);
            var px = cur ? q.x * cur.cw : 0, py = cur ? q.y * cur.ch : 0;
            if (cur && reg && px >= reg.x && px <= reg.x + reg.w && py >= reg.y && py <= reg.y + reg.h) {
                var dr = detail.width / reg.w, ds = (LOUPE / LOUPE_ZOOM) * dr;   // het scherpe detailstuk
                g.drawImage(detail, (px - reg.x) * dr - ds / 2, (py - reg.y) * dr - ds / 2, ds, ds, 0, 0, loupe.width, loupe.height);
            } else {
                var shown = parseFloat(canvas.style.width) || 1, ratio = canvas.width / shown, src = (LOUPE / LOUPE_ZOOM) * ratio;
                g.drawImage(canvas, q.x * canvas.width - src / 2, q.y * canvas.height - src / 2, src, src, 0, 0, loupe.width, loupe.height);
            }
            g.strokeStyle = "#00532D"; g.lineWidth = 3; g.beginPath();
            g.moveTo(LOUPE - 18, LOUPE); g.lineTo(LOUPE + 18, LOUPE); g.moveTo(LOUPE, LOUPE - 18); g.lineTo(LOUPE, LOUPE + 18); g.stroke();
            var top = cy - LOUPE - 90, left = cx - LOUPE / 2;
            if (top < 8) { top = cy - LOUPE / 2; left = cx > window.innerWidth / 2 ? cx - LOUPE - 70 : cx + 70; }
            loupe.style.left = Math.max(8, Math.min(window.innerWidth - LOUPE - 8, left)) + "px";
            loupe.style.top = Math.max(8, top) + "px";
        }
        function hideLoupe() { if (loupe) { loupe.remove(); loupe = null; } }

        // isMarker: de nieuwe pin, meteen versleepbaar (geen lang indrukken)
        function attachDrag(b, p, isMarker) {
            var timer = null, sx = 0, sy = 0, dragging = false, shifted = false, pid = null, offX = 0, offY = 0, mouse = false;
            var instant = isMarker || !!opts.instantDrag;
            function cancelTimer() { if (timer) { clearTimeout(timer); timer = null; } }
            // de pin houdt tijdens het slepen dezelfde afstand tot de vinger als bij het vastpakken: hij verspringt nooit
            function target(e) { return pointOnStage(e.clientX - offX, e.clientY - offY); }
            function startDrag() {
                cancelTimer(); dragging = true; shifted = false; lastGesture = Date.now();
                b.classList.add("is-dragging");
                try { b.setPointerCapture(pid); } catch (e) { }
            }
            b.addEventListener("contextmenu", function (e) { e.preventDefault(); });
            b.addEventListener("pointerdown", function (e) {
                if (e.button > 0) return;
                sx = e.clientX; sy = e.clientY; pid = e.pointerId;
                var r = stage.getBoundingClientRect();
                offX = e.clientX - (r.left + p.x * r.width); offY = e.clientY - (r.top + p.y * r.height);
                mouse = instant || (!!opts.mouseDrag && e.pointerType === "mouse");
                cancelTimer();
                if (mouse) { try { b.setPointerCapture(pid); } catch (x) { } return; }   // muis: slepen begint zodra je beweegt
                timer = setTimeout(function () {
                    if (navigator.vibrate) { try { navigator.vibrate(15); } catch (x) { } }
                    startDrag();
                }, LONG_PRESS_MS);
                cancels.push(abort);
            });
            b.addEventListener("pointermove", function (e) {
                if (e.pointerId !== pid) return;
                var moved = Math.abs(e.clientX - sx) > MOVE_TOLERANCE || Math.abs(e.clientY - sy) > MOVE_TOLERANCE;
                if (!dragging) {
                    if (mouse && moved && (instant || (e.buttons & 1))) startDrag();
                    else { if (moved) cancelTimer(); return; }
                }
                e.preventDefault();
                if (!shifted && !moved) return;
                shifted = true;
                var q = target(e); b.style.left = (q.x * 100) + "%"; b.style.top = (q.y * 100) + "%";
                if (e.pointerType === "touch") showLoupe(q, e.clientX, e.clientY);
                if (isMarker && opts.onView) opts.onView();
            });
            // een tweede vinger (zoomen) breekt het vastpakken af: de pin gaat terug
            function abort() {
                cancelTimer(); hideLoupe();
                if (!dragging) return;
                dragging = false; b.classList.remove("is-dragging");
                b.style.left = (p.x * 100) + "%"; b.style.top = (p.y * 100) + "%";
            }
            function end(e, commit) {
                if (e.pointerId !== pid) return;
                cancelTimer();
                hideLoupe();
                if (!dragging) return;
                dragging = false; lastGesture = Date.now(); b.classList.remove("is-dragging");
                try { b.releasePointerCapture(pid); } catch (x) { }
                var q = target(e), oldX = p.x, oldY = p.y;
                function revert() { b.style.left = (oldX * 100) + "%"; b.style.top = (oldY * 100) + "%"; }
                if (!commit || !shifted) { revert(); return; }
                p.x = +q.x.toFixed(5); p.y = +q.y.toFixed(5);
                if (isMarker) { opts.onMarkerMove(p.page || page, p.x, p.y); if (opts.onView) opts.onView(); return; }
                var res = opts.onMove ? opts.onMove(p, page, p.x, p.y) : null;
                if (res && typeof res.then === "function") {
                    b.classList.add("is-saving");
                    res.then(function (r) { if (r && r.ok === false) { p.x = oldX; p.y = oldY; revert(); } }, function () { p.x = oldX; p.y = oldY; revert(); })
                       .then(function () { b.classList.remove("is-saving"); });
                }
            }
            b.addEventListener("pointerup", function (e) { end(e, true); });
            b.addEventListener("pointercancel", function (e) { end(e, false); });
        }

        function drawPins() {
            layer.innerHTML = "";
            pins.filter(function (p) { return (p.page || 1) === page; }).forEach(function (p) {
                var b = el("button", "gl-v2-pv-pin" + (p.selected ? " is-selected" : "") + (opts.onMove && p.movable ? " is-movable" : ""));
                if (p.cls) b.classList.add(p.cls);
                if (p.text) { var t = el("span", "gl-v2-pv-pin-nr"); t.textContent = p.text; b.appendChild(t); }
                b.type = "button"; b.dataset.status = p.status; b.dataset.id = p.id; b.style.left = (p.x * 100) + "%"; b.style.top = (p.y * 100) + "%";
                b.title = p.label || ""; b.setAttribute("aria-label", p.label || "Punt");
                b.addEventListener("click", function (e) { e.stopPropagation(); if (Date.now() - lastGesture < 350) return; if (opts.onPick) opts.onPick(p); });
                if (opts.onMove && p.movable) attachDrag(b, p);
                layer.appendChild(b);
            });
            if (marker && (marker.page || 1) === page) {
                var drag = !!opts.onMarkerMove;
                var m = el(drag ? "button" : "span", "gl-v2-pv-marker" + (drag ? " is-draggable" : ""));
                m.style.left = (marker.x * 100) + "%"; m.style.top = (marker.y * 100) + "%"; layer.appendChild(m);
                if (drag) {
                    m.type = "button"; m.setAttribute("aria-label", "Nieuwe pin, sleep om te verschuiven");
                    m.addEventListener("click", function (e) { e.stopPropagation(); });
                    attachDrag(m, marker, true);
                }
            }
            if (opts.onView) opts.onView();
        }

        function updateBar() {
            var total = isImage ? 1 : (pdf ? pdf.numPages : 0);
            pageLbl.textContent = total ? "Pagina " + page + " van " + total : "—";
            prev.disabled = page <= 1; next.disabled = (!pdf && !isImage) || page >= total;
            zLbl.textContent = Math.round(zoom * 100) + "%";
            zout.disabled = zoom <= MIN_ZOOM; zin.disabled = zoom >= MAX_ZOOM;
            if (opts.onZoom) opts.onZoom(zoom);
        }

        function renderImage(onSized) {
            var space = room(), w = space.w, h = space.h;
            var fit = h > 40 ? Math.min((w - 2) / imgEl.naturalWidth, (h - 2) / imgEl.naturalHeight) : (w - 2) / imgEl.naturalWidth;   // op 100% past het hele plan in het kader
            var scale = fit * zoom, cw = imgEl.naturalWidth * scale, ch = imgEl.naturalHeight * scale, os = outScaleFor(cw, ch);
            canvas.width = Math.floor(cw * os); canvas.height = Math.floor(ch * os);
            canvas.style.width = cw + "px"; canvas.style.height = ch + "px"; stage.style.width = cw + "px"; stage.style.height = ch + "px";
            var ctx = canvas.getContext("2d"); ctx.setTransform(1, 0, 0, 1, 0, 0); ctx.drawImage(imgEl, 0, 0, canvas.width, canvas.height);
            cur = { pg: null, scale: scale, cw: cw, ch: ch, os: os };
            hideDetail();
            if (onSized) onSized();
            status(""); drawPins(); updateBar(); renderDetail();
            return Promise.resolve();
        }

        function render(onSized) {
            if (isImage && imgEl) return renderImage(onSized);
            if (!pdf) return Promise.resolve();
            var token = ++renderToken;
            hideDetail();
            updateBar();
            return pdf.getPage(page).then(function (pg) {
                if (token !== renderToken) return;
                var space = room(), w = space.w, h = space.h;
                var base = pg.getViewport({ scale: 1 });
                var fit = h > 40 ? Math.min((w - 2) / base.width, (h - 2) / base.height) : (w - 2) / base.width;   // op 100% past het hele plan in het kader
                var scale = fit * zoom;
                var css = pg.getViewport({ scale: scale });
                var os = outScaleFor(css.width, css.height);
                var vp = pg.getViewport({ scale: scale * os });
                canvas.width = Math.floor(vp.width); canvas.height = Math.floor(vp.height);
                canvas.style.width = css.width + "px"; canvas.style.height = css.height + "px";
                stage.style.width = css.width + "px"; stage.style.height = css.height + "px";
                cur = { pg: pg, scale: scale, cw: css.width, ch: css.height, os: os };
                if (onSized) onSized();
                var ctx = canvas.getContext("2d");
                ctx.setTransform(1, 0, 0, 1, 0, 0);
                return pg.render({ canvasContext: ctx, viewport: vp }).promise.then(function () { if (token === renderToken) { status(""); drawPins(); renderDetail(); } });
            }).catch(function () { status("Het plan kon niet getoond worden."); });
        }

        function setPage(n) {
            if (!pdf) return;
            page = Math.max(1, Math.min(pdf.numPages, n));
            render();
            if (opts.onPage) opts.onPage(page, pdf.numPages);
        }

        // zoomen rond een punt op het scherm (zonder punt: het midden van het kader); dat punt blijft op zijn plaats
        function zoomTo(z, cx, cy) {
            z = Math.max(MIN_ZOOM, Math.min(MAX_ZOOM, +z.toFixed(3)));
            if ((!pdf && !isImage) || Math.abs(z - zoom) < 0.005) return;
            var box = scroll.getBoundingClientRect(), r = stage.getBoundingClientRect();
            if (cx == null) { cx = box.left + box.width / 2; cy = box.top + box.height / 2; }
            var fx = (cx - r.left) / r.width, fy = (cy - r.top) / r.height;
            zoom = z;
            render().then(function () {
                var n = stage.getBoundingClientRect();
                scroll.scrollLeft += (n.left + fx * n.width) - cx;
                scroll.scrollTop += (n.top + fy * n.height) - cy;
            });
        }

        prev.addEventListener("click", function () { setPage(page - 1); });
        next.addEventListener("click", function () { setPage(page + 1); });
        // stap = 25% van de huidige zoom (minstens 25 procentpunten), zodat je ook bij 1000% vlot door de zoom gaat
        zin.addEventListener("click", function () { zoomTo(zoom + Math.max(0.25, zoom * 0.25)); });
        zout.addEventListener("click", function () { zoomTo(zoom - Math.max(0.25, zoom * 0.2)); });

        if (opts.wheelZoom) {
            var wheelFactor = 1, wheelTimer = null;
            scroll.addEventListener("wheel", function (e) {
                if (!pdf && !isImage) return;
                e.preventDefault();
                wheelFactor *= e.deltaY < 0 ? 1.12 : 1 / 1.12;
                var cx = e.clientX, cy = e.clientY;
                clearTimeout(wheelTimer);
                wheelTimer = setTimeout(function () { var f = wheelFactor; wheelFactor = 1; zoomTo(zoom * f, cx, cy); }, 60);
            }, { passive: false });
        }

        if (opts.mousePan) {
            var pan = null;
            scroll.addEventListener("pointerdown", function (e) {
                if (e.pointerType !== "mouse" || e.button !== 0 || e.target.closest(".gl-v2-pv-pin")) return;
                pan = { x: e.clientX, y: e.clientY, l: scroll.scrollLeft, t: scroll.scrollTop, moved: false };
            });
            window.addEventListener("pointermove", function (e) {
                if (!pan || e.pointerType !== "mouse") return;
                var dx = e.clientX - pan.x, dy = e.clientY - pan.y;
                if (!pan.moved && Math.abs(dx) < MOVE_TOLERANCE && Math.abs(dy) < MOVE_TOLERANCE) return;
                pan.moved = true; scroll.classList.add("is-panning");
                scroll.scrollLeft = pan.l - dx; scroll.scrollTop = pan.t - dy;
            });
            window.addEventListener("pointerup", function () {
                if (pan && pan.moved) lastGesture = Date.now();   // na het verschuiven geen nieuw punt plaatsen
                pan = null; scroll.classList.remove("is-panning");
            });
        }

        // ── pinch-zoom met twee vingers: tijdens het gebaar schaalt en verschuift CSS het bestaande beeld, bij loslaten volgt één scherpe herrender ──
        var pinch = null;
        function two(e) {
            var a = e.touches[0], b = e.touches[1];
            return { d: Math.hypot(a.clientX - b.clientX, a.clientY - b.clientY) || 1, cx: (a.clientX + b.clientX) / 2, cy: (a.clientY + b.clientY) / 2 };
        }
        function resetPreview() { stage.style.transform = ""; stage.style.transformOrigin = ""; }
        scroll.addEventListener("touchstart", function (e) {
            if (e.touches.length !== 2 || (!pdf && !isImage)) return;
            e.preventDefault();
            cancels.splice(0).forEach(function (f) { f(); });
            resetPreview();
            var t = two(e), r = stage.getBoundingClientRect();
            pinch = { d0: t.d, zoom0: zoom, ratio: 1, cx0: t.cx, cy0: t.cy, cx: t.cx, cy: t.cy, fx: (t.cx - r.left) / r.width, fy: (t.cy - r.top) / r.height };
            stage.style.transformOrigin = (pinch.fx * 100) + "% " + (pinch.fy * 100) + "%";
            lastGesture = Date.now();
        }, { passive: false });
        scroll.addEventListener("touchmove", function (e) {
            if (!pinch || e.touches.length < 2) return;
            e.preventDefault();
            var t = two(e);
            pinch.ratio = Math.max(MIN_ZOOM / pinch.zoom0, Math.min(MAX_ZOOM / pinch.zoom0, t.d / pinch.d0));
            pinch.cx = t.cx; pinch.cy = t.cy;
            stage.style.transform = "translate(" + (t.cx - pinch.cx0) + "px, " + (t.cy - pinch.cy0) + "px) scale(" + pinch.ratio + ")";
            lastGesture = Date.now();
        }, { passive: false });
        function endPinch(e) {
            if (!e.touches.length) cancels.length = 0;
            if (!pinch || e.touches.length >= 2) return;
            var pc = pinch; pinch = null; lastGesture = Date.now();
            zoom = Math.max(MIN_ZOOM, Math.min(MAX_ZOOM, +(pc.zoom0 * pc.ratio).toFixed(3)));
            render(function () {   // het punt onder de vingers blijft onder de vingers
                resetPreview();
                var r = stage.getBoundingClientRect();
                scroll.scrollLeft += (r.left + pc.fx * r.width) - pc.cx;
                scroll.scrollTop += (r.top + pc.fy * r.height) - pc.cy;
            });
        }
        scroll.addEventListener("touchend", endPinch);
        scroll.addEventListener("touchcancel", endPinch);
        // Safari op iOS: niet de hele pagina meezoomen
        scroll.addEventListener("gesturestart", function (e) { e.preventDefault(); });
        scroll.addEventListener("gesturechange", function (e) { e.preventDefault(); });

        // een aanraking die op een pin begint, zet nooit een nieuw punt (ook niet als de pin intussen onder de vinger weg is)
        var downOnPin = false;
        scroll.addEventListener("pointerdown", function (e) { downOnPin = !!e.target.closest(".gl-v2-pv-pin, .gl-v2-pv-marker"); }, true);

        stage.addEventListener("click", function (e) {
            if (!opts.onPlace || (!pdf && !isImage)) return;
            if (downOnPin) { downOnPin = false; return; }
            if (Date.now() - lastGesture < 350) return;   // net gepinched of versleept: geen tik
            var r = stage.getBoundingClientRect();
            var x = (e.clientX - r.left) / r.width, y = (e.clientY - r.top) / r.height;
            if (x < 0 || x > 1 || y < 0 || y > 1) return;
            opts.onPlace(page, +x.toFixed(5), +y.toFixed(5));
        });

        scroll.addEventListener("scroll", function () { if (opts.onView) opts.onView(); scheduleDetail(); }, { passive: true });

        var resizeTimer = null;
        window.addEventListener("resize", function () { clearTimeout(resizeTimer); resizeTimer = setTimeout(function () { if (host.offsetParent) render(); }, 150); });

        updateBar();
        return {
            load: function (url, startPage, kind) {
                pdf = null; isImage = false; imgEl = null; marker = marker; zoom = 1; layer.innerHTML = ""; cur = null; hideDetail();
                if (!url) { status("Kies een plan."); updateBar(); return Promise.resolve(); }
                if (kind === "image") {
                    status("Plan laden…");
                    return new Promise(function (resolve) {
                        var im = new Image();
                        im.onload = function () { imgEl = im; isImage = true; page = 1; render(); if (opts.onPage) opts.onPage(1, 1); resolve(); };
                        im.onerror = function () { status("Het plan kon niet geladen worden."); resolve(); };
                        im.src = url;
                    });
                }
                if (!lib) { status("De plan-weergave (pdf.js) kon niet geladen worden."); return Promise.resolve(); }
                lib.GlobalWorkerOptions.workerSrc = WORKER;
                status("Plan laden…");
                return lib.getDocument({ url: url, withCredentials: true }).promise.then(function (doc) {
                    pdf = doc; page = Math.max(1, Math.min(doc.numPages, startPage || 1));
                    render();
                    if (opts.onPage) opts.onPage(page, doc.numPages);
                }).catch(function () { status("Het plan kon niet geladen worden."); });
            },
            setPins: function (list) { pins = list || []; drawPins(); },
            setMarker: function (m) { marker = m; if (m && pdf && (m.page || 1) !== page) setPage(m.page || 1); else drawPins(); },
            goto: setPage,
            refresh: render,
            zoomBy: function (d) { zoomTo(zoom + d * Math.max(1, zoom)); },
            pinRect: function (id) { var b = layer.querySelector('.gl-v2-pv-pin[data-id="' + id + '"]'); return b ? b.getBoundingClientRect() : null; },
            markerRect: function () { var m = layer.querySelector(".gl-v2-pv-marker"); return m ? m.getBoundingClientRect() : null; },
            fit: function () { zoom = 1; scroll.scrollLeft = 0; scroll.scrollTop = 0; render(); },
            page: function () { return page; }
        };
    }

    window.PuntPlanViewer = { create: create };
})();
