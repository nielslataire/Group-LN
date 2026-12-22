// gl-v2 — Punten, Op plan (design-handoff punt 70b/c/e/f): het plan vult de pagina; plankiezer, filters (= legende), plannenlijst,
// pin-detail en zoom zweven erboven (gsm: bottom sheets). Klikken op het plan opent het snelle formulier (gl-v2-punt-snel.js);
// het zijpaneel (gl-v2-punt-panel.js) blijft voor een project zonder plan.
(function () {
    "use strict";
    var root = document.getElementById("gl-v2-pp-root"), dataEl = document.getElementById("pp-data");
    if (!root || !dataEl) return;
    function $(s, c) { return (c || document).querySelector(s); }
    function $$(s, c) { return Array.prototype.slice.call((c || document).querySelectorAll(s)); }
    function esc(t) { var d = document.createElement("div"); d.textContent = t == null ? "" : t; return d.innerHTML.replace(/"/g, "&quot;"); }
    function store(key, value) {
        try { if (value === undefined) return JSON.parse(window.localStorage.getItem(key) || "null"); window.localStorage.setItem(key, JSON.stringify(value)); } catch (e) { return null; }
    }

    var data = JSON.parse(dataEl.textContent || "{}");
    var plans = data.plans || [], pins = data.pins || [];
    var activeKey = null, activePin = null, currentPage = 1, totalPages = 0, viewer = null, quick = null, card = null, transfer = null;

    var STATUSES = [[8, "Concept"], [9, "Ter goedkeuring"], [13, "Goedgekeurd"], [10, "Doorgestuurd"], [11, "Gemeld uitgevoerd"], [12, "In de wacht"], [5, "Afgesloten"], [6, "Afgewezen"]];
    var OPEN_STATUSES = [8, 9, 13, 10, 11, 12];
    var filter = { statuses: OPEN_STATUSES.slice(), unit: null, contractor: null, mine: false };   // null = alles

    var recentKey = "gl-pp-recent-" + data.projectId;
    var recent = store(recentKey) || [];
    var tab = "all", openGroups = null, stripGroup = null;

    function pinsOf(key) { return pins.filter(function (p) { return p.planKey === key; }); }
    function planByKey(k) { return plans.filter(function (p) { return p.key === k; })[0]; }
    function planTitle(p) { return p.unitId == null ? p.name : p.unitName + " · " + p.name; }
    function groupOf(p) { return p.unitId == null ? "Algemeen" : p.unitName; }
    function openCount(key) { return pinsOf(key).filter(function (x) { return !x.closed; }).length; }

    // ── planversies: hetzelfde plan (eenheid + naam) opnieuw opgeladen. In de lijst staat elk plan één keer. ──
    function familyOf(p) { return (p.unitId == null ? 0 : p.unitId) + "|" + String(p.name).toLowerCase(); }
    function versionsOf(p) { return plans.filter(function (x) { return familyOf(x) === familyOf(p); }).sort(function (a, b) { return a.versie - b.versie; }); }
    function latestOf(p) { var v = versionsOf(p); return v[v.length - 1]; }
    // de oudere versie waar nog open punten op staan (die wachten op overzetten)
    function sourceOf(p) {
        var latest = latestOf(p);
        return versionsOf(p).filter(function (x) { return x !== latest && openCount(x.key) > 0; }).pop();
    }
    // zolang niet overgezet is, opent het plan op de versie met de punten
    function currentOf(p) { return sourceOf(p) || latestOf(p); }
    function listPlans() { return plans.filter(function (p) { return currentOf(p) === p; }); }
    function familyOpen(p) { return versionsOf(p).reduce(function (n, x) { return n + openCount(x.key); }, 0); }
    function isActive(p) { var a = planByKey(activeKey); return !!a && familyOf(a) === familyOf(p); }
    function plural(n, one, many) { return n + " " + (n === 1 ? one : many); }
    function groups(list) {
        var out = [], by = {};
        list.forEach(function (p) {
            var g = groupOf(p);
            if (!by[g]) { by[g] = { name: g, plans: [] }; out.push(by[g]); }
            by[g].plans.push(p);
        });
        return out;
    }
    // korte naam voor de smalle strook: "Lot 3" → L3, "Gelijkvloers" → GV
    function shortUnit(name) {
        var m = /^(\S)\S*\s+(\d+\S*)$/.exec(name);
        return (m ? m[1] + m[2] : name.slice(0, 3)).toUpperCase();
    }
    function shortPlan(name) {
        if (/^gelijkvloers/i.test(name)) return "GV";
        var m = /^verdieping\s*(\d+)/i.exec(name); if (m) return "V" + m[1];
        return name.slice(0, 3).toUpperCase();
    }
    function version(p) { return p.versie > 1 ? ' <em class="gl-v2-pp-version">v' + p.versie + "</em>" : ""; }

    // ── filters ──
    function matches(p) {
        if (filter.statuses.indexOf(p.status) < 0) return false;
        if (filter.unit !== null && p.unit !== filter.unit) return false;
        if (filter.contractor !== null && (p.contractor || "") !== filter.contractor) return false;
        return !filter.mine || p.mine;
    }
    function visiblePins() {
        var moving = card ? card.movingId() : 0;   // tijdens het verplaatsen staat de versleepbare pin er in de plaats
        return pinsOf(activeKey).filter(function (p) { return p.id !== moving && (matches(p) || (activePin && activePin.id === p.id)); });
    }
    function sameSet(a, b) { return a.length === b.length && a.every(function (v) { return b.indexOf(v) >= 0; }); }
    function statusText() {
        if (sameSet(filter.statuses, OPEN_STATUSES)) return "Open punten";
        if (filter.statuses.length === STATUSES.length) return "Alle punten";
        return plural(filter.statuses.length, "status", "statussen");
    }
    function activeFilterCount() {
        return (sameSet(filter.statuses, OPEN_STATUSES) ? 0 : 1) + (filter.unit !== null ? 1 : 0) + (filter.contractor !== null ? 1 : 0) + (filter.mine ? 1 : 0);
    }
    function resetFilters() { filter = { statuses: OPEN_STATUSES.slice(), unit: null, contractor: null, mine: false }; }
    function values(field) {
        var seen = [];
        pinsOf(activeKey).forEach(function (p) { var v = p[field] || ""; if (seen.indexOf(v) < 0) seen.push(v); });
        return seen.sort();
    }

    // ── kop: plankiezer en filterknoppen ──
    function updateHead() {
        var p = planByKey(activeKey), shown = pinsOf(activeKey).filter(function (x) { return matches(x) && (x.page || 1) === currentPage; }).length;
        $("#pp-title").textContent = p ? planTitle(p) : "Plan kiezen";
        $("#pp-sub").textContent = p ? plural(shown, "punt", "punten") : "";
        var pager = $("#pp-pager");
        pager.hidden = !p || totalPages < 2;
        $("#pp-page").textContent = currentPage + "/" + totalPages;
        $("#pp-prev").disabled = currentPage <= 1;
        $("#pp-next").disabled = currentPage >= totalPages;
        var total = pinsOf(activeKey).filter(matches).length;
        $("#pp-status-label").textContent = statusText() + " · " + total;
        $("#pp-unit-label").textContent = filter.unit === null ? "Eenheid" : filter.unit;
        $("#pp-contractor-label").textContent = filter.contractor === null ? "Aannemer" : (filter.contractor || "Zonder aannemer");
        $('[data-filter="unit"]', root).classList.toggle("is-on", filter.unit !== null);
        $('[data-filter="contractor"]', root).classList.toggle("is-on", filter.contractor !== null);
        var mine = $("#pp-mine"); mine.classList.toggle("is-on", filter.mine); mine.setAttribute("aria-pressed", filter.mine ? "true" : "false");
        var count = activeFilterCount(), badge = $("#pp-filter-count");
        badge.hidden = !count; badge.textContent = count;
        renderVersion();
    }
    // goud: je kijkt naar een oudere versie · blauw: je kijkt naar de nieuwste en er staan nog punten op een oudere
    function renderVersion() {
        var host = $("#pp-version"), p = planByKey(activeKey), html = "";
        if (p) {
            var latest = latestOf(p), source = sourceOf(p), day = function (x) { return (x.datum || "").slice(0, 5); };
            if (p !== latest) {
                html = '<div class="gl-v2-pp-banner"><i class="ph ph-stack" aria-hidden="true"></i><span class="is-long">Je bekijkt <b>versie ' + p.versie + "</b> van " + esc(day(p)) + " · er is een nieuwere <b>versie " + latest.versie + "</b> van " + esc(day(latest)) + '</span><span class="is-short"><b>v' + p.versie + "</b> · nieuwere v" + latest.versie + "</span>" +
                    '<button type="button" data-version="' + esc(latest.key) + '">Naar versie ' + latest.versie + "</button></div>";
            } else if (source) {
                var n = openCount(source.key);
                html = '<div class="gl-v2-pp-banner is-blue"><i class="ph ph-stack" aria-hidden="true"></i><span class="is-long">Je bekijkt <b>versie ' + p.versie + "</b> · <b>" + plural(n, "open punt staat", "open punten staan") + "</b> nog op versie " + source.versie + '</span><span class="is-short">' + n + " nog op v" + source.versie + "</span>" +
                    (data.canWrite ? '<button type="button" class="is-primary" data-transfer="1">Pins overzetten</button>' : "") +
                    '<button type="button" data-version="' + esc(source.key) + '">Terug naar v' + source.versie + "</button></div>";
            }
        }
        host.hidden = !html;
        if (host.innerHTML !== html) host.innerHTML = html;
    }

    // ── filtermenu (gsm: bottom sheet) ──
    var popType = null;
    function chip(group, value, label, on, dot, count) {
        return '<button type="button" class="gl-v2-pp-opt' + (on ? " is-on" : "") + '" aria-pressed="' + (on ? "true" : "false") + '" data-group="' + group + '" data-value="' + esc(value) + '">' +
            '<span class="gl-v2-pp-check" aria-hidden="true"><i class="ph ph-check"></i></span>' + (dot ? '<i class="gl-v2-pp-dot" data-status="' + dot + '"></i>' : "") +
            '<span class="gl-v2-pp-opt-label">' + esc(label) + "</span>" + (count === undefined ? "" : '<span class="gl-v2-pp-opt-count">' + count + "</span>") + "</button>";
    }
    function renderPop() {
        var pop = $("#pp-pop"); if (!popType) return;
        var all = popType === "all", html = "", onPlan = pinsOf(activeKey);
        if (all) html += '<div class="gl-v2-pp-pop-head"><b>Filters</b><button type="button" class="gl-v2-pp-icon" data-act="close" aria-label="Sluiten"><i class="ph ph-x" aria-hidden="true"></i></button></div>';
        html += '<div class="gl-v2-pp-pop-body">';
        if (all || popType === "status") {
            html += '<div class="gl-v2-pp-pop-label">Status · ook de legende van de pins</div><div class="gl-v2-pp-opts">';
            STATUSES.forEach(function (s) {
                var n = onPlan.filter(function (p) { return p.status === s[0]; }).length;
                if (s[0] === 12 && !n) return;
                html += chip("status", s[0], s[1], filter.statuses.indexOf(s[0]) >= 0, s[0], n);
            });
            html += "</div>";
            if (!all) html += '<div class="gl-v2-pp-pop-links"><button type="button" data-act="status-open">Open punten (standaard)</button><button type="button" data-act="status-all">Alles tonen</button></div>';
        }
        if (all || popType === "unit") {
            html += '<div class="gl-v2-pp-pop-label">Eenheid</div><div class="gl-v2-pp-opts">' + chip("unit", "*", "Alle", filter.unit === null);
            values("unit").forEach(function (v) { html += chip("unit", v, v || "Algemeen", filter.unit === v); });
            html += "</div>";
        }
        if (all || popType === "contractor") {
            html += '<div class="gl-v2-pp-pop-label">Aannemer</div><div class="gl-v2-pp-opts">' + chip("contractor", "*", "Alle", filter.contractor === null);
            values("contractor").forEach(function (v) { html += chip("contractor", v, v || "Zonder aannemer", filter.contractor === v); });
            html += "</div>";
        }
        if (all) html += '<div class="gl-v2-pp-pop-label">Van wie</div><div class="gl-v2-pp-opts">' + chip("mine", "1", "Van mij", filter.mine) + chip("mine", "0", "Iedereen", !filter.mine) + "</div>";
        html += "</div>";
        if (all) {
            var n = onPlan.filter(matches).length;
            html += '<div class="gl-v2-pp-pop-foot"><button type="button" class="gl-v2-btn gl-v2-btn-secondary" data-act="reset">Wissen</button><button type="button" class="gl-v2-btn gl-v2-btn-primary" data-act="close">Toon ' + plural(n, "punt", "punten") + "</button></div>";
        }
        pop.innerHTML = html;
    }
    function openPop(type, anchor) {
        if (window.innerWidth < 768) type = "all";   // gsm: één blad met alle filters
        if (popType === type) { closePop(); return; }
        closePop(); setPanel(false);
        popType = type;
        var pop = $("#pp-pop"), box = root.getBoundingClientRect(), r = anchor.getBoundingClientRect();
        pop.classList.toggle("is-all", type === "all");
        renderPop(); pop.hidden = false;
        pop.style.setProperty("--pp-x", Math.max(8, Math.min(r.left - box.left, box.width - pop.offsetWidth - 8)) + "px");
        pop.style.setProperty("--pp-y", (r.bottom - box.top + 6) + "px");
        anchor.setAttribute("aria-expanded", "true");
        root.classList.add("is-pop-open");
    }
    function closePop() {
        popType = null; $("#pp-pop").hidden = true; root.classList.remove("is-pop-open");
        $$("[data-filter]", root).forEach(function (b) { b.setAttribute("aria-expanded", "false"); });
    }
    function filtersChanged() { renderPop(); refreshPins(); updateHead(); }

    // ── plannen: paneel (gsm: bottom sheet) ──
    function planRow(p, withUnit) {
        var n = familyOpen(p);
        return '<button type="button" class="gl-v2-pp-item' + (isActive(p) ? " is-active" : "") + '" data-key="' + esc(p.key) + '"><span class="gl-v2-pp-thumb" aria-hidden="true">' + esc(shortPlan(p.name)) + "</span>" +
            '<span class="gl-v2-pp-item-name">' + esc(p.name) + version(p) + (withUnit ? "<small>" + esc(groupOf(p)) + "</small>" : "") + "</span>" +
            '<span class="gl-v2-pp-item-count' + (n ? " has-pins" : "") + '">' + n + "</span></button>";
    }
    function renderList() {
        var q = ($("#pp-search").value || "").trim().toLowerCase(), host = $("#pp-list"), html = "";
        var all = listPlans();
        $("#pp-panel-title").textContent = "Plannen · " + all.length;
        $('#pp-tabs [data-tab="all"]').textContent = "Alle " + all.length;
        $('#pp-tabs [data-tab="pins"]').textContent = "Met punten " + all.filter(familyOpen).length;
        var found = all.filter(function (p) {
            if (tab === "pins" && !familyOpen(p)) return false;
            if (!q) return true;
            var hay = (groupOf(p) + " " + p.name + " " + shortUnit(groupOf(p)) + " " + shortPlan(p.name)).toLowerCase();
            return q.split(/\s+/).every(function (w) { return hay.indexOf(w) >= 0; });   // ook "L3 gv"
        });
        var recentPlans = recent.map(planByKey).filter(Boolean).map(currentOf).filter(function (p, i, list) { return found.indexOf(p) >= 0 && list.indexOf(p) === i; });
        if (tab === "recent") {
            html = recentPlans.map(function (p) { return planRow(p, true); }).join("");
        } else {
            if (tab === "all" && !q) {
                var others = recentPlans.filter(function (p) { return !isActive(p); }).slice(0, 2);
                if (others.length) html += '<div class="gl-v2-pp-section">Recent bekeken</div>' + others.map(function (p) { return planRow(p, true); }).join("");
            }
            var list = groups(found);
            if (list.length) {
                var anyOpen = list.some(function (g) { return openGroups[g.name]; });
                html += '<div class="gl-v2-pp-section">Alle plannen<button type="button" data-act="toggle-all">' + (anyOpen ? "Alles inklappen" : "Alles uitklappen") + "</button></div>";
            }
            list.forEach(function (g) {
                var open = !!q || !!openGroups[g.name], n = g.plans.reduce(function (s, p) { return s + familyOpen(p); }, 0);
                html += '<button type="button" class="gl-v2-pp-group" data-group="' + esc(g.name) + '" aria-expanded="' + (open ? "true" : "false") + '"><i class="ph ph-caret-' + (open ? "down" : "right") + '" aria-hidden="true"></i><b>' + esc(g.name) + "</b><span>" + plural(g.plans.length, "plan", "plannen") + " · " + plural(n, "punt", "punten") + "</span></button>";
                if (open) html += g.plans.map(function (p) { return planRow(p, false); }).join("");
            });
        }
        host.innerHTML = html || '<div class="gl-v2-pp-empty">' + (!all.length ? "Nog geen plannen. Upload een PDF om punten op een plan aan te duiden." : tab === "recent" ? "Nog geen recent bekeken plannen." : "Geen plan gevonden.") + "</div>";
    }
    // smalle strook (computer): enkel de gekozen eenheid staat open met haar plannen
    function renderStrip() {
        var html = '<button type="button" class="gl-v2-pp-icon" data-act="panel" aria-label="Plannen tonen"><i class="ph ph-sidebar-simple" aria-hidden="true"></i></button>' +
            '<button type="button" class="gl-v2-pp-icon" data-act="search" aria-label="Plan zoeken (/)"><i class="ph ph-magnifying-glass" aria-hidden="true"></i></button><div class="gl-v2-pp-strip-list">';
        groups(listPlans()).forEach(function (g) {
            var n = g.plans.reduce(function (s, p) { return s + familyOpen(p); }, 0);
            if (g.name !== stripGroup) {
                html += '<button type="button" class="gl-v2-pp-strip-unit" data-group="' + esc(g.name) + '" title="' + esc(g.name) + '">' + esc(shortUnit(g.name)) + " · " + g.plans.length + (n ? '<span class="gl-v2-pp-badge">' + n + "</span>" : "") + "</button>";
                return;
            }
            html += '<span class="gl-v2-pp-strip-label">' + esc(shortUnit(g.name)) + "</span>";
            g.plans.forEach(function (p) {
                var c = familyOpen(p);
                html += '<button type="button" class="gl-v2-pp-strip-plan' + (isActive(p) ? " is-active" : "") + '" data-key="' + esc(p.key) + '" title="' + esc(planTitle(p)) + '" aria-label="' + esc(planTitle(p)) + '">' + esc(shortPlan(p.name)) + (c ? '<span class="gl-v2-pp-badge">' + c + "</span>" : "") + "</button>";
            });
        });
        html += "</div>";
        if (data.canWrite) html += '<button type="button" class="gl-v2-pp-icon js-pp-upload" aria-label="Plan uploaden"><i class="ph ph-upload-simple" aria-hidden="true"></i></button>';
        $("#pp-strip").innerHTML = html;
    }
    function setPanel(open, focusSearch) {
        if (open) { closePop(); renderList(); }
        $("#pp-panel").hidden = !open;
        root.classList.toggle("is-panel-open", !!open);
        $$(".js-pp-panel", root).forEach(function (b) { b.setAttribute("aria-expanded", open ? "true" : "false"); });
        if (open && focusSearch) $("#pp-search").focus();
    }

    // ── plan ──
    function viewerPins() {
        return visiblePins().map(function (p) {
            return { id: p.id, page: p.page, x: p.x, y: p.y, status: p.status, text: String(p.nr).replace(/^P-0*/, ""), label: p.nr + " · " + p.title, selected: !!activePin && activePin.id === p.id, movable: !!data.canWrite && !p.closed };
        });
    }
    function refreshPins() { if (viewer) viewer.setPins(viewerPins()); }
    // pin slepen: enkel de pin verschuift (plan en pagina blijven), opslaan meteen
    function movePin(viewPin, page, x, y) {
        var pin = pins.filter(function (p) { return p.id === viewPin.id; })[0]; if (!pin) return null;
        var tpl = root.dataset.movePinUrl, tokenEl = document.querySelector("#pp-status-form input[name=__RequestVerificationToken]");
        if (!tpl || !tokenEl) return null;
        var fd = new FormData(); fd.append("planX", x); fd.append("planY", y); fd.append("planPage", page); fd.append("__RequestVerificationToken", tokenEl.value);
        return fetch(tpl.replace(/\/0(\?.*)?$/, "/" + pin.id), { method: "POST", body: fd, credentials: "same-origin" })
            .then(function (r) { return r.json(); })
            .then(function (j) { if (j && j.ok) { pin.x = x; pin.y = y; return { ok: true }; } toast((j && j.error) || "Verplaatsen mislukt."); return { ok: false }; })
            .catch(function () { toast("Verplaatsen mislukt. Controleer je verbinding."); return { ok: false }; });
    }
    function toast(msg) {
        var t = document.createElement("div"); t.className = "gl-v2-pp-toast"; t.setAttribute("role", "status"); t.textContent = msg;
        document.body.appendChild(t); setTimeout(function () { t.classList.add("is-out"); }, 2600); setTimeout(function () { t.remove(); }, 3100);
    }
    function ensureViewer() {
        if (viewer) return viewer;
        viewer = window.PuntPlanViewer.create($("#pp-viewer"), {
            bar: false, wheelZoom: true, mousePan: true, mouseDrag: true,
            onPick: function (pin) { pickPin(pin.id); },
            onPlace: data.canWrite ? function (page, x, y) {
                if (card && card.movingId()) { card.moveTo(page, x, y); return; }
                var pl = planByKey(activeKey); if (!pl || !quick) return;
                if (activePin && !quick.isPlacing() && !quick.isOpen()) { closeDetail(); return; }   // eerst de open kaart sluiten, de volgende klik zet een punt
                if (activePin) closeDetail();
                quick.tap(pl, page, x, y);
            } : null,
            onMarkerMove: data.canWrite ? function (page, x, y) { if (card && card.movingId()) card.moved(page, x, y); else if (quick) quick.move(page, x, y); } : null,
            onView: function () { if (quick) quick.position(); if (card) card.position(); },
            onMove: data.canWrite ? movePin : null,
            onPage: function (page, total) { currentPage = page; totalPages = total; updateHead(); },
            onZoom: function (z) { $("#pp-zoom").textContent = Math.round(z * 100) + "%"; }
        });
        return viewer;
    }
    // een half ingevuld nieuw punt niet zomaar weggooien
    function leaveQuick() {
        if (!quick) return true;
        if (quick.isDirty()) { toast("Bewaar of sluit eerst het nieuwe punt."); return false; }
        quick.close();
        return true;
    }
    // het gekozen plan staat in het adres, zodat je na een punt openen (of verwijderen) op hetzelfde plan terugkomt
    function rememberInUrl(key) {
        try {
            var url = new URL(window.location.href);
            url.searchParams.set("key", key); url.searchParams.delete("issue");
            window.history.replaceState(window.history.state, "", url.pathname + url.search);
        } catch (e) { /* oude browser: dan opent het standaardplan */ }
    }
    function selectPlan(key, startPage) {
        if (key !== activeKey && !leaveQuick()) return;
        if (key !== activeKey && card) card.cancelMove();
        var p = planByKey(key);
        activeKey = p ? key : null; activePin = null; currentPage = startPage || 1; totalPages = 0;
        if (p) {
            recent = [key].concat(recent.filter(function (k) { return k !== key; })).slice(0, 6);
            store(recentKey, recent);
            stripGroup = groupOf(p); openGroups[stripGroup] = true;
            rememberInUrl(key);
        }
        filter.unit = null; filter.contractor = null;   // die keuzes horen bij de punten van één plan
        renderList(); renderStrip(); renderDetail();
        ensureViewer().setMarker(null);
        if (!p) { viewer.load(null); updateHead(); return; }
        viewer.setPins(viewerPins());
        viewer.load(p.url, currentPage, p.kind).then(refreshPins);
        updateHead();
    }

    // ── pin-kaart (gl-v2-punt-kaart.js) ──
    function pickPin(id) {
        var pin = pins.filter(function (p) { return p.id === id; })[0]; if (!pin || !leaveQuick()) return;
        closePop(); setPanel(false);
        if (card) card.cancelMove();
        if (pin.planKey !== activeKey) selectPlan(pin.planKey, pin.page);
        activePin = pin;
        refreshPins();
        if (viewer && totalPages && (pin.page || 1) !== currentPage) viewer.goto(pin.page || 1);
        renderDetail(); updateHead();
    }
    function closeDetail() { activePin = null; refreshPins(); renderDetail(); updateHead(); }
    function step(dir) {
        var list = pinsOf(activeKey).filter(matches).sort(function (a, b) { return String(a.nr).localeCompare(String(b.nr)); });
        if (!list.length) return;
        var i = list.map(function (p) { return p.id; }).indexOf(activePin ? activePin.id : -1);
        pickPin(list[(i + dir + list.length) % list.length].id);
    }
    function renderDetail() {
        if (!card) return;
        if (activePin) card.show(activePin); else card.hide();
    }

    // ── events ──
    $$(".js-pp-panel", root).forEach(function (b) { b.addEventListener("click", function () { setPanel($("#pp-panel").hidden); }); });
    $("#pp-panel-close").addEventListener("click", function () { setPanel(false); });
    $("#pp-backdrop").addEventListener("click", function () { setPanel(false); closePop(); });
    $("#pp-search").addEventListener("input", renderList);
    $("#pp-tabs").addEventListener("click", function (e) {
        var b = e.target.closest("[data-tab]"); if (!b) return;
        tab = b.dataset.tab;
        $$("[data-tab]", this).forEach(function (x) { x.classList.toggle("is-active", x === b); });
        renderList();
    });
    $("#pp-list").addEventListener("click", function (e) {
        var item = e.target.closest(".gl-v2-pp-item");
        if (item) { selectPlan(item.dataset.key, 1); setPanel(false); return; }
        var g = e.target.closest(".gl-v2-pp-group");
        if (g) { openGroups[g.dataset.group] = !openGroups[g.dataset.group]; renderList(); return; }
        if (e.target.closest('[data-act="toggle-all"]')) {
            var names = groups(listPlans()).map(function (x) { return x.name; }), anyOpen = names.some(function (n) { return openGroups[n]; });
            names.forEach(function (n) { openGroups[n] = !anyOpen; });
            renderList();
        }
    });
    $("#pp-strip").addEventListener("click", function (e) {
        var b = e.target.closest("button"); if (!b) return;
        if (b.dataset.key) selectPlan(b.dataset.key, 1);
        else if (b.dataset.group) { stripGroup = b.dataset.group; renderStrip(); }
        else if (b.dataset.act) setPanel(true, b.dataset.act === "search");
    });

    $$("[data-filter]", root).forEach(function (b) { b.addEventListener("click", function () { openPop(b.dataset.filter, b); }); });
    $("#pp-mine").addEventListener("click", function () { filter.mine = !filter.mine; filtersChanged(); });
    $("#pp-pop").addEventListener("click", function (e) {
        e.stopPropagation();   // de inhoud wordt hertekend: de klik mag daarna niet als "buiten het menu" tellen
        var b = e.target.closest("button"); if (!b) return;
        var act = b.dataset.act;
        if (act === "close") { closePop(); return; }
        if (act === "reset") resetFilters();
        else if (act === "status-open") filter.statuses = OPEN_STATUSES.slice();
        else if (act === "status-all") filter.statuses = STATUSES.map(function (s) { return s[0]; });
        else if (b.dataset.group === "status") {
            var v = +b.dataset.value, i = filter.statuses.indexOf(v);
            if (i < 0) filter.statuses.push(v); else filter.statuses.splice(i, 1);
        } else if (b.dataset.group === "mine") filter.mine = b.dataset.value === "1";
        else if (b.dataset.group) {
            filter[b.dataset.group] = b.dataset.value === "*" ? null : b.dataset.value;
            if (popType !== "all") { closePop(); refreshPins(); updateHead(); return; }
        }
        filtersChanged();
    });
    document.addEventListener("click", function (e) {
        if (popType && !e.target.closest("#pp-pop, [data-filter]")) closePop();
    });

    $("#pp-prev").addEventListener("click", function () { if (viewer) viewer.goto(currentPage - 1); });
    $("#pp-next").addEventListener("click", function () { if (viewer) viewer.goto(currentPage + 1); });
    $("#pp-zoom-in").addEventListener("click", function () { if (viewer) viewer.zoomBy(0.25); });
    $("#pp-zoom-out").addEventListener("click", function () { if (viewer) viewer.zoomBy(-0.25); });
    $("#pp-zoom-fit").addEventListener("click", function () { if (viewer) viewer.fit(); });

    document.addEventListener("keydown", function (e) {
        var typing = e.target.closest && e.target.closest("input, textarea, select, [contenteditable]");
        if (e.key === "/" && !typing && !document.querySelector(".modal.show")) { e.preventDefault(); setPanel(true, true); return; }
        if (e.key !== "Escape") return;
        if (quick && (quick.isOpen() || quick.isPlacing())) quick.close();
        else if (popType) closePop();
        else if (!$("#pp-panel").hidden) setPanel(false);
        else if (card && card.movingId()) card.cancelMove();
        else if (activePin) closeDetail();
    });

    // de pagina is exact schermhoog: het plan vult alles onder de kop
    function fitStage() {
        var gap = window.innerWidth < 768 ? 0 : window.innerWidth < 1400 ? 8 : 12;
        var top = root.getBoundingClientRect().top + window.scrollY;
        root.style.height = Math.max(360, window.innerHeight - top - gap) + "px";
    }
    window.addEventListener("resize", fitStage);   // vóór de viewer geregistreerd, zodat die de nieuwe hoogte ziet
    fitStage();

    // ── plan uploaden ──
    var upModal = document.getElementById("pp-upload-modal");
    function openUpload() { if (upModal && window.bootstrap) window.bootstrap.Modal.getOrCreateInstance(upModal).show(); }
    document.addEventListener("click", function (e) { if (e.target.closest("#pp-upload-open, .js-pp-upload")) openUpload(); });
    var upForm = document.getElementById("pp-upload-form");
    if (upForm) upForm.addEventListener("submit", function (e) {
        e.preventDefault();
        var file = $("#pp-upload-file"), err = $("#pp-upload-err"); err.hidden = true;
        if (!file.files.length) { err.textContent = "Kies een PDF-bestand."; err.hidden = false; return; }
        var btn = $("#pp-upload-submit"); btn.disabled = true;
        fetch(upForm.action, { method: "POST", body: new FormData(upForm), credentials: "same-origin" }).then(function (r) { return r.json(); }).then(function (j) {
            if (!j.ok) { err.textContent = j.error || "Uploaden mislukt."; err.hidden = false; return; }
            window.location.href = window.location.pathname + "?key=" + encodeURIComponent(j.key);
        }).catch(function () { err.textContent = "Uploaden mislukt."; err.hidden = false; }).then(function () { btn.disabled = false; });
    });

    // ── pin-kaart ──
    if (window.PuntKaart) {
        card = window.PuntKaart.create({
            stage: root, canWrite: !!data.canWrite, statusNext: data.statusNext || {}, statusNextOwn: data.statusNextOwn || {}, statusNextSent: data.statusNextSent || {}, toast: toast, movePin: movePin,
            viewer: function () { return viewer; },
            token: function () { var t = document.querySelector("#pp-status-form input[name=__RequestVerificationToken]"); return t ? t.value : ""; },
            onClose: closeDetail, onStep: step,
            onChanged: function () { renderList(); renderStrip(); refreshPins(); updateHead(); }
        });
    }

    // ── planversies: banner en pins overzetten ──
    function movedTo(plan, list, positions) {
        list.forEach(function (m) {
            var pin = pins.filter(function (p) { return p.id === m.id; })[0]; if (!pin) return;
            var at = positions(m);
            pin.planKey = plan.key; pin.page = at.page; pin.x = at.x; pin.y = at.y;
        });
        activePin = null;
        selectPlan(plan.key, 1);
    }
    if (data.canWrite && window.PuntOverzetten) {
        transfer = window.PuntOverzetten.create({
            token: function () { var t = document.querySelector("#pp-status-form input[name=__RequestVerificationToken]"); return t ? t.value : ""; },
            toast: toast,
            onMoved: function (from, to, list) { movedTo(to, list, function (m) { return m; }); },
            onUndone: function (from, to, list) { movedTo(from, list, function (m) { return m.before; }); }
        });
    }
    $("#pp-version").addEventListener("click", function (e) {
        var b = e.target.closest("button"); if (!b) return;
        if (b.dataset.version) { if (card) card.cancelMove(); selectPlan(b.dataset.version, 1); return; }
        var p = planByKey(activeKey), source = p && sourceOf(p);
        if (!source || !transfer || !leaveQuick()) return;
        if (card) card.cancelMove();
        closePop(); setPanel(false); if (activePin) closeDetail();
        transfer.open(source, latestOf(p), pinsOf(source.key));
    });

    // ── nieuw punt ──
    if (data.canWrite && window.PuntSnel) {
        quick = window.PuntSnel.create({
            stage: root, data: data.quick, toast: toast,
            viewer: function () { return viewer; },
            token: function () { var t = document.querySelector("#pp-status-form input[name=__RequestVerificationToken]"); return t ? t.value : ""; },
            onSaved: function (pin) { pins.push(pin); renderList(); renderStrip(); refreshPins(); updateHead(); }
        });
    }
    document.addEventListener("click", function (e) {
        if (!e.target.closest(".js-pp-new")) return;
        var pl = planByKey(activeKey);
        if (card) card.cancelMove();
        if (!pl || !quick) { if (window.PuntPanel) window.PuntPanel.open("new", 0); return; }   // geen plan: het gewone formulier
        if (quick.isOpen()) return;
        closePop(); setPanel(false); if (activePin) closeDetail();
        quick.place(pl);
    });

    // bij veel plannen staat enkel de gekozen eenheid open
    openGroups = {};
    if (plans.length <= 12) groups(plans).forEach(function (g) { openGroups[g.name] = true; });

    if (data.selectedKey) {
        // zonder gerichte link: de versie waar de punten staan
        var first = planByKey(data.selectedKey);
        if (first && !/[?&](key|issue)=/i.test(window.location.search)) data.selectedKey = currentOf(first).key;
        selectPlan(data.selectedKey, 1);
        if (data.selectedIssueId) pickPin(data.selectedIssueId);
        // na "Pins overzetten?" bij het vervangen van een plan (?transfer=1): meteen de wizard openen
        if (/[?&]transfer=1/i.test(window.location.search)) {
            var go = $("#pp-version [data-transfer]");
            window.history.replaceState(null, "", window.location.href.replace(/([?&])transfer=1&?/i, "$1").replace(/[?&]$/, ""));
            if (go) go.click();
        }
    } else {
        selectPlan(null);
        if (!plans.length) setPanel(true);
    }
})();
