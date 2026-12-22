// gl-v2 — Punten, lijst (design-handoff 40a) + selectiebalk (40n).
// Echte DataTable (zelfde recept als Leveranciers/Facturen): sortering + paginering van DataTables, paginagrootte uit de
// beschikbare schermhoogte. Filters/zoeken zijn een window.jQuery.fn.dataTable.ext.search op de data-* van de rijen (alle punten van het
// project zijn al geladen); de selectiebalk post naar ProjectsIssues/BulkV2 (status, deadline, aannemer, goedkeuren, verwijderen).
(function () {
    "use strict";
    var root = document.getElementById("gl-v2-pt-root");
    if (!root) return;

    function $(s, c) { return (c || document).querySelector(s); }
    function $$(s, c) { return Array.prototype.slice.call((c || document).querySelectorAll(s)); }

    var tableEl = document.getElementById("datatable-punten");
    var body = $("#pt-body");
    var table = null;
    function allRows() { return table ? table.rows().nodes().toArray() : $$(".gl-v2-pt-row", body); }
    function appliedRows() { return table.rows({ search: "applied" }).nodes().toArray(); }
    var search = $("#pt-search"), searchClear = $("#pt-search-clear");
    var toggle = $("#pt-filters-toggle"), panel = $("#pt-filters-panel"), countBadge = $("#pt-filters-count");
    var chips = $("#pt-chips"), clearBtn = $("#pt-filters-clear");
    var filters = {
        status: { el: $("#pt-f-status"), def: "open", name: "Status" },
        unit: { el: $("#pt-f-unit"), def: "", name: "Eenheid" },
        contractor: { el: $("#pt-f-contractor"), def: "", name: "Aannemer" },
        phase: { el: $("#pt-f-phase"), def: "", name: "Fase" },
        due: { el: $("#pt-f-due"), def: "", name: "Deadline" },
        priority: { el: $("#pt-f-priority"), def: "", name: "Prioriteit" },
        plan: { el: $("#pt-f-plan"), def: "", name: "Op plan" },
        verslag: { el: $("#pt-f-verslag"), def: "", name: "Verslag" }
    };
    var sortKey = "", sortDir = 1;
    // gsm (70n): meerdere statussen tegelijk. Staat dit aan, dan staat het statusfilter zelf op "alle" en bepaalt deze lijst (canonieke status-id's) welke rijen tellen.
    var statusSet = null, keepSet = false;
    // Idem voor Eenheid en Aannemer: meerdere keuzes tegelijk. Dan staat de gewone keuzelijst op "alle" en bepaalt deze lijst welke rijen tellen.
    var multi = { unit: null, contractor: null };
    function isActive(k) { return val(k) !== filters[k].def || !!multi[k]; }
    function activeKeys() { return Object.keys(filters).filter(isActive); }

    function val(k) { var f = filters[k]; return f.el ? f.el.value : f.def; }
    function labelOf(k) {
        var wrap = filters[k].el && filters[k].el.closest("[data-gl-v2-select]");
        // De tekst van de gekozen OPTIE, niet van de trigger: die wordt pas na het change-event bijgewerkt, waardoor het chip-label
        // de vorige keuze ("Alle aannemers") toonde.
        var o = wrap && wrap.querySelector('.gl-v2-select-option[data-value="' + val(k) + '"]');
        var l = wrap && wrap.querySelector(".gl-v2-select-trigger-label");
        return o ? o.textContent.trim() : (l ? l.textContent.trim() : val(k));
    }
    function isoToday() { var d = new Date(); return d.getFullYear() + "-" + ("0" + (d.getMonth() + 1)).slice(-2) + "-" + ("0" + d.getDate()).slice(-2); }
    function isoPlus(days) { var d = new Date(); d.setDate(d.getDate() + days); return d.getFullYear() + "-" + ("0" + (d.getMonth() + 1)).slice(-2) + "-" + ("0" + d.getDate()).slice(-2); }

    function rowVisible(tr, q) {
        var st = val("status");
        if (statusSet) { if (statusSet.indexOf(tr.dataset.status) < 0) return false; }
        else if (st === "open") { if (tr.dataset.closed === "1") return false; }
        else if (st !== "all" && tr.dataset.status !== st) return false;
        if (multi.unit) { if (multi.unit.indexOf(tr.dataset.unit) < 0) return false; }
        else if (val("unit") !== "" && tr.dataset.unit !== val("unit")) return false;
        if (multi.contractor) { if (multi.contractor.indexOf(tr.dataset.contractor) < 0) return false; }
        else if (val("contractor") !== "" && tr.dataset.contractor !== val("contractor")) return false;
        if (val("phase") !== "" && tr.dataset.phase !== val("phase")) return false;
        if (val("priority") !== "" && tr.dataset.priority !== val("priority")) return false;
        if (val("verslag") !== "" && ("," + (tr.dataset.verslagen || "") + ",").indexOf("," + val("verslag") + ",") < 0) return false;
        var pl = val("plan"); if (pl === "yes" && tr.dataset.plan !== "1") return false; if (pl === "no" && tr.dataset.plan === "1") return false;
        var due = val("due"), d = tr.dataset.due || "";
        if (due === "over" && tr.dataset.overdue !== "1") return false;
        if (due === "week" && !(d && d >= isoToday() && d <= isoPlus(6))) return false;
        if (due === "none" && d) return false;
        if (q && tr.dataset.search.indexOf(q) < 0) return false;
        return true;
    }
    window.jQuery.fn.dataTable.ext.search.push(function (settings, data, idx) {
        if (settings.nTable !== tableEl) return true;
        var tr = settings.aoData[idx] && settings.aoData[idx].nTr;
        return tr ? rowVisible(tr, search.value.trim().toLowerCase()) : true;
    });

    function refreshChrome() {
        if (searchClear) searchClear.hidden = !search.value;
        var active = activeKeys();
        countBadge.textContent = active.length; countBadge.hidden = active.length === 0;
        toggle.classList.toggle("has-active", active.length > 0);
        chips.innerHTML = "";
        active.forEach(function (k) {
            var c = document.createElement("button"); c.type = "button"; c.className = "gl-v2-filters-chip";
            c.setAttribute("aria-label", filters[k].name + "-filter verwijderen");
            var t = document.createElement("span"); t.textContent = filters[k].name + ": " + (multi[k] ? multi[k].length + " gekozen" : labelOf(k)); c.appendChild(t);
            var i = document.createElement("i"); i.className = "ph ph-x"; i.setAttribute("aria-hidden", "true"); c.appendChild(i);
            c.addEventListener("click", function () { multi[k] = null; setFilter(k, filters[k].def); apply(); });
            chips.appendChild(c);
        });
        clearBtn.hidden = active.length === 0;
        syncKpis();
    }
    // ── KPI-kaarten als filter (7a): status:N zet het statusfilter, critical = open + prioriteit kritiek; nogmaals klikken wist ──
    function kpiActiveKey() {
        var st = val("status"), pr = val("priority");
        var others = ["unit", "contractor", "phase", "due", "plan", "verslag"].some(isActive);
        if (others) return "";
        if (pr === "3" && st === "open") return "critical";
        if (pr === "" && /^\d+$/.test(st)) return "status:" + st;
        return "";
    }
    function syncKpis() {
        var key = kpiActiveKey();
        $$("[data-kpi-filter]").forEach(function (c) {
            var on = c.dataset.kpiFilter === key;
            c.classList.toggle("is-active", on); c.setAttribute("aria-pressed", on ? "true" : "false");
        });
    }
    function clickKpi(card) {
        var key = card.dataset.kpiFilter, on = kpiActiveKey() === key;
        multi.unit = multi.contractor = null;
        Object.keys(filters).forEach(function (k) { if (val(k) !== filters[k].def) setFilter(k, filters[k].def); });
        apply();
        if (on) return;
        if (key === "critical") setFilter("priority", "3");
        else if (key.indexOf("status:") === 0) setFilter("status", key.slice(7));
    }
    document.addEventListener("click", function (e) { var c = e.target.closest("[data-kpi-filter]"); if (c) clickKpi(c); });
    document.addEventListener("keydown", function (e) {
        if ((e.key === "Enter" || e.key === " ") && e.target.matches && e.target.matches("[data-kpi-filter]")) { e.preventDefault(); clickKpi(e.target); }
    });

    function apply() {
        if (statusSet && !keepSet && val("status") !== "all") statusSet = null;   // het statusfilter is intussen anders gekozen
        ["unit", "contractor"].forEach(function (k) { if (multi[k] && !keepSet && val(k) !== "") multi[k] = null; });
        // verborgen rijen mogen niet geselecteerd blijven
        allRows().forEach(function (tr) {
            if (!rowVisible(tr, search.value.trim().toLowerCase())) { var cb = $(".js-pt-check", tr); if (cb) cb.checked = false; }
        });
        refreshChrome();
        table.draw();
        syncPageLength();
    }

    function setFilter(k, v) {
        var wrap = filters[k].el && filters[k].el.closest("[data-gl-v2-select]");
        var opt = wrap && wrap.querySelector('.gl-v2-select-option[data-value="' + v + '"]');
        if (opt) opt.click();
        else if (filters[k].el) { filters[k].el.value = v; apply(); }
    }

    Object.keys(filters).forEach(function (k) { if (filters[k].el) filters[k].el.addEventListener("change", apply); });
    search.addEventListener("input", apply);
    if (searchClear) searchClear.addEventListener("click", function () { search.value = ""; search.focus(); apply(); });
    toggle.addEventListener("click", function () {
        var open = panel.hidden; panel.hidden = !open;
        toggle.classList.toggle("is-open", open); toggle.setAttribute("aria-expanded", open ? "true" : "false");
        syncPageLength();
    });
    clearBtn.addEventListener("click", function () { multi.unit = multi.contractor = null; Object.keys(filters).forEach(function (k) { if (val(k) !== filters[k].def) setFilter(k, filters[k].def); }); apply(); });

    // ── Rij openen ──
    body.addEventListener("click", function (e) {
        var tr = e.target.closest(".gl-v2-pt-row"); if (!tr) return;
        if (e.target.closest("input, button, a, .gl-v2-menu, .gl-v2-rowact")) return;
        window.location.href = tr.dataset.href;
    });

    // ── Selectie (40n) ──
    var bar = $("#pt-selbar"), checkAll = $("#pt-check-all");
    function selected() { return appliedRows().filter(function (tr) { var cb = $(".js-pt-check", tr); return cb && cb.checked; }); }
    function updateSelection() {
        if (!bar) return;
        var sel = selected();
        allRows().forEach(function (tr) { var cb = $(".js-pt-check", tr); tr.classList.toggle("is-selected", !!(cb && cb.checked)); });
        bar.hidden = sel.length === 0;
        $("#pt-sel-n").textContent = sel.length;
        $$(".js-pt-sel-n", bar).forEach(function (n) { n.textContent = sel.length; });
        if (sel.length === 0) closePops();
        if (checkAll) {
            var vis = appliedRows().length;
            checkAll.checked = vis > 0 && sel.length === vis;
            checkAll.indeterminate = sel.length > 0 && sel.length < vis;
        }
    }
    function notifySelection() { document.dispatchEvent(new CustomEvent("pt:selection")); }
    function clearSelection() { allRows().forEach(function (tr) { var cb = $(".js-pt-check", tr); if (cb) cb.checked = false; }); updateSelection(); notifySelection(); }
    body.addEventListener("change", function (e) { if (e.target.classList.contains("js-pt-check")) updateSelection(); });
    if (checkAll) checkAll.addEventListener("change", function () {
        appliedRows().forEach(function (tr) { var cb = $(".js-pt-check", tr); if (cb) cb.checked = checkAll.checked; });
        updateSelection();
    });
    var selClear = $("#pt-sel-clear");
    if (selClear) selClear.addEventListener("click", clearSelection);

    function closePops() { $$(".gl-v2-pt-pop").forEach(function (p) { p.hidden = true; }); $$(".js-pt-pop").forEach(function (b) { b.classList.remove("is-open"); }); }
    document.addEventListener("click", function (e) {
        var open = e.target.closest(".js-pt-pop");
        if (open) {
            var p = document.getElementById(open.dataset.pop), wasOpen = !p.hidden;
            closePops(); if (!wasOpen) { p.hidden = false; open.classList.add("is-open"); }
            return;
        }
        if (e.target.closest(".js-pt-pop-close")) { closePops(); return; }
        if (!e.target.closest(".gl-v2-pt-pop") && !e.target.closest(".gl-v2-datepicker-panel")) closePops();
    });

    function submitBulk(op, extra) {
        var ids = selected().map(function (tr) { return tr.dataset.id; });
        if (!ids.length) return;
        $("#pt-bulk-op").value = op;
        $("#pt-bulk-status").value = extra.status || ""; $("#pt-bulk-due").value = extra.due || ""; $("#pt-bulk-contractor").value = extra.contractor || ""; $("#pt-bulk-verslag").value = extra.verslag || ""; $("#pt-bulk-reason").value = extra.reason || ""; $("#pt-bulk-follow").value = extra.follow || "";
        var holder = $("#pt-bulk-ids"); holder.innerHTML = "";
        ids.forEach(function (id) { var i = document.createElement("input"); i.type = "hidden"; i.name = "issueIds"; i.value = id; holder.appendChild(i); });
        $("#pt-bulk-form").submit();
    }
    if (bar) {
        bar.addEventListener("click", function (e) {
            var b = e.target.closest("[data-op]"); if (!b) return;
            var op = b.dataset.op;
            if (op === "approve") submitBulk("approve", {});
            else if (op === "send") {
                var q = selected().map(function (tr) { return "ids=" + tr.dataset.id; }).join("&");
                window.location.href = (root.dataset.sendUrl || "") + (q ? "?" + q : "");
            }
            else if (op === "status") submitBulk("status", { status: b.dataset.status });
            else if (op === "contractor") submitBulk("contractor", { contractor: b.dataset.contractor });
            else if (op === "verslag") submitBulk("verslag", { verslag: b.dataset.verslag });
            else if (op === "reject") {
                var rwhy = $("#pt-reject-reason"), rerr = $("#pt-reject-error");
                if (!rwhy.value.trim()) { if (rerr) rerr.hidden = false; rwhy.focus(); return; }
                if (rerr) rerr.hidden = true;
                submitBulk("status", { status: "6", reason: rwhy.value.trim() });
            }
            else if (op === "hold") {
                var why = $("#pt-hold-reason"), err = $("#pt-hold-error");
                if (!why.value.trim()) { if (err) err.hidden = false; why.focus(); return; }
                if (err) err.hidden = true;
                submitBulk("hold", { reason: why.value.trim(), follow: $("#pt-hold-follow").value });
            }
            else if (op === "deadline") { var d = $("#pt-due-input").value; if (d) submitBulk("deadline", { due: d }); }
        });
        var del = $("#pt-sel-delete");
        if (del) del.addEventListener("click", function () {
            var n = selected().length;
            var m = document.getElementById("pt-delete-modal"); if (!m || !window.bootstrap) return;
            m.dataset.bulk = "1";
            $(".gl-v2-modal-title", m).textContent = n + " punten verwijderen?";
            m.querySelector("form").action = $("#pt-bulk-form").action;
            m.querySelectorAll("input[data-pt]").forEach(function (i) { i.remove(); });
            $(".gl-v2-modal-desc", m).textContent = "De geselecteerde punten worden definitief verwijderd, met foto's en historiek.";
            var f = m.querySelector("form");
            [["op", "delete"]].concat(selected().map(function (tr) { return ["issueIds", tr.dataset.id]; })).forEach(function (kv) {
                var i = document.createElement("input"); i.type = "hidden"; i.name = kv[0]; i.value = kv[1]; i.setAttribute("data-pt", ""); f.appendChild(i);
            });
            window.bootstrap.Modal.getOrCreateInstance(m).show();
        });
    }

    // ── Eén punt verwijderen ──
    var delModal = document.getElementById("pt-delete-modal");
    document.addEventListener("click", function (e) {
        var d = e.target.closest(".js-pt-delete"); if (!d || !delModal || !window.bootstrap) return;
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
        var f = delModal.querySelector("form");
        f.querySelectorAll("input[data-pt]").forEach(function (i) { i.remove(); });
        f.action = f.dataset.singleAction.replace(/\/\d+$/, "/" + d.dataset.id);
        $(".gl-v2-modal-title", delModal).textContent = "Punt verwijderen?";
        $(".gl-v2-modal-desc", delModal).textContent = d.dataset.title + " wordt definitief verwijderd, met foto's en historiek.";
        window.bootstrap.Modal.getOrCreateInstance(delModal).show();
    });
    if (delModal) { var df = delModal.querySelector("form"); df.dataset.singleAction = df.action; }

    // ── Afdrukken: de modal (gl-v2-punten-print.js, design 40u) leest de lijst via dit kleine publieke vlak ──
    window.GlV2PuntenList = {
        applied: function () { return table ? appliedRows() : []; },
        all: function () { return table ? allRows() : []; },
        checked: function () { return table ? selected() : []; },
        statusFilter: function () { return val("status"); },
        // Voor de tabletlijst (gl-v2-punten-tablet.js): gefilterde rijen in de huidige volgorde, filters, sortering en selectie.
        ordered: function () { return table ? table.rows({ search: "applied", order: "current" }).nodes().toArray() : []; },
        value: val,
        setFilter: function (k, v) { if (val(k) !== v) setFilter(k, v); },
        statusSet: function () { return statusSet ? statusSet.slice() : null; },
        setStatusSet: function (arr) {
            statusSet = arr && arr.length ? arr.map(String) : null;
            keepSet = true;
            try { if (statusSet && val("status") !== "all") setFilter("status", "all"); else apply(); } finally { keepSet = false; }
        },
        // meerdere keuzes voor Eenheid / Aannemer ("0" = zonder aannemer, "Algemeen" bij eenheden); null = geen
        multi: function (k) { return multi[k] ? multi[k].slice() : null; },
        setMulti: function (k, arr) {
            arr = (arr || []).map(String);
            var wrap = filters[k].el && filters[k].el.closest("[data-gl-v2-select]");
            var hasOpt = function (v) { return !!(wrap && wrap.querySelector('.gl-v2-select-option[data-value="' + v + '"]')); };
            keepSet = true;
            try {
                if (!arr.length) { multi[k] = null; setFilter(k, ""); apply(); }
                else if (arr.length === 1 && hasOpt(arr[0])) { multi[k] = null; setFilter(k, arr[0]); apply(); }
                else { multi[k] = arr; if (val(k) !== "") setFilter(k, ""); apply(); }
            } finally { keepSet = false; }
        },
        // aantal filters dat afwijkt van de standaard (een lijst statussen telt als één)
        activeCount: function () { return activeKeys().length; },
        isFiltered: function () { return !!search.value || activeKeys().length > 0; },
        reset: function () { search.value = ""; statusSet = null; multi.unit = multi.contractor = null; Object.keys(filters).forEach(function (k) { if (val(k) !== filters[k].def) setFilter(k, filters[k].def); }); apply(); },
        sort: function (column, dir) { if (table) table.order([[column, dir]]).draw(); },
        check: function (ids, on) {
            allRows().forEach(function (tr) { var cb = $(".js-pt-check", tr); if (cb && ids.indexOf(tr.dataset.id) >= 0) cb.checked = on; });
            updateSelection(); notifySelection();
        },
        clearSelection: clearSelection,
        // "Status open · Verslag werfbezoek nr. 14": de filters die nu aanstaan, voor de ondertitel van de modal
        filtersText: function () {
            return activeKeys()
                .map(function (k) { return k === "status" && statusSet ? "Status " + statusSet.length + " statussen" : multi[k] ? filters[k].name + " " + multi[k].length + " gekozen" : filters[k].name + " " + labelOf(k).toLowerCase(); }).join(" · ");
        }
    };

    // ── DataTable + paginagrootte uit de beschikbare hoogte (zelfde rekenwerk als Leveranciers/Facturen) ──
    var card = $(".gl-v2-pt-card");
    table = new DataTable("#datatable-punten", {
        order: [[1, "desc"]],
        autoWidth: false,
        columnDefs: [{ targets: [0, 8], orderable: false, searchable: false }],
        layout: { topStart: { buttons: [] } },
        language: {
            zeroRecords: "Geen punten gevonden met deze filters.", emptyTable: "Nog geen punten in dit project.",
            paginate: { previous: "‹", next: "›" },
            aria: { sortAscending: ": oplopend sorteren", sortDescending: ": aflopend sorteren" }
        },
        infoCallback: function (settings, start, end, max, total) {
            if (total === 0) return "0 punten";
            return (end - start + 1) + " van " + total + " punten" + (total !== max ? " · gefilterd" : "");
        }
    });
    var dtSearch = document.querySelector(".dt-search"); if (dtSearch) dtSearch.style.display = "none";
    table.on("draw", function () { updateSelection(); });

    var ROW_HEIGHT = 55; // in sync met gl-v2-projecten-punten.css tbody td { height + rand }
    function syncPageLength() {
        if (!table) return;
        var contentEl = document.querySelector(".gl-v2-content"), thead = $("#datatable-punten thead"), dtc = tableEl.closest(".dt-container");
        if (!contentEl || !thead || !dtc || !card) return;
        var footer = dtc.querySelector(".dt-layout-row:last-child");
        var cs = getComputedStyle(contentEl);
        var top = card.getBoundingClientRect().top - contentEl.getBoundingClientRect().top + contentEl.scrollTop;
        var available = contentEl.clientHeight - (parseFloat(cs.paddingBottom) || 0) - top - thead.offsetHeight - (footer ? footer.offsetHeight + 4 : 52) - 8;
        var maxRows = Math.max(Math.floor(available / ROW_HEIGHT), 5);
        var n = table.rows({ search: "applied" }).count();
        var len = n ? Math.min(maxRows, Math.max(n, 5)) : maxRows;
        if (table.page.len() !== len) table.page.len(len).draw(false);
    }
    var resizeTimer = null;
    window.addEventListener("resize", function () { clearTimeout(resizeTimer); resizeTimer = setTimeout(syncPageLength, 150); });

    // Filters, zoekterm, sortering en pagina onthouden (projectbrede module gl-v2-table-state.js).
    var tableState = window.GlV2TableState ? window.GlV2TableState.attach({
        table: table,
        collect: function () {
            var f = {}; Object.keys(filters).forEach(function (k) { if (val(k) !== filters[k].def) f[k] = val(k); });
            return { q: search.value, f: f, ss: statusSet, ms: { unit: multi.unit, contractor: multi.contractor } };
        },
        restore: function (s) {
            if (s.q) search.value = s.q;
            statusSet = s.ss && s.ss.length ? s.ss : null;
            multi.unit = s.ms && s.ms.unit && s.ms.unit.length ? s.ms.unit : null;
            multi.contractor = s.ms && s.ms.contractor && s.ms.contractor.length ? s.ms.contractor : null;
            keepSet = true;
            try { Object.keys(s.f || {}).forEach(function (k) { if (filters[k] && filters[k].el) setFilter(k, s.f[k]); }); } finally { keepSet = false; }
        }
    }) : null;
    refreshChrome();
    table.draw();
    syncPageLength();
    if (tableState) tableState.finish();
    if (card) card.classList.add("is-ready");
})();
