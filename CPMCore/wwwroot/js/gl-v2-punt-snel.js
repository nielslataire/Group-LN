// gl-v2 — Punten: snel een nieuw punt op een plan (design-handoff 70d/e/f, markup in _PuntSnelV2.cshtml).
// Gebruik:  var q = PuntSnel.create(ctx);  q.place(plan)  ("+ Punt": eerst de pin zetten)  ·  q.tap(plan, page, x, y)  (klik op het plan)
// ctx: { stage, viewer(), data: {projectId, units, contractors, zones, titles, recentContractors}, token(), onSaved(pin), toast(msg) }
// Alles wat het toestel raakt (onthouden, foto's verkleinen, versturen) zit achter `adapters`: later komt daar de offline wachtrij.
(function () {
    "use strict";
    var PHOTO_MAX = 2048, PHOTO_QUALITY = 0.8;

    function esc(t) { var d = document.createElement("div"); d.textContent = t == null ? "" : t; return d.innerHTML.replace(/"/g, "&quot;"); }

    var adapters = {
        storage: {
            get: function (key) { try { return JSON.parse(window.localStorage.getItem(key) || "null"); } catch (e) { return null; } },
            set: function (key, value) { try { window.localStorage.setItem(key, JSON.stringify(value)); } catch (e) { /* vol of uitgeschakeld */ } }
        },
        // foto verkleinen op het toestel; lukt dat niet (onbekend formaat), dan gaat het origineel mee
        camera: {
            prepare: function (file) {
                if (!window.createImageBitmap) return Promise.resolve(file);
                return window.createImageBitmap(file, { imageOrientation: "from-image" }).then(function (bmp) {
                    var f = Math.min(1, PHOTO_MAX / Math.max(bmp.width, bmp.height));
                    var c = document.createElement("canvas"); c.width = Math.round(bmp.width * f); c.height = Math.round(bmp.height * f);
                    c.getContext("2d").drawImage(bmp, 0, 0, c.width, c.height);
                    if (bmp.close) bmp.close();
                    return new Promise(function (resolve) {
                        c.toBlob(function (blob) {
                            resolve(blob ? new File([blob], (file.name || "foto").replace(/\.\w+$/, "") + ".jpg", { type: "image/jpeg" }) : file);
                        }, "image/jpeg", PHOTO_QUALITY);
                    });
                }).catch(function () { return file; });
            }
        },
        // record = { url, token, fields: {...}, photos: [File] }
        sender: {
            submit: function (record) {
                var fd = new FormData();
                Object.keys(record.fields).forEach(function (k) { if (record.fields[k] !== null && record.fields[k] !== "") fd.append(k, record.fields[k]); });
                record.photos.forEach(function (f) { fd.append("mediaFiles", f, f.name); });
                fd.append("__RequestVerificationToken", record.token);
                return fetch(record.url, { method: "POST", body: fd, credentials: "same-origin" }).then(function (r) { return r.json(); });
            }
        }
    };

    function create(ctx) {
        var box = document.getElementById("qp"), bar = document.getElementById("qp-bar");
        if (!box || !bar) return null;
        var data = ctx.data, stage = ctx.stage;
        function $(id) { return document.getElementById(id); }

        var memoryKey = "gl-pp-last-" + data.projectId;
        var plan = null, pos = null, placing = false, saving = false, photos = [], unitId = 0, zone = "", contractorId = 0;
        var series = null;   // "Nog één": eenheid, zone en aannemer blijven staan voor de volgende pin

        function memory() { return adapters.storage.get(memoryKey) || {}; }
        function recentContractors() {
            var known = data.contractors.map(function (c) { return c.id; });
            return (memory().recent || []).concat(data.recentContractors).filter(function (id, i, all) { return known.indexOf(id) >= 0 && all.indexOf(id) === i; }).slice(0, 2);
        }
        function unitName(id) { var u = data.units.filter(function (x) { return x.id === id; })[0]; return u ? u.name : "Algemeen"; }
        function contractorName(id) { var c = data.contractors.filter(function (x) { return x.id === id; })[0]; return c ? c.name : ""; }
        function planTitle() { return plan.unitId == null ? plan.name : plan.unitName + " · " + plan.name; }
        function isOpen() { return !box.hidden; }
        function isDirty() { return isOpen() && (!!$("qp-title").value.trim() || !!$("qp-desc").value.trim() || photos.length > 0); }
        function layout() {
            if (window.innerWidth < 768) return "sheet";
            return window.innerWidth >= 1280 && !window.matchMedia("(pointer: coarse)").matches ? "card" : "side";
        }

        // ── keuzeknopjes ──
        function chip(value, label, on, last) {
            return '<button type="button" class="gl-v2-qp-chip' + (on ? " is-on" : "") + (last ? " is-last" : "") + '" aria-pressed="' + (on ? "true" : "false") + '" data-value="' + esc(value) + '">' + (last ? "<small>Laatst</small>" : "") + esc(label) + "</button>";
        }
        function more(open) { return '<button type="button" class="gl-v2-qp-chip is-other" data-value="__other" aria-expanded="' + (open ? "true" : "false") + '">+ ander</button>'; }
        function renderUnits() {
            var host = $("qp-units"), other = $("qp-unit-other");
            // een plan van een eenheid draagt enkel punten van die eenheid; op een algemeen plan kies je zelf
            if (plan.unitId != null) {
                $("qp-unit-why").textContent = "van het plan";
                host.innerHTML = chip(plan.unitId, plan.unitName, true);
                other.hidden = true;
                return;
            }
            $("qp-unit-why").textContent = "";
            var last = memory().unitId || 0, html = chip(0, "Algemeen", unitId === 0);
            if (last && data.units.some(function (u) { return u.id === last; })) html += chip(last, unitName(last), unitId === last, true);
            if (unitId && unitId !== last) html += chip(unitId, unitName(unitId), true);
            if (data.units.length) html += more(!other.hidden);
            host.innerHTML = html;
        }
        function renderZones() {
            var list = data.zones.slice(0, 5);
            if (zone && list.indexOf(zone) < 0 && $("qp-zone-other").hidden) list.unshift(zone);
            $("qp-zones").innerHTML = list.map(function (z) { return chip(z, z, z === zone); }).join("") + more(!$("qp-zone-other").hidden);
        }
        function renderContractors() {
            var recent = recentContractors(), html = recent.map(function (id) { return chip(id, contractorName(id), id === contractorId, true); }).join("");
            if (contractorId && recent.indexOf(contractorId) < 0) html += chip(contractorId, contractorName(contractorId), true);
            html += chip(0, "Later", !contractorId);
            if (data.contractors.length) html += more(!$("qp-contractor-other").hidden);
            $("qp-contractors").innerHTML = html;
        }
        function fillSelect(host, list, empty) {
            host.querySelector("select").innerHTML = '<option value="">' + esc(empty) + "</option>" + list.map(function (x) { return '<option value="' + x.id + '">' + esc(x.name) + "</option>"; }).join("");
        }
        // eerder gebruikte titels, zodra je begint te typen
        function renderTitles() {
            var q = $("qp-title").value.trim().toLowerCase(), host = $("qp-titles");
            var found = q.length < 2 ? [] : data.titles.filter(function (t) { var l = t.toLowerCase(); return l !== q && l.indexOf(q) >= 0; }).slice(0, 3);
            host.hidden = !found.length;
            host.innerHTML = found.map(function (t) { return chip(t, t, false); }).join("");
        }

        // ── foto's ──
        function renderPhotos() {
            var host = $("qp-thumbs");
            host.hidden = !photos.length;
            host.innerHTML = photos.map(function (p, i) { return '<span class="gl-v2-qp-thumb"><img src="' + p.url + '" alt="Foto ' + (i + 1) + '"><button type="button" data-index="' + i + '" aria-label="Foto ' + (i + 1) + ' weghalen"><i class="ph ph-x" aria-hidden="true"></i></button></span>'; }).join("");
            $("qp-photo-label").textContent = photos.length ? "Foto (" + photos.length + ")" : "Foto";
        }
        var preparing = Promise.resolve();
        function addPhotos(files) {
            Array.prototype.slice.call(files).forEach(function (file) {
                preparing = preparing.then(function () {
                    return adapters.camera.prepare(file).then(function (f) { photos.push({ file: f, url: URL.createObjectURL(f) }); renderPhotos(); position(); });
                });
            });
        }

        // ── plaats van de kaart; zorgen dat de pin zichtbaar blijft ──
        function position() {
            if (!isOpen()) return;
            var viewer = ctx.viewer(), pin = viewer && viewer.markerRect();
            if (box.dataset.layout !== "card") { box.style.left = box.style.top = ""; return; }
            if (!pin) return;
            var s = stage.getBoundingClientRect(), w = box.offsetWidth, h = box.offsetHeight;
            var left = pin.right - s.left + 18;
            if (left + w > s.width - 12) left = pin.left - s.left - w - 18;
            var top = pin.top - s.top - 40;
            box.style.left = Math.max(12, Math.min(s.width - w - 12, left)) + "px";
            box.style.top = Math.max(12, Math.min(s.height - h - 12, top)) + "px";
        }
        // blad en zijpaneel dekken een deel van het plan af: schuif het plan zodat de pin vrij staat
        function revealPin() {
            var el = stage.querySelector(".gl-v2-pp-viewer"), viewer = ctx.viewer();
            el.style.transform = "";
            var pin = viewer && viewer.markerRect(); if (!pin || !isOpen()) return;
            var s = stage.getBoundingClientRect(), x = 0, y = 0;
            if (box.dataset.layout === "sheet") { var limit = window.innerHeight - box.offsetHeight - 30; if (pin.bottom > limit) y = Math.min(0, Math.max(s.top + 90, limit - 20) - pin.bottom); }
            if (box.dataset.layout === "side") { var edge = s.right - box.offsetWidth - 40; if (pin.right > edge) x = edge - pin.right; }
            if (x || y) el.style.transform = "translate(" + x + "px, " + y + "px)";
        }
        function resetView() { var el = stage.querySelector(".gl-v2-pp-viewer"); if (el) el.style.transform = ""; }

        // ── balk "zet de pin" ──
        function showBar() {
            bar.hidden = false;
            $("qp-bar-text").textContent = isOpen() ? "Sleep de pin om te verschuiven" : "Nieuw punt op " + planTitle() + ": tik op het plan";
        }
        function place(p) {
            plan = p; placing = true;
            stage.classList.add("is-placing");
            showBar();
        }

        // ── openen en sluiten ──
        function reset() {
            $("qp-title").value = ""; $("qp-desc").value = ""; $("qp-due").value = ""; $("qp-priority").value = "1"; $("qp-photos").value = "";
            photos.forEach(function (p) { URL.revokeObjectURL(p.url); }); photos = [];
            ["qp-unit-other", "qp-zone-other", "qp-contractor-other"].forEach(function (id) { $(id).hidden = true; });
            $("qp-zone-other").querySelector("input").value = "";
            $("qp-title-err").hidden = true; $("qp-titles").hidden = true;
            $("qp-more-body").hidden = true; $("qp-more").setAttribute("aria-expanded", "false");
            renderPhotos();
        }
        function tap(p, page, x, y) {
            if (isOpen()) { move(page, x, y); ctx.viewer().setMarker(pos); revealPin(); position(); return; }
            plan = p; pos = { page: page, x: x, y: y }; placing = false;
            reset();
            var m = memory();
            unitId = plan.unitId != null ? plan.unitId : (series ? series.unitId : (m.unitId || 0));
            if (unitId && plan.unitId == null && !data.units.some(function (u) { return u.id === unitId; })) unitId = 0;
            zone = series ? series.zone : "";
            contractorId = series ? series.contractorId : (m.contractorId !== undefined ? m.contractorId : (recentContractors()[0] || 0));
            if (contractorId && !contractorName(contractorId)) contractorId = 0;
            fillSelect($("qp-unit-other"), data.units, "Kies een eenheid");
            fillSelect($("qp-contractor-other"), data.contractors, "Kies een aannemer");
            renderUnits(); renderZones(); renderContractors();
            box.dataset.layout = layout();
            box.hidden = false;
            stage.classList.remove("is-placing"); stage.classList.add("is-quick-open", "is-quick-" + box.dataset.layout);
            ctx.viewer().setMarker(pos);
            showBar(); revealPin(); position();
            if (box.dataset.layout === "card") $("qp-title").focus({ preventScroll: true });   // op een toestel niet: het toetsenbord zou de knopjes bedekken
        }
        function move(page, x, y) { pos = { page: page, x: x, y: y }; }
        function close(keepSeries) {
            stopVoice(true);
            box.hidden = true; bar.hidden = true; placing = false;
            if (!keepSeries) series = null;
            stage.classList.remove("is-quick-open", "is-quick-card", "is-quick-side", "is-quick-sheet", "is-placing");
            resetView();
            var viewer = ctx.viewer(); if (viewer) viewer.setMarker(null);
        }

        // ── bewaren ──
        function error(msg) { var e = $("qp-title-err"); e.textContent = msg; e.hidden = !msg; }
        function save(next) {
            if (saving) return;
            var title = $("qp-title").value.trim();
            if (!title) { error("Geef een titel in."); $("qp-title").focus(); return; }
            error("");
            if (!$("qp-zone-other").hidden) zone = $("qp-zone-other").querySelector("input").value.trim();
            saving = true; $("qp-save").disabled = $("qp-save-next").disabled = true;
            preparing.then(function () {
                return adapters.sender.submit({
                    url: box.dataset.createUrl, token: ctx.token(),
                    fields: { title: title, unitId: unitId || null, zone: zone, contractorId: contractorId || null, description: $("qp-desc").value.trim(), dueDate: $("qp-due").value, priority: $("qp-priority").value, planId: plan.planId, planPage: pos.page, planX: pos.x, planY: pos.y },
                    photos: photos.map(function (p) { return p.file; })
                });
            }).then(function (j) {
                if (!j || !j.ok) { error((j && j.error) || "Bewaren mislukt."); return; }
                var m = memory(), recent = (contractorId ? [contractorId] : []).concat(m.recent || []).filter(function (id, i, all) { return all.indexOf(id) === i; }).slice(0, 4);
                adapters.storage.set(memoryKey, { unitId: unitId, contractorId: contractorId, recent: recent });
                if (window.PuntLast) window.PuntLast.set({ unitId: unitId, unitName: unitName(unitId), zone: zone });
                if (zone && data.zones.indexOf(zone) < 0) data.zones.unshift(zone);
                if (data.titles.indexOf(title) < 0) data.titles.unshift(title);
                var kept = { unitId: unitId, zone: zone, contractorId: contractorId }, savedPlan = plan;
                var due = $("qp-due").value;
                ctx.onSaved({
                    id: j.id, nr: j.nr, title: title, planKey: savedPlan.key, page: pos.page, x: pos.x, y: pos.y, status: 8, statusLabel: "Concept", statusTone: "is-neutral", closed: false,
                    unit: unitName(unitId), zone: zone, contractor: contractorName(contractorId), due: due ? due.split("-").reverse().join("/") : null,
                    photos: j.saved ? photos.map(function (p) { return p.url; }) : [], url: j.url, mine: true
                });
                photos = [];   // de beelden blijven in gebruik op de pin-kaart
                ctx.toast(j.warning || (j.nr + " bewaard als concept"));
                series = next ? kept : null;
                close(next);
                if (next) place(savedPlan);
            }).catch(function () { error("Bewaren mislukt. Controleer je verbinding. Je invoer blijft staan."); })
              .then(function () { saving = false; $("qp-save").disabled = $("qp-save-next").disabled = false; });
        }

        // ── titel inspreken (enkel online en als de server het ondersteunt) ──
        var rec = null, voiceOk = false;
        function micAvailable() { $("qp-mic").hidden = !(voiceOk && navigator.onLine !== false); }
        if (window.MediaRecorder && navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
            fetch(box.dataset.voiceStatusUrl, { credentials: "same-origin" }).then(function (r) { return r.json(); }).then(function (j) { voiceOk = !!(j && j.configured); micAvailable(); }).catch(function () { });
            window.addEventListener("online", micAvailable); window.addEventListener("offline", micAvailable);
        }
        function micState(on) { var b = $("qp-mic"); b.classList.toggle("is-recording", on); b.setAttribute("aria-pressed", on ? "true" : "false"); b.querySelector("i").className = on ? "ph ph-stop" : "ph ph-microphone"; }
        function stopVoice(discard) {
            if (!rec) return;
            var r = rec; rec = null; r.discard = discard;
            if (r.recorder.state !== "inactive") r.recorder.stop();
            micState(false);
        }
        function startVoice() {
            navigator.mediaDevices.getUserMedia({ audio: { echoCancellation: true, noiseSuppression: true } }).then(function (stream) {
                var chunks = [], recorder = new MediaRecorder(stream), mine = { recorder: recorder, discard: false };
                recorder.ondataavailable = function (e) { if (e.data && e.data.size) chunks.push(e.data); };
                recorder.onstop = function () {
                    stream.getTracks().forEach(function (t) { t.stop(); });
                    if (mine.discard || !chunks.length) return;
                    var fd = new FormData(), type = recorder.mimeType || "audio/webm";
                    fd.append("audio", new Blob(chunks, { type: type }), type.indexOf("mp4") >= 0 ? "opname.mp4" : "opname.webm");
                    if (unitId) fd.append("unitId", unitId);
                    fd.append("__RequestVerificationToken", ctx.token());
                    $("qp-title").placeholder = "Uitschrijven…";
                    fetch(box.dataset.voiceUrl, { method: "POST", body: fd, credentials: "same-origin" }).then(function (r) { return r.json(); }).then(function (j) {
                        if (!j.ok) { error(j.error || "Inspreken mislukt."); return; }
                        var t = $("qp-title"), text = (j.text || "").trim().replace(/\.$/, "");
                        t.value = (t.value.trim() ? t.value.trim() + " " : "") + text;
                    }).catch(function () { error("Inspreken mislukt. Controleer je verbinding."); })
                      .then(function () { $("qp-title").placeholder = "Wat moet er gebeuren?"; });
                };
                rec = mine; recorder.start(); micState(true);
            }).catch(function () { error("Geen toegang tot de microfoon."); });
        }

        // ── events ──
        $("qp-mic").addEventListener("click", function () { if (rec) stopVoice(false); else startVoice(); });
        $("qp-close").addEventListener("click", function () { close(false); });
        $("qp-bar-cancel").addEventListener("click", function () { close(false); });
        $("qp-save").addEventListener("click", function () { save(false); });
        $("qp-save-next").addEventListener("click", function () { save(true); });
        $("qp-title").addEventListener("input", function () { error(""); renderTitles(); });
        $("qp-title").addEventListener("keydown", function (e) { if (e.key === "Enter") { e.preventDefault(); save(false); } });
        $("qp-titles").addEventListener("click", function (e) {
            var b = e.target.closest(".gl-v2-qp-chip"); if (!b) return;
            $("qp-title").value = b.dataset.value; $("qp-titles").hidden = true; position();
        });
        function chips(hostId, otherId, pick, render) {
            $(hostId).addEventListener("click", function (e) {
                var b = e.target.closest(".gl-v2-qp-chip"); if (!b) return;
                var other = $(otherId);
                if (b.dataset.value === "__other") { other.hidden = !other.hidden; render(); if (!other.hidden) other.querySelector("input, select").focus(); }
                else { other.hidden = true; pick(b.dataset.value); render(); }
                position();
            });
        }
        chips("qp-units", "qp-unit-other", function (v) { unitId = +v; }, renderUnits);
        chips("qp-zones", "qp-zone-other", function (v) { zone = zone === v ? "" : v; }, renderZones);   // nog eens tikken = wissen
        chips("qp-contractors", "qp-contractor-other", function (v) { contractorId = +v; }, renderContractors);
        $("qp-unit-other").querySelector("select").addEventListener("change", function () { if (this.value) { unitId = +this.value; $("qp-unit-other").hidden = true; renderUnits(); position(); } });
        $("qp-contractor-other").querySelector("select").addEventListener("change", function () { if (this.value) { contractorId = +this.value; $("qp-contractor-other").hidden = true; renderContractors(); position(); } });
        $("qp-zone-other").querySelector("input").addEventListener("input", function () { zone = this.value.trim(); renderZones(); });
        $("qp-photos").addEventListener("change", function () { addPhotos(this.files); this.value = ""; });
        $("qp-thumbs").addEventListener("click", function (e) {
            var b = e.target.closest("button[data-index]"); if (!b) return;
            var removed = photos.splice(+b.dataset.index, 1)[0]; if (removed) URL.revokeObjectURL(removed.url);
            renderPhotos(); position();
        });
        $("qp-more").addEventListener("click", function () {
            var open = $("qp-more-body").hidden;
            $("qp-more-body").hidden = !open; this.setAttribute("aria-expanded", open ? "true" : "false");
            position();
        });
        window.addEventListener("resize", function () {
            if (!isOpen()) return;
            var l = layout();
            if (l !== box.dataset.layout) { stage.classList.remove("is-quick-" + box.dataset.layout); box.dataset.layout = l; stage.classList.add("is-quick-" + l); }
            position();
        });
        // iOS: het toetsenbord ligt over de pagina, het blad schuift er bovenop
        if (window.visualViewport) {
            var keyboard = function () {
                var vv = window.visualViewport;
                box.style.bottom = box.dataset.layout === "sheet" ? Math.max(0, window.innerHeight - vv.height - vv.offsetTop) + "px" : "";
            };
            window.visualViewport.addEventListener("resize", keyboard); window.visualViewport.addEventListener("scroll", keyboard);
        }

        return {
            tap: tap, place: place, move: move, position: position, close: function () { close(false); },
            isOpen: isOpen, isPlacing: function () { return placing; }, isDirty: isDirty
        };
    }

    window.PuntSnel = { create: create, adapters: adapters };
})();
