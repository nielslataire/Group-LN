/* gl-v2 — Projecten › Planning (design-handoff "CRM Planning" 59a–59c). Markup: Views/Projecten/Planning/IndexV2.cshtml.
   De pagina tekent alles uit één JSON-staat (FacadeCore.PlanningStaat). Elke wijziging gaat als commando naar
   ProjectPlanningController.Commando; het antwoord bevat de volledig herberekende staat (ServiceCore/Planning).
   Lijst: eigen rijen van 34px. Grafiek: het projectwijde component GlV2Gantt (js/gl-v2-gantt.js). */
(function () {
    "use strict";

    var cfgEl = document.getElementById("gl-v2-pl-config");
    var root = document.getElementById("gl-v2-pl-root");
    if (!cfgEl || !root) return;
    var cfg;
    try { cfg = JSON.parse(cfgEl.textContent); } catch (e) { return; }

    var $ = function (id) { return document.getElementById(id); };
    var canWriteBasis = root.getAttribute("data-can-write") === "1";
    var GLOBAAL = -1;           // planning-id van het globale overzicht (alle plannings samen, enkel lezen)
    var canWrite = canWriteBasis;   // in het globale overzicht uit: render() zet dit telkens opnieuw
    var canDelete = root.getAttribute("data-can-delete") === "1";
    var canSjabloon = root.getAttribute("data-can-sjabloon") === "1";
    var canSjabloonDelete = root.getAttribute("data-can-sjabloon-delete") === "1";
    var canLink = root.getAttribute("data-can-link") === "1";   // schrijfrecht op het Traject: nodig om een mijlpaal te koppelen
    var toast = (window.GlV2Toast && window.GlV2Toast.notify) || function () {};

    var state = cfg.staat || { rijen: [], kop: {}, meldingen: [], gebruikers: [], lots: [], nietWerkdagen: [] };
    var shifted = {};          // rij-sleutels die door de laatste wijziging verschoven zijn
    var selected = null;
    var lastUndo = null;       // momentopname van vóór de laatste wijziging
    var undoIsRedo = false;
    var gantt = null;
    var firstRender = true;

    var UI_KEY = "gl-v2-pl-ui-" + cfg.projectId;
    var ui = { scale: "week", kritiek: false, basis: false, collapsed: {}, listW: 0, noticesOpen: false, mview: "week", mopen: {}, inklapGedaan: {} };
    try { var raw = window.localStorage.getItem(UI_KEY); if (raw) { var p = JSON.parse(raw); ui.inklapGedaan = p.inklapGedaan || {}; ui.scale = p.scale || ui.scale; ui.kritiek = !!p.kritiek; ui.basis = !!p.basis; ui.collapsed = p.collapsed || {}; ui.listW = +p.listW || 0; ui.noticesOpen = !!p.noticesOpen; ui.mview = p.mview === "lijst" || p.mview === "tijdlijn" ? p.mview : "week"; ui.mopen = p.mopen || {}; } } catch (e) { /* geen opslag: gewoon de standaard */ }
    function saveUi() { try { window.localStorage.setItem(UI_KEY, JSON.stringify(ui)); } catch (e) { /* idem */ } }

    function esc(s) { return String(s == null ? "" : s).replace(/[&<>"']/g, function (c) { return { "&": "&amp;", "<": "&lt;", ">": "&gt;", "\"": "&quot;", "'": "&#39;" }[c]; }); }
    function fmt(iso) { if (!iso) return "—"; var p = iso.split("-"); return p[2] + "/" + p[1] + "/" + p[0].slice(2); }
    function fmtFull(iso) { if (!iso) return "—"; var p = iso.split("-"); return p[2] + "/" + p[1] + "/" + p[0]; }
    function todayIso() { var d = new Date(); return d.getFullYear() + "-" + ("0" + (d.getMonth() + 1)).slice(-2) + "-" + ("0" + d.getDate()).slice(-2); }
    function dagen(n) { return n === 1 ? "1 werkdag" : n + " werkdagen"; }
    function rowByKey(k) { for (var i = 0; i < state.rijen.length; i++) if (state.rijen[i].sleutel === k) return state.rijen[i]; return null; }

    // ── Rijen die zichtbaar zijn (ingeklapte fases verbergen hun kinderen) ──
    function visibleRows() {
        var out = [], skip = null;
        state.rijen.forEach(function (r) {
            if (skip !== null) { if (r.niveau > skip) return; skip = null; }
            out.push(r);
            if (r.soort === "fase" && ui.collapsed[r.sleutel]) skip = r.niveau;
        });
        return out;
    }

    // ── Tabs: de plannings van het project ──
    function actief() {
        var lijst = state.planningen || [];
        if (state.actiefPlanningId === GLOBAAL) return { id: GLOBAAL, naam: "Globaal overzicht", isHoofd: false, global: true, aantalTaken: lijst.reduce(function (n, p) { return n + (p.aantalTaken || 0); }, 0) };
        for (var i = 0; i < lijst.length; i++) if (lijst[i].id === state.actiefPlanningId) return lijst[i];
        return lijst[0] || null;
    }
    var AANN = -2;              // pseudo-tab "Per aannemer": alle taken van één uitvoerder uit alle plannings (enkel lezen)
    var aannActief = false, aannData = null, aannSel = "";
    function renderTabs() {
        var host = $("gl-v2-pl-tabs"), lijst = state.planningen || [];
        if (lijst.length <= 1 && !canWriteBasis) { host.hidden = true; return; }
        host.hidden = false;
        // Links de plannings als schakelaar (59i), rechts de acties: Importeren, Sjablonen ▾ en Instellen. De lege hoofdplanning van een project met een bouwdeel-planning krijgt geen knop (tenzij ze net open staat).
        var seg = lijst.filter(function (p) { return !p.verborgen || p.id === state.actiefPlanningId; }).map(function (p) {
            var on = p.id === state.actiefPlanningId && !aannActief, n = (p.eenheidIds || []).length;
            return "<button type=\"button\" class=\"" + (on ? "is-active" : "") + "\" aria-pressed=\"" + (on ? "true" : "false") + "\" data-planning=\"" + p.id + "\" title=\"" + esc(p.eenhedenTekst ? "Voor: " + p.eenhedenTekst : (p.isHoofd ? "Geldt voor het hele project" : "Geen woningen gekoppeld")) + "\">" +
                "<i class=\"ph " + (p.isHoofd ? "ph-house-line" : "ph-buildings") + "\" aria-hidden=\"true\"></i><span>" + esc(p.naam) + "</span>" + (n > 0 ? "<em>" + n + "</em>" : "") + "</button>";
        }).join("");
        if (lijst.length > 1) {
            var gOn = state.actiefPlanningId === GLOBAAL && !aannActief;
            seg += "<button type=\"button\" class=\"" + (gOn ? "is-active" : "") + "\" aria-pressed=\"" + (gOn ? "true" : "false") + "\" data-planning=\"" + GLOBAAL + "\" title=\"Alle plannings samen in één overzicht (enkel lezen)\"><i class=\"ph ph-stack\" aria-hidden=\"true\"></i><span>Globaal</span></button>";
        }
        if (state.heeftPlanning) {
            seg += "<button type=\"button\" class=\"" + (aannActief ? "is-active" : "") + "\" aria-pressed=\"" + (aannActief ? "true" : "false") + "\" data-planning=\"" + AANN + "\" title=\"Welke taken moet welke aannemer wanneer uitvoeren (enkel lezen)\"><i class=\"ph ph-hard-hat\" aria-hidden=\"true\"></i><span>Per aannemer</span></button>";
        }
        var html = "<div class=\"gl-v2-segmented gl-v2-pl-segpl\" role=\"group\" aria-label=\"Plannings van dit project\">" + seg + "</div>";
        if (canWriteBasis) html += "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary js-pl-add-planning\" title=\"Een nieuwe planning maken\"><i class=\"ph ph-plus\" aria-hidden=\"true\"></i>Planning</button>";
        html += "<span class=\"gl-v2-pl-toolbar-spacer\"></span>";
        if (canWriteBasis) {
            html += "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary js-pl-import\" aria-label=\"Importeren\" title=\"Een planning importeren uit MS Project (.mpp of .xml), Excel of CSV\"><i class=\"ph ph-upload-simple\" aria-hidden=\"true\"></i><span class=\"gl-v2-pl-lbl\">Importeren</span></button>";
            html += "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary js-gl-v2-menu-trigger\" aria-haspopup=\"true\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-sjmenu\" aria-label=\"Sjablonen\" title=\"Een sjabloon toepassen of deze planning bewaren\"><i class=\"ph ph-copy\" aria-hidden=\"true\"></i><span class=\"gl-v2-pl-lbl\">Sjablonen</span><i class=\"ph ph-caret-down gl-v2-pl-lbl\" aria-hidden=\"true\"></i></button>";
            html += exportKnop();
            html += "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary js-gl-v2-menu-trigger gl-v2-pl-meerbtn\" data-meer=\"1\" aria-haspopup=\"true\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-sjmenu\" aria-label=\"Meer\" title=\"Importeren en sjablonen\"><i class=\"ph ph-dots-three-outline\" aria-hidden=\"true\"></i></button>";
            if (state.actiefPlanningId !== GLOBAAL && !aannActief) html += "<button type=\"button\" class=\"gl-v2-icon-btn js-pl-edit-planning\" title=\"Instellen: naam, woningen en startdatum wijzigen, of de planning verwijderen\" aria-label=\"Planning instellen\"><i class=\"ph ph-gear-six\" aria-hidden=\"true\"></i></button>";
        }
        else html += exportKnop();
        host.innerHTML = html;
    }
    // Exporteren: icoonknop met keuzelijst naast Sjablonen, enkel als de getoonde planning taken heeft
    function kanExporteren() { var a = actief(); return !!(cfg.exportUrl && a && a.aantalTaken && state.actiefPlanningId !== GLOBAAL && !aannActief); }
    function exportKnop() {
        if (!kanExporteren()) return "";
        return "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary js-gl-v2-menu-trigger gl-v2-pl-exbtn\" aria-haspopup=\"true\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-exmenu\" aria-label=\"Exporteren\" title=\"Exporteren naar Excel of MS Project\"><i class=\"ph ph-export\" aria-hidden=\"true\"></i><i class=\"ph ph-caret-down gl-v2-pl-exbtn-caret\" aria-hidden=\"true\"></i></button>";
    }
    function exportItems() {
        return sjMenuItem("excel", "ph-microsoft-excel-logo", "Naar Excel", "Fases en taken van deze planning, A3 liggend")
            + sjMenuItem("msproject", "ph-file-arrow-down", "Naar MS Project", "XML-bestand dat MS Project rechtstreeks opent; daarna kun je het als .mpp opslaan");
    }
    function exporteer(soort) {
        var ac = actief(), q = [];
        if (ac && !ac.isHoofd && ac.id) q.push("planningId=" + ac.id);
        if (soort === "msproject") q.push("formaat=msproject");
        window.location.href = cfg.exportUrl + (q.length ? (cfg.exportUrl.indexOf("?") >= 0 ? "&" : "?") + q.join("&") : "");
    }
    // Menu "Sjablonen": Sjabloon, Projectsjabloon en Als sjabloon (gedeeld .gl-v2-menu; de shell opent het, wij vullen het eerst in de capture-fase)
    function sjMenuItem(act, icon, label, sub) {
        return "<button type=\"button\" class=\"gl-v2-menu-item\" role=\"menuitem\" data-menu=\"" + act + "\"><i class=\"ph " + icon + "\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">" + label + "</span>" + (sub ? "<span class=\"gl-v2-menu-item-sub\">" + esc(sub) + "</span>" : "") + "</span></button>";
    }
    document.addEventListener("click", function (e) {
        var tr = e.target.closest(".js-gl-v2-menu-trigger[aria-controls=\"gl-v2-pl-sjmenu\"]"); if (!tr) return;
        // Enkel sjablonen. Op tablet opent ⋯ hetzelfde menu en komen er importeren en exporteren bij (die knoppen staan dan niet in de balk), met een kopje per groep.
        var act = actief(), metTaken = act && act.aantalTaken && state.actiefPlanningId !== GLOBAAL && !aannActief, meer = tr.hasAttribute("data-meer"), groepen = [];
        function groep(titel, items) { if (items) groepen.push((meer ? "<div class=\"gl-v2-menu-title\">" + titel + "</div>" : "") + items); }
        if (meer) groep("IMPORTEREN", sjMenuItem("import", "ph-upload-simple", "Importeren", "Een planning inlezen uit MS Project (.mpp of .xml), Excel of CSV"));
        groep("SJABLONEN", sjMenuItem("sj", "ph-copy", "Sjabloon toepassen", "Een planningssjabloon toepassen op woningen of gebouwen")
            + sjMenuItem("pj", "ph-buildings", "Projectsjabloon", "Planning, traject en schijven in één keer, aangepast aan het gebouw")
            + (canSjabloon && metTaken ? sjMenuItem("bewaar", "ph-floppy-disk", "Als sjabloon bewaren", "Deze planning bewaren als sjabloon") : ""));
        if (meer && kanExporteren()) groep("EXPORTEREN", exportItems());
        $("gl-v2-pl-sjmenu").innerHTML = groepen.join("<div class=\"gl-v2-menu-divider\"></div>");
    }, true);
    $("gl-v2-pl-sjmenu").addEventListener("click", function (e) {
        var b = e.target.closest("[data-menu]"); if (!b) return;
        var a = b.getAttribute("data-menu");
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
        if (a === "import") openImport(); else if (a === "sj") openSjToepas(); else if (a === "pj") openPj(); else if (a === "bewaar") openSjBewaar();
        else if (a === "excel" || a === "msproject") exporteer(a);
    });
    document.addEventListener("click", function (e) {
        if (e.target.closest(".js-gl-v2-menu-trigger[aria-controls=\"gl-v2-pl-exmenu\"]")) $("gl-v2-pl-exmenu").innerHTML = exportItems();
    }, true);
    $("gl-v2-pl-exmenu").addEventListener("click", function (e) {
        var b = e.target.closest("[data-menu]"); if (!b) return;
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
        exporteer(b.getAttribute("data-menu"));
    });

    // ⋯ naast de titel (69r): Naam wijzigen · Vorige versies (aantal) · Basis vastleggen · Werkkalender · Planning verwijderen
    var versieAantal = null;
    function kopMenuVullen() {
        var p = actief(), item = function (act, icon, label, extra, cls) {
            return "<button type=\"button\" class=\"gl-v2-menu-item" + (cls ? " " + cls : "") + "\" role=\"menuitem\" data-kop=\"" + act + "\"><i class=\"ph " + icon + "\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">" + label + "</span></span>" + (extra || "") + "</button>";
        };
        var eigen = p && state.actiefPlanningId !== GLOBAAL && !aannActief;
        var h = (eigen && canWrite ? item("naam", "ph-pencil-simple", "Naam wijzigen") : "")
            + (cfg.versiesUrl ? item("versies", "ph-arrow-u-up-left", "Vorige versies", "<kbd class=\"gl-v2-pl-kbd\" id=\"gl-v2-pl-kop-vs\"" + (versieAantal == null ? " hidden" : "") + ">" + (versieAantal || 0) + "</kbd>") : "")
            + (eigen && canWrite && basisBtn ? item("basis", "ph-push-pin", "Basis vastleggen") : "")
            + (cfg.verlofUrl ? item("kalender", "ph-sun", "Werkkalender") : "");
        if (eigen && canDelete && !p.isHoofd && p.id) h += "<div class=\"gl-v2-menu-divider\"></div>" + item("weg", "ph-trash", "Planning verwijderen", "", "is-danger");
        $("gl-v2-pl-kopmenu").innerHTML = h;
        // het aantal versies loopt na elke wijziging op: telkens vers ophalen
        if (cfg.versiesUrl) fetch(cfg.versiesUrl + (cfg.versiesUrl.indexOf("?") < 0 ? "?" : "&") + "aantal=0", { credentials: "same-origin", headers: { "Accept": "application/json" } })
            .then(function (r) { return r.ok ? r.json() : null; })
            .then(function (d) { var k = $("gl-v2-pl-kop-vs"); if (!d || !d.beschikbaar || !k) return; versieAantal = d.totaal; k.textContent = d.totaal; k.hidden = false; })
            .catch(function () { });
    }
    document.addEventListener("click", function (e) {
        if (e.target.closest(".js-gl-v2-menu-trigger[aria-controls=\"gl-v2-pl-kopmenu\"]")) kopMenuVullen();
    }, true);
    $("gl-v2-pl-kopmenu").addEventListener("click", function (e) {
        var b = e.target.closest("[data-kop]"); if (!b) return;
        var a = b.getAttribute("data-kop");
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
        if (a === "naam") openPlanning(true);
        else if (a === "versies") openVersies();
        else if (a === "basis") basisBtn.click();
        else if (a === "kalender") window.location.href = cfg.verlofUrl;
        else if (a === "weg") { var p = actief(); if (p) vraagVerwijderPlanning(p); }
    });
    function zetUrl() {
        try {
            var a = actief(), u = new URL(window.location.href);
            if (a && !a.isHoofd && a.id) u.searchParams.set("planningId", a.id); else u.searchParams.delete("planningId");
            window.history.replaceState(null, "", u);
        } catch (e) { /* geen URL-geschiedenis: de pagina werkt ook zonder */ }
    }
    // Een andere planning: selectie, wijzigingsbalk en ongedaan maken horen bij de vorige
    function resetView() {
        gekozen = {}; laatstGekozen = null;
        selected = null; shifted = {}; lastUndo = null; undoIsRedo = false; firstRender = true;
        $("gl-v2-pl-changebar").hidden = true;
        zetUrl();
    }
    function switchPlanning(id) {
        if (id === AANN) { openAann(); return; }
        if (aannActief) { aannActief = false; if (id === state.actiefPlanningId) { render(); return; } }
        if (id === state.actiefPlanningId) return;
        fetch(cfg.staatUrl + (cfg.staatUrl.indexOf("?") < 0 ? "?" : "&") + "planningId=" + id, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error("De planning kon niet geladen worden."); return r.json(); })
            .then(function (s) { state = s; resetView(); render(); })
            .catch(function (e) { toast("danger", "Laden mislukt", e.message || "Controleer je verbinding en probeer opnieuw."); });
    }
    $("gl-v2-pl-kop").addEventListener("click", function (e) {
        if (e.target.closest(".js-pl-edit-planning")) openPlanning(true);
    });
    $("gl-v2-pl-tabs").addEventListener("dblclick", function (e) {
        var t = e.target.closest("[data-planning]");
        if (t && parseInt(t.getAttribute("data-planning"), 10) === state.actiefPlanningId) openPlanning(true);
    });
    $("gl-v2-pl-tabs").addEventListener("click", function (e) {
        var t = e.target.closest("[data-planning]");
        if (t) { switchPlanning(parseInt(t.getAttribute("data-planning"), 10)); return; }
        if (e.target.closest(".js-pl-add-planning")) openPlanning(false);
        else if (e.target.closest(".js-pl-edit-planning")) openPlanning(true);
        else if (e.target.closest(".js-pl-import")) openImport();
    });

    // ── Per aannemer: alle taken van één uitvoerder uit alle plannings ──
    function openAann() {
        fetch(cfg.staatUrl + (cfg.staatUrl.indexOf("?") < 0 ? "?" : "&") + "planningId=" + GLOBAAL, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error("Het overzicht kon niet geladen worden."); return r.json(); })
            .then(function (s) { aannData = s; aannActief = true; aannSel = ""; aann.sel = null; aann.open = false; aann.alle0 = false; render(); })
            .catch(function (e) { toast("danger", "Laden mislukt", e.message || "Controleer je verbinding en probeer opnieuw."); });
    }
    // ── Per aannemer (59e/59f): dezelfde planning, gegroepeerd per uitvoerder, als Gantt ──
    var aann = { sel: null, modus: "taak", schaal: "week", voorgaand: true, vanaf: false, zoek: "", open: false, andere: false, alle0: false };
    var AANN_MAX0 = 8, MND = ["jan", "feb", "mrt", "apr", "mei", "jun", "jul", "aug", "sep", "okt", "nov", "dec"];
    function fmtDM(iso) { return iso ? iso.slice(8, 10) + "/" + iso.slice(5, 7) : "—"; }
    function isoWeek(n) { var d = new Date(n * DAG), dag = (d.getUTCDay() + 6) % 7; d.setUTCDate(d.getUTCDate() - dag + 3); var j = new Date(Date.UTC(d.getUTCFullYear(), 0, 4)); return 1 + Math.round(((d - j) / DAG - 3 + ((j.getUTCDay() + 6) % 7)) / 7); }
    // Groepen per effectieve uitvoerder, taken (geen fases) op volgorde van start
    function aannGroepen() {
        var rijen = (aannData && aannData.rijen) || [], planning = "", fases = [], groepen = {}, volgorde = [], byKey = {};
        var plId = {}; (state.planningen || []).forEach(function (p) { plId[p.naam] = p.id; });
        rijen.forEach(function (r) {
            if (r.soort === "fase") {
                fases.length = r.niveau; fases[r.niveau] = r.naam;
                if (r.niveau === 0) planning = r.naam;
                return;
            }
            var sl = r.uitvoerderEffectiefId == null ? "0" : String(r.uitvoerderEffectiefId);
            if (!groepen[sl]) { groepen[sl] = { id: sl, naam: r.uitvoerderNaam || "Geen uitvoerder", taken: [] }; volgorde.push(sl); }
            var fase = fases.length > 1 ? fases[fases.length - 1] : "";
            var t = { id: r.id, sleutel: r.sleutel, naam: r.naam, wbs: r.wbs, planning: planning, planningId: plId[planning], fase: fase === planning ? "" : fase, start: r.start, einde: r.einde, duur: r.duur, mijlpaal: r.isMijlpaal, voortgang: r.voortgang, afgerond: !!r.afgerond, links: r.voorgangerLinks || [], lot: r.lotNaam || "" };
            groepen[sl].taken.push(t); byKey[r.sleutel] = { t: t, g: groepen[sl] };
        });
        var lijst = volgorde.map(function (k) {
            var g = groepen[k];
            g.taken.sort(function (a, b) { return (a.start || "") < (b.start || "") ? -1 : (a.start || "") > (b.start || "") ? 1 : 0; });
            g.start = g.taken.reduce(function (m, t) { return t.start && (!m || t.start < m) ? t.start : m; }, null);
            g.einde = g.taken.reduce(function (m, t) { return t.einde && (!m || t.einde > m) ? t.einde : m; }, null);
            return g;
        });
        // zonder uitvoerder helemaal achteraan
        lijst.sort(function (a, b) { return (a.id === "0") - (b.id === "0") || a.naam.localeCompare(b.naam, "nl"); });
        var k = 0; lijst.forEach(function (g) { g.k = g.id === "0" ? 0 : (k++ % 8) + 1; g.contract = contractVan(g.id); });
        lijst.byKey = byKey;
        return lijst;
    }
    function contractVan(id) {
        if (id === "0") return null;
        var u = ((aannData && aannData.uitvoerders) || state.uitvoerders || []).filter(function (x) { return String(x.id) === String(id); })[0];
        return u && u.inProject ? (u.contractStatus || "niet getekend") : "geen contract";
    }
    function contractChip(g) {
        if (!g.contract) return "";
        var c = g.contract === "getekend" ? "g" : g.contract === "geen contract" ? "red" : "gold";
        return "<span class=\"gl-v2-pa-chip " + c + "\">" + (g.contract === "getekend" ? "contract getekend" : g.contract === "niet getekend" ? "niet getekend" : "geen contract") + "</span>";
    }
    function aannZichtbaar(groepen) {
        var s = aann.sel; return groepen.filter(function (g) { return s ? s.indexOf(g.id) >= 0 : true; });
    }
    function aannTabel(g, meerPlannings) {
        return "<table class=\"gl-v2-pl-aann-tabel\"><thead><tr><th>Taak</th>" + (meerPlannings ? "<th>Planning</th>" : "") + "<th>Fase</th><th>Start</th><th>Einde</th><th class=\"is-num\">Duur</th></tr></thead><tbody>" +
            g.taken.map(function (t) {
                return "<tr><td><span class=\"is-mono\">" + esc(t.wbs) + "</span> " + esc(t.naam) + "</td>" + (meerPlannings ? "<td>" + esc(t.planning) + "</td>" : "") + "<td>" + esc(t.fase) + "</td><td>" + fmtFull(t.start) + "</td><td>" + fmtFull(t.einde) + "</td><td class=\"is-num\">" + (t.mijlpaal ? "mijlpaal" : dagen(t.duur)) + "</td></tr>";
            }).join("") + "</tbody></table>";
    }
    function aannStatus(t, today) { return t.afgerond ? "done" : (t.start && t.start <= today && t.einde >= today ? "now" : "plan"); }
    function aannTaakIcoon(st) { return "<span class=\"gl-v2-pa-st is-" + st + "\">" + (st === "done" ? "<i class=\"ph ph-check\" aria-hidden=\"true\"></i>" : "") + "</span>"; }
    // Selectielijst onder het veld Aannemers: eerst wie taken heeft in deze planning, dan de andere leveranciers van het project
    function aannDropdownHtml(groepen) {
        var zoek = aann.zoek.trim().toLowerCase(), sel = aann.sel;
        var met = groepen.filter(function (g) { return !zoek || g.naam.toLowerCase().indexOf(zoek) >= 0; });
        var ids = groepen.map(function (g) { return g.id; });
        var zonder = ((aannData && aannData.uitvoerders) || state.uitvoerders || []).filter(function (u) { return u.inProject && ids.indexOf(String(u.id)) < 0 && (!zoek || u.naam.toLowerCase().indexOf(zoek) >= 0); });
        var alleZonder = ((aannData && aannData.uitvoerders) || state.uitvoerders || []).filter(function (u) { return u.inProject && ids.indexOf(String(u.id)) < 0; }).length;
        var h = "<div class=\"gl-v2-pa-dg\">MET TAKEN IN DEZE PLANNING</div>";
        met.forEach(function (g) {
            var aan = !sel || sel.indexOf(g.id) >= 0;
            h += "<div class=\"gl-v2-pa-do\"><span class=\"gl-v2-check\"><input type=\"checkbox\" id=\"gl-v2-aa-" + esc(g.id) + "\" data-aann-opt=\"" + esc(g.id) + "\"" + (aan ? " checked" : "") + " /><label for=\"gl-v2-aa-" + esc(g.id) + "\"></label></span><label class=\"gl-v2-pa-dl\" for=\"gl-v2-aa-" + esc(g.id) + "\"><span class=\"gl-v2-pa-sw c" + g.k + "\"></span><span class=\"gl-v2-pa-dn\"><b>" + esc(g.naam) + "</b><small>" + g.taken.length + (g.taken.length === 1 ? " taak" : " taken") + (g.start ? " · " + fmtDM(g.start) + " – " + fmtDM(g.einde) : "") + "</small></span></label></div>";
        });
        if (!met.length) h += "<div class=\"gl-v2-pa-leeg\">Geen aannemer gevonden.</div>";
        if (zonder.length) {
            h += "<div class=\"gl-v2-pa-dg\">ZONDER TAKEN · " + alleZonder + " LEVERANCIERS VAN DIT PROJECT</div>";
            (aann.andere || zoek ? zonder : zonder.slice(0, 5)).forEach(function (u) {
                h += "<div class=\"gl-v2-pa-do is-off\"><span class=\"gl-v2-pa-cb\"></span><span class=\"gl-v2-pa-dn\"><b>" + esc(u.naam) + "</b><small>0 taken · wijs taken toe in de planning</small></span></div>";
            });
            if (!aann.andere && !zoek && zonder.length > 5) h += "<button type=\"button\" class=\"gl-v2-pa-dg is-knop\" data-aann-andere>+ " + (zonder.length - 5) + " andere</button>";
        }
        return h;
    }
    function aannPickerLabel(groepen, zichtbaar) {
        if (zichtbaar.length === 1) return "<span class=\"gl-v2-pa-sw c" + zichtbaar[0].k + "\"></span><b>" + esc(zichtbaar[0].naam) + "</b>";
        return "<b>" + zichtbaar.length + " van " + groepen.length + "</b><span class=\"gl-v2-pa-plus\">met taken</span>";
    }
    function renderAann() {
        var host = $("gl-v2-pl-aann"), groepen = aannGroepen(), meer = (state.planningen || []).length > 1, today = todayIso();
        if (aann.sel) aann.sel = aann.sel.filter(function (id) { return groepen.some(function (g) { return g.id === id; }); });
        var zichtbaar = aannZichtbaar(groepen), lane = aann.modus === "rij";
        if (lane) zichtbaar = zichtbaar.filter(function (g) { return g.id !== "0"; });
        var act = actief(), nBouw = act && act.aantalTaken ? act.aantalTaken : 0;
        var heeftUitv = groepen.some(function (g) { return g.id !== "0"; });
        var schalen = lane ? [["week", "Week"], ["maand", "Maand"], ["alles", "Alles"]] : [["dag", "Dag"], ["week", "Week"], ["maand", "Maand"], ["alles", "Alles"]];
        if (!schalen.some(function (s) { return s[0] === aann.schaal; })) aann.schaal = "alles";
        var kop =
            "<div class=\"gl-v2-pa-vw gl-v2-m-only\"><div class=\"gl-v2-segmented\" role=\"group\" aria-label=\"Weergave\"><button type=\"button\" data-aann-terug>Bouwplanning" + (nBouw ? "<em>" + nBouw + "</em>" : "") + "</button><button type=\"button\" class=\"is-active\" aria-pressed=\"true\">Per aannemer</button></div></div>";
        var tool =
            "<div class=\"gl-v2-pa-tool\"><div class=\"gl-v2-pa-pickw\"><button type=\"button\" class=\"gl-v2-pa-pick" + (aann.open ? " is-open" : "") + "\" data-aann-pick aria-haspopup=\"listbox\" aria-expanded=\"" + aann.open + "\"><span class=\"gl-v2-pa-pl\">Aannemers</span>" + aannPickerLabel(groepen, aannZichtbaar(groepen)) + "<i class=\"ph ph-caret-down\" aria-hidden=\"true\"></i></button>" +
            (aann.open ? "<div class=\"gl-v2-pa-dd\" role=\"listbox\" aria-multiselectable=\"true\"><label class=\"gl-v2-pa-ds\"><i class=\"ph ph-magnifying-glass\" aria-hidden=\"true\"></i><input type=\"search\" data-aann-zoek value=\"" + esc(aann.zoek) + "\" placeholder=\"Zoek aannemer\" autocomplete=\"off\" aria-label=\"Zoek aannemer\" /></label><div id=\"gl-v2-pa-dd-lijst\">" + aannDropdownHtml(groepen) + "</div><div class=\"gl-v2-pa-df\"><button type=\"button\" class=\"gl-v2-pa-lnk\" data-aann-alles>Alles</button><button type=\"button\" class=\"gl-v2-pa-lnk\" data-aann-geen>Geen</button><span style=\"flex:1\"></span><button type=\"button\" class=\"gl-v2-btn gl-v2-btn-primary\" data-aann-klaar>Tonen (" + aannZichtbaar(groepen).length + ")</button></div></div>" : "") + "</div>" +
            "<div class=\"gl-v2-segmented is-sm\" role=\"group\" aria-label=\"Weergave van de taken\"><button type=\"button\" data-aann-modus=\"taak\" class=\"" + (lane ? "" : "is-active") + "\">Per taak</button><button type=\"button\" data-aann-modus=\"rij\" class=\"" + (lane ? "is-active" : "") + "\">1 rij per aannemer</button></div>" +
            "<div class=\"gl-v2-segmented is-sm\" role=\"group\" aria-label=\"Tijdschaal\">" + schalen.map(function (s) { return "<button type=\"button\" data-aann-schaal=\"" + s[0] + "\" class=\"" + (aann.schaal === s[0] ? "is-active" : "") + "\">" + s[1] + "</button>"; }).join("") + "</div>" +
            (lane ? "" : "<label class=\"gl-v2-pa-tg\"><input type=\"checkbox\" class=\"gl-v2-toggle-switch\" data-aann-tg=\"voorgaand\"" + (aann.voorgaand ? " checked" : "") + " />Taken van anderen ervoor</label><label class=\"gl-v2-pa-tg\"><input type=\"checkbox\" class=\"gl-v2-toggle-switch\" data-aann-tg=\"vanaf\"" + (aann.vanaf ? " checked" : "") + " />Vanaf vandaag</label>") +
            "<span style=\"flex:1\"></span>" + (canWriteBasis && heeftUitv && cfg.aannemerMailUrl ? "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary\" id=\"gl-v2-pl-aann-mail\"><i class=\"ph ph-paper-plane-tilt\" aria-hidden=\"true\"></i>Sturen naar aannemer</button>" : "") + "<button type=\"button\" class=\"gl-v2-icon-btn\" id=\"gl-v2-pl-aann-print\" title=\"Afdrukken\" aria-label=\"Afdrukken\"><i class=\"ph ph-printer\" aria-hidden=\"true\"></i></button></div>";
        var melding = heeftUitv ? "" : "<div class=\"gl-v2-notice gl-v2-notice-compact is-info\"><span class=\"gl-v2-notice-icon\"><i class=\"ph ph-info\" aria-hidden=\"true\"></i></span><span class=\"gl-v2-notice-text\">Nog geen taak heeft een uitvoerder. Kies een uitvoerder bij een fase of taak (of koppel resources bij het importeren), dan verschijnt hier de planning per aannemer.</span></div>";
        host.innerHTML = kop + "<section class=\"gl-v2-card gl-v2-pa-card\">" + tool + melding + (zichtbaar.length ? aannChart(groepen, zichtbaar, lane, today, host) : "<p class=\"gl-v2-pa-leeg\">Kies minstens één aannemer.</p>") + "</section>";
    }
    function aannNaam(naam, onder) { return "<span class=\"gl-v2-pa-tn\" title=\"" + esc(naam + (onder ? " · " + onder : "")) + "\"><b>" + esc(naam) + "</b>" + (onder ? "<small>" + esc(onder) + "</small>" : "") + "</span>"; }
    // De grafiek: elke rij heeft links een vaste kolom en rechts de balken op een gemeenschappelijke tijdas
    function aannChart(groepen, zichtbaar, lane, today, host) {
        var DAYMS = DAG, tn = isoN(today), meer = (state.planningen || []).length > 1;
        var taken = []; zichtbaar.forEach(function (g) { g.taken.forEach(function (t) { if (t.start && t.einde) taken.push(t); }); });
        if (!taken.length) return "<p class=\"gl-v2-pa-leeg\">De gekozen aannemers hebben nog geen taken met datums.</p>";
        var minN = Math.min.apply(null, taken.map(function (t) { return isoN(t.start); })), maxN = Math.max.apply(null, taken.map(function (t) { return isoN(t.einde); }));
        if (!lane && aann.voorgaand) { /* voorgaande taken van anderen vallen binnen de planning: de as blijft hetzelfde */ }
        var labelW = lane ? 380 : (isTablet() ? 430 : Math.min(620, Math.max(520, Math.round(host.clientWidth * 0.5)))), dagen_ = maxN - minN + 1;
        var px = aann.schaal === "dag" ? 22 : aann.schaal === "week" ? 5 : aann.schaal === "maand" ? 1.6 : Math.max(0.8, (Math.max(520, host.clientWidth - labelW - 44)) / (dagen_ + 14));
        var W = Math.round((dagen_ + 14) * px), x = function (n) { return (n - minN) * px; };
        // as: maanden (en weken zolang ze leesbaar zijn)
        var m1 = new Date(minN * DAYMS), y = m1.getUTCFullYear(), mo = m1.getUTCMonth(), maanden = "", weken = "";
        for (var i = 0; i < 240; i++) {
            var sN = Math.round(Date.UTC(y, mo, 1) / DAYMS), eN = Math.round(Date.UTC(y, mo + 1, 1) / DAYMS); if (sN > maxN + 14) break;
            var l = Math.max(0, x(sN)), r = Math.min(W, x(eN));
            if (r > l) maanden += "<span style=\"left:" + l.toFixed(1) + "px;width:" + (r - l).toFixed(1) + "px\">" + MND[mo % 12] + (mo === 0 || i === 0 ? " " + y : "") + "</span>";
            mo++; if (mo > 11) { mo = 0; y++; }
        }
        if (px * 7 >= 22) for (var n = minN; n <= maxN + 14; n++) if ((new Date(n * DAYMS).getUTCDay() + 6) % 7 === 0) weken += "<i style=\"left:" + x(n).toFixed(1) + "px\"><b>" + (px * 7 >= 40 || isoWeek(n) % 2 === 0 ? "w" + isoWeek(n) : "") + "</b></i>";
        var kopRij = "<div class=\"gl-v2-pa-r is-h\"><div class=\"gl-v2-pa-l\" style=\"width:" + labelW + "px\">" + (lane ? "<span class=\"gl-v2-pa-hn\">Aannemer</span>" : "<span class=\"gl-v2-pa-st is-leeg\"></span><code>WBS</code><span class=\"gl-v2-pa-hn\">Taak · fase</span><span class=\"gl-v2-pa-d\">Start</span><span class=\"gl-v2-pa-d\">Einde</span><span class=\"gl-v2-pa-du\">Duur</span><span class=\"gl-v2-pa-uv\">Uitvoerder</span>") + "</div><div class=\"gl-v2-pa-ax\" style=\"width:" + W + "px\"><div class=\"gl-v2-pa-mh\">" + maanden + "</div><div class=\"gl-v2-pa-wk\">" + weken + "</div></div></div>";
        var rijen = "";
        if (lane) {
            var blokken = {};
            zichtbaar.forEach(function (g) {
                var bl = [];
                g.taken.forEach(function (t) { var s = isoN(t.start), e = isoN(t.einde), laatste = bl[bl.length - 1]; if (laatste && s - laatste.e <= 5) { laatste.e = Math.max(laatste.e, e); laatste.t.push(t); } else bl.push({ s: s, e: e, t: [t] }); });
                blokken[g.id] = bl;
                var volgende = bl.filter(function (b) { return b.s >= tn; })[0], eerste = g.taken[0];
                rijen += "<div class=\"gl-v2-pa-r is-lane\"><div class=\"gl-v2-pa-l\" style=\"width:" + labelW + "px\"><span class=\"gl-v2-pa-sw c" + g.k + "\"></span><span class=\"gl-v2-pa-ln\"><b>" + esc(g.naam) + "</b><small>" + esc((eerste && eerste.fase ? eerste.fase + " · " : "") + bl.length + (bl.length === 1 ? " blok" : " blokken") + (volgende ? " · volgende: " + fmtDM(nIso(volgende.s)) : " · afgerond")) + "</small></span>" + contractChip(g) + "</div><div class=\"gl-v2-pa-g\" style=\"width:" + W + "px\">" +
                    bl.map(function (b) { return "<button type=\"button\" class=\"gl-v2-pa-bar c" + g.k + "\" style=\"left:" + x(b.s).toFixed(1) + "px;width:" + Math.max(5, (b.e - b.s + 1) * px).toFixed(1) + "px\" data-aann-blok=\"" + esc(g.id) + "\" title=\"" + esc(g.naam + ": " + b.t.length + (b.t.length === 1 ? " taak" : " taken") + " van " + fmtDM(nIso(b.s)) + " tot " + fmtDM(nIso(b.e))) + "\" aria-label=\"" + esc(g.naam + ", blok van " + fmtDM(nIso(b.s)) + " tot " + fmtDM(nIso(b.e))) + "\"></button>"; }).join("") + "</div></div>";
            });
            // Gouden zone: drie of meer aannemers tegelijk op de werf
            var tel = {}; zichtbaar.forEach(function (g) { blokken[g.id].forEach(function (b) { for (var d = b.s; d <= b.e; d++) { tel[d] = tel[d] || {}; tel[d][g.id] = (tel[d][g.id] || []).concat(b.t.filter(function (t) { return isoN(t.start) <= d && isoN(t.einde) >= d; })); } }); });
            var zones = [], cur = null;
            for (var d2 = minN; d2 <= maxN + 1; d2++) {
                var c = tel[d2] ? Object.keys(tel[d2]).length : 0;
                if (c >= 3) { if (!cur) cur = { s: d2, e: d2, max: c, fases: {} }; cur.e = d2; cur.max = Math.max(cur.max, c); Object.keys(tel[d2]).forEach(function (id) { tel[d2][id].forEach(function (t) { if (t.fase) cur.fases[t.fase] = (cur.fases[t.fase] || 0) + 1; }); }); }
                else if (cur) { if (cur.e - cur.s >= 4) zones.push(cur); cur = null; }
            }
            var zoneHtml = zones.map(function (zn) { var top = Object.keys(zn.fases).sort(function (p, q) { return zn.fases[q] - zn.fases[p]; })[0]; return "<span class=\"gl-v2-pa-ov\" style=\"left:" + (labelW + x(zn.s)).toFixed(1) + "px;width:" + Math.max(20, (zn.e - zn.s + 1) * px).toFixed(1) + "px\"><b>" + zn.max + " aannemers tegelijk" + (top ? " · " + esc(top.toLowerCase()) : "") + "</b></span>"; }).join("");
            rijen = "<div class=\"gl-v2-pa-rows\">" + todayLijn(tn, labelW, x, minN, maxN) + zoneHtml + rijen + "</div>";
        } else {
            var uit = "";
            zichtbaar.forEach(function (g) {
                var sum = g.start ? "<span class=\"gl-v2-pa-sum c" + g.k + "\" style=\"left:" + x(isoN(g.start)).toFixed(1) + "px;width:" + Math.max(6, (isoN(g.einde) - isoN(g.start) + 1) * px).toFixed(1) + "px\"></span>" : "";
                var wd = g.taken.reduce(function (s, t) { return s + (t.mijlpaal ? 0 : (t.duur || 0)); }, 0);
                uit += "<div class=\"gl-v2-pa-r is-grp\"><div class=\"gl-v2-pa-l\" style=\"width:" + labelW + "px\"><span class=\"gl-v2-pa-sw c" + g.k + "\"></span><span class=\"gl-v2-pa-gn\"><b>" + esc(g.naam) + "</b><span class=\"gl-v2-pa-gs\">" + g.taken.length + (g.taken.length === 1 ? " taak" : " taken") + (g.start ? " · " + fmtDM(g.start) + " – " + fmtDM(g.einde) + " · " + wd + " werkdagen" : "") + "</span></span>" + contractChip(g) +
                    (g.id === "0" && canWriteBasis ? "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary gl-v2-pa-btn\" data-aann-toewijs><i class=\"ph ph-hard-hat\" aria-hidden=\"true\"></i>Toewijzen…</button>" : "") + "</div><div class=\"gl-v2-pa-g\" style=\"width:" + W + "px\">" + sum + "</div></div>";
                var lijst = g.taken.filter(function (t) { return t.start && t.einde && (!aann.vanaf || t.einde >= today); });
                var verborgen = 0;
                if (g.id === "0" && !aann.alle0 && lijst.length > AANN_MAX0) { verborgen = lijst.length - AANN_MAX0; lijst = lijst.slice(0, AANN_MAX0); }
                var getoond = {};
                lijst.forEach(function (t) {
                    if (aann.voorgaand) t.links.forEach(function (l) {
                        var v = groepen.byKey["t" + l.taakId]; if (!v || v.g.id === g.id || getoond[v.t.sleutel] || !v.t.start) return; getoond[v.t.sleutel] = true;
                        var ve = isoN(v.t.einde);
                        uit += "<div class=\"gl-v2-pa-r is-ctx\"><div class=\"gl-v2-pa-l\" style=\"width:" + labelW + "px\">" + "<span class=\"gl-v2-pa-st is-ctx\"><i class=\"ph ph-caret-right\" aria-hidden=\"true\"></i></span><code>" + esc(v.t.wbs) + "</code>" + aannNaam(v.t.naam, "vóór " + t.wbs + " · " + (v.g.id === "0" ? "geen uitvoerder" : v.g.naam)) + "<span class=\"gl-v2-pa-d\">" + fmtDM(v.t.start) + "</span><span class=\"gl-v2-pa-d\">" + fmtDM(v.t.einde) + "</span><span class=\"gl-v2-pa-du\">" + (v.t.mijlpaal ? "◆" : (v.t.duur || 0) + " d") + "</span><span class=\"gl-v2-pa-uv\"></span></div><div class=\"gl-v2-pa-g\" style=\"width:" + W + "px\"><span class=\"gl-v2-pa-bar is-ctx\" style=\"left:" + x(isoN(v.t.start)).toFixed(1) + "px;width:" + Math.max(5, (ve - isoN(v.t.start) + 1) * px).toFixed(1) + "px\"></span><span class=\"gl-v2-pa-arr\" style=\"left:" + (x(ve + 1)).toFixed(1) + "px\"></span></div></div>";
                    });
                    var st = aannStatus(t, today), s = isoN(t.start), e = isoN(t.einde);
                    uit += "<div class=\"gl-v2-pa-r is-" + st + (g.id === "0" ? " is-grey" : "") + "\"><div class=\"gl-v2-pa-l\" style=\"width:" + labelW + "px\">" + aannTaakIcoon(st) + "<code>" + esc(t.wbs) + "</code>" + aannNaam(t.naam, [t.fase || t.planning, meer ? (t.fase && t.planning ? t.planning : "") : "", t.lot].filter(Boolean).join(" · ")) + "<span class=\"gl-v2-pa-d\">" + fmtDM(t.start) + "</span><span class=\"gl-v2-pa-d" + (st === "plan" && t.einde < today ? " is-late" : "") + "\">" + fmtDM(t.einde) + "</span><span class=\"gl-v2-pa-du\">" + (t.mijlpaal ? "◆" : (t.duur || 0) + " d") + "</span><span class=\"gl-v2-pa-uv\">" +
                        (g.id === "0" && canWriteBasis ? "<button type=\"button\" class=\"gl-v2-pa-asg js-gl-v2-menu-trigger\" aria-haspopup=\"true\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-aannmenu\" data-aann-taak=\"" + esc(t.sleutel) + "\">Kiezen<i class=\"ph ph-caret-down\" aria-hidden=\"true\"></i></button>" : "") + "</span></div><div class=\"gl-v2-pa-g\" style=\"width:" + W + "px\"><span class=\"gl-v2-pa-bar is-" + st + " c" + g.k + "\" style=\"left:" + x(s).toFixed(1) + "px;width:" + Math.max(5, (e - s + 1) * px).toFixed(1) + "px;--vg:" + (t.voortgang || 0) + "%\"><em>" + esc(t.naam) + "</em></span></div></div>";
                });
                if (verborgen) uit += "<div class=\"gl-v2-pa-more\">nog " + verborgen + " taken zonder uitvoerder · <button type=\"button\" class=\"gl-v2-pa-lnk\" data-aann-alle0>alles tonen</button></div>";
            });
            rijen = "<div class=\"gl-v2-pa-rows\">" + todayLijn(tn, labelW, x, minN, maxN) + uit + "</div>";
        }
        var legende = lane ? "<span>Elk blok = aaneensluitende taken van die aannemer. Klik een blok: de taken staan dan in Per taak.</span>"
            : "<span><i class=\"gl-v2-pa-lg is-done\"></i>klaar</span><span><i class=\"gl-v2-pa-lg is-now\"></i>bezig</span><span><i class=\"gl-v2-pa-lg is-plan\"></i>gepland</span><span><i class=\"gl-v2-pa-lg is-geen\"></i>nog geen uitvoerder</span><span><i class=\"gl-v2-pa-lg is-ctx\"></i>taak van een ander die eerst moet</span><span><i class=\"gl-v2-pa-lg is-today\"></i>vandaag</span>";
        return "<div class=\"gl-v2-pa-gantt\" id=\"gl-v2-pa-gantt\">" + kopRij + rijen + "</div><div class=\"gl-v2-pa-leg\">" + legende + "</div>";
    }
    function todayLijn(tn, labelW, x, minN, maxN) {
        if (tn < minN || tn > maxN + 14) return "";
        return "<span class=\"gl-v2-pa-tdy\" style=\"left:" + (labelW + x(tn)).toFixed(1) + "px\"><b>vandaag</b></span>";
    }
    function aannRefresh() { fetch(cfg.staatUrl + (cfg.staatUrl.indexOf("?") < 0 ? "?" : "&") + "planningId=" + GLOBAAL, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } }).then(function (r) { return r.json(); }).then(function (s) { aannData = s; render(); }); }
    $("gl-v2-pl-aann").addEventListener("click", function (e) {
        var t;
        if (e.target.closest("[data-aann-terug]")) { aannActief = false; render(); return; }
        if (e.target.closest("[data-aann-pick]")) { aann.open = !aann.open; renderAann(); if (aann.open) { var z = $("gl-v2-pl-aann").querySelector("[data-aann-zoek]"); if (z) z.focus(); } return; }
        if (e.target.closest("[data-aann-klaar]")) { aann.open = false; renderAann(); return; }
        if (e.target.closest("[data-aann-alles]")) { aann.sel = null; renderAann(); return; }
        if (e.target.closest("[data-aann-geen]")) { aann.sel = []; renderAann(); return; }
        if (e.target.closest("[data-aann-andere]")) { aann.andere = true; $("gl-v2-pa-dd-lijst").innerHTML = aannDropdownHtml(aannGroepen()); return; }
        if (e.target.closest("[data-aann-alle0]")) { aann.alle0 = true; renderAann(); return; }
        if ((t = e.target.closest("[data-aann-modus]"))) { aann.modus = t.getAttribute("data-aann-modus"); renderAann(); return; }
        if ((t = e.target.closest("[data-aann-schaal]"))) { aann.schaal = t.getAttribute("data-aann-schaal"); renderAann(); return; }
        if ((t = e.target.closest("[data-aann-blok]"))) { aann.sel = [t.getAttribute("data-aann-blok")]; aann.modus = "taak"; renderAann(); return; }
        if (e.target.closest("[data-aann-toewijs]")) { openVraag("toewijzen"); return; }
        if (e.target.closest("#gl-v2-pl-aann-mail")) { openMail(); return; }
        if (e.target.closest("#gl-v2-pl-aann-print")) aannAfdrukken();
    });
    $("gl-v2-pl-aann").addEventListener("change", function (e) {
        var t;
        if ((t = e.target.closest("[data-aann-tg]"))) { aann[t.getAttribute("data-aann-tg")] = t.checked; renderAann(); return; }
        if ((t = e.target.closest("[data-aann-opt]"))) {
            var groepen = aannGroepen(), id = t.getAttribute("data-aann-opt"), sel = aann.sel ? aann.sel.slice() : groepen.map(function (g) { return g.id; });
            var i = sel.indexOf(id); if (t.checked && i < 0) sel.push(id); else if (!t.checked && i >= 0) sel.splice(i, 1);
            aann.sel = sel.length === groepen.length ? null : sel; renderAann();
        }
    });
    $("gl-v2-pl-aann").addEventListener("input", function (e) {
        if (!e.target.matches("[data-aann-zoek]")) return;
        aann.zoek = e.target.value; $("gl-v2-pa-dd-lijst").innerHTML = aannDropdownHtml(aannGroepen());
    });
    document.addEventListener("click", function (e) { if (aann.open && aannActief && !e.target.closest(".gl-v2-pa-pickw")) { aann.open = false; renderAann(); } });
    function aannAfdrukken() {
        var groepen = aannGroepen(), zichtbaar = aannZichtbaar(groepen), meer = (state.planningen || []).length > 1;
        var w = window.open("", "_blank");
        if (!w) { toast("danger", "Afdrukken geblokkeerd", "Sta pop-ups toe voor deze site en probeer opnieuw."); return; }
        w.document.write("<!doctype html><html lang=\"nl\"><head><meta charset=\"utf-8\"><title>Planning per aannemer</title><style>body{font:13px/1.4 Arial,sans-serif;margin:24px;color:#111}h1{font-size:18px;margin:0 0 16px}h2{font-size:15px;margin:22px 0 2px}.s{color:#555;margin-bottom:6px}table{width:100%;border-collapse:collapse}th,td{text-align:left;padding:4px 8px;border-bottom:1px solid #ddd}th{background:#f3f3f3}section{break-inside:avoid-page}</style></head><body><h1>Planning per aannemer</h1>" +
            zichtbaar.map(function (g) { return "<section><h2>" + esc(g.naam) + "</h2><div class=\"s\">" + g.taken.length + " taken" + (g.start ? " · " + fmtFull(g.start) + " tot " + fmtFull(g.einde) : "") + "</div>" + aannTabel(g, meer) + "</section>"; }).join("") + "</body></html>");
        w.document.close(); w.focus(); setTimeout(function () { w.print(); }, 300);
    }
    // ── De planning van een aannemer mailen (59e punt 6) ──
    var mailVraag = 0;
    function openMail(bedrijfId) {
        var m = modal("gl-v2-pl-am"); if (!m) return;
        var groepen = aannGroepen().filter(function (g) { return g.id !== "0"; }); if (!groepen.length) return;
        var zichtbaar = aannZichtbaar(groepen), eerste = zichtbaar.length === 1 ? zichtbaar[0] : groepen[0];
        if (bedrijfId) eerste = groepen.filter(function (g) { return g.id === String(bedrijfId); })[0] || eerste;
        setSelect("gl-v2-pl-am-wie", groepen.map(function (g) { return { value: g.id, text: g.naam }; }), eerste.id);
        $("gl-v2-pl-am-voor").checked = true; $("gl-v2-pl-am-vanaf").checked = false;
        mailKies(eerste.id);
        m.show();
    }
    function mailPdfLink() {
        var id = getSelect("gl-v2-pl-am-wie"); if (!id) return;
        $("gl-v2-pl-am-kijk").setAttribute("href", cfg.aannemerPdfUrl + (cfg.aannemerPdfUrl.indexOf("?") < 0 ? "?" : "&") + "bedrijfId=" + id + "&voorgaand=" + $("gl-v2-pl-am-voor").checked + "&vanafVandaag=" + $("gl-v2-pl-am-vanaf").checked);
    }
    function mailFout(t) { var f = $("gl-v2-pl-am-fout"); f.textContent = t || ""; f.hidden = !t; }
    function mailKies(id) {
        var vraag = ++mailVraag;
        mailFout(""); $("gl-v2-pl-am-aan").value = ""; $("gl-v2-pl-am-adressen").innerHTML = ""; $("gl-v2-pl-am-van").textContent = ""; $("gl-v2-pl-am-ok").disabled = true;
        mailPdfLink();
        fetch(cfg.aannemerMailUrl + (cfg.aannemerMailUrl.indexOf("?") < 0 ? "?" : "&") + "bedrijfId=" + id, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error(); return r.json(); })
            .then(function (v) {
                if (vraag !== mailVraag) return;
                var standaard = (v.ontvangers || []).filter(function (o) { return o.standaard; })[0];
                $("gl-v2-pl-am-aan").value = standaard ? standaard.email : "";
                $("gl-v2-pl-am-adressen").innerHTML = (v.ontvangers || []).map(function (o) { return "<button type=\"button\" class=\"gl-v2-pl-am-adres\" data-adres=\"" + esc(o.email) + "\" title=\"" + esc(o.email) + "\"><i class=\"ph ph-plus\" aria-hidden=\"true\"></i>" + esc(o.naam || o.email) + "</button>"; }).join("");
                if (!(v.ontvangers || []).length) mailFout("Bij deze aannemer staat geen e-mailadres. Vul er zelf een in.");
                $("gl-v2-pl-am-ond").value = v.onderwerp || ""; $("gl-v2-pl-am-ber").value = v.bericht || "";
                $("gl-v2-pl-am-van").textContent = v.werfleider ? "De mail vertrekt vanuit de mailbox van de werfleider (" + v.werfleider + "). Lukt dat niet, dan vanuit het algemene adres." : "Dit project heeft geen werfleider: de mail vertrekt vanuit het algemene adres.";
                $("gl-v2-pl-am-ok").disabled = false;
            })
            .catch(function () { if (vraag === mailVraag) mailFout("De gegevens van deze aannemer konden niet geladen worden."); });
    }
    var amModal = $("gl-v2-pl-am");
    if (amModal) {
        amModal.addEventListener("change", function (e) {
            if (e.target.id === "gl-v2-pl-am-voor" || e.target.id === "gl-v2-pl-am-vanaf") mailPdfLink();
            else if (e.target.id === "gl-v2-pl-am-wie" || (e.target.closest && e.target.closest("#gl-v2-pl-am-wie_select"))) mailKies(getSelect("gl-v2-pl-am-wie"));
        });
        amModal.addEventListener("click", function (e) {
            var a = e.target.closest("[data-adres]"); if (!a) return;
            var veld = $("gl-v2-pl-am-aan"), lijst = veld.value.split(/[;,\s]+/).filter(Boolean);
            if (lijst.indexOf(a.getAttribute("data-adres")) < 0) lijst.push(a.getAttribute("data-adres"));
            veld.value = lijst.join("; ");
        });
        amModal.querySelector("form").addEventListener("submit", function (e) {
            e.preventDefault();
            var knop = $("gl-v2-pl-am-ok"); if (knop.disabled) return;
            knop.disabled = true; knop.querySelector("span").textContent = "Versturen …"; mailFout("");
            function klaar() { knop.disabled = false; knop.querySelector("span").textContent = "Versturen"; }
            fetch(cfg.aannemerMailUrl, {
                method: "POST", credentials: "same-origin", headers: { "Content-Type": "application/json", "RequestVerificationToken": token(), "X-Requested-With": "XMLHttpRequest" },
                body: JSON.stringify({ bedrijfId: parseInt(getSelect("gl-v2-pl-am-wie"), 10), aan: $("gl-v2-pl-am-aan").value, onderwerp: $("gl-v2-pl-am-ond").value, bericht: $("gl-v2-pl-am-ber").value, voorgaand: $("gl-v2-pl-am-voor").checked, vanafVandaag: $("gl-v2-pl-am-vanaf").checked })
            }).then(function (r) { if (!r.ok) throw new Error(r.status === 403 ? "Je hebt hier geen recht toe." : "Versturen mislukt. Probeer het zo opnieuw."); return r.json(); })
                .then(function (res) { klaar(); if (!res.ok) { mailFout(res.fout || "Versturen mislukt."); return; } modal("gl-v2-pl-am").hide(); toast("success", "Planning verstuurd", "Naar " + res.verstuurd.join(", ") + "."); })
                .catch(function (err) { klaar(); mailFout(err.message || "Versturen mislukt."); });
        });
    }

    // Uitvoerder kiezen bij één taak (menu) of bij meerdere tegelijk (modal)
    var aannTaak = null;
    document.addEventListener("click", function (e) {
        var tr = e.target.closest(".js-gl-v2-menu-trigger[aria-controls=\"gl-v2-pl-aannmenu\"]"); if (!tr) return;
        aannTaak = tr.getAttribute("data-aann-taak");
        var lijst = (state.uitvoerders || []).filter(function (u) { return u.inProject; });
        $("gl-v2-pl-aannmenu").innerHTML = lijst.length ? lijst.map(function (u) { return "<button type=\"button\" class=\"gl-v2-menu-item\" role=\"menuitem\" data-menu=\"" + u.id + "\"><i class=\"ph ph-hard-hat\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">" + esc(u.naam) + "</span></span></button>"; }).join("") : "<span class=\"gl-v2-menu-item\" aria-disabled=\"true\"><span class=\"gl-v2-menu-item-text\">Geen aannemers met een contract in dit project</span></span>";
    }, true);
    $("gl-v2-pl-aannmenu").addEventListener("click", function (e) {
        var b = e.target.closest("[data-menu]"); if (!b || !aannTaak) return;
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
        var v = aannGroepen().byKey[aannTaak]; if (!v) return;
        aannWijsToe([v.t], parseInt(b.getAttribute("data-menu"), 10), function (ok) { if (ok) toast("success", "Uitvoerder gekozen", "De bouwplanning is aangepast."); });
    });
    function aannWijsToe(taken, uitvoerderId, klaar) {
        var keten = Promise.resolve(true);
        taken.forEach(function (t) { keten = keten.then(function (ok) { return ok === false ? false : send({ type: "wijzig", soort: "taak", id: t.id, planningId: t.planningId, velden: { uitvoerder: uitvoerderId } }, { silent: true }); }); });
        keten.then(function (ok) { aannRefresh(); if (klaar) klaar(ok !== false); });
    }

    // ── Kop (59i): titel, "Geldt voor", kerncijfers op één lijn ──
    var geldtOpen = false;
    function mv(naam, n) {
        var l = String(naam || "").toLowerCase();
        if (n === 1 || /(en|s)$/.test(l)) return l;
        if (/(e|er|el|em)$/.test(l)) return /appartement$/.test(l) ? l + "en" : l + "s";   // garage → garages, kelder → kelders
        if (/[aiouy]$/.test(l)) return l + "'s";
        if (/oor$/.test(l)) return l.slice(0, -3) + "oren";                               // kantoor → kantoren
        if (/plaats$/.test(l)) return l + "en";
        return l + "en";
    }
    function geldtVoor(pl) {
        var eenh = state.eenheden || [], lijst;
        if (!pl || pl.global) lijst = eenh;
        else if (pl.isHoofd) lijst = eenh.filter(function (e) { return e.planningId == null || e.planningId === pl.id; });
        else lijst = eenh.filter(function (e) { return e.planningId === pl.id; });
        if (!lijst.length) return "";
        var perType = {}, volgorde = [];
        lijst.forEach(function (e) { var n = e.typeNaam || "eenheid"; if (!perType[n]) { perType[n] = 0; volgorde.push(n); } perType[n]++; });
        var h = "<span class=\"gl-v2-pl-k\">GELDT VOOR</span><span class=\"gl-v2-pl-u is-totaal\"><b>" + lijst.length + (lijst.length === 1 ? " eenheid" : " eenheden") + "</b></span>";
        if (volgorde.length > 1 || (volgorde.length === 1 && volgorde[0] !== "eenheid")) volgorde.forEach(function (n) { h += "<span class=\"gl-v2-pl-u\"><b>" + perType[n] + "</b> " + esc(mv(n, perType[n])) + "</span>"; });
        h += "<button type=\"button\" class=\"gl-v2-pl-lnk\" data-geldt-alle aria-expanded=\"" + geldtOpen + "\">" + (geldtOpen ? "minder tonen" : "alle tonen") + "</button>";
        return h + (geldtOpen ? "<div class=\"gl-v2-pl-geldt-lijst\">" + lijst.map(function (e) { return esc(e.naam); }).join(", ") + "</div>" : "");
    }
    function overHoelang(d) {
        if (d < 14) return "over " + d + (d === 1 ? " dag" : " dagen");
        if (d < 60) return "over " + Math.round(d / 7) + " weken";
        return "over " + Math.round(d / 30.44) + " maanden";
    }
    function renderKop() {
        var k = state.kop || {};
        var el = $("gl-v2-pl-kop");
        if (!state.heeftPlanning) { el.hidden = true; return; }
        el.hidden = false;
        var pl = actief(), meerdere = (state.planningen || []).length > 1, today = todayIso();
        var marge = k.marge != null
            ? "<span class=\"gl-v2-pl-chip2 " + (k.marge < 0 ? "is-late" : "is-ok") + "\">" + (k.marge < 0 ? dagen(-k.marge) + " te laat" : dagen(k.marge) + " marge") + "</span>" : "";
        var deadline = k.deadline ? "<b>" + fmtFull(k.deadline) + "</b>" + marge : "<b class=\"is-empty\">" + (k.geenStartdatum ? "geen aanvangsdatum" : "geen uitvoeringstermijn") + "</b>";
        // Balk tot vandaag: hoever staat vandaag tussen start en einde van de planning
        var pct = null;
        if (k.start && k.einde && k.einde > k.start) { var a1 = isoN(k.start), b1 = isoN(k.einde), c1 = isoN(today); pct = Math.max(0, Math.min(100, Math.round((c1 - a1) / (b1 - a1) * 1000) / 10)); }
        var totStart = pct != null && k.start > today ? "start " + overHoelang(isoN(k.start) - isoN(today)) + " · " : "";
        var duur = "<b>" + dagen(k.duurWerkdagen || 0) + "</b>" + (pct != null ? "<span class=\"gl-v2-pl-pb\"><i style=\"width:" + pct + "%\"></i></span><small>" + totStart + "vandaag " + (totStart ? "" : "± ") + Math.round(pct) + " % van de doorlooptijd</small>" : "");
        var verlet = k.verletMeetellen === false ? "uitgezet" : String(k.verletDagen || 0);
        var weer = k.geenWeerstation
            ? "<span class=\"gl-v2-pl-wx\" title=\"Werkdagen en deadline rekenen zonder weerverlet\">geen weerstation — " + (canWriteBasis ? "<a class=\"gl-v2-pl-lnk\" href=\"" + esc(cfg.projectEditUrl || "#") + "\">kiezen</a>" : "kiezen") + "</span>" : "";
        var basis = k.basisOp ? "<div><span class=\"gl-v2-pl-k\">BASISPLANNING</span><b>" + esc(k.basisOp) + "</b>" + (k.basisAfwijking ? "<small class=\"" + (k.basisAfwijking > 0 ? "is-late" : "") + "\">" + (k.basisAfwijking > 0 ? "+" : "−") + Math.abs(k.basisAfwijking) + " d</small>" : "") + "</div>" : "";
        var plStart = pl && pl.startDatum ? "<div><span class=\"gl-v2-pl-k\">STARTDATUM PLANNING</span><b>" + fmtFull(pl.startDatum) + "</b></div>" : "";
        var geldt = geldtVoor(pl);
        el.innerHTML =
            "<div class=\"gl-v2-pl-kop-title\"><h2>" + (pl && pl.global ? "Globaal overzicht" : (meerdere && pl ? "Bouwplanning · " + esc(pl.naam) : "Bouwplanning")) + "</h2>" +
            (!canWriteBasis ? "<span class=\"gl-v2-pl-ro\"><i class=\"ph ph-lock-simple\" aria-hidden=\"true\"></i>ALLEEN LEZEN</span>" : "") +
            (canWriteBasis && pl ? "<button type=\"button\" class=\"gl-v2-icon-btn js-gl-v2-menu-trigger gl-v2-pl-kopmeer\" aria-haspopup=\"true\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-kopmenu\" title=\"Meer: naam, vorige versies, basis, werkkalender\" aria-label=\"Meer acties voor deze planning\"><i class=\"ph ph-dots-three-outline\" aria-hidden=\"true\"></i></button>" : "") +
            "<div class=\"gl-v2-pl-geldt\">" + geldt + "<span class=\"gl-v2-pl-saved" + (canWrite ? "" : " is-ro") + "\"><i class=\"ph " + (canWrite ? "ph-check-circle" : "ph-lock-simple") + "\" aria-hidden=\"true\"></i>" + (canWrite ? "wijzigingen worden meteen bewaard" : canWriteBasis ? "alleen lezen" : "bekijken, afdrukken en exporteren kan; wijzigen vraagt schrijfrecht op Planning") + "</span></div></div>" +
            "<div class=\"gl-v2-pl-kpi\">" + plStart +
            "<div><span class=\"gl-v2-pl-k\">START</span><b>" + fmtFull(k.start) + "</b></div>" +
            "<div><span class=\"gl-v2-pl-k\">EINDE</span><b class=\"" + (k.marge != null && k.marge < 0 ? "is-late" : "") + "\">" + fmtFull(k.einde) + "</b></div>" +
            "<div class=\"is-duur\"><span class=\"gl-v2-pl-k\">DUUR</span>" + duur + "</div>" +
            "<div><span class=\"gl-v2-pl-k\">DEADLINE OPLEVERING</span>" + deadline + "</div>" +
            "<div class=\"is-verlet " + (k.geenWeerstation ? "is-gold" : "") + "\"><span class=\"gl-v2-pl-k\">VERLETDAGEN</span><b>" + verlet + "</b>" + weer + "</div>" +
            basis + "</div>";
    }
    $("gl-v2-pl-kop").addEventListener("click", function (e) {
        if (e.target.closest("[data-geldt-alle]")) { geldtOpen = !geldtOpen; renderKop(); }
    });

    // ── Vraagt actie (59i): wat volgens de planning gebeurd is maar in CPM nog niet staat ──
    function achterstand() { var today = todayIso(); return state.rijen.filter(function (r) { return r.soort === "taak" && !r.afgerond && r.einde && r.einde < today; }); }
    function klaarStages(klaar) {
        var uniek = {}, lijst = [];
        klaar.forEach(function (k) { if (!uniek[k.s.stageId]) { uniek[k.s.stageId] = true; lijst.push(k); } });
        return lijst;
    }
    function vraagtActieHtml(klaar) {
        if (state.actiefPlanningId === GLOBAAL) return "";
        var late = achterstand(), stages = klaarStages(klaar);
        if (!late.length && !stages.length) return "";
        var klaarTaken = state.rijen.filter(function (r) { return r.soort === "taak" && r.afgerond; }).length;
        var titel = late.length ? "Planning loopt achter op de werkelijkheid" : (stages.length === 1 ? "Een schijf is bereikt" : "Schijven zijn bereikt");
        var sub = "Volgens de planning is vandaag " + fmtFull(todayIso()) + "; " + (klaarTaken ? klaarTaken + (klaarTaken === 1 ? " taak is" : " taken zijn") + " afgevinkt." : "niets is afgevinkt.");
        var eenh = 0, bereikt = 0; stages.forEach(function (k) { eenh += k.s.aantalEenheden || 0; bereikt += k.s.aantalBereikt || 0; });
        return "<section class=\"gl-v2-pl-va\" aria-label=\"Vraagt actie\"><span class=\"gl-v2-pl-va-i\"><i class=\"ph ph-warning\" aria-hidden=\"true\"></i></span><div class=\"gl-v2-pl-va-t\"><b>" + titel + "</b><small>" + esc(sub) + "</small></div>" +
            (late.length ? "<div class=\"gl-v2-pl-va-x\"><span><b>" + late.length + (late.length === 1 ? " taak" : " taken") + "</b> voorbij hun einddatum, niet afgevinkt</span><button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary\" data-vr=\"afvinken\">Afvinken tot vandaag…</button></div>" : "") +
            (stages.length ? "<div class=\"gl-v2-pl-va-x\"><span><b>" + stages.length + (stages.length === 1 ? " schijf" : " schijven") + "</b> bereikt volgens de planning, " + bereikt + "/" + eenh + " eenheden gemarkeerd</span><button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary\" data-vr=\"markeren\">Markeren…</button></div>" : "") + "</section>";
    }

    // ── Meldingen ──
    var ICON = { danger: "ph-x-circle", warning: "ph-warning", info: "ph-info" };
    function renderNotices() {
        var host = $("gl-v2-pl-notices");
        var html = "";
        var top = [], perRow = [];
        var klaar = [];
        state.rijen.forEach(function (r) { (r.schijven || []).forEach(function (s) { if (s.klaarOmTeMarkeren) klaar.push({ r: r, s: s }); }); });
        // "Geen weerstation" staat sinds 59i in het vak Verletdagen van de kop (met "kiezen"): geen tweede melding erboven
        (state.meldingen || []).forEach(function (m) { if (m.titel === "Geen weerstation") return; (m.rijSleutel ? perRow : top).push(m); });
        var compact = "";
        top.forEach(function (m) {
            // Wat de planning blokkeert (rood) blijft een volledige melding; de rest is één regel met een knop
            if (m.ernst === "danger") {
                html += "<div class=\"gl-v2-notice gl-v2-notice-expanded is-danger\" role=\"status\"><span class=\"gl-v2-notice-expanded-icon\"><i class=\"ph " + ICON.danger + "\" aria-hidden=\"true\"></i></span>" +
                    "<div class=\"gl-v2-notice-body\"><span class=\"gl-v2-notice-title\">" + esc(m.titel) + "</span>" + (m.tekst ? "<span class=\"gl-v2-notice-text\">" + esc(m.tekst) + "</span>" : "") + "</div></div>";
                return;
            }
            var url = m.actie === "verlof" ? cfg.verlofUrl : m.actie === "project" && canWriteBasis ? cfg.projectEditUrl : null;
            compact += melding(m.ernst, "<b>" + esc(m.titel) + "</b>" + (m.kort || m.tekst ? " · " + esc(m.kort || m.tekst) : ""), url ? "<a class=\"gl-v2-pl-mel-a\" href=\"" + esc(url) + "\">Invullen</a>" : "", m.tekst);
        });
        var punten = "";
        if (perRow.length) {
            var ernst = perRow.some(function (m) { return m.ernst !== "info"; }) ? "warning" : "info";
            var lijst = perRow.slice(0, 6).map(function (m) {
                return "<li><b>" + esc(m.titel) + "</b><span>" + esc(m.tekst) + "</span><button type=\"button\" data-toon=\"" + esc(m.rijSleutel) + "\">Toon taak</button></li>";
            }).join("");
            if (perRow.length > 6) lijst += "<li>en nog " + (perRow.length - 6) + " andere</li>";
            compact += melding(ernst, "<b>" + (perRow.length === 1 ? "1 aandachtspunt" : perRow.length + " aandachtspunten") + "</b> in de planning", "<button type=\"button\" class=\"gl-v2-pl-mel-a\" data-notices-toggle aria-expanded=\"" + (ui.noticesOpen ? "true" : "false") + "\">" + (ui.noticesOpen ? "Verbergen" : "Tonen") + "</button>");
            if (ui.noticesOpen) punten = "<div class=\"gl-v2-notice gl-v2-notice-compact gl-v2-pl-punten is-" + ernst + "\"><ul class=\"gl-v2-pl-notice-list\">" + lijst + "</ul></div>";
        }
        host.innerHTML = (canWrite ? vraagtActieHtml(klaar) : "") + html + (compact ? "<div class=\"gl-v2-pl-melrij\">" + compact + "</div>" : "") + punten;
    }
    function melding(ernst, tekst, actie, tip) {
        return "<div class=\"gl-v2-notice gl-v2-notice-compact gl-v2-pl-mel is-" + esc(ernst) + "\" role=\"status\"" + (tip ? " title=\"" + esc(tip) + "\"" : "") + "><i class=\"ph " + (ICON[ernst] || ICON.info) + "\" aria-hidden=\"true\"></i><span>" + tekst + "</span>" + (actie || "") + "</div>";
    }

    // ── Lijst ──
    // Hoeveel taken onder een fase voorbij hun einddatum zijn en niet afgevinkt (voor het goudkleurige label bij een ingeklapte fase)
    function nietAfgevinkt(fase) {
        var i = state.rijen.indexOf(fase), n = 0, vandaag = todayIso();
        for (var j = i + 1; j < state.rijen.length && state.rijen[j].niveau > fase.niveau; j++) { var x = state.rijen[j]; if (x.soort === "taak" && !x.afgerond && x.einde && x.einde < vandaag) n++; }
        return n;
    }
    function rowHtml(r) {
        var fase = r.soort === "fase";
        var vandaag = todayIso(), laat = !fase && !r.afgerond && !!r.einde && r.einde < vandaag, loopt = !fase && !r.afgerond && !!r.start && r.start <= vandaag && r.einde >= vandaag;
        var cls = "gl-v2-pl-r" + (fase ? " is-fase" + (r.niveau > 0 ? " is-sub" : "") : "") + (laat ? " is-late" : "") + (loopt ? " is-now" : "") + (r.afgerond ? " is-done" : "") + (shifted[r.sleutel] ? " is-shifted" : "") + (selected === r.sleutel ? " is-selected" : "");
        var naam = "";
        if (fase) naam += "<button type=\"button\" class=\"gl-v2-pl-caret\" data-act=\"caret\" aria-expanded=\"" + (ui.collapsed[r.sleutel] ? "false" : "true") + "\" aria-label=\"" + (ui.collapsed[r.sleutel] ? "Uitklappen" : "Inklappen") + "\"><i class=\"ph ph-caret-down\" aria-hidden=\"true\"></i></button>";
        else if (canWrite) naam += "<button type=\"button\" class=\"gl-v2-pl-tick" + (r.afgerond ? " is-on" : "") + (laat ? " is-late" : "") + (loopt ? " is-now" : "") + "\" data-act=\"tick\" role=\"checkbox\" aria-checked=\"" + (r.afgerond ? "true" : "false") + "\" aria-label=\"Voltooid\"><i class=\"ph " + (r.afgerond ? "ph-check-circle ph-fill" : "ph-circle") + "\" aria-hidden=\"true\"></i></button>";
        else naam += "<span class=\"gl-v2-pl-spacer\"></span>";
        if (canWrite) naam = "<span class=\"gl-v2-pl-grip\" data-grip title=\"Sleep om de rij te verplaatsen\" aria-hidden=\"true\"><i class=\"ph ph-dots-six-vertical\"></i></span>" + naam;
        naam += "<span class=\"gl-v2-pl-name-text\" " + (canWrite ? "data-edit=\"naam\" title=\"Klik om de naam te wijzigen\"" : "") + ">" + esc(r.naam) + "</span>";
        // Eén label per schijfnummer (dezelfde schijf in meerdere betalingsgroepen telt samen): de naamkolom is smal, de taaknaam moet leesbaar blijven.
        var perNummer = {}, volgorde = [];
        (r.schijven || []).forEach(function (s) { if (!perNummer[s.nummer]) { perNummer[s.nummer] = []; volgorde.push(s.nummer); } perNummer[s.nummer].push(s); });
        volgorde.forEach(function (nr) {
            var l = perNummer[nr], eenh = 0, bereikt = 0, klaar = [], teMarkeren = 0;
            l.forEach(function (s) { eenh += s.aantalEenheden || 0; bereikt += s.aantalBereikt || 0; if (s.klaarOmTeMarkeren) { klaar.push(s.stageId); teMarkeren += s.teMarkeren; } });
            var alles = l.every(function (s) { return s.allesBereikt; });
            var tip = l.map(function (s) { return s.groepNaam + " · " + s.naam + " (" + s.percentage + " %)"; }).join("\n");
            var verschuldigd = !alles && (klaar.length > 0 || r.afgerond || laat);
            if (klaar.length && canWrite) naam += "<button type=\"button\" class=\"gl-v2-pl-schijf is-klaar is-due\" data-act=\"schijf-markeer\" data-stage=\"" + klaar.join(",") + "\" title=\"" + esc(tip) + "\nMarkeer als bereikt voor " + teMarkeren + (teMarkeren === 1 ? " eenheid" : " eenheden") + "\"><i class=\"ph ph-coins\" aria-hidden=\"true\"></i>" + nr + (eenh ? " · " + bereikt + "/" + eenh : "") + "</button>";
            else naam += "<span class=\"gl-v2-pl-schijf" + (alles ? " is-bereikt" : "") + (verschuldigd ? " is-due" : "") + "\" title=\"" + esc(tip) + "\"><i class=\"ph " + (alles ? "ph-seal-check" : "ph-coins") + "\" aria-hidden=\"true\"></i>" + nr + (eenh ? " · " + bereikt + "/" + eenh : "") + "</span>";
        });
        if (ui.kritiek && r.kritiek) naam += "<span class=\"gl-v2-pl-badge\" title=\"Kritiek pad: " + (fase ? "bevat kritieke taken" : "geen speling") + "\">K</span>";
        if (shifted[r.sleutel]) naam += "<span class=\"gl-v2-pl-badge is-gold\">verschoven</span>";
        if (r.beperking === 1 && !fase) naam += "<i class=\"ph ph-push-pin\" title=\"Moet beginnen op " + fmtFull(r.beperkingDatum) + "\" aria-label=\"vastgepind\"></i>";
        if (fase && ui.collapsed[r.sleutel]) { var nv = nietAfgevinkt(r); if (nv) naam += "<span class=\"gl-v2-pl-badge is-gold\" title=\"Taken in deze fase die voorbij hun einddatum zijn en niet afgevinkt\">" + nv + " niet afgevinkt</span>"; }
        if (fase && canWrite) naam += "<button type=\"button\" class=\"gl-v2-pl-add-in-fase\" data-act=\"add-in\">+ Taak</button>";

        var afw = ui.basis && r.afwijking ? " <small class=\"gl-v2-pl-afw " + (r.afwijking > 0 ? "is-plus" : "is-min") + "\">" + (r.afwijking > 0 ? "+" : "−") + Math.abs(r.afwijking) + "</small>" : "";
        var duurTxt = r.isMijlpaal ? "◆" : r.duur + " d";
        if (gekozen[r.sleutel]) cls += " is-checked";
        var vink = canWrite ? "<input type=\"checkbox\" class=\"gl-v2-pl-sel\" data-act=\"sel\"" + (gekozen[r.sleutel] ? " checked" : "") + " aria-label=\"" + esc(r.wbs + " " + r.naam) + " aanvinken\" />" : "";
        return "<div class=\"" + cls + "\" role=\"row\" data-key=\"" + esc(r.sleutel) + "\">" +
            "<span class=\"gl-v2-pl-c is-wbs\" role=\"cell\" data-act=\"open\">" + vink + "<em>" + esc(r.wbs) + "</em></span>" +
            "<span class=\"gl-v2-pl-c\" role=\"cell\"><span class=\"gl-v2-pl-name\" style=\"--pl-level:" + r.niveau + "\">" + naam + "</span></span>" +
            "<span class=\"gl-v2-pl-c is-num c-dur" + (!fase && canWrite ? " is-edit" : " is-muted") + "\" role=\"cell\" " + (!fase && canWrite ? "data-edit=\"duur\"" : "") + ">" + duurTxt + "</span>" +
            "<span class=\"gl-v2-pl-c c-start\" role=\"cell\" data-act=\"open\">" + fmt(r.start) + "</span>" +
            "<span class=\"gl-v2-pl-c c-einde" + (laat ? " is-late" : "") + "\" role=\"cell\" data-act=\"open\">" + fmt(r.einde) + afw + "</span>" +
            "<span class=\"gl-v2-pl-c c-vg" + (!fase && canWrite ? " is-edit" : "") + "\" role=\"cell\" " + (!fase && canWrite ? "data-edit=\"voorgangers\" title=\"Klik om de voorgangers te wijzigen\"" : "") + ">" + (fase ? "" : (r.voorgangers ? esc(r.voorgangers) : "<span style=\"color:var(--gl-v2-muted-light)\">—</span>")) + "</span>" +
            "<span class=\"gl-v2-pl-c is-num c-pct is-muted\" role=\"cell\">" + (r.voortgang > 0 || r.afgerond ? r.voortgang + "%" : "") + "</span>" +
            "<span class=\"gl-v2-pl-c\" role=\"cell\">" + (canWrite ? "<button type=\"button\" class=\"gl-v2-pl-rowmenu js-gl-v2-menu-trigger\" aria-haspopup=\"true\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-menu\" aria-label=\"Acties voor " + esc(r.naam) + "\"><i class=\"ph ph-dots-three-outline\" aria-hidden=\"true\"></i></button>" : "") + "</span>" +
            "</div>";
    }

    function renderList(vis) {
        var alles = vis.length > 0 && vis.every(function (r) { return gekozen[r.sleutel]; });
        var vinkAlles = canWrite ? "<input type=\"checkbox\" class=\"gl-v2-pl-sel\" data-act=\"sel-alles\"" + (alles ? " checked" : "") + " aria-label=\"Alle zichtbare rijen aanvinken\" />" : "";
        var head = "<div class=\"gl-v2-pl-lh\" role=\"row\"><span role=\"columnheader\" class=\"is-wbs\">" + vinkAlles + "<em>WBS</em></span><span role=\"columnheader\">Taak</span><span class=\"c-dur\" role=\"columnheader\" style=\"text-align:right\">Duur</span><span class=\"c-start\" role=\"columnheader\">Start</span><span class=\"c-einde\" role=\"columnheader\">Einde</span><span class=\"c-vg\" role=\"columnheader\">Voorgangers</span><span class=\"c-pct\" role=\"columnheader\" style=\"text-align:right\">%</span><span></span></div>";
        $("gl-v2-pl-list").innerHTML = head + vis.map(rowHtml).join("") + "<div class=\"gl-v2-pl-split\" role=\"separator\" aria-orientation=\"vertical\" tabindex=\"0\" aria-label=\"Breedte van de lijst aanpassen\" title=\"Sleep om de lijst breder of smaller te maken (dubbelklik: compact)\"></div>";
    }

    // ── Gantt ──
    function ariaFor(r) {
        var s = r.wbs + " " + r.naam + ", " + (r.soort === "fase" ? "fase" : r.isMijlpaal ? "mijlpaal" : "taak") + ", van " + fmtFull(r.start) + " tot " + fmtFull(r.einde);
        if (r.soort === "taak" && !r.isMijlpaal) s += ", " + r.duur + " werkdagen";
        if (r.voortgang) s += ", " + r.voortgang + " procent klaar";
        if (r.kritiek && ui.kritiek) s += ", kritiek pad";
        if (shifted[r.sleutel]) s += ", verschoven";
        return s;
    }

    // De schijf als genummerd muntje aan het einde van de balk (goud als ze volgens de planning bereikt zou moeten zijn)
    function muntje(r) {
        if (!(r.schijven || []).length) return null;
        var nr = r.schijven[0].nummer, alles = r.schijven.every(function (s) { return s.allesBereikt; }), laat = !r.afgerond && !!r.einde && r.einde < todayIso();
        return { nr: nr, due: !alles && (r.schijven.some(function (s) { return s.klaarOmTeMarkeren; }) || r.afgerond || laat), done: alles };
    }
    // Op een tablet met aanraking zijn rijen en knoppen 44 px; lijst en grafiek moeten dezelfde hoogte hebben
    function rijH() { return window.matchMedia && window.innerWidth >= 768 && window.matchMedia("(pointer: coarse)").matches ? 44 : 32; }
    function renderGantt(vis) {
        var scroller = $("gl-v2-pl-scroll");
        scroller.style.setProperty("--pl-rh", rijH() + "px");
        var anchor = gantt ? gantt.dateAt(scroller.scrollLeft) : null; // de datum die nu links in beeld staat, zodat zoomen/herladen niet wegspringt
        var rows = vis.map(function (r) {
            return {
                key: r.sleutel, type: r.soort === "fase" ? "phase" : (r.isMijlpaal ? "milestone" : "task"),
                start: r.start, end: r.einde, progress: r.voortgang, critical: r.kritiek, done: r.afgerond,
                pinned: r.soort === "taak" && r.beperking === 1, shifted: !!shifted[r.sleutel], label: r.naam,
                late: r.soort === "taak" && !r.afgerond && !!r.einde && r.einde < todayIso(), now: r.soort === "taak" && !r.afgerond && !!r.start && r.start <= todayIso() && r.einde >= todayIso(),
                coin: muntje(r),
                baseStart: r.basisStart, baseEnd: r.basisEinde, aria: ariaFor(r)
            };
        });
        var links = [];
        vis.forEach(function (r) {
            (r.voorgangerLinks || []).forEach(function (l) {
                var van = rowByKey("t" + l.taakId);
                if (!van) return; // voorganger uit de hoofdplanning: staat niet in deze grafiek
                links.push({ from: "t" + l.taakId, to: r.sleutel, type: l.type, critical: !!(r.kritiek && van && van.kritiek), title: koppelZin(van, r, l.type, l.wacht) });
            });
        });
        gantt = window.GlV2Gantt.render($("gl-v2-pl-gantt"), {
            rows: rows, links: links, nonWorking: (state.nietWerkdagen || []).map(function (n) { return { date: n.date || n.datum, kind: (n.kind || n.soort) === "verlet" ? "verlet" : "verlof" }; }), today: todayIso(), deadline: (state.kop || {}).deadline || null,
            scale: ui.scale, fitWidth: Math.max(320, scroller.clientWidth - curListW - 24), showCritical: ui.kritiek, showBase: ui.basis, rowHeight: rijH()
        }, {
            onOpen: function (key) { selected = key; markSelected(); if (canWrite) openEdit(key); },
            onLink: canWrite ? openKoppeling : null
        });
        var todayBtn = $("gl-v2-pl-today");
        todayBtn.disabled = !gantt.hasToday;
        todayBtn.title = gantt.hasToday ? "Naar vandaag" : "Vandaag valt buiten de planning";
        if (firstRender) {
            firstRender = false;
            // Eerst openen op vandaag, en valt vandaag buiten de planning dan op het begin ervan (niet in een lege zone ernaast)
            if (!gantt.scrollToToday(scroller, true)) gantt.scrollToStart(scroller, true);
        } else if (anchor) {
            scroller.scrollLeft = ui.scale === "alles" ? 0 : gantt.xOf(anchor);
        }
        gantt.select(selected);
    }

    function markSelected() {
        document.querySelectorAll("#gl-v2-pl-list .gl-v2-pl-r").forEach(function (el) { el.classList.toggle("is-selected", el.getAttribute("data-key") === selected); });
        if (gantt) gantt.select(selected);
    }

    // ── Alles tekenen ──
    function render() { renderMain(); renderMobile(); }
    function renderMain() {
        wisFiche();
        canWrite = canWriteBasis && state.actiefPlanningId !== GLOBAAL;
        var heeft = !!state.heeftPlanning && state.rijen.length > 0;
        renderTabs();
        $("gl-v2-pl-aann").hidden = !aannActief;
        if (aannActief) {
            $("gl-v2-pl-empty").hidden = true; $("gl-v2-pl-card").hidden = true; $("gl-v2-pl-kop").hidden = true;
            renderNotices();
            renderAann();
            return;
        }
        var pl0 = actief(), emptyTitle = $("gl-v2-pl-empty-title");
        emptyTitle.textContent = pl0 && !pl0.isHoofd ? "Nog geen taken in " + pl0.naam : "Nog geen planning voor " + emptyTitle.getAttribute("data-project");
        $("gl-v2-pl-voor-help-hoofd").hidden = !pl0 || pl0.isHoofd;
        var anderen = (state.planningen || []).filter(function (p) { return !p.isHoofd && p.id !== state.actiefPlanningId; });
        $("gl-v2-pl-voor-help-andere").hidden = anderen.length === 0;
        if (anderen.length) $("gl-v2-pl-voor-help-voorbeeld").textContent = anderen[0].naam + ":3.2";
        $("gl-v2-pl-empty").hidden = heeft;
        $("gl-v2-pl-card").hidden = !heeft;
        renderKop();
        renderNotices();
        if (!heeft) { toonSelectie(); return; }
        var hasBasis = state.rijen.some(function (r) { return r.basisStart; });
        $("gl-v2-pl-toggle-basis").hidden = !hasBasis;
        if (!hasBasis) ui.basis = false;
        setPressed("gl-v2-pl-toggle-kritiek", ui.kritiek);
        setPressed("gl-v2-pl-toggle-basis", ui.basis);
        setPressed("gl-v2-pl-toggle-verlet", (state.kop || {}).verletMeetellen !== false);
        document.querySelectorAll("#gl-v2-pl-zoom button").forEach(function (b) {
            var on = b.getAttribute("data-scale") === ui.scale;
            b.classList.toggle("is-active", on); b.setAttribute("aria-pressed", on ? "true" : "false");
        });
        var anyOpen = state.rijen.some(function (r) { return r.soort === "fase" && !ui.collapsed[r.sleutel]; });
        $("gl-v2-pl-collapse").querySelector("span").textContent = anyOpen ? "Fases inklappen" : "Alles uitklappen";
        standaardInklappen();
        var scr = $("gl-v2-pl-scroll"), keepTop = scr.scrollTop;
        ensureListW();
        var vis = visibleRows();
        hoverKey = null;
        renderList(vis);
        renderGantt(vis);
        toonSelectie();
        scr.scrollTop = keepTop; // een herteken mag de verticale positie niet verspringen
    }
    // Bij het eerste openen van een planning: de hoofdfases zijn ingeklapt behalve wat nu loopt (59i). Loopt er vandaag niets, dan blijft alles zoals het was.
    function standaardInklappen() {
        var sleutel = String(state.actiefPlanningId || 0);
        if (ui.inklapGedaan[sleutel] || aannActief) return;
        var vandaag = todayIso(), top = state.rijen.filter(function (r) { return r.soort === "fase" && r.niveau === 0; });
        var lopend = top.filter(function (r) { return r.start && r.start <= vandaag && r.einde >= vandaag; });
        ui.inklapGedaan[sleutel] = true;
        if (lopend.length && lopend.length < top.length) top.forEach(function (r) { if (lopend.indexOf(r) >= 0) delete ui.collapsed[r.sleutel]; else ui.collapsed[r.sleutel] = true; });
        saveUi();
    }
    function setPressed(id, on) { var b = $(id); b.setAttribute("aria-pressed", on ? "true" : "false"); }

    // ── Wijzigingsbalk ──
    function showChangeBar(text, undoLabel) {
        var bar = $("gl-v2-pl-changebar");
        $("gl-v2-pl-changebar-text").textContent = text;
        $("gl-v2-pl-undo").textContent = undoLabel || "Ongedaan maken";
        $("gl-v2-pl-undo").hidden = !lastUndo;
        bar.hidden = false;
        planWeg();
    }
    var wegTimer = null;
    function planWeg() {
        window.clearTimeout(wegTimer);
        wegTimer = window.setTimeout(function () {
            var bar = $("gl-v2-pl-changebar");
            if (bar.matches(":hover") || bar.contains(document.activeElement)) { planWeg(); return; }
            bar.hidden = true;
        }, 8000);
    }
    $("gl-v2-pl-changebar-close").addEventListener("click", function () { $("gl-v2-pl-changebar").hidden = true; });
    document.addEventListener("keydown", function (e) {
        if (!(e.ctrlKey || e.metaKey) || e.shiftKey || e.altKey || String(e.key).toLowerCase() !== "z" || !lastUndo || !canWrite) return;
        if (e.target.closest && e.target.closest("input, textarea, select, [contenteditable=true]")) return;
        if (panel || document.querySelector(".modal.show")) return;
        e.preventDefault(); $("gl-v2-pl-undo").click();
    });
    $("gl-v2-pl-undo").addEventListener("click", function () {
        if (!lastUndo) return;
        var snap = lastUndo, wasRedo = undoIsRedo;
        send({ type: "herstel", momentopname: snap }, { silent: true }).then(function (ok) {
            if (!ok) return;
            undoIsRedo = !wasRedo;
            showChangeBar(wasRedo ? "Opnieuw uitgevoerd." : "Ongedaan gemaakt.", wasRedo ? "Ongedaan maken" : "Opnieuw");
        });
    });

    // ── Vorige versies (69r, migratie 183): "Nu" bovenaan, per dag gegroepeerd, verschil met nu, oudere bijladen ──
    var vs = { lijst: [], totaal: 0, max: 150, nu: null, open: null, bezig: false };
    var DAG_KORT = ["zo", "ma", "di", "wo", "do", "vr", "za"];
    function vsPad(n) { return (n < 10 ? "0" : "") + n; }
    function vsUur(d) { return vsPad(d.getHours()) + ":" + vsPad(d.getMinutes()); }
    function vsDag(d) { return DAG_KORT[d.getDay()] + " " + vsPad(d.getDate()) + "/" + vsPad(d.getMonth() + 1); }
    function vsDagVol(d) { return vsDag(d) + "/" + d.getFullYear(); }
    function vsIsoNl(iso) { var m = /^(\d{4})-(\d{2})-(\d{2})/.exec(iso || ""); return m ? m[3] + "/" + m[2] + "/" + m[1] : ""; }
    function vsMiddernacht(d) { return new Date(d.getFullYear(), d.getMonth(), d.getDate()); }
    function vsMaandag(d) { var m = vsMiddernacht(d); m.setDate(m.getDate() - ((m.getDay() + 6) % 7)); return m; }
    // Groep: Vandaag · Gisteren · Deze week · Vorige week · maand en jaar
    function vsGroep(d) {
        var nu = new Date(), vandaag = vsMiddernacht(nu), dag = vsMiddernacht(d), verschil = Math.round((vandaag - dag) / 864e5);
        if (verschil <= 0) return { sleutel: "v", titel: "Vandaag · " + vsDagVol(d), kort: true };
        if (verschil === 1) return { sleutel: "g", titel: "Gisteren · " + vsDagVol(d), kort: true };
        var ma = vsMaandag(nu);
        if (dag >= ma) return { sleutel: "w", titel: "Deze week" };
        var vorigeMa = new Date(ma); vorigeMa.setDate(vorigeMa.getDate() - 7);
        if (dag >= vorigeMa) return { sleutel: "vw", titel: "Vorige week" };
        var maand = d.toLocaleDateString("nl-BE", { month: "long", year: "numeric" });
        return { sleutel: "m" + d.getFullYear() + "-" + d.getMonth(), titel: maand.charAt(0).toUpperCase() + maand.slice(1) };
    }
    function vsInitialen(naam) { var d = String(naam || "?").trim().split(/\s+/); return ((d[0] || "?").charAt(0) + (d.length > 1 ? d[d.length - 1].charAt(0) : "")).toUpperCase(); }
    // Verschil met nu: einde zoveel weken (of werkdagen) vroeger of later, taken meer of minder
    function vsVerschil(v) {
        var nu = vs.nu, delen = [], kleur = "n";
        if (!v.aantalTaken) return { tekst: v.soort === "importeren" ? "lege planning, vóór de import" : "lege planning", kleur: "n" };
        if (nu && nu.einde && v.einde && nu.einde !== v.einde) {
            var dagen = Math.round((isoN(nu.einde) - isoN(v.einde)));
            var abs = Math.abs(dagen), weken = Math.round(abs / 7);
            delen.push((abs < 7 ? abs + (abs === 1 ? " dag" : " dagen") : weken + (weken === 1 ? " week" : " weken")) + (dagen > 0 ? " vroeger" : " later"));
            kleur = dagen > 0 ? "g" : "r";
        }
        if (nu) {
            var t = v.aantalTaken - nu.aantalTaken;
            if (t) delen.push(Math.abs(t) + (Math.abs(t) === 1 ? " taak " : " taken ") + (t > 0 ? "meer" : "minder"));
        }
        return delen.length ? { tekst: delen.join(" · "), kleur: kleur } : { tekst: "gelijk aan nu", kleur: "n" };
    }
    function vsSamenvatting(v) { return v.aantalTaken ? (v.aantalTaken === 1 ? "1 taak" : v.aantalTaken + " taken") + (v.einde ? " · einde " + vsIsoNl(v.einde) : "") : "geen taken"; }
    function vsRender() {
        var lijst = $("gl-v2-pl-vs-lijst"), nu = vs.nu, h = "", vorige = null;
        var cnt = $("gl-v2-pl-vs-cnt");
        cnt.hidden = false;
        cnt.innerHTML = "<b>" + vs.totaal + " van max. " + vs.max + " versies</b><span class=\"gl-v2-pl-vs-prog\"><i style=\"width:" + Math.min(100, Math.round(vs.totaal / vs.max * 1000) / 10) + "%\"></i></span><span class=\"gl-v2-pl-vs-cnt-uitleg\">bij de " + (vs.max + 1) + "ste valt de oudste weg</span>";
        // Nu
        var k = state.kop || {}, deadlineTekst = "";
        var hoofd = (actief() || {}).isHoofd;
        if (hoofd && k.marge != null) deadlineTekst = k.marge < 0 ? " · " + (-k.marge) + " werkdagen na de deadline" : " · " + k.marge + " werkdagen marge";
        h += "<div class=\"gl-v2-pl-vs-nu\"><span class=\"gl-v2-pl-vs-t\">Nu</span><span class=\"gl-v2-pl-vs-m\"><b>Huidige planning</b><small>" + esc(vsSamenvatting({ aantalTaken: nu.aantalTaken, einde: nu.einde })) + esc(deadlineTekst) + "</small></span><span class=\"gl-v2-pl-vs-chip is-g\">huidig</span></div>";
        if (!vs.lijst.length) h += "<p class=\"gl-v2-pl-vs-leeg\">Nog geen vorige versies. Vanaf de volgende wijziging bewaart CPM ze hier.</p>";
        vs.lijst.forEach(function (v) {
            var d = new Date(v.op), g = vsGroep(d), open = vs.open === v.id, vr = vsVerschil(v);
            if (!vorige || vorige !== g.sleutel) { h += "<div class=\"gl-v2-pl-vs-dag\">" + esc(g.titel) + "</div>"; vorige = g.sleutel; }
            var tijd = g.kort ? vsUur(d) : vsDag(d) + " · " + vsUur(d);
            h += "<div class=\"gl-v2-pl-vs-rij" + (open ? " is-open" : "") + "\" title=\"Daarna: " + esc(v.aanleiding.toLowerCase()) + "\">"
                + "<span class=\"gl-v2-pl-vs-t\"><span class=\"is-lang\">" + esc(tijd) + "</span><span class=\"is-kort\">" + esc(vsUur(d)) + "</span></span>"
                + "<span class=\"gl-v2-pl-vs-m\"><b><span class=\"gl-v2-pl-vs-av\" aria-hidden=\"true\">" + esc(vsInitialen(v.naam)) + "</span>" + esc(v.naam || "Onbekend") + "<span class=\"gl-v2-pl-vs-voor\">· stand vóór wijziging</span></b>"
                + "<small>" + esc(vsSamenvatting(v)) + " · <span class=\"gl-v2-pl-vs-d is-" + vr.kleur + "\">" + esc(vr.tekst) + "</span></small></span>"
                + (open ? "<span class=\"gl-v2-pl-vs-chip is-gold\">gekozen</span>"
                    : canWriteBasis ? "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary gl-v2-btn-sm gl-v2-pl-vs-terugzet\" data-vs-id=\"" + v.id + "\"><i class=\"ph ph-arrow-u-up-left\" aria-hidden=\"true\"></i><span class=\"is-lang\">Terugzetten</span><span class=\"is-kort\">Terug</span></button>" : "")
                + (!open && canDelete && cfg.versieVerwijderUrl ? "<button type=\"button\" class=\"gl-v2-icon-btn gl-v2-pl-vs-weg\" data-vs-weg=\"" + v.id + "\" title=\"Deze versie verwijderen\" aria-label=\"Versie verwijderen\"><i class=\"ph ph-trash\" aria-hidden=\"true\"></i></button>" : "")
                + "</div>";
            if (open) h += "<div class=\"gl-v2-pl-vs-cf\"><span><b>Alle plannings van dit project</b> gaan terug naar de stand van <b>" + esc(vsDagVol(d) + " · " + vsUur(d)) + "</b>: " + esc(vsSamenvatting(v)) + ". De huidige stand wordt zelf eerst als versie bewaard, zodat je dit weer ongedaan kan maken.</span>"
                + "<div class=\"gl-v2-pl-vs-cf-bt\"><button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary gl-v2-btn-sm\" data-vs-annuleer>Annuleren</button><button type=\"button\" class=\"gl-v2-btn gl-v2-btn-primary gl-v2-btn-sm\" data-vs-zet=\"" + v.id + "\"><i class=\"ph ph-arrow-u-up-left\" aria-hidden=\"true\"></i>Terugzetten naar " + esc(vsUur(d)) + "</button></div></div>";
        });
        var rest = vs.totaal - vs.lijst.length;
        if (rest > 0) h += "<div class=\"gl-v2-pl-vs-meer\"><button type=\"button\" class=\"gl-v2-btn gl-v2-btn-text\" data-vs-meer" + (vs.bezig ? " disabled" : "") + "><i class=\"ph ph-caret-down\" aria-hidden=\"true\"></i>Oudere versies laden · nog " + rest + "</button></div>";
        lijst.innerHTML = h;
    }
    function vsLaad(meer) {
        vs.bezig = true;
        var url = cfg.versiesUrl + (cfg.versiesUrl.indexOf("?") < 0 ? "?" : "&") + "overslaan=" + (meer ? vs.lijst.length : 0) + "&aantal=20";
        return fetch(url, { credentials: "same-origin", headers: { "Accept": "application/json" } })
            .then(function (r) { if (!r.ok) throw new Error(); return r.json(); })
            .then(function (d) {
                vs.bezig = false;
                if (!d.beschikbaar) { $("gl-v2-pl-vs-cnt").hidden = true; $("gl-v2-pl-vs-lijst").innerHTML = "<p class=\"gl-v2-pl-vs-leeg\">Vorige versies zijn nog niet beschikbaar: migratie 183 moet nog gedraaid worden.</p>"; return; }
                vs.totaal = d.totaal; vs.max = d.max || 150; versieAantal = d.totaal;
                vs.nu = { aantalTaken: d.huidigAantalTaken, einde: d.huidigEinde };
                vs.lijst = meer ? vs.lijst.concat(d.versies) : d.versies;
                vsRender();
            })
            .catch(function () { vs.bezig = false; $("gl-v2-pl-vs-lijst").innerHTML = "<p class=\"gl-v2-pl-vs-leeg\">De versies konden niet opgehaald worden. Probeer het opnieuw.</p>"; });
    }
    function openVersies() {
        var m = modal("gl-v2-pl-vs"); if (!m || !cfg.versiesUrl) return;
        vs = { lijst: [], totaal: 0, max: 150, nu: null, open: null, bezig: false };
        $("gl-v2-pl-vs-cnt").hidden = true;
        $("gl-v2-pl-vs-lijst").innerHTML = "<p class=\"gl-v2-pl-vs-leeg\"><i class=\"ph ph-circle-notch gl-v2-spin\" aria-hidden=\"true\"></i> Versies ophalen …</p>";
        m.show();
        vsLaad(false);
    }
    function vsTerugzetten(v) {
        var d = new Date(v.op), op = vsDag(d) + " · " + vsUur(d);
        modal("gl-v2-pl-vs").hide();
        send({ type: "versieTerugzetten", id: v.id }, { silent: true }).then(function (gelukt) {
            if (!gelukt) return;
            var einde = state.kop && state.kop.einde ? " · einde nu " + vsIsoNl(state.kop.einde) : "";
            showChangeBar("Teruggezet naar " + op + einde, "Ongedaan maken");
        });
    }
    function vsGsm() { return window.matchMedia && window.matchMedia("(max-width: 767.98px)").matches; }
    $("gl-v2-pl-vs-lijst").addEventListener("click", function (e) {
        if (e.target.closest("[data-vs-meer]")) { vsLaad(true); return; }
        if (e.target.closest("[data-vs-annuleer]")) { vs.open = null; vsRender(); return; }
        var weg = e.target.closest("[data-vs-weg]");
        if (weg && canDelete) {
            var vw = vs.lijst.filter(function (x) { return x.id === +weg.getAttribute("data-vs-weg"); })[0]; if (!vw) return;
            var dw = new Date(vw.op), wanneer = vsDagVol(dw) + " · " + vsUur(dw);
            var vraagW = window.GlV2Bevestig ? window.GlV2Bevestig({
                title: "Deze versie verwijderen?",
                desc: "De versie van " + wanneer + " (" + vsSamenvatting(vw) + ") wordt verwijderd. Je kan daarna niet meer naar die stand terug. De planning zelf verandert niet.",
                ok: "Verwijderen", tone: "danger", icon: "ph-trash"
            }) : Promise.resolve(window.confirm("Deze versie verwijderen?"));
            vraagW.then(function (ok) {
                if (!ok) return;
                postJson(cfg.versieVerwijderUrl, { id: vw.id }).then(function (r) {
                    vs.lijst = vs.lijst.filter(function (x) { return x.id !== vw.id; });
                    if (r && r.ok) { vs.totaal = Math.max(0, vs.totaal - 1); versieAantal = vs.totaal; }
                    vsRender();
                    toast(r && r.ok ? "success" : "warning", r && r.ok ? "Versie verwijderd" : "Niet verwijderd", r && r.ok ? "De versie van " + wanneer + " is weg." : (r && r.fout) || "");
                }).catch(function (er) { toast("danger", "Niet verwijderd", er.message || "Probeer het opnieuw."); });
            });
            return;
        }
        var zet = e.target.closest("[data-vs-zet]");
        var v0 = zet && vs.lijst.filter(function (x) { return x.id === +zet.getAttribute("data-vs-zet"); })[0];
        if (v0 && canWriteBasis) { vsTerugzetten(v0); return; }
        var b = e.target.closest("[data-vs-id]"); if (!b || !canWriteBasis) return;
        var v = vs.lijst.filter(function (x) { return x.id === +b.getAttribute("data-vs-id"); })[0]; if (!v) return;
        if (!vsGsm()) { vs.open = v.id; vsRender(); return; }   // computer en tablet: bevestigen in de rij zelf
        // gsm: bevestigen in een blad
        var d = new Date(v.op), vr = vsVerschil(v);
        var vraag = window.GlV2Bevestig ? window.GlV2Bevestig({
            title: "Terugzetten naar " + vsUur(d) + "?",
            desc: vsDagVol(d) + " · " + vsUur(d) + ": " + vsSamenvatting(v) + (vr.kleur !== "n" ? " · " + vr.tekst + " dan nu" : "") + ". Alle plannings van dit project gaan terug naar deze stand. De huidige stand wordt eerst zelf als versie bewaard, zodat je dit weer ongedaan kan maken.",
            ok: "Terugzetten", tone: "success", icon: "ph-arrow-u-up-left"
        }) : Promise.resolve(window.confirm("Terugzetten naar " + vsUur(d) + "?"));
        vraag.then(function (ok) { if (ok) vsTerugzetten(v); });
    });

    // ── Commando's ──
    function token() { var t = document.querySelector("input[name=\"__RequestVerificationToken\"]"); return t ? t.value : ""; }

    // Opdrachten gaan na elkaar naar de server (elke opdracht heeft de versie van de vorige nodig). Met opts.voorlopig staat de wijziging
    // meteen op het scherm: de rijen van de server blijven apart bewaard, zodat een mislukte opdracht weer verdwijnt.
    var wachtrij = Promise.resolve(), voorlopig = [], serverRijen = null, onderweg = 0, opslaanEl = null;
    function kopie(rijen) { return rijen.map(function (r) { return Object.assign({}, r); }); }
    function toonOpslaan() {
        if (!opslaanEl) {
            opslaanEl = document.createElement("div"); opslaanEl.className = "gl-v2-pl-opslaan"; opslaanEl.setAttribute("role", "status");
            opslaanEl.innerHTML = "<i class=\"ph ph-circle-notch\" aria-hidden=\"true\"></i><span>Opslaan en doorrekenen …</span>";
            $("gl-v2-pl-root").appendChild(opslaanEl);
        }
        opslaanEl.hidden = onderweg === 0;
    }
    function weg(wijziging) { var i = voorlopig.indexOf(wijziging); if (i >= 0) voorlopig.splice(i, 1); }
    function draaiTerug(wijziging) {
        if (!wijziging || voorlopig.indexOf(wijziging) < 0) return;
        weg(wijziging);
        state.rijen = kopie(serverRijen);
        voorlopig.forEach(function (w) { w(); });
        if (!voorlopig.length) serverRijen = null;
        render();
    }
    function send(cmd, opts) {
        opts = opts || {};
        if (cmd.planningId === undefined) cmd.planningId = state.actiefPlanningId || 0;
        if (opts.voorlopig) {
            if (!serverRijen) serverRijen = kopie(state.rijen);
            voorlopig.push(opts.voorlopig); opts.voorlopig(); render();
        }
        onderweg++; toonOpslaan();
        var gen = generatie;
        var klaar = wachtrij.then(function () { return gen === generatie ? verstuur(cmd, opts) : false; }).then(function (ok) { onderweg--; toonOpslaan(); return ok; }, function (e) { onderweg--; toonOpslaan(); draaiTerug(opts.voorlopig); throw e; });
        wachtrij = klaar.catch(function () { });
        return klaar;
    }
    function verstuur(cmd, opts) {
        cmd.versie = state.versie || 0;
        return fetch(cfg.commandoUrl, {
            method: "POST", credentials: "same-origin",
            headers: { "Content-Type": "application/json", "RequestVerificationToken": token(), "X-Requested-With": "XMLHttpRequest" },
            body: JSON.stringify(cmd)
        }).then(function (r) {
            if (r.status === 403) throw new Error("Je hebt hier geen recht toe.");
            if (!r.ok) throw new Error("Opslaan mislukt. Probeer het zo opnieuw.");
            return r.json();
        }).then(function (res) {
            if (res.conflict) {
                if (SAMENVOEGBAAR[cmd.type]) return samenvoegen(cmd, opts, res);
                hunVersie(res.staat);
                toast("warning", "Planning herladen", res.fout || "Iemand anders wijzigde de planning intussen.");
                return false;
            }
            if (!res.ok) { draaiTerug(opts.voorlopig); if (opts.onError) opts.onError(res.fout); else toonFout("Dat kan niet", res.fout || "De wijziging is niet bewaard."); return false; }
            verbergFout();
            var vorige = {};
            state.rijen.forEach(function (r) { vorige[r.sleutel] = true; });
            res._nieuw = res.staat.rijen.filter(function (r) { return !vorige[r.sleutel]; });
            state = res.staat;
            if (cmd.type.indexOf("planning") === 0 || cmd.type === "sjabloonToepassen" || cmd.type === "importeren" || cmd.type === "versieTerugzetten") resetView();
            shifted = {};
            (res.verschoven || []).forEach(function (k) { shifted[k] = true; });
            // Wat nog onderweg is, blijft zichtbaar bovenop het antwoord van de server
            weg(opts.voorlopig);
            res._rijen = state.rijen;
            serverRijen = voorlopig.length ? state.rijen : null;
            if (serverRijen) { state.rijen = kopie(serverRijen); voorlopig.forEach(function (w) { w(); }); }
            if (cmd.type !== "herstel") { lastUndo = res.undo; undoIsRedo = false; }
            else lastUndo = res.undo;
            render();
            if (!opts.silent) {
                if (res.samenvatting) showChangeBar(res.samenvatting);
                else if (lastUndo) showChangeBar("Wijziging bewaard.");
            }
            if (opts.after) opts.after(res);
            return true;
        }).catch(function (e) {
            draaiTerug(opts.voorlopig);
            if (opts.onError) opts.onError(e.message); else toonFout("Opslaan mislukt", e.message || "Controleer je verbinding en probeer opnieuw.");
            return false;
        });
    }

    // ── Iemand anders wijzigde intussen (ontwerp 59c): tonen wat, en samenvoegen. Per rij die jullie allebei raakten kies je. ──
    // Een opdracht beschrijft wat jij wil veranderen, niet de hele planning: ze kan dus bovenop de nieuwste stand opnieuw uitgevoerd worden.
    var SAMENVOEGBAAR = { wijzig: 1, taakToevoegen: 1, faseToevoegen: 1, verwijder: 1, verplaats: 1, verschuifFase: 1, voorgangerToevoegen: 1, voorgangerVerwijderen: 1, selectie: 1, basisVastleggen: 1, verletMeetellen: 1 };
    var generatie = 0;   // verhoogt als jouw wachtende wijzigingen vervallen
    function hunVersie(staat) { generatie++; state = staat; shifted = {}; voorlopig = []; serverRijen = null; render(); }
    function naamVan(lijst, id) { var x = (lijst || []).filter(function (g) { return String(g.id) === String(id); })[0]; return x ? x.naam : "niemand"; }
    var VELDEN = [
        ["naam", "naam", function (v) { return v; }], ["duur", "duur", function (v) { return v + " d"; }], ["voorgangers", "voorgangers", function (v) { return v || "geen"; }],
        ["voortgang", "voortgang", function (v) { return v + " %"; }], ["beperking", "beperking", function (v) { return v === 1 ? "vastgepind" : v ? "met datum" : "zo vroeg mogelijk"; }],
        ["beperkingDatum", "datum van de beperking", fmtFull], ["deadline", "deadline", fmtFull], ["werkelijkStart", "werkelijke start", fmtFull], ["werkelijkEinde", "werkelijk einde", fmtFull],
        ["notitie", "notitie", null], ["verantwoordelijkeId", "verantwoordelijke", function (v, s) { return naamVan(s.gebruikers, v); }], ["uitvoerderId", "uitvoerder", function (v, s) { return naamVan(s.uitvoerders, v); }],
        ["lotId", "budgetlot", null], ["teltMee", "telt mee voor de voortgang", null], ["ouderFaseId", "plaats", null]
    ];
    // Wat de ander veranderde: enkel wat iemand invult, niet de data die daaruit volgen
    function verschillen(oud, staat) {
        var voor = {}, uit = {};
        oud.forEach(function (r) { voor[r.sleutel] = r; });
        staat.rijen.forEach(function (n) {
            var o = voor[n.sleutel]; delete voor[n.sleutel];
            if (!o) { uit[n.sleutel] = { rij: n, tekst: "toegevoegd" }; return; }
            var delen = [];
            VELDEN.forEach(function (v) {
                if (String(o[v[0]] == null ? "" : o[v[0]]) === String(n[v[0]] == null ? "" : n[v[0]])) return;
                delen.push(v[2] ? v[1] + " " + v[2](o[v[0]], state) + " → " + v[2](n[v[0]], staat) : v[1] + " gewijzigd");
            });
            if (delen.length) uit[n.sleutel] = { rij: n, tekst: delen.join(", ") };
        });
        Object.keys(voor).forEach(function (k) { uit[k] = { rij: voor[k], tekst: "verwijderd", weg: true }; });
        return uit;
    }
    function metInhoud(rijen, sleutel) {
        var r = rijen.filter(function (x) { return x.sleutel === sleutel; })[0]; if (!r) return [sleutel];
        return [sleutel].concat(r.soort === "fase" ? rijen.filter(function (x) { return x.wbs.indexOf(r.wbs + ".") === 0; }).map(function (x) { return x.sleutel; }) : []);
    }
    // De rijen die jouw opdracht raakt, elk met alles wat eronder valt
    function mijnDoelen(cmd, rijen) {
        var keys = cmd.items ? cmd.items.map(function (i) { return (i.soort === "fase" ? "f" : "t") + i.id; })
            : cmd.type === "wijzig" || cmd.type === "verplaats" ? [(cmd.soort === "fase" ? "f" : "t") + cmd.id]
            : cmd.type === "verschuifFase" ? ["f" + cmd.id]
            : cmd.type === "voorgangerToevoegen" || cmd.type === "voorgangerVerwijderen" ? ["t" + cmd.id] : [];
        return keys.map(function (k) { return { key: k, onder: cmd.type === "wijzig" ? [k] : metInhoud(rijen, k) }; });
    }
    function rijTitel(rijen, key) { var r = rijen.filter(function (x) { return x.sleutel === key; })[0]; return r ? r.wbs + " " + r.naam : "een rij"; }
    function samenvoegen(cmd, opts, res) {
        var oud = serverRijen || state.rijen, anders = verschillen(oud, res.staat), doelen = mijnDoelen(cmd, oud), m = modal("gl-v2-pl-cf");
        if (!m) { hunVersie(res.staat); toast("warning", "Planning herladen", res.fout); return Promise.resolve(false); }
        var botsingen = doelen.map(function (d) {
            var hits = d.onder.filter(function (k) { return anders[k] && anders[k].tekst !== "toegevoegd"; });
            if (!hits.length) return null;
            return { key: d.key, titel: rijTitel(oud, d.key), weg: !!(anders[d.key] && anders[d.key].weg), tekst: hits.map(function (k) { return (k === d.key ? "" : anders[k].rij.wbs + " ") + anders[k].tekst; }).join(" · ") };
        }).filter(Boolean);
        var lijst = Object.keys(anders).map(function (k) { return anders[k]; });
        var wie = res.gewijzigdDoor || "Iemand anders", om = res.gewijzigdOm ? new Date(res.gewijzigdOm) : null;
        var wanneer = om ? " om " + om.toLocaleTimeString("nl-BE", { hour: "2-digit", minute: "2-digit" }) + (om.toDateString() === new Date().toDateString() ? "" : " op " + om.toLocaleDateString("nl-BE")) : "";
        $("gl-v2-pl-cf-wie").textContent = wie + " wijzigde de planning" + wanneer + (lijst.length ? " · " + (lijst.length === 1 ? "1 rij" : lijst.length + " rijen") : "") + ".";
        $("gl-v2-pl-cf-lijst").innerHTML = lijst.slice(0, 8).map(function (c) { return "<li><b>" + esc(c.rij.wbs + " " + c.rij.naam) + "</b> " + esc(c.tekst) + "</li>"; }).join("") + (lijst.length > 8 ? "<li>en " + (lijst.length - 8) + " andere</li>" : "");
        $("gl-v2-pl-cf-mijn").textContent = doelen.length === 0 ? "Jij deed intussen een andere wijziging." : "Jij wijzigde intussen " + (doelen.length === 1 ? rijTitel(oud, doelen[0].key) : doelen.length + " rijen") + ".";
        $("gl-v2-pl-cf-oordeel").textContent = botsingen.length ? "Jullie raakten " + (botsingen.length === 1 ? "dezelfde rij" : "dezelfde " + botsingen.length + " rijen") + ". Kies per rij wat blijft." : "Geen conflict: jullie wijzigingen raken elkaar niet.";
        $("gl-v2-pl-cf-oordeel").classList.toggle("is-botsing", botsingen.length > 0);
        $("gl-v2-pl-cf-keuzes").innerHTML = botsingen.map(function (b, i) {
            return "<div class=\"gl-v2-pl-cf-rij\" data-key=\"" + esc(b.key) + "\"><span><b>" + esc(b.titel) + "</b><small>hun wijziging: " + esc(b.tekst) + "</small></span>" +
                "<span class=\"gl-v2-pl-cf-keuze\" role=\"radiogroup\" aria-label=\"" + esc(b.titel) + "\"><label><input type=\"radio\" name=\"cf" + i + "\" value=\"hun\" checked /> Hun waarde</label>" +
                (b.weg ? "" : "<label><input type=\"radio\" name=\"cf" + i + "\" value=\"mijn\" /> De jouwe</label>") + "</span></div>";
        }).join("");
        if (opslaanEl) opslaanEl.hidden = true;
        m.show();
        return new Promise(function (klaar) {
            var venster = $("gl-v2-pl-cf"), vorm = venster.querySelector("form"), voegSamen = false;
            function opSubmit(e) { e.preventDefault(); voegSamen = true; m.hide(); }
            function opHun() { voegSamen = false; m.hide(); }
            vorm.addEventListener("submit", opSubmit);
            $("gl-v2-pl-cf-hun").addEventListener("click", opHun);
            venster.addEventListener("hidden.bs.modal", function () {
                vorm.removeEventListener("submit", opSubmit); $("gl-v2-pl-cf-hun").removeEventListener("click", opHun);
                var laten = {};
                Array.prototype.forEach.call(venster.querySelectorAll(".gl-v2-pl-cf-rij"), function (rij) { var k = rij.querySelector("input:checked"); if (!k || k.value === "hun") laten[rij.getAttribute("data-key")] = true; });
                var over = doelen.filter(function (d) { return !laten[d.key]; });
                if (!voegSamen || (doelen.length && !over.length)) {
                    hunVersie(res.staat); closePanel(); toonOpslaan();
                    toast("info", "Hun versie staat op het scherm", "Jouw wijziging is niet bewaard.");
                    klaar(false); return;
                }
                if (cmd.items) cmd.items = cmd.items.filter(function (i) { return !laten[(i.soort === "fase" ? "f" : "t") + i.id]; });
                // jouw wijziging (en wat nog wacht) bovenop de nieuwste stand
                state = res.staat; shifted = {};
                if (voorlopig.length) { serverRijen = state.rijen; state.rijen = kopie(serverRijen); voorlopig.forEach(function (w) { w(); }); } else serverRijen = null;
                render(); toonOpslaan();
                klaar(verstuur(cmd, opts));
            }, { once: true });
        });
    }

    // ── Meerdere rijen aanvinken (ontwerp 59a punt 15) ──
    var gekozen = {}, laatstGekozen = null, selBalk = null, selModus = null;
    function vinkAan(key, aan, reeks) {
        var keys = [key];
        if (reeks && laatstGekozen) {
            var zicht = visibleRows().map(function (r) { return r.sleutel; }), a = zicht.indexOf(laatstGekozen), b = zicht.indexOf(key);
            if (a >= 0 && b >= 0) keys = zicht.slice(Math.min(a, b), Math.max(a, b) + 1);
        }
        keys.forEach(function (k) { if (aan) gekozen[k] = true; else delete gekozen[k]; });
        laatstGekozen = key;
        toonSelectie();
    }
    function gekozenRijen() { return state.rijen.filter(function (r) { return gekozen[r.sleutel]; }); }
    function items() { return gekozenRijen().map(function (r) { return { soort: r.soort, id: r.id }; }); }
    function wisSelectie() { gekozen = {}; laatstGekozen = null; toonSelectie(); }
    function selKnop(act, icon, label, cls) { return "<button type=\"button\" data-sel=\"" + act + "\" title=\"" + label + "\" aria-label=\"" + label + "\"" + (cls ? " class=\"" + cls + "\"" : "") + "><i class=\"ph " + icon + "\" aria-hidden=\"true\"></i><span>" + label + "</span></button>"; }
    function toonSelectie() {
        // wat niet meer bestaat valt uit de selectie
        var bestaat = {}; state.rijen.forEach(function (r) { bestaat[r.sleutel] = true; });
        Object.keys(gekozen).forEach(function (k) { if (!bestaat[k]) delete gekozen[k]; });
        var rijen = canWrite && !aannActief ? gekozenRijen() : [], n = rijen.length;
        var inFase = rijen.filter(function (r) { return r.soort === "fase"; }).map(function (r) { return r.wbs + "."; });
        $("gl-v2-pl-list").classList.toggle("is-selecting", n > 0);
        Array.prototype.forEach.call(document.querySelectorAll("#gl-v2-pl-list .gl-v2-pl-r"), function (el) {
            var r = rowByKey(el.getAttribute("data-key")); if (!r) return;
            var aan = !!gekozen[r.sleutel], mee = !aan && inFase.some(function (p) { return r.wbs.indexOf(p) === 0; });
            el.classList.toggle("is-checked", aan); el.classList.toggle("is-mee", mee);
            var c = el.querySelector(".gl-v2-pl-sel"); if (c) c.checked = aan;
        });
        var kop = document.querySelector("#gl-v2-pl-list [data-act=sel-alles]"), zichtbaar = visibleRows();
        if (kop) { var aantal = zichtbaar.filter(function (r) { return gekozen[r.sleutel]; }).length; kop.checked = aantal > 0 && aantal === zichtbaar.length; kop.indeterminate = aantal > 0 && aantal < zichtbaar.length; }
        if (!n) { if (selBalk) selBalk.hidden = true; $("gl-v2-pl-root").classList.remove("heeft-selectie"); return; }
        if (!selBalk) {
            selBalk = document.createElement("div"); selBalk.className = "gl-v2-pl-selbar"; selBalk.setAttribute("role", "toolbar"); selBalk.setAttribute("aria-label", "Acties voor de aangevinkte rijen");
            $("gl-v2-pl-root").appendChild(selBalk);
            selBalk.addEventListener("click", function (e) {
                var b = e.target.closest("[data-sel]"); if (!b) return;
                var meer = $("gl-v2-pl-selmeer"), a = b.getAttribute("data-sel");
                if (a === "meer") { if (meer) meer.hidden = !meer.hidden; return; }
                if (meer) meer.hidden = true;
                selActie(a);
            });
        }
        function groep(label, inhoud) { return "<span class=\"gl-v2-pl-selgroep\"><small>" + label + "</small><span>" + inhoud + "</span></span>"; }
        var nrs = rijen.map(function (r) { return r.wbs; });
        selBalk.classList.toggle("is-tablet", isTablet() || isPhone()); selBalk.classList.toggle("is-phone", isPhone());
        if (isTablet() || isPhone()) {
            var meerKnoppen = "<div class=\"gl-v2-pl-selmeer\" id=\"gl-v2-pl-selmeer\" hidden role=\"menu\"><div class=\"gl-v2-pl-selmeer-pct\" role=\"group\" aria-label=\"Voortgang in procent\"><small>Voortgang</small>" + [0, 25, 50, 75, 100].map(function (p) { return "<button type=\"button\" role=\"menuitem\" data-sel=\"pct-" + p + "\">" + p + " %</button>"; }).join("") + "</div>" +
                "<button type=\"button\" role=\"menuitem\" class=\"gl-v2-pl-ph-only\" data-sel=\"schema\"><i class=\"ph ph-calendar-check\" aria-hidden=\"true\"></i>Volgens schema</button><button type=\"button\" role=\"menuitem\" class=\"gl-v2-pl-ph-only\" data-sel=\"inspringen\"><i class=\"ph ph-arrow-right\" aria-hidden=\"true\"></i>Inspringen</button><button type=\"button\" role=\"menuitem\" class=\"gl-v2-pl-ph-only\" data-sel=\"uitspringen\"><i class=\"ph ph-arrow-left\" aria-hidden=\"true\"></i>Uitspringen</button><button type=\"button\" role=\"menuitem\" data-sel=\"omhoog\"><i class=\"ph ph-arrow-up\" aria-hidden=\"true\"></i>Omhoog</button><button type=\"button\" role=\"menuitem\" data-sel=\"omlaag\"><i class=\"ph ph-arrow-down\" aria-hidden=\"true\"></i>Omlaag</button>" +
                (canDelete ? "<button type=\"button\" role=\"menuitem\" class=\"is-danger\" data-sel=\"verwijder\"><i class=\"ph ph-trash\" aria-hidden=\"true\"></i>Verwijderen…</button>" : "") + "</div>";
            selBalk.innerHTML = "<span class=\"gl-v2-pl-seltel\"><b>" + (n === 1 ? "1 taak" : n + " taken") + "</b></span>" +
                selKnop("voltooid", "ph-check", "Voltooid") + selKnop("schema", "ph-calendar-check", "Volgens schema") + selKnop("verschuif", "ph-arrows-left-right", "Verschuiven") + selKnop("uitvoerder", "ph-hard-hat", "Uitvoerder") +
                selKnop("nieuweFase", "ph-stack", "Nieuwe fase") + selKnop("inspringen", "ph-arrow-right", "Inspringen") + selKnop("uitspringen", "ph-arrow-left", "Uitspringen") +
                "<span class=\"gl-v2-pl-selmeerwrap\">" + selKnop("meer", "ph-dots-three-outline", "Meer") + meerKnoppen + "</span>" +
                "<button type=\"button\" class=\"gl-v2-pl-selx\" data-sel=\"wis\" aria-label=\"Selectie wissen\" title=\"Selectie wissen\"><i class=\"ph ph-x\" aria-hidden=\"true\"></i></button>";
            selBalk.hidden = false; $("gl-v2-pl-root").classList.add("heeft-selectie");
            return;
        }
        selBalk.innerHTML = "<span class=\"gl-v2-pl-seltel\"><b>" + (n === 1 ? "1 rij" : n + " rijen") + "</b><small title=\"" + esc(nrs.join(" · ")) + "\">" + esc(nrs.slice(0, 4).join(" · ") + (nrs.length > 4 ? " …" : "")) + "</small></span>" +
            groep("Structuur", selKnop("uitspringen", "ph-arrow-left", "Uitspringen", "is-icoon") + selKnop("inspringen", "ph-arrow-right", "Inspringen", "is-icoon") + selKnop("omhoog", "ph-arrow-up", "Omhoog", "is-icoon") + selKnop("omlaag", "ph-arrow-down", "Omlaag", "is-icoon")) +
            groep("Status", selKnop("voltooid", "ph-check", "Voltooid") + selKnop("schema", "ph-calendar-check", "Volgens schema") +
                "<span class=\"gl-v2-pl-selpct\" role=\"group\" aria-label=\"Voortgang in procent\">" + [0, 25, 50, 75, 100].map(function (p) { return "<button type=\"button\" data-sel=\"pct-" + p + "\" aria-label=\"Voortgang " + p + " procent\">" + p + "</button>"; }).join("") + "</span>") +
            groep("Wijzigen", selKnop("verschuif", "ph-arrows-left-right", "Verschuiven…") + selKnop("uitvoerder", "ph-hard-hat", "Uitvoerder…") + selKnop("nieuweFase", "ph-stack", "In nieuwe fase…")) +
            (canDelete ? "<span class=\"gl-v2-pl-selgroep is-los\"><span>" + selKnop("verwijder", "ph-trash", "Verwijderen…", "is-danger") + "</span></span>" : "") +
            "<button type=\"button\" class=\"gl-v2-pl-selx\" data-sel=\"wis\" aria-label=\"Selectie wissen\" title=\"Selectie wissen\"><i class=\"ph ph-x\" aria-hidden=\"true\"></i></button>";
        selBalk.hidden = false; $("gl-v2-pl-root").classList.add("heeft-selectie");
    }
    function stuurSelectie(actie, velden, opts) { return send({ type: "selectie", actie: actie, items: items(), velden: velden || {} }, opts); }
    function voorlopigeSelectie(pct) {
        var keys = [];
        gekozenRijen().forEach(function (r) { metInhoud(state.rijen, r.sleutel).forEach(function (k) { if (k.charAt(0) === "t") keys.push(k); }); });
        return function () { keys.forEach(function (k) { voorlopigeVoortgang(k, pct)(); }); };
    }
    function selActie(actie) {
        if (actie === "wis") { wisSelectie(); return; }
        if (actie === "voltooid") { stuurSelectie("voltooid", null, { voorlopig: voorlopigeSelectie(100) }); return; }
        if (actie.indexOf("pct-") === 0) { var p = parseInt(actie.slice(4), 10); stuurSelectie("voortgang", { voortgang: p }, { voorlopig: voorlopigeSelectie(p) }); return; }
        if (actie === "schema" || actie === "omhoog" || actie === "omlaag" || actie === "inspringen" || actie === "uitspringen") { stuurSelectie(actie); return; }
        if (actie === "verwijder") {
            var lijst = items(), n = lijst.length, desc = (n === 1 ? "De aangevinkte rij wordt" : "De " + n + " aangevinkte rijen worden") + " verwijderd, bij een fase ook alles wat erin zit. Taken die erop wachten verliezen die voorganger. Je kan dit ongedaan maken.";
            var vraag = window.GlV2Bevestig ? window.GlV2Bevestig({ title: (n === 1 ? "Rij" : n + " rijen") + " verwijderen?", desc: desc, ok: "Verwijderen", tone: "danger", icon: "ph-trash" }) : Promise.resolve(window.confirm(desc));
            vraag.then(function (ok) { if (ok) send({ type: "verwijder", items: lijst }, { after: wisSelectie }); });
            return;
        }
        openSelVenster(actie);
    }
    var SELTITEL = { verschuif: ["Verschuiven", "Verschuiven"], uitvoerder: ["Uitvoerder kiezen", "Toewijzen"], nieuweFase: ["In een nieuwe fase", "Fase maken"] };
    function openSelVenster(modus) {
        var m = modal("gl-v2-pl-se"); if (!m) return;
        selModus = modus;
        var n = gekozenRijen().length;
        $("gl-v2-pl-se-titel").textContent = SELTITEL[modus][0];
        $("gl-v2-pl-se-ok-t").textContent = SELTITEL[modus][1];
        $("gl-v2-pl-se-zin").textContent = n === 1 ? "Voor de aangevinkte rij" : "Voor de " + n + " aangevinkte rijen";
        $("gl-v2-pl-se-dagen-veld").hidden = modus !== "verschuif";
        $("gl-v2-pl-se-uitv-veld").hidden = modus !== "uitvoerder";
        $("gl-v2-pl-se-naam-veld").hidden = modus !== "nieuweFase";
        $("gl-v2-pl-se-fout").hidden = true;
        $("gl-v2-pl-se-dagen").value = "+5"; $("gl-v2-pl-se-naam").value = "";
        $("gl-v2-pl-se-zoek").value = ""; seUitv = null;
        if (modus === "uitvoerder") seUitvLijst();
        if (modus === "nieuweFase") seFasePlaats();
        $("gl-v2-pl-se-gevolg").hidden = true;
        if (modus === "verschuif") seDagen(5);
        m.show();
    }
    var seUitv = null, seNr = 0, seKlok = 0;
    function seDagen(d) {
        $("gl-v2-pl-se-dagen").value = (d > 0 ? "+" : "") + d;
        Array.prototype.forEach.call(document.querySelectorAll("#gl-v2-pl-se [data-se-dagen]"), function (b) { b.setAttribute("aria-pressed", String(+b.getAttribute("data-se-dagen") === d)); });
        seGevolg();
    }
    function seLees() { var t = $("gl-v2-pl-se-dagen").value.trim().replace("−", "-"); var d = Number(t); return t !== "" && Number.isInteger(d) && Math.abs(d) <= 2000 ? d : null; }
    // Wat verschuiven doet, rekent de server uit zonder te bewaren
    function seGevolg() {
        window.clearTimeout(seKlok); var nr = ++seNr, vak = $("gl-v2-pl-se-gevolg"), d = seLees();
        if (!state.proefKan || !d) { vak.hidden = true; return; }
        seKlok = window.setTimeout(function () {
            proef({ type: "selectie", actie: "verschuif", items: items(), velden: { dagen: d } }).then(function (res) {
                if (nr !== seNr || selModus !== "verschuif") return;
                if (!res) { vak.hidden = true; return; }
                if (!res.ok) { vak.querySelector("span").textContent = res.fout || "Dit kan niet."; vak.hidden = false; return; }
                var oud = state.kop || {}, nu = res.staat.kop || {}, n = (res.verschoven || []).length;
                var delen = [n === 0 ? "geen andere taken schuiven mee" : n === 1 ? "1 opvolger schuift mee" : n + " opvolgers schuiven mee"];
                delen.push(oud.einde === nu.einde ? "het einde blijft " + fmtFull(nu.einde) : "einde " + fmtFull(oud.einde) + " → <b>" + fmtFull(nu.einde) + "</b>");
                if (nu.marge != null && oud.marge != null && nu.marge !== oud.marge) delen.push("marge op de deadline " + oud.marge + " → " + nu.marge + " werkdagen");
                vak.querySelector("span").innerHTML = "<b>Gevolg:</b> " + delen.join(" · ") + ".";
                vak.hidden = false;
            });
        }, 450);
    }
    function seUitvLijst() {
        var q = $("gl-v2-pl-se-zoek").value.trim().toLowerCase();
        var l = (state.uitvoerders || []).filter(function (u) { return u.inProject && (!q || u.naam.toLowerCase().indexOf(q) >= 0); });
        function keuze(id, naam, onder, kleur) {
            var aan = seUitv === id;
            return "<button type=\"button\" role=\"option\" aria-selected=\"" + aan + "\" data-se-uitv=\"" + id + "\"><span class=\"gl-v2-pa-sw " + kleur + "\" aria-hidden=\"true\"></span><span><b>" + esc(naam) + "</b><small>" + esc(onder) + "</small></span>" + (aan ? "<i class=\"ph ph-check\" aria-hidden=\"true\"></i>" : "") + "</button>";
        }
        $("gl-v2-pl-se-uitvlijst").innerHTML = l.map(function (u, i) {
            var n = state.rijen.filter(function (r) { return r.soort === "taak" && r.uitvoerderEffectiefId === u.id; }).length;
            var c = u.contractStatus === "getekend" ? "contract getekend" : u.contractStatus === "niet getekend" ? "contract niet getekend" : "geen contract";
            return keuze(u.id, u.naam, c + " · " + n + (n === 1 ? " taak" : " taken"), "c" + (i % 8 + 1));
        }).join("") + keuze(0, "Geen uitvoerder", "de taken volgen de fase", "c0") + (!l.length && q ? "<p class=\"gl-v2-pa-leeg\">Geen leverancier gevonden.</p>" : "");
    }
    function seFasePlaats() {
        var rijen = gekozenRijen(), eerste = rijen[0]; if (!eerste) return;
        var ouder = state.rijen.filter(function (r) { return r.soort === "fase" && r.id === eerste.ouderFaseId; })[0];
        $("gl-v2-pl-se-plaats").innerHTML = "<p>De fase komt op de plaats van <b>" + esc(eerste.wbs) + "</b>" + (ouder ? ", binnen <b>" + esc(ouder.wbs + " " + ouder.naam) + "</b>" : "") + ":</p><span>" +
            rijen.slice(0, 8).map(function (r) { return "<em>" + esc(r.wbs + " " + r.naam) + "</em>"; }).join("") + (rijen.length > 8 ? "<em>en " + (rijen.length - 8) + " andere</em>" : "") + "</span>";
    }
    var seModal = $("gl-v2-pl-se");
    if (seModal) {
        seModal.addEventListener("click", function (e) {
            var t;
            if ((t = e.target.closest("[data-se-dagen]"))) seDagen(+t.getAttribute("data-se-dagen"));
            else if ((t = e.target.closest("[data-se-stap]"))) seDagen(Math.max(-2000, Math.min(2000, (seLees() || 0) + (+t.getAttribute("data-se-stap")))));
            else if ((t = e.target.closest("[data-se-uitv]"))) { seUitv = +t.getAttribute("data-se-uitv"); $("gl-v2-pl-se-fout").hidden = true; seUitvLijst(); var k = $("gl-v2-pl-se-uitvlijst").querySelector("[aria-selected=true]"); if (k) k.focus(); }
        });
        $("gl-v2-pl-se-dagen").addEventListener("input", function () { var d = seLees(); Array.prototype.forEach.call(seModal.querySelectorAll("[data-se-dagen]"), function (b) { b.setAttribute("aria-pressed", String(+b.getAttribute("data-se-dagen") === d)); }); seGevolg(); });
        $("gl-v2-pl-se-zoek").addEventListener("input", seUitvLijst);
        $("gl-v2-pl-se-zoek").addEventListener("keydown", function (e) { if (e.key === "Enter") e.preventDefault(); });
    }
    if (seModal) seModal.querySelector("form").addEventListener("submit", function (e) {
        e.preventDefault();
        function fout(t) { var f = $("gl-v2-pl-se-fout"); f.textContent = t; f.hidden = false; }
        var velden = {};
        if (selModus === "verschuif") {
            var d = seLees();
            if (!d) { fout("Vul een aantal werkdagen in. Negatief is vroeger."); return; }
            velden.dagen = d;
        } else if (selModus === "uitvoerder") { if (seUitv === null) { fout("Kies een uitvoerder."); return; } velden.uitvoerder = seUitv; }
        else { var naam = $("gl-v2-pl-se-naam").value.trim(); if (!naam) { fout("Geef de fase een naam."); return; } velden.naam = naam; }
        modal("gl-v2-pl-se").hide();
        stuurSelectie(selModus, velden, selModus === "nieuweFase" ? { after: wisSelectie } : undefined);
    });
    document.addEventListener("keydown", function (e) {
        if (e.target.closest && e.target.closest(".modal")) return;   // Esc in een venster sluit enkel dat venster
        if (e.key === "Escape" && selBalk && !selBalk.hidden && !panel && !drag && !koppel && !document.querySelector(".modal.show, .gl-v2-menu.is-open, .gl-v2-select-panel.is-open")) wisSelectie();
    });

    // ── Inline bewerken (naam, duur, voorgangers) ──
    function startEdit(cell, key, field) {
        var r = rowByKey(key); if (!r || cell.querySelector("input")) return;
        var oud = field === "duur" ? String(r.duur) : field === "voorgangers" ? (r.voorgangers || "") : r.naam;
        var input = document.createElement("input");
        input.type = field === "duur" ? "number" : "text";
        if (field === "duur") { input.min = "0"; input.max = "2000"; input.inputMode = "numeric"; }
        input.className = "gl-v2-pl-inline"; input.value = oud; input.setAttribute("aria-label", field === "duur" ? "Duur in werkdagen" : field === "voorgangers" ? "Voorgangers" : "Naam");
        var original = cell.innerHTML;
        cell.innerHTML = ""; cell.appendChild(input); input.focus(); input.select();
        var done = false;
        function stop(save) {
            if (done) return; done = true;
            var nieuw = input.value.trim();
            if (!save || nieuw === oud.trim()) { cell.innerHTML = original; return; }
            if (field === "naam" && !nieuw) { cell.innerHTML = original; return; }
            var velden = {}; velden[field] = field === "duur" ? parseInt(nieuw, 10) : nieuw;
            if (field === "duur" && isNaN(velden.duur)) { cell.innerHTML = original; return; }
            var nu = field === "naam" ? voorlopigeNaam(key, nieuw) : field === "duur" && r.soort === "taak" ? voorlopigeDuur(key, velden.duur) : null;
            send({ type: "wijzig", soort: r.soort, id: r.id, velden: velden }, { voorlopig: nu, onError: function (f) { if (!nu) cell.innerHTML = original; toonFout("Dat kan niet", f); } });
        }
        input.addEventListener("keydown", function (e) {
            if (e.key === "Enter") { e.preventDefault(); stop(true); }
            else if (e.key === "Escape") { e.preventDefault(); stop(false); }
        });
        input.addEventListener("blur", function () { stop(true); });
    }

    // ── Lijst-interactie ──
    $("gl-v2-pl-list").addEventListener("click", function (e) {
        if (e.target.closest("[data-act=sel-alles]")) { var aan = e.target.checked; visibleRows().forEach(function (x) { if (aan) gekozen[x.sleutel] = true; else delete gekozen[x.sleutel]; }); toonSelectie(); return; }
        var rowEl = e.target.closest(".gl-v2-pl-r"); if (!rowEl) return;
        if (e.target.closest("[data-act=sel]")) { vinkAan(rowEl.getAttribute("data-key"), e.target.checked, e.shiftKey); return; }
        var key = rowEl.getAttribute("data-key"), r = rowByKey(key); if (!r) return;
        if (e.target.closest(".gl-v2-pl-rowmenu") || e.target.closest("[data-grip]")) return;
        var caret = e.target.closest("[data-act=caret]");
        if (caret) { ui.collapsed[key] = !ui.collapsed[key]; saveUi(); render(); return; }
        var sm = e.target.closest("[data-act=schijf-markeer]");
        if (sm && canWrite) { schijfMarkeerLijst(String(sm.getAttribute("data-stage")).split(",").map(function (x) { return parseInt(x, 10); }).filter(function (x) { return x > 0; })); return; }
        var tick = e.target.closest("[data-act=tick]");
        if (tick && canWrite) { var pct = r.afgerond ? 0 : 100; send({ type: "wijzig", soort: "taak", id: r.id, velden: { voortgang: pct } }, { voorlopig: voorlopigeVoortgang(r.sleutel, pct) }); return; }
        var add = e.target.closest("[data-act=add-in]");
        if (add && canWrite) { openNieuwTaak({ sectieId: r.id }); return; }
        var ed = e.target.closest("[data-edit]");
        if (ed && canWrite && !(r.soort === "fase" && ed.getAttribute("data-edit") !== "naam")) { selected = key; markSelected(); startEdit(ed, key, ed.getAttribute("data-edit")); return; }
        selected = key; markSelected();
        if (gantt) gantt.scrollToKey(key, $("gl-v2-pl-scroll"));
        if (canWrite) openEdit(key);
    });

    // ── Rijmenu (⋯) ──
    var menuKey = null;
    document.addEventListener("pointerdown", function (e) {
        var trig = e.target.closest(".gl-v2-pl-rowmenu"); if (!trig) return;
        var rowEl = trig.closest(".gl-v2-pl-r"); if (!rowEl) return;
        menuKey = rowEl.getAttribute("data-key");
        buildMenu(rowByKey(menuKey));
    }, true);
    document.addEventListener("keydown", function (e) {
        if ((e.key === "Enter" || e.key === " ") && e.target.closest && e.target.closest(".gl-v2-pl-rowmenu")) {
            var rowEl = e.target.closest(".gl-v2-pl-r"); if (rowEl) { menuKey = rowEl.getAttribute("data-key"); buildMenu(rowByKey(menuKey)); }
        }
    }, true);

    // Rechtsklik op een rij in de lijst of op een balk/rij in de grafiek: hetzelfde menu als ⋯, bij de muis
    $("gl-v2-pl-scroll").addEventListener("contextmenu", function (e) {
        if (!canWrite || !window.GlV2Menu || e.target.closest(".gl-v2-pl-split, input, textarea")) return;
        var rowEl = e.target.closest(".gl-v2-pl-r"), key = null;
        if (rowEl) key = rowEl.getAttribute("data-key");
        else if (gantt && e.target.closest(".gl-v2-pl-chart")) key = gantt.keyAt(e.clientY);
        var r = key ? rowByKey(key) : null;
        if (!r) return;
        e.preventDefault();
        openRijMenu(key, e.clientX, e.clientY);
    });
    // Gsm (69q): "Bewaar" in de donkere kop doet hetzelfde als Opslaan onderaan
    var bewaarKop = $("gl-v2-pl-panel-bewaar");
    if (bewaarKop) bewaarKop.addEventListener("click", function () { var o = $("gl-v2-pl-panel-save"); if (o && !o.disabled) o.click(); });
    var lang = null;
    function langStop() { if (lang) { window.clearTimeout(lang.timer); lang = null; } }
    function langKoppel() {
    scrollEl.addEventListener("pointerdown", function (e) {
        langStop();
        if (e.pointerType === "mouse" || !canWrite || (e.button != null && e.button > 0) || !window.GlV2Menu) return;
        if (e.target.closest("input, textarea, button:not(.gl-v2-gantt-bar), .gl-v2-pl-split, [data-grip], .gl-v2-pl-knoop, .gl-v2-gantt-linkhit")) return;
        var rij = e.target.closest(".gl-v2-pl-r"), balk = e.target.closest(".gl-v2-gantt-bar"), key = rij ? rij.getAttribute("data-key") : balk ? balk.getAttribute("data-key") : null;
        if (!key) return;
        lang = { x: e.clientX, y: e.clientY, timer: window.setTimeout(function () {
            var l = lang; lang = null; if (!l || !rowByKey(key)) return;
            if (navigator.vibrate) navigator.vibrate(12);
            suppressClick = true; window.setTimeout(function () { suppressClick = false; }, 600);   // de loslaat-klik opent niets
            openRijMenu(key, l.x, l.y);
        }, 520) };
    });
    scrollEl.addEventListener("pointermove", function (e) { if (lang && Math.abs(e.clientX - lang.x) + Math.abs(e.clientY - lang.y) > 10) langStop(); });
    ["pointerup", "pointercancel", "scroll"].forEach(function (ev) { scrollEl.addEventListener(ev, langStop, { passive: true }); });
    }
    function openRijMenu(key, x, y) {
        var r = rowByKey(key); if (!r || !window.GlV2Menu) return;
        window.GlV2Menu.closeAll();
        menuKey = key; selected = key; markSelected();
        buildMenu(r);
        var menu = $("gl-v2-pl-menu"), backdrop = document.getElementById("gl-v2-menu-backdrop");
        menu.classList.add("is-open");
        if (backdrop) backdrop.classList.add("is-open");
        if (window.innerWidth >= 768) {
            var w = menu.offsetWidth || 224, h = menu.offsetHeight || 300;
            menu.style.left = Math.max(12, Math.min(x, window.innerWidth - w - 12)) + "px";
            menu.style.top = Math.max(12, Math.min(y, window.innerHeight - h - 12)) + "px";
        }
    }

    // Scrollen (pagina of planning) sluit het menu: het staat op vaste coördinaten en zou anders naast de rij blijven hangen
    window.addEventListener("scroll", function (e) {
        var menu = $("gl-v2-pl-menu");
        if (!menu || !menu.classList.contains("is-open")) return;
        if (e.target && e.target.nodeType === 1 && menu.contains(e.target)) return;
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
    }, true);

    // ── Balken slepen (verschuiven, duur, voortgang), toetsenbord op een balk en rijen slepen ──
    var DAG = 86400000;
    function isoN(iso) { var p = iso.split("-"); return Math.round(Date.UTC(+p[0], +p[1] - 1, +p[2]) / DAG); }
    function nIso(n) { var d = new Date(n * DAG), z = function (v) { return (v < 10 ? "0" : "") + v; }; return d.getUTCFullYear() + "-" + z(d.getUTCMonth() + 1) + "-" + z(d.getUTCDate()); }
    function nietWerk() {
        if (state._nwRef !== state.nietWerkdagen) { state._nw = {}; (state.nietWerkdagen || []).forEach(function (n) { state._nw[n.datum] = true; }); state._nwRef = state.nietWerkdagen; }
        return state._nw;
    }
    function isWerkdag(n) { var w = (new Date(n * DAG).getUTCDay() + 6) % 7; return w < 5 && !nietWerk()[nIso(n)]; }
    function volgendeWerkdag(n, richting) { var g = 0; while (!isWerkdag(n) && g++ < 400) n += richting || 1; return n; }
    function werkdagenTot(startN, eindN) { var c = 0; for (var n = startN; n <= eindN; n++) if (isWerkdag(n)) c++; return c; }
    function verschuifWerkdagen(startN, k) { var n = startN, stap = k < 0 ? -1 : 1; for (var i = 0; i < Math.abs(k); i++) { n += stap; n = volgendeWerkdag(n, stap); } return n; }

    var dragLabel = null, drag = null;
    function zetDragLabel(x, y, tekst) {
        if (!dragLabel) { dragLabel = document.createElement("div"); dragLabel.className = "gl-v2-pl-draglabel"; $("gl-v2-pl-root").appendChild(dragLabel); }
        dragLabel.textContent = tekst; dragLabel.style.left = (x + 14) + "px"; dragLabel.style.top = (y - 34) + "px";
    }
    function wisDragLabel() { if (dragLabel && dragLabel.parentNode) dragLabel.parentNode.removeChild(dragLabel); dragLabel = null; }

    // ── Meteen tonen wat er verandert (de server rekent daarna de opvolgers door) ──
    function eindeVan(startIso, duur) { return duur <= 1 ? startIso : nIso(verschuifWerkdagen(isoN(startIso), duur - 1)); }
    // Een fase loopt van de vroegste start tot het laatste einde van wat erin zit
    function fasesBijwerken() {
        state.rijen.forEach(function (f) {
            if (f.soort !== "fase") return;
            var in_ = state.rijen.filter(function (x) { return x.soort === "taak" && x.start && x.wbs.indexOf(f.wbs + ".") === 0; });
            if (!in_.length) return;
            f.start = in_.reduce(function (a, x) { return x.start < a ? x.start : a; }, in_[0].start);
            f.einde = in_.reduce(function (a, x) { return x.einde > a ? x.einde : a; }, in_[0].einde);
            f.duur = werkdagenTot(isoN(f.start), isoN(f.einde));
        });
    }
    function voorlopigeStart(key, startIso) {
        return function () { var r = rowByKey(key); if (!r) return; r.start = startIso; r.einde = eindeVan(startIso, r.duur); if (r.beperking !== 1) r.beperking = 2; r.beperkingDatum = startIso; fasesBijwerken(); };
    }
    function voorlopigeDuur(key, duur) {
        return function () { var r = rowByKey(key); if (!r || !r.start) return; r.duur = duur; r.isMijlpaal = duur === 0; r.einde = eindeVan(r.start, duur); fasesBijwerken(); };
    }
    function voorlopigeVoortgang(key, pct) { return function () { var r = rowByKey(key); if (!r) return; r.voortgang = pct; r.afgerond = pct >= 100; }; }
    function voorlopigeNaam(key, naam) { return function () { var r = rowByKey(key); if (r) r.naam = naam; }; }
    function voorlopigeFase(key, nieuwe) {
        return function () {
            if (!rowByKey(key)) return;
            Object.keys(nieuwe).forEach(function (k) { var r = rowByKey(k); if (r) { r.start = nieuwe[k]; r.einde = eindeVan(r.start, r.duur); } });
            fasesBijwerken();
        };
    }
    // ── Tot waar mag het: de server geeft per taak de vroegst mogelijke start (voorgangers en start van het project) ──
    function grens(r) { return r.beperking === 1 || !r.vroegsteStart ? null : r.vroegsteStart; }   // een vastgepinde taak mag overal
    function waarom(r) { return r.vroegsteDoor ? "wacht op " + r.vroegsteDoor : "niet vóór de start van de planning"; }
    function begrensTaak(r, iso) {
        if (r.werkelijkStart) return { start: r.start, reden: "al gestart" };
        var g = grens(r);
        if (g && iso < r.start && iso < g) return { start: g < r.start ? g : r.start, reden: waarom(r) };
        return { start: iso, reden: null };
    }
    // Wat elke taak in de fase werkelijk doet als je de fase k werkdagen verschuift: wie begrensd is, blijft staan, en wie daarop wacht ook
    function planFase(f, k) {
        var taken = state.rijen.filter(function (x) { return x.soort === "taak" && !x.afgerond && x.start && x.wbs.indexOf(f.wbs + ".") === 0; });
        var binnen = {}, delta = {}, reden = null;
        taken.forEach(function (t) { binnen["t" + t.id] = t; });
        function interne(t) { return (t.voorgangerLinks || []).filter(function (l) { return binnen["t" + l.taakId]; }); }
        function eigen(t) {
            if (t.werkelijkStart) { reden = reden || t.wbs + " is al gestart"; return 0; }
            var g = grens(t);
            if (k >= 0 || !g) return k;
            var ruimte = Math.min(0, werkdagenVerschil(isoN(t.start), isoN(g)));
            if (ruimte > k) { if (!interne(t).length) reden = reden || t.wbs + " " + waarom(t); return ruimte; }
            return k;
        }
        taken.forEach(function (t) { delta[t.sleutel] = eigen(t); });
        if (k < 0) for (var ronde = 0; ronde < taken.length; ronde++) {
            var gewijzigd = false;
            taken.forEach(function (t) {
                var l = interne(t); if (!l.length) return;
                var houdt = Math.max.apply(null, l.map(function (x) { return delta["t" + x.taakId]; }));
                if (houdt > delta[t.sleutel]) { delta[t.sleutel] = houdt; gewijzigd = true; }
            });
            if (!gewijzigd) break;
        }
        var nieuwe = {}, verst = 0;
        taken.forEach(function (t) {
            var d = delta[t.sleutel];
            if (d) nieuwe[t.sleutel] = nIso(verschuifWerkdagen(isoN(t.start), d));
            if (Math.abs(d) > Math.abs(verst)) verst = d;
        });
        var start = taken.reduce(function (a, t) { var s = nieuwe[t.sleutel] || t.start; return !a || s < a ? s : a; }, null);
        state.rijen.forEach(function (x) { if (x.soort === "taak" && x.afgerond && x.start && x.wbs.indexOf(f.wbs + ".") === 0 && x.start < start) start = x.start; });
        return { k: verst, nieuwe: nieuwe, start: start || f.start, reden: reden };
    }
    // De balken tijdens het slepen op hun werkelijke plaats zetten
    function zetBalken(plan, f, px) {
        [f].concat(state.rijen.filter(function (x) { return x.wbs.indexOf(f.wbs + ".") === 0; })).forEach(function (x) {
            var b = document.querySelector("#gl-v2-pl-gantt .gl-v2-gantt-bar[data-key=\"" + x.sleutel + "\"]"); if (!b || !x.start) return;
            var nieuw = x.soort === "taak" ? (plan.nieuwe[x.sleutel] || x.start)
                : x === f ? plan.start
                : state.rijen.filter(function (t) { return t.soort === "taak" && t.start && t.wbs.indexOf(x.wbs + ".") === 0; }).reduce(function (a, t) { var s = plan.nieuwe[t.sleutel] || t.start; return !a || s < a ? s : a; }, null) || x.start;
            b.style.transform = nieuw === x.start ? "" : "translateX(" + ((isoN(nieuw) - isoN(x.start)) * px) + "px)";
        });
    }
    function focusBalk(key) { var b = document.querySelector("#gl-v2-pl-gantt .gl-v2-gantt-bar[data-key=\"" + key + "\"]"); if (b) b.focus(); }

    // Een taak naar een nieuwe startdatum: "niet eerder beginnen dan" (of "moet beginnen op" als ze al vastgepind is)
    function schuifTaak(r, nieuweStartIso, refocus) {
        var mag = begrensTaak(r, nieuweStartIso);
        if (mag.start === r.start) {
            if (nieuweStartIso !== r.start) { render(); toast("info", "De taak kan niet verschuiven", mag.reden.charAt(0).toUpperCase() + mag.reden.slice(1) + "."); if (refocus) focusBalk(r.sleutel); }
            return;
        }
        nieuweStartIso = mag.start;
        var key = r.sleutel;
        send({ type: "wijzig", soort: "taak", id: r.id, velden: { beperking: r.beperking === 1 ? 1 : 2, beperkingDatum: nieuweStartIso } }, {
            silent: false,
            voorlopig: voorlopigeStart(key, nieuweStartIso),
            after: function (res) {
                var nu = (res._rijen || []).filter(function (x) { return x.sleutel === key; })[0];
                if (nu && nu.start !== nieuweStartIso) toast("info", "De taak start op " + fmtFull(nu.start), "Een voorganger of een andere beperking bepaalt de start. Pas de voorganger of de wachttijd aan om vroeger te starten.");
                if (refocus) focusBalk(key);
            }
        });
        if (refocus) focusBalk(key);
    }
    function zetVoortgang(r, pct, refocus) {
        if (pct === r.voortgang) return;
        var key = r.sleutel;
        send({ type: "wijzig", soort: "taak", id: r.id, velden: { voortgang: pct } }, { voorlopig: voorlopigeVoortgang(key, pct), after: function () { if (refocus) focusBalk(key); } });
        if (refocus) focusBalk(key);
    }

    // Een hele fase verschuiven: de server past aan wat de fase op haar plaats houdt, de rest volgt de voorgangers
    function schuifFase(r, dagenVerschil, refocus) {
        if (!dagenVerschil) { render(); return; }
        var plan = planFase(r, dagenVerschil);
        if (!plan.k) { render(); toast("info", "De fase kan niet verschuiven", plan.reden ? plan.reden.charAt(0).toUpperCase() + plan.reden.slice(1) + "." : "Niets in de fase kan van plaats veranderen."); if (refocus) focusBalk(r.sleutel); return; }
        var key = r.sleutel, gevraagd = plan.start;
        send({ type: "verschuifFase", id: r.id, velden: { dagen: plan.k } }, {
            voorlopig: voorlopigeFase(key, plan.nieuwe),
            after: function (res) {
                var nu = (res._rijen || []).filter(function (x) { return x.sleutel === key; })[0];
                if (nu && nu.start !== gevraagd) toast("info", "De fase start op " + fmtFull(nu.start), "Een voorganger, een afgeronde of een gestarte taak houdt haar tegen. Pas die voorganger of de wachttijd aan om verder te schuiven.");
                if (refocus) focusBalk(key);
            }
        });
        if (refocus) focusBalk(key);
    }
    // Werkdagen tussen de huidige en de nieuwe start (negatief = vroeger)
    function werkdagenVerschil(vanN, totN) { return totN >= vanN ? werkdagenTot(vanN + 1, totN) : -werkdagenTot(totN, vanN - 1); }

    // Waar op de balk pak je ze vast: rechterrand = duur, voortgangsstreepje = voortgang, de rest = verschuiven
    function dragModeBij(x, rect, r) {
        if (r.soort !== "fase" && !r.isMijlpaal && !r.afgerond) {
            if (rect.right - x <= 6 && rect.width > 18) return "duur";
            if (r.voortgang > 0 && r.voortgang < 100 && Math.abs(x - (rect.left + rect.width * r.voortgang / 100)) <= 4) return "voortgang";
        }
        return "move";
    }
    // Aanwijzer boven een balk: pijltje links-rechts op de rand en het streepje, anders de handpalm (zie CSS)
    $("gl-v2-pl-gantt").addEventListener("pointermove", function (e) {
        if (drag || e.pointerType !== "mouse") return;
        var bar = e.target.closest ? e.target.closest(".gl-v2-gantt-bar") : null; if (!bar) return;
        var r = canWrite ? rowByKey(bar.getAttribute("data-key")) : null;
        var m = r && r.soort !== "fase" && r.start ? dragModeBij(e.clientX, bar.getBoundingClientRect(), r) : "move";
        if (bar.getAttribute("data-drag") !== m) bar.setAttribute("data-drag", m);
    });
    $("gl-v2-pl-gantt").addEventListener("pointerdown", function (e) {
        if (!canWrite || !gantt || e.button !== 0) return;
        var knoop = e.target.closest(".gl-v2-pl-knoop");
        if (knoop) { e.preventDefault(); startKoppel(knoop, e); return; }   // ook met de vinger
        if (e.pointerType === "touch") return;
        var bar = e.target.closest(".gl-v2-gantt-bar"); if (!bar) return;
        var r = rowByKey(bar.getAttribute("data-key")); if (!r || !r.start) return;
        var rect = bar.getBoundingClientRect(), mode = r.soort === "fase" ? "fase" : dragModeBij(e.clientX, rect, r);
        if (r.afgerond && (mode === "move" || mode === "fase")) return;   // een afgeronde taak of fase schuift niet
        drag = { r: r, bar: bar, mode: mode, x0: e.clientX, rect: rect, px: gantt.px, moved: false, bereik: null };
    });
    document.addEventListener("pointermove", function (e) {
        if (!drag) return;
        if (e.buttons === 0) { eindeDrag(false); return; }
        var dx = e.clientX - drag.x0;
        if (!drag.moved && Math.abs(dx) < 4) return;
        if (!drag.moved) { drag.moved = true; wisKnopen(); document.body.classList.add("gl-v2-pl-is-dragging"); document.body.setAttribute("data-pl-drag", drag.mode); }
        var r = drag.r, px = drag.px || 1, tekst = "";
        if (drag.mode === "fase") {
            var df = Math.round(dx / px), nf = volgendeWerkdag(isoN(r.start) + df, df < 0 ? -1 : 1);
            var gevraagd = werkdagenVerschil(isoN(r.start), nf), plan = planFase(r, gevraagd);
            drag.bereik = gevraagd; zetBalken(plan, r, px);
            tekst = "Fase start " + fmtFull(plan.start) + (plan.k ? " · " + (plan.k > 0 ? "+" : "−") + dagen(Math.abs(plan.k)) : "") + (gevraagd < 0 && plan.reden ? " · " + plan.reden : "");
        } else if (drag.mode === "move") {
            var dd = Math.round(dx / px), s = volgendeWerkdag(isoN(r.start) + dd, dd < 0 ? -1 : 1), mag = begrensTaak(r, nIso(s));
            drag.bereik = nIso(s);
            drag.bar.style.transform = "translateX(" + ((isoN(mag.start) - isoN(r.start)) * px) + "px)";
            tekst = "Start " + fmtFull(mag.start) + (mag.reden ? " · " + mag.reden : "");
        } else if (drag.mode === "duur") {
            var sN = isoN(r.start), eN = Math.max(sN, isoN(r.einde) + Math.round(dx / px));
            drag.bereik = werkdagenTot(sN, eN) || 1;
            drag.bar.style.width = ((eN - sN + 1) * px) + "px";
            tekst = dagen(drag.bereik);
        } else {
            var pct = Math.max(0, Math.min(100, Math.round(((e.clientX - drag.rect.left) / drag.rect.width * 100) / 5) * 5));
            drag.bereik = pct;
            var pg = drag.bar.querySelector(".gl-v2-gantt-progress"); if (pg) pg.style.width = pct + "%";
            tekst = pct + " % klaar";
        }
        zetDragLabel(e.clientX, e.clientY, tekst);
    });
    function eindeDrag(commit) {
        if (!drag) return;
        var d = drag; drag = null;
        document.body.classList.remove("gl-v2-pl-is-dragging"); document.body.removeAttribute("data-pl-drag"); wisDragLabel();
        if (!d.moved) return;
        suppressClick = true; window.setTimeout(function () { suppressClick = false; }, 0);
        d.bar.style.transform = ""; d.bar.style.width = "";
        if (!commit || d.bereik == null) { render(); return; }
        if (d.mode === "fase") schuifFase(d.r, d.bereik, false);
        else if (d.mode === "move") schuifTaak(d.r, d.bereik, false);
        else if (d.mode === "duur") { if (d.bereik === d.r.duur) render(); else send({ type: "wijzig", soort: "taak", id: d.r.id, velden: { duur: d.bereik } }, { voorlopig: voorlopigeDuur(d.r.sleutel, d.bereik) }); }
        else zetVoortgang(d.r, d.bereik, false);
    }
    document.addEventListener("pointerup", function () { eindeDrag(true); });
    document.addEventListener("pointercancel", function () { eindeDrag(false); });
    document.addEventListener("keydown", function (e) { if (e.key === "Escape" && drag) eindeDrag(false); });

    // Toetsenbord op een balk: 0-4 = voortgang, pijltjes = een werkdag verschuiven, Delete = verwijderen, menutoets of Shift+F10 = menu
    $("gl-v2-pl-gantt").addEventListener("keydown", function (e) {
        var bar = e.target.closest(".gl-v2-gantt-bar"); if (!bar || !canWrite) return;
        var r = rowByKey(bar.getAttribute("data-key")); if (!r) return;
        if (e.key === "ContextMenu" || (e.shiftKey && e.key === "F10")) {
            e.preventDefault(); var rc = bar.getBoundingClientRect(); openRijMenu(r.sleutel, rc.left + 20, rc.bottom + 4); return;
        }
        if ((e.ctrlKey || e.metaKey) && e.key === "Enter" && r.soort === "taak") { e.preventDefault(); var pc = r.afgerond ? 0 : 100; send({ type: "wijzig", soort: "taak", id: r.id, velden: { voortgang: pc } }, { voorlopig: voorlopigeVoortgang(r.sleutel, pc) }); return; }
        if (e.ctrlKey || e.metaKey || e.altKey) return;
        if (e.key === "F2") { e.preventDefault(); selected = r.sleutel; openEdit(r.sleutel); return; }
        if (e.key === "Insert") { e.preventDefault(); if (r.soort === "fase") openNieuwTaak({ sectieId: r.id }); else openNieuwTaak({ sectieId: r.ouderFaseId, naId: r.id, naSoort: "taak" }); return; }
        if (e.key === "Delete") { e.preventDefault(); selected = r.sleutel; vraagVerwijder(r); return; }
        if (r.soort === "fase") {
            if ((e.key === "ArrowLeft" || e.key === "ArrowRight") && !r.afgerond && r.start) { e.preventDefault(); schuifFase(r, e.key === "ArrowLeft" ? -1 : 1, true); }
            return;
        }
        if (!r.isMijlpaal && /^[0-4]$/.test(e.key)) { e.preventDefault(); zetVoortgang(r, [0, 25, 50, 75, 100][+e.key], true); return; }
        if ((e.key === "ArrowLeft" || e.key === "ArrowRight") && !r.afgerond && r.start) {
            e.preventDefault();
            schuifTaak(r, nIso(verschuifWerkdagen(isoN(r.start), e.key === "ArrowLeft" ? -1 : 1)), true);
        }
    });

    // ── Fiche bij een balk (ontwerp 59a punt 12): wie er met de muis even op blijft staan, ziet de kerngegevens ──
    var fiche = null, ficheKey = null, ficheKlok = 0;
    function wisFiche() { window.clearTimeout(ficheKlok); ficheKey = null; if (fiche) fiche.hidden = true; }
    function ficheRegel(k, v) { return v ? "<dt>" + k + "</dt><dd>" + v + "</dd>" : ""; }
    function ficheHtml(r) {
        var fase = r.soort === "fase";
        var voor = (r.voorgangerLinks || []).map(function (l) { var v = rowByKey("t" + l.taakId); if (!v) return null; return esc(v.wbs + " " + v.naam) + (l.type !== "FS" ? " (" + l.type + ")" : "") + (l.wacht ? " " + (l.wacht > 0 ? "+" : "−") + Math.abs(l.wacht) + " d" : "") + (r.bepalendeVoorganger === v.wbs ? " <b>bepaalt de start</b>" : ""); }).filter(Boolean);
        var taken = fase ? state.rijen.filter(function (x) { return x.soort === "taak" && x.wbs.indexOf(r.wbs + ".") === 0; }) : [];
        var speling = fase || r.speling == null || r.afgerond ? "" : r.kritiek ? "geen: kritiek pad" : dagen(r.speling);
        var bep = !fase && r.beperking && r.beperkingDatum ? (r.beperking === 1 ? "vastgepind op " : "beperking ") + fmtFull(r.beperkingDatum) : "";
        return "<b>" + esc(r.wbs + " " + r.naam) + "</b><dl>" +
            ficheRegel("Periode", r.isMijlpaal ? fmtFull(r.start) : fmtFull(r.start) + " → " + fmtFull(r.einde)) +
            ficheRegel("Duur", r.isMijlpaal ? "mijlpaal" : dagen(r.duur)) +
            ficheRegel("Voortgang", r.afgerond ? "klaar" : (r.voortgang || 0) + " %") +
            (fase ? ficheRegel("Taken", taken.filter(function (t) { return t.afgerond; }).length + " van " + taken.length + " klaar") : "") +
            ficheRegel("Speling", speling) +
            ficheRegel("Wacht op", voor.join("<br>")) +
            ficheRegel("Datum", bep) +
            ficheRegel("Deadline", r.deadline ? fmtFull(r.deadline) : "") +
            ficheRegel("Basis", r.basisStart ? fmtFull(r.basisStart) + " → " + fmtFull(r.basisEinde) + (r.afwijking ? " (" + (r.afwijking > 0 ? "+" : "−") + Math.abs(r.afwijking) + " d)" : "") : "") +
            ficheRegel("Uitvoerder", r.uitvoerderNaam ? esc(r.uitvoerderNaam) : "") +
            "</dl>";
    }
    function toonFiche(bar) {
        var key = bar.getAttribute("data-key"), r = rowByKey(key); if (!r || !r.start || !bar.isConnected) return;
        if (!fiche) { fiche = document.createElement("div"); fiche.className = "gl-v2-pl-fiche"; fiche.setAttribute("role", "tooltip"); $("gl-v2-pl-root").appendChild(fiche); }
        fiche.innerHTML = ficheHtml(r); fiche.hidden = false;
        // onder de balk, of erboven als daar geen plaats is; altijd binnen het venster
        var b = bar.getBoundingClientRect(), w = fiche.offsetWidth, h = fiche.offsetHeight;
        var x = Math.max(8, Math.min(ficheX - 40, window.innerWidth - w - 8));
        var y = b.bottom + 10 + h > window.innerHeight - 8 ? b.top - h - 10 : b.bottom + 10;
        fiche.style.left = x + "px"; fiche.style.top = Math.max(8, y) + "px";
    }
    var ficheX = 0;
    $("gl-v2-pl-gantt").addEventListener("pointermove", function (e) {
        if (e.pointerType !== "mouse") return;
        var bar = !drag && !koppel && !pan && !e.buttons && e.target.closest ? e.target.closest(".gl-v2-gantt-bar") : null;
        ficheX = e.clientX;
        if (!bar) { wisFiche(); return; }
        var key = bar.getAttribute("data-key");
        if (key === ficheKey) return;
        wisFiche(); ficheKey = key;
        ficheKlok = window.setTimeout(function () { if (!drag && !koppel && !document.querySelector(".gl-v2-menu.is-open, .modal.show")) toonFiche(bar); }, 450);
    });
    $("gl-v2-pl-gantt").addEventListener("pointerleave", wisFiche);
    document.addEventListener("pointerdown", wisFiche, true);
    document.addEventListener("keydown", wisFiche, true);
    window.addEventListener("scroll", wisFiche, true);

    // ── Voorgangers trekken: van een bolletje aan een balk naar een andere taak ──
    // Rechts (einde) = de andere taak begint erna (FS); links (begin) = ze begint samen met deze (SS).
    var knopen = null, koppel = null;   // knopen = { key, els }
    function wisKnopen() { if (!knopen) return; knopen.els.forEach(function (el) { if (el.parentNode) el.parentNode.removeChild(el); }); knopen = null; }
    function toonKnopen(bar) {
        var key = bar.getAttribute("data-key"), r = rowByKey(key);
        if (knopen && knopen.key === key && knopen.els[0].isConnected) return;
        wisKnopen();
        if (!canWrite || !r || r.soort !== "taak" || !r.start) return;
        var ruit = r.isMijlpaal, mid = bar.offsetTop + bar.offsetHeight / 2;
        var els = [["begin", bar.offsetLeft - (ruit ? 14 : 13)], ["einde", bar.offsetLeft + bar.offsetWidth + (muntje(r) ? 15 : ruit ? 3 : 2)]].map(function (k) {
            var el = document.createElement("span");
            el.className = "gl-v2-pl-knoop is-" + k[0];
            el.setAttribute("data-key", key); el.setAttribute("data-kant", k[0]); el.setAttribute("aria-hidden", "true");
            el.title = k[0] === "einde" ? "Sleep naar een taak die hierna begint" : "Sleep naar een taak die samen met deze begint";
            el.style.left = k[1] + "px"; el.style.top = (mid - 5.5) + "px";
            bar.parentNode.appendChild(el);
            return el;
        });
        knopen = { key: key, els: els };
    }
    $("gl-v2-pl-gantt").addEventListener("pointermove", function (e) {
        if (drag || koppel || pan || e.pointerType === "touch") return;
        var bar = e.target.closest ? e.target.closest(".gl-v2-gantt-bar") : null;
        if (bar) toonKnopen(bar);
        else if (knopen && !e.target.closest(".gl-v2-pl-knoop") && gantt && gantt.keyAt(e.clientY) !== knopen.key) wisKnopen();
    });
    $("gl-v2-pl-gantt").addEventListener("pointerleave", function () { if (!koppel && !(knopen && knopen.vast)) wisKnopen(); });
    // Aanraakscherm: er is geen "erover gaan", dus zet het rijmenu de bolletjes vast tot je ergens anders tikt
    function koppelenVanaf(key) {
        gantt.scrollToKey(key, scrollEl);
        var bar = document.querySelector("#gl-v2-pl-gantt .gl-v2-gantt-bar[data-key=\"" + key + "\"]"); if (!bar) return;
        wisKnopen(); toonKnopen(bar); if (knopen) knopen.vast = true;
        toast("info", "Sleep een bolletje naar een andere taak", "Rechts: die taak begint erna. Links: ze begint samen met deze.");
    }
    document.addEventListener("pointerdown", function (e) { if (knopen && knopen.vast && !(e.target.closest && e.target.closest(".gl-v2-pl-knoop"))) wisKnopen(); });
    document.addEventListener("keydown", function (e) { if (e.key === "Escape" && !koppel) wisKnopen(); });

    // Wacht taak a (rechtstreeks of via andere) al op taak b?
    function wachtOp(a, b) {
        var gezien = {}, rij = [a];
        while (rij.length) {
            var x = rij.pop();
            var l = x.voorgangerLinks || [];
            for (var i = 0; i < l.length; i++) {
                if (l[i].taakId === b.id) return true;
                if (gezien[l[i].taakId]) continue;
                gezien[l[i].taakId] = true;
                var v = rowByKey("t" + l[i].taakId); if (v) rij.push(v);
            }
        }
        return false;
    }
    // Wat gebeurt er als je hier loslaat? { ok, tekst }
    function koppelOordeel(van, naar, type) {
        if (!naar) return { ok: false, tekst: "Laat los op een taak" };
        if (naar.soort !== "taak") return { ok: false, tekst: "Kies een taak, geen fase (klap de fase open)" };
        if (naar.id === van.id) return { ok: false, tekst: "Laat los op een andere taak" };
        var al = (naar.voorgangerLinks || []).filter(function (l) { return l.taakId === van.id; })[0];
        if (al && al.type === type) return { ok: false, tekst: naar.wbs + " wacht al op " + van.wbs };
        if (wachtOp(van, naar)) return { ok: false, tekst: "Kan niet: " + van.wbs + " wacht al op " + naar.wbs };
        return { ok: true, tekst: naar.wbs + " " + naar.naam + (type === "SS" ? " begint samen met " : " begint na ") + van.wbs };
    }
    function zonderVoorganger(r, v) {
        r.voorgangerLinks = (r.voorgangerLinks || []).filter(function (l) { return l.taakId !== v.id; });
        r.voorgangers = (r.voorgangers || "").split("; ").filter(function (t) { return t && !new RegExp("^" + v.wbs.replace(/\./g, "\\.") + "(FS|SS|FF|SF)?([+-]\\d+d)?$").test(t); }).join("; ");
    }
    function voorlopigeOntkoppeling(naarKey, vanKey) { return function () { var r = rowByKey(naarKey), v = rowByKey(vanKey); if (r && v) zonderVoorganger(r, v); }; }
    function voorlopigeKoppeling(naarKey, vanKey, type, nieuweWacht) {
        return function () {
            var r = rowByKey(naarKey), v = rowByKey(vanKey); if (!r || !v) return;
            var oud = (r.voorgangerLinks || []).filter(function (l) { return l.taakId === v.id; })[0], wacht = nieuweWacht != null ? nieuweWacht : oud ? oud.wacht : 0;
            zonderVoorganger(r, v);
            r.voorgangerLinks = r.voorgangerLinks.concat([{ taakId: v.id, type: type, wacht: wacht }]);
            r.voorgangers = (r.voorgangers ? r.voorgangers + "; " : "") + v.wbs + (type === "FS" ? "" : type) + (wacht ? (wacht > 0 ? "+" : "-") + Math.abs(wacht) + "d" : "");
            if (!r.start || !v.start || type === "FF" || type === "SF") return;   // die twee rekent enkel de server
            var basis = type === "SS" ? isoN(v.start) : verschuifWerkdagen(isoN(v.einde), 1);
            var vroegst = nIso(wacht ? verschuifWerkdagen(basis, wacht) : basis);
            if (!r.vroegsteStart || vroegst > r.vroegsteStart) { r.vroegsteStart = vroegst; r.vroegsteDoor = v.wbs; }
            if (vroegst > r.start && r.beperking !== 1 && !r.werkelijkStart && !r.afgerond) { r.start = vroegst; r.einde = eindeVan(vroegst, r.duur); fasesBijwerken(); }
        };
    }
    function koppelTaken(van, naar, type) {
        var naarKey = naar.sleutel;
        send({ type: "voorgangerToevoegen", id: naar.id, velden: { voorganger: van.id, type: type } }, {
            voorlopig: voorlopigeKoppeling(naarKey, van.sleutel, type),
            after: function (res) {
                var nu = (res._rijen || []).filter(function (x) { return x.sleutel === naarKey; })[0];
                if (!nu) return;
                if (nu.beperking === 1) toast("info", nu.wbs + " is vastgepind", "Ze blijft op " + fmtFull(nu.start) + " staan en wacht niet op de nieuwe voorganger.");
                else if (!nu.afgerond && nu.beperking === 2 && nu.beperkingDatum === nu.start && nu.vroegsteStart && nu.start > nu.vroegsteStart)
                    toast("info", nu.wbs + " start pas op " + fmtFull(nu.start), "Door Niet eerder beginnen dan. Zet de beperking op Zo vroeg mogelijk om aan te sluiten.");
            }
        });
    }
    function startKoppel(knoop, e) {
        var van = rowByKey(knoop.getAttribute("data-key")); if (!van) return;
        var body = knoop.parentNode, br = body.getBoundingClientRect(), kr = knoop.getBoundingClientRect();
        var NS = "http://www.w3.org/2000/svg", svg = document.createElementNS(NS, "svg"), lijn = document.createElementNS(NS, "line");
        svg.setAttribute("class", "gl-v2-pl-koppellijn"); svg.setAttribute("aria-hidden", "true"); svg.appendChild(lijn); body.appendChild(svg);
        var x = kr.left + kr.width / 2 - br.left, y = kr.top + kr.height / 2 - br.top;
        lijn.setAttribute("x1", x); lijn.setAttribute("y1", y); lijn.setAttribute("x2", x); lijn.setAttribute("y2", y);
        koppel = { van: van, type: knoop.getAttribute("data-kant") === "begin" ? "SS" : "FS", body: body, svg: svg, lijn: lijn, mx: e.clientX, my: e.clientY, x0: e.clientX, y0: e.clientY, moved: false, doel: null, ok: false, markering: null, lus: null };
        document.body.classList.add("gl-v2-pl-is-dragging"); document.body.setAttribute("data-pl-drag", "koppel");
        koppel.lus = window.setInterval(koppelScroll, 30);
    }
    function markeer(sleutel, cls) {
        if (koppel.markering) koppel.markering.classList.remove("is-koppeldoel", "is-koppelfout");
        koppel.markering = sleutel ? koppel.body.querySelector(".gl-v2-gantt-bar[data-key=\"" + sleutel + "\"]") : null;
        if (koppel.markering) koppel.markering.classList.add(cls);
    }
    // Het doel is de rij onder de aanwijzer, in de grafiek of in de lijst
    function koppelBij(mx, my) {
        var br = koppel.body.getBoundingClientRect();
        koppel.lijn.setAttribute("x2", mx - br.left); koppel.lijn.setAttribute("y2", my - br.top);
        var el = document.elementFromPoint(mx, my), rij = el && el.closest ? el.closest("#gl-v2-pl-list .gl-v2-pl-r") : null;
        var key = rij ? rij.getAttribute("data-key") : el && el.closest && el.closest(".gl-v2-pl-chart") ? gantt.keyAt(my) : null;
        var naar = key ? rowByKey(key) : null;
        if (naar && naar.sleutel === koppel.van.sleutel) naar = null;
        var o = koppelOordeel(koppel.van, naar, koppel.type);
        koppel.doel = naar; koppel.ok = o.ok;
        markeer(naar ? naar.sleutel : null, o.ok ? "is-koppeldoel" : "is-koppelfout");
        koppel.svg.classList.toggle("is-ok", o.ok);
        zetDragLabel(mx, my, o.tekst);
    }
    // Aan de rand van het scrollvlak schuift de planning mee, zodat ook een verre taak bereikbaar is
    function koppelScroll() {
        if (!koppel || !koppel.moved) return;
        var r = scrollEl.getBoundingClientRect(), dx = 0, dy = 0, rand = 36;
        if (koppel.my > r.bottom - rand) dy = 12; else if (koppel.my < r.top + window.GlV2Gantt.HEAD_HEIGHT + rand) dy = -12;
        if (koppel.mx > r.right - rand) dx = 14; else if (koppel.mx < r.left + curListW + rand && koppel.mx > r.left + curListW) dx = -14;
        if (!dx && !dy) return;
        var l = scrollEl.scrollLeft, t = scrollEl.scrollTop;
        scrollEl.scrollLeft += dx; scrollEl.scrollTop += dy;
        if (scrollEl.scrollLeft !== l || scrollEl.scrollTop !== t) koppelBij(koppel.mx, koppel.my);
    }
    function eindeKoppel(commit) {
        if (!koppel) return;
        markeer(null);
        var k = koppel; koppel = null;
        window.clearInterval(k.lus);
        if (k.svg.parentNode) k.svg.parentNode.removeChild(k.svg);
        document.body.classList.remove("gl-v2-pl-is-dragging"); document.body.removeAttribute("data-pl-drag"); wisDragLabel(); wisKnopen();
        if (!k.moved) return;
        suppressClick = true; window.setTimeout(function () { suppressClick = false; }, 0);
        var naar = k.doel && rowByKey(k.doel.sleutel), van = rowByKey(k.van.sleutel);
        if (commit && k.ok && naar && van) koppelTaken(van, naar, k.type);
    }
    document.addEventListener("pointermove", function (e) {
        if (!koppel) return;
        if (e.buttons === 0) { eindeKoppel(false); return; }
        if (!koppel.body.isConnected) { eindeKoppel(false); return; }   // de planning is intussen herterekend door een antwoord van de server
        koppel.mx = e.clientX; koppel.my = e.clientY;
        if (!koppel.moved && Math.abs(e.clientX - koppel.x0) + Math.abs(e.clientY - koppel.y0) < 4) return;
        koppel.moved = true; koppelBij(e.clientX, e.clientY);
    });
    document.addEventListener("pointerup", function () { eindeKoppel(true); });
    document.addEventListener("pointercancel", function () { eindeKoppel(false); });
    document.addEventListener("keydown", function (e) { if (e.key === "Escape" && koppel) eindeKoppel(false); });

    // ── Een bestaande pijl aanklikken: soort en wachttijd wijzigen, of het verband weghalen ──
    var SOORTEN = [
        { value: "FS", text: "Begint na het einde (FS)", zin: " begint na " },
        { value: "SS", text: "Begint samen met de start (SS)", zin: " begint samen met " },
        { value: "FF", text: "Eindigt samen met het einde (FF)", zin: " eindigt samen met " },
        { value: "SF", text: "Eindigt bij de start (SF)", zin: " eindigt bij de start van " }
    ];
    function soortVan(type) { return SOORTEN.filter(function (s) { return s.value === type; })[0] || SOORTEN[0]; }
    function koppelZin(van, naar, type, wacht) {
        return naar.wbs + " " + naar.naam + soortVan(type).zin + van.wbs + " " + van.naam + (wacht ? " (" + (wacht > 0 ? "+" : "−") + dagen(Math.abs(wacht)) + ")" : "");
    }
    var open_ = null;   // { vanKey, naarKey }
    function openKoppeling(vanKey, naarKey) {
        var van = rowByKey(vanKey), naar = rowByKey(naarKey), m = modal("gl-v2-pl-vg"); if (!van || !naar || !m) return;
        var l = (naar.voorgangerLinks || []).filter(function (x) { return x.taakId === van.id; })[0]; if (!l) return;
        open_ = { vanKey: vanKey, naarKey: naarKey, van: van, naar: naar };
        vgToon(l.type, l.wacht, false);
        m.show();
    }
    // Vanuit het zijpaneel: soort en wachttijd van een nog niet bewaarde keuze aanpassen
    function openVoorLokaal(id, i) {
        var delen = delenVan($(id).value), o = delen[i] != null ? ontleed(delen[i]) : null, k = o && keuzeVan(delen[i]), m = modal("gl-v2-pl-vg"); if (!o || !m) return;
        var r = panel && panel.key ? rowByKey(panel.key) : null;
        open_ = { lokaal: { id: id, i: i, ref: o.ref }, van: k ? { wbs: k.wbs, naam: keuzeNaam(k) } : { wbs: o.ref, naam: "" }, naar: { wbs: r ? r.wbs : "", naam: $("gl-v2-pl-f-naam").value.trim() || (id === "gl-v2-pl-f-startna" ? "De nieuwe fase" : "De nieuwe taak") } };
        vgToon(o.type, o.wacht, true);
        m.show();
    }
    function vgToon(type, wacht, lokaal) {
        setSelect("gl-v2-pl-vg-soort", SOORTEN.map(function (s) { return { value: s.value, text: s.text }; }), type);
        $("gl-v2-pl-vg-wacht").value = wacht || 0;
        $("gl-v2-pl-vg-fout").hidden = true;
        $("gl-v2-pl-vg-weg").hidden = lokaal;                       // in het paneel haal je een voorganger weg met het kruisje
        $("gl-v2-pl-vg").querySelector("[type=submit] span").textContent = lokaal ? "Toepassen" : "Opslaan";
        vgBeeld(type, wacht || 0);
    }
    function vgBeeld(type, wacht) {
        if (!open_) return;
        var van = open_.van, naar = open_.naar, vanT = (van.wbs + " " + van.naam).trim(), naarT = (naar.wbs + " " + naar.naam).trim();
        $("gl-v2-pl-vg-zin").textContent = koppelZin(van, naar, type, wacht).trim();
        var gat = Math.max(-14, Math.min(14, wacht || 0)), A = { l: 4, b: 40 }, B = { b: 40 };
        if (type === "FS") { B.l = A.l + A.b + 2 + gat; }
        else if (type === "SS") { A.l = 16; B.l = A.l + gat; }
        else if (type === "FF") { A.l = 30; B.l = A.l + gat; }
        else { A.l = 50; B.l = A.l - B.b + gat; }
        B.l = Math.max(0, Math.min(100 - B.b, B.l));
        function balk(x, tekst, cls) { return "<div class=\"gl-v2-pl-vg-rij " + cls + "\"><i style=\"left:" + x.l + "%;width:" + x.b + "%\"></i><span style=\"margin-left:" + Math.min(x.l, 45) + "%\">" + esc(tekst) + "</span></div>"; }
        $("gl-v2-pl-vg-beeld").innerHTML = balk(A, vanT, "is-van") + balk(B, naarT, "is-naar");
    }
    function koppelingRijen() { var v = open_ && rowByKey(open_.vanKey), n = open_ && rowByKey(open_.naarKey); return v && n ? { van: v, naar: n } : null; }
    var vgModal = $("gl-v2-pl-vg");
    if (vgModal) {
        function vgNu() { var w = Number($("gl-v2-pl-vg-wacht").value.trim() || 0); vgBeeld(getSelect("gl-v2-pl-vg-soort") || "FS", Number.isInteger(w) ? w : 0); }
        $("gl-v2-pl-vg-wacht").addEventListener("input", vgNu);
        vgModal.addEventListener("change", vgNu);
        vgModal.addEventListener("click", function (e) {
            var b = e.target.closest("[data-vg-stap]"); if (!b) return;
            var w = parseInt($("gl-v2-pl-vg-wacht").value, 10) || 0;
            $("gl-v2-pl-vg-wacht").value = Math.max(-2000, Math.min(2000, w + (+b.getAttribute("data-vg-stap")))); vgNu();
        });
        vgModal.querySelector("form").addEventListener("submit", function (e) {
            e.preventDefault();
            var lok = open_ && open_.lokaal, k = lok ? null : koppelingRijen(); if (!lok && !k) { modal("gl-v2-pl-vg").hide(); return; }
            var tekst = $("gl-v2-pl-vg-wacht").value.trim(), wacht = tekst === "" ? 0 : Number(tekst);
            if (!Number.isInteger(wacht) || Math.abs(wacht) > 2000) { var f = $("gl-v2-pl-vg-fout"); f.textContent = "Vul een geheel aantal werkdagen in (negatief = overlap)."; f.hidden = false; return; }
            var type = getSelect("gl-v2-pl-vg-soort") || "FS";
            modal("gl-v2-pl-vg").hide();
            if (lok) {
                var delen = delenVan($(lok.id).value); delen[lok.i] = maakDeel(lok.ref, type, wacht); $(lok.id).value = delen.join("; ");
                voorGewijzigd(lok.id); return;
            }
            send({ type: "voorgangerToevoegen", id: k.naar.id, velden: { voorganger: k.van.id, type: type, wacht: wacht } }, { voorlopig: voorlopigeKoppeling(k.naar.sleutel, k.van.sleutel, type, wacht) });
        });
        $("gl-v2-pl-vg-weg").addEventListener("click", function () {
            var k = koppelingRijen(), keuze = open_; if (!k) return;
            var desc = k.naar.wbs + " " + k.naar.naam + " wacht dan niet meer op " + k.van.wbs + " " + k.van.naam + ". Beide taken blijven bestaan. Je kan dit ongedaan maken.";
            // eerst dit venster dicht, dan de bevestiging; wie annuleert komt hier terug
            vgModal.addEventListener("hidden.bs.modal", function () {
                var vraag = window.GlV2Bevestig ? window.GlV2Bevestig({ title: "Voorganger verwijderen?", desc: desc, ok: "Verwijderen", tone: "danger", icon: "ph-trash" }) : Promise.resolve(window.confirm(desc));
                vraag.then(function (ok) {
                    if (!ok) { openKoppeling(keuze.vanKey, keuze.naarKey); return; }
                    var nu = rowByKey(keuze.naarKey), v = rowByKey(keuze.vanKey); if (!nu || !v) return;
                    send({ type: "voorgangerVerwijderen", id: nu.id, velden: { voorganger: v.id } }, { voorlopig: voorlopigeOntkoppeling(keuze.naarKey, keuze.vanKey) });
                });
            }, { once: true });
            modal("gl-v2-pl-vg").hide();
        });
    }

    // Rijen slepen aan het ⋮⋮-handvat: naar een andere plaats of fase
    var rijDrag = null, dropLijn = null, dropInto = null;
    function wisDrop() { if (dropLijn && dropLijn.parentNode) dropLijn.parentNode.removeChild(dropLijn); dropLijn = null; if (dropInto) dropInto.classList.remove("is-dropinto"); dropInto = null; }
    function dropSpec(r0, T, rel) {
        if (!T || T.sleutel === r0.sleutel) return null;
        if (r0.soort === "fase" && T.wbs.indexOf(r0.wbs + ".") === 0) return null;   // niet in zichzelf
        var kinderen = state.rijen.some(function (x) { return x.ouderFaseId === T.id && T.soort === "fase"; });
        var open = T.soort === "fase" && kinderen && !ui.collapsed[T.sleutel];
        var into = T.soort === "fase" && ((rel > 0.3 && rel < 0.7) || (open && rel >= 0.5));
        if (into) return { into: T, naSoort: open && rel >= 0.5 ? "begin" : null, mode: "into" };
        var voor = rel < 0.5;
        var bovenId = T.ouderFaseId;
        if (bovenId == null && r0.soort === "taak") return { into: T, naSoort: voor ? "begin" : null, mode: "into" };   // een taak hoort in een fase
        var sibs = state.rijen.filter(function (x) { return x.ouderFaseId === T.ouderFaseId && x.niveau === T.niveau; });
        var i = sibs.indexOf(T);
        if (voor) {
            var P = i > 0 ? sibs[i - 1] : null;
            if (P && P.sleutel === r0.sleutel) return null;
            return { ouder: bovenId, na: P, naSoort: P ? null : "begin", mode: "voor", T: T };
        }
        return { ouder: bovenId, na: T, mode: "na", T: T };
    }
    $("gl-v2-pl-list").addEventListener("pointerdown", function (e) {
        var grip = e.target.closest("[data-grip]"); if (!grip || !canWrite || e.button !== 0) return;
        var rowEl = grip.closest(".gl-v2-pl-r"); var r = rowEl && rowByKey(rowEl.getAttribute("data-key")); if (!r) return;
        e.preventDefault();
        rijDrag = { r: r, spec: null, moved: false, x0: e.clientX, y0: e.clientY };
    });
    document.addEventListener("pointermove", function (e) {
        if (!rijDrag) return;
        if (e.buttons === 0) { eindeRijDrag(false); return; }
        if (!rijDrag.moved && Math.abs(e.clientY - rijDrag.y0) + Math.abs(e.clientX - rijDrag.x0) < 5) return;
        if (!rijDrag.moved) { rijDrag.moved = true; document.body.classList.add("gl-v2-pl-is-dragging"); }
        wisDrop();
        var el = document.elementFromPoint(e.clientX, e.clientY), rowEl = el && el.closest ? el.closest("#gl-v2-pl-list .gl-v2-pl-r") : null;
        rijDrag.spec = null;
        if (!rowEl) return;
        var T = rowByKey(rowEl.getAttribute("data-key")), rc = rowEl.getBoundingClientRect();
        var spec = dropSpec(rijDrag.r, T, (e.clientY - rc.top) / rc.height);
        rijDrag.spec = spec;
        if (!spec) return;
        if (spec.mode === "into") { dropInto = rowEl; rowEl.classList.add("is-dropinto"); }
        else {
            dropLijn = document.createElement("div"); dropLijn.className = "gl-v2-pl-dropline";
            dropLijn.style.left = rc.left + "px"; dropLijn.style.width = rc.width + "px"; dropLijn.style.top = (spec.mode === "voor" ? rc.top : rc.bottom) + "px";
            $("gl-v2-pl-root").appendChild(dropLijn);
        }
    });
    function eindeRijDrag(commit) {
        if (!rijDrag) return;
        var d = rijDrag; rijDrag = null;
        document.body.classList.remove("gl-v2-pl-is-dragging"); wisDrop();
        if (!d.moved || !commit || !d.spec) return;
        suppressClick = true; window.setTimeout(function () { suppressClick = false; }, 0);
        var s = d.spec, cmd = { type: "verplaats", soort: d.r.soort, id: d.r.id, actie: "naar" };
        if (s.mode === "into") { cmd.sectieId = s.into.id; if (s.naSoort) cmd.naSoort = s.naSoort; }
        else { cmd.sectieId = s.ouder; if (s.na) { cmd.naId = s.na.id; cmd.naSoort = s.na.soort; } else cmd.naSoort = "begin"; }
        send(cmd);
    }
    document.addEventListener("pointerup", function () { eindeRijDrag(true); });
    document.addEventListener("pointercancel", function () { eindeRijDrag(false); });
    document.addEventListener("keydown", function (e) { if (e.key === "Escape" && rijDrag) eindeRijDrag(false); });

    function menuItem(act, icon, label, danger, toets) {
        return "<button type=\"button\" class=\"gl-v2-menu-item" + (danger ? " is-danger" : "") + "\" role=\"menuitem\" data-menu=\"" + act + "\"><i class=\"ph " + icon + "\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">" + label + "</span></span>" + (toets ? "<kbd>" + toets + "</kbd>" : "") + "</button>";
    }
    function buildMenu(r) {
        if (!r) return;
        var fase = r.soort === "fase", delen = [];
        var h = "<div class=\"gl-v2-pl-menu-kop\">" + esc(r.wbs + " " + r.naam) + "</div>";
        if (!fase && !r.isMijlpaal) {
            h += "<div class=\"gl-v2-pl-menu-pct\" role=\"group\" aria-label=\"Voortgang\"><span>Voortgang</span>" +
                [0, 25, 50, 75, 100].map(function (p) { return "<button type=\"button\" role=\"menuitem\" class=\"gl-v2-pl-menu-pctbtn" + (r.voortgang === p ? " is-on" : "") + "\" data-menu=\"pct-" + p + "\">" + p + "</button>"; }).join("") + "</div>";
        }
        if (!fase) delen.push((!r.afgerond && !r.werkelijkStart ? menuItem("vandaag-gestart", "ph-play", "Vandaag gestart") : "") +
            menuItem("tick", r.afgerond ? "ph-circle" : "ph-check", r.afgerond ? "Niet meer voltooid" : "Markeren als voltooid", false, "Ctrl ↵") +
            (!r.afgerond ? menuItem("volgens-schema", "ph-calendar-check", "Op schema zetten") : ""));
        if (!fase && isPhone() && canWrite) delen.push(menuItem("selecteren", "ph-check-square", "Selecteren") );
        delen.push(menuItem("edit", "ph-pencil-simple", "Bewerken…", false, "F2") +
            (!fase && r.start ? menuItem("koppelen", "ph-link", "Voorganger trekken") : "") +
            menuItem(fase ? "add-in" : "add-after", "ph-plus", fase ? "Taak toevoegen in de fase" : "Taak eronder toevoegen", false, "Ins") +
            (fase ? menuItem("add-fase", "ph-stack-plus", "Fase eronder toevoegen") : "") +
            (!fase && !r.afgerond ? menuItem(r.beperking === 1 ? "losmaken" : "vastpinnen", "ph-push-pin", r.beperking === 1 ? "Vastpinnen opheffen" : "Vastpinnen op de startdatum") : ""));
        delen.push("<div class=\"gl-v2-pl-menu-pijlen\" role=\"group\" aria-label=\"Verplaatsen\">" + [["omhoog", "ph-arrow-up", "Omhoog"], ["omlaag", "ph-arrow-down", "Omlaag"], ["inspringen", "ph-arrow-right", "Inspringen"], ["uitspringen", "ph-arrow-left", "Uitspringen"]].map(function (k) {
            return "<button type=\"button\" role=\"menuitem\" data-menu=\"" + k[0] + "\" title=\"" + k[2] + "\" aria-label=\"" + k[2] + "\"><i class=\"ph " + k[1] + "\" aria-hidden=\"true\"></i></button>";
        }).join("") + "</div>");
        // Schijven: één kop per schijf, daaronder een regel per betalingsgroep (69i)
        var namen = [], perNaam = {};
        (r.schijven || []).forEach(function (x) { if (!perNaam[x.naam]) { perNaam[x.naam] = []; namen.push(x.naam); } perNaam[x.naam].push(x); });
        namen.forEach(function (naam) {
            var markeer = perNaam[naam].filter(function (x) { return x.teMarkeren > 0; }), terug = perNaam[naam].filter(function (x) { return x.aantalBereikt > 0; });
            function regel(x, n) { return esc(x.groepNaam) + " · " + n + (n === 1 ? " eenheid" : " eenheden"); }
            if (markeer.length) delen.push("<div class=\"gl-v2-pl-menu-groep\">Schijf “" + esc(naam) + "” bereikt</div>" + markeer.map(function (x) { return menuItem("schijf-markeer-" + x.stageId, "ph-seal-check", regel(x, x.teMarkeren)); }).join(""));
            if (terug.length) delen.push("<div class=\"gl-v2-pl-menu-groep\">Schijf “" + esc(naam) + "” terugzetten</div>" + terug.map(function (x) { return menuItem("schijf-terug-" + x.stageId, "ph-arrow-counter-clockwise", regel(x, x.aantalBereikt)); }).join(""));
        });
        if (canDelete) delen.push(menuItem("verwijder", "ph-trash", "Verwijderen…", true, "Del"));
        $("gl-v2-pl-menu").innerHTML = h + delen.filter(Boolean).map(function (d) { return "<div class=\"gl-v2-menu-divider\"></div>" + d; }).join("");
    }
    $("gl-v2-pl-menu").addEventListener("click", function (e) {
        var b = e.target.closest("[data-menu]"); if (!b) return;
        var r = rowByKey(menuKey); if (!r) return;
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
        var act = b.getAttribute("data-menu");
        if (act === "edit") openEdit(r.sleutel);
        else if (act === "selecteren") { mSel = true; vinkAan(r.sleutel, true); renderMobile(); }
        else if (act === "koppelen") koppelenVanaf(r.sleutel);
        else if (act === "add-in") openNieuwTaak({ sectieId: r.id });
        else if (act === "add-after") openNieuwTaak({ sectieId: r.ouderFaseId, naId: r.id, naSoort: "taak" });
        else if (act === "add-fase") openNieuwFase({ faseplaats: "na:" + r.id });
        else if (act.indexOf("schijf-markeer-") === 0) schijfMarkeer(parseInt(act.slice(15), 10), false);
        else if (act.indexOf("schijf-terug-") === 0) schijfMarkeer(parseInt(act.slice(13), 10), true);
        else if (act.indexOf("pct-") === 0) send({ type: "wijzig", soort: "taak", id: r.id, velden: { voortgang: parseInt(act.slice(4), 10) } });
        else if (act === "vandaag-gestart") send({ type: "wijzig", soort: "taak", id: r.id, velden: { werkelijkStart: todayIso(), voortgang: Math.max(r.voortgang || 0, 1) } });
        else if (act === "volgens-schema") send({ type: "wijzig", soort: "taak", id: r.id, velden: { voortgang: voortgangVolgensSchema(r) } });
        else if (act === "vastpinnen") send({ type: "wijzig", soort: "taak", id: r.id, velden: { beperking: 1, beperkingDatum: r.start } });
        else if (act === "losmaken") send({ type: "wijzig", soort: "taak", id: r.id, velden: { beperking: 0 } });
        else if (act === "tick") send({ type: "wijzig", soort: "taak", id: r.id, velden: { voortgang: r.afgerond ? 0 : 100 } });
        else if (act === "omhoog" || act === "omlaag" || act === "inspringen" || act === "uitspringen") send({ type: "verplaats", soort: r.soort, id: r.id, actie: act });
        else if (act === "verwijder") vraagVerwijder(r);
    });

    // Voortgang volgens het schema: aandeel van de geplande periode dat al voorbij is (op kalenderdagen), afgerond naar 5 %.
    function voortgangVolgensSchema(r) {
        var t = todayIso();
        if (!r.start || t <= r.start) return 0;
        if (!r.einde || t > r.einde) return 100;
        var d = function (s) { var p = s.split("-"); return Date.UTC(+p[0], +p[1] - 1, +p[2]) / 86400000; };
        var tot = d(r.einde) - d(r.start) + 1, gedaan = d(t) - d(r.start);
        return Math.max(0, Math.min(95, Math.round(gedaan / tot * 20) * 5));
    }

    function vraagVerwijder(r) {
        var fase = r.soort === "fase";
        var kinderen = 0;
        if (fase) { var i = state.rijen.indexOf(r); for (var j = i + 1; j < state.rijen.length && state.rijen[j].niveau > r.niveau; j++) if (state.rijen[j].soort === "taak") kinderen++; }
        var gekoppeld = (r.mijlpalen || []).length;
        var desc = fase ? ("De fase " + r.wbs + " " + r.naam + (kinderen ? " en haar " + kinderen + (kinderen === 1 ? " taak" : " taken") : "") + " worden verwijderd. Je kan dit ongedaan maken.")
                        : ("De taak " + r.wbs + " " + r.naam + " wordt verwijderd. Taken die erop wachten verliezen deze voorganger. Je kan dit ongedaan maken.");
        if (gekoppeld) desc += " Een gekoppelde mijlpaal in het traject verliest zijn datum uit de planning.";
        var run = function () { send({ type: "verwijder", items: [{ soort: r.soort, id: r.id }] }); closePanel(); };
        if (window.GlV2Bevestig) window.GlV2Bevestig({ title: (fase ? "Fase" : "Taak") + " verwijderen?", desc: desc, ok: "Verwijderen", tone: "danger", icon: "ph-trash" }).then(function (ok) { if (ok) run(); });
        else if (window.confirm(desc)) run();
    }

    // ── Werkbalk ──
    $("gl-v2-pl-zoom").addEventListener("click", function (e) {
        var b = e.target.closest("button[data-scale]"); if (!b) return;
        ui.scale = b.getAttribute("data-scale"); saveUi(); render();
    });
    $("gl-v2-pl-toggle-kritiek").addEventListener("click", function () { ui.kritiek = !ui.kritiek; saveUi(); render(); });
    $("gl-v2-pl-toggle-basis").addEventListener("click", function () { ui.basis = !ui.basis; saveUi(); render(); });
    $("gl-v2-pl-toggle-verlet").addEventListener("click", function () {
        if (!canWrite) return;
        send({ type: "verletMeetellen", velden: { aan: (state.kop || {}).verletMeetellen === false } });
    });
    $("gl-v2-pl-today").addEventListener("click", function () { if (gantt) gantt.scrollToToday($("gl-v2-pl-scroll")); });
    $("gl-v2-pl-collapse").addEventListener("click", function () {
        var anyOpen = state.rijen.some(function (r) { return r.soort === "fase" && !ui.collapsed[r.sleutel]; });
        state.rijen.forEach(function (r) { if (r.soort === "fase") ui.collapsed[r.sleutel] = anyOpen; });
        saveUi(); render();
    });
    var basisBtn = $("gl-v2-pl-basis-set");
    if (basisBtn) basisBtn.addEventListener("click", function () {
        var heeft = state.rijen.some(function (r) { return r.basisStart; });
        var run = function () { send({ type: "basisVastleggen" }).then(function (ok) { if (ok) { ui.basis = true; saveUi(); render(); toast("success", "Basisplanning vastgelegd", "Afwijkingen worden vanaf nu hiertegen gemeten."); } }); };
        if (window.GlV2Bevestig) window.GlV2Bevestig({ title: "Basisplanning vastleggen?", desc: heeft ? "De bestaande basisplanning wordt overschreven met de huidige planning." : "De huidige planning wordt de basis waartegen afwijkingen gemeten worden.", ok: "Vastleggen", tone: "warning", icon: "ph-bookmark-simple" }).then(function (ok) { if (ok) run(); });
        else run();
    });
    var vr = { soort: null, bezig: false };
    function vrLijst(items) {
        $("gl-v2-pl-vr-lijst").innerHTML = items.map(function (x, i) {
            return "<div class=\"gl-v2-pl-vr-rij\"><span class=\"gl-v2-check\"><input type=\"checkbox\" id=\"gl-v2-pl-vr-" + i + "\" data-i=\"" + i + "\" checked /><label for=\"gl-v2-pl-vr-" + i + "\"></label></span><label class=\"gl-v2-pl-vr-tekst\" for=\"gl-v2-pl-vr-" + i + "\"><b>" + esc(x.titel) + "</b><small>" + esc(x.sub) + "</small></label></div>";
        }).join("");
        vr.items = items; vrTel();
    }
    function vrGekozen() { return Array.prototype.map.call(document.querySelectorAll("#gl-v2-pl-vr-lijst input:checked"), function (c) { return vr.items[parseInt(c.getAttribute("data-i"), 10)]; }); }
    function vrTel() {
        var n = vrGekozen().length, alle = $("gl-v2-pl-vr-alle");
        alle.checked = n === vr.items.length; alle.indeterminate = n > 0 && n < vr.items.length;
        $("gl-v2-pl-vr-ok").disabled = n === 0 || vr.bezig;
        $("gl-v2-pl-vr-ok-t").textContent = (vr.soort === "afvinken" ? "Afvinken" : vr.soort === "toewijzen" ? "Toewijzen" : "Markeren") + " (" + n + ")";
    }
    function openVraag(soort) {
        if (!canWrite) return;
        vr.soort = soort; vr.bezig = false; $("gl-v2-pl-vr-fout").hidden = true;
        var extra = $("gl-v2-pl-vr-extra"); extra.hidden = true; extra.innerHTML = "";
        if (soort === "toewijzen") {
            var g0 = aannGroepen().filter(function (g) { return g.id === "0"; })[0], zonder = g0 ? g0.taken : [];
            $("gl-v2-pl-vr-titel").textContent = "Uitvoerder toewijzen";
            $("gl-v2-pl-vr-uitleg").textContent = "Kies de aannemer en de taken die hij uitvoert. De bouwplanning wordt meteen aangepast.";
            var opties = (state.uitvoerders || []).filter(function (u) { return u.inProject; });
            extra.hidden = false;
            extra.innerHTML = "<span class=\"gl-v2-field-label\">Aannemer</span><div class=\"gl-v2-select\" data-gl-v2-select data-placeholder=\"Kies een aannemer\"><input type=\"hidden\" id=\"gl-v2-pl-vr-uitv\" value=\"\" /><div class=\"gl-v2-select-trigger\" role=\"button\" tabindex=\"0\" aria-haspopup=\"listbox\" aria-expanded=\"false\" aria-label=\"Aannemer\"><span class=\"gl-v2-select-trigger-label\">Kies een aannemer</span><i class=\"ph ph-caret-down gl-v2-select-trigger-caret\" aria-hidden=\"true\"></i></div><div class=\"gl-v2-select-panel\" role=\"listbox\">" + opties.map(function (u) { return "<button type=\"button\" class=\"gl-v2-select-option\" role=\"option\" data-value=\"" + u.id + "\"><i class=\"ph ph-check\" aria-hidden=\"true\"></i><span>" + esc(u.naam) + "</span></button>"; }).join("") + "</div></div>";
            if (window.GlV2Select && window.GlV2Select.init) window.GlV2Select.init(extra);
            vrLijst(zonder.map(function (t) { return { titel: t.wbs + " " + t.naam, sub: (t.fase || t.planning || "") + " · " + fmt(t.start) + " – " + fmt(t.einde), t: t }; }));
        } else if (soort === "afvinken") {
            var late = achterstand();
            $("gl-v2-pl-vr-titel").textContent = "Taken afvinken tot vandaag";
            $("gl-v2-pl-vr-uitleg").textContent = "Deze taken zijn volgens de planning voorbij hun einddatum maar niet afgevinkt. Vink uit wat nog niet klaar is: enkel de gekozen taken worden op 100 % gezet.";
            vrLijst(late.map(function (r) { return { titel: r.wbs + " " + r.naam, sub: "einde " + fmt(r.einde), r: r }; }));
        } else {
            var st = klaarStages(state.rijen.reduce(function (a, r) { (r.schijven || []).forEach(function (s) { if (s.klaarOmTeMarkeren) a.push({ r: r, s: s }); }); return a; }, []));
            $("gl-v2-pl-vr-titel").textContent = "Schijven markeren als bereikt";
            $("gl-v2-pl-vr-uitleg").textContent = "Deze schijven zijn volgens de planning bereikt. Vink uit wat nog niet klopt: enkel de gekozen schijven worden gemarkeerd (niet verkochte eenheden worden overgeslagen) en zijn dan factureerbaar.";
            vrLijst(st.map(function (k) { return { titel: k.s.groepNaam + " · " + k.s.naam, sub: k.r.wbs + " " + k.r.naam + " is klaar · " + k.s.teMarkeren + (k.s.teMarkeren === 1 ? " eenheid te markeren" : " eenheden te markeren"), s: k.s }; }));
        }
        var m = modal("gl-v2-pl-vr"); if (m) m.show();
    }
    $("gl-v2-pl-vr-alle").addEventListener("change", function () { var aan = this.checked; document.querySelectorAll("#gl-v2-pl-vr-lijst input").forEach(function (c) { c.checked = aan; }); vrTel(); });
    $("gl-v2-pl-vr-lijst").addEventListener("change", vrTel);
    $("gl-v2-pl-vr").querySelector("form").addEventListener("submit", function (e) {
        e.preventDefault();
        var gekozen = vrGekozen(); if (!gekozen.length || vr.bezig) return;
        vr.bezig = true; $("gl-v2-pl-vr-ok").disabled = true;
        var klaar = function (titel, tekst) { vr.bezig = false; var m = modal("gl-v2-pl-vr"); if (m) m.hide(); toast("success", titel, tekst); };
        if (vr.soort === "toewijzen") {
            var uid = parseInt($("gl-v2-pl-vr-uitv").value, 10);
            if (!uid) { vr.bezig = false; vrTel(); var f = $("gl-v2-pl-vr-fout"); f.textContent = "Kies eerst een aannemer."; f.hidden = false; return; }
            aannWijsToe(gekozen.map(function (x) { return x.t; }), uid, function (ok) { if (ok) klaar("Uitvoerder toegewezen", gekozen.length + (gekozen.length === 1 ? " taak" : " taken") + " toegewezen. De bouwplanning is aangepast."); else { vr.bezig = false; vrTel(); } });
        } else if (vr.soort === "afvinken") {
            var keten = Promise.resolve(true);
            gekozen.forEach(function (x) { keten = keten.then(function (ok) { return ok === false ? false : send({ type: "wijzig", soort: "taak", id: x.r.id, velden: { voortgang: 100 } }, { silent: true }); }); });
            keten.then(function (ok) { if (ok === false) { vr.bezig = false; vrTel(); return; } klaar("Taken afgevinkt", gekozen.length + (gekozen.length === 1 ? " taak staat" : " taken staan") + " op 100 %. De planning is opnieuw berekend."); });
        } else {
            var rest = gekozen.slice(), totaal = 0; gekozen.forEach(function (x) { totaal += x.s.teMarkeren; });
            (function volgende() {
                var x = rest.shift();
                schijfPost(cfg.schijfMarkeerUrl, { stageId: x.s.stageId, terugzetten: false }, function () {
                    if (rest.length) volgende(); else klaar(gekozen.length === 1 ? "Schijf bereikt" : gekozen.length + " schijven bereikt", "Gemarkeerd voor " + totaal + (totaal === 1 ? " eenheid" : " eenheden") + ". De schijven zijn nu factureerbaar.");
                });
            })();
        }
    });
    $("gl-v2-pl-notices").addEventListener("click", function (e) {
        var va = e.target.closest("[data-vr]"); if (va) { openVraag(va.getAttribute("data-vr")); return; }
        if (e.target.closest("[data-notices-toggle]")) { ui.noticesOpen = !ui.noticesOpen; saveUi(); renderNotices(); return; }
        var sb = e.target.closest("[data-schijf-markeer]"); if (sb) { schijfMarkeer(parseInt(sb.getAttribute("data-schijf-markeer"), 10), false); return; }
        var b = e.target.closest("[data-toon]"); if (!b) return;
        var key = b.getAttribute("data-toon"), r = rowByKey(key); if (!r) return;
        // een ingeklapte fase openen
        state.rijen.forEach(function (x) { if (x.soort === "fase" && ui.collapsed[x.sleutel] && r.wbs.indexOf(x.wbs + ".") === 0) ui.collapsed[x.sleutel] = false; });
        selected = key; render();
        if (gantt) gantt.scrollToKey(key, $("gl-v2-pl-scroll"));
    });

    // ── Scrollvlak: lijstbreedte, rijmarkering, verschuiven met de muis, volledig scherm ──
    var scrollEl = $("gl-v2-pl-scroll"), listEl = $("gl-v2-pl-list"), card = $("gl-v2-pl-card");
    var curListW = 0, hoverKey = null, pan = null, suppressClick = false;
    langKoppel();
    function clamp(v, a, b) { return Math.max(a, Math.min(b, v)); }
    // Op een tablet (ontwerp 59a punt 16) begint de lijst smal, met enkel nummer en taak: zo blijft er plaats voor de grafiek.
    var SMAL = 260;
    function isPhone() { return window.innerWidth < 768; }
    function isTablet() { return !!window.matchMedia && window.matchMedia("(min-width: 768px) and (max-width: 1199.98px), (min-width: 768px) and (pointer: coarse)").matches; }
    function breedListW() { return clamp(Math.round(scrollEl.clientWidth * 0.65), 480, 640); }
    function defaultListW() { return isTablet() ? SMAL : clamp(Math.round(scrollEl.clientWidth * 0.54), 340, 680); }
    function lijstKnop() {
        var b = $("gl-v2-pl-lijstbreed"); if (!b) return;
        var smal = curListW < 340;
        b.setAttribute("aria-pressed", smal ? "false" : "true"); b.querySelector("span").textContent = smal ? "Lijst uitklappen" : "Lijst inklappen";
    }
    function applyListW(w, persist) {
        curListW = clamp(Math.round(w), 240, Math.max(260, scrollEl.clientWidth - 240));
        scrollEl.style.setProperty("--pl-list-w", curListW + "px");
        lijstKnop();
        if (persist) { ui.listW = curListW; saveUi(); }
    }
    function ensureListW() { if (!curListW && scrollEl.clientWidth) applyListW(ui.listW || defaultListW(), false); }
    function widthChanged(refocus) {
        if (ui.scale !== "alles") return;
        render(); // "Alles" past de planning in de breedte naast de lijst: dan moet de grafiek opnieuw
        if (refocus) { var sp = listEl.querySelector(".gl-v2-pl-split"); if (sp) sp.focus(); }
    }

    // Scheiding tussen lijst en grafiek: slepen, dubbelklik (compact of standaard) en pijltjestoetsen
    scrollEl.addEventListener("pointerdown", function (e) {
        var sp = e.target.closest(".gl-v2-pl-split");
        if (sp) {
            e.preventDefault();
            var x0 = e.clientX, w0 = curListW;
            sp.classList.add("is-drag");
            var mv = function (ev) { applyListW(w0 + ev.clientX - x0, false); };
            var up = function () {
                document.removeEventListener("pointermove", mv); document.removeEventListener("pointerup", up); document.removeEventListener("pointercancel", up);
                sp.classList.remove("is-drag"); ui.listW = curListW; saveUi(); widthChanged(false);
            };
            document.addEventListener("pointermove", mv); document.addEventListener("pointerup", up); document.addEventListener("pointercancel", up);
            return;
        }
        // De grafiek vastpakken en verschuiven (enkel met de muis; aanraking scrolt zelf). Een balk aanklikken blijft een klik.
        if (e.button !== 0 || e.pointerType !== "mouse" || !e.target.closest(".gl-v2-pl-chart") || e.target.closest(".gl-v2-gantt-bar, .gl-v2-pl-knoop")) return;
        pan = { x: e.clientX, y: e.clientY, l: scrollEl.scrollLeft, t: scrollEl.scrollTop, moved: false };
    });
    function endPan() {
        if (!pan) return;
        var moved = pan.moved; pan = null; scrollEl.classList.remove("is-panning");
        if (moved) { suppressClick = true; window.setTimeout(function () { suppressClick = false; }, 0); }
    }
    document.addEventListener("pointermove", function (e) {
        if (!pan) return;
        if (e.buttons === 0) { endPan(); return; }
        var dx = e.clientX - pan.x, dy = e.clientY - pan.y;
        if (!pan.moved && Math.abs(dx) + Math.abs(dy) < 4) return;
        pan.moved = true; scrollEl.classList.add("is-panning");
        scrollEl.scrollLeft = pan.l - dx; scrollEl.scrollTop = pan.t - dy;
    });
    document.addEventListener("pointerup", endPan);
    document.addEventListener("pointercancel", endPan);
    scrollEl.addEventListener("click", function (e) { if (suppressClick) { e.stopPropagation(); e.preventDefault(); } }, true);
    scrollEl.addEventListener("dblclick", function (e) {
        if (!e.target.closest(".gl-v2-pl-split")) return;
        applyListW(curListW > 360 ? 320 : defaultListW(), true); widthChanged(false);
    });
    scrollEl.addEventListener("keydown", function (e) {
        if (!e.target.closest(".gl-v2-pl-split")) return;
        var d = e.key === "ArrowLeft" ? -24 : e.key === "ArrowRight" ? 24 : 0;
        if (!d) return;
        e.preventDefault(); applyListW(curListW + d, true); widthChanged(true);
    });

    var lijstBtn = $("gl-v2-pl-lijstbreed");
    if (lijstBtn) lijstBtn.addEventListener("click", function () { applyListW(curListW < 340 ? breedListW() : SMAL, true); render(); });

    // Rijmarkering: wie met de muis op een rij in de lijst of in de grafiek staat, kleurt de hele rij in beide
    function setHover(key) {
        if (key === hoverKey) return;
        var prev = listEl.querySelector(".gl-v2-pl-r.is-hover"); if (prev) prev.classList.remove("is-hover");
        hoverKey = key;
        if (gantt) gantt.hover(key);
    }
    scrollEl.addEventListener("pointermove", function (e) {
        if (pan) return;
        var row = e.target.closest(".gl-v2-pl-r"), key = null, fromChart = false;
        if (row) key = row.getAttribute("data-key");
        else if (gantt && e.target.closest(".gl-v2-pl-chart")) { key = gantt.keyAt(e.clientY); fromChart = true; }
        if (key === hoverKey) return;
        setHover(key);
        if (fromChart && key) { var el = listEl.querySelector(".gl-v2-pl-r[data-key=\"" + key + "\"]"); if (el) el.classList.add("is-hover"); }
    });
    scrollEl.addEventListener("pointerleave", function () { setHover(null); });

    // Navigatie
    $("gl-v2-pl-start").addEventListener("click", function () { if (gantt) gantt.scrollToStart(scrollEl); });

    // Volledig scherm
    var fsBtn = $("gl-v2-pl-fs");
    function setFs(on) {
        card.classList.toggle("is-fullscreen", on); document.documentElement.classList.toggle("gl-v2-pl-fs", on);
        fsBtn.setAttribute("aria-pressed", on ? "true" : "false");
        fsBtn.querySelector("i").className = "ph " + (on ? "ph-arrows-in" : "ph-arrows-out");
        var naam = on ? "Volledig scherm sluiten" : "Volledig scherm";
        fsBtn.setAttribute("aria-label", naam); fsBtn.title = on ? "Volledig scherm sluiten (Esc)" : "Planning schermvullend tonen";
    }
    fsBtn.addEventListener("click", function () { setFs(!card.classList.contains("is-fullscreen")); });
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && card.classList.contains("is-fullscreen") && !panel && !document.querySelector(".gl-v2-select-panel.is-open")) setFs(false);
    });

    // Het scrollvlak wordt breder of smaller (venster, volledig scherm): lijstbreedte bijstellen, en bij "Alles" opnieuw passen
    if (window.ResizeObserver) {
        var lastW = 0;
        new ResizeObserver(function () {
            var w = scrollEl.clientWidth;
            if (!w || Math.abs(w - lastW) < 24) return;
            lastW = w;
            if (curListW) applyListW(ui.listW || defaultListW(), false);
            if (ui.scale === "alles" && gantt) render();
        }).observe(scrollEl);
    }

    // ══════════ Zijpaneel ══════════
    var panel = null; // { mode, key, id, sectieId, naId, naSoort }
    var BEPERKINGEN = [
        { value: "0", text: "Zo vroeg mogelijk" }, { value: "1", text: "Moet beginnen op" }, { value: "2", text: "Niet eerder beginnen dan" },
        { value: "3", text: "Niet later beginnen dan" }, { value: "4", text: "Niet eerder eindigen dan" }, { value: "5", text: "Niet later eindigen dan" }, { value: "6", text: "Moet eindigen op" }
    ];

    function wrapOf(id) { return $(id + "_select"); }
    function setSelect(id, items, value, emptyText) { if (window.GlV2Select) window.GlV2Select.setItems(wrapOf(id), items, value, emptyText); }
    function getSelect(id) { var el = $(id); return el ? el.value : ""; }
    function fieldOf(id) { var el = $(id + "_picker") || wrapOf(id) || $(id); return el ? el.closest(".gl-v2-field") : null; }
    function showField(id, on) { var f = fieldOf(id); if (f) f.hidden = !on; }
    function setDate(id, iso) { if (window.GlV2DatePicker) window.GlV2DatePicker.setValue(id, iso || ""); }
    function getDate(id) { var el = $(id); return el && el.value ? el.value : null; }
    function indent(r) { return new Array(r.niveau + 1).join("– ") + r.wbs + " " + r.naam; }

    function faseItems() { return state.rijen.filter(function (r) { return r.soort === "fase"; }).map(function (r) { return { value: String(r.id), text: indent(r) }; }); }
    function kinderenVan(faseId) { return state.rijen.filter(function (r) { return r.ouderFaseId === faseId; }); }

    function plaatsItems(faseId) {
        var items = [{ value: "", text: "Achteraan in de fase" }];
        kinderenVan(faseId).forEach(function (r) { items.push({ value: r.soort === "fase" ? "f" + r.id : "t" + r.id, text: "Na " + r.wbs + " " + r.naam }); });
        return items;
    }

    function showPanel(kicker, title, sub) {
        $("gl-v2-pl-panel-kicker").textContent = kicker; $("gl-v2-pl-panel-title").textContent = title; $("gl-v2-pl-panel-sub").textContent = sub || "";
        window.setTimeout(function () { var b = $("gl-v2-pl-panel-bewaar"), o = $("gl-v2-pl-panel-save"); if (b && o) b.textContent = o.textContent.trim() === "Opslaan" ? "Bewaar" : "Voeg toe"; }, 0);
        $("gl-v2-pl-form-error").hidden = true;
        $("gl-v2-pl-backdrop").hidden = false; var p = $("gl-v2-pl-panel"); p.hidden = false; p.setAttribute("aria-hidden", "false");
        window.setTimeout(function () { $("gl-v2-pl-f-naam").focus(); }, 30);
    }
    function closePanel() {
        panel = null; proefNr++;
        $("gl-v2-pl-backdrop").hidden = true; var p = $("gl-v2-pl-panel"); p.hidden = true; p.setAttribute("aria-hidden", "true");
    }
    // Blokkerende fout: gecentreerde inline melding (design-handoff 4g) in plaats van een toast rechtsonder.
    function toonFout(titel, tekst) {
        var el = $("gl-v2-pl-fout"); if (!el) { toast("danger", titel, tekst); return; }
        $("gl-v2-pl-fout-titel").textContent = titel || "Dat kan niet";
        $("gl-v2-pl-fout-tekst").textContent = tekst || "";
        el.hidden = false;
    }
    function verbergFout() { var el = $("gl-v2-pl-fout"); if (el) el.hidden = true; }
    $("gl-v2-pl-fout-close").addEventListener("click", verbergFout);
    document.addEventListener("keydown", function (e) { if (e.key === "Escape") verbergFout(); });

    function formError(msg) { var el = $("gl-v2-pl-form-error"); el.querySelector("span").textContent = msg; el.hidden = false; el.scrollIntoView({ block: "nearest" }); }

    function zetVorm(soort) {
        $("gl-v2-pl-wrap-estafette").hidden = true;
        sluitKies();
        document.querySelector(".gl-v2-pl-only-taak").hidden = soort !== "taak";
        document.querySelector(".gl-v2-pl-only-fase").hidden = soort !== "fase";
        document.querySelector(".gl-v2-pl-only-planning").hidden = soort !== "planning";
        zetUitvoerderSelect("gl-v2-pl-f-uitv", null); zetUitvoerderSelect("gl-v2-pl-f-uitvf", null);   // nieuw paneel: geen keuze van een vorige rij overhouden
        var nieuw = !!panel && /-nieuw$/.test(panel.mode);
        Array.prototype.forEach.call(document.querySelectorAll("#gl-v2-pl-form .gl-v2-pl-bij-bewerken"), function (el) { el.hidden = nieuw; });
        Array.prototype.forEach.call(document.querySelectorAll("#gl-v2-pl-form .gl-v2-pl-koppelgroep"), function (el) { el.hidden = true; });
        $("gl-v2-pl-gevolg").hidden = true; proefNr++;
    }
    function paneelSub() { var a = actief(); return [$("gl-v2-pl-empty-title").getAttribute("data-project"), a ? (a.isHoofd ? "Hoofdplanning" : a.naam) : ""].filter(Boolean).join(" · "); }
    // De kop "Koppelingen" staat er enkel als er iets te koppelen valt
    function koppelKop() {
        Array.prototype.forEach.call(document.querySelectorAll("#gl-v2-pl-form .gl-v2-pl-koppelgroep"), function (el) {
            var s = el.parentNode, iets = Array.prototype.some.call(s.querySelectorAll("#gl-v2-pl-wrap-schijf, #gl-v2-pl-wrap-schijff, #gl-v2-pl-wrap-traj, #gl-v2-pl-wrap-trajf"), function (w) { return !w.hidden; });
            el.hidden = !iets;
        });
    }
    function taakVorm(on) { zetVorm(on ? "taak" : "fase"); }
    // Uitvoerder: doorzoekbare keuzelijst (gl-v2-combo) met enkel aannemers die een contract hebben in het project.
    // `leeg` = de tekst als er geen eigen keuze is (placeholder, bv. "Van de fase: …").
    function zetUitvoerderSelect(id, waarde, leeg) {
        var hidden = $(id), root = hidden && hidden.closest("[data-gl-v2-combo]"), cmb = window.GlV2Combo;
        if (!root || !cmb) return;
        var lijst = (state.uitvoerders || []).filter(function (u) { return u.inProject; });
        cmb.setOptions(root, lijst.map(function (u) { return { id: String(u.id), text: u.naam }; }));
        var gekozen = waarde != null ? lijst.filter(function (u) { return u.id === waarde; })[0] : null;
        var inp = root.querySelector(".gl-v2-combo-input"); if (inp) inp.placeholder = leeg || "Geen";
        if (gekozen) cmb.setValue(root, String(gekozen.id), gekozen.naam); else cmb.setValue(root, "", "");
    }

    // ── Eenhedenkiezer (59j, 69c, 69g): per betalingsgroep en verdieping, een vakje per eenheid, bovenaan wat gekozen is en zoeken ──
    // items: [{ id, naam, groepNaam, typeNaam, verdieping, aan, uit, titel }]. De vakjes blijven in de DOM, ook in een ingeklapte verdieping, zodat de lezers van "input:checked" blijven werken.
    function ekKort(naam) { var d = String(naam || "").trim().split(/\s+/); return d.length > 1 ? d[d.length - 1] : String(naam || ""); }
    function ekBouw(host, items, opties) {
        opties = opties || {};
        var groepen = eenheidGroepen(items.map(function (i) { return { eenheid: { naam: i.naam, groepNaam: i.groepNaam, typeNaam: i.typeNaam, verdieping: i.verdieping }, item: i }; }));
        var html = "<div class=\"gl-v2-pl-ek-kop\"><span class=\"gl-v2-pl-ek-samen\" data-ek-samen></span><button type=\"button\" class=\"gl-v2-btn gl-v2-btn-text\" data-ek-wis hidden>Alles wissen</button></div>" +
            "<div class=\"gl-v2-field-box gl-v2-pl-ek-zoek\"><i class=\"ph ph-magnifying-glass\" aria-hidden=\"true\"></i><input type=\"search\" class=\"gl-v2-field-input\" data-ek-zoek placeholder=\"Zoek eenheid (bv. 2.03, P07)\" aria-label=\"Zoek een eenheid\" autocomplete=\"off\" /></div><div class=\"gl-v2-pl-ek-lijst\">";
        var top = null;
        groepen.forEach(function (g, i) {
            if (g.top !== top) { top = g.top; var n = groepen.filter(function (x) { return x.top === g.top; }).reduce(function (s, x) { return s + x.items.length; }, 0); html += "<div class=\"gl-v2-pl-ek-top\" data-ek-top>" + esc(g.top) + " · " + n + "</div>"; }
            var open = groepen.length === 1 || g.items.some(function (x) { return x.item.aan; });
            html += "<div class=\"gl-v2-pl-ek-groep\" data-ek-groep" + (open ? " data-open" : "") + "><div class=\"gl-v2-pl-ek-sub\"><input type=\"checkbox\" data-ek-alles aria-label=\"" + esc(g.sub) + ": alles kiezen\" /><button type=\"button\" data-ek-open aria-expanded=\"" + open + "\"><span>" + esc(g.sub.charAt(0).toUpperCase() + g.sub.slice(1)) + "</span><em data-ek-tel></em><i class=\"ph ph-caret-" + (open ? "down" : "right") + "\" aria-hidden=\"true\"></i></button></div>" +
                "<div class=\"gl-v2-pl-ek-chips\"" + (open ? "" : " hidden") + ">" + g.items.map(function (x) {
                    var it = x.item;
                    return "<label class=\"gl-v2-pl-ek-chip" + (it.uit ? " is-uit" : "") + "\" title=\"" + esc(it.titel || it.naam) + "\" data-zoek=\"" + esc((it.naam + " " + ekKort(it.naam)).toLowerCase()) + "\"><input type=\"checkbox\" value=\"" + it.id + "\"" + (it.aan ? " checked" : "") + (it.uit ? " disabled" : "") + " /><span>" + esc(ekKort(it.naam)) + "</span></label>";
                }).join("") + "</div></div>";
        });
        html += items.length ? "" : "<span class=\"gl-v2-field-help\" style=\"padding:8px 12px\">" + esc(opties.leeg || "Er zijn geen eenheden om te kiezen.") + "</span>";
        host.innerHTML = html + "</div>";
        host._ek = { namen: items.reduce(function (o, i) { o[i.id] = i.naam; return o; }, {}), type: opties.eenvoud };
        if (!host._ekBedraad) {
            host._ekBedraad = true;
            host.addEventListener("click", function (e) {
                var o = e.target.closest("[data-ek-open]");
                if (o) { var g = o.closest("[data-ek-groep]"), aan = o.getAttribute("aria-expanded") !== "true"; o.setAttribute("aria-expanded", String(aan)); g.querySelector(".gl-v2-pl-ek-chips").hidden = !aan; o.querySelector("i").className = "ph ph-caret-" + (aan ? "down" : "right"); return; }
                if (e.target.closest("[data-ek-wis]")) {
                    var eerste = null;
                    Array.prototype.forEach.call(host.querySelectorAll(".gl-v2-pl-ek-chip input:checked:not(:disabled)"), function (i) { i.checked = false; eerste = eerste || i; });
                    ekTel(host); if (eerste) eerste.dispatchEvent(new Event("change", { bubbles: true }));
                }
            });
            host.addEventListener("change", function (e) {
                var all = e.target.closest("[data-ek-alles]");
                if (all) {
                    var groep = all.closest("[data-ek-groep]"), eerste = null;
                    Array.prototype.forEach.call(groep.querySelectorAll(".gl-v2-pl-ek-chip:not([hidden]) input:not(:disabled)"), function (i) { if (i.checked !== all.checked) { i.checked = all.checked; eerste = eerste || i; } });
                    ekTel(host); if (eerste) eerste.dispatchEvent(new Event("change", { bubbles: true })); return;
                }
                ekTel(host);
            });
            host.addEventListener("input", function (e) {
                if (!e.target.matches("[data-ek-zoek]")) return;
                var q = e.target.value.trim().toLowerCase();
                Array.prototype.forEach.call(host.querySelectorAll("[data-ek-groep]"), function (g) {
                    var tonen = 0;
                    Array.prototype.forEach.call(g.querySelectorAll(".gl-v2-pl-ek-chip"), function (c) { var ok = !q || c.getAttribute("data-zoek").indexOf(q) >= 0; c.hidden = !ok; if (ok) tonen++; });
                    g.hidden = q && !tonen; if (q && tonen) { g.querySelector(".gl-v2-pl-ek-chips").hidden = false; }
                    else if (!q) g.querySelector(".gl-v2-pl-ek-chips").hidden = g.querySelector("[data-ek-open]").getAttribute("aria-expanded") !== "true";
                });
                Array.prototype.forEach.call(host.querySelectorAll("[data-ek-top]"), function (t) { var v = t.nextElementSibling, zichtbaar = false; while (v && !v.hasAttribute("data-ek-top")) { if (!v.hidden) zichtbaar = true; v = v.nextElementSibling; } t.hidden = !zichtbaar; });
            });
            host.addEventListener("keydown", function (e) { if (e.key === "Enter" && e.target.matches("[data-ek-zoek]")) e.preventDefault(); });
        }
        ekTel(host);
    }
    // Tellers per verdieping, het groepsvakje en de samenvatting bovenaan
    function ekTel(host) {
        var totaal = 0, gekozen = [];
        Array.prototype.forEach.call(host.querySelectorAll("[data-ek-groep]"), function (g) {
            var inputs = g.querySelectorAll(".gl-v2-pl-ek-chip input"), n = 0, vrij = 0;
            Array.prototype.forEach.call(inputs, function (i) { if (i.checked) { n++; gekozen.push(i); } if (!i.disabled) vrij++; });
            totaal += inputs.length;
            g.querySelector("[data-ek-tel]").textContent = n + " / " + inputs.length;
            var all = g.querySelector("[data-ek-alles]"); all.checked = vrij > 0 && n === inputs.length; all.indeterminate = n > 0 && n < inputs.length; all.disabled = vrij === 0;
        });
        var s = host.querySelector("[data-ek-samen]"), w = host.querySelector("[data-ek-wis]");
        if (s) s.innerHTML = gekozen.length ? "<span class=\"gl-v2-pl-u is-totaal\"><b>" + gekozen.length + (gekozen.length === 1 ? " eenheid" : " eenheden") + "</b></span>" : "<span class=\"gl-v2-field-help\">Niets gekozen</span>";
        if (w) w.hidden = !gekozen.length;
    }
    function ekGekozen(host) { return Array.prototype.map.call(host.querySelectorAll(".gl-v2-pl-ek-chip input:checked:not(:disabled)"), function (i) { return parseInt(i.value, 10); }); }

    // ── Planning (hoofdplanning of bouwdeel) toevoegen of instellen ──
    function openPlanning(bestaand) {
        if (!canWrite) return;
        var p = bestaand ? actief() : null;
        if (bestaand && !p) return;
        panel = { mode: bestaand ? "planning-bewerken" : "planning-nieuw", id: p ? p.id : null, isHoofd: !!(p && p.isHoofd) };
        zetVorm("planning");
        var info = $("gl-v2-pl-info");
        info.hidden = !(bestaand && p && !p.isHoofd && !canDelete);
        info.innerHTML = info.hidden ? "" : "<span>Verwijderen van een planning vraagt het recht Verwijderen op Planning. Je rol heeft dat niet.</span>";
        $("gl-v2-pl-f-naam").value = p ? p.naam : "";
        var hoofd = panel.isHoofd;
        var eigen = p ? (p.eenheidIds || []) : [];
        var planNaam = {}; (state.planningen || []).forEach(function (x) { planNaam[x.id] = x.naam; });
        // Hoofdplanning zonder eigen eenheden = alle eenheden zonder andere planning; met eigen eenheden = enkel die
        var hoofdVast = hoofd && !p.id;                                   // nog niet bewaard: niets te kiezen
        var hoofdAlgemeen = hoofd && eigen.length === 0;
        panel.eenhedenStart = null;
        $("gl-v2-pl-f-eenheden-label").textContent = hoofd ? "Eenheden in de hoofdplanning" : "Woningen en gebouwen";
        $("gl-v2-pl-f-eenheden-help").textContent = hoofd
            ? "Kies voor welke eenheden de hoofdplanning geldt. Zolang je niets kiest, geldt ze voor alle eenheden die geen eigen planning hebben. Eenheden in een andere planning kan je hier niet kiezen."
            : "Optioneel. Kies de woningen of het gebouw waar deze planning voor geldt. Een planning mag meerdere eenheden bundelen; een eenheid zit in hoogstens één planning, ook als de betalingsgroep meerdere eenheden heeft.";
        ekBouw($("gl-v2-pl-f-eenheden"), (state.eenheden || []).map(function (e) {
            if (hoofd) {
                var vrijVoorHoofd = e.planningId == null || e.planningId === p.id;
                return { id: e.id, naam: e.naam, groepNaam: e.groepNaam, typeNaam: e.typeNaam, verdieping: e.verdieping, aan: vrijVoorHoofd && (hoofdAlgemeen || eigen.indexOf(e.id) >= 0), uit: !vrijVoorHoofd || hoofdVast, titel: e.naam + (vrijVoorHoofd ? "" : " · zit in " + (planNaam[e.planningId] || "een andere planning")) };
            }
            var inAndere = e.planningId != null && eigen.indexOf(e.id) < 0;
            return { id: e.id, naam: e.naam, groepNaam: e.groepNaam, typeNaam: e.typeNaam, verdieping: e.verdieping, aan: eigen.indexOf(e.id) >= 0, uit: inAndere, titel: e.naam + (inAndere ? " · zit in " + (planNaam[e.planningId] || "een andere planning") : "") };
        }), { leeg: "Dit project heeft nog geen woningen of gebouwen." });
        $("gl-v2-pl-wrap-bouwdeel").hidden = false;
        if (hoofd) panel.eenhedenStart = hoofdVast ? null : gekozenEenheden().join(",");
        setDate("gl-v2-pl-f-pstart", p ? p.startDatum : "");
        var del = $("gl-v2-pl-panel-delete"); if (del) del.hidden = !(canDelete && p && !p.isHoofd && p.id);
        $("gl-v2-pl-panel-again").hidden = true;
        $("gl-v2-pl-panel-save").querySelector("span").textContent = bestaand ? "Opslaan" : "Planning toevoegen";
        showPanel("PLANNING", bestaand ? p.naam : "Nieuwe planning", bestaand ? (p.isHoofd ? "Hoofdplanning: geldt voor het hele project" : (p.eenhedenTekst ? "Voor " + p.eenhedenTekst : "")) : "Een planning voor een of meer woningen of een gebouw, naast de hoofdplanning");
    }
    function gekozenEenheden() { return ekGekozen($("gl-v2-pl-f-eenheden")); }
    function vraagVerwijderPlanning(p) {
        var n = p.aantalTaken || 0;
        var desc = "De planning " + p.naam + (n ? " en haar " + n + (n === 1 ? " taak" : " taken") : "") + " worden verwijderd. Taken in andere plannings die erop wachten verliezen deze voorganger. Dit kan je niet ongedaan maken.";
        var run = function () { send({ type: "planningVerwijder", planningId: p.id }); closePanel(); };
        if (window.GlV2Bevestig) window.GlV2Bevestig({ title: "Planning verwijderen?", desc: desc, ok: "Verwijderen", tone: "danger", icon: "ph-trash" }).then(function (ok) { if (ok) run(); });
        else if (window.confirm(desc)) run();
    }

    // ── Sjablonen: toepassen op woningen of gebouwen, en een planning bewaren als sjabloon ──
    function modal(id) { var el = $(id); return el && window.bootstrap ? window.bootstrap.Modal.getOrCreateInstance(el) : null; }
    function postJson(url, body) {
        return fetch(url, {
            method: "POST", credentials: "same-origin",
            headers: { "Content-Type": "application/json", "RequestVerificationToken": token(), "X-Requested-With": "XMLHttpRequest" },
            body: JSON.stringify(body)
        }).then(function (r) {
            if (r.status === 403) throw new Error("Je hebt hier geen recht toe.");
            if (!r.ok) throw new Error("Opslaan mislukt. Probeer het zo opnieuw.");
            return r.json();
        });
    }
    function herlaadStaat() {
        return fetch(cfg.staatUrl + (cfg.staatUrl.indexOf("?") < 0 ? "?" : "&") + "planningId=" + (state.actiefPlanningId || 0), { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { return r.json(); }).then(function (s) { state = s; render(); });
    }
    // Bouwlagen zoals wij ze noemen: 1 = gelijkvloers, 2 = 1ste verdieping, 3 = 2de verdieping, ...
    function laagNaam(n) { return n <= 1 ? "gelijkvloers" : (n - 1) + (n - 1 === 1 || n - 1 === 8 ? "ste" : "de") + " verdieping"; }
    function laagKort(n) { return n <= 1 ? "GV" : String(n - 1); }
    // Keuzeknoppen per bouwlaag (terrassen of luifels bij de afdek). data = attributen die de klik herkent.
    function lagenHtml(aantal, gekozen, data) {
        var html = "";
        for (var n = 1; n <= Math.max(1, aantal); n++) {
            var aan = (gekozen || []).indexOf(n) >= 0;
            html += "<button type=\"button\" class=\"gl-v2-pl-laag\" " + data + " data-laag=\"" + n + "\" aria-pressed=\"" + aan + "\" title=\"Afdek " + laagNaam(n) + "\" aria-label=\"Afdek " + laagNaam(n) + "\">" + laagKort(n) + "</button>";
        }
        return html;
    }
    function schoonLagen(lijst, aantal) { return (lijst || []).filter(function (n, i, a) { return n >= 1 && n <= aantal && a.indexOf(n) === i; }).sort(function (a, b) { return a - b; }); }
    function wisselLaag(lijst, n) { var i = lijst.indexOf(n); if (i >= 0) lijst.splice(i, 1); else lijst.push(n); return lijst; }

    // ── Projectsjabloon: planning, traject en schijven in één keer, aangepast aan het gebouw (design-handoff 59g/59h) ──
    // Links de antwoorden (de verborgen velden hieronder zijn de bron van waarheid, de knoppen tonen ze), rechts "Wat er gebeurt" per onderdeel.
    var pjSchermAan = cfg.scherm === "projectsjabloon";
    var pj = { res: null, berekening: null, loopt: false, gevels: [], indeel: false, nrs: {}, keuzes: [], gekozen: null, aanvraag: 0, timer: null, bezig: false, terrassen: [], ai: {}, vorige: null, opp: [], oppVoor: null, aanpassingen: null, voorstel: null, gelezen: null, keuzeVoor: null, opdracht: 0, reken: 0, pollTimer: null };
    var PJ_VELDEN = ["verd", "kelder", "dak", "lagen", "een"];
    function pjAantal() { return Math.max(1, Math.min(20, parseInt($("gl-v2-pl-pj-verd").value, 10) || 1)); }
    function pjLagen() {
        var aantal = pjAantal();
        pj.terrassen = schoonLagen(pj.terrassen, aantal);
        $("gl-v2-pl-pj-lagen").innerHTML = lagenHtml(aantal, pj.terrassen, "data-pj=\"1\"");
        $("gl-v2-pl-pj-verd-t").textContent = aantal;
        $("gl-v2-pl-pj-min").disabled = aantal <= 1; $("gl-v2-pl-pj-plus").disabled = aantal >= 20;
    }
    function pjAntwoorden() {
        return {
            verdiepingen: pjAantal(),
            kelder: $("gl-v2-pl-pj-kelder").checked, dak: $("gl-v2-pl-pj-dak").value || null,
            terrassen: schoonLagen(pj.terrassen, pjAantal()),
            eenPlanningVoorAlles: $("gl-v2-pl-pj-een").checked,
            inHoofdplanning: $("gl-v2-pl-pj-een").checked && $("gl-v2-pl-pj-hoofd").checked && !$("gl-v2-pl-pj-hoofd").disabled,
            woningenStartNa: $("gl-v2-pl-pj-q-startna").hidden ? null : $("gl-v2-pl-pj-startna").value,
            groepGrootte: $("gl-v2-pl-pj-een").checked || pj.indeel ? 0 : Math.max(0, parseInt($("gl-v2-pl-pj-groep").value, 10) || 0),
            groepen: $("gl-v2-pl-pj-een").checked || !pj.indeel ? [] : pjGroepen(),
            vervangPlanning: canDelete && $("gl-v2-pl-pj-vervang").checked,
            gevelafwerkingen: $("gl-v2-pl-pj-q-gevel").hidden ? [] : pj.gevels.slice(),
            // Oppervlaktes en wijzigingen gaan enkel mee zodra er een voorstel is: zonder voorstel blijft het sjabloon zoals het is.
            oppervlaktes: pjMetAanpassing() ? pj.opp.slice() : [],
            aanpassingen: pjMetAanpassing() ? pj.aanpassingen : null
        };
    }
    // ── Planning aanpassen aan de beschrijving: oppervlaktes, voorstel van de AI, aan- en uitvinken, doorrekenen door de planning ──
    function pjAanpasKan() { return !!(pj.gekozen && pj.gekozen.isGebouw && $("gl-v2-pl-pj-een").checked && cfg.projectSjabloonAanpassenUrl); }
    function pjMetAanpassing() { return !!pj.aanpassingen && pjAanpasKan(); }
    function pjAanpasWis() {
        pj.aanpassingen = null; pj.voorstel = null; pj.opp = []; pj.oppVoor = null; pj.opdracht++;
        window.clearTimeout(pj.pollTimer);
        pj.loopt = false; pj.berekening = null;
        $("gl-v2-pl-pj-aanpas").hidden = true; $("gl-v2-pl-pj-aanpas").disabled = false; $("gl-v2-pl-pj-aanpas-res").hidden = true;
        $("gl-v2-pl-pj-aanpas-uitleg").textContent = "Beschrijf het gebouw bij stap 1 en klik op Laat de AI een voorstel doen: dan past de AI ook de taken aan.";
    }
    // De taakwijzigingen horen bij één gebouw: wijzigt dat, dan vervallen ze en kan je ze opnieuw laten maken
    function pjVerouderd() {
        pj.aanpassingen = null; pj.voorstel = null; pj.loopt = false; pj.opdracht++; window.clearTimeout(pj.pollTimer);
        $("gl-v2-pl-pj-aanpas-res").hidden = true; $("gl-v2-pl-pj-aanpas").hidden = false; $("gl-v2-pl-pj-aanpas").disabled = false;
        $("gl-v2-pl-pj-aanpas-uitleg").textContent = "Je wijzigde het gebouw: de taakwijzigingen van de AI zijn vervallen.";
    }
    function pjAanpasToon() {
        var kan = pjAanpasKan();
        $("gl-v2-pl-pj-q-aanpas").hidden = !kan;
        if (!kan) return;
        var keuze = [pj.gekozen.id, pjAantal(), $("gl-v2-pl-pj-kelder").checked, $("gl-v2-pl-pj-dak").value, pj.gevels.slice().sort().join(","), schoonLagen(pj.terrassen, pjAantal()).join(",")].join("|");
        if ((pj.aanpassingen || pj.loopt) && pj.keuzeVoor !== keuze) pjVerouderd();
        if (!pj.aanpassingen && !pj.loopt) pj.keuzeVoor = keuze;
        // Een ander aantal bouwlagen: de oppervlaktes opnieuw verdelen.
        var sleutel = pj.gekozen.id + "|" + pjAantal();
        if (pj.oppVoor === sleutel) return;
        pj.oppVoor = sleutel; pj.opp = [];
        pjDoorrekenen();
    }
    function pjOppVul() {
        $("gl-v2-pl-pj-opp").innerHTML = pj.opp.map(function (m2, i) {
            return "<label><span>" + esc(laagNaam(i + 1)) + "</span><span class=\"gl-v2-field-box\"><input type=\"number\" class=\"gl-v2-field-input\" min=\"0\" step=\"1\" inputmode=\"numeric\" data-opp=\"" + i + "\" value=\"" + Math.round(m2) + "\" /><span class=\"gl-v2-field-unit\">m²</span></span></label>";
        }).join("") || "<span class=\"gl-v2-field-help\">De eenheden hebben geen oppervlakte: de normen tellen niet.</span>";
        pjSamenToon();
    }
    // De bovenste gekozen bouwlaag kan meerdere verdiepingen van de eenheden samentellen: dat zeggen we erbij zolang het voorstel er staat
    function pjSamenToon() {
        var el = $("gl-v2-pl-pj-samen"), delen = (pj.berekening && pj.berekening.samengevoegdeLagen) || [], laatste = pj.opp.length ? pj.opp[pj.opp.length - 1] : 0;
        var som = delen.reduce(function (n, d) { return n + d.m2; }, 0);
        el.hidden = !delen.length || Math.abs(som - laatste) > 2;
        if (!el.hidden) el.textContent = "De " + laagNaam(pj.opp.length) + " = " + delen.map(function (d) { return Math.round(d.m2); }).join(" + ") + " m² van de verdiepingen " + delen.map(function (d) { return d.verdieping; }).join(" en ") + ", omdat je " + pj.opp.length + (pj.opp.length === 1 ? " bouwlaag" : " bouwlagen") + " koos.";
    }
    function pjDoorrekenen() {
        if (!pjAanpasKan()) return;
        var nr = ++pj.reken, antwoorden = pjAntwoorden();
        antwoorden.oppervlaktes = pj.opp.slice(); antwoorden.aanpassingen = pj.aanpassingen;
        postJson(cfg.projectSjabloonDoorrekenenUrl, { sjabloonId: pj.gekozen.id, antwoorden: antwoorden }).then(function (res) {
            if (nr !== pj.reken || !res.ok) return;
            pj.berekening = res;
            if (!pj.opp.length) { pj.opp = (res.oppervlaktes || []).slice(); pjOppVul(); } else pjSamenToon();
            pjBerekeningToon(res); pjKaarten();
        }).catch(function (e) { $("gl-v2-pl-pj-aanpas-uitleg").textContent = e.message || "Doorrekenen mislukt."; });
    }
    function pjBerekeningToon(res) {
        var anders = (res.rijen || []).filter(function (r) { return r.oud !== r.nieuw; }).length;
        $("gl-v2-pl-pj-rijen").innerHTML = "<table><thead><tr><th>Taak</th><th>Sjabloon</th><th>Voorstel</th></tr></thead><tbody>" + (res.rijen || []).map(function (r) {
            return "<tr" + (r.oud !== r.nieuw ? " class=\"is-anders\"" : "") + "><td>" + esc(r.naam) + "<small>" + esc(r.fase) + "</small></td><td>" + (r.oud == null ? "nieuw" : r.oud + " d") + "</td><td>" + (r.nieuw == null ? "weg" : r.nieuw + " d") + "</td></tr>";
        }).join("") + "</tbody></table>";
        $("gl-v2-pl-pj-rijen").parentNode.querySelector("summary").textContent = "Alle taken met hun duur · " + anders + " anders dan in het sjabloon";
    }
    function pjWijzigingenToon() {
        var a = pj.aanpassingen, v = pj.voorstel, html = "";
        function rij(soort, i, aan, titel, reden) {
            return "<label class=\"gl-v2-pl-pj-wz\"><input type=\"checkbox\" data-wz=\"" + soort + "\" data-i=\"" + i + "\"" + (aan ? " checked" : "") + " /><span><b>" + titel + "</b><small>" + esc(reden) + "</small></span></label>";
        }
        function groep(titel, rijen) { return rijen.length ? "<b class=\"gl-v2-pl-pj-kop\">" + titel + "</b>" + rijen.join("") : ""; }
        html += groep("Taken", (a.taken || []).map(function (t, i) {
            return rij("taken", i, t.aan, esc(t.naam) + " — " + (t.weglaten ? "weglaten" : t.duur != null ? t.duur + " werkdagen" : t.omvang + " % van het werk"), t.reden);
        }));
        html += groep("Andere volgorde (kies zelf, en kijk wat de duur doet)", (a.volgorde || []).map(function (o, i) { return rij("volgorde", i, o.aan, esc(o.naam) + " — na " + esc(o.na), o.reden); }));
        html += groep("Niet in het sjabloon (kies zelf)", (a.nieuw || []).map(function (n, i) {
            return rij("nieuw", i, n.aan, esc(n.naam) + " — " + n.duur + " werkdagen" + (n.blokNaam ? " in " + esc(n.blokNaam) : ""), n.reden);
        }));
        if (!html) html = "<p class=\"gl-v2-field-help\">Volgens de AI hoeft er niets aan het sjabloon te veranderen. De normen rekenen wel met de oppervlaktes.</p>";
        $("gl-v2-pl-pj-wijzigingen").innerHTML = html;
        var aannames = v.aannames || [], vragen = v.vragen || [];
        $("gl-v2-pl-pj-aannames").innerHTML = aannames.length ? aannames.map(function (x) { return "<li>" + esc(x) + "</li>"; }).join("") : "<li>Geen aannames.</li>";
        $("gl-v2-pl-pj-vraag").hidden = !vragen.length;
        $("gl-v2-pl-pj-vraagtekst").innerHTML = vragen.map(function (x) { return "<p>" + esc(x) + "</p>"; }).join("");
        $("gl-v2-pl-pj-antwoord").value = "";
    }
    // Eén vraag aan de AI om de taken aan te passen; de keuzes van het gebouw staan dan al goed
    function pjStartAanpassen(extra) {
        var tekst = $("gl-v2-pl-pj-beschrijving").value.trim(), uitleg = $("gl-v2-pl-pj-aanpas-uitleg"), knop = $("gl-v2-pl-pj-aanpas");
        if (!pjAanpasKan()) return;
        if (!tekst) { uitleg.textContent = "Beschrijf eerst het gebouw bij stap 1."; $("gl-v2-pl-pj-beschrijving").focus(); return; }
        pjAanpasToon();
        knop.hidden = true; pj.loopt = true; pj.aanpassingen = null; $("gl-v2-pl-pj-aanpas-res").hidden = true;
        uitleg.textContent = "De AI werkt aan de taken… Je kan intussen verder kijken.";
        var nr = ++pj.opdracht, antwoorden = pjAntwoorden();
        antwoorden.oppervlaktes = pj.opp.slice(); antwoorden.aanpassingen = null;
        function mislukt(t) { pj.loopt = false; knop.hidden = false; knop.disabled = false; uitleg.textContent = t; pjStappen(); }
        postJson(cfg.projectSjabloonAanpassenUrl, { sjabloonId: pj.gekozen.id, antwoorden: antwoorden, beschrijving: (tekst + (extra ? "\nAntwoord op je vraag: " + extra : "")).slice(0, 2000) }).then(function (res) {
            if (nr !== pj.opdracht) return;
            if (!res.id) { mislukt(res.fout || "De AI kon niet starten."); return; }
            pjVraagStand(res.id, nr, Date.now());
        }).catch(function (e) { if (nr === pj.opdracht) mislukt(e.message || "De AI kon niet bereikt worden."); });
        pjStappen();
    }
    function pjVraagStand(id, nr, begin) {
        if (nr !== pj.opdracht) return;
        var uitleg = $("gl-v2-pl-pj-aanpas-uitleg");
        fetch(cfg.projectSjabloonAanpassenUrl + (cfg.projectSjabloonAanpassenUrl.indexOf("?") < 0 ? "?" : "&") + "id=" + encodeURIComponent(id), { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error(); return r.json(); })
            .then(function (s) {
                if (nr !== pj.opdracht) return;
                if (!s.klaar) {
                    uitleg.textContent = "De AI werkt aan de taken… " + Math.round((Date.now() - begin) / 1000) + " s";
                    pj.pollTimer = window.setTimeout(function () { pjVraagStand(id, nr, begin); }, 3000); return;
                }
                pj.loopt = false;
                if (!s.voorstel || !s.voorstel.ok) { $("gl-v2-pl-pj-aanpas").hidden = false; $("gl-v2-pl-pj-aanpas").disabled = false; uitleg.textContent = (s.voorstel && s.voorstel.fout) || "De AI kon geen voorstel maken."; pjStappen(); return; }
                pj.voorstel = s.voorstel; pj.aanpassingen = s.voorstel.aanpassingen;
                uitleg.textContent = "Kijk de wijzigingen na. Wat aangevinkt is, komt in de planning als je op Toepassen klikt.";
                $("gl-v2-pl-pj-aanpas-res").hidden = false; pjWijzigingenToon(); pjDoorrekenen(); pjPlanVoorbeeld();
            })
            .catch(function () { if (nr !== pj.opdracht) return; pj.pollTimer = window.setTimeout(function () { pjVraagStand(id, nr, begin); }, 5000); });
    }
    $("gl-v2-pl-pj-aanpas").addEventListener("click", function () { pjStartAanpassen(); });
    $("gl-v2-pl-pj-opnieuw").addEventListener("click", function () {
        var antwoord = $("gl-v2-pl-pj-antwoord").value.trim();
        if (!antwoord) { $("gl-v2-pl-pj-antwoord").focus(); return; }
        pjStartAanpassen(antwoord);
    });
    $("gl-v2-pl-pj-antwoord").addEventListener("keydown", function (e) { if (e.key === "Enter") { e.preventDefault(); $("gl-v2-pl-pj-opnieuw").click(); } });
    $("gl-v2-pl-pj-wijzigingen").addEventListener("change", function (e) {
        var soort = e.target.getAttribute("data-wz"); if (!soort || !pj.aanpassingen) return;
        pj.aanpassingen[soort][parseInt(e.target.getAttribute("data-i"), 10)].aan = e.target.checked;
        pjDoorrekenen(); pjPlanVoorbeeld();
    });
    $("gl-v2-pl-pj-opp").addEventListener("change", function (e) {
        var i = e.target.getAttribute("data-opp"); if (i == null) return;
        pj.opp[parseInt(i, 10)] = Math.max(1, parseInt(e.target.value, 10) || 1);
        pjOppVul(); pjDoorrekenen(); pjPlanVoorbeeld();
    });
    $("gl-v2-pl-pj-aanpas-weg").addEventListener("click", function () { pjAanpasWis(); pjAanpasToon(); pjPlanVoorbeeld(); $("gl-v2-pl-pj-aanpas").hidden = false; $("gl-v2-pl-pj-aanpas-uitleg").textContent = "De wijzigingen van de AI zijn gewist."; });
    // Zelf indelen: per woning het nummer van de planning; hetzelfde nummer = dezelfde planning
    function pjVrij() { return (state.eenheden || []).filter(function (e) { return e.planningId == null; }); }
    function pjGroepen() {
        var perNr = {};
        pjVrij().forEach(function (e) { var n = pj.nrs[e.id]; if (n >= 1) (perNr[n] = perNr[n] || []).push(e.id); });
        return Object.keys(perNr).map(Number).sort(function (a, b) { return a - b; }).map(function (n) { return perNr[n]; });
    }
    function pjIndeelVul() {
        var n = Math.max(1, parseInt($("gl-v2-pl-pj-groep").value, 10) || 1);
        pj.nrs = {}; pjVrij().forEach(function (e, i) { pj.nrs[e.id] = Math.floor(i / n) + 1; });
    }
    function pjIndeelToon() {
        var aan = !!pj.indeel;
        $("gl-v2-pl-pj-indeel").hidden = !aan;
        $("gl-v2-pl-pj-indeel-knop").lastChild.textContent = aan ? "Terug naar vast aantal per planning" : "Woningen zelf indelen";
        if (!aan) return;
        $("gl-v2-pl-pj-indeel-lijst").innerHTML = pjVrij().map(function (e) {
            return "<label class=\"gl-v2-field\"><span class=\"gl-v2-field-label\">" + esc(e.naam) + "</span><span class=\"gl-v2-field-box\"><input type=\"number\" class=\"gl-v2-field-input\" min=\"1\" max=\"500\" step=\"1\" data-pj-nr=\"" + e.id + "\" value=\"" + (pj.nrs[e.id] || "") + "\" aria-label=\"Planning voor " + esc(e.naam) + "\" /></span></label>";
        }).join("");
    }
    // De knoppen (gl-v2-segmented) volgen de verborgen velden
    function pjSegmenten() {
        var kelder = $("gl-v2-pl-pj-kelder").checked, dak = $("gl-v2-pl-pj-dak").value || "", een = $("gl-v2-pl-pj-een").checked;
        $("gl-v2-pl-pj-kelder-seg").querySelectorAll("button").forEach(function (b) { b.classList.toggle("is-active", (b.getAttribute("data-v") === "ja") === kelder); });
        $("gl-v2-pl-pj-dak-seg").querySelectorAll("button").forEach(function (b) { b.classList.toggle("is-active", b.getAttribute("data-v") === dak); });
        $("gl-v2-pl-pj-een-seg").querySelectorAll("button").forEach(function (b) { b.classList.toggle("is-active", (b.getAttribute("data-v") === "een") === een); });
        $("gl-v2-pl-pj-hoofd-rij").hidden = !een;
        $("gl-v2-pl-pj-groep-rij").hidden = een;
        $("gl-v2-pl-pj-indeel-rij").hidden = een || pjVrij().length < 2;
        var gebouw = !!(pj.gekozen && pj.gekozen.isGebouw);
        $("gl-v2-pl-pj-indeel-rij").hidden = een || gebouw || pjVrij().length < 2;
        $("gl-v2-pl-pj-groep-rij").hidden = een || gebouw || pj.indeel;
        var vrij = (state.eenheden || []).filter(function (e) { return e.planningId == null; }).length;
        $("gl-v2-pl-pj-elk").textContent = "Per eenheid" + (vrij ? " (" + vrij + ")" : "");
        // De hoofdplanning kan enkel als ze leeg is (of eerst verwijderd wordt)
        var hoofd = (state.planningen || []).filter(function (p) { return p.isHoofd; })[0], bezet = !!(hoofd && hoofd.aantalTaken) && !$("gl-v2-pl-pj-vervang").checked;
        $("gl-v2-pl-pj-hoofd").disabled = bezet; $("gl-v2-pl-pj-hoofd-rij").classList.toggle("is-uit", bezet);
        $("gl-v2-pl-pj-hoofd-uitleg").textContent = bezet ? "Kan niet: de hoofdplanning heeft al fases en taken. De planning komt in een aparte planning naast de hoofdplanning." : "Uit = een aparte planning naast de hoofdplanning.";
        $("gl-v2-pl-pj-een-help").textContent = gebouw
            ? "Bij een appartementsgebouw is één planning de standaard: de werf loopt per bouwlaag, niet per appartement. “Per eenheid” maakt " + (vrij ? vrij + " planningen" : "een planning per eenheid") + "."
            : "Bij woningen krijgt elke woning een planning, of je zet er meerdere in één planning (hieronder). “Eén planning” zet alles samen in één planning.";
    }
    function pjHoofdRij() { pjSegmenten(); }
    // Wat de AI invulde is blauw met een AI-label tot jij het zelf wijzigt
    function pjAiMarks() {
        var kaart = { verd: "gl-v2-pl-pj-q-verd", kelder: "gl-v2-pl-pj-q-kelder", dak: "gl-v2-pl-pj-q-dak", lagen: "gl-v2-pl-pj-q-lagen", een: "gl-v2-pl-pj-q-een" };
        PJ_VELDEN.forEach(function (v) {
            var el = $(kaart[v]), aan = !!pj.ai[v]; if (!el) return;
            el.classList.toggle("is-ai", aan);
            var lbl = el.querySelector(".gl-v2-pl-pj-aib"); if (lbl) lbl.hidden = !aan;
        });
        $("gl-v2-pl-pj-lijst").classList.toggle("is-ai", !!pj.ai.sjabloon);
        $("gl-v2-pl-pj-ta-box").classList.toggle("is-ai", false);
    }
    function pjAiUit(veld) { if (pj.ai[veld]) { pj.ai[veld] = false; pjAiMarks(); } }
    function pjFout(tekst) { var el = $("gl-v2-pl-pj-fout"); el.textContent = tekst || ""; el.hidden = !tekst; }
    function nl2(n) { return String(Math.round(n * 100) / 100).replace(".", ","); }
    // "Wat er gebeurt": een kaart per onderdeel (planning, traject, schijven), wat ongemoeid blijft en een samenvatting onderaan
    function pjToon(res) {
        var ok = $("gl-v2-pl-pj-ok");
        if (res.fout) { pjFout(res.fout); ok.disabled = true; return; }
        pjFout(""); pj.res = res; pjKaarten();
    }
    function pjKaart(icoon, titel, chip, soort, inhoud) {
        return "<div class=\"gl-v2-pl-pj-kaart\"><div class=\"gl-v2-pl-pj-kk\"><i class=\"ph " + icoon + "\" aria-hidden=\"true\"></i><b>" + titel + "</b>" + (chip ? "<span class=\"gl-v2-pl-pj-nieuw " + (soort || "") + "\">" + chip + "</span>" : "") + "</div>" + inhoud + "</div>";
    }
    // Duur van de planning tegenover de termijn, uit de doorrekening (enkel bij een gebouw met één planning)
    function pjDuurBlok() {
        var b = pjAanpasKan() ? pj.berekening : null; if (!b) return "";
        var max = b.maxWerkdagen, w = b.werkdagen, over = max ? w - max : 0, schaal = Math.max(w, max || 0, 1);
        return "<p class=\"gl-v2-pl-pjs-duur\"><strong>" + w + "</strong> werkdagen <small>sjabloon zonder wijzigingen: " + b.werkdagenSjabloon + "</small></p>" +
            (max ? "<div class=\"gl-v2-pl-pjs-balk\" aria-hidden=\"true\"><i style=\"width:" + (Math.min(w, max) / schaal * 100) + "%\"></i>" + (over > 0 ? "<i class=\"is-over\" style=\"width:" + (over / schaal * 100) + "%\"></i>" : "") + "</div><p class=\"gl-v2-pl-pjs-termijn\"><span>termijn " + max + " werkdagen</span><b class=\"" + (over > 0 ? "is-late" : "") + "\">" + (over > 0 ? over + " werkdagen te lang" : -over + " werkdagen marge") + "</b></p>" : "") +
            ((b.geweigerd || []).length ? "<p class=\"gl-v2-pl-pjs-termijn\"><b class=\"is-late\">Niet toegepast: " + b.geweigerd.map(esc).join(" ") + "</b></p>" : "");
    }
    // De opsomming van tientallen eenheden voegt niets toe: het aantal volstaat
    function kortePlanning(t) { return String(t).replace(/\s*\([^()]*\ben \d+ andere\)/, ""); }
    function pjKaarten() {
        var res = pj.res, host = $("gl-v2-pl-pj-voorbeeld"), fs = $("gl-v2-pl-pj-fs"), ok = $("gl-v2-pl-pj-ok");
        if (!res || !pj.gekozen) { host.innerHTML = "<p class=\"gl-v2-pl-pj-leeg\">Kies een projectsjabloon om te zien wat er gebeurt.</p>"; fs.textContent = ""; $("gl-v2-pl-pjs-kort").textContent = "Kies een projectsjabloon"; pjStappen(); return; }
        var stappen = res.stappen || [], opm = res.opmerkingen || [], schijven = res.schijven || [];
        var planning = stappen.filter(function (s) { return /^Planning /.test(s); })[0], traject = stappen.filter(function (s) { return /^Traject /.test(s); })[0];
        var schijfStap = stappen.filter(function (s) { return /^Schijven: /.test(s); })[0];
        var koppel = stappen.filter(function (s) { return /nu aan een taak of fase/.test(s); })[0];
        var rest = stappen.filter(function (s) { return s !== planning && s !== traject && s !== schijfStap && !/hangen? nu aan/.test(s) && !/hangt nu aan/.test(s); });
        var blijft = [], waarschuw = [];
        opm.forEach(function (o) { (/blijft|blijven|bestaat al|al een|al schijven|ongewijzigd|ongemoeid|geen eenheden|geen betalingsgroep/i.test(o) ? blijft : waarschuw).push(o); });
        function neem(re) { var uit = blijft.filter(function (o) { return re.test(o); }); blijft = blijft.filter(function (o) { return !re.test(o); }); return uit; }
        var trajectBlijft = traject ? [] : neem(/traject/i), schijfBlijft = schijfStap ? [] : neem(/schijf|schijven|betalingsgroep/i);
        var kaarten = "";
        if (planning) {
            var m = planning.match(/^Planning “(.*?)”(?: toegepast)?: (.*?)\.?$/);
            kaarten += pjKaart("ph-calendar-check", "Planning", "nieuw", "", "<p>" + (m ? "<b>" + esc(m[1]) + "</b> · " + esc(kortePlanning(m[2])) : esc(kortePlanning(planning))) + "</p>" + pjDuurBlok());
        }
        if (traject) { var mt = traject.match(/^Traject “(.*?)”/); kaarten += pjKaart("ph-git-branch", "Traject", "nieuw", "", "<p>" + (mt ? "“" + esc(mt[1]) + "”" : esc(traject)) + "</p>"); }
        else if (trajectBlijft.length) kaarten += pjKaart("ph-git-branch", "Traject", "blijft", "is-blijft", "<p>" + trajectBlijft.map(esc).join(" ") + "</p>");
        var lijst = schijven.length ? "<ol class=\"gl-v2-pl-pj-sl\">" + schijven.map(function (s) {
            var laag = waarschuw.some(function (w) { return w.indexOf(s.naam) >= 0 && /minimum|onder/i.test(w); });
            return "<li" + (laag ? " class=\"is-laag\"" : "") + "><span>" + esc(s.naam) + "</span><b>" + nl2(s.percentage) + " %</b></li>";
        }).join("") + "</ol>" : "";
        if (schijfStap) {
            var groepen = (schijfStap.match(/ in (.*?)\.?$/) || [])[1] || "";
            kaarten += pjKaart("ph-currency-circle-dollar", "Schijven", "nieuw · " + schijven.length, "", (groepen ? "<p>in " + esc(groepen) + "</p>" : "") + lijst + (koppel ? "<p class=\"gl-v2-pl-pj-sub2\">" + esc(koppel) + "</p>" : ""));
        } else if (schijfBlijft.length || schijven.length) {
            kaarten += pjKaart("ph-currency-circle-dollar", "Schijven", "niet toegepast", "is-niet", (schijfBlijft.length ? "<p>" + schijfBlijft.map(esc).join(" ") + "</p>" : "") + (lijst ? "<details class=\"gl-v2-pl-pjs-zou\"><summary>Wat het sjabloon zou zetten · " + schijven.length + "</summary>" + lijst + "</details>" : ""));
        }
        rest.forEach(function (s) { kaarten += "<div class=\"gl-v2-pl-pj-kaart\"><p>" + esc(s) + "</p></div>"; });
        if (waarschuw.length) kaarten += "<div class=\"gl-v2-notice gl-v2-notice-compact is-warning\"><i class=\"ph ph-warning\" aria-hidden=\"true\"></i><span>" + waarschuw.map(esc).join("<br>") + "</span></div>";
        if (blijft.length) kaarten += "<div class=\"gl-v2-pl-pj-keep\"><i class=\"ph ph-info\" aria-hidden=\"true\"></i><span>" + blijft.map(esc).join(" ") + "</span></div>";
        kaarten += "<div class=\"gl-v2-pl-pj-keep\"><i class=\"ph ph-lock-simple\" aria-hidden=\"true\"></i><span>" + ($("gl-v2-pl-pj-vervang").checked ? "De bestaande planning wordt eerst verwijderd. Traject en schijven blijven staan." : "Wat al bestaat blijft ongemoeid, tenzij je in stap 6 de bestaande planning verwijdert.") + "</span></div>";
        host.innerHTML = kaarten;
        var b = pjAanpasKan() ? pj.berekening : null, delen = [];
        if (planning) delen.push("<b>1 planning</b>");
        if (traject) delen.push("<b>1 traject</b>");
        if (schijfStap) delen.push("<b>" + schijven.length + " schijven</b>");
        var extra = b ? " · " + (b.rijen || []).filter(function (r) { return r.nieuw != null; }).length + " taken · " + b.werkdagen + " werkdagen" : "";
        fs.innerHTML = delen.length ? "Maakt " + (delen.length > 1 ? delen.slice(0, -1).join(", ") + " en " + delen[delen.length - 1] : delen[0]) + extra : "";
        var kort = delen.slice(); if (b) { kort.push(b.werkdagen + " werkdagen"); if (b.maxWerkdagen && b.werkdagen > b.maxWerkdagen) kort.push("<span class=\"is-late\">" + (b.werkdagen - b.maxWerkdagen) + " te lang</span>"); }
        if (!schijfStap && schijven.length) kort.push("schijven niet toegepast");
        $("gl-v2-pl-pjs-kort").innerHTML = kort.join(" · ") || "Er valt niets toe te passen";
        ok.disabled = !stappen.length || pj.bezig;
        pjStappen();
    }
    // ── Stappenbalk: wat al gekozen is; klik = naar die stap. Op een smal scherm is het de navigatie (één stap tegelijk). ──
    var PJ_STAPNAAM = ["Beschrijving", "Sjabloon", "Gebouw", "Planning", "Aanpassen", "Bestaand"];
    function pjSecties() { return Array.prototype.filter.call(document.querySelectorAll("#gl-v2-pl-pjs-links .gl-v2-pl-pjs-sec"), function (s) { return !s.hidden && !s.closest("[hidden]:not(#gl-v2-pl-pj)"); }); }
    function pjStappen() {
        if (!pjSchermAan) return;
        var host = $("gl-v2-pl-pj-stappen"), huidig = +$("gl-v2-pl-pj").getAttribute("data-stap") || 1, g = pj.gekozen, secties = pjSecties().map(function (s) { return +s.getAttribute("data-stap"); });
        var waarde = {
            1: pj.gelezen ? "AI-voorstel" : $("gl-v2-pl-pj-beschrijving").value.trim() ? "ingevuld" : "optioneel",
            2: g ? g.naam : "",
            3: g ? pjAantal() + (pjAantal() === 1 ? " bouwlaag" : " bouwlagen") + ($("gl-v2-pl-pj-kelder").checked ? " · kelder" : "") : "",
            4: g ? ($("gl-v2-pl-pj-een").checked ? "één voor het gebouw" : "per eenheid") : "",
            5: pj.loopt ? "AI bezig…" : g && pj.berekening && pjAanpasKan() ? pj.berekening.werkdagen + " werkdagen" : "",
            6: g ? ($("gl-v2-pl-pj-vervang").checked ? "verwijderen" : "blijft") : ""
        };
        host.innerHTML = [1, 2, 3, 4, 5, 6].map(function (n) {
            var er = secties.indexOf(n) >= 0, klaar = n !== huidig && er && (n === 1 ? !!pj.gelezen : !!g && (n < 5 || (n === 5 && !!pj.aanpassingen)));
            return "<button type=\"button\" data-naar=\"" + n + "\"" + (er ? "" : " disabled") + " class=\"" + (klaar ? "is-klaar" : "") + "\"" + (n === huidig ? " aria-current=\"step\"" : "") + "><span>" + (klaar ? "<i class=\"ph ph-check\" aria-hidden=\"true\"></i>" : n) + "</span><b>" + PJ_STAPNAAM[n - 1] + "</b>" + (waarde[n] ? "<small>" + esc(waarde[n]) + "</small>" : "") + "</button>";
        }).join("");
        var i = secties.indexOf(huidig);
        $("gl-v2-pl-pjs-vorige").disabled = i <= 0;
        $("gl-v2-pl-pj").classList.toggle("is-laatste", i === secties.length - 1 && !!g);
        $("gl-v2-pl-pjs-volgende").disabled = i < 0 || i >= secties.length - 1;
    }
    function pjSmal() { return window.matchMedia && window.matchMedia("(max-width: 991.98px)").matches; }
    function pjNaar(n, scroll) {
        $("gl-v2-pl-pj").setAttribute("data-stap", n); pjStappen();
        var sec = document.querySelector("#gl-v2-pl-pjs-links [data-stap=\"" + n + "\"]"), vak = $("gl-v2-pl-pjs-links");
        if (!scroll || !sec) return;
        if (pjSmal()) vak.scrollTop = 0;
        else vak.scrollTo({ top: vak.scrollTop + sec.getBoundingClientRect().top - vak.getBoundingClientRect().top - 12, behavior: "smooth" });
    }
    if (pjSchermAan) {
        $("gl-v2-pl-pj-stappen").addEventListener("click", function (e) { var b = e.target.closest("[data-naar]"); if (b) pjNaar(+b.getAttribute("data-naar"), true); });
        ["gl-v2-pl-pjs-vorige", "gl-v2-pl-pjs-volgende"].forEach(function (id, richting) {
            $(id).addEventListener("click", function () { var l = pjSecties().map(function (s) { return +s.getAttribute("data-stap"); }), i = l.indexOf(+$("gl-v2-pl-pj").getAttribute("data-stap")), n = l[i + (richting ? 1 : -1)]; if (n) pjNaar(n, true); });
        });
        // de stappenbalk volgt het scrollen: actief is de laatste stap waarvan de kop boven het midden staat
        $("gl-v2-pl-pjs-links").addEventListener("scroll", function () {
            if (pjSmal()) return;
            var vak = $("gl-v2-pl-pjs-links"), grens = vak.getBoundingClientRect().top + vak.clientHeight * .4, nu = 1;
            pjSecties().forEach(function (s) { if (s.getBoundingClientRect().top <= grens) nu = +s.getAttribute("data-stap"); });
            if (vak.scrollTop + vak.clientHeight >= vak.scrollHeight - 4) { var l = pjSecties(); if (l.length) nu = +l[l.length - 1].getAttribute("data-stap"); }
            if (nu !== +$("gl-v2-pl-pj").getAttribute("data-stap")) { $("gl-v2-pl-pj").setAttribute("data-stap", nu); pjStappen(); }
        }, { passive: true });
        // wie in een stap werkt, staat in die stap
        $("gl-v2-pl-pjs-links").addEventListener("focusin", function (e) { var s = e.target.closest(".gl-v2-pl-pjs-sec"); if (s && !pjSmal()) { $("gl-v2-pl-pj").setAttribute("data-stap", s.getAttribute("data-stap")); pjStappen(); } });
        var rechtsOpen = function (aan) { $("gl-v2-pl-pj").classList.toggle("toon-rechts", aan); $("gl-v2-pl-pjs-details").setAttribute("aria-expanded", String(aan)); };
        $("gl-v2-pl-pjs-details").addEventListener("click", function () { rechtsOpen(!$("gl-v2-pl-pj").classList.contains("toon-rechts")); });
        $("gl-v2-pl-pjs-dicht").addEventListener("click", function () { rechtsOpen(false); });
        document.addEventListener("keydown", function (e) { if (e.key === "Escape") rechtsOpen(false); });
    }
    function pjVoorbeeld() {
        if (!pj.gekozen) return;
        var nr = ++pj.aanvraag;
        postJson(cfg.projectSjabloonVoorbeeldUrl, { sjabloonId: pj.gekozen.id, antwoorden: pjAntwoorden() })
            .then(function (res) { if (nr === pj.aanvraag) pjToon(res); })
            .catch(function (e) { if (nr === pj.aanvraag) pjFout(e.message || "Het voorbeeld kon niet geladen worden."); });
    }
    function pjPlanVoorbeeld() { pjControleWis(); pjAanpasToon(); window.clearTimeout(pj.timer); pj.timer = window.setTimeout(function () { pjVoorbeeld(); pjDoorrekenen(); }, 300); pjStappen(); }
    // Wat de AI aannam, vroeg en doorrekende: enkel tonen na een voorstel. De doorrekening vervalt zodra jij iets wijzigt.
    function pjControleWis() { var c = $("gl-v2-pl-pj-ai-controle"); if (c) c.textContent = ""; }
    function pjAiDetails(res) {
        var vul = function (id, lijst) { var ul = $(id); ul.innerHTML = ""; (lijst || []).forEach(function (x) { var li = document.createElement("li"); li.textContent = x; ul.appendChild(li); }); };
        vul("gl-v2-pl-pj-ai-aannames", res.aannames); vul("gl-v2-pl-pj-ai-vragen", res.vragen);
        $("gl-v2-pl-pj-ai-vragen-kop").hidden = !(res.vragen && res.vragen.length);
        $("gl-v2-pl-pj-ai-controle").textContent = res.controle || "";
        $("gl-v2-pl-pj-ai-details").hidden = !((res.aannames && res.aannames.length) || (res.vragen && res.vragen.length) || res.controle);
    }
    function pjZetAntwoorden(a) {
        $("gl-v2-pl-pj-verd").value = a.verdiepingen || 1; $("gl-v2-pl-pj-kelder").checked = !!a.kelder; $("gl-v2-pl-pj-dak").value = a.dak || "";
        $("gl-v2-pl-pj-een").checked = !!a.eenPlanningVoorAlles; pj.terrassen = (a.terrassen || []).slice(); pjLagen(); pjSegmenten();
        if (a.gevelafwerkingen && pj.gekozen && pj.gekozen.heeftGevel) { pj.gevels = a.gevelafwerkingen.slice(); pjGevelToon(); }
    }
    function pjKaartRadio(id) { document.querySelectorAll("input[name=\"gl-v2-pl-pj-keuze\"]").forEach(function (r) { r.checked = parseInt(r.value, 10) === id; }); }
    function pjKies(k) {
        pj.gekozen = k; pj.ai = {};
        // Een sjabloon voor een gebouw (blokken per bouwlaag) start met één planning voor het gebouw; woningen krijgen er elk een
        pjZetAntwoorden({ verdiepingen: k.verdiepingen, kelder: k.kelder, dak: k.dak, terrassen: [], eenPlanningVoorAlles: !!k.isGebouw });
        pjAanpasWis();
        $("gl-v2-pl-pj-hoofd").checked = true; $("gl-v2-pl-pj-groep").value = ""; pj.indeel = false; pj.nrs = {}; pjIndeelToon(); pjSegmenten();
        $("gl-v2-pl-pj-vervang").checked = false; $("gl-v2-pl-pj-q-vervang").hidden = !canDelete;
        pj.gevels = k.heeftGevel ? ["steen"] : []; $("gl-v2-pl-pj-q-gevel").hidden = !k.heeftGevel; pjGevelToon();   // de stenen gevel is de gewone keuze; alles is optioneel
        // Startmoment van de woningen: enkel bij een sjabloon met de planning van het project zelf; standaard wat het sjabloon zegt
        $("gl-v2-pl-pj-q-startna").hidden = !k.woningenStartNa;
        var startItems = [
            { value: "GEEN", text: "Meteen, op de aanvangsdatum van de bouwwerken" }, { value: "WEGENIS_FUNDERING", text: "Na de wegenfundering" },
            { value: "WEGENIS_NUTSVOORZIENINGEN", text: "Na de nutsvoorzieningen" }, { value: "WEGENIS_VERHARDING", text: "Na de wegverharding" },
            { value: "WEGENIS_VOORLOPIGE_OPLEVERING", text: "Na de voorlopige oplevering van de wegenis" }
        ];
        var startWaarde = k.woningenStartNa || "GEEN";
        if (!startItems.some(function (o) { return o.value === startWaarde; })) startItems.push({ value: startWaarde, text: "Na " + startWaarde });
        setSelect("gl-v2-pl-pj-startna", startItems, startWaarde);
        $("gl-v2-pl-pj-ainote").hidden = true; pjAiMarks();
        $("gl-v2-pl-pj-rest").hidden = false;
        pj.res = null; $("gl-v2-pl-pj-voorbeeld").innerHTML = "<p class=\"gl-v2-pl-pj-leeg\">Even rekenen …</p>";
        pjAanpasToon(); pjVoorbeeld(); pjStappen();
    }
    function openPj() {
        if (!canWriteBasis) return;
        if (!pjSchermAan) { window.location.href = cfg.pjSchermUrl; return; }
        $("gl-v2-pl-pj").hidden = false;
        pj.gekozen = null; pj.ai = {}; pj.vorige = null; pj.res = null; pjFout("");
        pj.gelezen = null; pjAanpasWis(); $("gl-v2-pl-pj-q-aanpas").hidden = true;
        $("gl-v2-pl-pj-rest").hidden = true; $("gl-v2-pl-pj-ok").disabled = true; $("gl-v2-pl-pj-beschrijving").value = "";
        $("gl-v2-pl-pj-ai-details").hidden = true; $("gl-v2-pl-pj-ainote").hidden = true;
        $("gl-v2-pl-pj-ai-uitleg").textContent = "Geen namen, adressen, telefoonnummers of bedragen: die gaan niet naar de AI.";
        pjAiMarks(); pjKaarten();
        var lijst = $("gl-v2-pl-pj-lijst"); lijst.innerHTML = "<span class=\"gl-v2-field-help\">Laden…</span>";
        $("gl-v2-pl-pj-info").textContent = "";
        fetch(cfg.projectSjablonenUrl, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error(); return r.json(); })
            .then(function (l) {
                pj.keuzes = l || [];
                if (!pj.keuzes.length) { lijst.innerHTML = ""; $("gl-v2-pl-pj-info").textContent = "Er zijn nog geen projectsjablonen. Iemand met het recht Planningssjablonen maakt ze aan onder Instellingen › Projectsjablonen."; return; }
                lijst.innerHTML = pj.keuzes.map(function (k) {
                    return "<label class=\"gl-v2-radio-card\"><input type=\"radio\" name=\"gl-v2-pl-pj-keuze\" value=\"" + k.id + "\" /><span><b>" + esc(k.naam) + "</b><small>" + esc(k.kern || k.beschrijving || "") + "</small></span></label>";
                }).join("");
                if (pj.keuzes.length === 1) { var r = lijst.querySelector("input"); r.checked = true; pjKies(pj.keuzes[0]); }
                pjBewaardeKeuze(lijst);
            })
            .catch(function () { lijst.innerHTML = ""; $("gl-v2-pl-pj-info").textContent = "De projectsjablonen konden niet geladen worden. Probeer het zo opnieuw."; });
    }
    // Het sjabloon en de antwoorden die op het project bewaard zijn (bij het aanmaken of de vorige keer toepassen), vooraf ingevuld
    function pjBewaardeKeuze(lijst) {
        if (!cfg.projectKeuzeUrl) return;
        fetch(cfg.projectKeuzeUrl, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { return r.ok ? r.json() : null; })
            .then(function (bk) {
                if (!bk || !bk.sjabloonId) return;
                var k = pj.keuzes.filter(function (x) { return x.id === bk.sjabloonId; })[0];
                if (!k) return;
                var radio = lijst.querySelector("input[value=\"" + k.id + "\"]"); if (radio) radio.checked = true;
                pjKies(k);
                var a = bk.antwoorden || {};
                pjZetAntwoorden({ verdiepingen: a.verdiepingen || k.verdiepingen, kelder: !!a.kelder, dak: a.dak || "", terrassen: a.terrassen || [], eenPlanningVoorAlles: a.eenPlanningVoorAlles != null ? !!a.eenPlanningVoorAlles : !!k.isGebouw });
                pj.gevels = k.heeftGevel ? (a.gevelafwerkingen || []).slice() : [];
                pjGevelToon(); pjPlanVoorbeeld();
            })
            .catch(function () { /* geen bewaarde keuze: niets te doen */ });
    }
    $("gl-v2-pl-pj").addEventListener("change", function (e) {
        if (e.target.name === "gl-v2-pl-pj-keuze") { var id = parseInt(e.target.value, 10); var k = pj.keuzes.filter(function (x) { return x.id === id; })[0]; if (k) pjKies(k); return; }
        if (e.target.id === "gl-v2-pl-pj-hoofd" || e.target.id === "gl-v2-pl-pj-vervang") pjPlanVoorbeeld();
        if (e.target.id === "gl-v2-pl-pj-startna" || e.target.id === "gl-v2-pl-pj-groep") pjPlanVoorbeeld();
        if (e.target.hasAttribute && e.target.hasAttribute("data-pj-nr")) { pj.nrs[e.target.getAttribute("data-pj-nr")] = Math.max(0, parseInt(e.target.value, 10) || 0); pjPlanVoorbeeld(); }
    });
    // Gevelafwerkingen: meerdere tegelijk (steen, pleister, hout, aluminium), allemaal optioneel
    function pjGevelToon() {
        $("gl-v2-pl-pj-gevel-seg").querySelectorAll("button").forEach(function (b) { var aan = pj.gevels.indexOf(b.getAttribute("data-v")) >= 0; b.classList.toggle("is-active", aan); b.setAttribute("aria-pressed", aan ? "true" : "false"); });
    }
    $("gl-v2-pl-pj-gevel-seg").addEventListener("click", function (e) {
        var b = e.target.closest("button[data-v]"); if (!b) return;
        var v = b.getAttribute("data-v"), i = pj.gevels.indexOf(v);
        if (i >= 0) pj.gevels.splice(i, 1); else pj.gevels.push(v);
        pjGevelToon(); pjPlanVoorbeeld();
    });
    $("gl-v2-pl-pj-indeel-knop").addEventListener("click", function () {
        pj.indeel = !pj.indeel;
        if (pj.indeel) pjIndeelVul();
        pjIndeelToon(); pjSegmenten(); pjPlanVoorbeeld();
    });
    // Antwoorden: de knoppen zetten de verborgen velden, wissen het AI-label van die vraag en rekenen opnieuw
    function pjWijzig(veld, zet) { zet(); pjAiUit(veld); pjSegmenten(); pjPlanVoorbeeld(); }
    $("gl-v2-pl-pj-min").addEventListener("click", function () { pjWijzig("verd", function () { $("gl-v2-pl-pj-verd").value = Math.max(1, pjAantal() - 1); pjLagen(); }); });
    $("gl-v2-pl-pj-plus").addEventListener("click", function () { pjWijzig("verd", function () { $("gl-v2-pl-pj-verd").value = Math.min(20, pjAantal() + 1); pjLagen(); }); });
    $("gl-v2-pl-pj-kelder-seg").addEventListener("click", function (e) { var b = e.target.closest("button[data-v]"); if (!b) return; pjWijzig("kelder", function () { $("gl-v2-pl-pj-kelder").checked = b.getAttribute("data-v") === "ja"; }); });
    $("gl-v2-pl-pj-dak-seg").addEventListener("click", function (e) { var b = e.target.closest("button[data-v]"); if (!b) return; pjWijzig("dak", function () { $("gl-v2-pl-pj-dak").value = b.getAttribute("data-v"); }); });
    $("gl-v2-pl-pj-een-seg").addEventListener("click", function (e) { var b = e.target.closest("button[data-v]"); if (!b) return; pjWijzig("een", function () { $("gl-v2-pl-pj-een").checked = b.getAttribute("data-v") === "een"; }); });
    $("gl-v2-pl-pj-lagen").addEventListener("click", function (e) {
        var b = e.target.closest("button[data-laag]"); if (!b) return;
        pjWijzig("lagen", function () { wisselLaag(pj.terrassen, parseInt(b.getAttribute("data-laag"), 10)); pjLagen(); });
    });
    // Leest bouwlagen, kelder, dak, terrassen en gevel uit de beschrijving en zet ze in het venster. Geeft true als het gelukt is.
    function pjLeesBeschrijving(uitleg) {
        var tekst = $("gl-v2-pl-pj-beschrijving").value.trim();
        if (!tekst) { uitleg.textContent = "Beschrijf eerst het gebouw."; return Promise.resolve(false); }
        var knop = $("gl-v2-pl-pj-ai"); knop.disabled = true; uitleg.textContent = "De AI leest je beschrijving…";
        return postJson(cfg.projectSjabloonAiUrl, { beschrijving: tekst }).then(function (res) {
            knop.disabled = false;
            if (!res.ok) { uitleg.textContent = res.fout || "De AI kon geen voorstel doen."; return false; }
            var a = res.antwoorden;
            // Voor "Ongedaan maken": de toestand van vóór het voorstel
            var voor = { gekozen: pj.gekozen, antwoorden: pj.gekozen ? pjAntwoorden() : null, een: $("gl-v2-pl-pj-een").checked };
            var vorigSjabloon = pj.gekozen ? pj.gekozen.id : null;
            // Eerst het sjabloon dat de AI koos (dat zet de standaardwaarden), daarna de antwoorden uit de beschrijving.
            if (res.sjabloonId) {
                var gekozen = pj.keuzes.filter(function (x) { return x.id === res.sjabloonId; })[0];
                // Hetzelfde sjabloon niet opnieuw kiezen: dat zou eigen instellingen (oppervlaktes, indeling) wissen.
                if (gekozen && gekozen.id !== vorigSjabloon) { pjKaartRadio(gekozen.id); pjKies(gekozen); }
            } else if (!pj.gekozen) {
                pjAiDetails(res);
                uitleg.textContent = (res.sjabloonReden || "Geen projectsjabloon past.") + " Kies zelf een sjabloon.";
                return false;
            }
            var basis = pjAntwoorden();
            pjZetAntwoorden({ verdiepingen: a.verdiepingen, kelder: a.kelder, dak: a.dak, terrassen: a.terrassen, eenPlanningVoorAlles: a.eenPlanningVoorAlles, gevelafwerkingen: (a.gevelafwerkingen || []).length ? a.gevelafwerkingen : null });
            pj.gelezen = tekst;
            // Wat de AI invulde (en wat afwijkt van de standaard van het sjabloon) wordt blauw
            pj.ai = { sjabloon: !!res.sjabloonId && res.sjabloonId !== vorigSjabloon, verd: a.verdiepingen !== basis.verdiepingen, kelder: !!a.kelder !== !!basis.kelder, dak: (a.dak || "") !== (basis.dak || ""), lagen: (a.terrassen || []).length > 0, een: !!a.eenPlanningVoorAlles };
            pj.vorige = voor;
            var aantal = PJ_VELDEN.filter(function (v) { return pj.ai[v]; }).length + (pj.ai.sjabloon ? 1 : 0);
            var gekozenNaam = res.sjabloonId && pj.gekozen ? pj.gekozen.naam : null;
            $("gl-v2-pl-pj-ainote-tekst").innerHTML = "<b>Voorstel van de AI</b> — " + (gekozenNaam ? "sjabloon “" + esc(gekozenNaam) + "”" + (res.sjabloonReden ? " (" + esc(res.sjabloonReden) + ")" : "") + " en " : "") + aantal + (aantal === 1 ? " antwoord" : " antwoorden") + " ingevuld (blauw gemarkeerd). Kijk ze na; je kan alles nog wijzigen." + (res.toelichting ? " " + esc(res.toelichting) : "");
            $("gl-v2-pl-pj-ainote").hidden = false; uitleg.textContent = "";
            pjAiMarks(); pjAiDetails(res); pjAanpasToon(); pjVoorbeeld();
            return true;
        }).catch(function (e) { knop.disabled = false; uitleg.textContent = e.message || "De AI kon niet bereikt worden."; return false; });
    }
    $("gl-v2-pl-pj-ai").addEventListener("click", function () {
        pjLeesBeschrijving($("gl-v2-pl-pj-ai-uitleg")).then(function (ok) {
            if (!ok) return;
            pjStappen();
            if (!pjAanpasKan()) return;
            $("gl-v2-pl-pj-ai-uitleg").textContent = "De keuzes staan ingevuld. De AI past nu de taken aan: zie stap 5.";
            pjStartAanpassen();
        });
    });
    $("gl-v2-pl-pj-ongedaan").addEventListener("click", function () {
        var v = pj.vorige; pj.ai = {}; $("gl-v2-pl-pj-ainote").hidden = true; $("gl-v2-pl-pj-ai-details").hidden = true; pj.vorige = null;
        if (v && v.gekozen) { pjKaartRadio(v.gekozen.id); pjKies(v.gekozen); if (v.antwoorden) { pjZetAntwoorden(v.antwoorden); pjVoorbeeld(); } }
        else { pj.gekozen = null; pj.res = null; pjKaartRadio(-1); $("gl-v2-pl-pj-rest").hidden = true; $("gl-v2-pl-pj-ok").disabled = true; pjKaarten(); }
        pj.gelezen = null; pjAiMarks(); pjStappen();
    });
    $("gl-v2-pl-pj").querySelector("form").addEventListener("submit", function (e) {
        e.preventDefault();
        if (!pj.gekozen || pj.bezig) return;
        var voerUit = function () {
        var knop = $("gl-v2-pl-pj-ok"), label = knop.innerHTML;
        function klaar() { pj.bezig = false; knop.innerHTML = label; knop.classList.remove("is-loading"); }
        pj.bezig = true; knop.disabled = true; knop.textContent = "Bezig …"; knop.classList.add("is-loading"); pjFout("");
        postJson(cfg.projectSjabloonToepassenUrl, { sjabloonId: pj.gekozen.id, antwoorden: pjAntwoorden() }).then(function (res) {
            klaar();
            if (res.fout) { pjFout(res.fout); knop.disabled = false; return; }
            try { window.sessionStorage.setItem("gl-v2-pl-pj-klaar", (res.stappen || []).join(" ") + ((res.opmerkingen || []).length ? " Let op: " + res.opmerkingen.join(" ") : "")); } catch (x) { /* zonder opslag enkel geen melding */ }
            window.location.href = cfg.planningUrl;
        }).catch(function (err) { klaar(); knop.disabled = false; pjFout(err.message || "Toepassen mislukt. Probeer het zo opnieuw."); });
        };
        if (canDelete && $("gl-v2-pl-pj-vervang").checked && window.GlV2Bevestig)
            window.GlV2Bevestig({ title: "Bestaande planning verwijderen?", desc: "Alle plannings van de woningen en de fases en taken van de hoofdplanning worden verwijderd, met alle voortgang. Daarna komt de nieuwe planning. Dit kan je niet ongedaan maken.", ok: "Verwijderen en toepassen", tone: "danger", icon: "ph-trash" }).then(function (ok) { if (ok) voerUit(); });
        else voerUit();
    });

    function sjabloonGekozen() {
        var id = parseInt($("gl-v2-pl-sj-kies").value, 10);
        return (state.sjablonen || []).filter(function (s) { return s.id === id; })[0] || null;
    }
    // ── Eenheden per betalingsgroep en verdieping, voor de keuzelijsten (59j, 69c, 69d, 69g) ──
    function verdiepingNaam(n) { if (n == null) return ""; if (n === 0) return "Gelijkvloers"; if (n < 0) return "Ondergronds"; var l = laagNaam(n + 1); return l; }
    function eenheidGroepen(lijst) {
        var uit = [], per = {};
        lijst.forEach(function (x) {
            var e = x.eenheid, top = e.groepNaam || (e.typeNaam ? mv(e.typeNaam, 2) : "eenheden"), sub = verdiepingNaam(e.verdieping) || e.typeNaam || "Overige", k = top + "|" + sub;
            if (!per[k]) { per[k] = { sleutel: k, top: top, sub: sub, niveau: e.verdieping == null ? 999 : e.verdieping, items: [] }; uit.push(per[k]); }
            per[k].items.push(x);
        });
        uit.sort(function (a, b) { return a.top.localeCompare(b.top, "nl") || a.niveau - b.niveau || a.sub.localeCompare(b.sub, "nl"); });
        uit.forEach(function (g) { g.items.sort(function (a, b) { return a.eenheid.naam.localeCompare(b.eenheid.naam, "nl", { numeric: true }); }); });
        return uit;
    }

    // ── Sjabloon toepassen (69d) ──
    var sjRijen = [];   // { id, naam, aan, verdiepingen, kelder, dak, terrassen, eenheid?, hoofd? }; de volgorde hier is die van de estafette
    var sjAlle = { verdiepingen: 1, kelder: false, dak: "", terrassen: [] };
    var sjOpen = {};
    function sjOpties(s) { return (s.heeftVerdiepingen ? 1 : 0) + (s.heeftKelder ? 1 : 0) + (s.heeftDak ? 1 : 0) + (s.heeftTerras ? 1 : 0); }
    // Dak per rij: zelfde markup als GlV2/_SelectList (basisvariant); GlV2Select.init bedraadt ze na het tekenen.
    function dakKeuze(waarde, id) {
        var items = [{ v: "", t: "Geen" }, { v: "hellend", t: "Hellend" }, { v: "plat", t: "Plat" }];
        var cur = items.filter(function (i) { return i.v === (waarde || ""); })[0];
        return "<div class=\"gl-v2-select\" data-gl-v2-select data-placeholder=\"Geen\"><input type=\"hidden\" data-veld=\"dak\" data-id=\"" + id + "\" value=\"" + esc(waarde || "") + "\" />" +
            "<div class=\"gl-v2-select-trigger is-filled\" role=\"button\" tabindex=\"0\" aria-haspopup=\"listbox\" aria-expanded=\"false\" aria-label=\"Dak\"><span class=\"gl-v2-select-trigger-label\">" + cur.t + "</span><i class=\"ph ph-caret-down gl-v2-select-trigger-caret\" aria-hidden=\"true\"></i></div>" +
            "<div class=\"gl-v2-select-panel\" role=\"listbox\">" + items.map(function (i) {
                return "<button type=\"button\" class=\"gl-v2-select-option" + (i.v === (waarde || "") ? " is-selected" : "") + "\" role=\"option\" data-value=\"" + i.v + "\"><i class=\"ph ph-check\" aria-hidden=\"true\"></i><span>" + i.t + "</span></button>";
            }).join("") + "</div></div>";
    }
    function sjRij(id) { return sjRijen.filter(function (x) { return String(x.id) === String(id); })[0]; }
    function renderSjTabel() {
        var s = sjabloonGekozen(), wrap = $("gl-v2-pl-sj-bouwdelen-wrap"), tabel = $("gl-v2-pl-sj-tabel");
        if (!s) { wrap.hidden = true; sjTel(); return; }
        wrap.hidden = false;
        var vragen = sjOpties(s) > 0, rijen = sjRijen.filter(function (r) { return !r.hoofd || !vragen; }), aan = sjRijen.filter(function (r) { return r.aan && (!r.hoofd || !vragen); });
        $("gl-v2-pl-sj-project").hidden = vragen || !rijen.some(function (r) { return r.hoofd; });
        $("gl-v2-pl-sj-bouwdelen-help").textContent = rijen.length
            ? "Vink de woningen of plannings aan. Een woning zonder planning krijgt een nieuwe planning. Meerdere woningen in één planning? Maak die eerst met + Planning. De volgorde bepaalt de estafette" + (s.heeftEstafette ? ": taken met de estafettevlag wachten op dezelfde taak in de woning ervoor." : ".")
            : "Dit project heeft nog geen woningen of gebouwen. Maak ze eerst aan bij Facturatie.";
        var kol = "style=\"grid-template-columns: 24px minmax(150px, 1fr)" + (!vragen ? " 150px" : "") + (s.heeftVerdiepingen ? " 96px" : "") + (s.heeftKelder ? " 54px" : "") + (s.heeftDak ? " 104px" : "") + (s.heeftTerras ? " minmax(112px, .9fr)" : "") + " 78px\"";
        var html = "<div class=\"gl-v2-pl-sj-rij is-kop\" " + kol + "><span></span><span>" + (vragen ? "Eenheid" : "Eenheid of planning") + "</span>" + (!vragen ? "<span>Wordt</span>" : "") + (s.heeftVerdiepingen ? "<span>Bouwlagen</span>" : "") + (s.heeftKelder ? "<span>Kelder</span>" : "") + (s.heeftDak ? "<span>Dak</span>" : "") + (s.heeftTerras ? "<span>Terrassen bij afdek</span>" : "") + "<span class=\"is-rechts\">Volgorde</span></div>";
        function velden(r, alle) {
            var id = alle ? "alle" : r.id;
            if (!alle && !r.aan) { var n = sjOpties(s) , leeg = ""; for (var i = 0; i < n; i++) leeg += "<span class=\"is-leeg\">—</span>"; return leeg; }
            return (s.heeftVerdiepingen ? "<span><span class=\"gl-v2-pl-pj-stap is-veld is-klein\"><button type=\"button\" data-verd=\"-1\" data-id=\"" + id + "\" aria-label=\"Eén bouwlaag minder\">−</button><input type=\"number\" min=\"1\" max=\"30\" value=\"" + r.verdiepingen + "\" data-veld=\"verdiepingen\" data-id=\"" + id + "\" aria-label=\"Bouwlagen (gelijkvloers + verdiepingen)\" /><button type=\"button\" data-verd=\"1\" data-id=\"" + id + "\" aria-label=\"Eén bouwlaag meer\">+</button></span></span>" : "") +
                (s.heeftKelder ? "<span><input type=\"checkbox\" " + (r.kelder ? "checked" : "") + " data-veld=\"kelder\" data-id=\"" + id + "\" aria-label=\"Kelder\" /></span>" : "") +
                (s.heeftDak ? "<span>" + dakKeuze(r.dak, id) + "</span>" : "") +
                (s.heeftTerras ? "<span class=\"gl-v2-pl-lagen\">" + lagenHtml(s.heeftVerdiepingen ? r.verdiepingen : 1, r.terrassen, "data-sj=\"" + id + "\"") + "</span>" : "");
        }
        function rij(r) {
            var nr = aan.indexOf(r), onder = r.hoofd ? (r.taken ? "heeft al " + r.taken + (r.taken === 1 ? " taak" : " taken") : "nog leeg") : r.taken > 0 ? "vervangt " + r.taken + (r.taken === 1 ? " taak" : " taken") : r.nieuw ? "nieuwe planning" : "bestaande lege planning";
            var wordt = r.hoofd ? (r.taken ? "fases achteraan" : "gevuld") : r.nieuw ? "nieuwe planning" : r.taken ? "vervangen" : "gevuld";
            return "<div class=\"gl-v2-pl-sj-rij" + (r.aan ? "" : " is-uit") + "\" " + kol + "><span><input type=\"checkbox\" " + (r.aan ? "checked" : "") + " data-veld=\"aan\" data-id=\"" + r.id + "\" aria-label=\"" + esc(r.naam) + " plannen\" /></span>" +
                "<span class=\"gl-v2-pl-sj-naam\" title=\"" + esc(r.naam) + "\"><span class=\"gl-v2-pl-sj-n\">" + esc(r.naam) + "</span>" + (vragen ? "<small>" + onder + "</small>" : "") + "</span>" +
                (!vragen ? "<span class=\"is-wordt\">" + wordt + "</span>" : "") + velden(r, false) +
                "<span class=\"gl-v2-pl-sj-volgorde\">" + (r.aan ? "<b>" + (nr + 1) + "</b>" + (aan.length > 1 ? "<button type=\"button\" data-op=\"-1\" data-id=\"" + r.id + "\" aria-label=\"Eerder in de estafette\"" + (nr === 0 ? " disabled" : "") + "><i class=\"ph ph-arrow-up\" aria-hidden=\"true\"></i></button><button type=\"button\" data-op=\"1\" data-id=\"" + r.id + "\" aria-label=\"Later in de estafette\"" + (nr === aan.length - 1 ? " disabled" : "") + "><i class=\"ph ph-arrow-down\" aria-hidden=\"true\"></i></button>" : "") : "") + "</span></div>";
        }
        if (vragen && aan.length > 1) html += "<div class=\"gl-v2-pl-sj-rij is-alle\" " + kol + "><span></span><span class=\"gl-v2-pl-sj-naam\"><b>Alle gekozen</b></span>" + velden(sjAlle, true) + "<span></span></div>";
        // eerst de hoofdplanning en de bestaande plannings, daarna de vrije eenheden per verdieping
        html += rijen.filter(function (r) { return !r.eenheid; }).map(rij).join("");
        var groepen = eenheidGroepen(rijen.filter(function (r) { return r.eenheid; }));
        groepen.forEach(function (g, i) {
            var n = g.items.filter(function (r) { return r.aan; }).length;
            var open = sjOpen[g.sleutel] != null ? sjOpen[g.sleutel] : (i === 0 || n > 0 || groepen.length === 1);
            html += "<div class=\"gl-v2-pl-sj-groep\"><input type=\"checkbox\" data-groep=\"" + esc(g.sleutel) + "\"" + (n === g.items.length ? " checked" : "") + (n > 0 && n < g.items.length ? " data-half=\"1\"" : "") + " aria-label=\"" + esc(g.top + " " + g.sub) + ": alles kiezen\" />" +
                "<button type=\"button\" data-open=\"" + esc(g.sleutel) + "\" aria-expanded=\"" + open + "\"><span>" + esc(g.top + " · " + g.sub) + " — " + n + " van " + g.items.length + "</span><i class=\"ph " + (open ? "ph-caret-down" : "ph-caret-right") + "\" aria-hidden=\"true\"></i></button></div>";
            if (open) html += g.items.map(rij).join("");
        });
        var top = tabel.scrollTop;
        tabel.innerHTML = html; tabel.scrollTop = top;
        Array.prototype.forEach.call(tabel.querySelectorAll("[data-half]"), function (c) { c.indeterminate = true; });
        if (window.GlV2Select && window.GlV2Select.init) window.GlV2Select.init(tabel);
        sjTel();
    }
    function sjGekozen() { var s = sjabloonGekozen(); return sjRijen.filter(function (r) { return r.aan && s && (!r.hoofd || !sjOpties(s)); }); }
    function sjTel() {
        var l = sjGekozen(), nieuw = l.filter(function (r) { return !r.hoofd; }).length, hoofd = l.length - nieuw;
        var plannings = "<b>" + nieuw + (nieuw === 1 ? " planning" : " plannings") + "</b>";
        $("gl-v2-pl-sj-tel").innerHTML = nieuw && hoofd ? "Maakt " + plannings + " en vult <b>de hoofdplanning</b>" : nieuw ? "Maakt " + plannings : hoofd ? "Vult <b>de hoofdplanning</b>" : "";
    }
    function sjInfo() {
        var s = sjabloonGekozen(), el = $("gl-v2-pl-sj-info");
        $("gl-v2-pl-sj-verwijder").hidden = !s || !canSjabloonDelete;
        if (!s) { el.innerHTML = ""; el.hidden = true; $("gl-v2-pl-sj-ok").disabled = true; return; }
        var v = []; if (s.heeftVerdiepingen) v.push("bouwlagen"); if (s.heeftKelder) v.push("kelder"); if (s.heeftDak) v.push("dak"); if (s.heeftTerras) v.push("terrassen of luifels");
        el.hidden = false;
        el.innerHTML = (s.beschrijving ? "<p>" + esc(s.beschrijving) + "</p>" : "") + "<span class=\"gl-v2-pl-sjt-chips\"><em>" + s.aantalBlokken + (s.aantalBlokken === 1 ? " blok" : " blokken") + "</em><em>" + s.aantalTaken + (s.aantalTaken === 1 ? " taak" : " taken") + "</em>" +
            (v.length ? "<small>vraagt naar</small>" + v.map(function (x) { return "<em class=\"is-vraag\">" + x + "</em>"; }).join("") : "<em class=\"is-geen\">geen vragen</em>") + "</span>";
        $("gl-v2-pl-sj-ok").disabled = false;
    }
    function openSjToepas() {
        if (!canWrite) return;
        var lijst = state.sjablonen || [];
        $("gl-v2-pl-sj-fout").hidden = true; sjOpen = {};
        setSelect("gl-v2-pl-sj-kies", lijst.map(function (s) { return { value: String(s.id), text: s.naam }; }), lijst.length ? String(lijst[0].id) : "");
        sjAlle = { verdiepingen: 1, kelder: false, dak: "", terrassen: [] };
        function leeg(o) { return Object.assign({ aan: false, verdiepingen: 1, kelder: false, dak: "", terrassen: [], taken: 0 }, o); }
        var hoofd = (state.planningen || []).filter(function (p) { return p.isHoofd; })[0];
        // Rijen: de hoofdplanning (enkel bij een sjabloon zonder vragen), de bestaande plannings (vullen of vervangen) en elke vrije eenheid (nieuwe planning)
        sjRijen = (hoofd ? [leeg({ id: "h", hoofd: true, naam: "Hoofdplanning", taken: hoofd.aantalTaken || 0 })] : [])
            .concat((state.planningen || []).filter(function (p) { return !p.isHoofd; }).map(function (p) { return leeg({ id: "p" + p.id, planningId: p.id, naam: p.naam, taken: p.aantalTaken || 0 }); }))
            .concat((state.eenheden || []).filter(function (e) { return e.planningId == null; }).map(function (e) { return leeg({ id: "e" + e.id, eenheidId: e.id, eenheid: e, naam: e.naam, nieuw: true }); }));
        sjInfo(); renderSjTabel();
        if (!lijst.length) { var i = $("gl-v2-pl-sj-info"); i.hidden = false; i.innerHTML = "<p>" + (canSjabloon ? "Bewaar eerst een bestaande planning als sjabloon, via Sjablonen › Als sjabloon bewaren." : "Er zijn nog geen sjablonen. Iemand met het recht Planningssjablonen kan er een bewaren.") + "</p>"; $("gl-v2-pl-sj-ok").disabled = true; $("gl-v2-pl-sj-bouwdelen-wrap").hidden = true; }
        var m = modal("gl-v2-pl-sj-toepas"); if (m) m.show();
    }
    $("gl-v2-pl-sj-kies").addEventListener("change", function () { sjInfo(); renderSjTabel(); });
    function sjZetVeld(id, veld, waarde) {
        if (id === "alle") { sjAlle[veld] = waarde; sjRijen.forEach(function (r) { if (r.aan) r[veld] = waarde; }); }
        else { var r = sjRij(id); if (r) r[veld] = waarde; }
        if (veld === "verdiepingen") { sjAlle.terrassen = schoonLagen(sjAlle.terrassen, sjAlle.verdiepingen); sjRijen.forEach(function (r) { r.terrassen = schoonLagen(r.terrassen, r.verdiepingen); }); }
        // een rij die je aanvinkt neemt over wat bij "Alle gekozen" staat
        if (veld === "aan" && waarde) { var n = sjRij(id); if (n) { n.verdiepingen = sjAlle.verdiepingen; n.kelder = sjAlle.kelder; n.dak = sjAlle.dak; n.terrassen = sjAlle.terrassen.slice(); } }
    }
    $("gl-v2-pl-sj-tabel").addEventListener("change", function (e) {
        var el = e.target, groep = el.getAttribute("data-groep");
        if (groep) { eenheidGroepen(sjRijen.filter(function (r) { return r.eenheid; })).filter(function (g) { return g.sleutel === groep; }).forEach(function (g) { g.items.forEach(function (r) { if (r.aan !== el.checked) sjZetVeld(r.id, "aan", el.checked); }); }); renderSjTabel(); return; }
        var veld = el.getAttribute("data-veld"), id = el.getAttribute("data-id"); if (!veld) return;
        sjZetVeld(id, veld, el.type === "checkbox" ? el.checked : (veld === "verdiepingen" ? Math.max(1, Math.min(30, parseInt(el.value, 10) || 1)) : el.value));
        renderSjTabel();
    });
    $("gl-v2-pl-sj-tabel").addEventListener("click", function (e) {
        var o = e.target.closest("[data-open]");
        if (o) { sjOpen[o.getAttribute("data-open")] = o.getAttribute("aria-expanded") !== "true"; renderSjTabel(); return; }
        var vd = e.target.closest("[data-verd]");
        if (vd) { var vid = vd.getAttribute("data-id"), huidig = vid === "alle" ? sjAlle.verdiepingen : (sjRij(vid) || {}).verdiepingen || 1; sjZetVeld(vid, "verdiepingen", Math.max(1, Math.min(30, huidig + (+vd.getAttribute("data-verd"))))); renderSjTabel(); return; }
        var lb = e.target.closest("button[data-laag]");
        if (lb) {
            var lid = lb.getAttribute("data-sj"), ln = parseInt(lb.getAttribute("data-laag"), 10);
            if (lid === "alle") { wisselLaag(sjAlle.terrassen, ln); sjRijen.forEach(function (r) { if (r.aan) r.terrassen = sjAlle.terrassen.slice(); }); }
            else { var lr = sjRij(lid); if (lr) wisselLaag(lr.terrassen, ln); }
            renderSjTabel(); return;
        }
        var b = e.target.closest("button[data-op]"); if (!b) return;
        // ruilen met de vorige of volgende AANGEVINKTE rij
        var gekozen = sjGekozen(), r = sjRij(b.getAttribute("data-id")), i = gekozen.indexOf(r), ander = gekozen[i + parseInt(b.getAttribute("data-op"), 10)];
        if (!r || !ander) return;
        var x = sjRijen.indexOf(r), y = sjRijen.indexOf(ander); sjRijen[x] = ander; sjRijen[y] = r; renderSjTabel();
    });
    $("gl-v2-pl-sj-toepas").querySelector("form").addEventListener("submit", function (e) {
        e.preventDefault();
        var s = sjabloonGekozen(), fout = $("gl-v2-pl-sj-fout"); fout.hidden = true;
        if (!s) return;
        var gekozen = sjGekozen();
        if (!gekozen.length) { fout.textContent = "Kies minstens één woning, gebouw of planning."; fout.hidden = false; return; }
        var cmd = { type: "sjabloonToepassen", planningId: 0, toepassing: { sjabloonId: s.id, planningen: gekozen.map(function (r) {
            return { hoofdplanning: !!r.hoofd, planningId: r.planningId || null, eenheidIds: r.eenheidId ? [r.eenheidId] : [], verdiepingen: s.heeftVerdiepingen ? r.verdiepingen : 1, kelder: s.heeftKelder ? !!r.kelder : false, dak: s.heeftDak && r.dak ? r.dak : null, terrassen: s.heeftTerras ? schoonLagen(r.terrassen, s.heeftVerdiepingen ? r.verdiepingen : 1) : [], vervang: !r.hoofd && r.taken > 0 };
        }) } };
        var vervangt = gekozen.filter(function (r) { return !r.hoofd && r.taken > 0; });
        var stuur = function () {
            $("gl-v2-pl-sj-ok").disabled = true;
            send(cmd, { silent: true, onError: function (f) { fout.textContent = f || "Het sjabloon is niet toegepast."; fout.hidden = false; $("gl-v2-pl-sj-ok").disabled = false; },
                after: function (res) {
                    var m = modal("gl-v2-pl-sj-toepas"); if (m) m.hide();
                    $("gl-v2-pl-sj-ok").disabled = false;
                    var w = res.waarschuwingen || [];
                    if (w.length) toast("warning", "Sjabloon toegepast", w.slice(0, 3).join(" ") + (w.length > 3 ? " (en " + (w.length - 3) + " meer)" : ""));
                    else toast("success", "Sjabloon toegepast", "Controleer de duur en voorgangers, de data zijn doorgerekend.");
                } });
        };
        if (!vervangt.length) { stuur(); return; }
        var desc = "De bestaande planning van " + vervangt.map(function (r) { return r.naam; }).join(", ") + " wordt vervangen door het sjabloon " + s.naam + ". De fases en taken die er nu in staan gaan verloren.";
        if (window.GlV2Bevestig) window.GlV2Bevestig({ title: "Bestaande planning vervangen?", desc: desc, ok: "Vervangen", tone: "danger", icon: "ph-arrows-clockwise" }).then(function (ok) { if (ok) stuur(); });
        else if (window.confirm(desc)) stuur();
    });
    $("gl-v2-pl-sj-verwijder").addEventListener("click", function () {
        var s = sjabloonGekozen(); if (!s || !canSjabloonDelete) return;
        var desc = "Het sjabloon " + s.naam + " wordt verwijderd. Plannings die er al mee gemaakt zijn blijven bestaan. Dit kan je niet ongedaan maken.";
        var run = function () {
            postJson(cfg.sjabloonVerwijderUrl, { id: s.id }).then(function (res) {
                if (!res.ok) { toonFout("Verwijderen mislukt", res.fout || "Het sjabloon is niet verwijderd."); return; }
                var m = modal("gl-v2-pl-sj-toepas"); if (m) m.hide();
                herlaadStaat(); toast("success", "Sjabloon verwijderd", s.naam);
            }).catch(function (e) { toonFout("Verwijderen mislukt", e.message); });
        };
        if (window.GlV2Bevestig) window.GlV2Bevestig({ title: "Sjabloon verwijderen?", desc: desc, ok: "Verwijderen", tone: "danger", icon: "ph-trash" }).then(function (ok) { if (ok) run(); });
        else if (window.confirm(desc)) run();
    });

    // ── Planning importeren (69c): Bestand · Controle · Uitvoerders · Opties · Resultaat ──
    var imp = null;
    var IMP_STAPPEN = ["Bestand", "Controle", "Uitvoerders", "Opties", "Resultaat"];
    function impReset() {
        imp = { koppelingen: {}, stap: 0, data: null, filter: "alles", resFilter: "nog", resZoek: "", dicht: {}, doel: "nieuw", modus: "toevoegen", start: "bestand", naam: "", naamAangepast: false, eenheden: [], eenhedenAangepast: false, hoofdWijzig: false, resultaat: null, bezig: false };
    }
    function impFout(t) { var f = $("gl-v2-pl-imp-fout"); f.textContent = t || ""; f.hidden = !t; }
    function impHuidig() { return state.actiefPlanningId === GLOBAAL ? null : actief(); }
    function radioWaarde(naam) { var r = document.querySelector("input[name=\"" + naam + "\"]:checked"); return r ? r.value : ""; }
    function zetRadio(naam, waarde) { document.querySelectorAll("input[name=\"" + naam + "\"]").forEach(function (r) { r.checked = r.value === waarde; }); }

    function openImport() {
        if (!canWriteBasis) return;
        impReset();
        impFout("");
        $("gl-v2-pl-imp-file").value = "";
        var huidig = impHuidig();
        $("gl-v2-pl-imp-k-huidig").hidden = !huidig;
        if (huidig) $("gl-v2-pl-imp-k-huidig-naam").textContent = huidig.isHoofd ? "In de hoofdplanning" : "In " + huidig.naam;
        zetRadio("gl-v2-pl-imp-doel", "nieuw"); zetRadio("gl-v2-pl-imp-modus", "toevoegen"); zetRadio("gl-v2-pl-imp-start", "bestand");
        renderImp();
        var m = modal("gl-v2-pl-imp"); if (m) m.show();
    }

    function impBestandKiezen(file) {
        if (!file) return;
        impFout("");
        if (!/\.(mpp|xml|xlsx|csv|txt)$/i.test(file.name)) {
            impFout("Je kan een MS Project-bestand (.mpp of .xml), een Excel-bestand (.xlsx) of een CSV-bestand (.csv) inlezen.");
            return;
        }
        if (file.size > 10 * 1024 * 1024) { impFout("Het bestand is groter dan 10 MB."); return; }
        var fd = new FormData(); fd.append("bestand", file);
        $("gl-v2-pl-imp-drop").classList.add("is-bezig");
        fetch(cfg.importControleUrl, { method: "POST", credentials: "same-origin", headers: { "RequestVerificationToken": token(), "X-Requested-With": "XMLHttpRequest" }, body: fd })
            .then(function (r) { if (r.status === 403) throw new Error("Je hebt hier geen recht toe."); if (!r.ok) throw new Error("Het bestand kon niet gelezen worden."); return r.json(); })
            .then(function (d) {
                $("gl-v2-pl-imp-drop").classList.remove("is-bezig");
                if (!d.ok) { impFout(d.fout || "Het bestand kon niet gelezen worden."); return; }
                imp.data = d; imp.stap = 1; imp.filter = "alles"; imp.dicht = {}; imp.koppelingen = {}; imp.resGezien = false; imp.resFilter = "nog"; imp.resZoek = "";
                imp.naam = (d.projectnaam || d.bestandsnaam || "").replace(/\.(xml|xlsx|csv|txt)$/i, "").replace(/[:;,]/g, " ").replace(/\s+/g, " ").trim();
                imp.naamAangepast = false;
                renderImp();
            })
            .catch(function (e) { $("gl-v2-pl-imp-drop").classList.remove("is-bezig"); impFout(e.message || "Het bestand kon niet gelezen worden."); });
    }

    function impHeeftRes() { return !!(imp.data && imp.data.resources && imp.data.resources.length); }

    // Voorstel voor een koppeling: de woorden uit de resourcenaam komen in de bedrijfsnaam voor (het best passende bedrijf, liefst uit het project).
    function impWoorden(t) {
        return String(t || "").toLowerCase().replace(/[^a-z0-9 ]+/g, " ").split(/\s+/).filter(function (w) { return w.length >= 3 && ["bvba", "nv", "bv", "van", "der", "den", "het", "and"].indexOf(w) < 0; })
            .map(function (w) { return w.replace(/(werken|werk)$/, "").slice(0, 6); }).filter(function (w) { return w.length >= 3; });
    }
    function impSuggestie(naam) {
        var wn = impWoorden(naam); if (!wn.length) return null;
        var beste = null, score = 0;
        (imp.data.bedrijven || []).forEach(function (b) {
            var wb = impWoorden(b.naam); if (!wb.length) return;
            if (!b.inProject) return;   // enkel aannemers met een contract in dit project
            var gedeeld = wn.filter(function (w) { return wb.indexOf(w) >= 0; }).length;
            var sc = gedeeld / Math.max(wn.length, wb.length);
            if (gedeeld > 0 && sc > score) { score = sc; beste = b; }
        });
        return score >= 0.5 ? beste.id : null;
    }
    function impGekoppeld() { return (imp.data.resources || []).filter(function (r) { return imp.koppelingen[r.naam] != null; }).length; }
    function impResTeller() {
        var res = imp.data.resources || [], g = impGekoppeld(), nog = res.length - g;
        $("gl-v2-pl-imp-res-info").textContent = g + " van " + res.length + " gekoppeld";
        $("gl-v2-pl-imp-res-balk").style.width = (res.length ? g / res.length * 100 : 0) + "%";
        var knoppen = [["nog", "Nog te koppelen", nog], ["klaar", "Gekoppeld", g], ["alles", "Alle", res.length]];
        $("gl-v2-pl-imp-res-filter").innerHTML = knoppen.map(function (k) { return "<button type=\"button\" data-rf=\"" + k[0] + "\" class=\"" + (imp.resFilter === k[0] ? "is-active" : "") + "\" aria-pressed=\"" + (imp.resFilter === k[0]) + "\">" + k[1] + " " + k[2] + "</button>"; }).join("");
        $("gl-v2-pl-imp-voet").textContent = imp.stap === 2 ? nog + (nog === 1 ? " naam gaat" : " namen gaan") + " naar de notitie" : "";
    }
    function renderImpRes() {
        var d = imp.data, res = d.resources || [];
        if (!imp.resGezien) {
            imp.resGezien = true;
            res.forEach(function (r) { var id = impSuggestie(r.naam); if (id != null && imp.koppelingen[r.naam] == null) imp.koppelingen[r.naam] = id; });
        }
        // Enkel aannemers met een contract in dit project, met hun contractstand; doorzoekbare keuzelijst (gl-v2-combo) per resource.
        var comboOpties = (d.bedrijven || []).filter(function (b) { return b.inProject; }).map(function (b) {
            var u = (state.uitvoerders || []).filter(function (x) { return x.id === b.id; })[0];
            return { id: String(b.id), text: b.naam, sub: u ? (u.contractStatus === "getekend" ? "contract getekend" : "contract niet getekend") : "", group: "Leveranciers van dit project" };
        }).concat([{ id: "", text: "Niet koppelen", sub: "de naam komt in de notitie van de taak", group: " " }]);
        var optiesJson = esc(JSON.stringify(comboOpties));
        function comboHtml(n, r) {
            return "<div class=\"gl-v2-combo\" data-gl-v2-combo data-gl-v2-search-select data-options=\"" + optiesJson + "\" data-min-chars=\"0\" data-icon=\"ph-hard-hat\" data-empty-value=\"\" data-allow-new=\"false\">" +
                "<input type=\"hidden\" class=\"gl-v2-pl-imp-rsel\" data-n=\"" + n + "\" data-role=\"id-hidden\" value=\"\" />" +
                "<div class=\"gl-v2-combo-row\"><div class=\"gl-v2-combo-field\"><i class=\"ph ph-hard-hat gl-v2-combo-lead\" aria-hidden=\"true\"></i>" +
                "<input type=\"text\" class=\"gl-v2-combo-input\" role=\"combobox\" aria-autocomplete=\"list\" aria-expanded=\"false\" aria-haspopup=\"listbox\" autocomplete=\"off\" placeholder=\"Zoek een aannemer…\" aria-label=\"Aannemer voor " + esc(r.naam) + "\" />" +
                "<button type=\"button\" class=\"gl-v2-combo-clear\" data-role=\"clear\" aria-label=\"Wissen\" hidden><i class=\"ph ph-x\" aria-hidden=\"true\"></i></button>" +
                "<span class=\"gl-v2-combo-spinner\" data-role=\"spinner\" hidden></span><i class=\"ph ph-caret-down gl-v2-combo-caret\" aria-hidden=\"true\"></i></div></div>" +
                "<div class=\"gl-v2-combo-panel\" data-role=\"panel\" role=\"listbox\"></div></div>";
        }
        impResTeller();
        var q = imp.resZoek.trim().toLowerCase();
        var zicht = res.map(function (r, n) { return { r: r, n: n }; }).filter(function (x) {
            var gk = imp.koppelingen[x.r.naam] != null;
            return (imp.resFilter === "alles" || (imp.resFilter === "klaar" ? gk : !gk)) && (!q || x.r.naam.toLowerCase().indexOf(q) >= 0);
        });
        $("gl-v2-pl-imp-res").innerHTML = "<div class=\"gl-v2-pl-imp-th gl-v2-pl-imp-rth\" role=\"row\"><span>Resource in het bestand</span><span>Taken</span><span>Bedrijf</span></div>" +
            (zicht.length ? zicht.map(function (x) {
                return "<div class=\"gl-v2-pl-imp-tr gl-v2-pl-imp-rtr\" role=\"row\"><span>" + esc(x.r.naam) + "</span><span class=\"is-mono\">" + x.r.aantalTaken + "</span><span>" + comboHtml(x.n, x.r) + "</span></div>";
            }).join("") : "<div class=\"gl-v2-pl-imp-leeg\">" + (imp.resFilter === "nog" && !q ? "Alles is gekoppeld." : "Geen resources gevonden.") + "</div>");
        // Bedraad de keuzelijsten (ook die van een vorige render) en zet de bestaande/voorgestelde koppelingen.
        var cmb = window.GlV2Combo;
        if (cmb) {
            cmb.init($("gl-v2-pl-imp-res"));
            zicht.forEach(function (x) {
                var id = imp.koppelingen[x.r.naam]; if (id == null) return;
                var b = comboOpties.filter(function (o) { return o.id === String(id); })[0];
                var hidden = $("gl-v2-pl-imp-res").querySelector(".gl-v2-pl-imp-rsel[data-n=\"" + x.n + "\"]");
                if (b && hidden) cmb.setValue(hidden.closest("[data-gl-v2-combo]"), b.id, b.text, b.sub);
            });
        }
    }

    function impKpi(label, n, toon) { return "<div class=\"gl-v2-pl-imp-kpi" + (toon ? " is-" + toon : "") + "\"><span>" + label + "</span><b>" + n + "</b></div>"; }
    var IMP_STATUS = { ok: ["ph-check", "In orde"], waarschuwing: ["ph-warning", "Let op"], fout: ["ph-x-circle", "Fout"] };
    function impPlanningTellers() {
        var rijen = state.rijen || [];
        return { fases: rijen.filter(function (r) { return r.soort === "fase" && r.niveau === 0; }).length, taken: rijen.filter(function (r) { return r.soort === "taak"; }).length };
    }

    function renderImp() {
        var s = imp.stap, d = imp.data, huidig = impHuidig(), hoofd = !!(huidig && huidig.isHoofd);
        $("gl-v2-pl-imp-stappen").innerHTML = IMP_STAPPEN.map(function (l, k) {
            var klaar = k < s || (k === 2 && s > 2 && !impHeeftRes());
            return "<li class=\"" + (klaar ? "is-klaar" : k === s ? "is-actief" : "") + "\"" + (k === s ? " aria-current=\"step\"" : "") + "><i>" + (klaar ? "<span class=\"ph ph-check\" aria-hidden=\"true\"></span>" : k + 1) + "</i>" + l + "</li>";
        }).join("");
        $("gl-v2-pl-imp-van").innerHTML = "Stap " + (s + 1) + " van 5<span class=\"gl-v2-pl-imp-van-l\"> · " + esc(IMP_STAPPEN[s]) + "</span>";
        document.querySelectorAll("#gl-v2-pl-imp .gl-v2-pl-imp-stap[data-stap]").forEach(function (el) { el.hidden = parseInt(el.getAttribute("data-stap"), 10) !== s; });
        $("gl-v2-pl-imp-terug").hidden = s === 0 || s === 4;
        $("gl-v2-pl-imp-annuleer").hidden = s === 4;
        $("gl-v2-pl-imp-nogeen").hidden = s !== 4;
        $("gl-v2-pl-imp-voet").textContent = "";
        var ok = $("gl-v2-pl-imp-ok");
        // De generieke "bezig"-knopstaat van de modal-formulieren mag deze knop nooit vergrendeld achterlaten.
        ok.classList.remove("is-loading"); if (ok.dataset) delete ok.dataset.glV2Loading;
        var vervangt = s === 3 && imp.doel === "huidig" && imp.modus === "vervangen";
        ok.classList.toggle("is-gevaar", vervangt);
        ok.disabled = imp.bezig || s === 0;
        ok.innerHTML = s === 3 ? (vervangt ? "Vervangen en importeren" : "Importeren") : s === 4 ? "<i class=\"ph ph-caret-right\" aria-hidden=\"true\"></i>Naar de planning" : "Volgende";

        if (s === 1 && d) {
            var soortExt = (/\.(\w+)$/.exec(d.bestandsnaam || "") || [, "xml"])[1].toLowerCase();
            var soortNaam = soortExt === "mpp" ? "MS Project" : soortExt === "xlsx" ? "Excel" : soortExt === "csv" || soortExt === "txt" ? "CSV" : "MS Project-XML";
            $("gl-v2-pl-imp-bestand").innerHTML = "<span class=\"gl-v2-pl-imp-ty\">" + esc(soortExt.toUpperCase()) + "</span><div><b>" + esc(d.bestandsnaam) + "</b><small>" + soortNaam + " · " + d.rijen.length + " regels gevonden</small></div><button type=\"button\" class=\"gl-v2-btn gl-v2-btn-text\" id=\"gl-v2-pl-imp-ander\"><i class=\"ph ph-folder-open\" aria-hidden=\"true\"></i>Ander bestand</button>";
            var fouten = d.rijen.filter(function (r) { return r.status === "fout"; }).length, let_ = d.aantalAandachtspunten - fouten;
            $("gl-v2-pl-imp-kpis").innerHTML = impKpi("Fases", d.aantalFases) + impKpi("Taken", d.aantalTaken) + impKpi("Mijlpalen", d.aantalMijlpalen) + impKpi("Afhankelijkheden", d.aantalAfhankelijkheden) + impKpi("Aandachtspunten", d.aantalAandachtspunten, d.aantalAandachtspunten > 0 ? "warn" : "ok");
            $("gl-v2-pl-imp-status").innerHTML = d.aantalAandachtspunten === 0
                ? "<div class=\"gl-v2-notice gl-v2-notice-compact is-success\"><i class=\"ph ph-check\" aria-hidden=\"true\"></i><span><b>Alles kan mee.</b> Geen regels met een fout of iets om na te kijken.</span></div>"
                : "<div class=\"gl-v2-notice gl-v2-notice-compact is-warning\"><i class=\"ph ph-warning\" aria-hidden=\"true\"></i><span><b>" + d.aantalAandachtspunten + (d.aantalAandachtspunten === 1 ? " regel" : " regels") + " om na te kijken.</b> " + (fouten ? fouten + (fouten === 1 ? " fout" : " fouten") + (let_ ? " en " : "") : "") + (let_ ? let_ + " keer let op. " : "") + "Wat niet kan, wordt weggelaten; de rest gaat mee.</span></div>";
            $("gl-v2-pl-imp-filter").innerHTML = "<button type=\"button\" data-f=\"alles\" class=\"" + (imp.filter === "alles" ? "is-active" : "") + "\" aria-pressed=\"" + (imp.filter === "alles") + "\">Alle " + d.rijen.length + "</button>" +
                "<button type=\"button\" data-f=\"let\" class=\"" + (imp.filter === "let" ? "is-active" : "") + "\" aria-pressed=\"" + (imp.filter === "let") + "\">Aandachtspunten " + d.aantalAandachtspunten + "</button>";
            var alleenLet = imp.filter !== "alles", heeftFases = d.rijen.some(function (r) { return r.soort === "fase"; });
            $("gl-v2-pl-imp-inklap").hidden = alleenLet || !heeftFases;
            var anyOpen = d.rijen.some(function (r) { return r.soort === "fase" && !imp.dicht[r.wbs]; });
            $("gl-v2-pl-imp-inklap").querySelector("span").textContent = anyOpen ? "Fases inklappen" : "Alles uitklappen";
            var rijen = [], skip = null;
            d.rijen.forEach(function (r) {
                if (alleenLet) { if (r.status !== "ok") rijen.push(r); return; }
                if (skip !== null) { if (r.niveau > skip) return; skip = null; }
                rijen.push(r);
                if (r.soort === "fase" && imp.dicht[r.wbs]) skip = r.niveau;
            });
            var toon = rijen.slice(0, 300), metMelding = toon.some(function (r) { return r.melding; });
            $("gl-v2-pl-imp-filter-info").textContent = rijen.length > toon.length ? "Voorbeeld van de eerste " + toon.length + " van " + rijen.length + " regels" : "";
            var uidWbs = {}; d.rijen.forEach(function (r) { uidWbs[r.uid] = r.wbs; });
            $("gl-v2-pl-imp-tabel").classList.toggle("heeft-melding", metMelding);
            $("gl-v2-pl-imp-tabel").innerHTML = "<div class=\"gl-v2-pl-imp-th\" role=\"row\"><span></span><span>WBS</span><span>Taak</span><span>Soort</span><span class=\"is-rechts\">Duur</span><span>Voorgangers</span>" + (metMelding ? "<span>Melding</span>" : "") + "</div>" +
                (toon.length ? toon.map(function (r) {
                    var st = IMP_STATUS[r.status] || IMP_STATUS.ok;
                    var vg = (r.voorgangers || []).map(function (v) { return (uidWbs[v.uid] || v.uid) + (v.type === "FS" ? "" : v.type) + (v.wacht ? (v.wacht > 0 ? "+" : "−") + Math.abs(v.wacht) + "d" : ""); }).join("; ");
                    var stip = r.status === "ok" ? "<span class=\"gl-v2-pl-imp-stip\" title=\"In orde\"></span>" : "<span class=\"gl-v2-pl-imp-chip\"><i class=\"ph " + st[0] + "\" aria-hidden=\"true\"></i>" + st[1] + "</span>";
                    var naam = (r.soort === "fase" && !alleenLet ? "<button type=\"button\" class=\"gl-v2-pl-caret\" data-fase=\"" + esc(r.wbs) + "\" aria-expanded=\"" + !imp.dicht[r.wbs] + "\" aria-label=\"" + (imp.dicht[r.wbs] ? "Uitklappen" : "Inklappen") + "\"><i class=\"ph ph-caret-" + (imp.dicht[r.wbs] ? "right" : "down") + "\" aria-hidden=\"true\"></i></button>" : "") + esc(r.naam);
                    return "<div class=\"gl-v2-pl-imp-tr is-" + r.status + (r.soort === "fase" ? " is-fase" : "") + "\" role=\"row\"><span>" + stip + "</span><span class=\"is-mono\">" + esc(r.wbs) + "</span>" +
                        "<span class=\"gl-v2-pl-imp-nm\" style=\"padding-left:" + (alleenLet ? 0 : Math.max(0, r.niveau - 1) * 16) + "px\">" + naam + "</span><span>" + r.soort + "</span><span class=\"is-mono is-rechts\">" + (r.soort === "fase" ? "" : r.duur + " d") + "</span><span class=\"is-mono\">" + esc(vg) + "</span>" + (metMelding ? "<span class=\"is-melding\">" + esc(r.melding || "") + "</span>" : "") + "</div>";
                }).join("") : "<div class=\"gl-v2-pl-imp-leeg\">Geen regels met een aandachtspunt.</div>");
        }

        if (s === 2 && d) renderImpRes();

        if (s === 3 && d) {
            var nieuw = imp.doel === "nieuw";
            $("gl-v2-pl-imp-o-nieuw").hidden = !nieuw;
            $("gl-v2-pl-imp-o-huidig").hidden = nieuw;
            $("gl-v2-pl-imp-s-geen").hidden = nieuw;
            if (nieuw && imp.start === "geen") { imp.start = "bestand"; zetRadio("gl-v2-pl-imp-start", "bestand"); }
            $("gl-v2-pl-imp-naam").value = imp.naam;
            var vrij = (state.eenheden || []).filter(function (e) { return e.planningId == null || (!nieuw && huidig && e.planningId === huidig.id); });
            if (!nieuw && huidig && !imp.eenhedenAangepast) imp.eenheden = (huidig.eenheidIds || []).slice();
            var algemeneHoofd = !nieuw && hoofd && !(huidig.eenheidIds || []).length;
            // Een hoofdplanning geldt voor alle eenheden zonder eigen planning: dat laten we staan tenzij je op Wijzigen klikt
            $("gl-v2-pl-imp-w-hoofd").hidden = !algemeneHoofd || imp.hoofdWijzig;
            $("gl-v2-pl-imp-w-eenheden").hidden = algemeneHoofd && !imp.hoofdWijzig;
            $("gl-v2-pl-imp-w-hoofd-tekst").textContent = "De hoofdplanning geldt voor alle eenheden zonder eigen planning (" + (state.eenheden || []).filter(function (e) { return e.planningId == null; }).length + ").";
            ekBouw($("gl-v2-pl-imp-eenheden"), vrij.map(function (e) { return { id: e.id, naam: e.naam, groepNaam: e.groepNaam, typeNaam: e.typeNaam, verdieping: e.verdieping, aan: imp.eenheden.indexOf(e.id) >= 0 }; }), { leeg: "Alle woningen en gebouwen zitten al in een planning." });
            var gekNamen = imp.eenheden.map(function (id) { var e = (state.eenheden || []).filter(function (x) { return x.id === id; })[0]; return e ? ekKort(e.naam) : ""; }).filter(Boolean);
            $("gl-v2-pl-imp-een-help").innerHTML = "Alleen eenheden zonder andere planning staan in de lijst." + (gekNamen.length ? " Gekozen: <b>" + esc(gekNamen.slice(0, 6).join(", ")) + (gekNamen.length > 6 ? " en " + (gekNamen.length - 6) + " andere" : "") + "</b>" : "");
            $("gl-v2-pl-imp-s-bestand-info").textContent = d.projectStart ? "De planning start op " + fmtFull(d.projectStart) + "." : "Het bestand heeft geen startdatum; de planning start dan op de aanvangsdatum van het project.";
            $("gl-v2-pl-imp-s-geen-info").textContent = huidig && (state.kop || {}).start ? "De planning blijft starten op " + fmtFull((state.kop || {}).start) + "." : "De startdatum van de planning blijft zoals ze is.";
            $("gl-v2-pl-imp-o-datum").hidden = imp.start !== "nieuw";
            var t = impPlanningTellers();
            $("gl-v2-pl-imp-vervang-tekst").innerHTML = "<b>" + t.fases + (t.fases === 1 ? " fase" : " fases") + " en " + t.taken + (t.taken === 1 ? " taak" : " taken") + "</b> van " + (hoofd ? "de hoofdplanning" : esc(huidig ? huidig.naam : "deze planning")) + " verdwijnen, met hun voortgang en koppelingen aan schijven. Dit kan je niet ongedaan maken. Leg eventueel eerst een kopie vast met <b>Sjablonen › Als sjabloon bewaren</b>.";
            $("gl-v2-pl-imp-vervang-melding").hidden = imp.modus !== "vervangen";
            $("gl-v2-pl-imp-k-huidig").classList.toggle("is-hoofd", hoofd);
        }

        if (s === 4 && imp.resultaat) {
            var r = imp.resultaat;
            var kpis = impKpi("Fases", d.aantalFases) + impKpi("Taken", d.aantalTaken + d.aantalMijlpalen) + impKpi("Afhankelijkheden", d.aantalAfhankelijkheden) + (impHeeftRes() ? impKpi("Met uitvoerder", r.metUitvoerder) + impKpi("Naam in notitie", r.inNotitie) : "");
            var nogTeDoen = impHeeftRes() ? Math.max(0, d.aantalTaken - r.metUitvoerder) : 0;
            var verlof = (state.kop || {}).verlofOntbreektVanaf;
            $("gl-v2-pl-imp-resultaat").innerHTML = "<div class=\"gl-v2-pl-imp-ok\"><span class=\"gl-v2-pl-imp-okicoon\"><i class=\"ph ph-check\" aria-hidden=\"true\"></i></span><div><b>" + esc(r.titel) + "</b><span>" + esc(r.tekst) + "</span></div></div>" +
                "<div class=\"gl-v2-pl-imp-kpis is-vijf\">" + kpis + "</div>" +
                (nogTeDoen ? "<div class=\"gl-v2-notice gl-v2-notice-compact is-warning\"><i class=\"ph ph-warning\" aria-hidden=\"true\"></i><span><b>Nog te doen:</b> " + nogTeDoen + (nogTeDoen === 1 ? " taak heeft" : " taken hebben") + " nog geen uitvoerder. Je kan ze later koppelen in <b>Per aannemer › Geen uitvoerder › Toewijzen</b>.</span></div>" : "") +
                (r.waarschuwingen.length ? "<div class=\"gl-v2-notice gl-v2-notice-compact is-warning\"><i class=\"ph ph-warning\" aria-hidden=\"true\"></i><span>" + esc(r.waarschuwingen.join(" ")) + "</span></div>" : "") +
                (verlof ? "<div class=\"gl-v2-notice gl-v2-notice-compact is-info\"><i class=\"ph ph-info\" aria-hidden=\"true\"></i><span>Geen feestdagen en bouwverlof voor " + verlof + ": einde en deadline kunnen te vroeg staan. Vul ze in bij <b>Instellingen › Verlofdagen</b>.</span></div>" : "");
        }
        ok.disabled = imp.bezig || s === 0 || (s === 3 && imp.doel === "nieuw" && false);
    }

    function impVolgende() {
        impFout("");
        if (imp.stap === 1) { imp.stap = impHeeftRes() ? 2 : 3; renderImp(); return; }
        if (imp.stap === 2) { imp.stap = 3; renderImp(); return; }
        if (imp.stap === 4) { var m = modal("gl-v2-pl-imp"); if (m) m.hide(); return; }
        if (imp.stap !== 3) return;

        var d = imp.data, nieuw = imp.doel === "nieuw";
        var opdracht = { uitvoerders: imp.koppelingen, rijen: d.rijen, nieuw: nieuw, startModus: imp.start, bestandStart: d.projectStart, modus: imp.modus };
        if (nieuw) {
            if (!imp.naam.trim()) { impFout("Geef de planning een naam."); return; }
            opdracht.naam = imp.naam.trim();
        }
        opdracht.eenheidIds = imp.eenheden;
        if (imp.start === "nieuw") {
            var sd = getDate("gl-v2-pl-imp-startdatum");
            if (!sd) { impFout("Kies de nieuwe startdatum."); return; }
            opdracht.startDatum = sd;
        }
        var run = function () {
            imp.bezig = true; renderImp();
            var huidig = impHuidig();
            var klaar = send({ type: "importeren", planningId: nieuw || !huidig ? 0 : huidig.id, import: opdracht }, {
                silent: true,
                onError: function (f) { imp.bezig = false; renderImp(); impFout(f || "De import is niet gelukt."); },
                after: function (res) {
                    imp.bezig = false;
                    var n = d.aantalTaken + d.aantalMijlpalen;
                    var plan = (res.staat.planningen || []).filter(function (p) { return p.id === res.staat.actiefPlanningId; })[0];
                    var res2 = d.resources || [], metU = 0, inNot = 0;
                    res2.forEach(function (x) { if (imp.koppelingen[x.naam] != null) metU += x.aantalTaken; else inNot += x.aantalTaken; });
                    var namen = imp.eenheden.map(function (id) { var e = (state.eenheden || []).filter(function (x) { return x.id === id; })[0]; return e ? e.naam : ""; }).filter(Boolean);
                    imp.resultaat = {
                        titel: "Planning “" + (plan ? plan.naam : (opdracht.naam || "")) + "” is geïmporteerd",
                        tekst: (nieuw && namen.length ? "Geldt voor " + namen.slice(0, 3).join(", ") + (namen.length > 3 ? " en " + (namen.length - 3) + " andere" : "") + " · " : "") + (res.staat.kop && res.staat.kop.start ? "start " + fmtFull(res.staat.kop.start) : n + (n === 1 ? " taak" : " taken") + " geïmporteerd"),
                        metUitvoerder: metU, inNotitie: inNot,
                        waarschuwingen: res.waarschuwingen || []
                    };
                    imp.stap = 4; renderImp();
                }
            });
            // Een conflict (iemand wijzigde de planning intussen) of een fout laat de knop anders vergrendeld staan.
            if (klaar && klaar.then) klaar.then(function (gelukt) { if (!gelukt && imp.bezig) { imp.bezig = false; renderImp(); } });
        };
        if (!nieuw && imp.modus === "vervangen" && window.GlV2Bevestig) {
            var p = impHuidig();
            window.GlV2Bevestig({ title: "Huidige planning vervangen?", desc: "De fases en taken van " + (p ? p.naam : "deze planning") + " worden vervangen door de import. Dit kan je niet ongedaan maken.", ok: "Vervangen", tone: "danger", icon: "ph-arrows-clockwise" }).then(function (ok) { if (ok) run(); });
        } else run();
    }

    (function bedraadImport() {
        var drop = $("gl-v2-pl-imp-drop"), file = $("gl-v2-pl-imp-file"), el = $("gl-v2-pl-imp");
        if (!drop || !file || !el) return;
        $("gl-v2-pl-imp-kies").addEventListener("click", function () { file.click(); });
        file.addEventListener("change", function () { if (file.files && file.files[0]) impBestandKiezen(file.files[0]); });
        drop.addEventListener("dragover", function (e) { e.preventDefault(); drop.classList.add("is-over"); });
        drop.addEventListener("dragleave", function () { drop.classList.remove("is-over"); });
        drop.addEventListener("drop", function (e) { e.preventDefault(); drop.classList.remove("is-over"); if (e.dataTransfer.files && e.dataTransfer.files[0]) impBestandKiezen(e.dataTransfer.files[0]); });
        el.querySelector("form").addEventListener("submit", function (e) { e.preventDefault(); if (!imp.bezig && imp.stap > 0) impVolgende(); });
        $("gl-v2-pl-imp-ok").addEventListener("click", function () { if (!imp.bezig) impVolgende(); });
        $("gl-v2-pl-imp-terug").addEventListener("click", function () { impFout(""); imp.stap = imp.stap === 3 && !impHeeftRes() ? 1 : Math.max(0, imp.stap - 1); if (imp.stap === 0) { imp.data = null; file.value = ""; } renderImp(); });
        $("gl-v2-pl-imp-nogeen").addEventListener("click", function () { var h = imp.doel; impReset(); imp.doel = h; file.value = ""; renderImp(); });
        $("gl-v2-pl-imp-inklap").addEventListener("click", function () {
            var fases = imp.data.rijen.filter(function (r) { return r.soort === "fase"; }), anyOpen = fases.some(function (r) { return !imp.dicht[r.wbs]; });
            fases.forEach(function (r) { if (anyOpen) imp.dicht[r.wbs] = true; else delete imp.dicht[r.wbs]; });
            renderImp();
        });
        $("gl-v2-pl-imp-w-wijzig").addEventListener("click", function () { imp.hoofdWijzig = true; renderImp(); });
        $("gl-v2-pl-imp-res-zoek").addEventListener("input", function (e) { imp.resZoek = e.target.value; renderImpRes(); });
        $("gl-v2-pl-imp-res-zoek").addEventListener("keydown", function (e) { if (e.key === "Enter") e.preventDefault(); });
        el.addEventListener("click", function (e) {
            if (e.target.closest("#gl-v2-pl-imp-ander")) { imp.stap = 0; imp.data = null; file.value = ""; renderImp(); return; }
            var f = e.target.closest("#gl-v2-pl-imp-filter [data-f]");
            if (f) { imp.filter = f.getAttribute("data-f"); renderImp(); return; }
            var rf = e.target.closest("#gl-v2-pl-imp-res-filter [data-rf]");
            if (rf) { imp.resFilter = rf.getAttribute("data-rf"); renderImpRes(); return; }
            var fs = e.target.closest("[data-fase]");
            if (fs) { var w = fs.getAttribute("data-fase"); if (imp.dicht[w]) delete imp.dicht[w]; else imp.dicht[w] = true; renderImp(); }
        });
        el.addEventListener("change", function (e) {
            var t = e.target;
            if (t.classList && t.classList.contains("gl-v2-pl-imp-rsel")) {
                var rr = (imp.data.resources || [])[parseInt(t.getAttribute("data-n"), 10)];
                if (rr) { if (t.value) imp.koppelingen[rr.naam] = parseInt(t.value, 10); else delete imp.koppelingen[rr.naam]; }
                impResTeller();   // de rij blijft staan tot je het filter of de zoekterm wijzigt
                return;
            }
            if (t.name === "gl-v2-pl-imp-doel") { imp.doel = t.value; imp.eenhedenAangepast = false; renderImp(); }
            else if (t.name === "gl-v2-pl-imp-modus") { imp.modus = t.value; renderImp(); }
            else if (t.name === "gl-v2-pl-imp-start") { imp.start = t.value; $("gl-v2-pl-imp-o-datum").hidden = imp.start !== "nieuw"; }
            else if (t.closest("#gl-v2-pl-imp-eenheden")) {
                imp.eenhedenAangepast = true;
                imp.eenheden = ekGekozen($("gl-v2-pl-imp-eenheden"));
                // Eén woning gekozen en de naam nog niet aangepast: de planning krijgt de naam van die woning.
                if (!imp.naamAangepast && imp.eenheden.length === 1) {
                    var een = (state.eenheden || []).filter(function (x) { return x.id === imp.eenheden[0]; })[0];
                    if (een) { imp.naam = een.naam; $("gl-v2-pl-imp-naam").value = imp.naam; }
                }
                var gk = imp.eenheden.map(function (id) { var e = (state.eenheden || []).filter(function (x) { return x.id === id; })[0]; return e ? ekKort(e.naam) : ""; }).filter(Boolean);
                $("gl-v2-pl-imp-een-help").innerHTML = "Alleen eenheden zonder andere planning staan in de lijst." + (gk.length ? " Gekozen: <b>" + esc(gk.slice(0, 6).join(", ")) + (gk.length > 6 ? " en " + (gk.length - 6) + " andere" : "") + "</b>" : "");
            }
        });
        $("gl-v2-pl-imp-naam").addEventListener("input", function (e) { imp.naam = e.target.value; imp.naamAangepast = true; });
    })();

    function openSjBewaar() {
        var p = actief(); if (!canSjabloon || !p) return;
        $("gl-v2-pl-sj-bewaar-fout").hidden = true;
        var fases = state.rijen.filter(function (r) { return r.soort === "fase" && r.niveau === 0; }).length, taken = state.rijen.filter(function (r) { return r.soort === "taak"; }).length;
        $("gl-v2-pl-sj-bewaar-uitleg").innerHTML = "<b>" + esc(p.naam) + "</b><span class=\"gl-v2-pl-sjt-chips\"><em>" + fases + (fases === 1 ? " fase" : " fases") + "</em><em>" + taken + (taken === 1 ? " taak" : " taken") + "</em><em>" + dagen((state.kop || {}).duurWerkdagen || 0) + "</em></span><p>Fases, taken, duur en voorgangers worden bewaard. Voorgangers uit een andere planning gaan niet mee.</p>";
        $("gl-v2-pl-sj-naam").value = (p.isHoofd ? "" : p.naam + " · ") + $("gl-v2-pl-empty-title").getAttribute("data-project"); $("gl-v2-pl-sj-besch").value = "";
        var m = modal("gl-v2-pl-sj-bewaar"); if (m) { m.show(); window.setTimeout(function () { $("gl-v2-pl-sj-naam").focus(); $("gl-v2-pl-sj-naam").select(); }, 300); }
    }
    $("gl-v2-pl-sj-bewaar").querySelector("form").addEventListener("submit", function (e) {
        e.preventDefault();
        var fout = $("gl-v2-pl-sj-bewaar-fout"); fout.hidden = true;
        var naam = $("gl-v2-pl-sj-naam").value.trim();
        if (!naam) { fout.textContent = "Geef het sjabloon een naam."; fout.hidden = false; return; }
        $("gl-v2-pl-sj-bewaar-ok").disabled = true;
        postJson(cfg.sjabloonBewaarUrl, { planningId: state.actiefPlanningId || 0, naam: naam, beschrijving: $("gl-v2-pl-sj-besch").value.trim() }).then(function (res) {
            $("gl-v2-pl-sj-bewaar-ok").disabled = false;
            if (!res.ok) { fout.textContent = res.fout || "Het sjabloon is niet bewaard."; fout.hidden = false; return; }
            var m = modal("gl-v2-pl-sj-bewaar"); if (m) m.hide();
            herlaadStaat();
            toast("success", "Sjabloon bewaard", res.blokken + (res.blokken === 1 ? " blok" : " blokken") + ", " + res.taken + (res.taken === 1 ? " taak" : " taken") + (res.overgeslagen ? ". " + res.overgeslagen + " voorganger(s) uit een andere planning zijn niet meegenomen." : "."));
        }).catch(function (err) { $("gl-v2-pl-sj-bewaar-ok").disabled = false; fout.textContent = err.message; fout.hidden = false; });
    });
    $("gl-v2-pl-tabs").addEventListener("click", function (e) {
        if (e.target.closest(".js-pl-sj-toepas")) openSjToepas();
        if (e.target.closest(".js-pl-pj")) openPj();
        else if (e.target.closest(".js-pl-sj-bewaar")) openSjBewaar();
    });

    function updateBeperkingVeld() { showField("gl-v2-pl-f-bepdatum", getSelect("gl-v2-pl-f-bep") !== "0" && getSelect("gl-v2-pl-f-bep") !== ""); }
    function standaardVoorganger(faseId, naId, naSoort) {
        // Standaard: de taak erboven (de gekozen "na"-taak, anders de laatste taak in de fase)
        var kinderen = kinderenVan(faseId).filter(function (r) { return r.soort === "taak"; });
        if (naId && naSoort === "taak") { var r0 = rowByKey("t" + naId); return r0 ? r0.wbs : ""; }
        return kinderen.length ? kinderen[kinderen.length - 1].wbs : "";
    }

    // ── Koppeling met een trajectmijlpaal (optioneel; de mijlpaal in het Traject volgt dan de planning) ──
    function trajItems(sleutel) {
        return (state.trajectMijlpalen || []).map(function (m) {
            var tekst = m.naam + (m.eenheidNaam ? " · " + m.eenheidNaam : "") + (m.faseNaam ? " · " + m.faseNaam : "");
            if (m.gekoppeldAanSleutel && m.gekoppeldAanSleutel !== sleutel) tekst += " (nu aan " + m.gekoppeldAanTekst + ")";
            return { value: String(m.id), text: tekst };
        });
    }
    function trajHuidig(sleutel) {
        var m = (state.trajectMijlpalen || []).filter(function (x) { return x.gekoppeldAanSleutel === sleutel; })[0];
        return m ? m.id : null;
    }
    // Toont de keuzelijst in het paneel (enkel bij bewerken, met Traject-schrijfrecht en als er trajectmijlpalen zijn)
    function toonTraj(wrapId, selectId, sleutel) {
        var wrap = $(wrapId), items = trajItems(sleutel);
        var aan = !!sleutel && canLink && items.length > 0;
        wrap.hidden = !aan;
        if (panel) panel.trajOud = aan ? trajHuidig(sleutel) : null;
        if (aan) setSelect(selectId, items, panel.trajOud != null ? String(panel.trajOud) : "", "Geen koppeling");
    }
    // Wat moet na het bewaren nog gekoppeld worden? null = niets veranderd of niet toegestaan.
    function koppelKeuze() {
        if (!panel || !panel.key) return null;
        var fase = panel.mode === "fase-bewerken";
        var wrap = $(fase ? "gl-v2-pl-wrap-trajf" : "gl-v2-pl-wrap-traj");
        if (!canLink || wrap.hidden) return null;
        var v = getSelect(fase ? "gl-v2-pl-f-trajf" : "gl-v2-pl-f-traj");
        var nieuw = v ? parseInt(v, 10) : null;
        if (nieuw === (panel.trajOud == null ? null : panel.trajOud)) return null;
        return { soort: fase ? "fase" : "taak", id: panel.id, mijlpaalId: nieuw, vorigeMijlpaalId: panel.trajOud == null ? null : panel.trajOud };
    }
    function koppelNa(kz) {
        if (!kz) return;
        fetch(cfg.koppelUrl, {
            method: "POST", credentials: "same-origin",
            headers: { "Content-Type": "application/json", "RequestVerificationToken": token(), "X-Requested-With": "XMLHttpRequest" },
            body: JSON.stringify(Object.assign({ planningId: state.actiefPlanningId || 0 }, kz))
        }).then(function (r) {
            if (r.status === 403) throw new Error("Je hebt geen schrijfrecht op het Traject.");
            if (!r.ok) throw new Error("Koppelen mislukt. Probeer het zo opnieuw.");
            return r.json();
        }).then(function (res) {
            if (!res.ok) { toonFout("Koppelen mislukt", res.fout || "De koppeling is niet bewaard."); return; }
            state = res.staat; render();
            toast("success", kz.mijlpaalId ? "Mijlpaal gekoppeld" : "Koppeling weggehaald", kz.mijlpaalId ? "De mijlpaal in het Traject volgt nu de planning." : "De mijlpaal in het Traject volgt de planning niet meer.");
        }).catch(function (e) { toonFout("Koppelen mislukt", e.message || "Controleer je verbinding en probeer opnieuw."); });
    }

    // ── Koppeling met een betalingsschijf: de eenheden van deze planning bereiken de schijf zodra de taak of fase klaar is ──
    function schijfItems(sleutel) {
        return (state.schijfOpties || []).map(function (o) {
            var tekst = o.tekst;
            if (o.gekoppeldAanSleutel && o.gekoppeldAanSleutel !== sleutel) tekst += " (nu aan " + o.gekoppeldAanTekst + ")";
            return { value: String(o.stageId), text: tekst };
        });
    }
    function schijfHuidig(sleutel) {
        return (state.schijfOpties || []).filter(function (x) { return x.gekoppeldAanSleutel === sleutel; }).map(function (x) { return x.stageId; });
    }
    // Meerdere schijven per taak of fase: een lijst met vinkjes en een zoekveld
    function toonSchijf(wrapId, sleutel) {
        var wrap = $(wrapId), items = schijfItems(sleutel), lijst = $(wrapId + "-lijst"), zoek = $(wrapId + "-zoek");
        // Altijd tonen (behalve in de globale weergave), ook zonder schijven, zodat duidelijk is waarom er niets te kiezen valt
        wrap.hidden = !sleutel || state.actiefPlanningId === GLOBAAL;
        var huidig = items.length ? schijfHuidig(sleutel) : [];
        if (panel) panel.schijfOud = huidig;
        zoek.value = ""; zoek.disabled = !items.length;
        $(wrapId + "-kies").hidden = true;
        if (wrap.hidden) { lijst.innerHTML = ""; return; }
        lijst.innerHTML = items.map(function (it) {
            var aan = huidig.indexOf(parseInt(it.value, 10)) >= 0;
            return "<label class=\"gl-v2-pl-een\" data-zoek=\"" + esc(it.text.toLowerCase()) + "\"><input type=\"checkbox\" value=\"" + it.value + "\"" + (aan ? " checked" : "") + " /><span>" + esc(it.text) + "</span></label>";
        }).join("");
        var r = rowByKey(sleutel); wrap.setAttribute("data-naam", r ? r.naam : "");
        schijfChips(wrapId);
    }
    // "Groep · 11. Bij het plaatsen van de chape (5 %)" → stukken voor een chip
    function schijfDelen(tekst) {
        var m = tekst.match(/^(.*?) · (\d+)\. (.*) \(([\d.,]+) %\)(?: \(nu aan (.*)\))?$/);
        return m ? { groep: m[1], nr: m[2], naam: m[3], pct: m[4], elders: m[5] || "" } : { groep: "", nr: "", naam: tekst, pct: "", elders: "" };
    }
    var SCHIJF_VULWOORDEN = /^(plaatsen|plaatsing|leggen|werken|bij|het|van|de|gieten|op|en|der|voor)$/;
    function schijfVoorstel(naam, items) {
        var woorden = String(naam || "").toLowerCase().split(/[^a-zà-ÿ0-9]+/).filter(Boolean);
        var best = null, score = 0;
        items.forEach(function (it) {
            var d = schijfDelen(it.text); if (d.elders) return;
            var in_ = d.naam.toLowerCase().split(/[^a-zà-ÿ0-9]+/), s = 0, echt = false;
            woorden.forEach(function (w) { if (in_.indexOf(w) >= 0) { s++; if (!SCHIJF_VULWOORDEN.test(w) && w.length > 2) echt = true; } });
            if (echt && s > score) { best = it; score = s; }
        });
        return best;
    }
    function schijfChips(wrapId) {
        var host = $(wrapId + "-chips"), lijst = $(wrapId + "-lijst"), open = !$(wrapId + "-kies").hidden;
        var items = Array.prototype.map.call(lijst.querySelectorAll("input"), function (i) { return { value: i.value, text: i.parentNode.querySelector("span").textContent, aan: i.checked }; });
        if (!items.length) { host.className = "gl-v2-pl-schijfchips is-geen"; host.innerHTML = "<span class=\"gl-v2-field-help\">Geen schijven: de eenheden van deze planning hebben geen betalingsgroep.</span>"; return; }
        var aan = items.filter(function (i) { return i.aan; });
        var plus = "<button type=\"button\" class=\"gl-v2-pl-vadd\" data-skies aria-expanded=\"" + open + "\"><i class=\"ph ph-plus\" aria-hidden=\"true\"></i>Schijf</button>";
        if (!aan.length) {
            var v = schijfVoorstel($(wrapId).getAttribute("data-naam"), items), d = v ? schijfDelen(v.text) : null;
            host.className = "gl-v2-pl-schijfchips is-leeg";
            host.innerHTML = "<span class=\"gl-v2-pl-schijfleeg\"><b>Nog geen schijf</b>" + (d ? "<small>Past bij de naam: <b>" + esc(d.nr + ". " + d.naam) + "</b> (" + esc(d.groep) + ", " + esc(d.pct) + " %)</small>" : "") + "</span>" +
                (v ? "<button type=\"button\" class=\"gl-v2-btn gl-v2-btn-secondary\" data-svoorstel=\"" + v.value + "\"><i class=\"ph ph-link\" aria-hidden=\"true\"></i>Koppelen</button>" : "") + plus;
            return;
        }
        host.className = "gl-v2-pl-schijfchips";
        host.innerHTML = aan.map(function (it) {
            var d = schijfDelen(it.text);
            return "<span class=\"gl-v2-pl-vchip\" title=\"" + esc(it.text) + "\"><span><code>" + esc(d.nr) + "</code><span>" + esc((d.groep ? d.groep + " · " : "") + d.naam) + "</span>" + (d.pct ? "<em>" + esc(d.pct) + " %</em>" : "") + "</span><button type=\"button\" data-sweg=\"" + it.value + "\" aria-label=\"" + esc(d.naam + " loskoppelen") + "\"><i class=\"ph ph-x\" aria-hidden=\"true\"></i></button></span>";
        }).join("") + plus;
    }
    ["gl-v2-pl-wrap-schijf", "gl-v2-pl-wrap-schijff"].forEach(function (id) {
        function zet(v, aan) { var i = $(id + "-lijst").querySelector("input[value=\"" + v + "\"]"); if (i) i.checked = aan; schijfChips(id); }
        $(id + "-chips").addEventListener("click", function (e) {
            var t;
            if ((t = e.target.closest("[data-sweg]"))) zet(t.getAttribute("data-sweg"), false);
            else if ((t = e.target.closest("[data-svoorstel]"))) zet(t.getAttribute("data-svoorstel"), true);
            else if (e.target.closest("[data-skies]")) { var k = $(id + "-kies"); k.hidden = !k.hidden; schijfChips(id); if (!k.hidden) $(id + "-zoek").focus(); }
        });
        $(id + "-lijst").addEventListener("change", function () { schijfChips(id); });
        $(id + "-zoek").addEventListener("keydown", function (e) { if (e.key === "Escape") { e.stopPropagation(); $(id + "-kies").hidden = true; schijfChips(id); } });
    });
    function schijfZoek(wrapId) {
        var q = $(wrapId + "-zoek").value.trim().toLowerCase(), n = 0, lijst = $(wrapId + "-lijst");
        Array.prototype.forEach.call(lijst.querySelectorAll(".gl-v2-pl-een"), function (l) {
            var toon = !q || (l.getAttribute("data-zoek") || "").indexOf(q) >= 0;
            l.hidden = !toon; if (toon) n++;
        });
        var leeg = lijst.querySelector(".gl-v2-pl-zoek-leeg");
        if (!n && q && !leeg) { var s = document.createElement("span"); s.className = "gl-v2-field-help gl-v2-pl-zoek-leeg"; s.style.padding = "8px 12px"; s.textContent = "Geen schijf gevonden."; lijst.appendChild(s); }
        else if ((n || !q) && leeg) leeg.remove();
    }
    ["gl-v2-pl-wrap-schijf", "gl-v2-pl-wrap-schijff"].forEach(function (id) {
        $(id + "-zoek").addEventListener("input", function () { schijfZoek(id); });
        $(id + "-zoek").addEventListener("keydown", function (e) { if (e.key === "Enter") e.preventDefault(); });
    });
    function schijfKeuze() {
        if (!panel || !panel.key) return null;
        var fase = panel.mode === "fase-bewerken";
        var wrapId = fase ? "gl-v2-pl-wrap-schijff" : "gl-v2-pl-wrap-schijf";
        if ($(wrapId).hidden) return null;
        var nu = Array.prototype.map.call($(wrapId + "-lijst").querySelectorAll("input:checked"), function (i) { return parseInt(i.value, 10); });
        var oud = panel.schijfOud || [];
        var toe = nu.filter(function (x) { return oud.indexOf(x) < 0; }), weg = oud.filter(function (x) { return nu.indexOf(x) < 0; });
        if (!toe.length && !weg.length) return null;
        return { soort: fase ? "fase" : "taak", id: panel.id, toe: toe, weg: weg };
    }
    function schijfPost(url, body, ok) {
        return fetch(url, {
            method: "POST", credentials: "same-origin",
            headers: { "Content-Type": "application/json", "RequestVerificationToken": token(), "X-Requested-With": "XMLHttpRequest" },
            body: JSON.stringify(Object.assign({ planningId: state.actiefPlanningId || 0 }, body))
        }).then(function (r) {
            if (r.status === 403) throw new Error("Je hebt hiervoor geen schrijfrecht op de facturatie.");
            if (!r.ok) throw new Error("Dat lukte niet. Probeer het zo opnieuw.");
            return r.json();
        }).then(function (res) {
            if (!res.ok) { toonFout("Dat kan niet", res.fout || "De wijziging is niet bewaard."); return; }
            state = res.staat; render(); if (ok) ok();
        }).catch(function (e) { toonFout("Dat lukte niet", e.message || "Controleer je verbinding en probeer opnieuw."); });
    }
    // Eerst de schijf koppelen, daarna (in volgorde) de rest
    function schijfNa(sz, daarna) {
        if (!sz) { if (daarna) daarna(); return; }
        // Eerst de weggehaalde, dan de nieuwe koppelingen, na elkaar (elke oproep geeft de nieuwe staat terug)
        var stappen = sz.weg.map(function (s) { return { soort: sz.soort, id: sz.id, stageId: null, vorigeStageId: s }; })
            .concat(sz.toe.map(function (s) { return { soort: sz.soort, id: sz.id, stageId: s }; }));
        var keten = Promise.resolve();
        stappen.forEach(function (b) { keten = keten.then(function () { return schijfPost(cfg.schijfKoppelUrl, b); }); });
        keten.then(function () {
            if (sz.toe.length) toast("success", sz.toe.length === 1 ? "Schijf gekoppeld" : sz.toe.length + " schijven gekoppeld", "Je krijgt de vraag om de schijf te markeren zodra dit klaar is.");
            else toast("success", sz.weg.length === 1 ? "Koppeling weggehaald" : "Koppelingen weggehaald", "De schijf hangt niet meer aan deze plek.");
            if (daarna) daarna();
        });
    }
    // Dezelfde schijf in meerdere betalingsgroepen: één voor één markeren (elke aanroep levert een nieuwe staat op).
    function schijfMarkeerLijst(ids) {
        if (!ids.length) return;
        if (ids.length === 1) { schijfMarkeer(ids[0], false); return; }
        var totaal = 0;
        state.rijen.forEach(function (r) { (r.schijven || []).forEach(function (s) { if (ids.indexOf(s.stageId) >= 0) totaal += s.teMarkeren; }); });
        var rest = ids.slice();
        (function volgende() {
            var id = rest.shift();
            schijfPost(cfg.schijfMarkeerUrl, { stageId: id, terugzetten: false }, function () {
                if (rest.length) volgende();
                else toast("success", "Schijf bereikt", "Gemarkeerd voor " + totaal + (totaal === 1 ? " eenheid" : " eenheden") + ". De schijf is nu factureerbaar.");
            });
        })();
    }
    function schijfMarkeer(stageId, terugzetten) {
        var link = null;
        state.rijen.forEach(function (r) { (r.schijven || []).forEach(function (s) { if (s.stageId === stageId) link = s; }); });
        var n = link ? (terugzetten ? link.aantalBereikt : link.teMarkeren) : 0;
        schijfPost(cfg.schijfMarkeerUrl, { stageId: stageId, terugzetten: !!terugzetten }, function () {
            toast("success", terugzetten ? "Schijf teruggezet" : "Schijf bereikt", terugzetten ? "Gefactureerde eenheden blijven bereikt." : "Gemarkeerd voor " + n + (n === 1 ? " eenheid" : " eenheden") + ". De schijf is nu factureerbaar.");
        });
    }

    function openNieuwTaak(ctx) {
        if (!canWrite) return;
        ctx = ctx || {};
        var fases = faseItems();
        var sectieId = ctx.sectieId != null ? ctx.sectieId : (fases.length ? parseInt(fases[fases.length - 1].value, 10) : null);
        panel = { mode: "taak-nieuw", sectieId: sectieId, naId: ctx.naId || null, naSoort: ctx.naSoort || null, voorDirty: false };
        taakVorm(true);
        $("gl-v2-pl-info").hidden = true;
        $("gl-v2-pl-f-naam").value = ""; $("gl-v2-pl-f-duur").value = "1"; $("gl-v2-pl-f-notitie").value = "";
        setSelect("gl-v2-pl-f-fase", fases, sectieId != null ? String(sectieId) : "");
        showField("gl-v2-pl-f-fase", fases.length > 0);
        var plaatsWaarde = ctx.naId ? (ctx.naSoort === "fase" ? "f" : "t") + ctx.naId : "";
        $("gl-v2-pl-wrap-plaats").hidden = sectieId == null;
        if (sectieId != null) setSelect("gl-v2-pl-f-plaats", plaatsItems(sectieId), plaatsWaarde);
        zetVoor("gl-v2-pl-f-voor", sectieId != null ? standaardVoorganger(sectieId, ctx.naId, ctx.naSoort) : "");
        setSelect("gl-v2-pl-f-bep", BEPERKINGEN, "0"); setDate("gl-v2-pl-f-bepdatum", ""); updateBeperkingVeld();
        setDate("gl-v2-pl-f-deadline", "");
        $("gl-v2-pl-wrap-werkelijk").hidden = true;
        $("gl-v2-pl-wrap-traj").hidden = true; $("gl-v2-pl-wrap-schijf").hidden = true; // een nieuwe taak heeft nog geen id om aan te koppelen
        $("gl-v2-pl-wrap-estafette").hidden = true;
        proefPlan();
        setSelect("gl-v2-pl-f-wie", (state.gebruikers || []).map(function (g) { return { value: g.id, text: g.naam }; }), "", "Niemand");
        $("gl-v2-pl-panel-delete") && ($("gl-v2-pl-panel-delete").hidden = true);
        $("gl-v2-pl-panel-again").hidden = false;
        $("gl-v2-pl-panel-save").querySelector("span").textContent = "Toevoegen";
        showPanel("TAAK", "Nieuwe taak", "Een duur van 0 maakt er een mijlpaal van");
        zetUitvoerderSelect("gl-v2-pl-f-uitv", null, "Geen: volgt de fase");
    }

    function openNieuwFase(ctx) {
        if (!canWrite) return;
        ctx = ctx || {};
        panel = { mode: "fase-nieuw" };
        taakVorm(false);
        $("gl-v2-pl-info").hidden = true;
        $("gl-v2-pl-f-naam").value = "";
        var items = [{ value: "einde", text: "Als hoofdfase, achteraan" }];
        state.rijen.filter(function (r) { return r.soort === "fase"; }).forEach(function (r) {
            items.push({ value: "na:" + r.id, text: "Na " + r.wbs + " " + r.naam });
        });
        state.rijen.filter(function (r) { return r.soort === "fase"; }).forEach(function (r) {
            items.push({ value: "in:" + r.id, text: "Deelfase in " + r.wbs + " " + r.naam });
        });
        setSelect("gl-v2-pl-f-faseplaats", items, ctx.faseplaats || "einde");
        $("gl-v2-pl-wrap-faseplaats").hidden = false;
        $("gl-v2-pl-wrap-eerste").hidden = false;
        $("gl-v2-pl-f-eerste").value = ""; $("gl-v2-pl-f-eerste-duur").value = "1"; zetVoor("gl-v2-pl-f-startna", "");
        $("gl-v2-pl-wrap-trajf").hidden = true; $("gl-v2-pl-wrap-schijff").hidden = true;
        setSelect("gl-v2-pl-f-lot", (state.lots || []).map(function (g) { return { value: g.id, text: g.naam }; }), "", "Geen lot");
        $("gl-v2-pl-f-teltmee").checked = false; $("gl-v2-pl-f-teltmee").disabled = true;
        $("gl-v2-pl-panel-delete") && ($("gl-v2-pl-panel-delete").hidden = true);
        $("gl-v2-pl-panel-again").hidden = true;
        $("gl-v2-pl-panel-save").querySelector("span").textContent = "Fase toevoegen";
        showPanel("FASE", "Nieuwe fase", "Zoals een samenvattingstaak in MS Project");
    }

    // Estafette per taak: de schakelaar zet het voorstel (dezelfde taak in de vorige planning) in of uit het veld Voorgangers.
    function delenVan(tekst) { return (tekst || "").split(/[;,]/).map(function (x) { return x.trim(); }).filter(Boolean); }
    function sleutelVan(deel) { return deel.replace(/\s*:\s*/, ":").replace(/(FS|SS|FF|SF)?\s*([+-]\s*\d+)?\s*d?\s*$/i, "").toLowerCase(); }
    // Estafette: een keuzelijst met de andere plannings en chips voor wat al gekozen is (schaalt naar tientallen woningen).
    var estafetteVoorstellen = [];
    function estafetteStanden() {
        var gekozen = {}; delenVan($("gl-v2-pl-f-voor").value).forEach(function (d) { gekozen[sleutelVan(d)] = true; });
        var chips = "", opties = [];
        estafetteVoorstellen.forEach(function (v) {
            if (gekozen[v.verwijzing.toLowerCase()])
                chips += "<span class=\"gl-v2-pl-chip\">" + esc(v.planning) + "<button type=\"button\" data-ref=\"" + esc(v.verwijzing) + "\" aria-label=\"" + esc(v.planning) + " weghalen\"><i class=\"ph ph-x\" aria-hidden=\"true\"></i></button></span>";
            else opties.push({ value: v.verwijzing, text: v.planning });
        });
        $("gl-v2-pl-estafette-chips").innerHTML = chips;
        setSelect("gl-v2-pl-estafette-kies", opties, "");
        var kz = fieldOf("gl-v2-pl-estafette-kies"); if (kz) kz.hidden = opties.length === 0;
    }
    function updateEstafette(voorstellen) {
        estafetteVoorstellen = voorstellen || [];
        var wrap = $("gl-v2-pl-wrap-estafette");
        wrap.hidden = estafetteVoorstellen.length === 0;
        if (!wrap.hidden) estafetteStanden();
    }
    function estafetteZet(ref, aan) {
        var sl = ref.toLowerCase(), veld = $("gl-v2-pl-f-voor");
        var delen = delenVan(veld.value).filter(function (d) { return sleutelVan(d) !== sl; });
        if (aan) delen.push(ref);
        veld.value = delen.join("; ");
        if (panel) panel.voorDirty = true;
        estafetteStanden(); voorChips("gl-v2-pl-f-voor"); proefPlan();
    }
    $("gl-v2-pl-estafette-kies").addEventListener("change", function () { if (this.value) estafetteZet(this.value, true); });
    $("gl-v2-pl-estafette-chips").addEventListener("click", function (e) { var b = e.target.closest("button"); if (b) estafetteZet(b.getAttribute("data-ref"), false); });

    // ── Voorgangers (69g/69h): chips boven een verborgen tekstveld; de kiezer opent eronder. Het tekstveld ("5.1SS+3d; 6.2") blijft de bron. ──
    var kiesDoel = "gl-v2-pl-f-voor";
    function ontleed(deel) {
        var m = deel.match(/^(.*?)\s*(FS|SS|FF|SF)?\s*([+-]\s*\d+)?\s*d?$/i) || [deel, deel];
        return { ref: (m[1] || deel).trim(), type: (m[2] || "FS").toUpperCase(), wacht: m[3] ? parseInt(m[3].replace(/\s/g, ""), 10) : 0 };
    }
    function maakDeel(ref, type, wacht) { return ref + (wacht ? type + (wacht > 0 ? "+" : "") + wacht + "d" : type !== "FS" ? type : ""); }
    function keuzeVan(ref) { var sl = sleutelVan(ref); return (state.keuzes || []).filter(function (k) { return k.verwijzing.toLowerCase() === sl; })[0] || null; }
    function keuzeNaam(k) { return k.isEigen ? k.naam : k.planning + " · " + k.naam; }
    function zetVoor(id, waarde) { $(id).value = waarde || ""; voorChips(id); if (id === kiesDoel) sluitKies(); }
    function voorChips(id) {
        var host = $(id + "-chips"); if (!host) return;
        var delen = delenVan($(id).value), start = id === "gl-v2-pl-f-startna";
        host.innerHTML = delen.map(function (d, i) {
            var o = ontleed(d), k = keuzeVan(d), label = (o.type !== "FS" ? o.type : "") + (o.wacht ? (o.wacht > 0 ? "+" : "−") + Math.abs(o.wacht) + "d" : "");
            return "<span class=\"gl-v2-pl-vchip" + (k ? "" : " is-onbekend") + "\"><button type=\"button\" data-vchip=\"" + i + "\" title=\"Soort en wachttijd wijzigen\"><code>" + esc(k ? k.wbs : o.ref) + "</code>" + (k ? "<span>" + esc(keuzeNaam(k)) + "</span>" : "") + (label ? "<em>" + label + "</em>" : "") + "</button>" +
                "<button type=\"button\" data-vweg=\"" + i + "\" aria-label=\"" + esc((k ? k.wbs + " " + k.naam : o.ref) + " weghalen") + "\"><i class=\"ph ph-x\" aria-hidden=\"true\"></i></button></span>";
        }).join("") + "<button type=\"button\" class=\"gl-v2-pl-vadd\" data-vadd aria-expanded=\"" + (!$("gl-v2-pl-kies").hidden && kiesDoel === id) + "\" aria-controls=\"gl-v2-pl-kies\"><i class=\"ph ph-plus\" aria-hidden=\"true\"></i>" + (start ? "Kies een taak" : "Voorganger") + "</button>";
        if (!start) {
            var enkel = delen.length === 1 ? ontleed(delen[0]) : null;
            $("gl-v2-pl-f-voor-help").textContent = !delen.length ? (panel && panel.mode === "taak-nieuw" ? "Zonder voorganger start de taak op de eerste projectdag." : "Zonder voorganger. Voeg er een toe om de taak te laten wachten.")
                : (enkel && enkel.type === "FS" && !enkel.wacht ? "Begint na het einde (FS), zonder wachttijd. " : "") + "Klik op een voorganger om soort of wachttijd te wijzigen.";
        }
    }
    function voorGewijzigd(id) {
        if (panel && id === "gl-v2-pl-f-voor") { panel.voorDirty = true; estafetteStanden(); }
        voorChips(id); proefPlan();
    }
    function sluitKies() {
        var k = $("gl-v2-pl-kies"); if (!k || k.hidden) return;
        k.hidden = true;
        var b = $(kiesDoel + "-chips").querySelector("[data-vadd]"); if (b) b.setAttribute("aria-expanded", "false");
    }
    function openKies(id) {
        var k = $("gl-v2-pl-kies"), zelfde = !k.hidden && kiesDoel === id;
        sluitKies(); if (zelfde) return;
        kiesDoel = id;
        var chips = $(id + "-chips"); chips.parentNode.insertBefore(k, chips.nextSibling);
        k.hidden = false; chips.querySelector("[data-vadd]").setAttribute("aria-expanded", "true");
        $("gl-v2-pl-kies-zoek").value = ""; $("gl-v2-pl-kies-typveld").value = $(id).value; renderKies(); $("gl-v2-pl-kies-zoek").focus();
    }
    function renderKies() {
        var lijst = $("gl-v2-pl-kies-lijst"), q = $("gl-v2-pl-kies-zoek").value.trim().toLowerCase();
        var delen = delenVan($(kiesDoel).value), gekozen = {}; delen.forEach(function (d) { gekozen[sleutelVan(d)] = true; });
        var eigenId = panel && panel.mode === "taak-bewerken" ? panel.id : null;
        var scroll = lijst.scrollTop, html = "", groep = null, aantal = 0;
        var alle = (state.keuzes || []).filter(function (k) { return k.isEigen; }).concat((state.keuzes || []).filter(function (k) { return !k.isEigen; }));
        alle.forEach(function (k) {
            if (eigenId != null && k.taakId === eigenId) return;
            if (q && (keuzeNaam(k).toLowerCase().indexOf(q) < 0 && k.wbs.toLowerCase().indexOf(q) !== 0 && k.verwijzing.toLowerCase().indexOf(q) < 0)) return;
            var g = k.isEigen ? k.planning + " (deze planning)" : "Andere plannings";
            if (g !== groep) { groep = g; html += "<div class=\"gl-v2-pl-kies-groep\">" + esc(g) + "</div>"; }
            var aan = !!gekozen[k.verwijzing.toLowerCase()]; aantal++;
            html += "<button type=\"button\" class=\"gl-v2-pl-kies-item" + (aan ? " is-gekozen" : "") + (k.isFase ? " is-fase" : "") + "\" role=\"option\" aria-selected=\"" + aan + "\" data-ref=\"" + esc(k.verwijzing) + "\">" +
                "<span class=\"gl-v2-pl-kvink\" aria-hidden=\"true\">" + (aan ? "<i class=\"ph ph-check\"></i>" : "") + "</span>" +
                "<span class=\"gl-v2-pl-kies-wbs\">" + esc(k.wbs) + "</span>" +
                "<span class=\"gl-v2-pl-kies-naam\">" + esc(keuzeNaam(k)) + "</span>" +
                (k.isFase ? "<span class=\"gl-v2-pl-kies-fase\">fase</span>" : "") + "</button>";
        });
        lijst.innerHTML = aantal ? html : "<div class=\"gl-v2-pl-kies-leeg\">Niets gevonden.</div>";
        lijst.scrollTop = scroll;
        $("gl-v2-pl-kies-aantal").textContent = delen.length + " gekozen · Enter voegt toe";
    }
    function kiesWissel(ref) {
        var s = sleutelVan(ref), veld = $(kiesDoel), delen = delenVan(veld.value), had = delen.some(function (d) { return sleutelVan(d) === s; });
        delen = delen.filter(function (d) { return sleutelVan(d) !== s; });
        if (!had) delen.push(ref);
        veld.value = delen.join("; "); $("gl-v2-pl-kies-typveld").value = veld.value;
        voorGewijzigd(kiesDoel); renderKies();
    }
    $("gl-v2-pl-form").addEventListener("click", function (e) {
        var host = e.target.closest("[data-voor]"); if (!host) return;
        var id = host.getAttribute("data-voor"), t;
        if (e.target.closest("[data-vadd]")) { openKies(id); return; }
        if ((t = e.target.closest("[data-vweg]"))) {
            var delen = delenVan($(id).value); delen.splice(+t.getAttribute("data-vweg"), 1); $(id).value = delen.join("; ");
            voorGewijzigd(id); if (!$("gl-v2-pl-kies").hidden && kiesDoel === id) { $("gl-v2-pl-kies-typveld").value = $(id).value; renderKies(); }
            var b = host.querySelector("[data-vadd]"); if (b) b.focus(); return;
        }
        if ((t = e.target.closest("[data-vchip]"))) openVoorLokaal(id, +t.getAttribute("data-vchip"));
    });
    $("gl-v2-pl-kies-zoek").addEventListener("input", renderKies);
    $("gl-v2-pl-kies-zoek").addEventListener("keydown", function (e) {
        if (e.key === "Escape") { e.stopPropagation(); sluitKies(); }
        else if (e.key === "Enter") { e.preventDefault(); var eerste = $("gl-v2-pl-kies-lijst").querySelector(".gl-v2-pl-kies-item"); if (eerste) kiesWissel(eerste.getAttribute("data-ref")); }
    });
    $("gl-v2-pl-kies-typveld").addEventListener("input", function () { $(kiesDoel).value = this.value; voorGewijzigd(kiesDoel); renderKies(); });
    $("gl-v2-pl-kies-typveld").addEventListener("keydown", function (e) { if (e.key === "Enter") { e.preventDefault(); sluitKies(); } else if (e.key === "Escape") { e.stopPropagation(); sluitKies(); } });
    $("gl-v2-pl-kies-klaar").addEventListener("click", function () { var id = kiesDoel; sluitKies(); var b = $(id + "-chips").querySelector("[data-vadd]"); if (b) b.focus(); });
    $("gl-v2-pl-kies-lijst").addEventListener("click", function (e) { var b = e.target.closest(".gl-v2-pl-kies-item"); if (b) kiesWissel(b.getAttribute("data-ref")); });

    // ── Voortgang als vijf knoppen; een andere waarde (bv. 30 %) krijgt er een eigen knop bij ──
    function pctKnoppen() {
        var v = parseInt($("gl-v2-pl-f-pct").value, 10) || 0, l = [0, 25, 50, 75, 100];
        if (l.indexOf(v) < 0) { l.push(v); l.sort(function (a, b) { return a - b; }); }
        $("gl-v2-pl-f-pct-knoppen").innerHTML = l.map(function (p) { return "<button type=\"button\" data-pct=\"" + p + "\" aria-pressed=\"" + (p === v) + "\">" + p + " %</button>"; }).join("");
    }
    $("gl-v2-pl-f-pct-knoppen").addEventListener("click", function (e) {
        var b = e.target.closest("[data-pct]"); if (!b) return;
        $("gl-v2-pl-f-pct").value = b.getAttribute("data-pct"); pctKnoppen();
        var nu = $("gl-v2-pl-f-pct-knoppen").querySelector("[aria-pressed=true]"); if (nu) nu.focus();
    });

    // ── Nieuwe taak: wat gebeurt er als je ze toevoegt (enkel doorgerekend op de server, niets bewaard) ──
    var proefNr = 0, proefTimer = null;
    function proefPlan() {
        window.clearTimeout(proefTimer);
        if (!panel || panel.mode !== "taak-nieuw" || !state.proefKan) return;
        proefTimer = window.setTimeout(proefDoe, 600);
    }
    function proefDoe() {
        if (!panel || panel.mode !== "taak-nieuw") return;
        var v = verzamelTaakVelden(true), nr = ++proefNr, vak = $("gl-v2-pl-gevolg");
        if (isNaN(v.duur) || v.duur < 0 || (v.beperking && !v.beperkingDatum)) { vak.hidden = true; return; }
        v.naam = v.naam || "Nieuwe taak";
        proef({ type: "taakToevoegen", sectieId: panel.sectieId, naId: panel.naId, naSoort: panel.naSoort, velden: v }).then(function (res) {
            if (nr !== proefNr || !panel || panel.mode !== "taak-nieuw") return;
            var bestaand = {}; state.rijen.forEach(function (r) { bestaand[r.sleutel] = true; });
            var n = res && res.ok && res.staat.rijen.filter(function (r) { return r.soort === "taak" && !bestaand[r.sleutel]; })[0];
            if (!n) { vak.hidden = true; return; }
            var d = res.eindeDelta || 0, m = (res.staat.kop || {}).marge;
            vak.querySelector("span").innerHTML = "Wordt <b>" + esc(n.wbs) + "</b> · " + fmtFull(n.start) + " → " + fmtFull(n.einde) + ". " +
                (d ? "De planning eindigt " + dagen(Math.abs(d)) + (d > 0 ? " later" : " vroeger") : "Het einde van de planning verandert niet") +
                (d && m != null ? "; " + (m >= 0 ? "de marge op de deadline wordt " + dagen(m) : "ze valt dan " + dagen(-m) + " na de deadline") : "") + ".";
            vak.hidden = false;
        });
    }
    // Eén opdracht enkel laten doorrekenen. Nooit zonder de vlag van de server: een oudere server zou de opdracht gewoon bewaren.
    function proef(cmd) {
        if (!state.proefKan) return Promise.resolve(null);
        cmd.proef = true; cmd.versie = state.versie || 0; if (cmd.planningId === undefined) cmd.planningId = state.actiefPlanningId || 0;
        return postJson(cfg.commandoUrl, cmd).catch(function () { return null; });
    }
    ["input", "change"].forEach(function (soort) { $("gl-v2-pl-form").addEventListener(soort, function (e) { if (!e.target.closest(".gl-v2-pl-kies")) proefPlan(); }); });

    function openEdit(key) {
        var r = rowByKey(key); if (!r || !canWrite) return;
        if (r.soort === "fase") return openEditFase(r);
        panel = { mode: "taak-bewerken", key: key, id: r.id };
        taakVorm(true);
        $("gl-v2-pl-f-naam").value = r.naam; $("gl-v2-pl-f-duur").value = r.duur; $("gl-v2-pl-f-notitie").value = r.notitie || "";
        var fases = faseItems(); panel.faseOud = r.ouderFaseId;
        setSelect("gl-v2-pl-f-fase", fases, r.ouderFaseId != null ? String(r.ouderFaseId) : "");
        showField("gl-v2-pl-f-fase", fases.length > 0 && r.ouderFaseId != null);
        $("gl-v2-pl-wrap-plaats").hidden = true;
        zetVoor("gl-v2-pl-f-voor", r.voorgangers || "");
        updateEstafette(r.estafetteVoorstellen);
        setSelect("gl-v2-pl-f-bep", BEPERKINGEN, String(r.beperking || 0)); setDate("gl-v2-pl-f-bepdatum", r.beperkingDatum); updateBeperkingVeld();
        setDate("gl-v2-pl-f-deadline", r.deadline);
        $("gl-v2-pl-wrap-werkelijk").hidden = false; setDate("gl-v2-pl-f-wstart", r.werkelijkStart); setDate("gl-v2-pl-f-weinde", r.werkelijkEinde);
        $("gl-v2-pl-f-pct").value = r.voortgang; pctKnoppen();
        setSelect("gl-v2-pl-f-wie", (state.gebruikers || []).map(function (g) { return { value: g.id, text: g.naam }; }), r.verantwoordelijkeId || "", "Niemand");
        zetUitvoerderSelect("gl-v2-pl-f-uitv", r.uitvoerderId, r.uitvoerderGeerfd && r.uitvoerderNaam ? "Van de fase: " + r.uitvoerderNaam : "Geen");
        toonTraj("gl-v2-pl-wrap-traj", "gl-v2-pl-f-traj", key);
        toonSchijf("gl-v2-pl-wrap-schijf", key);

        var chips = "";
        if (r.speling != null) chips += r.kritiek ? "<span class=\"gl-v2-pl-fchip is-crit\">kritiek pad · geen speling</span>" : "<span class=\"gl-v2-pl-fchip\">speling " + dagen(r.speling) + "</span>";
        if (r.bepalendeVoorganger) { var bv = state.rijen.filter(function (x) { return x.wbs === String(r.bepalendeVoorganger); })[0]; chips += "<span>start bepaald door <b>" + esc(r.bepalendeVoorganger + (bv ? " " + bv.naam : "")) + "</b></span>"; }
        var info = feitKop(r) + (chips ? "<span class=\"gl-v2-pl-fchips\">" + chips + "</span>" : "");
        if (r.basisEinde) info += "<span>Basisplanning: " + fmtFull(r.basisStart) + " tot " + fmtFull(r.basisEinde) + (r.afwijking ? " (" + (r.afwijking > 0 ? "+" : "−") + Math.abs(r.afwijking) + " d)" : "") + "</span>";
        (r.mijlpalen || []).forEach(function (m) { info += "<span>Bepaalt de streefdatum van mijlpaal <b>" + esc(m.naam) + "</b> in het traject</span>"; });
        (r.waarschuwingen || []).forEach(function (w) { info += "<span class=\"is-crit\">" + esc(w) + "</span>"; });
        var infoEl = $("gl-v2-pl-info"); infoEl.innerHTML = info; infoEl.hidden = false;

        var del = $("gl-v2-pl-panel-delete"); if (del) del.hidden = !canDelete;
        $("gl-v2-pl-panel-again").hidden = true;
        $("gl-v2-pl-panel-save").querySelector("span").textContent = "Opslaan";
        koppelKop();
        showPanel((r.isMijlpaal ? "MIJLPAAL · " : "TAAK · ") + r.wbs, r.naam, paneelSub());
    }

    function feitKop(r) { return "<span class=\"gl-v2-pl-feit\"><code>" + esc(r.wbs) + "</code><b>" + fmtFull(r.start) + " → " + fmtFull(r.einde) + (r.isMijlpaal ? "" : " · " + dagen(r.duur)) + "</b></span>"; }
    function openEditFase(r) {
        panel = { mode: "fase-bewerken", key: r.sleutel, id: r.id };
        taakVorm(false);
        $("gl-v2-pl-f-naam").value = r.naam;
        $("gl-v2-pl-wrap-faseplaats").hidden = true; $("gl-v2-pl-wrap-eerste").hidden = true;
        setSelect("gl-v2-pl-f-lot", (state.lots || []).map(function (g) { return { value: g.id, text: g.naam }; }), r.lotId != null ? String(r.lotId) : "", "Geen lot");
        $("gl-v2-pl-f-teltmee").checked = !!r.teltMee; $("gl-v2-pl-f-teltmee").disabled = r.lotId == null;
        zetUitvoerderSelect("gl-v2-pl-f-uitvf", r.uitvoerderId, r.uitvoerderGeerfd && r.uitvoerderNaam ? "Van de bovenliggende fase: " + r.uitvoerderNaam : "Geen");
        toonTraj("gl-v2-pl-wrap-trajf", "gl-v2-pl-f-trajf", r.sleutel);
        toonSchijf("gl-v2-pl-wrap-schijff", r.sleutel);
        var i0 = state.rijen.indexOf(r), nT = 0; for (var j = i0 + 1; j < state.rijen.length && state.rijen[j].niveau > r.niveau; j++) if (state.rijen[j].soort === "taak") nT++;
        var info = feitKop(r) + "<span class=\"gl-v2-pl-fchips\">" + (r.kritiek ? "<span class=\"gl-v2-pl-fchip is-crit\">kritiek pad</span>" : "") + "<span>" + nT + (nT === 1 ? " taak" : " taken") + " · " + r.voortgang + " % klaar</span></span>";
        (r.mijlpalen || []).forEach(function (m) { info += "<span>Bepaalt de streefdatum van mijlpaal <b>" + esc(m.naam) + "</b> in het traject</span>"; });
        var infoEl = $("gl-v2-pl-info"); infoEl.innerHTML = info; infoEl.hidden = false;
        var del = $("gl-v2-pl-panel-delete"); if (del) del.hidden = !canDelete;
        $("gl-v2-pl-panel-again").hidden = true;
        $("gl-v2-pl-panel-save").querySelector("span").textContent = "Opslaan";
        koppelKop();
        showPanel("FASE · " + r.wbs, r.naam, paneelSub());
    }

    // Afhankelijke velden in het paneel
    $("gl-v2-pl-f-fase").addEventListener("change", function () {
        if (!panel || panel.mode !== "taak-nieuw") return;
        var id = parseInt(this.value, 10); if (isNaN(id)) return;
        panel.sectieId = id; panel.naId = null; panel.naSoort = null;
        $("gl-v2-pl-wrap-plaats").hidden = false;
        setSelect("gl-v2-pl-f-plaats", plaatsItems(id), "");
        if (!panel.voorDirty) zetVoor("gl-v2-pl-f-voor", standaardVoorganger(id, null, null));
    });
    $("gl-v2-pl-f-plaats").addEventListener("change", function () {
        if (!panel || panel.mode !== "taak-nieuw") return;
        var v = this.value; panel.naId = v ? parseInt(v.slice(1), 10) : null; panel.naSoort = v ? (v[0] === "f" ? "fase" : "taak") : null;
        if (!panel.voorDirty) zetVoor("gl-v2-pl-f-voor", standaardVoorganger(panel.sectieId, panel.naId, panel.naSoort));
    });
    $("gl-v2-pl-f-bep").addEventListener("change", updateBeperkingVeld);
    $("gl-v2-pl-f-lot").addEventListener("change", function () {
        var heeft = !!this.value; var cb = $("gl-v2-pl-f-teltmee"); cb.disabled = !heeft; if (!heeft) cb.checked = false;
    });

    function verzamelTaakVelden(nieuw) {
        var v = {};
        v.naam = $("gl-v2-pl-f-naam").value.trim();
        v.duur = parseInt($("gl-v2-pl-f-duur").value, 10);
        v.voorgangers = $("gl-v2-pl-f-voor").value.trim();
        var bep = parseInt(getSelect("gl-v2-pl-f-bep") || "0", 10);
        v.beperking = bep; v.beperkingDatum = bep ? getDate("gl-v2-pl-f-bepdatum") : null;
        v.deadline = getDate("gl-v2-pl-f-deadline");
        v.verantwoordelijke = getSelect("gl-v2-pl-f-wie") || null;
        v.uitvoerder = getSelect("gl-v2-pl-f-uitv") ? parseInt(getSelect("gl-v2-pl-f-uitv"), 10) : null;
        v.notitie = $("gl-v2-pl-f-notitie").value.trim() || null;
        if (!nieuw) {
            v.werkelijkStart = getDate("gl-v2-pl-f-wstart");
            var we = getDate("gl-v2-pl-f-weinde");
            var pct = parseInt($("gl-v2-pl-f-pct").value, 10);
            var r = rowByKey(panel.key);
            // Werkelijk einde en voortgang hangen samen: het ingevulde einde wint, anders de voortgang
            if (we !== (r.werkelijkEinde || null)) v.werkelijkEinde = we;
            else if (!isNaN(pct) && pct !== r.voortgang) v.voortgang = pct;
        }
        return v;
    }

    function opslaan(again) {
        if (!panel) return;
        $("gl-v2-pl-form-error").hidden = true;
        var naam = $("gl-v2-pl-f-naam").value.trim();
        if (!naam) { formError("Geef een naam in."); $("gl-v2-pl-f-naam").focus(); return; }
        var onError = function (f) { formError(f || "De wijziging is niet bewaard."); };

        if (panel.mode === "taak-nieuw") {
            var v = verzamelTaakVelden(true);
            if (isNaN(v.duur) || v.duur < 0) { formError("De duur moet een aantal werkdagen zijn (0 of meer)."); return; }
            if (v.beperking && !v.beperkingDatum) { formError("Kies een datum bij de beperking."); return; }
            send({ type: "taakToevoegen", sectieId: panel.sectieId, naId: panel.naId, naSoort: panel.naSoort, velden: v }, {
                onError: onError,
                after: function (res) {
                    var nieuw = (res._nieuw || []).filter(function (r) { return r.soort === "taak"; })[0];
                    if (again && nieuw) {
                        panel.naId = nieuw.id; panel.naSoort = "taak"; panel.voorDirty = false;
                        setSelect("gl-v2-pl-f-plaats", plaatsItems(panel.sectieId), "t" + nieuw.id);
                        $("gl-v2-pl-f-naam").value = ""; zetVoor("gl-v2-pl-f-voor", nieuw.wbs); $("gl-v2-pl-f-duur").value = "1"; $("gl-v2-pl-f-notitie").value = ""; proefPlan();
                        $("gl-v2-pl-f-naam").focus();
                        toast("success", "Taak toegevoegd", nieuw.wbs + " " + nieuw.naam);
                    } else closePanel();
                }
            });
        } else if (panel.mode === "planning-nieuw" || panel.mode === "planning-bewerken") {
            var pv = { naam: naam, startDatum: getDate("gl-v2-pl-f-pstart") };
            // Hoofdplanning: enkel meesturen als de keuze gewijzigd is (anders blijft "alle eenheden zonder planning" gelden)
            if (!panel.isHoofd || (panel.eenhedenStart != null && gekozenEenheden().join(",") !== panel.eenhedenStart)) pv.eenheden = gekozenEenheden();
            if (panel.mode === "planning-nieuw") send({ type: "planningToevoegen", planningId: 0, velden: pv }, { onError: onError, after: closePanel });
            else send({ type: "planningWijzig", planningId: panel.id, velden: pv }, { onError: onError, after: closePanel });
        } else if (panel.mode === "taak-bewerken") {
            var w = verzamelTaakVelden(false);
            if (isNaN(w.duur) || w.duur < 0) { formError("De duur moet een aantal werkdagen zijn (0 of meer)."); return; }
            if (w.beperking && !w.beperkingDatum) { formError("Kies een datum bij de beperking."); return; }
            var kzTaak = koppelKeuze(), szTaak = schijfKeuze(), taakId = panel.id;
            var faseNieuw = parseInt(getSelect("gl-v2-pl-f-fase"), 10), verhuis = !isNaN(faseNieuw) && panel.faseOud != null && faseNieuw !== panel.faseOud;
            send({ type: "wijzig", soort: "taak", id: taakId, velden: w }, { onError: onError, after: function () {
                var rest = function () { schijfNa(szTaak, function () { koppelNa(kzTaak); }); };
                if (verhuis) send({ type: "verplaats", soort: "taak", id: taakId, actie: "naar", sectieId: faseNieuw }, { after: rest }); else rest();
                closePanel();
            } });
        } else if (panel.mode === "fase-nieuw") {
            var plaats = getSelect("gl-v2-pl-f-faseplaats") || "einde", cmd = { type: "faseToevoegen", velden: { naam: naam } };
            if (plaats.indexOf("in:") === 0) cmd.sectieId = parseInt(plaats.slice(3), 10);
            else if (plaats.indexOf("na:") === 0) { var na = rowByKey("f" + plaats.slice(3)); cmd.naId = na.id; cmd.naSoort = "fase"; cmd.sectieId = na.ouderFaseId; }
            var lot = getSelect("gl-v2-pl-f-lot");
            if (lot) { cmd.velden.lotId = parseInt(lot, 10); cmd.velden.teltMee = $("gl-v2-pl-f-teltmee").checked; }
            cmd.eersteTaakNaam = $("gl-v2-pl-f-eerste").value.trim();
            cmd.eersteTaakDuur = parseInt($("gl-v2-pl-f-eerste-duur").value, 10);
            if (isNaN(cmd.eersteTaakDuur)) cmd.eersteTaakDuur = 1;
            cmd.startNa = $("gl-v2-pl-f-startna").value.trim();
            send(cmd, { onError: onError, after: closePanel });
        } else if (panel.mode === "fase-bewerken") {
            var fv = { naam: naam, uitvoerder: getSelect("gl-v2-pl-f-uitvf") ? parseInt(getSelect("gl-v2-pl-f-uitvf"), 10) : null, lotId: getSelect("gl-v2-pl-f-lot") ? parseInt(getSelect("gl-v2-pl-f-lot"), 10) : null, teltMee: $("gl-v2-pl-f-teltmee").checked };
            var kzFase = koppelKeuze(), szFase = schijfKeuze();
            send({ type: "wijzig", soort: "fase", id: panel.id, velden: fv }, { onError: onError, after: function () { schijfNa(szFase, function () { koppelNa(kzFase); }); closePanel(); } });
        }
    }

    $("gl-v2-pl-form").addEventListener("submit", function (e) { e.preventDefault(); opslaan(false); });
    $("gl-v2-pl-panel-again").addEventListener("click", function () { opslaan(true); });
    $("gl-v2-pl-panel-cancel").addEventListener("click", closePanel);
    $("gl-v2-pl-panel-close").addEventListener("click", closePanel);
    $("gl-v2-pl-backdrop").addEventListener("click", closePanel);
    document.addEventListener("keydown", function (e) { if (e.key === "Escape" && panel && !(e.target.closest && e.target.closest(".modal")) && !document.querySelector(".gl-v2-select-panel.is-open, .modal.show")) closePanel(); });
    var delBtn = $("gl-v2-pl-panel-delete");
    if (delBtn) delBtn.addEventListener("click", function () {
        if (panel && panel.mode === "planning-bewerken") { var p = actief(); if (p && !p.isHoofd) vraagVerwijderPlanning(p); return; }
        if (panel && panel.key) { var r = rowByKey(panel.key); if (r) vraagVerwijder(r); }
    });

    // Knoppen in de kop en de lege staat
    document.addEventListener("click", function (e) {
        if (e.target.closest(".js-pl-add-taak")) { e.preventDefault(); openNieuwTaak({}); }
        else if (e.target.closest(".js-pl-add-fase")) { e.preventDefault(); openNieuwFase({}); }
    });

    // ══════════════════════════════════════════════════════════════════════════════════════════════════════════════
    // Gsm (design-handoff "CRM Mobiel" 64p–64r). Op een gsm geen Gantt maar drie weergaven uit dezelfde staat: Week (standaard), Lijst
    // en Tijdlijn; planningskeuze als één regel (blad), taakblad bij een tik, Meer-acties in de snelactiebalk. Het desktopdeel
    // (#gl-v2-pl-tabs/-kop/-card) blijft in de DOM maar is op gsm verborgen (CSS); alle wijzigingen lopen via dezelfde send().
    // ══════════════════════════════════════════════════════════════════════════════════════════════════════════════
    var M_DAG = ["zo", "ma", "di", "wo", "do", "vr", "za"];
    var M_DAGL = ["zondag", "maandag", "dinsdag", "woensdag", "donderdag", "vrijdag", "zaterdag"];
    var M_MND = ["jan", "feb", "mrt", "apr", "mei", "jun", "jul", "aug", "sep", "okt", "nov", "dec"];
    var M_MNDL = ["januari", "februari", "maart", "april", "mei", "juni", "juli", "augustus", "september", "oktober", "november", "december"];
    var mTlInit = false, mShift = 0, mTaskKey = null;

    function mDate(iso) { var p = iso.split("-"); return new Date(Date.UTC(+p[0], +p[1] - 1, +p[2])); }
    function mDag(iso) { return M_DAG[mDate(iso).getUTCDay()]; }
    function mDM(iso) { if (!iso) return "—"; var p = iso.split("-"); return p[2] + "/" + p[1]; }
    function mDMY(iso) { if (!iso) return "—"; var p = iso.split("-"); return p[2] + "/" + p[1] + "/" + p[0].slice(2); }
    function mNr(n, een, meer) { return n + " " + (n === 1 ? een : meer); }
    function mFaseVan(r) {
        if (!r.ouderFaseId) return null;
        for (var i = 0; i < state.rijen.length; i++) if (state.rijen[i].soort === "fase" && state.rijen[i].id === r.ouderFaseId) return state.rijen[i];
        return null;
    }
    function mVoorgangers(r) {
        var out = [];
        (r.voorgangerLinks || []).forEach(function (l) { var v = rowByKey("t" + l.taakId); if (v) out.push(v); });
        return out;
    }
    function mOpvolgers(r) {
        return state.rijen.filter(function (x) { return (x.voorgangerLinks || []).some(function (l) { return l.taakId === r.id && r.soort === "taak"; }); });
    }
    // Taken die nog open staan, in volgorde van start
    function mOpenTaken() {
        return state.rijen.filter(function (r) { return r.soort === "taak" && !r.afgerond && r.start && r.einde; })
            .sort(function (a, b) { return a.start < b.start ? -1 : a.start > b.start ? 1 : (a.wbs < b.wbs ? -1 : 1); });
    }
    function mTeLaat(r, today) { return !r.afgerond && r.einde && r.einde < today; }
    function mLaatDagen(r, today) { return werkdagenTot(isoN(r.einde) + 1, isoN(today)); }
    // Wie houdt deze taak tegen: de voorganger die nog niet klaar is en al loopt of te laat is (de laatst eindigende)
    function mBlokkeert(r, today) {
        var best = null;
        mVoorgangers(r).forEach(function (v) { if (!v.afgerond && v.start && v.start <= today && (!best || v.einde > best.einde)) best = v; });
        return best;
    }

    function mMetaHtml(r, today, soort) {
        var dur = r.isMijlpaal ? "mijlpaal" : r.duur + " d", delen = [];
        if (soort === "late") {
            var n = mLaatDagen(r, today);
            delen.push("<em class=\"is-red\">" + (n > 0 ? mNr(n, "werkdag", "werkdagen") + " te laat" : "te laat") + "</em>");
            delen.push(dur + " · " + mDM(r.start) + " → " + mDM(r.einde));
        } else if (soort === "today") {
            if (r.einde === today) delen.push("laatste dag · " + dur);
            else if (r.start === today) delen.push("start vandaag · " + dur);
            else delen.push(dur + " · tot " + mDM(r.einde));
        } else {
            var bl = mBlokkeert(r, today);
            if (bl) delen.push(dur + " · start na " + esc(bl.naam));
            else delen.push(!r.isMijlpaal && r.duur > 5 ? dur + " · tot " + mDM(r.einde) : dur);
        }
        return delen.join(" · ");
    }

    function mTaakRij(r, today, soort, metCheck) {
        var fase = mFaseVan(r), late = soort === "late";
        var datum = late ? "<small>" + mDag(r.einde) + "</small><b>" + mDM(r.einde) + "</b>" : "<small>" + mDag(r.start) + "</small><b>" + r.start.slice(8, 10) + "</b>";
        var meta = mMetaHtml(r, today, soort);
        return "<div class=\"gl-v2-pl-m-t is-" + soort + "\">" +
            "<button type=\"button\" class=\"gl-v2-pl-m-tmain js-gl-v2-menu-trigger\" data-pl-open=\"" + esc(r.sleutel) + "\" aria-haspopup=\"dialog\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-m-task\">" +
            "<span class=\"gl-v2-pl-m-d\">" + datum + "</span>" +
            "<span class=\"gl-v2-m-rt\"><b>" + esc(r.naam) + "</b>" + (fase ? "<small>" + esc(fase.naam) + "</small>" : "") + "<span class=\"gl-v2-pl-m-meta\">" + meta + "</span></span></button>" +
            (metCheck && canWrite ? "<button type=\"button\" class=\"gl-v2-pl-m-ck\" data-pl-tick=\"" + esc(r.sleutel) + "\" aria-label=\"Klaar markeren: " + esc(r.naam) + "\"><i></i></button>" : "") +
            "</div>";
    }
    function mGroep(cls, label, aantal, inhoud, attr) {
        return "<section class=\"gl-v2-m-card gl-v2-pl-m-list\"" + (attr || "") + "><div class=\"gl-v2-pl-m-g " + cls + "\"><span>" + label + "</span>" + (aantal != null ? "<i>" + aantal + "</i>" : "") + "</div>" + inhoud + "</section>";
    }

    // ── Week: kopkaart, bereikte schijven, dan te laat · vandaag · volgende week · daarna ──
    function mSomHtml() {
        var k = state.kop || {}, today = todayIso(), totaal = k.duurWerkdagen || 0, klaar = 0;
        if (k.start && totaal) {
            var s = isoN(k.start), t = isoN(today), e = k.einde ? isoN(k.einde) : t;
            klaar = t < s ? 0 : Math.min(totaal, werkdagenTot(s, Math.min(t, e)));
        }
        var pct = totaal > 0 ? Math.min(100, Math.round(klaar / totaal * 1000) / 10) : 0;
        var verlet = k.verletMeetellen === false ? "verlet uitgezet" : mNr(k.verletDagen || 0, "verletdag", "verletdagen");
        var regels = "";
        // deadline en marge staan nu in de tegels hierboven
        if (k.basisOp) regels += "<span>Basisplanning " + esc(k.basisOp) + (k.basisAfwijking ? " · " + (k.basisAfwijking > 0 ? "+" : "−") + Math.abs(k.basisAfwijking) + " d" : "") + "</span>";
        var ontbreekt = "";
        if (canWriteBasis && cfg.projectEditUrl) {
            var vlag = "<i class=\"ph ph-flag-banner\" aria-hidden=\"true\"></i>";
            if (k.geenStartdatum) ontbreekt += "<a href=\"" + esc(cfg.projectEditUrl) + "\">" + vlag + "Aanvangsdatum instellen</a>";
            else if (!k.deadline) ontbreekt += "<a href=\"" + esc(cfg.projectEditUrl) + "\">" + vlag + "Deadline oplevering instellen</a>";
            if (k.geenWeerstation) ontbreekt += "<a href=\"" + esc(cfg.projectEditUrl) + "\"><i class=\"ph ph-cloud-rain\" aria-hidden=\"true\"></i>Weerstation kiezen</a>";
        }
        var wachtWeken = k.start && today < k.start ? Math.max(1, Math.ceil((isoN(k.start) - isoN(today)) / 7)) : 0;
        var pl = actief(), geldt = pl && !pl.global ? (pl.eenhedenTekst ? "Geldt voor " + pl.eenhedenTekst : (pl.isHoofd ? "Geldt voor het hele project" : "")) : "";
        var tegels = "<div class=\"gl-v2-pl-m-tg\"><span><small>DUUR</small><b>" + totaal + " wd</b></span>" +
            (k.deadline ? "<span><small>DEADLINE</small><b>" + mDMY(k.deadline) + "</b></span>" : "") +
            (k.marge != null ? "<span class=\"" + (k.marge < 0 ? "is-red" : "is-ok") + "\"><small>MARGE</small><b>" + (k.marge < 0 ? "−" : "") + Math.abs(k.marge) + " wd</b></span>" : "") + "</div>";
        var geldtRegel = (geldt || wachtWeken) ? "<div class=\"gl-v2-pl-m-geldt\">" + [geldt, wachtWeken ? "de werf start over " + wachtWeken + (wachtWeken === 1 ? " week" : " weken") : ""].filter(Boolean).join(" · ") + "</div>" : "";
        return "<section class=\"gl-v2-m-card gl-v2-pl-m-sum\"><div class=\"gl-v2-pl-m-sh\"><b>Bouwplanning</b><span>" + fmtFull(k.start) + " → " + fmtFull(k.einde) + "</span></div>" + tegels +
            (wachtWeken ? "" : "<div><span class=\"gl-v2-pl-m-bar\" role=\"img\" aria-label=\"" + klaar + " van " + totaal + " werkdagen voorbij\"><i style=\"width:" + pct + "%\"></i><b style=\"left:" + pct + "%\"></b></span>" +
            "<div class=\"gl-v2-pl-m-pl\"><span><b>" + klaar + "</b> van " + totaal + " werkdagen</span><span>nog <b>" + Math.max(0, totaal - klaar) + "</b> · " + verlet + "</span></div></div>") + geldtRegel +
            (regels ? "<div class=\"gl-v2-pl-m-regels\">" + regels + "</div>" : "") +
            (ontbreekt ? "<div class=\"gl-v2-pl-m-miss\">" + ontbreekt + "</div>" : "") + "</section>";
    }
    function mSchijvenHtml() {
        if (!canWrite) return "";
        var h = "";
        state.rijen.forEach(function (r) {
            (r.schijven || []).forEach(function (s) {
                if (!s.klaarOmTeMarkeren) return;
                h += "<section class=\"gl-v2-m-card gl-v2-pl-m-schijf\"><span class=\"gl-v2-pl-m-si\"><i class=\"ph ph-seal-check\" aria-hidden=\"true\"></i></span>" +
                    "<span class=\"gl-v2-m-rt\"><span class=\"gl-v2-pl-m-sk\">SCHIJF BEREIKT</span><b>" + esc(s.naam) + (s.percentage ? " " + s.percentage + " %" : "") + "</b>" +
                    "<span class=\"gl-v2-pl-m-st\">" + esc(r.naam) + " is klaar · " + mNr(s.teMarkeren, "eenheid", "eenheden") + " te markeren" + (s.overgeslagen ? ", " + s.overgeslagen + " overgeslagen (niet verkocht of akte nog niet verleden)" : "") + "</span></span>" +
                    "<button type=\"button\" class=\"gl-v2-pl-m-mk\" data-pl-markeer=\"" + s.stageId + "\">Markeren</button></section>";
            });
        });
        return h;
    }
    function mWeekHtml() {
        var today = todayIso(), tN = isoN(today), dow = (new Date(tN * DAG).getUTCDay() + 6) % 7;
        var weekEinde = tN + (6 - dow), volgStart = weekEinde + 1, volgEinde = volgStart + 4, volgZo = weekEinde + 7;
        var taken = mOpenTaken(), laat = [], vandaag = [], dezeWeek = [], volgende = [], daarna = [];
        taken.forEach(function (r) {
            var s = isoN(r.start);
            if (mTeLaat(r, today)) laat.push(r);
            else if (r.start <= today) vandaag.push(r);
            else if (s <= weekEinde) dezeWeek.push(r);
            else if (s <= volgZo) volgende.push(r);
            else daarna.push(r);
        });
        var h = mSomHtml() + mSchijvenHtml();
        var rij = function (soort, check) { return function (r) { return mTaakRij(r, today, soort, check); }; };
        if (laat.length) h += mGroep("is-red", "TE LAAT", laat.length, laat.map(rij("late", true)).join(""));
        if (vandaag.length) h += mGroep("is-gold", "VANDAAG · " + M_DAGL[new Date(tN * DAG).getUTCDay()] + " " + mDate(today).getUTCDate() + " " + M_MNDL[mDate(today).getUTCMonth()], null, vandaag.map(rij("today", true)).join(""), " data-pl-today");
        if (dezeWeek.length) h += mGroep("", "REST VAN DEZE WEEK", dezeWeek.length, dezeWeek.map(rij("next", true)).join(""));
        if (volgende.length) {
            var a = mDate(nIso(volgStart)), b = mDate(nIso(volgEinde));
            var lbl = a.getUTCMonth() === b.getUTCMonth() ? a.getUTCDate() + " – " + b.getUTCDate() + " " + M_MND[a.getUTCMonth()] : a.getUTCDate() + " " + M_MND[a.getUTCMonth()] + " – " + b.getUTCDate() + " " + M_MND[b.getUTCMonth()];
            h += mGroep("", "VOLGENDE WEEK · " + lbl, volgende.length, volgende.map(rij("next", true)).join(""));
        }
        if (daarna.length) {
            var toon = daarna.slice(0, 5);
            h += mGroep("", "DAARNA", null, toon.map(rij("fut", false)).join("") +
                "<button type=\"button\" class=\"gl-v2-m-all\" data-pl-view=\"lijst\">Volledige lijst<i class=\"ph ph-caret-right\" aria-hidden=\"true\"></i></button>");
        } else if (!laat.length && !vandaag.length && !dezeWeek.length && !volgende.length) {
            h += "<section class=\"gl-v2-m-card gl-v2-pl-m-leeg\"><i class=\"ph ph-check-circle\" aria-hidden=\"true\"></i><b>Alle taken zijn klaar</b><span>Er staat niets meer open in deze planning.</span></section>";
        }
        return h;
    }

    // ── Lijst: fases openklappen ──
    function mDefaultOpen() {
        var today = todayIso(), open = {}, eerste = null;
        state.rijen.forEach(function (r) {
            if (r.soort === "fase" && eerste === null) eerste = r.sleutel;
            if (r.soort !== "taak" || r.afgerond || !r.einde) return;
            var f = mFaseVan(r);
            if (f && (mTeLaat(r, today) || (r.start <= today && r.einde >= today))) open[f.sleutel] = true;
        });
        if (!Object.keys(open).length && eerste) open[eerste] = true;
        return open;
    }
    function mIsOpen(sleutel, def) { return Object.prototype.hasOwnProperty.call(ui.mopen, sleutel) ? !!ui.mopen[sleutel] : !!def[sleutel]; }
    function mFilterOk(r) { var f = ui.mfilter || "alle"; return f === "kritiek" ? !!r.kritiek : f === "schijf" ? !!(r.schijven && r.schijven.length) : true; }
    function mListHtml() {
        var today = todayIso(), def = mDefaultOpen(), alleFases = state.rijen.filter(function (r) { return r.soort === "fase"; });
        var nTaken = 0, nKrit = 0, nSchijf = 0;
        state.rijen.forEach(function (r) { if (r.soort !== "taak") return; nTaken++; if (r.kritiek) nKrit++; if (r.schijven && r.schijven.length) nSchijf++; });
        var filter = ui.mfilter || "alle";
        var fases = filter === "alle" ? alleFases : alleFases.filter(function (f) { return state.rijen.some(function (r) { return r.soort === "taak" && r.ouderFaseId === f.id && mFilterOk(r); }); });
        var kinderen = {}, aantalTaken = 0;
        state.rijen.forEach(function (r) { if (r.soort === "taak") { aantalTaken++; (kinderen[r.ouderFaseId] = kinderen[r.ouderFaseId] || []).push(r); } });
        var anyOpen = fases.some(function (f) { return mIsOpen(f.sleutel, def); });
        var chips = "<div class=\"gl-v2-pl-m-flt\" role=\"group\" aria-label=\"Filter\">" + [["alle", "Alle " + nTaken], ["kritiek", "Kritiek pad " + nKrit], ["schijf", "Met schijf " + nSchijf]].map(function (c) {
            return "<button type=\"button\" data-pl-filter=\"" + c[0] + "\" class=\"" + (filter === c[0] ? "is-on" : "") + "\" aria-pressed=\"" + (filter === c[0] ? "true" : "false") + "\">" + c[1] + "</button>";
        }).join("") + "</div>";
        var h = chips + "<div class=\"gl-v2-m-countline\"><span>" + mNr(fases.length, "fase", "fases") + " · " + mNr(aantalTaken, "taak", "taken") + "</span><button type=\"button\" class=\"gl-v2-m-link\" data-pl-allopen=\"" + (anyOpen ? "0" : "1") + "\">" + (anyOpen ? "Alles inklappen" : "Alles uitklappen") + "</button></div>";
        h += "<section class=\"gl-v2-m-card gl-v2-pl-m-fl\">" + fases.map(function (f) {
            var open = mIsOpen(f.sleutel, def), pct = Math.round(f.voortgang || 0), sub = "";
            if (open) {
                var lijst = (kinderen[f.id] || []).filter(mFilterOk);
                sub = "<div class=\"gl-v2-pl-m-sub\">" + (lijst.length ? lijst.map(function (r) {
                    var soort = r.afgerond ? "ok" : mTeLaat(r, today) ? "late" : (r.start <= today && r.einde >= today ? "tod" : "");
                    var chip = !r.afgerond && soort === "late" ? "<i class=\"gl-v2-m-chip is-red\">te laat</i>" : (!r.afgerond && soort === "tod" ? "<i class=\"gl-v2-m-chip is-gold\">vandaag</i>" : "");
                    if (r.schijven && r.schijven.length) chip = "<i class=\"gl-v2-pl-m-coin\" title=\"Schijf\"><i class=\"ph ph-seal\" aria-hidden=\"true\"></i>" + r.schijven.length + "</i>" + chip;
                    if (r.kritiek) chip += "<i class=\"gl-v2-pl-m-k\" title=\"Kritiek pad\">K</i>";
                    return "<button type=\"button\" class=\"gl-v2-pl-m-sr is-" + (soort || "open") + " js-gl-v2-menu-trigger\" data-pl-open=\"" + esc(r.sleutel) + "\" aria-haspopup=\"dialog\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-m-task\">" +
                        (mSel ? "<span class=\"gl-v2-pl-m-vk" + (gekozen[r.sleutel] ? " is-on" : "") + "\"><i class=\"ph ph-check\" aria-hidden=\"true\"></i></span>" : "<span class=\"gl-v2-pl-m-sc\">" + (r.afgerond ? "<i class=\"ph ph-check\" aria-hidden=\"true\"></i>" : "") + "</span>") + "<span class=\"gl-v2-pl-m-sn\">" + esc(r.wbs) + "</span>" +
                        "<span class=\"gl-v2-m-rt\"><b>" + esc(r.naam) + "</b><small>" + (r.isMijlpaal ? mDM(r.start) + " · mijlpaal" : mDM(r.start) + " → " + mDM(r.einde)) + "</small></span>" + chip + "</button>";
                }).join("") : "<p class=\"gl-v2-pl-m-geen\">Nog geen taken in deze fase.</p>") +
                    (canWrite ? "<button type=\"button\" class=\"gl-v2-m-link gl-v2-pl-m-addin\" data-pl-addin=\"" + f.id + "\"><i class=\"ph ph-plus\" aria-hidden=\"true\"></i>Taak in deze fase</button>" : "") + "</div>";
            }
            return "<button type=\"button\" class=\"gl-v2-pl-m-ph" + (open ? " is-open" : "") + "\" data-pl-fase=\"" + esc(f.sleutel) + "\" aria-expanded=\"" + (open ? "true" : "false") + "\">" +
                "<span class=\"gl-v2-pl-m-pn\">" + esc(f.wbs) + "</span><span class=\"gl-v2-m-rt\"><b>" + esc(f.naam) + (f.kritiek ? " <i class=\"gl-v2-pl-m-k\" title=\"Kritiek pad\">K</i>" : "") + "</b><small>" + mDMY(f.start) + " → " + mDMY(f.einde) + "</small></span>" +
                "<span class=\"gl-v2-pl-m-pp\"><b>" + pct + " %</b><span class=\"gl-v2-pl-m-mini\"><i style=\"width:" + pct + "%\"></i></span></span><i class=\"ph ph-caret-" + (open ? "up" : "down") + "\" aria-hidden=\"true\"></i></button>" + sub;
        }).join("") + "</section>";
        return h;
    }

    // ── Tijdlijn: één balk per fase, maanden van 34 px, veegbaar; de naam blijft links staan ──
    function mTimelineHtml() {
        var MW = 34, today = todayIso(), fases = state.rijen.filter(function (r) { return r.soort === "fase" && r.start && r.einde; });
        if (!fases.length) return "<section class=\"gl-v2-m-card gl-v2-pl-m-leeg\"><b>Geen fases met een datum</b></section>";
        var min = fases.reduce(function (m, f) { return f.start < m ? f.start : m; }, fases[0].start);
        var max = fases.reduce(function (m, f) { return f.einde > m ? f.einde : m; }, fases[0].einde);
        var a = mDate(min), b = mDate(max), y0 = a.getUTCFullYear(), m0 = a.getUTCMonth();
        var aantal = (b.getUTCFullYear() - y0) * 12 + b.getUTCMonth() - m0 + 1;
        function pos(iso) { var d = mDate(iso), mi = (d.getUTCFullYear() - y0) * 12 + d.getUTCMonth() - m0, dim = new Date(Date.UTC(d.getUTCFullYear(), d.getUTCMonth() + 1, 0)).getUTCDate(); return (mi + (d.getUTCDate() - 1) / dim) * MW; }
        var breedte = aantal * MW + 16, kop = "";
        for (var i = 0; i < aantal; i++) { var mm = (m0 + i) % 12, jj = y0 + Math.floor((m0 + i) / 12); kop += "<span style=\"width:" + MW + "px\"" + (mm === 0 ? " class=\"is-y\"" : "") + " title=\"" + M_MNDL[mm] + " " + jj + "\">" + M_MND[mm] + "</span>"; }
        var modus = ui.mtl === "taken" ? "taken" : "fases";
        var bron = modus === "taken" ? state.rijen.filter(function (r) { return r.start && r.einde && !r.isMijlpaal; }) : fases;
        var rijen = bron.map(function (f) {
            var l = pos(f.start), w = Math.max(6, pos(nIso(isoN(f.einde) + 1)) - l), pct = Math.round(f.voortgang || 0), nS = (f.schijven || []).length;
            return "<button type=\"button\" class=\"gl-v2-pl-m-tr" + (f.soort === "fase" ? " is-fase" : "") + "\" data-pl-tl=\"" + esc(f.sleutel) + "\" aria-label=\"" + esc(f.naam) + ", " + mDMY(f.start) + " tot " + mDMY(f.einde) + ", " + pct + " procent klaar\">" +
                "<span class=\"gl-v2-pl-m-tn\"><em>" + esc(f.wbs) + "</em> " + esc(f.naam) + "</span><span class=\"gl-v2-pl-m-tb" + (f.kritiek ? " is-k" : "") + "\" style=\"left:" + l.toFixed(1) + "px;width:" + w.toFixed(1) + "px\"><i style=\"width:" + pct + "%\"></i>" + (nS ? "<b class=\"gl-v2-pl-m-tc\">" + nS + "</b>" : "") + "</span></button>";
        }).join("");
        var kTl = state.kop || {}, lijnen = "";
        if (today < min) lijnen += "<span class=\"gl-v2-pl-m-werf\" style=\"left:" + pos(min).toFixed(1) + "px\"></span>";
        if (kTl.deadline && kTl.deadline >= min && kTl.deadline <= max) lijnen += "<span class=\"gl-v2-pl-m-dl\" style=\"left:" + pos(kTl.deadline).toFixed(1) + "px\"><b>deadline</b></span>";
        var tlKop = "<div class=\"gl-v2-pl-m-flt gl-v2-pl-m-tlkop\" role=\"group\" aria-label=\"Tijdlijn\">" + [["fases", "Fases"], ["taken", "Alle taken"]].map(function (c) {
            return "<button type=\"button\" data-pl-tlm=\"" + c[0] + "\" class=\"" + (modus === c[0] ? "is-on" : "") + "\" aria-pressed=\"" + (modus === c[0] ? "true" : "false") + "\">" + c[1] + "</button>";
        }).join("") + "<span>" + M_MND[a.getUTCMonth()] + " " + y0 + " – " + M_MND[b.getUTCMonth()] + " " + b.getUTCFullYear() + "</span></div>";
        var tx = today >= min && today <= max ? pos(today) : null;
        return tlKop + "<section class=\"gl-v2-m-card gl-v2-pl-m-tl\"><div class=\"gl-v2-pl-m-tlsc\"><div class=\"gl-v2-pl-m-tlin\" style=\"width:" + breedte + "px\"><div class=\"gl-v2-pl-m-tlh\">" + kop + "</div>" +
            "<div class=\"gl-v2-pl-m-tlrows\">" + rijen + lijnen + (tx != null ? "<span class=\"gl-v2-pl-m-today\" style=\"left:" + tx.toFixed(1) + "px\"><b>vandaag</b></span>" : "") + "</div></div></div>" +
            "<div class=\"gl-v2-pl-m-tlg\"><span><i class=\"a\"></i>klaar</span><span><i class=\"b\"></i>gepland</span><span><i class=\"t\"></i>vandaag</span><span class=\"is-hint\"><i class=\"ph ph-hand-swipe-left\" aria-hidden=\"true\"></i>veeg voor de rest</span></div></section>" +
            "<div class=\"gl-v2-m-info\"><i class=\"ph ph-info\" aria-hidden=\"true\"></i><span>Fases slepen, verbinden en de basisplanning vastleggen doe je op tablet of computer. Op gsm: kijken, klaar markeren en verschuiven.</span></div>";
    }

    // ── Aannemer (69p): een kaart per uitvoerder met zijn taken; de gegevens komen uit het globale overzicht ──
    var mAannBezig = false;
    function mAannLaad() {
        if (mAannBezig) return; mAannBezig = true;
        fetch(cfg.staatUrl + (cfg.staatUrl.indexOf("?") < 0 ? "?" : "&") + "planningId=" + GLOBAAL, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error("Het overzicht kon niet geladen worden."); return r.json(); })
            .then(function (d) { aannData = d; mAannBezig = false; renderMobile(); })
            .catch(function (e) { mAannBezig = false; toast("danger", "Laden mislukt", e.message || "Controleer je verbinding en probeer opnieuw."); });
    }
    function mAannHtml() {
        if (!aannData) { mAannLaad(); return "<section class=\"gl-v2-m-card gl-v2-pl-m-leeg\"><b>Aannemers laden …</b></section>"; }
        var groepen = aannGroepen();
        if (!groepen.length) return "<section class=\"gl-v2-m-card gl-v2-pl-m-leeg\"><b>Nog geen taken</b></section>";
        return groepen.map(function (g) {
            var zonder = g.id === "0", toon = zonder ? g.taken.slice(0, 3) : g.taken;
            var kop = "<div class=\"gl-v2-pl-m-ag\"><i class=\"gl-v2-pl-m-ak k" + g.k + "\"></i><span class=\"gl-v2-m-rt\"><b>" + esc(g.naam) + "</b><small>" + mNr(g.taken.length, "taak", "taken") + " · " + mDMY(g.start) + " – " + mDMY(g.einde) + "</small></span>" +
                (g.contract && !zonder ? "<span class=\"gl-v2-m-chip " + (g.contract === "getekend" ? "is-ok" : "is-gold") + "\">" + (g.contract === "getekend" ? "contract" : g.contract === "niet getekend" ? "niet getekend" : "geen contract") + "</span>" : "") + "</div>" +
                (!zonder && canWriteBasis && cfg.aannemerMailUrl ? "<button type=\"button\" class=\"gl-v2-pl-m-stuur\" data-m-stuur=\"" + esc(g.id) + "\"><i class=\"ph ph-paper-plane-tilt\" aria-hidden=\"true\"></i>Sturen naar " + esc(g.naam) + "</button>" : "");
            var rijen = toon.map(function (t) {
                var hoofd = "<button type=\"button\" class=\"gl-v2-pl-m-sr is-open js-gl-v2-menu-trigger\" data-pl-open=\"" + esc(t.sleutel) + "\" aria-haspopup=\"dialog\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-m-task\">" +
                    "<span class=\"gl-v2-pl-m-sn\">" + esc(t.wbs) + "</span><span class=\"gl-v2-m-rt\"><b>" + esc(t.naam) + "</b><small>" + (t.fase ? esc(t.fase) + " · " : "") + mDM(t.start) + " → " + mDM(t.einde) + "</small></span></button>";
                if (!(zonder && canWriteBasis)) return hoofd;
                return "<div class=\"gl-v2-pl-m-srw\">" + hoofd + "<button type=\"button\" class=\"gl-v2-pl-m-kies js-gl-v2-menu-trigger\" aria-haspopup=\"true\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-aannmenu\" data-aann-taak=\"" + esc(t.sleutel) + "\">Kiezen</button></div>";
            }).join("");
            var meer = g.taken.length > toon.length ? "<p class=\"gl-v2-pl-m-geen\">Nog " + (g.taken.length - toon.length) + " taken</p>" : "";
            return "<section class=\"gl-v2-m-card gl-v2-pl-m-aann\">" + kop + "<div class=\"gl-v2-pl-m-sub\">" + rijen + meer + "</div></section>";
        }).join("");
    }

    // ── Planningskeuze (blad), Sjablonen (blad) ──
    function mPickBlad() {
        var el = $("gl-v2-pl-m-pick"); if (!el) return;
        var lijst = state.planningen || [], h = "<div class=\"gl-v2-menu-sheet-title\">Planning kiezen</div>";
        function item(attr, icoon, label, sub, aan) {
            return "<button type=\"button\" class=\"gl-v2-menu-item\" role=\"menuitem\" " + attr + "><i class=\"ph " + icoon + "\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">" + esc(label) + "</span>" +
                (sub ? "<span class=\"gl-v2-menu-item-sub\">" + esc(sub) + "</span>" : "") + "</span>" + (aan ? "<i class=\"ph ph-check gl-v2-pl-m-aan\" aria-hidden=\"true\"></i>" : "") + "</button>";
        }
        lijst.forEach(function (p) {
            h += item("data-pl-pick=\"" + p.id + "\"", p.isHoofd ? "ph-house-line" : "ph-buildings", p.naam, mNr(p.aantalTaken || 0, "taak", "taken") + (p.eenhedenTekst ? " · voor " + p.eenhedenTekst : (p.isHoofd ? " · hele project" : "")), p.id === state.actiefPlanningId && !aannActief);
        });
        if (lijst.length > 1) h += item("data-pl-pick=\"" + GLOBAAL + "\"", "ph-stack", "Globaal overzicht", "alle plannings samen · enkel lezen", state.actiefPlanningId === GLOBAAL && !aannActief);
        if (state.heeftPlanning) h += item("data-pl-pick=\"" + AANN + "\"", "ph-hard-hat", "Per aannemer", "planning gefilterd per leverancier", aannActief);
        if (canWriteBasis) h += "<div class=\"gl-v2-menu-divider\"></div>" + item("data-pl-pick=\"nieuw\"", "ph-plus", "Planning toevoegen", "voor een woning of gebouw", false);
        el.innerHTML = h;
    }
    function mSjBlad() {
        var el = $("gl-v2-pl-m-sj"); if (!el) return;
        var act = actief(), h = "<div class=\"gl-v2-menu-sheet-title\">Sjablonen</div>";
        h += "<button type=\"button\" class=\"gl-v2-menu-item\" role=\"menuitem\" data-pl-sj=\"toepas\"><i class=\"ph ph-copy\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">Sjabloon toepassen</span><span class=\"gl-v2-menu-item-sub\">op woningen of gebouwen</span></span></button>";
        h += "<button type=\"button\" class=\"gl-v2-menu-item\" role=\"menuitem\" data-pl-sj=\"project\"><i class=\"ph ph-buildings\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">Projectsjabloon toepassen</span><span class=\"gl-v2-menu-item-sub\">planning, traject en schijven in één keer</span></span></button>";
        if (canSjabloon && act && act.aantalTaken && state.actiefPlanningId !== GLOBAAL) h += "<button type=\"button\" class=\"gl-v2-menu-item\" role=\"menuitem\" data-pl-sj=\"bewaar\"><i class=\"ph ph-floppy-disk\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">Deze planning bewaren</span><span class=\"gl-v2-menu-item-sub\">als sjabloon voor een volgend project</span></span></button>";
        el.innerHTML = h;
    }

    function renderMobile() {
        var host = $("gl-v2-pl-m"); if (!host) return;
        var lijst = state.planningen || [];
        if (!lijst.length && !state.heeftPlanning) { host.hidden = true; host.innerHTML = ""; return; }
        host.hidden = false;
        var heeft = !!state.heeftPlanning && state.rijen.length > 0, pl = actief();
        var oudTl = host.querySelector(".gl-v2-pl-m-tlsc"), oudLinks = oudTl ? oudTl.scrollLeft : null;
        var naam = aannActief ? "Per aannemer" : (pl ? (pl.global ? "Globaal overzicht" : pl.naam) : "Planning");
        var aantal = aannActief ? ((aannData && aannData.rijen) || []).filter(function (r) { return r.soort === "taak"; }).length : (pl ? (pl.aantalTaken || 0) : 0);
        var sub = mNr(aantal, "taak", "taken") + " · " + (aannActief || !canWrite ? "alleen lezen" : "bewaart meteen");
        var h = "<div class=\"gl-v2-m-tool gl-v2-pl-m-tool\"><button type=\"button\" class=\"gl-v2-pl-m-pick js-gl-v2-menu-trigger\" aria-haspopup=\"true\" aria-expanded=\"false\" aria-controls=\"gl-v2-pl-m-pick\">" +
            "<i class=\"ph ph-stack\" aria-hidden=\"true\"></i><span><b>" + esc(naam) + "</b><small>" + sub + "</small></span><i class=\"ph ph-caret-down\" aria-hidden=\"true\"></i></button>";
        if (heeft && !aannActief) {
            h += "<div class=\"gl-v2-pl-m-seg\" role=\"group\" aria-label=\"Weergave\">" + [["week", "Week"], ["lijst", "Lijst"], ["tijdlijn", "Tijdlijn"], ["aann", "Aannemer"]].map(function (v) {
                return "<button type=\"button\" data-pl-view=\"" + v[0] + "\" class=\"" + (ui.mview === v[0] ? "is-on" : "") + "\" aria-pressed=\"" + (ui.mview === v[0] ? "true" : "false") + "\">" + v[1] + "</button>";
            }).join("") + "</div>";
        }
        h += "</div>";
        if (heeft && !aannActief) h += "<div class=\"gl-v2-m-stack\">" + (ui.mview === "lijst" ? mListHtml() : ui.mview === "tijdlijn" ? mTimelineHtml() : ui.mview === "aann" ? mAannHtml() : mWeekHtml()) + "</div>";
        if (mSel) {
            var gk = gekozenRijen(), nrs2 = gk.map(function (r) { return r.wbs; });
            h = "<div class=\"gl-v2-pl-m-selkop\"><button type=\"button\" data-pl-selx aria-label=\"Selecteren stoppen\"><i class=\"ph ph-x\" aria-hidden=\"true\"></i></button><span class=\"gl-v2-m-rt\"><b>" + (gk.length ? gk.length + " geselecteerd" : "Kies taken") + "</b><small>" + esc(nrs2.slice(0, 5).join(" · ")) + (nrs2.length > 5 ? " …" : "") + "</small></span><button type=\"button\" class=\"is-alles\" data-pl-selalles>Alles</button></div>" + h;
        }
        document.body.classList.toggle("gl-v2-pl-msel", mSel);
        // de meldingen horen op gsm onder de kopkaart van Week; voor de herbouw gaan ze terug naar hun plek
        var meld = $("gl-v2-pl-notices"), meldThuis = $("gl-v2-pl-changebar");
        if (meld && meldThuis && meld.parentNode !== meldThuis.parentNode) meldThuis.parentNode.insertBefore(meld, meldThuis);
        host.innerHTML = h;
        if (meld && ui.mview === "week" && window.innerWidth < 768) { var som = host.querySelector(".gl-v2-pl-m-sum"); if (som && som.parentNode) som.parentNode.insertBefore(meld, som.nextSibling); }
        mPickBlad(); mSjBlad();
        var tl = host.querySelector(".gl-v2-pl-m-tlsc");
        if (tl) {
            var tdag = host.querySelector(".gl-v2-pl-m-today");
            if (oudLinks != null && mTlInit) tl.scrollLeft = oudLinks;
            else { tl.scrollLeft = tdag ? Math.max(0, tdag.offsetLeft - 90) : 0; mTlInit = true; }
        } else mTlInit = false;
    }

    // ── Taakblad (64r) ──
    function mTaakBlad(key) {
        var el = $("gl-v2-pl-m-task"), r = rowByKey(key);
        if (!el || !r) return false;
        mTaskKey = key;
        var today = todayIso(), fase = mFaseVan(r), late = mTeLaat(r, today), laatsteDag = !r.afgerond && r.einde === today;
        var chip = r.afgerond ? "<i class=\"gl-v2-m-chip is-ok\">Klaar</i>" : late ? "<i class=\"gl-v2-m-chip is-red\">Te laat</i>" : laatsteDag ? "<i class=\"gl-v2-m-chip is-gold\">Laatste dag</i>" : (r.isMijlpaal ? "<i class=\"gl-v2-m-chip\">Mijlpaal</i>" : (r.start <= today && r.einde >= today ? "<i class=\"gl-v2-m-chip is-ok\">Loopt</i>" : ""));
        var vo = mVoorgangers(r), op = mOpvolgers(r), dep = [];
        if (vo.length) dep.push("Na <b>" + esc(vo[0].naam) + "</b>" + (vo.length > 1 ? " en " + (vo.length - 1) + " andere" : ""));
        if (op.length) dep.push("daarna <b>" + esc(op[0].naam) + "</b>" + (op.length > 1 ? " en " + (op.length - 1) + " andere" : ""));
        var h = "<div class=\"gl-v2-pl-m-tsh\"><span class=\"gl-v2-m-rt\"><small>" + esc((fase ? fase.naam + " · " : "") + r.wbs) + "</small><b>" + esc(r.naam) + "</b></span>" + chip + "</div>" +
            "<dl class=\"gl-v2-pl-m-tdl\"><div><dt>Start</dt><dd>" + mDag(r.start) + " " + mDM(r.start) + "</dd></div><div><dt>Einde</dt><dd>" + mDag(r.einde) + " " + mDM(r.einde) + "</dd></div>" +
            "<div><dt>Duur</dt><dd>" + (r.isMijlpaal ? "mijlpaal" : dagen(r.duur)) + "</dd></div><div><dt>Aannemer</dt><dd>" + (r.uitvoerderNaam ? esc(r.uitvoerderNaam) : "—") + "</dd></div></dl>";
        if (dep.length) h += "<div class=\"gl-v2-pl-m-dep\"><i class=\"ph ph-arrows-left-right\" aria-hidden=\"true\"></i><span>" + dep.join(" · ") + "</span></div>";
        if (canWrite) {
            h += "<button type=\"button\" class=\"gl-v2-m-lv-pri\" data-pl-sa=\"klaar\"><i class=\"ph " + (r.afgerond ? "ph-arrow-counter-clockwise" : "ph-check-circle") + "\" aria-hidden=\"true\"></i>" + (r.afgerond ? "Niet meer voltooid" : "Klaar markeren") + "</button>";
            if (!r.afgerond) h += "<div class=\"gl-v2-pl-m-shift\"><span class=\"gl-v2-m-rt\"><b>Verschuiven</b><small>volgende taken schuiven mee</small></span>" +
                "<button type=\"button\" class=\"gl-v2-m-roundbtn\" data-pl-sa=\"min\" aria-label=\"1 werkdag vroeger\"><i class=\"ph ph-minus\" aria-hidden=\"true\"></i></button><b class=\"gl-v2-pl-m-sv\">" + (mShift > 0 ? "+" : mShift < 0 ? "−" : "") + Math.abs(mShift) + " d</b>" +
                "<button type=\"button\" class=\"gl-v2-m-roundbtn\" data-pl-sa=\"plus\" aria-label=\"1 werkdag later\"><i class=\"ph ph-plus\" aria-hidden=\"true\"></i></button></div>";
            var rij = function (a, icoon, titel, sub) { return "<button type=\"button\" class=\"gl-v2-menu-item\" role=\"menuitem\" data-pl-sa=\"" + a + "\"><i class=\"ph " + icoon + "\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">" + titel + "</span>" + (sub ? "<span class=\"gl-v2-menu-item-sub\">" + sub + "</span>" : "") + "</span></button>"; };
            h += rij("wstart", "ph-calendar-check", "Werkelijke start invullen", r.werkelijkStart ? "gestart op " + fmtFull(r.werkelijkStart) : "gestart op een andere dag dan gepland");
            if (cfg.puntenUrl) h += "<a href=\"" + esc(cfg.puntenUrl) + "\" class=\"gl-v2-menu-item\" role=\"menuitem\"><i class=\"ph ph-list-checks\" aria-hidden=\"true\"></i><span class=\"gl-v2-menu-item-text\"><span class=\"gl-v2-menu-item-label\">Werfpunt aanmaken</span><span class=\"gl-v2-menu-item-sub\">opent de punten van dit project</span></span></a>";
            h += rij("edit", "ph-pencil-simple", "Taak bewerken", "naam, duur, aannemer, beperkingen");
        }
        el.setAttribute("role", "dialog"); el.setAttribute("aria-label", r.naam);
        el.innerHTML = h;
        return true;
    }

    // ── Bladen openen/sluiten ──
    function mSluit() { if (window.GlV2Menu) window.GlV2Menu.closeAll(); }
    function mOpenBlad(el) {
        if (!el || !window.GlV2Menu) return;
        window.GlV2Menu.closeAll();
        if (!el.querySelector(".gl-v2-menu-cancel")) {
            var c = document.createElement("button"); c.type = "button"; c.className = "gl-v2-menu-cancel"; c.textContent = "Annuleren";
            c.addEventListener("click", mSluit); el.appendChild(c);
        }
        el.classList.add("is-open");
        var bd = document.getElementById("gl-v2-menu-backdrop"); if (bd) bd.classList.add("is-open");
        el.style.top = ""; el.style.left = "";
    }
    function mTikKlaar(r, na) {
        send({ type: "wijzig", soort: "taak", id: r.id, velden: { voortgang: r.afgerond ? 0 : 100 } }, { after: function () { toast("success", r.afgerond ? "Weer open gezet" : "Klaar gemarkeerd", r.naam); if (na) na(); } });
    }

    var mHost = $("gl-v2-pl-m");
    // Lang drukken op een taak of fase (69m): hetzelfde menu als het rechtsklikmenu, als blad van onder met de voortgang bovenaan
    var mLang = null, mNaLang = false, mSel = false;
    function mSelStop() { mSel = false; wisSelectie(); renderMobile(); }
    function mLangStop() { if (mLang) { window.clearTimeout(mLang.timer); mLang = null; } }
    if (mHost) {
        mHost.addEventListener("pointerdown", function (e) {
            mLangStop();
            if (e.pointerType === "mouse" || !canWrite || (e.button != null && e.button > 0)) return;
            var knop = e.target.closest("[data-pl-open], [data-pl-fase]"); if (!knop) return;
            var key = knop.getAttribute("data-pl-open") || knop.getAttribute("data-pl-fase");
            if (!key || !rowByKey(key)) return;
            mLang = { x: e.clientX, y: e.clientY, timer: window.setTimeout(function () {
                var l = mLang; mLang = null; if (!l) return;
                if (navigator.vibrate) navigator.vibrate(12);
                mNaLang = true; window.setTimeout(function () { mNaLang = false; }, 600);
                openRijMenu(key, l.x, l.y);
            }, 520) };
        });
        mHost.addEventListener("pointermove", function (e) { if (mLang && Math.abs(e.clientX - mLang.x) + Math.abs(e.clientY - mLang.y) > 10) mLangStop(); });
        ["pointerup", "pointercancel", "scroll"].forEach(function (ev) { mHost.addEventListener(ev, mLangStop, { passive: true }); });
        mHost.addEventListener("click", function (e) {
            if (mNaLang) { e.stopPropagation(); e.preventDefault(); mNaLang = false; return; }
            if (!mSel) return;
            var t = e.target.closest("[data-pl-selx], [data-pl-selalles], [data-pl-open]"); if (!t) return;
            e.stopPropagation(); e.preventDefault();
            if (t.hasAttribute("data-pl-selx")) { mSelStop(); return; }
            if (t.hasAttribute("data-pl-selalles")) {
                var aan = gekozenRijen().filter(function (r) { return r.soort === "taak"; }).length === 0;
                state.rijen.forEach(function (r) { if (r.soort === "taak" && mFilterOk(r)) { if (aan) gekozen[r.sleutel] = true; else delete gekozen[r.sleutel]; } });
                toonSelectie(); renderMobile(); return;
            }
            var k = t.getAttribute("data-pl-open"); vinkAan(k, !gekozen[k]); renderMobile();
        }, true);
        mHost.addEventListener("contextmenu", function (e) { if (e.target.closest("[data-pl-open], [data-pl-fase]")) e.preventDefault(); });
    }
    if (mHost) mHost.addEventListener("click", function (e) {
        var t;
        if ((t = e.target.closest("[data-m-stuur]"))) { openMail(t.getAttribute("data-m-stuur")); return; }
        if ((t = e.target.closest("[data-pl-tlm]"))) { ui.mtl = t.getAttribute("data-pl-tlm"); saveUi(); mTlInit = false; renderMobile(); return; }
        if ((t = e.target.closest("[data-pl-filter]"))) { ui.mfilter = t.getAttribute("data-pl-filter"); saveUi(); renderMobile(); return; }
        if ((t = e.target.closest("[data-pl-view]"))) {
            ui.mview = t.getAttribute("data-pl-view"); saveUi(); mTlInit = false; renderMobile(); window.scrollTo({ top: 0 });
            if (ui.mview === "aann" && !aannData) mAannLaad();
            return;
        }
        if ((t = e.target.closest("[data-pl-tick]"))) { var rt = rowByKey(t.getAttribute("data-pl-tick")); if (rt && canWrite) mTikKlaar(rt); return; }
        if ((t = e.target.closest("[data-pl-markeer]"))) { schijfMarkeer(parseInt(t.getAttribute("data-pl-markeer"), 10), false); return; }
        if ((t = e.target.closest("[data-pl-open]"))) { mShift = 0; mTaakBlad(t.getAttribute("data-pl-open")); return; }   // de schaduwknop-klasse opent het blad (shell)
        if ((t = e.target.closest("[data-pl-fase]"))) {
            var def = mDefaultOpen(), k = t.getAttribute("data-pl-fase");
            ui.mopen[k] = !mIsOpen(k, def); saveUi(); renderMobile(); return;
        }
        if ((t = e.target.closest("[data-pl-allopen]"))) {
            var aan = t.getAttribute("data-pl-allopen") === "1";
            state.rijen.forEach(function (r) { if (r.soort === "fase") ui.mopen[r.sleutel] = aan; });
            saveUi(); renderMobile(); return;
        }
        if ((t = e.target.closest("[data-pl-addin]"))) { if (canWrite) openNieuwTaak({ sectieId: parseInt(t.getAttribute("data-pl-addin"), 10) }); return; }
        if ((t = e.target.closest("[data-pl-tl]"))) {
            // een fase op de tijdlijn aantikken springt naar die fase in de lijst
            var fk = t.getAttribute("data-pl-tl");
            ui.mview = "lijst"; ui.mopen[fk] = true; saveUi(); renderMobile();
            var el = mHost.querySelector("[data-pl-fase=\"" + fk + "\"]");
            if (el) el.scrollIntoView({ block: "center" });
        }
    });

    var mPick = $("gl-v2-pl-m-pick");
    if (mPick) mPick.addEventListener("click", function (e) {
        var b = e.target.closest("[data-pl-pick]"); if (!b) return;
        var v = b.getAttribute("data-pl-pick");
        mSluit();
        if (v === "nieuw") openPlanning(false);
        else switchPlanning(parseInt(v, 10));
    });
    var mSj = $("gl-v2-pl-m-sj");
    if (mSj) mSj.addEventListener("click", function (e) {
        var b = e.target.closest("[data-pl-sj]"); if (!b) return;
        var v = b.getAttribute("data-pl-sj"); mSluit();
        if (v === "toepas") openSjToepas(); else if (v === "project") openPj(); else if (v === "bewaar") openSjBewaar();
    });
    var mTask = $("gl-v2-pl-m-task");
    if (mTask) mTask.addEventListener("click", function (e) {
        var b = e.target.closest("[data-pl-sa]"); if (!b) return;
        var r = rowByKey(mTaskKey); if (!r) { mSluit(); return; }
        var a = b.getAttribute("data-pl-sa");
        if (a === "klaar") { mSluit(); mTikKlaar(r); }
        else if (a === "edit") { mSluit(); openEdit(r.sleutel); }
        else if (a === "wstart") {
            mSluit(); openEdit(r.sleutel);
            window.setTimeout(function () { var f = fieldOf("gl-v2-pl-f-wstart"); if (f) f.scrollIntoView({ block: "center" }); }, 350);
        } else if (a === "min" || a === "plus") {
            var dir = a === "plus" ? 1 : -1, nieuw = nIso(verschuifWerkdagen(isoN(r.start), dir));
            send({ type: "wijzig", soort: "taak", id: r.id, velden: { beperking: r.beperking === 1 ? 1 : 2, beperkingDatum: nieuw } }, {
                after: function () {
                    var nu = rowByKey(r.sleutel);
                    if (nu && nu.start !== nieuw) toast("info", "De taak start op " + fmtFull(nu.start), "Een voorganger of een andere beperking bepaalt de start.");
                    else mShift += dir;
                    if (nu) { mTaakBlad(r.sleutel); } else mSluit();
                }
            });
        }
    });

    // Snelactiebalk (65j): Vandaag · Verletdag · Taak · Meer
    function mVandaag() {
        var host = $("gl-v2-pl-m");
        if (!host || host.hidden || aannActief || !state.heeftPlanning) { toast("info", "Geen planning om naar vandaag te springen"); return; }
        if (ui.mview === "tijdlijn") {
            var sc = host.querySelector(".gl-v2-pl-m-tlsc"), td = host.querySelector(".gl-v2-pl-m-today");
            if (sc && td) sc.scrollTo({ left: Math.max(0, td.offsetLeft - 90), behavior: "smooth" }); else toast("info", "Vandaag valt buiten de planning");
            return;
        }
        if (ui.mview === "lijst") {
            var today = todayIso();
            state.rijen.forEach(function (r) {
                if (r.soort === "taak" && !r.afgerond && r.start <= today && r.einde >= today) { var f = mFaseVan(r); if (f) ui.mopen[f.sleutel] = true; }
            });
            saveUi(); renderMobile();
            var el = host.querySelector(".gl-v2-pl-m-sr.is-tod");
            if (el) el.scrollIntoView({ behavior: "smooth", block: "center" }); else toast("info", "Vandaag loopt er geen taak");
            return;
        }
        var doel = host.querySelector("[data-pl-today]");
        if (doel) doel.scrollIntoView({ behavior: "smooth", block: "center" }); else toast("info", "Vandaag loopt er geen taak");
    }
    document.addEventListener("click", function (e) {
        var q = e.target.closest(".js-pl-q-vandaag, .js-pl-q-aann, .js-pl-q-basis, .js-pl-q-import, .js-pl-q-sj");
        if (!q) return;
        e.preventDefault();
        if (q.classList.contains("js-pl-q-vandaag")) mVandaag();
        else if (q.classList.contains("js-pl-q-aann")) openAann();
        else if (q.classList.contains("js-pl-q-basis")) { if (basisBtn) basisBtn.click(); }
        else if (q.classList.contains("js-pl-q-import")) openImport();
        else if (q.classList.contains("js-pl-q-sj")) window.setTimeout(function () { mOpenBlad($("gl-v2-pl-m-sj")); }, 0);
    });
    document.addEventListener("click", function (e) {
        if (e.target.closest(".js-pl-q-instel")) { e.preventDefault(); if (actief() && state.actiefPlanningId !== GLOBAAL) openPlanning(true); }
        if (e.target.closest(".js-pl-q-versies")) { e.preventDefault(); openVersies(); }
    });

    // Afdrukken (eigen script gl-v2-projecten-planning-afdruk.js): geef door welke planning open staat
    document.addEventListener("click", function (e) {
        if (!e.target.closest(".js-pl-print")) return;
        e.preventDefault();
        var a = actief();
        document.dispatchEvent(new CustomEvent("gl-v2-pl:afdrukken", { detail: { planningId: a ? a.id : 0, naam: a ? a.naam : "" } }));
    });

    render();

    // ── Bij het laden: het eigen scherm Projectsjabloon, of de melding na het toepassen ──
    if (pjSchermAan) openPj();
    else try {
        var pjKlaar = window.sessionStorage.getItem("gl-v2-pl-pj-klaar");
        if (pjKlaar !== null) { window.sessionStorage.removeItem("gl-v2-pl-pj-klaar"); toast("success", "Projectsjabloon toegepast", pjKlaar); }
    } catch (e) { /* geen sessieopslag */ }
})();
