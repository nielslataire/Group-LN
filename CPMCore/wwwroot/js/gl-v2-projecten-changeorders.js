// gl-v2 — Projecten/ChangeOrdersV2 (design-handoff 20b/29a, "Offertes & wijzigingen"). Alles client-side:
// tabs (Alles/Offertes/Wijzigingsopdrachten), zoekveld en filters (status, eenheid/klant, aannemer) zijn een
// ext.search op de data-co2-* van de rijen; beide tabellen zijn een DataTable (sorteren + pagineren), met de
// toestand bewaard via gl-v2-table-state.js. Daarnaast de ingangen van de flow (29b): "Omzetten →" (21c-modal) en "Kopie maken"
// (kopie-modal) — beide modals komen uit gl-v2-projecten-convertquote.js; het "+ Nieuw"-menu en de
// rij-"···"-menu's zijn het gedeelde contextmenu uit gl-v2-shell.js.
(function () {
    "use strict";

    var root = document.getElementById("gl-v2-co2-root");
    if (!root) return;

    function $(sel, r) { return (r || document).querySelector(sel); }
    function $$(sel, r) { return Array.prototype.slice.call((r || document).querySelectorAll(sel)); }

    var tabs = document.getElementById("gl-v2-co2-tabs");
    var search = document.getElementById("search-term");
    var selectedStatus = "open"; // wijzigingsopdrachten: "open" (nog werk aan), "all" of "archived"

    // Offertes: elke status van een offerte kan los aan- of uitgevinkt worden (concept, verzonden, verlopen, omgezet, gearchiveerd). Standaard alles behalve
    // de gearchiveerde en de omgezette offertes: die laatste staan al als wijzigingsopdracht in de lijst. De standaard komt van de server (de opties die aan staan).
    var quotePanel = document.getElementById("qstatus-select-panel");
    function quoteButtons() { return quotePanel ? $$("[data-qstatus]", quotePanel) : []; }
    function activeQuoteStatuses() { return quoteButtons().filter(function (b) { return b.classList.contains("is-selected"); }).map(function (b) { return b.getAttribute("data-qstatus"); }); }
    var defaultQuoteStatuses = activeQuoteStatuses();
    function quoteFilterIsDefault() {
        var now = activeQuoteStatuses();
        return now.length === defaultQuoteStatuses.length && now.every(function (s) { return defaultQuoteStatuses.indexOf(s) !== -1; });
    }
    function quoteStatusText() {
        var on = quoteButtons().filter(function (b) { return b.classList.contains("is-selected"); });
        if (!on.length) return "Geen status";
        if (on.length === quoteButtons().length) return "Alle statussen";
        return on.map(function (b) { return b.getAttribute("data-label"); }).join(", ");
    }
    function setQuoteStatuses(list) {
        quoteButtons().forEach(function (b) {
            var on = list.indexOf(b.getAttribute("data-qstatus")) !== -1;
            b.classList.toggle("is-selected", on);
            b.setAttribute("aria-selected", on ? "true" : "false");
        });
        var label = document.getElementById("qstatus-select-label");
        if (label) label.textContent = quoteStatusText();
    }

    // Eenheid/klant en aannemer: het gedeelde zoek-keuzeveld (gl-v2-combo.js) met een vaste lijst.
    function combo(id, name) {
        var hidden = document.getElementById(id);
        var wrap = hidden && hidden.closest("[data-gl-v2-combo]");
        if (wrap && window.GlV2Combo) window.GlV2Combo.wire(wrap);   // vóór het terugzetten van de bewaarde toestand
        var options = [];
        try { options = JSON.parse(wrap.getAttribute("data-options") || "[]"); } catch (e) { options = []; }
        function textOf(value) { var o = options.filter(function (x) { return String(x.id) === String(value); })[0]; return o ? o.text : ""; }
        if (wrap) ["input", "gl-v2:combo-select"].forEach(function (ev) { wrap.addEventListener(ev, applyFilters); });
        return {
            name: name,
            value: function () { return hidden ? hidden.value : ""; },
            text: function () { return textOf(this.value()); },
            set: function (value) {
                var text = textOf(value);
                if (wrap && window.GlV2Combo) window.GlV2Combo.setValue(wrap, text ? value : "", text);
            }
        };
    }

    // Welke rijen "open" zijn (nog werk aan) bepaalt de server (data-co2-open): een ingetrokken WO is weer
    // een concept, een gefactureerde wacht op betaling, een omgezette of verlopen offerte is afgesloten.

    var configEl = document.getElementById("gl-v2-co2-config");
    var cfg = configEl ? JSON.parse(configEl.textContent) : {};

    // ── Rij openen: de hele rij is klikbaar, behalve de actiekolom en alles wat zelf klikbaar is. ────
    root.addEventListener("click", function (e) {
        if (e.target.closest("a, button, .gl-v2-menu, .gl-v2-co2-actions")) return;
        var row = e.target.closest(".gl-v2-co2-row");
        if (row && row.getAttribute("data-href")) window.location.href = row.getAttribute("data-href");
    });

    // ── 21c "Omzetten" (rijmenu van een offerte) en "Kopie maken" (rij-menu en "+ Nieuw") ────────────────
    document.addEventListener("click", function (e) {
        var convert = e.target.closest(".js-co2-convert");
        if (convert && window.GlV2ConvertQuote) {
            if (window.GlV2Menu) window.GlV2Menu.closeAll();
            window.GlV2ConvertQuote.open({
                url: cfg.convertModalUrl + "?projectId=" + encodeURIComponent(cfg.projectId) + "&changeOrderId=" + encodeURIComponent(convert.getAttribute("data-co-id")),
            });
            return;
        }
        var copy = e.target.closest(".js-co2-copy");
        if (copy && !copy.disabled && window.GlV2CopyChangeOrder) {
            if (window.GlV2Menu) window.GlV2Menu.closeAll();
            window.GlV2CopyChangeOrder.open({
                url: cfg.copyModalUrl + "?projectId=" + encodeURIComponent(cfg.projectId) + "&changeOrderId=" + encodeURIComponent(copy.getAttribute("data-co-id") || 0),
            });
        }
    });

    function activeType() { var t = tabs && $(".gl-v2-tabbar-tab.is-active", tabs); return t ? t.getAttribute("data-type") : ""; }
    function setType(type) {
        if (!tabs) return;
        $$(".gl-v2-tabbar-tab", tabs).forEach(function (t) {
            var on = t.getAttribute("data-type") === (type || "");
            t.classList.toggle("is-active", on);
            t.setAttribute("aria-selected", on ? "true" : "false");
        });
    }

    // Eén rij tegenover de actieve filterstand (het tabblad verbergt de hele sectie, zie updateSections).
    function rowMatches(row) {
        var term = (search && search.value || "").trim().toLowerCase();
        if (term && (row.getAttribute("data-co2-search") || "").indexOf(term) === -1) return false;
        var unit = unitFilter.value(), supplier = supplierFilter.value();
        if (unit && row.getAttribute("data-co2-account") !== unit) return false;
        if (supplier && (row.getAttribute("data-co2-suppliers") || "").indexOf("," + supplier + ",") === -1) return false;
        // Een offerte volgt de filter "Status offertes"; een wijzigingsopdracht de filter "Status wijzigingsopdrachten".
        if (row.getAttribute("data-co2-type") === "offerte") return activeQuoteStatuses().indexOf(row.getAttribute("data-co2-qstatus")) !== -1;
        // Gearchiveerde wijzigingsopdrachten enkel onder "Gearchiveerd".
        var archived = row.getAttribute("data-co2-archived") === "true";
        if (selectedStatus === "archived") return archived;
        if (archived) return false;
        return selectedStatus !== "open" || row.getAttribute("data-co2-open") === "true";
    }

    var tables = [];   // { type, section, el, table, state }

    function visibleCount() {
        var type = activeType();
        return tables.reduce(function (n, t) { return n + (!type || t.type === type ? t.table.rows({ search: "applied" }).count() : 0); }, 0);
    }
    // Secties zonder resultaat (of buiten het gekozen tabblad) verbergen: kop + tabel niet leeg tonen.
    function updateSections() {
        var type = activeType();
        tables.forEach(function (t) { t.section.hidden = !((!type || t.type === type) && t.table.rows({ search: "applied" }).count() > 0); });
        var none = document.getElementById("gl-v2-co2-noresults");
        if (none) none.hidden = !(tables.length && visibleCount() === 0);
    }

    // Aantal rijen per pagina volgt de beschikbare hoogte (DESIGN.md, optie 4a), verdeeld over de zichtbare tabellen; minstens 5.
    function syncPageLength() {
        var content = document.querySelector(".gl-v2-content");
        var shown = tables.filter(function (t) { return !t.section.hidden; });
        if (!content || !shown.length) return;
        var first = shown[0];
        var row = first.el.querySelector("tbody tr");
        var rowHeight = row && row.offsetHeight || 62;
        var overhead = shown.reduce(function (sum, t) { var body = t.el.querySelector("tbody"); return sum + t.section.offsetHeight - (body ? body.offsetHeight : 0) + 16; }, 0);
        var top = first.section.getBoundingClientRect().top - content.getBoundingClientRect().top + content.scrollTop;
        var available = content.clientHeight - (parseFloat(getComputedStyle(content).paddingBottom) || 0) - top - overhead;
        var length = Math.max(Math.floor(available / shown.length / rowHeight), 5);
        shown.forEach(function (t) { if (t.table.page.len() !== length) t.table.page.len(length).draw(false); });
    }

    function applyFilters() {
        // draw() zonder argument: een gewijzigde filter springt terug naar pagina 1.
        tables.forEach(function (t) { t.table.draw(); });
        updateSections();
        syncPageLength();
        updateFilterChips();
    }

    if (tabs) {
        tabs.addEventListener("click", function (e) {
            var tab = e.target.closest(".gl-v2-tabbar-tab");
            if (!tab) return;
            setType(tab.getAttribute("data-type"));
            applyFilters();
        });
    }
    // ── Zoekveld ─────────────────────────────────────────────────────────────────────────────────
    if (search) {
        search.addEventListener("input", applyFilters);
        var clearSearch = document.getElementById("search-term-clear");
        if (clearSearch) clearSearch.addEventListener("click", function () { search.value = ""; applyFilters(); });
    }

    // ── Status-select (.gl-v2-select, zelfde component/recept als gl-v2-projecten-detailclients.js) ──
    function initSelect(prefix, onChange) {
        var trigger = document.getElementById(prefix + "-trigger");
        var panel = document.getElementById(prefix + "-panel");
        var backdrop = document.getElementById(prefix + "-backdrop");
        var label = document.getElementById(prefix + "-label");
        var closeBtn = document.getElementById(prefix + "-close");
        var valueInput = document.getElementById(prefix + "-value");
        if (!trigger || !panel) return { select: function () {} };

        function closeAll() {
            $$(".gl-v2-select-panel.is-open").forEach(function (p) { p.classList.remove("is-open"); });
            $$(".gl-v2-select-backdrop.is-open").forEach(function (b) { b.classList.remove("is-open"); });
            $$(".gl-v2-select-trigger[aria-expanded='true']").forEach(function (t) { t.setAttribute("aria-expanded", "false"); });
        }
        function selectValue(value, fire) {
            var option = panel.querySelector('.gl-v2-select-option[data-value="' + value + '"]');
            $$(".gl-v2-select-option", panel).forEach(function (o) { o.classList.toggle("is-selected", o === option); });
            if (valueInput) valueInput.value = value;
            if (label && option) label.textContent = option.getAttribute("data-label");
            if (fire !== false && typeof onChange === "function") onChange(value);
        }
        trigger.addEventListener("click", function () {
            var willOpen = !panel.classList.contains("is-open");
            closeAll();
            if (willOpen) {
                panel.classList.add("is-open");
                if (backdrop) backdrop.classList.add("is-open");
                trigger.setAttribute("aria-expanded", "true");
            }
        });
        if (backdrop) backdrop.addEventListener("click", closeAll);
        if (closeBtn) closeBtn.addEventListener("click", closeAll);
        $$(".gl-v2-select-option", panel).forEach(function (option) {
            option.addEventListener("click", function () {
                if (option.classList.contains("is-multi")) {   // meervoudige keuze: de lijst blijft open
                    option.setAttribute("aria-selected", option.classList.toggle("is-selected") ? "true" : "false");
                    if (label) label.textContent = quoteStatusText();
                    if (typeof onChange === "function") onChange();
                    return;
                }
                selectValue(option.getAttribute("data-value"), true); closeAll();
            });
        });
        document.addEventListener("keydown", function (e) { if (e.key === "Escape") closeAll(); });
        return { select: selectValue };
    }

    // "Open" is de standaard en telt niet als actief filter; enkel een afwijking ("Alles") toont een chip
    // en een tellertje.
    var statusSelect = initSelect("status-select", function (value) {
        selectedStatus = value || "open";
        applyFilters();
    });

    initSelect("qstatus-select", applyFilters);
    var unitFilter = combo("co2-f-unit", "Eenheid · klant");
    var supplierFilter = combo("co2-f-supplier", "Aannemer");

    function updateFilterChips() {
        var chips = [];
        if (selectedStatus !== "open") chips.push({ type: "status", label: "Wijzigingsopdrachten: " + (selectedStatus === "archived" ? "gearchiveerd" : "alles, ook afgerond") });
        if (!quoteFilterIsDefault()) chips.push({ type: "qstatus", label: "Offertes: " + quoteStatusText() });
        [unitFilter, supplierFilter].forEach(function (f) {
            if (f.value()) chips.push({ type: f.name, label: f.name + ": " + f.text() });
        });
        var chipList = document.getElementById("filters-chip-list");
        if (chipList) {
            chipList.innerHTML = "";
            chips.forEach(function (chip) {
                var btn = document.createElement("button");
                btn.type = "button";
                btn.className = "gl-v2-filters-chip";
                btn.setAttribute("data-filter-type", chip.type);
                btn.innerHTML = '<span></span><i class="ph ph-x" aria-hidden="true"></i>';
                btn.querySelector("span").textContent = chip.label;
                chipList.appendChild(btn);
            });
        }
        var count = chips.length;
        var countEl = document.getElementById("filters-toggle-count");
        if (countEl) { countEl.textContent = count; countEl.hidden = count === 0; }
        var toggle = document.getElementById("filters-toggle");
        if (toggle) toggle.classList.toggle("has-active", count > 0);
        var clearBtn = document.getElementById("filters-clear");
        if (clearBtn) clearBtn.hidden = count === 0;
        var sheetBadge = document.getElementById("filters-sheet-badge");
        if (sheetBadge) { sheetBadge.textContent = count + " actief"; sheetBadge.hidden = count === 0; }
        var showCount = document.getElementById("filters-show-count");
        if (showCount) showCount.textContent = visibleCount();
    }

    document.addEventListener("click", function (e) {
        var chip = e.target.closest(".gl-v2-filters-chip");
        if (chip) {
            var type = chip.getAttribute("data-filter-type");
            if (type === "status") { statusSelect.select("open"); return; }
            if (type === "qstatus") setQuoteStatuses(defaultQuoteStatuses);
            [unitFilter, supplierFilter].forEach(function (f) { if (f.name === type) f.set(""); });
            applyFilters();
            return;
        }
        if (e.target.closest(".gl-v2-filters-clear")) {
            if (search) search.value = "";
            statusSelect.select("open", false);
            selectedStatus = "open";
            setQuoteStatuses(defaultQuoteStatuses);
            unitFilter.set("");
            supplierFilter.set("");
            applyFilters();
        }
    });

    // ── DataTables: sorteren + pagineren, per tabel ─────────────────────────────────────────────────
    window.jQuery.fn.dataTable.ext.search.push(function (settings, data, index) {
        if (!settings.nTable.classList.contains("gl-v2-co2-table")) return true;
        var row = settings.aoData[index] && settings.aoData[index].nTr;
        return row ? rowMatches(row) : true;
    });

    // Bewaarde toestand (DESIGN.md "Tabelstatus onthouden"): de filters horen bij de eerste tabel, sortering en pagina bij elke tabel.
    function collect() {
        return { type: activeType(), q: search ? search.value : "", status: selectedStatus, qstatus: activeQuoteStatuses(), unit: unitFilter.value(), supplier: supplierFilter.value() };
    }
    function restore(s) {
        setType(s.type);
        if (search) search.value = s.q || "";
        selectedStatus = s.status === "all" || s.status === "archived" ? s.status : "open";
        statusSelect.select(selectedStatus, false);
        if (s.qstatus) setQuoteStatuses(s.qstatus);
        if (s.unit) unitFilter.set(s.unit);
        if (s.supplier) supplierFilter.set(s.supplier);
    }

    $$("table.gl-v2-co2-table").forEach(function (el) {
        var section = el.closest("[data-co2-section]");
        var type = section.getAttribute("data-co2-section");
        var noun = type === "offerte" ? { singular: "offerte", plural: "offertes" } : { singular: "wijzigingsopdracht", plural: "wijzigingsopdrachten" };
        var table = new DataTable(el, {
            order: [],   // standaard: de volgorde van de server (open werk eerst)
            autoWidth: false,
            layout: { topStart: { buttons: [] } },
            language: window.GlV2DataTable.language(noun, "Niets gevonden met deze filters."),
            infoCallback: function (settings, start, end, max, total) {
                return (total ? end - start + 1 : 0) + " van " + total + " " + (total === 1 ? noun.singular : noun.plural) + (total !== max ? " · gefilterd" : "");
            }
        });
        tables.push({ type: type, section: section, el: el, table: table });
    });
    // De projectid zit in de querystring, dus die hoort mee in de sleutel.
    tables.forEach(function (t, i) {
        t.state = window.GlV2TableState ? window.GlV2TableState.attach({
            table: t.table,
            key: window.location.pathname + ":" + cfg.projectId + ":" + t.type,
            collect: i === 0 ? collect : null,
            restore: i === 0 ? restore : null
        }) : null;
    });
    applyFilters();
    tables.forEach(function (t) { if (t.state) t.state.finish(); });

    var resizeTimer = null;
    window.addEventListener("resize", function () { window.clearTimeout(resizeTimer); resizeTimer = window.setTimeout(syncPageLength, 150); });
})();
