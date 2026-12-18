// gl-v2 — Punten op plan: de pin-kaart (design-handoff 70b/e/f). Computer: naast de pin; tablet: rechts; gsm: blad op halve hoogte.
// Snelle acties: foto, opmerking, status, verplaatsen, openen, vorig/volgend punt.
// Gebruik:  var k = PuntKaart.create(ctx);  k.show(pin) · k.hide() · k.position()
//           verplaatsen: k.movingId() · k.moveTo(page, x, y) (tik op het plan) · k.moved(page, x, y) (pin gesleept) · k.cancelMove()
// ctx: { stage, canWrite, statusNext, viewer(), token(), movePin(viewPin, page, x, y), onClose(), onStep(dir), onChanged(), toast(msg) }
(function () {
    "use strict";
    var REPORTED = 11, ON_HOLD = 12, FORWARDED = 10, CLOSED = 5, REJECTED = 6;

    function esc(t) { var d = document.createElement("div"); d.textContent = t == null ? "" : t; return d.innerHTML.replace(/"/g, "&quot;"); }
    function icon(name) { return '<i class="ph ph-' + name + '" aria-hidden="true"></i>'; }

    function create(ctx) {
        var box = document.getElementById("pp-detail"), bar = document.getElementById("pk-bar"), stage = ctx.stage;
        if (!box) return null;
        // view: "" (gegevens) | "status" | "reason" (reden bij afwijzen / in de wacht) | "remark"
        var pin = null, view = "", pending = null, busy = false, moving = null, errorText = "", draft = "";

        function layout() {
            if (window.innerWidth < 768) return "sheet";
            return window.innerWidth >= 1280 && !window.matchMedia("(pointer: coarse)").matches ? "card" : "side";
        }
        function url(name) { return box.dataset[name].replace(/\/0(\?.*)?$/, "/" + pin.id); }
        function post(name, fields, files) {
            var fd = new FormData();
            Object.keys(fields).forEach(function (k) { if (fields[k]) fd.append(k, fields[k]); });
            (files || []).forEach(function (f) { fd.append("mediaFiles", f, f.name); });
            fd.append("__RequestVerificationToken", ctx.token());
            return fetch(url(name), { method: "POST", body: fd, credentials: "same-origin" }).then(function (r) { return r.json(); });
        }

        // ── weergave ──
        function row(label, value) { return "<div><dt>" + label + "</dt><dd>" + esc(value || "—") + "</dd></div>"; }
        function button(act, cls, html, extra) { return '<button type="button" class="' + cls + '" data-act="' + act + '"' + (extra || "") + ">" + html + "</button>"; }
        // een punt voor jezelf heeft een eigen, korter statusverloop
        function nextOf(p) { return ((p.own ? ctx.statusNextOwn : p.sent ? ctx.statusNextSent : ctx.statusNext) || {})[p.status] || []; }
        function render() {
            if (!pin) return;
            var html = '<div class="gl-v2-pp-d-body"><div class="gl-v2-pp-d-head"><span class="gl-v2-pp-d-nr">' + esc(pin.nr) + '</span><span class="gl-v2-badge ' + esc(pin.statusTone) + '">' + esc(pin.statusLabel) + "</span>" +
                button("close", "gl-v2-pp-icon", icon("x"), ' aria-label="Sluiten"') + "</div>" +
                '<h3 class="gl-v2-pp-d-title">' + esc(pin.title) + "</h3>";
            if (view === "status") {
                html += '<div class="gl-v2-pk-label">Status wijzigen naar</div><div class="gl-v2-pk-options">';
                nextOf(pin).forEach(function (s) {
                    html += button("to", "gl-v2-pk-option" + (s.status === REJECTED ? " is-danger" : ""), esc(s.label), ' data-status="' + s.status + '"');
                });
                if (pin.status === REPORTED) html += button("to", "gl-v2-pk-option", "Heropenen (terug naar de aannemer)", ' data-status="' + FORWARDED + '"');
                html += "</div>";
            } else if (view === "reason") {
                var hold = pending === ON_HOLD;
                html += '<div class="gl-v2-field"><label class="gl-v2-field-label" for="pk-text">' + (hold ? "Reden" : "Reden voor de aannemer *") + '</label><div class="gl-v2-field-box"><input class="gl-v2-field-input" id="pk-text" maxlength="300" autocomplete="off" value="' + esc(draft) + '"></div></div>';
                if (hold) html += '<div class="gl-v2-field"><label class="gl-v2-field-label" for="pk-follow">Opvolgen op</label><div class="gl-v2-field-box"><input type="date" class="gl-v2-field-input" id="pk-follow"></div></div>';
            } else if (view === "remark") {
                html += '<div class="gl-v2-field"><label class="gl-v2-field-label" for="pk-text">Opmerking</label><div class="gl-v2-field-box gl-v2-pk-textarea"><textarea class="gl-v2-field-input" id="pk-text" rows="3" maxlength="2000">' + esc(draft) + '</textarea></div><span class="gl-v2-field-help">Enkel intern zichtbaar. De aannemer ziet dit niet.</span></div>';
            } else {
                var where = pin.unit + (pin.zone ? " · " + pin.zone : "");
                html += '<dl class="gl-v2-pp-d-dl">' + row("Eenheid", where) + row(pin.own ? "Voor" : "Aannemer", pin.contractor) + row("Deadline", pin.due) + (pin.created ? row("Ingegeven", pin.created) : "") + "</dl>";
                if (pin.photos && pin.photos.length) html += '<div class="gl-v2-pp-d-photos">' + pin.photos.slice(-4).map(function (u) { return '<a href="' + esc(u) + '" target="_blank" rel="noopener"><img src="' + esc(u) + '" alt="Foto bij het punt" loading="lazy"></a>'; }).join("") + "</div>";
                if (pin.status === REPORTED) {
                    html += '<p class="gl-v2-pp-d-note">De aannemer meldde dit uitgevoerd. Controleer ter plaatse.</p>';
                    if (ctx.canWrite) html += '<div class="gl-v2-pk-row">' + button("to", "gl-v2-btn gl-v2-btn-secondary", "Heropenen", ' data-status="' + FORWARDED + '"') + button("to", "gl-v2-btn gl-v2-btn-primary", "Goedkeuren &amp; afsluiten", ' data-status="' + CLOSED + '"') + "</div>";
                }
                if (ctx.canWrite) html += '<div class="gl-v2-pk-row"><label class="gl-v2-btn gl-v2-btn-secondary gl-v2-pk-photo">' + icon("camera") + "<span>" + (busy ? "Bezig…" : "Foto") + '</span><input type="file" accept="image/*" multiple' + (busy ? " disabled" : "") + "></label>" + button("remark", "gl-v2-btn gl-v2-btn-secondary", icon("chat-text") + "Opmerking") + "</div>";
            }
            if (errorText) html += '<p class="gl-v2-pk-err" role="alert">' + esc(errorText) + "</p>";
            html += '</div><div class="gl-v2-pp-d-actions">';
            if (view) {
                html += button("back", "gl-v2-btn gl-v2-btn-text", "Terug");
                if (view !== "status") html += button(view === "remark" ? "send-remark" : "send-status", "gl-v2-btn gl-v2-btn-primary gl-v2-pk-grow", "Bewaren", busy ? " disabled" : "");
            } else {
                html += '<a class="gl-v2-btn gl-v2-btn-primary gl-v2-pk-open" href="' + esc(pin.url) + '">' + icon("arrow-square-out") + "Openen</a>";
                if (ctx.canWrite && nextOf(pin).length) html += button("status", "gl-v2-btn gl-v2-btn-secondary gl-v2-pk-status", "Status…");
                if (ctx.canWrite && !pin.closed) html += button("move", "gl-v2-pp-icon gl-v2-pk-move", icon("arrows-out-cardinal"), ' aria-label="Pin verplaatsen" title="Verplaatsen"');
                html += '<span class="gl-v2-pp-d-nav">' + button("prev", "gl-v2-pp-icon", icon("caret-left"), ' aria-label="Vorig punt"') + button("next", "gl-v2-pp-icon", icon("caret-right"), ' aria-label="Volgend punt"') + "</span>";
            }
            box.innerHTML = html + "</div>";
            position();
        }

        function resetView() { var el = stage.querySelector(".gl-v2-pp-viewer"); if (el) el.style.transform = ""; }
        // computer: naast de pin; anders vaste plaats (CSS)
        function position() {
            if (!pin || box.hidden) return;
            box.style.left = box.style.top = "";
            if (box.dataset.layout !== "card") return;
            var viewer = ctx.viewer(), r = viewer && viewer.pinRect(pin.id); if (!r) return;
            var s = stage.getBoundingClientRect(), w = box.offsetWidth, h = box.offsetHeight;
            var left = r.right - s.left + 14;
            if (left + w > s.width - 12) left = r.left - s.left - w - 14;
            box.style.left = Math.max(12, Math.min(s.width - w - 12, left)) + "px";
            box.style.top = Math.max(68, Math.min(s.height - h - 12, r.top - s.top - 30)) + "px";
        }
        // gsm: schuif het plan zodat de gekozen pin boven het blad staat
        function reveal() {
            resetView();
            if (!pin || box.dataset.layout !== "sheet") return;
            var viewer = ctx.viewer(), r = viewer && viewer.pinRect(pin.id); if (!r) return;
            var limit = window.innerHeight - box.offsetHeight - 20, el = stage.querySelector(".gl-v2-pp-viewer");
            if (r.bottom > limit) el.style.transform = "translateY(" + (Math.max(stage.getBoundingClientRect().top + 150, limit - 30) - r.bottom) + "px)";
        }

        function show(p) {
            var same = pin && pin.id === p.id;
            pin = p;
            if (!same) { view = ""; errorText = ""; draft = ""; busy = false; }
            box.dataset.layout = layout();
            box.hidden = false;
            stage.classList.add("has-detail");
            render(); reveal();
        }
        function hide() {
            pin = null; view = ""; errorText = ""; draft = "";
            box.hidden = true; box.innerHTML = "";
            stage.classList.remove("has-detail");
            if (!moving) resetView();
        }
        function go(next) { view = next; errorText = ""; render(); var t = document.getElementById("pk-text"); if (t) t.focus(); }
        function fail(msg) { busy = false; errorText = msg; render(); }

        // ── status ──
        function changeStatus(status, reason, follow) {
            if (busy) return;
            busy = true; errorText = "";
            var target = pin;
            post("statusUrl", { newStatus: status, reason: reason, followUp: follow }).then(function (j) {
                if (!j.ok) { if (pin === target) fail(j.error || "Status wijzigen mislukt."); return; }
                target.status = j.status; target.statusLabel = j.statusLabel; target.statusTone = j.statusTone; target.closed = j.closed;
                busy = false;
                if (pin === target) { view = ""; draft = ""; render(); }
                ctx.onChanged();
                ctx.toast(target.nr + ": " + j.statusLabel);
            }).catch(function () { if (pin === target) fail("Status wijzigen kan enkel met verbinding."); });
        }
        function sendRemark() {
            if (busy) return;
            if (!draft.trim()) { fail("Typ eerst een opmerking."); return; }
            busy = true; errorText = "";
            var target = pin;
            post("remarkUrl", { text: draft.trim() }).then(function (j) {
                if (!j.ok) { if (pin === target) fail(j.error || "Bewaren mislukt."); return; }
                busy = false;
                if (pin === target) { view = ""; draft = ""; render(); }
                ctx.toast("Opmerking bij " + target.nr + " bewaard");
            }).catch(function () { if (pin === target) fail("Bewaren mislukt. Controleer je verbinding. Je tekst blijft staan."); });
        }
        function sendPhotos(files) {
            if (busy || !files.length) return;
            busy = true; errorText = "";
            var target = pin, adapters = window.PuntSnel && window.PuntSnel.adapters;
            var ready = Promise.all(files.map(function (f) { return adapters ? adapters.camera.prepare(f) : f; }));
            render();
            ready.then(function (list) { return post("mediaUrl", {}, list); }).then(function (j) {
                if (!j.ok) { if (pin === target) fail(j.error || "Foto opslaan mislukt."); return; }
                target.photos = j.photos;
                busy = false;
                if (pin === target) render();
                ctx.toast("Foto bij " + target.nr + " bewaard");
            }).catch(function () { if (pin === target) fail("Foto opslaan mislukt. Controleer je verbinding."); });
        }

        // ── verplaatsen ──
        function startMove() {
            var viewer = ctx.viewer(); if (!viewer || !bar) return;
            moving = { pin: pin, page: pin.page || 1, x: pin.x, y: pin.y };
            box.hidden = true; resetView();
            bar.hidden = false;
            stage.classList.add("is-moving");
            ctx.onChanged();   // de gewone pin verdwijnt
            viewer.setMarker({ page: moving.page, x: moving.x, y: moving.y });
        }
        function endMove() {
            var was = moving; moving = null;
            if (bar) bar.hidden = true;
            stage.classList.remove("is-moving");
            var viewer = ctx.viewer(); if (viewer) viewer.setMarker(null);
            ctx.onChanged();
            return was;
        }
        function cancelMove() { if (!moving) return; endMove(); if (pin) show(pin); }
        function moveTo(page, x, y) { if (!moving) return; moved(page, x, y); ctx.viewer().setMarker({ page: page, x: x, y: y }); }
        function moved(page, x, y) { if (moving) { moving.page = page; moving.x = x; moving.y = y; } }
        function confirmMove() {
            if (!moving || busy) return;
            var m = moving, res = ctx.movePin(m.pin, m.page, m.x, m.y);
            if (!res) return;
            busy = true;
            res.then(function (r) {
                busy = false;
                if (!r || !r.ok) return;   // de melding komt van movePin; de pin blijft versleepbaar
                m.pin.page = m.page;
                endMove(); if (pin) show(pin);
            });
        }

        // ── events ──
        box.addEventListener("click", function (e) {
            var b = e.target.closest("[data-act]"); if (!b || !pin) return;
            var act = b.dataset.act;
            if (act === "close") ctx.onClose();
            else if (act === "prev") ctx.onStep(-1);
            else if (act === "next") ctx.onStep(1);
            else if (act === "status" || act === "remark") go(act);
            else if (act === "back") { draft = ""; go(""); }
            else if (act === "move") startMove();
            else if (act === "to") {
                var s = +b.dataset.status;
                if (s === ON_HOLD || s === REJECTED) { pending = s; draft = ""; go("reason"); }
                else changeStatus(s);
            } else if (act === "send-status") {
                var follow = document.getElementById("pk-follow");
                if (pending === REJECTED && !draft.trim()) { fail("Geef een reden voor de aannemer."); return; }
                changeStatus(pending, draft.trim(), follow ? follow.value : "");
            } else if (act === "send-remark") sendRemark();
        });
        box.addEventListener("input", function (e) { if (e.target.id === "pk-text") draft = e.target.value; });
        box.addEventListener("change", function (e) { if (e.target.type === "file") sendPhotos(Array.prototype.slice.call(e.target.files)); });
        var ok = document.getElementById("pk-move-ok"), cancel = document.getElementById("pk-move-cancel");
        if (ok) ok.addEventListener("click", confirmMove);
        if (cancel) cancel.addEventListener("click", cancelMove);
        window.addEventListener("resize", function () { if (pin && !box.hidden) { box.dataset.layout = layout(); position(); } });

        return {
            show: show, hide: hide, position: position,
            movingId: function () { return moving ? moving.pin.id : 0; },
            moveTo: moveTo, moved: moved, cancelMove: cancelMove
        };
    }

    window.PuntKaart = { create: create };
})();
