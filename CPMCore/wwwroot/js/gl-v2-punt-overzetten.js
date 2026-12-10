// gl-v2 — Punten op plan: pins overzetten naar een nieuwe planversie (design-handoff 70h/i/j). Drie stappen: manier kiezen
// (1 op 1 of herkenningspunten), herkenningspunten aanduiden op oud en nieuw, voorbeeld met schuiflijn. Pas bij bevestigen gebeurt er iets.
// Gebruik:  var o = PuntOverzetten.create({ token(), toast(msg), onMoved(fromPlan, toPlan, moved), onUndone(moved) });
//           o.open(fromPlan, toPlan, pinsOpOudeVersie)
(function () {
    "use strict";
    var LETTERS = ["A", "B", "C"], SAME_SIZE = 0.005, GOOD_FIT = 1.0, MIN_SPREAD = 0.05;
    var WORKER = "/lib/vendor/pdfjs-3.11.174/pdf.worker.min.js";

    function esc(t) { var d = document.createElement("div"); d.textContent = t == null ? "" : t; return d.innerHTML.replace(/"/g, "&quot;"); }
    function icon(name) { return '<i class="ph ph-' + name + '" aria-hidden="true"></i>'; }
    function plural(n, one, many) { return n + " " + (n === 1 ? one : many); }
    function day(plan) { return (plan.datum || "").slice(0, 5); }

    // ── rekenen: verschuiving, draaiing en schaal uit 2 of 3 puntenparen (kleinste kwadraten) ──
    // pairs: [{from:{x,y}, to:{x,y}}] genormaliseerd; sizes in pagina-eenheden zodat de verhouding van het blad klopt.
    function solve(pairs, fromSize, toSize) {
        var p = pairs.map(function (r) { return { x: r.from.x * fromSize.w, y: r.from.y * fromSize.h }; });
        var q = pairs.map(function (r) { return { x: r.to.x * toSize.w, y: r.to.y * toSize.h }; });
        function mean(l) { return { x: l.reduce(function (s, v) { return s + v.x; }, 0) / l.length, y: l.reduce(function (s, v) { return s + v.y; }, 0) / l.length }; }
        var pm = mean(p), qm = mean(q), den = 0, a = 0, b = 0, spread = 0;
        p.forEach(function (v, i) {
            var dx = v.x - pm.x, dy = v.y - pm.y, ex = q[i].x - qm.x, ey = q[i].y - qm.y;
            den += dx * dx + dy * dy; a += dx * ex + dy * ey; b += dx * ey - dy * ex;
            spread = Math.max(spread, Math.hypot(dx, dy));
        });
        if (!den || spread < MIN_SPREAD * Math.hypot(fromSize.w, fromSize.h)) return null;   // punten te dicht bij elkaar
        a /= den; b /= den;
        var t = { a: a, b: b, tx: qm.x - (a * pm.x - b * pm.y), ty: qm.y - (b * pm.x + a * pm.y) };
        var diag = Math.hypot(toSize.w, toSize.h), worst = 0, worstAt = 0, sum = 0;
        p.forEach(function (v, i) {
            var d = Math.hypot(a * v.x - b * v.y + t.tx - q[i].x, b * v.x + a * v.y + t.ty - q[i].y);
            sum += d * d;
            if (d > worst) { worst = d; worstAt = i; }
        });
        t.deviation = Math.sqrt(sum / p.length) / diag * 100;
        t.worst = worstAt;
        return t;
    }
    function identity(fromSize, toSize) { return { a: toSize.w / fromSize.w, b: 0, tx: 0, ty: 0, deviation: 0 }; }
    function apply(t, point, fromSize, toSize) {
        var x = point.x * fromSize.w, y = point.y * fromSize.h;
        return { x: (t.a * x - t.b * y + t.tx) / toSize.w, y: (t.b * x + t.a * y + t.ty) / toSize.h };
    }

    // ── een pagina van een plan als canvas, met de bladgrootte ──
    function renderPage(plan, pageNr, maxSide) {
        function canvasOf(w, h) { var c = document.createElement("canvas"); c.width = Math.round(w); c.height = Math.round(h); return c; }
        if (plan.kind === "image") {
            return new Promise(function (resolve, reject) {
                var im = new Image();
                im.onload = function () {
                    var f = Math.min(1, maxSide / Math.max(im.naturalWidth, im.naturalHeight)), c = canvasOf(im.naturalWidth * f, im.naturalHeight * f);
                    c.getContext("2d").drawImage(im, 0, 0, c.width, c.height);
                    resolve({ canvas: c, w: im.naturalWidth, h: im.naturalHeight, pdf: false, pages: 1, page: 1 });
                };
                im.onerror = reject;
                im.src = plan.url;
            });
        }
        var lib = window.pdfjsLib || window["pdfjs-dist/build/pdf"];
        if (!lib) return Promise.reject(new Error("pdf.js"));
        lib.GlobalWorkerOptions.workerSrc = WORKER;
        return lib.getDocument({ url: plan.url, withCredentials: true }).promise.then(function (doc) {
            var nr = Math.max(1, Math.min(doc.numPages, pageNr));
            return doc.getPage(nr).then(function (pg) {
                var base = pg.getViewport({ scale: 1 }), vp = pg.getViewport({ scale: maxSide / Math.max(base.width, base.height) });
                var c = canvasOf(vp.width, vp.height), g = c.getContext("2d");
                g.fillStyle = "#fff"; g.fillRect(0, 0, c.width, c.height);
                return pg.render({ canvasContext: g, viewport: vp }).promise.then(function () { return { canvas: c, w: base.width, h: base.height, pdf: true, pages: doc.numPages, page: nr }; });
            });
        });
    }
    // "A3 liggend · 420 × 297 mm" (pdf: 72 punten per inch)
    function sizeText(s) {
        if (!s.pdf) return Math.round(s.w) + " × " + Math.round(s.h) + " px";
        var w = Math.round(s.w * 25.4 / 72), h = Math.round(s.h * 25.4 / 72), short = Math.min(w, h), long = Math.max(w, h);
        var found = [["A0", 841, 1189], ["A1", 594, 841], ["A2", 420, 594], ["A3", 297, 420], ["A4", 210, 297]].filter(function (f) { return Math.abs(short - f[1]) < 12 && Math.abs(long - f[2]) < 16; })[0];
        return (found ? found[0] + " " : "") + (w >= h ? "liggend" : "staand") + " · " + w + " × " + h + " mm";
    }
    function sameSize(a, b) { return Math.abs(a.w - b.w) / a.w <= SAME_SIZE && Math.abs(a.h - b.h) / a.h <= SAME_SIZE; }

    function create(ctx) {
        var box = document.getElementById("po");
        if (!box) return null;
        var shell = document.querySelector(".gl-v2"); if (shell) shell.appendChild(box);   // boven alles, met de gl-v2-kleuren
        var s = null;   // toestand van de open wizard

        function $(sel) { return box.querySelector(sel); }
        function $$(sel) { return Array.prototype.slice.call(box.querySelectorAll(sel)); }
        function phone() { return window.innerWidth < 768; }
        function title() { return s.to.unitId == null ? s.to.name : s.to.unitName + " · " + s.to.name; }

        function open(from, to, pins) {
            var openPins = pins.filter(function (p) { return !p.closed; });
            if (!openPins.length) return;
            if (navigator.onLine === false) { ctx.toast("Pins overzetten kan enkel met verbinding."); return; }
            // per pagina van het plan: de eerste pagina met open punten
            var page = openPins.map(function (p) { return p.page || 1; }).sort(function (a, b) { return a - b; })[0];
            s = {
                from: from, to: to, page: page, step: 1, method: null, ref: LETTERS.map(function () { return { old: null, neu: null }; }), side: "old",
                move: openPins.filter(function (p) { return (p.page || 1) === page; }),
                stay: pins.filter(function (p) { return p.closed && (p.page || 1) === page; }),
                other: openPins.filter(function (p) { return (p.page || 1) !== page; }).length,
                pages: null, viewers: null, split: 50, mode: "slide", busy: false, history: []
            };
            box.hidden = false;
            document.body.classList.add("gl-v2-po-open");
            frame();
            var mine = s;
            Promise.all([renderPage(from, page, 2000), renderPage(to, page, 2000)]).then(function (r) {
                if (s !== mine) return;
                s.pages = { old: r[0], neu: r[1] };
                s.same = sameSize(r[0], r[1]);
                s.method = s.same ? "same" : "points";
                show(1);
            }).catch(function () { if (s === mine) $("#po-body").innerHTML = '<p class="gl-v2-po-msg">De plannen konden niet geladen worden. Controleer je verbinding en probeer opnieuw.</p>'; });
        }
        function close() {
            s = null;
            box.hidden = true; box.innerHTML = "";
            document.body.classList.remove("gl-v2-po-open");
        }

        // ── kader: kop, stappen, inhoud, voet ──
        function frame() {
            box.innerHTML = '<div class="gl-v2-po-win" role="dialog" aria-modal="true" aria-labelledby="po-title">' +
                '<header class="gl-v2-po-head"><div><h2 id="po-title">Pins overzetten naar versie ' + s.to.versie + '</h2><p id="po-sub">' + esc(title()) + " · versie " + s.to.versie + " werd op " + esc(day(s.to)) + " opgeladen</p></div>" +
                '<button type="button" class="gl-v2-po-x" data-act="close" aria-label="Sluiten">' + icon("x") + "</button></header>" +
                '<ol class="gl-v2-po-steps" id="po-steps"></ol><div class="gl-v2-po-body" id="po-body"><p class="gl-v2-po-msg">Plannen laden…</p></div><footer class="gl-v2-po-foot" id="po-foot"></footer></div>';
        }
        function steps() {
            var names = ["Manier", "Herkenningspunten", "Voorbeeld"];
            $("#po-steps").innerHTML = names.map(function (n, i) {
                var nr = i + 1, skipped = nr === 2 && s.method === "same";
                return '<li class="' + (nr === s.step ? "is-current" : nr < s.step ? "is-done" : "") + (skipped ? " is-skipped" : "") + '"><span>' + nr + "</span>" + n + "</li>";
            }).join("") + '<li class="gl-v2-po-steps-info">Stap ' + s.step + " van 3 · versie " + s.from.versie + " → " + s.to.versie + "</li>";
        }
        function foot(html) { $("#po-foot").innerHTML = html; }
        function btn(act, cls, html, disabled) { return '<button type="button" class="gl-v2-btn gl-v2-btn-' + cls + '" data-act="' + act + '"' + (disabled ? " disabled" : "") + ">" + html + "</button>"; }
        function show(step) {
            s.step = step;
            steps();
            $("#po-body").className = "gl-v2-po-body is-step" + step;
            s.viewers = null;
            if (step === 1) stepMethod(); else if (step === 2) stepPoints(); else stepPreview();
        }

        // ── stap 1: manier ──
        function thumb(which, plan, label, count) {
            return '<figure class="gl-v2-po-thumb"><div class="gl-v2-po-sheet" data-thumb="' + which + '"></div><figcaption><b>Versie ' + plan.versie + " · " + esc(day(plan)) + " · " + label + "</b><small>" + esc(sizeText(s.pages[which])) + " · " + count + "</small></figcaption></figure>";
        }
        function option(value, name, text, tag, disabled) {
            return '<label class="gl-v2-po-option' + (s.method === value ? " is-on" : "") + (disabled ? " is-disabled" : "") + '"><input type="radio" name="po-method" value="' + value + '"' + (s.method === value ? " checked" : "") + (disabled ? " disabled" : "") + '><span><b>' + name + "</b><span>" + text + "</span>" + (tag ? "<em>" + tag + "</em>" : "") + "</span></label>";
        }
        function stepMethod() {
            var o = s.pages.old, n = s.pages.neu;
            var html = '<div class="gl-v2-po-thumbs">' + thumb("old", s.from, "huidig", plural(s.move.length + s.stay.length, "punt", "punten")) + icon("caret-right") + thumb("neu", s.to, "nieuw", "nieuw plan") + "</div>";
            html += '<div class="gl-v2-po-facts"><span class="is-move">' + icon("map-pin") + plural(s.move.length, "open punt gaat mee", "open punten gaan mee") + "</span>";
            if (s.stay.length) html += "<span>" + icon("check") + plural(s.stay.length, "afgesloten punt blijft", "afgesloten punten blijven") + " op versie " + s.from.versie + "</span>";
            if (s.other) html += "<span>" + icon("files") + plural(s.other, "punt op een andere pagina volgt", "punten op andere pagina's volgen") + " daarna</span>";
            html += "</div>";
            html += option("same", "1 op 1 overnemen", s.same
                ? "Elke pin blijft op dezelfde plek op het blad. Kan omdat beide pagina's even groot zijn. Is de tekening op het blad verschoven, dan zie je dat in het voorbeeld."
                : "Kan niet: versie " + s.from.versie + " is " + esc(sizeText(o)) + ", versie " + s.to.versie + " is " + esc(sizeText(n)) + ". Gebruik herkenningspunten.",
                s.same ? "Pagina's even groot" : "", !s.same);
            html += option("points", "Met herkenningspunten", "Je duidt 2 of 3 dezelfde plekken aan op het oude en het nieuwe plan, bv. hoeken van de buitenmuur. Nodig als het plan een andere grootte, schaal of uitsnede heeft. 3 punten is nauwkeuriger.", "Op iPad het makkelijkst");
            $("#po-body").innerHTML = html;
            paintThumb("old", s.move); paintThumb("neu", []);
            foot(btn("close", "secondary", "Later") + '<span class="gl-v2-po-note">Er wordt nog niets verplaatst</span>' + btn("next", "primary", (s.method === "same" ? "Volgende: voorbeeld" : "Volgende") + icon("caret-right")));
        }
        function pinHtml(p, point, cls) {
            return '<span class="gl-v2-po-pin ' + (cls || "") + '" data-status="' + p.status + '" style="left:' + (point.x * 100) + "%;top:" + (point.y * 100) + '%"><b>' + esc(String(p.nr).replace(/^P-0*/, "")) + "</b></span>";
        }
        function paintThumb(which, pins) {
            var host = $('[data-thumb="' + which + '"]'), page = s.pages[which];
            var copy = document.createElement("canvas"); copy.width = page.canvas.width; copy.height = page.canvas.height; copy.getContext("2d").drawImage(page.canvas, 0, 0);
            host.style.aspectRatio = page.w + " / " + page.h;
            host.appendChild(copy);
            host.insertAdjacentHTML("beforeend", pins.map(function (p) { return pinHtml(p, p, "is-small"); }).join(""));
        }

        // ── stap 2: herkenningspunten ──
        function complete() { return s.ref.filter(function (r) { return r.old && r.neu; }); }
        function transform() {
            if (s.method === "same") return identity(s.pages.old, s.pages.neu);
            var pairs = complete();
            return pairs.length >= 2 ? solve(pairs.map(function (r) { return { from: r.old, to: r.neu }; }), s.pages.old, s.pages.neu) : null;
        }
        // het volgende te zetten punt: in volgorde A oud, A nieuw, B oud, …
        function nextSlot() {
            for (var i = 0; i < LETTERS.length; i++) { if (!s.ref[i].old) return { i: i, side: "old" }; if (!s.ref[i].neu) return { i: i, side: "neu" }; }
            return null;
        }
        function stepPoints() {
            function pane(side, plan, label) {
                return '<section class="gl-v2-po-pane" data-side="' + side + '"><header><b>Versie ' + plan.versie + "</b><small>" + label + " · " + esc(day(plan)) + '</small></header><div class="gl-v2-po-viewer" data-viewer="' + side + '"></div>' +
                    '<div class="gl-v2-po-zoom"><button type="button" data-zoom="' + side + '" data-delta="0.5" aria-label="Inzoomen">' + icon("plus") + '</button><button type="button" data-zoom="' + side + '" data-delta="-0.5" aria-label="Uitzoomen">' + icon("minus") + "</button></div></section>";
            }
            $("#po-body").innerHTML = '<div class="gl-v2-po-switch gl-v2-segmented is-fill"><button type="button" data-show="old">Oud · v' + s.from.versie + '</button><button type="button" data-show="neu">Nieuw · v' + s.to.versie + "</button></div>" +
                '<div class="gl-v2-po-letters"><div id="po-chips"></div><span id="po-fit"></span></div>' +
                '<div class="gl-v2-po-panes">' + pane("old", s.from, "oud") + pane("neu", s.to, "nieuw") + "</div>" +
                '<p class="gl-v2-po-instruction" id="po-instruction" role="status"></p>';
            var slot = nextSlot(); s.side = slot ? slot.side : "old"; s.shown = null;
            s.viewers = {};
            ["old", "neu"].forEach(function (side) {
                var v = window.PuntPlanViewer.create($('[data-viewer="' + side + '"]'), {
                    bar: false, wheelZoom: true, mousePan: true, instantDrag: true,
                    onPlace: function (page, x, y) { if (page === s.pages[side].page) place(side, { x: x, y: y }); },
                    onMove: function (pin, page, x, y) { s.ref[LETTERS.indexOf(pin.id)][side] = { x: x, y: y }; setTimeout(updatePoints, 0); }
                });
                s.viewers[side] = v;
            });
            updatePoints();
            ["old", "neu"].forEach(function (side) {
                var plan = side === "old" ? s.from : s.to;
                s.viewers[side].load(plan.url, s.pages[side].page, plan.kind).then(function () { updatePoints(); });
            });
            foot(btn("back", "secondary", icon("caret-left") + "Vorige") + '<span class="gl-v2-po-grow"></span>' + btn("undo-point", "secondary", "Laatste punt wissen") + btn("clear", "secondary", "Alles opnieuw") + btn("next", "primary", "Naar voorbeeld" + icon("caret-right"), true));
        }
        function place(side, point) {
            // een tik zet het eerste punt dat op dit plan nog ontbreekt
            for (var i = 0; i < LETTERS.length; i++) {
                if (s.ref[i][side]) continue;
                s.ref[i][side] = point;
                s.history.push({ i: i, side: side });
                var slot = nextSlot(); if (slot) s.side = slot.side;
                updatePoints();
                return;
            }
        }
        function updatePoints() {
            if (!s || !s.viewers) return;
            var slot = nextSlot(), done = complete().length, t = done >= 2 ? transform() : null;
            ["old", "neu"].forEach(function (side) {
                var pins = [];
                if (side === "old") pins = s.move.map(function (p) { return { id: p.id, page: s.page, x: p.x, y: p.y, status: p.status, cls: "is-faded", label: p.nr }; });
                s.ref.forEach(function (r, i) {
                    if (r[side]) pins.push({ id: LETTERS[i], page: s.pages[side].page, x: r[side].x, y: r[side].y, status: "ref", text: LETTERS[i], cls: "is-ref", label: "Punt " + LETTERS[i], movable: true });
                });
                s.viewers[side].setPins(pins);
            });
            $("#po-chips").innerHTML = s.ref.map(function (r, i) {
                var both = r.old && r.neu, current = slot && slot.i === i;
                var text = both ? "oud + nieuw" : r.old ? "oud ✓ · nieuw…" : r.neu ? "nieuw ✓ · oud…" : "nog aan te duiden";
                return '<span class="gl-v2-po-chip' + (both ? " is-done" : current ? " is-current" : "") + '"><b>' + LETTERS[i] + "</b><span>" + text + "</span></span>";
            }).join("");
            var fit = $("#po-fit"), bad = done >= 2 && !t;
            if (bad) { fit.className = "is-warn"; fit.textContent = "De punten liggen te dicht bij elkaar"; }
            else if (done === 3) {
                var good = t.deviation <= GOOD_FIT, pct = t.deviation.toFixed(1).replace(".", ",") + " %";
                fit.className = good ? "is-good" : "is-warn";
                fit.textContent = good ? "Past goed · afwijking " + pct : "Afwijking " + pct + " · kijk punt " + LETTERS[t.worst] + " na";
            } else { fit.className = ""; fit.textContent = "2 punten is genoeg · 3 is nauwkeuriger"; }
            var text;
            if (!slot) text = "Alle punten staan. Sleep een letter om hem bij te stellen.";
            else if (slot.side === "neu") text = "Tik op het nieuwe plan dezelfde plek als " + LETTERS[slot.i] + ".";
            else if (s.ref[slot.i].neu) text = "Tik op het oude plan dezelfde plek als " + LETTERS[slot.i] + ".";
            else text = "Tik op het oude plan een herkenbare plek voor punt " + LETTERS[slot.i] + ", bv. een hoek van de buitenmuur.";
            $("#po-instruction").textContent = text;
            side(s.side);
            var next = $('[data-act="next"]'); if (next) next.disabled = !t;
        }
        // het plan waar je nu moet tikken (op gsm is enkel dat plan zichtbaar)
        function side(which) {
            var switched = s.shown !== which;
            s.side = which; s.shown = which;
            $$(".gl-v2-po-pane").forEach(function (p) { p.classList.toggle("is-active", p.dataset.side === which); });
            $$("[data-show]").forEach(function (b) { b.classList.toggle("is-active", b.dataset.show === which); });
            if (switched && phone() && s.viewers && s.viewers[which]) s.viewers[which].refresh();
        }

        // ── stap 3: voorbeeld ──
        function results() {
            var t = transform();
            return s.move.map(function (p) {
                var q = apply(t, { x: p.x, y: p.y }, s.pages.old, s.pages.neu);
                var outside = q.x < 0 || q.x > 1 || q.y < 0 || q.y > 1;
                return { pin: p, x: Math.max(0, Math.min(1, q.x)), y: Math.max(0, Math.min(1, q.y)), outside: outside };
            });
        }
        // het oude plan in rood, op de plaats waar het volgens de gekozen manier op het nieuwe blad valt
        function oldLayer(canvas, t) {
            var o = s.pages.old, n = s.pages.neu, g = canvas.getContext("2d");
            var ko = o.canvas.width / o.w, kn = canvas.width / n.w;
            g.fillStyle = "#fff"; g.fillRect(0, 0, canvas.width, canvas.height);
            g.setTransform(kn * t.a / ko, kn * t.b / ko, -kn * t.b / ko, kn * t.a / ko, kn * t.tx, kn * t.ty);
            g.drawImage(o.canvas, 0, 0);
            g.setTransform(1, 0, 0, 1, 0, 0);
            g.globalCompositeOperation = "screen"; g.fillStyle = "#b4503f"; g.fillRect(0, 0, canvas.width, canvas.height);
            g.globalCompositeOperation = "source-over";
        }
        function stepPreview() {
            var t = transform(), res = results(), n = s.pages.neu;
            function item(p, extra) { return '<li><i data-status="' + p.status + '"></i><small>' + esc(p.nr) + "</small><span>" + esc(p.title) + "</span>" + extra + "</li>"; }
            var how = s.method === "same" ? "<b>1 op 1 overnemen</b><small>Elke pin op dezelfde plek op het blad</small>"
                : "<b>Herkenningspunten " + LETTERS.filter(function (l, i) { return s.ref[i].old && s.ref[i].neu; }).join(" · ") + "</b><small>" + (complete().length === 3 ? "afwijking " + t.deviation.toFixed(1).replace(".", ",") + " %" : "met 2 punten") + "</small>";
            $("#po-body").innerHTML = '<div class="gl-v2-po-compare"><div class="gl-v2-po-stagebox"><div class="gl-v2-po-stage" id="po-stage" style="aspect-ratio:' + n.w + " / " + n.h + '">' +
                '<canvas id="po-new"></canvas><canvas id="po-old"></canvas><div id="po-pins"></div><div class="gl-v2-po-line" id="po-line"><span>' + icon("arrows-out-line-horizontal") + "</span></div>" +
                '<em class="is-old">Versie ' + s.from.versie + ' · oud</em><em class="is-new">Versie ' + s.to.versie + " · nieuw, met pins</em></div></div>" +
                '<div class="gl-v2-po-slider"><span>Oud</span><input type="range" id="po-range" min="0" max="100" value="' + s.split + '" aria-label="Schuiven tussen oud en nieuw"><span>Nieuw</span>' +
                '<div class="gl-v2-segmented is-sm gl-v2-po-mode"><button type="button" data-mode="slide">Schuiven</button><button type="button" data-mode="fade">Doorzicht</button></div></div></div>' +
                '<aside class="gl-v2-po-side"><div class="gl-v2-po-how">' + icon("map-pin") + "<span>" + how + '</span><button type="button" data-act="adjust">Aanpassen</button></div>' +
                '<h3>Gaan mee naar versie ' + s.to.versie + " · " + res.length + "</h3><ul>" + res.map(function (r) { return item(r.pin, r.outside ? '<em class="is-warn">buiten het plan</em>' : icon("check")); }).join("") + "</ul>" +
                (s.stay.length ? "<h3>Blijven op versie " + s.from.versie + " · " + s.stay.length + "</h3><ul>" + s.stay.map(function (p) { return item(p, "<em>afgesloten</em>"); }).join("") + "</ul>" : "") +
                (s.method === "same"
                    ? '<p class="gl-v2-po-hint">Staan de pins niet goed? <button type="button" data-act="use-points">Toch met herkenningspunten</button></p>'
                    : '<p class="gl-v2-po-hint">Staat een pin niet goed? Ga terug en zet de herkenningspunten nauwkeuriger, of sleep de pin na het overzetten op zijn plaats.</p>') +
                "</aside>";
            var cn = $("#po-new"), co = $("#po-old");
            cn.width = co.width = n.canvas.width; cn.height = co.height = n.canvas.height;
            cn.getContext("2d").drawImage(n.canvas, 0, 0);
            oldLayer(co, t);
            $("#po-pins").innerHTML = res.map(function (r) { return pinHtml(r.pin, r); }).join("");
            fitStage(); slide();
            foot(btn("back", "secondary", icon("caret-left") + "Vorige") + '<span class="gl-v2-po-grow"></span><span class="gl-v2-po-note">Je kan dit daarna ongedaan maken</span>' +
                btn("confirm", "primary", icon("check") + plural(res.length, "pin overzetten", "pins overzetten")));
        }
        function fitStage() {
            var host = $(".gl-v2-po-stagebox"), stage = $("#po-stage"); if (!host || !stage) return;
            var ratio = s.pages.neu.w / s.pages.neu.h, w = host.clientWidth, h = host.clientHeight || w / ratio;
            stage.style.width = Math.floor(Math.min(w, h * ratio)) + "px";
        }
        function slide() {
            var old = $("#po-old"), line = $("#po-line"), fade = s.mode === "fade";
            old.style.clipPath = fade ? "none" : "inset(0 " + (100 - s.split) + "% 0 0)";
            old.style.opacity = fade ? (1 - s.split / 100) : 1;
            old.classList.toggle("is-fade", fade);
            line.hidden = fade;
            line.style.left = s.split + "%";
            $$("#po-pins .gl-v2-po-pin").forEach(function (p) { p.classList.toggle("is-faded", !fade && parseFloat(p.style.left) < s.split); });
            $$("[data-mode]").forEach(function (b) { b.classList.toggle("is-active", b.dataset.mode === s.mode); });
        }

        // ── bevestigen en ongedaan maken ──
        function post(url, fields) {
            var fd = new FormData();
            Object.keys(fields).forEach(function (k) { fd.append(k, fields[k]); });
            fd.append("__RequestVerificationToken", ctx.token());
            return fetch(url, { method: "POST", body: fd, credentials: "same-origin" }).then(function (r) { return r.json(); });
        }
        function confirm(button) {
            if (s.busy) return;
            s.busy = true; button.disabled = true;
            var from = s.from, to = s.to, page = s.pages.neu.page, transferUrl = box.dataset.transferUrl;
            var moved = results().map(function (r) { return { id: r.pin.id, page: page, x: +r.x.toFixed(5), y: +r.y.toFixed(5), before: { page: r.pin.page, x: r.pin.x, y: r.pin.y } }; });
            post(transferUrl, { fromPlanId: from.planId, toPlanId: to.planId, items: JSON.stringify(moved.map(function (m) { return { id: m.id, page: m.page, x: m.x, y: m.y }; })) }).then(function (j) {
                if (!j.ok) { ctx.toast(j.error || "Overzetten mislukt."); s.busy = false; button.disabled = false; return; }
                var done = moved.filter(function (m) { return j.ids.indexOf(m.id) >= 0; }), stay = s.stay.length;
                close();
                ctx.onMoved(from, to, done);
                undoBar(plural(done.length, "pin staat", "pins staan") + " nu op versie " + to.versie + (stay ? " · " + plural(stay, "afgesloten punt blijft", "afgesloten punten blijven") + " op versie " + from.versie : ""), from, to, done);
            }).catch(function () { ctx.toast("Overzetten mislukt. Controleer je verbinding."); if (s) { s.busy = false; button.disabled = false; } });
        }
        function undoBar(text, from, to, done) {
            var old = document.getElementById("po-undo"); if (old) old.remove();
            var bar = document.createElement("div"); bar.id = "po-undo"; bar.className = "gl-v2-po-undo"; bar.setAttribute("role", "status");
            bar.innerHTML = "<span>" + esc(text) + '</span><button type="button" class="is-undo">Ongedaan maken</button><button type="button" class="is-close" aria-label="Sluiten">' + icon("x") + "</button>";
            (shell || document.body).appendChild(bar);
            var timer = setTimeout(function () { bar.remove(); }, 15000);
            bar.querySelector(".is-close").addEventListener("click", function () { clearTimeout(timer); bar.remove(); });
            bar.querySelector(".is-undo").addEventListener("click", function () {
                clearTimeout(timer); this.disabled = true;
                post(box.dataset.undoUrl, { fromPlanId: from.planId, toPlanId: to.planId, ids: done.map(function (m) { return m.id; }).join(",") }).then(function (j) {
                    bar.remove();
                    if (!j.ok) { ctx.toast(j.error || "Ongedaan maken is niet gelukt."); return; }
                    ctx.onUndone(from, to, done.filter(function (m) { return j.ids.indexOf(m.id) >= 0; }));
                    ctx.toast("De pins staan terug op versie " + from.versie);
                }).catch(function () { bar.remove(); ctx.toast("Ongedaan maken is niet gelukt. Controleer je verbinding."); });
            });
        }

        // ── events ──
        box.addEventListener("click", function (e) {
            if (!s) return;
            var zoom = e.target.closest("[data-zoom]");
            if (zoom) { s.viewers[zoom.dataset.zoom].zoomBy(+zoom.dataset.delta); return; }
            var sw = e.target.closest("[data-show]"); if (sw) { side(sw.dataset.show); return; }
            var mode = e.target.closest("[data-mode]"); if (mode) { s.mode = mode.dataset.mode; slide(); return; }
            var b = e.target.closest("[data-act]"); if (!b) return;
            var act = b.dataset.act;
            if (act === "close") close();
            else if (act === "next") show(s.step === 1 ? (s.method === "same" ? 3 : 2) : 3);
            else if (act === "back") show(s.step === 3 && s.method === "points" ? 2 : 1);
            else if (act === "adjust") show(s.method === "points" ? 2 : 1);
            else if (act === "use-points") { s.method = "points"; show(2); }
            else if (act === "undo-point") { var last = s.history.pop(); if (last) { s.ref[last.i][last.side] = null; s.side = last.side; updatePoints(); } }
            else if (act === "clear") { s.ref = LETTERS.map(function () { return { old: null, neu: null }; }); s.history = []; s.side = "old"; updatePoints(); }
            else if (act === "confirm") confirm(b);
        });
        box.addEventListener("change", function (e) {
            if (s && e.target.name === "po-method") { s.method = e.target.value; show(1); }
        });
        box.addEventListener("input", function (e) { if (s && e.target.id === "po-range") { s.split = +e.target.value; slide(); } });
        // de lijn ook rechtstreeks op het plan verslepen
        var dragging = false;
        function dragTo(e) {
            var r = $("#po-stage").getBoundingClientRect();
            s.split = Math.max(0, Math.min(100, Math.round((e.clientX - r.left) / r.width * 100)));
            var range = $("#po-range"); if (range) range.value = s.split;
            slide();
        }
        box.addEventListener("pointerdown", function (e) { if (s && e.target.closest("#po-stage") && s.mode === "slide") { dragging = true; dragTo(e); e.preventDefault(); } });
        window.addEventListener("pointermove", function (e) { if (dragging && s && $("#po-stage")) dragTo(e); });
        window.addEventListener("pointerup", function () { dragging = false; });
        window.addEventListener("resize", function () { if (s && s.step === 3) fitStage(); });
        document.addEventListener("keydown", function (e) { if (s && e.key === "Escape") { e.stopImmediatePropagation(); close(); } }, true);

        return { open: open, isOpen: function () { return !!s; } };
    }

    window.PuntOverzetten = { create: create, solve: solve, apply: apply };
})();
