// gl-v2 — Punten, lijst op tablet (design-handoff 70k/70l/70m), 768–1399.98px.
// Geen eigen data: leest de data-* van de rijen van #datatable-punten (gefilterd en gesorteerd door gl-v2-projecten-punten.js)
// en praat met die pagina via window.GlV2PuntenList. Onderdelen: statusfilters met aantal, regel "gemeld uitgevoerd",
// rijen op twee regels (tik = zijpaneel, lang drukken = selecteren), groeperen, verder laden bij scrollen, selectiekop.
(function () {
    "use strict";
    var root = document.getElementById("gl-v2-pt-root");
    var api = window.GlV2PuntenList;
    var listEl = document.getElementById("pttb-list");
    if (!root || !api || !listEl || !window.jQuery) return;

    function $(s, c) { return (c || document).querySelector(s); }
    function $$(s, c) { return Array.prototype.slice.call((c || document).querySelectorAll(s)); }
    function esc(t) { var d = document.createElement("div"); d.textContent = t == null ? "" : t; return d.innerHTML.replace(/"/g, "&quot;"); }
    function store(k, v) { try { if (v === undefined) return sessionStorage.getItem(k); sessionStorage.setItem(k, v); } catch (e) { return null; } }

    var tablet = window.matchMedia("(min-width: 768px) and (max-width: 1399.98px)");
    var canWrite = root.dataset.canWrite === "1";
    var projectId = root.dataset.projectId || "0";
    var KEY_GROUP = "pttb-group-" + projectId, KEY_LATER = "pttb-later-" + projectId;
    var PAGE = 30, shown = PAGE;
    var group = store(KEY_GROUP) || "";
    var collapsed = {};
    var GROUPS = { "": "geen", contractor: "Aannemer", unit: "Lot", status: "Status" };

    function title(tr) { var t = $(".gl-v2-pt-title-main", tr); return t ? t.textContent.trim() : ""; }
    function isChecked(tr) { var cb = $(".js-pt-check", tr); return !!(cb && cb.checked); }
    function rowById(id) { return api.all().filter(function (tr) { return tr.dataset.id === String(id); })[0]; }
    function selecting() { return api.checked().length > 0; }
    function badge(tr) { var b = $(".gl-v2-badge", tr); return b ? b.outerHTML : ""; }

    // ── Statusfilters met aantal (70k) ──
    var CHIPS = [
        { key: "open", label: "Open", status: "open", test: function (d) { return d.closed !== "1"; }, always: true },
        { key: "11", label: "Te controleren", status: "11", tone: "check", test: function (d) { return d.status === "11"; } },
        { key: "8", label: "Concept", status: "8", tone: "muted", test: function (d) { return d.status === "8"; } },
        { key: "9", label: "Ter goedkeuring", status: "9", tone: "gold", test: function (d) { return d.status === "9"; } },
        { key: "10", label: "Bij aannemers", status: "10", tone: "info", test: function (d) { return d.status === "10"; } },
        { key: "13", label: "Goedgekeurd", extra: " · gaat vanavond mee", status: "13", tone: "soft", test: function (d) { return d.status === "13"; } },
        { key: "over", label: "Over deadline", status: "open", due: "over", tone: "danger", test: function (d) { return d.overdue === "1"; } },
        { key: "5", label: "Afgesloten", status: "5", tone: "dark", test: function (d) { return d.status === "5"; } }
    ];
    var chipsEl = document.getElementById("pttb-chips");
    function activeChip() {
        if (api.value("due") === "over" && api.value("status") === "open") return "over";
        return api.value("due") === "" ? api.value("status") : "";
    }
    function renderChips() {
        var rows = api.all(), active = activeChip();
        chipsEl.innerHTML = CHIPS.map(function (c) {
            var n = rows.filter(function (tr) { return c.test(tr.dataset); }).length;
            if (!n && !c.always && active !== c.key) return "";
            return '<button type="button" class="gl-v2-pttb-chip' + (c.tone ? " is-" + c.tone : "") + (active === c.key ? " is-active" : "") + '" data-chip="' + c.key + '" aria-pressed="' + (active === c.key) + '">' +
                (c.tone ? '<i aria-hidden="true"></i>' : "") + '<span>' + c.label + (c.extra ? '<em>' + c.extra + '</em>' : "") + '</span><b>' + n + '</b></button>';
        }).join("");
    }
    chipsEl.addEventListener("click", function (e) {
        var b = e.target.closest("[data-chip]"); if (!b) return;
        var c = CHIPS.filter(function (x) { return x.key === b.dataset.chip; })[0];
        var off = activeChip() === c.key;   // nogmaals tikken = terug naar Open
        api.setFilter("due", off ? "" : (c.due || ""));
        api.setFilter("status", off ? "open" : c.status);
    });

    // ── "Wat jij moet doen": gemeld uitgevoerd ──
    var todoEl = document.getElementById("pttb-todo");
    function renderTodo() {
        var rows = api.all().filter(function (tr) { return tr.dataset.status === "11"; });
        var ids = rows.map(function (tr) { return tr.dataset.id; }).join(",");
        todoEl.hidden = !rows.length || store(KEY_LATER) === ids;
        if (todoEl.hidden) return;
        var one = rows.length === 1 ? rows[0] : null;
        $("#pttb-todo-text").innerHTML = one
            ? '<b>1 punt gemeld uitgevoerd</b>' + (one.dataset.contractorname ? " door " + esc(one.dataset.contractorname) : "") + " · " + esc(title(one))
            : '<b>' + rows.length + ' punten gemeld uitgevoerd</b> · controleren en afsluiten';
        todoEl.dataset.ids = ids;
        todoEl.dataset.href = one ? one.dataset.href : "";
    }
    $("#pttb-todo-later").addEventListener("click", function () { store(KEY_LATER, todoEl.dataset.ids); todoEl.hidden = true; });
    $("#pttb-todo-check").addEventListener("click", function () {
        if (todoEl.dataset.href) { window.location.href = todoEl.dataset.href; return; }
        api.setFilter("due", ""); api.setFilter("status", "11");
    });

    // ── Rijen ──
    function rowHtml(tr) {
        var d = tr.dataset;
        var parts = [];
        if (group !== "unit") parts.push('<em>' + esc(d.unitname) + '</em>');
        if (d.zone) parts.push(esc(d.zone));
        if (d.phaselabel) parts.push(esc(d.phaselabel));
        if (group !== "contractor" && d.contractorname) parts.push('<em>' + esc(d.contractorname) + '</em>');
        var tag = $(".gl-v2-pt-tag:not(.is-plan)", tr);
        var sel = isChecked(tr);
        return '<div class="gl-v2-pttb-row' + (sel ? " is-selected" : "") + (d.closed === "1" ? " is-closed" : "") + '" data-id="' + d.id + '" role="button" tabindex="0">' +
            ((selecting() || group) && canWrite ? '<span class="gl-v2-pttb-box' + (sel ? " is-on" : "") + '" data-box aria-hidden="true"><i class="ph ph-check"></i></span>' : "") +
            '<span class="gl-v2-pttb-main"><span class="gl-v2-pttb-title"><b>' + esc(title(tr)) + '</b>' + (tag ? tag.outerHTML : "") + '</span>' +
            '<span class="gl-v2-pttb-sub">' + parts.join(" · ") + '</span></span>' +
            '<span class="gl-v2-pttb-status">' + badge(tr) + '</span>' +
            '<span class="gl-v2-pttb-due' + (d.overdue === "1" ? " is-overdue" : "") + '">' + esc(d.duelabel || "—") + '</span></div>';
    }
    function groupName(tr) {
        if (group === "contractor") return tr.dataset.contractorname || "Geen aannemer";
        if (group === "unit") return tr.dataset.unitname || "Algemeen";
        var b = $(".gl-v2-badge", tr); return b ? b.textContent.trim() : "";
    }
    function grouped(rows) {
        var map = {}, order = [];
        rows.forEach(function (tr) { var n = groupName(tr); if (!map[n]) { map[n] = []; order.push(n); } map[n].push(tr); });
        // grootste groep eerst (70m)
        order.sort(function (a, b) { return map[b].length - map[a].length || a.localeCompare(b, "nl", { numeric: true }); });
        return order.map(function (n) { return { name: n, rows: map[n] }; });
    }
    function render() {
        if (!tablet.matches) { listEl.innerHTML = ""; closeSide(); syncHead(); return; }
        renderChips(); renderTodo();
        var rows = api.ordered();
        if (!rows.length) listEl.innerHTML = '<p class="gl-v2-pttb-empty">Geen punten gevonden met deze filters.</p>';
        else if (!group) listEl.innerHTML = rows.slice(0, shown).map(rowHtml).join("");
        else {
            var left = shown;
            listEl.innerHTML = grouped(rows).map(function (g) {
                var over = g.rows.filter(function (tr) { return tr.dataset.overdue === "1"; }).length;
                var n = g.rows.filter(isChecked).length;
                var closed = !!collapsed[g.name];
                var body = "";
                if (!closed && left > 0) { body = g.rows.slice(0, left).map(rowHtml).join(""); left -= Math.min(left, g.rows.length); }
                return '<div class="gl-v2-pttb-group" data-group="' + esc(g.name) + '">' +
                    (canWrite ? '<button type="button" class="gl-v2-pttb-box' + (n === g.rows.length ? " is-on" : n ? " is-some" : "") + '" data-groupbox aria-label="Alle punten van ' + esc(g.name) + ' kiezen"><i class="ph ph-check" aria-hidden="true"></i></button>' : "") +
                    '<button type="button" class="gl-v2-pttb-grouphead" data-grouptoggle aria-expanded="' + !closed + '"><span><b>' + esc(g.name) + '</b><small>' + g.rows.length + (g.rows.length === 1 ? " punt" : " punten") +
                    (over ? ' · <em>' + over + ' over deadline</em>' : "") + '</small></span><i class="ph ph-caret-' + (closed ? "right" : "down") + '" aria-hidden="true"></i></button></div>' + body;
            }).join("");
        }
        more.hidden = rows.length <= shown;
        var filters = api.filtersText();
        var open = api.value("status") === "open";
        $("#pttb-foot-text").textContent = rows.length + " van " + api.all().length + " punten" +
            (open || filters ? " · filter: " + [open ? "open" : "", filters].filter(Boolean).join(" · ") : "");
        $("#pttb-foot-clear").hidden = !api.isFiltered();
        syncHead();
    }
    $("#pttb-foot-clear").addEventListener("click", function () { api.reset(); });

    // Geen paginering: verder laden zodra het einde in beeld komt.
    var more = document.getElementById("pttb-more");
    if (window.IntersectionObserver) new IntersectionObserver(function (entries) {
        if (entries[0].isIntersecting && !more.hidden && tablet.matches) { shown += PAGE; render(); }
    }).observe(more);
    more.addEventListener("click", function () { shown += PAGE; render(); });

    // ── Tik = zijpaneel, lang drukken = selecteren ──
    var pressTimer = null, longPressed = false, startX = 0, startY = 0;
    function cancelPress() { clearTimeout(pressTimer); }
    listEl.addEventListener("pointerdown", function (e) {
        var row = e.target.closest(".gl-v2-pttb-row"); longPressed = false;
        if (!row || !canWrite) return;
        startX = e.clientX; startY = e.clientY;
        pressTimer = setTimeout(function () { longPressed = true; api.check([row.dataset.id], true); if (navigator.vibrate) navigator.vibrate(10); }, 500);
    });
    listEl.addEventListener("pointermove", function (e) { if (Math.abs(e.clientX - startX) > 10 || Math.abs(e.clientY - startY) > 10) cancelPress(); });
    ["pointerup", "pointercancel", "pointerleave"].forEach(function (ev) { listEl.addEventListener(ev, cancelPress); });
    listEl.addEventListener("contextmenu", function (e) { if (e.target.closest(".gl-v2-pttb-row")) e.preventDefault(); });
    listEl.addEventListener("click", function (e) {
        var head = e.target.closest(".gl-v2-pttb-group");
        if (head) {
            var name = head.dataset.group;
            if (e.target.closest("[data-groupbox]")) {
                var rows = grouped(api.ordered()).filter(function (g) { return g.name === name; })[0].rows;
                api.check(rows.map(function (tr) { return tr.dataset.id; }), !rows.every(isChecked));
            } else { collapsed[name] = !collapsed[name]; render(); }
            return;
        }
        var row = e.target.closest(".gl-v2-pttb-row"); if (!row) return;
        if (longPressed) { longPressed = false; return; }
        if (canWrite && (selecting() || e.target.closest("[data-box]"))) { api.check([row.dataset.id], !isChecked(rowById(row.dataset.id))); return; }
        openSide(row.dataset.id);
    });
    listEl.addEventListener("keydown", function (e) {
        if ((e.key === "Enter" || e.key === " ") && e.target.classList.contains("gl-v2-pttb-row")) { e.preventDefault(); e.target.click(); }
    });

    // ── Zijpaneel (71e): foto's, Op plan, Status, Openen ──
    var side = document.getElementById("pttb-side"), scrim = document.getElementById("pttb-side-scrim");
    var sideId = null;
    function closeSide() { sideId = null; side.hidden = true; scrim.hidden = true; }
    function openSide(id) {
        var tr = rowById(id); if (!tr) return;
        var d = tr.dataset;
        sideId = String(id);
        $("#pttb-side-nr").textContent = "#" + d.nr;
        $("#pttb-side-title").textContent = title(tr);
        $("#pttb-side-sub").textContent = [d.unitname, d.zone, d.phaselabel, d.contractorname].filter(Boolean).join(" · ");
        $("#pttb-side-badge").innerHTML = badge(tr);
        var due = $("#pttb-side-due");
        due.textContent = d.duelabel ? "Deadline " + d.duelabel : "Geen deadline";
        due.classList.toggle("is-overdue", d.overdue === "1");
        $("#pttb-side-desc").textContent = "";
        $("#pttb-side-photos").innerHTML = d.photo ? '<img src="' + esc(d.photo) + '" alt="">' : "";
        $("#pttb-side-open").href = d.href;
        var plan = $("#pttb-side-plan");
        plan.hidden = d.plan !== "1";
        plan.href = (root.dataset.planUrl || "") + (String(root.dataset.planUrl).indexOf("?") < 0 ? "?" : "&") + "issue=" + id;
        var edit = $("#pttb-side-edit"); if (edit) edit.dataset.id = id;
        var statusBtn = $("#pttb-side-status-btn");
        if (statusBtn) {
            var next = [];
            try { next = JSON.parse(d.next || "[]"); } catch (e) { next = []; }
            statusBtn.hidden = !next.length;
            $("#pttb-side-status").hidden = true;
            $("#pttb-side-reason").hidden = true;
            $("#pttb-side-status-list").innerHTML = next.map(function (s) { return '<button type="button" class="gl-v2-btn gl-v2-btn-secondary" data-next="' + s.s + '">' + esc(s.l) + '</button>'; }).join("");
        }
        side.hidden = false; scrim.hidden = false;
        fetch((root.dataset.editDataUrl || "").replace(/\/0(\?|$)/, "/" + id + "$1"), { headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error(); return r.json(); })
            .then(function (data) {
                if (sideId !== String(id)) return;
                $("#pttb-side-desc").textContent = data.description || "";
                $("#pttb-side-photos").innerHTML = (data.media || []).map(function (m) { return '<a href="' + esc(m.url) + '" target="_blank" rel="noopener"><img src="' + esc(m.url) + '" alt="Foto bij dit punt"></a>'; }).join("");
            })
            .catch(function () { /* de kerngegevens staan er al; "Openen" toont de rest */ });
    }
    scrim.addEventListener("click", closeSide);
    $("#pttb-side-close").addEventListener("click", closeSide);
    document.addEventListener("keydown", function (e) { if (e.key === "Escape" && !side.hidden) closeSide(); });
    var editBtn = $("#pttb-side-edit");
    if (editBtn) editBtn.addEventListener("click", function () { side.hidden = true; scrim.hidden = true; });

    var statusBtn = $("#pttb-side-status-btn"), pending = null;
    function setStatus(status, reason) {
        var body = new URLSearchParams();
        body.set("newStatus", status);
        if (reason) body.set("reason", reason);
        var token = $("#pt-print-form input[name='__RequestVerificationToken']");
        body.set("__RequestVerificationToken", token ? token.value : "");
        fetch((root.dataset.statusUrl || "").replace(/\/0(\?|$)/, "/" + sideId + "$1"), { method: "POST", headers: { "X-Requested-With": "XMLHttpRequest" }, body: body })
            .then(function (r) { if (!r.ok) throw new Error(); return r.json(); })
            .then(function (res) {
                if (!res.ok) throw new Error(res.error);
                window.location.reload();   // tellers, filters en rij komen weer van de server
            })
            .catch(function (err) {
                if (window.GlV2Toast) window.GlV2Toast.show({ tone: "danger", title: "Status niet gewijzigd", body: err.message || "Probeer opnieuw." });
            });
    }
    if (statusBtn) {
        statusBtn.addEventListener("click", function () { var box = $("#pttb-side-status"); box.hidden = !box.hidden; });
        $("#pttb-side-status-list").addEventListener("click", function (e) {
            var b = e.target.closest("[data-next]"); if (!b) return;
            pending = b.dataset.next;
            // Afwijzen (6) en In de wacht (12) vragen een reden.
            if (pending === "6" || pending === "12") { $("#pttb-side-reason").hidden = false; $("#pttb-side-reason-input").focus(); return; }
            setStatus(pending);
        });
        $("#pttb-side-reason-ok").addEventListener("click", function () {
            var input = $("#pttb-side-reason-input");
            if (!input.value.trim()) { input.focus(); return; }
            setStatus(pending, input.value.trim());
        });
    }

    // ── Selectiekop (71d) bovenop de gewone kop ──
    var selHead = document.getElementById("pttb-selhead");
    var topbar = $(".gl-v2-topbar");
    if (selHead && topbar) topbar.appendChild(selHead);
    function syncHead() {
        var sel = tablet.matches ? api.checked() : [];
        document.documentElement.classList.toggle("pttb-selecting", sel.length > 0);
        if (!selHead) return;
        selHead.hidden = sel.length === 0;
        if (!sel.length) { var bar = $("#pt-selbar"); if (bar) bar.classList.remove("is-more"); return; }
        $("#pttb-selhead-n").textContent = sel.length + " geselecteerd";
        var names = sel.map(function (tr) { return tr.dataset.contractorname || "Geen aannemer"; });
        var same = names.every(function (n) { return n === names[0]; });
        $("#pttb-selhead-sub").textContent = "Punten" + (same ? " · " + names[0] : "");
        $("#pttb-selhead-all").textContent = "Alle " + api.ordered().length;
    }
    if (selHead) {
        $("#pttb-selhead-close").addEventListener("click", function () { api.clearSelection(); });
        $("#pttb-selhead-all").addEventListener("click", function () { api.check(api.ordered().map(function (tr) { return tr.dataset.id; }), true); });
    }

    // Herinnering / Afdrukken / Meer (selectiekop en selectiebalk)
    document.addEventListener("click", function (e) {
        var b = e.target.closest("[data-pttb]"); if (!b) return;
        var what = b.dataset.pttb;
        if (what === "print") { var p = document.getElementById("pt-print"); if (p) { e.stopPropagation(); p.click(); } return; }
        if (what === "more") { document.getElementById("pt-selbar").classList.toggle("is-more"); return; }
        if (what === "remind") {
            var modal = document.getElementById("pt-remind-modal"), sel = api.checked();
            if (!modal || !sel.length || !window.bootstrap) return;
            var form = $("form", modal);
            $$("input[name='issueIds']", form).forEach(function (i) { i.remove(); });
            sel.forEach(function (tr) { var i = document.createElement("input"); i.type = "hidden"; i.name = "issueIds"; i.value = tr.dataset.id; form.appendChild(i); });
            $(".gl-v2-modal-title", modal).textContent = "Herinnering sturen voor " + sel.length + (sel.length === 1 ? " punt?" : " punten?");
            window.bootstrap.Modal.getOrCreateInstance(modal).show();
        }
    });

    // ── Groeperen en sorteren ──
    function syncGroupLabel() {
        $("#pttb-group-label").textContent = "Groeperen: " + GROUPS[group];
        $$("[data-pttb-group]").forEach(function (b) { b.classList.toggle("is-active", b.getAttribute("data-pttb-group") === group); });
    }
    document.addEventListener("click", function (e) {
        var g = e.target.closest("[data-pttb-group]");
        if (g) {
            group = g.getAttribute("data-pttb-group"); store(KEY_GROUP, group); collapsed = {}; shown = PAGE;
            if (window.GlV2Menu) window.GlV2Menu.closeAll();
            syncGroupLabel(); render(); return;
        }
        var s = e.target.closest("[data-pttb-sort]");
        if (s) {
            var v = s.getAttribute("data-pttb-sort").split(":");
            if (window.GlV2Menu) window.GlV2Menu.closeAll();
            shown = PAGE;
            api.sort(parseInt(v[0], 10), v[1]);
        }
    });

    window.jQuery("#datatable-punten").on("draw.dt", render);
    document.addEventListener("pt:selection", render);
    if (tablet.addEventListener) tablet.addEventListener("change", render);
    syncGroupLabel();
    render();
})();
