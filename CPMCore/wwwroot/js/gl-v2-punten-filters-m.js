// gl-v2 — Punten · Lijst op gsm (design-handoff 70n, zoals 64c/64d): zoekveld + filterknop in de plakkende gereedschapsband, statuspillen met aantal,
// tellerregel, een zoekmodus die alle statussen doorzoekt en een filterblad van onderen met tegels, een tweede niveau (eenheid, aannemer,
// deadline) en sorteren. Alle filterwaarden blijven in de gewone filterkaart en tabel (window.GlV2PuntenList uit gl-v2-projecten-punten.js);
// dit bestand is enkel de gsm-weergave daarvan.
(function () {
    "use strict";
    var root = document.getElementById("gl-v2-pt-root"), tool = document.getElementById("ptm-tool"), L = window.GlV2PuntenList;
    if (!root || !tool || !L) return;
    function $(s, c) { return (c || document).querySelector(s); }
    function $$(s, c) { return Array.prototype.slice.call((c || document).querySelectorAll(s)); }
    function esc(t) { var d = document.createElement("div"); d.textContent = t == null ? "" : t; return d.innerHTML; }

    var searchM = $("#ptm-search"), searchD = $("#pt-search"), clearM = $("#ptm-search-x");
    var chipsEl = $("#ptm-chips"), countText = $("#ptm-count-text"), countClear = $("#ptm-count-clear"), sortBtn = $("#ptm-sort-btn"), sortLabel = $("#ptm-sort-label");
    var filtersBtn = $("#ptm-filters"), filtersN = $("#ptm-filters-n");

    // status-id → naam en kleur (zelfde kleuren als de pins op plan)
    var STATUS = {
        "8": { l: "Concept", c: "#9aa898" }, "9": { l: "Ter goedkeuring", c: "#C9A96E" }, "13": { l: "Goedgekeurd", c: "#8FBF8A" },
        "10": { l: "Doorgestuurd", c: "#3E6FB0" }, "11": { l: "Gemeld uitgevoerd", c: "#5E9E6E" }, "12": { l: "In de wacht", c: "#9aa898" },
        "6": { l: "Afgewezen", c: "#8B2A2A" }, "5": { l: "Afgesloten", c: "#00532D" }
    };
    var TILE_ORDER = ["8", "9", "10", "13", "12", "11", "5", "6"];   // 2 × 4 tegels zoals in het ontwerp
    var ALL_STATUS = Object.keys(STATUS);
    var OPEN_SET = ["8", "9", "13", "10", "11", "12", "6"];   // alles behalve afgesloten
    // andere filters dan status/eenheid/aannemer/deadline (staan enkel in de gewone filterkaart; wel als pil met × te wissen)
    var OTHER = ["phase", "priority", "plan", "verslag"];
    var DUE = { over: "Over deadline", week: "Deze week", none: "Zonder deadline" };
    var SORTS = { "1:desc": "Nieuwste", "7:asc": "Deadline", "2:asc": "Lot" };
    var SORT_LABEL = { "1:desc": "nieuwste", "1:asc": "oudste", "7:asc": "deadline", "6:asc": "status", "5:asc": "aannemer", "2:asc": "lot" };
    var sortNow = "1:desc";

    function rows() { return L.all(); }
    function countStatus(k) { return rows().filter(function (tr) { return tr.dataset.status === k; }).length; }
    function countOpen() { return rows().filter(function (tr) { return tr.dataset.closed !== "1"; }).length; }
    function countOver() { return rows().filter(function (tr) { return tr.dataset.closed !== "1" && tr.dataset.overdue === "1"; }).length; }
    function plural(n) { return n === 1 ? "punt" : "punten"; }

    // ── toestand ──
    function same(a, b) { return a.length === b.length && a.every(function (x) { return b.indexOf(x) >= 0; }); }
    function statusState() {
        var set = L.statusSet();
        if (set) return { type: "set", set: set };
        var v = L.value("status");
        return v === "open" ? { type: "open" } : v === "all" ? { type: "all" } : { type: "one", v: v };
    }
    function currentSel() {   // de aangevinkte statussen in het blad
        var s = statusState();
        return s.type === "set" ? s.set : s.type === "one" ? [s.v] : s.type === "all" ? ALL_STATUS.slice() : OPEN_SET.slice();
    }
    function setSel(sel) {
        if (!sel.length || same(sel, ALL_STATUS)) { L.setStatusSet(null); L.setFilter("status", "all"); }
        else if (same(sel, OPEN_SET)) { L.setStatusSet(null); L.setFilter("status", "open"); }
        else if (sel.length === 1) { L.setStatusSet(null); L.setFilter("status", sel[0]); }
        else L.setStatusSet(sel);
    }
    function multiSel(k) { var m = L.multi(k); if (m) return m; var v = L.value(k); return v !== "" ? [v] : []; }
    function otherActive() { return OTHER.filter(function (k) { return L.value(k) !== ""; }); }
    function optionLabel(id, v) {
        if (id === "pt-f-contractor" && v === "0") return "Zonder aannemer";
        var o = $("#" + id + "_select .gl-v2-select-option[data-value=\"" + v + "\"]");
        return o ? o.textContent.trim() : v;
    }
    function statusLabel(s) {
        if (s.type === "set") return s.set.length <= 2 ? s.set.map(function (k) { return STATUS[k] ? STATUS[k].l : k; }).join(" + ") : s.set.length + " statussen";
        if (s.type === "one") return STATUS[s.v] ? STATUS[s.v].l : s.v;
        return s.type === "all" ? "Alle statussen" : "Open";
    }
    function clearFilters() {
        L.setStatusSet(null);
        L.setFilter("status", "open");
        L.setFilter("due", "");
        L.setMulti("unit", []); L.setMulti("contractor", []);
        OTHER.forEach(function (k) { L.setFilter(k, ""); });
    }
    function allStatuses() {   // zoeken kijkt in alle statussen, zodat je ook een afgesloten punt terugvindt
        L.setStatusSet(null);
        L.setFilter("status", "all");
        L.setFilter("due", "");
        L.setMulti("unit", []); L.setMulti("contractor", []);
        OTHER.forEach(function (k) { L.setFilter(k, ""); });
    }
    function snapshotState() {
        var o = {}; OTHER.forEach(function (k) { o[k] = L.value(k); });
        return { status: L.value("status"), set: L.statusSet(), due: L.value("due"), unit: multiSel("unit"), contractor: multiSel("contractor"), others: o };
    }
    function applyState(s) {
        L.setStatusSet(null);
        if (s.set) L.setStatusSet(s.set); else L.setFilter("status", s.status);
        L.setFilter("due", s.due);
        L.setMulti("unit", s.unit); L.setMulti("contractor", s.contractor);
        OTHER.forEach(function (k) { L.setFilter(k, s.others[k] || ""); });
    }

    // ── statuspillen of actieve pillen met × ──
    function pill(label, o) {
        o = o || {};
        return '<button type="button" class="gl-v2-pill' + (o.on ? " is-active" : "") + (o.red ? " is-red" : "") + (o.x ? " is-x" : "") + '" data-key="' + esc(o.key || "") + '">' +
            (o.color ? '<i class="gl-v2-ptm-dot" style="background:' + o.color + '"></i>' : "") + esc(label) +
            (o.n != null ? ' <span class="gl-v2-pill-count">' + o.n + "</span>" : "") +
            (o.x ? '<span class="gl-v2-ptm-px"><i class="ph ph-x" aria-hidden="true"></i></span>' : "") + "</button>";
    }
    function isQuick() {
        var s = statusState(), due = L.value("due");
        return otherActive().length === 0 && multiSel("unit").length === 0 && multiSel("contractor").length === 0 &&
            ((s.type === "open" && !due) || (s.type === "one" && !due) || (s.type === "open" && due === "over"));
    }
    function renderChips() {
        var s = statusState(), due = L.value("due"), html = "";
        if (isQuick()) {
            var overOn = due === "over";
            html += pill("Open", { key: "open", on: s.type === "open" && !overOn, n: countOpen() });
            [["11", "Te controleren"], ["10", "Doorgestuurd"], ["13", "Goedgekeurd"], ["6", "Afgewezen"], ["12", "In de wacht"]].forEach(function (d) {
                html += pill(d[1], { key: "s" + d[0], color: STATUS[d[0]].c, on: s.type === "one" && s.v === d[0], n: countStatus(d[0]) });
            });
            html += pill("Over deadline", { key: "over", color: "#8B2A2A", red: true, on: overOn, n: countOver() });
            html += pill("Afgesloten", { key: "s5", color: "#00532D", on: s.type === "one" && s.v === "5", n: countStatus("5") });
            chipsEl.dataset.mode = "quick";
        } else {
            if (s.type !== "open") html += pill(statusLabel(s), { key: "status", x: true });
            if (due) html += pill(DUE[due] || due, { key: "due", x: true });
            multiSel("unit").forEach(function (v) { html += pill(optionLabel("pt-f-unit", v), { key: "unit:" + v, x: true }); });
            multiSel("contractor").forEach(function (v) { html += pill(optionLabel("pt-f-contractor", v), { key: "contractor:" + v, x: true }); });
            otherActive().forEach(function (k) { html += pill(optionLabel("pt-f-" + k, L.value(k)), { key: k, x: true }); });
            chipsEl.dataset.mode = "x";
        }
        chipsEl.innerHTML = html;
    }
    chipsEl.addEventListener("click", function (e) {
        var b = e.target.closest(".gl-v2-pill"); if (!b) return;
        var k = b.dataset.key;
        if (chipsEl.dataset.mode === "x") {
            if (k === "status") { L.setStatusSet(null); L.setFilter("status", "open"); }
            else if (k.indexOf(":") > 0) {
                var p = k.split(":"); L.setMulti(p[0], multiSel(p[0]).filter(function (v) { return v !== p[1]; }));
            } else L.setFilter(k, "");
            return;
        }
        // snelfilter: dezelfde pil nogmaals tikken keert terug naar Open
        var wasOver = L.value("due") === "over";
        L.setFilter("due", "");
        var s = statusState();
        if (k === "open") { setSel(OPEN_SET.slice()); }
        else if (k === "over") { setSel(OPEN_SET.slice()); if (!wasOver) L.setFilter("due", "over"); }
        else { var v = k.slice(1); if (s.type === "one" && s.v === v) setSel(OPEN_SET.slice()); else setSel([v]); }
    });

    // ── zoeken: focus of een zoekterm = zoekmodus (tabs, pillen, filterknop en snelactiebalk wijken) ──
    var preSearch = null;
    function syncSearching() {
        var on = document.activeElement === searchM || searchM.value !== "";
        tool.classList.toggle("is-searching", on);
        document.body.classList.toggle("gl-v2-searching", on);
    }
    function pushSearch() { searchD.value = searchM.value; searchD.dispatchEvent(new Event("input", { bubbles: true })); }
    function onSearchInput() {
        var q = searchM.value.trim();
        if (q && !preSearch) { preSearch = snapshotState(); allStatuses(); }
        else if (!q && preSearch) { var p = preSearch; preSearch = null; applyState(p); }
        pushSearch(); syncSearching();
    }
    searchM.addEventListener("input", onSearchInput);
    searchM.addEventListener("focus", syncSearching);
    searchM.addEventListener("blur", function () { window.setTimeout(syncSearching, 0); });
    searchM.addEventListener("keydown", function (e) { if (e.key === "Enter") { e.preventDefault(); searchM.blur(); } });
    clearM.addEventListener("mousedown", function (e) { e.preventDefault(); });   // het veld houdt de focus tot de zoekterm leeg is
    clearM.addEventListener("click", function () { searchM.value = ""; onSearchInput(); searchM.blur(); syncSearching(); });

    // ── tellerregel ──
    function renderCount() {
        var n = L.applied().length, m = rows().length, q = searchM.value.trim(), quick = chipsEl.dataset.mode === "quick";
        var s = statusState(), text, showSort = false, showClear = false;
        if (q) text = n + " van " + m + " " + plural(m) + " · alle statussen";
        else if (!quick) { text = n + " van " + m + " " + plural(m); showClear = true; }
        else { text = n + (s.type === "open" && !L.value("due") ? " open " : " ") + plural(n); showSort = true; }
        countText.textContent = text;
        sortBtn.hidden = !showSort; countClear.hidden = !showClear;
        if (sortLabel) sortLabel.textContent = SORT_LABEL[sortNow] || "nieuwste";
    }
    countClear.addEventListener("click", function () { searchM.value = ""; preSearch = null; L.reset(); syncSearching(); });

    // ── sorteren (menu bij de tellerregel) ──
    function setSort(key) {
        sortNow = key; var p = key.split(":");
        L.sort(parseInt(p[0], 10), p[1]);
        $$("[data-ptm-sort]").forEach(function (b) { b.classList.toggle("is-active", b.dataset.ptmSort === key); });
        if (sortLabel) sortLabel.textContent = SORT_LABEL[key] || "";
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
    }
    document.addEventListener("click", function (e) { var b = e.target.closest("[data-ptm-sort]"); if (b) setSort(b.dataset.ptmSort); });

    // ── filterblad: hoofdniveau (status, verfijnen, sorteren) en tweede niveau (eenheid, aannemer, deadline) ──
    var sheet = null, backdrop = null, view = "main", q2 = "";
    var REFINE = {
        unit: { label: "Eenheid", icon: "ph-buildings", title: "Eenheid", list: "EENHEDEN IN DIT PROJECT", ph: "Zoek eenheid", multi: true },
        contractor: { label: "Aannemer", icon: "ph-users", title: "Aannemer", list: "AANNEMERS IN DIT PROJECT", ph: "Zoek aannemer", multi: true },
        due: { label: "Deadline", icon: "ph-calendar-blank", title: "Deadline", list: "DEADLINE", multi: false }
    };
    function build() {
        var host = root.closest(".gl-v2") || document.body;   // binnen .gl-v2: de --gl-v2-* tokens bestaan alleen daar
        backdrop = document.createElement("div"); backdrop.className = "gl-v2-ptm-backdrop"; backdrop.hidden = true;
        sheet = document.createElement("div"); sheet.className = "gl-v2-ptm-sheet"; sheet.hidden = true;
        sheet.setAttribute("role", "dialog"); sheet.setAttribute("aria-modal", "true"); sheet.setAttribute("aria-label", "Filters");
        host.appendChild(backdrop); host.appendChild(sheet);
        backdrop.addEventListener("click", closeSheet);
        sheet.addEventListener("click", sheetClick);
        sheet.addEventListener("input", function (e) { if (e.target.id === "ptm-ss") { q2 = e.target.value; filterList(); } });
        document.addEventListener("keydown", function (e) { if (e.key === "Escape" && sheet && !sheet.hidden) closeSheet(); });
    }
    function selOptions(id) {
        return $$("#" + id + "_select .gl-v2-select-option").map(function (o) { return { v: o.dataset.value, t: o.textContent.trim() }; }).filter(function (o) { return o.v !== ""; });
    }
    function refineOptions(k) {
        if (k === "unit") return selOptions("pt-f-unit");
        if (k === "contractor") return selOptions("pt-f-contractor").concat([{ v: "0", t: "Zonder aannemer", it: true }]);
        return [{ v: "", t: "Alle" }].concat(Object.keys(DUE).map(function (d) { return { v: d, t: DUE[d] }; }));
    }
    function refineValue(k) {
        if (k === "due") return L.value("due") ? DUE[L.value("due")] : "";
        var sel = multiSel(k); if (!sel.length) return "";
        var first = optionLabel("pt-f-" + k, sel[0]);
        return sel.length === 1 ? first : first + " +" + (sel.length - 1);
    }
    function headHtml(title, back) {
        return '<span class="gl-v2-ptm-grab" aria-hidden="true"></span><div class="gl-v2-ptm-head">' +
            (back ? '<button type="button" class="gl-v2-ptm-hb" data-act="back" aria-label="Terug"><i class="ph ph-caret-left" aria-hidden="true"></i></button>' : "") +
            "<b>" + esc(title) + '</b><button type="button" class="gl-v2-ptm-hb" data-act="close" aria-label="Sluiten"><i class="ph ph-x" aria-hidden="true"></i></button></div>';
    }
    function renderSheet() {
        var keep = sheet.querySelector(".gl-v2-ptm-body"), top = keep ? keep.scrollTop : 0, html;
        if (view === "main") {
            var sel = currentSel();
            html = headHtml("Filters") + '<div class="gl-v2-ptm-body">';
            html += '<div class="gl-v2-ptm-sec"><span class="gl-v2-ptm-k">STATUS<button type="button" data-act="open">Enkel open</button></span><div class="gl-v2-ptm-grid">' +
                TILE_ORDER.map(function (k) {
                    var n = countStatus(k), on = sel.indexOf(k) >= 0;
                    return '<button type="button" class="gl-v2-ptm-t' + (on ? " is-on" : "") + (n === 0 ? " is-zero" : "") + '" data-st="' + k + '"><i style="background:' + STATUS[k].c + '"></i><span>' + esc(STATUS[k].l) + "</span><b>" + n + "</b>" +
                        (on ? '<em class="gl-v2-ptm-ck"><i class="ph ph-check" aria-hidden="true"></i></em>' : "") + "</button>";
                }).join("") + "</div></div>";
            var rows2 = ["unit", "contractor", "due"].filter(function (k) { return k === "due" || refineOptions(k).length > (k === "contractor" ? 1 : 0); });
            html += '<div class="gl-v2-ptm-sec"><span class="gl-v2-ptm-k">VERFIJNEN</span><div class="gl-v2-ptm-grp">' + rows2.map(function (k) {
                var v = refineValue(k);
                return '<button type="button" class="gl-v2-ptm-gr" data-open="' + k + '"><span class="ico"><i class="ph ' + REFINE[k].icon + '" aria-hidden="true"></i></span><span class="l">' + REFINE[k].label +
                    '</span><span class="v' + (v ? "" : " n") + '">' + esc(v || "Alle") + '</span><i class="ph ph-caret-right" aria-hidden="true"></i></button>';
            }).join("") + "</div></div>";
            html += '<div class="gl-v2-ptm-sec"><span class="gl-v2-ptm-k">SORTEREN</span><div class="gl-v2-ptm-seg">' +
                Object.keys(SORTS).map(function (k) { return '<button type="button" data-sort="' + k + '" class="' + (sortNow === k ? "is-on" : "") + '">' + SORTS[k] + "</button>"; }).join("") + "</div></div>";
            html += '</div><div class="gl-v2-ptm-foot"><button type="button" class="is-s" data-act="wissen">Wissen</button><button type="button" class="is-p" data-act="show"></button></div>';
        } else {
            var cfg = REFINE[view], cur = view === "due" ? [L.value("due")] : multiSel(view), opts = refineOptions(view);
            html = headHtml(cfg.title, true) + '<div class="gl-v2-ptm-body">';
            if (cfg.multi) html += '<div class="gl-v2-ptm-sec"><label class="gl-v2-ptm-ss"><i class="ph ph-magnifying-glass" aria-hidden="true"></i><input type="search" id="ptm-ss" placeholder="' + cfg.ph + '" autocomplete="off" value="' + esc(q2) + '"></label></div>';
            html += '<div class="gl-v2-ptm-sec"><span class="gl-v2-ptm-k">' + cfg.list + '<button type="button" data-act="alle">Alle</button></span><div class="gl-v2-ptm-grp" id="ptm-opts">' +
                opts.map(function (o) {
                    var on = cur.indexOf(o.v) >= 0;
                    return '<button type="button" class="gl-v2-ptm-gr" data-v="' + esc(o.v) + '" data-t="' + esc(o.t.toLowerCase()) + '"><span class="l' + (o.it ? " is-it" : "") + '">' + esc(o.t) + '</span><span class="cb' + (on ? " on" : "") + '">' +
                        (on ? '<i class="ph ph-check" aria-hidden="true"></i>' : "") + "</span></button>";
                }).join("") + "</div></div></div>";
            var n = cfg.multi ? cur.length : (L.value("due") ? 1 : 0);
            html += '<div class="gl-v2-ptm-foot"><button type="button" class="is-s" data-act="wis2">Wissen</button><button type="button" class="is-p" data-act="klaar">Klaar' + (cfg.multi && n ? " · " + n + " gekozen" : "") + "</button></div>";
        }
        sheet.innerHTML = html;
        var body = sheet.querySelector(".gl-v2-ptm-body"); if (body) body.scrollTop = top;
        if (view !== "main") filterList();
        updateShow();
    }
    function filterList() {
        var t = q2.trim().toLowerCase();
        $$("#ptm-opts .gl-v2-ptm-gr").forEach(function (r) { r.hidden = !!t && r.dataset.t.indexOf(t) < 0; });
    }
    function updateShow() {
        var b = sheet && sheet.querySelector('[data-act="show"]'); if (!b) return;
        var n = L.applied().length; b.textContent = "Toon " + n + " " + plural(n);
    }
    function openSheet() {
        if (!sheet) build();
        view = "main"; q2 = "";
        renderSheet();
        backdrop.hidden = false; sheet.hidden = false;
        document.body.style.overflow = "hidden";
    }
    function closeSheet() { if (!sheet) return; sheet.hidden = true; backdrop.hidden = true; document.body.style.overflow = ""; view = "main"; }
    function sheetClick(e) {
        var t = e.target.closest("button"); if (!t) return;
        if (t.dataset.st) {
            var sel = currentSel(), k = t.dataset.st, i = sel.indexOf(k);
            if (i >= 0) sel.splice(i, 1); else sel.push(k);
            setSel(sel);
        } else if (t.dataset.open) { view = t.dataset.open; q2 = ""; }
        else if (t.dataset.v !== undefined && view !== "main") {
            if (view === "due") L.setFilter("due", t.dataset.v);
            else {
                var cur = multiSel(view), j = cur.indexOf(t.dataset.v);
                if (j >= 0) cur.splice(j, 1); else cur.push(t.dataset.v);
                L.setMulti(view, cur);
            }
        } else if (t.dataset.sort) { setSort(t.dataset.sort); }
        else if (t.dataset.act === "open") { setSel(OPEN_SET.slice()); }
        else if (t.dataset.act === "wissen") { clearFilters(); }
        else if (t.dataset.act === "alle" || t.dataset.act === "wis2") { if (view === "due") L.setFilter("due", ""); else L.setMulti(view, []); }
        else if (t.dataset.act === "back" || t.dataset.act === "klaar") { view = "main"; }
        else if (t.dataset.act === "close" || t.dataset.act === "show") { closeSheet(); return; }
        else return;
        renderSheet();
    }
    filtersBtn.addEventListener("click", openSheet);

    // ── alles bijwerken na elke wijziging van de tabel ──
    function refresh() {
        var n = L.activeCount();
        filtersN.textContent = n; filtersN.hidden = n === 0; filtersBtn.classList.toggle("is-on", n > 0);
        renderChips(); renderCount(); updateShow(); syncSearching();
        $$("[data-ptm-sort]").forEach(function (b) { b.classList.toggle("is-active", b.dataset.ptmSort === sortNow); });
    }
    if (window.jQuery) window.jQuery("#datatable-punten").on("draw.dt", refresh);
    // een bewaarde zoekterm (terug van Op plan of een punt) staat al in het gewone zoekveld: dan zoeken we in alle statussen
    searchM.value = searchD.value;
    if (searchM.value.trim()) { preSearch = snapshotState(); allStatuses(); }
    refresh();
})();
