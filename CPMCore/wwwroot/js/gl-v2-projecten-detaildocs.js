/* gl-v2 layout-pilot — Projecten/DetailDocsV2 (design-handoff 17a-17e). Bindt: zoeken/filters/groepen, het
   detailpaneel (HTML-fragmenten van Projecten/DocumentPanelV2), de upload-dialoog (nieuw of revisie), verwachte
   documenten, koppelen, delen, ondertekenen, gunnen en verwijderen. Alles wat data wijzigt gaat via fetch naar
   een POST-endpoint (antiforgery-token in de header) en herlaadt daarna de pagina met het paneel weer open —
   de meldingen komen via TempData op de volgende pagina (DocJson in ProjectenController.DocsV2.cs). */
(function () {
    "use strict";

    var cfg = window.glV2DocsConfig;
    var root = document.getElementById("gl-v2-dd");
    if (!cfg || !root) return;

    var panel = document.getElementById("gl-v2-dd-panel");
    var panelBody = document.getElementById("gl-v2-dd-panel-body");
    var backdrop = document.getElementById("gl-v2-dd-backdrop");
    var table = document.getElementById("gl-v2-dd-table");
    var wideQuery = window.matchMedia("(min-width: 1200px)");

    // ── Helpers ────────────────────────────────────────────────────────────────────────────────
    function q(sel, scope) { return (scope || document).querySelector(sel); }
    function qa(sel, scope) { return Array.prototype.slice.call((scope || document).querySelectorAll(sel)); }
    function byId(id) { return document.getElementById(id); }

    // ── Aangepaste keuzelijsten (GlV2/_SelectList): de verborgen input draagt het oorspronkelijke id, dus .value lezen en
    //    "change"-luisteraars werken ongewijzigd. Zetten van een waarde moet ook de trigger bijwerken, dus via selSet. ──
    function selSet(id, value, fireChange) {
        var wrap = byId(id + "_select");
        var hidden = byId(id);
        if (!wrap || !hidden) return;
        var v = value == null ? "" : String(value);
        var trigger = wrap.querySelector(".gl-v2-select-trigger");
        var label = trigger ? trigger.querySelector(".gl-v2-select-trigger-label") : null;
        var panel = wrap.querySelector(".gl-v2-select-panel");
        var options = panel ? Array.prototype.slice.call(panel.querySelectorAll(".gl-v2-select-option")) : [];
        var match = options.filter(function (o) { return o.getAttribute("data-value") === v; })[0];
        options.forEach(function (o) { o.classList.toggle("is-selected", o === match); });
        var changed = hidden.value !== (match ? v : "");
        hidden.value = match ? v : "";
        if (label) label.textContent = match ? (match.querySelector("span") ? match.querySelector("span").textContent : match.textContent) : (wrap.getAttribute("data-placeholder") || "Kies …");
        if (trigger) trigger.classList.toggle("is-filled", !!match);
        if (changed && fireChange) hidden.dispatchEvent(new Event("change", { bubbles: true }));
    }
    function selText(id) {
        var wrap = byId(id + "_select");
        var o = wrap ? wrap.querySelector(".gl-v2-select-option.is-selected span") : null;
        return o ? o.textContent.trim() : "";
    }

    function token() {
        var input = q('input[name="__RequestVerificationToken"]');
        return input ? input.value : "";
    }

    function toast(tone, title, body) {
        if (window.GlV2Toast) window.GlV2Toast.show({ tone: tone, title: title, body: body });
    }

    function modalOf(id) {
        var el = byId(id);
        return el ? window.bootstrap.Modal.getOrCreateInstance(el) : null;
    }

    function toParams(obj) {
        var p = new URLSearchParams();
        Object.keys(obj).forEach(function (k) {
            var v = obj[k];
            if (v === undefined || v === null) return;
            if (Array.isArray(v)) { v.forEach(function (x) { p.append(k, x === null || x === undefined ? "" : x); }); }
            else p.append(k, v);
        });
        return p;
    }

    /** POST (form-encoded of FormData) → { ok, message, id }. Netwerk-/serverfouten worden een gewone fout. */
    function post(url, data) {
        var body = (data instanceof FormData || data instanceof URLSearchParams) ? data : toParams(data || {});
        return fetch(url, {
            method: "POST",
            credentials: "same-origin",
            headers: { "RequestVerificationToken": token(), "X-Requested-With": "XMLHttpRequest" },
            body: body
        }).then(function (r) {
            if (!r.ok) throw new Error("HTTP " + r.status);
            return r.json();
        }).catch(function () {
            return { ok: false, message: "De actie is mislukt (netwerk- of serverfout). Probeer opnieuw." };
        });
    }

    function pageUrl(params) {
        var u = new URL(window.location.href);
        ["open", "request"].forEach(function (k) { u.searchParams.delete(k); });
        Object.keys(params || {}).forEach(function (k) { if (params[k]) u.searchParams.set(k, params[k]); });
        return u.toString();
    }

    function reload(params) { window.location.assign(pageUrl(params)); }

    function pad2(n) { return n < 10 ? "0" + n : "" + n; }
    function isoToDisplay(iso) {
        var m = /^(\d{4})-(\d{2})-(\d{2})/.exec(iso || "");
        return m ? m[3] + "/" + m[2] + "/" + m[1] : "";
    }
    /** Zet een _DateField (verborgen ISO-waarde + tekstveld) programmatisch. */
    function setDate(id, iso) {
        var hidden = byId(id), text = byId(id + "_text");
        if (hidden) hidden.value = iso || "";
        if (text) text.value = isoToDisplay(iso);
    }

    function showError(id, msg) {
        var el = byId(id);
        if (!el) return;
        el.textContent = msg || "";
        el.hidden = !msg;
    }

    function withLoading(btn, fn) {
        if (window.GlV2Modal && btn) window.GlV2Modal.setButtonLoading(btn);
        return fn().then(function (res) {
            if (!res || !res.ok) {
                if (window.GlV2Modal && btn) window.GlV2Modal.clearButtonLoading(btn);
            }
            return res;
        });
    }

    // ── Confirm-dialoog (verwijderen, gunnen, afwijzen, ontkoppelen, handtekening) ────────────
    var confirmState = null;
    function confirmDialog(opts) {
        var m = byId("gl-v2-dd-confirm-modal");
        if (!m) return;
        var tone = opts.tone || "danger";
        var content = byId("gl-v2-dd-confirm-content");
        content.className = "modal-content is-" + tone;
        var icon = byId("gl-v2-dd-confirm-icon");
        icon.className = "gl-v2-modal-icon is-" + tone;
        icon.innerHTML = '<i class="ph ' + (opts.icon || (tone === "danger" ? "ph-trash" : tone === "warning" ? "ph-warning" : "ph-seal-check")) + '" aria-hidden="true"></i>';
        byId("gl-v2-dd-confirm-title").textContent = opts.title || "Zeker weten?";
        byId("gl-v2-dd-confirm-desc").textContent = opts.desc || "";
        var noteField = byId("gl-v2-dd-confirm-note-field");
        noteField.hidden = !opts.withNote;
        byId("gl-v2-dd-confirm-note").value = "";
        var ok = byId("gl-v2-dd-confirm-ok");
        ok.className = "gl-v2-btn " + (tone === "danger" ? "gl-v2-btn-danger" : tone === "warning" ? "gl-v2-btn-warning" : "gl-v2-btn-primary");
        ok.textContent = opts.okText || "Bevestigen";
        ok.disabled = false;
        confirmState = opts;
        modalOf("gl-v2-dd-confirm-modal").show();
    }

    (function bindConfirm() {
        var ok = byId("gl-v2-dd-confirm-ok");
        if (!ok) return;
        ok.addEventListener("click", function () {
            if (!confirmState || !confirmState.onOk) return;
            var note = byId("gl-v2-dd-confirm-note").value;
            var handler = confirmState.onOk;
            ok.disabled = true;
            handler(note, ok).then(function (res) {
                if (res && res.ok) return;
                ok.disabled = false;
                if (res) modalOf("gl-v2-dd-confirm-modal").hide(); // de foutmelding toonde done() al
            });
        });
    })();

    /** Standaard afhandeling van een mutatie: bij succes herladen (paneel open), bij fout een toast. */
    function done(res, params) {
        if (res && res.ok) { reload(params); return res; }
        toast("danger", "Niet gelukt", (res && res.message) || "Er ging iets mis.");
        return res;
    }

    // ── Filters, zoeken en groepen ────────────────────────────────────────────────────────────
    var state = { search: "", scope: "", aud: "", unit: "", perceel: "" };
    var collapsed = {};

    function refresh() {
        if (!table) return;
        var rows = qa("[data-doc-row]", table);
        var visibleByGroup = {};
        var shown = {};
        var terms = state.search.toLowerCase().split(/\s+/).filter(Boolean);
        rows.forEach(function (row) {
            var ok = true;
            var hay = row.getAttribute("data-search") || "";
            terms.forEach(function (t) { if (hay.indexOf(t) < 0) ok = false; });
            if (ok && state.scope) ok = (" " + row.getAttribute("data-scopes") + " ").indexOf(" " + state.scope + " ") >= 0;
            if (ok && state.aud) {
                var a = " " + row.getAttribute("data-audiences") + " ";
                if (state.aud === "niet") ok = a.indexOf(" klant ") < 0 && a.indexOf(" leverancier ") < 0 && row.getAttribute("data-kind") === "doc";
                else ok = a.indexOf(" " + state.aud + " ") >= 0;
            }
            if (ok && state.unit) ok = ("," + row.getAttribute("data-units") + ",").indexOf("," + state.unit + ",") >= 0;
            if (ok && state.perceel) ok = row.getAttribute("data-perceel") === state.perceel;
            var group = row.getAttribute("data-group"), parent = row.getAttribute("data-parent");
            if (ok) {
                visibleByGroup[group] = (visibleByGroup[group] || 0) + 1;
                if (parent) visibleByGroup[parent] = (visibleByGroup[parent] || 0) + 1;
                shown[row.getAttribute("data-kind") + row.getAttribute("data-id")] = 1;
            }
            row.hidden = !ok || !!collapsed[group] || !!(parent && collapsed[parent]);
        });
        qa("[data-group-row]", table).forEach(function (g) {
            var parent = g.getAttribute("data-parent");
            g.hidden = !visibleByGroup[g.getAttribute("data-group")] || !!(parent && collapsed[parent]);
        });
        var none = byId("gl-v2-dd-no-results");
        var total = Object.keys(shown).length;
        if (none) none.hidden = total > 0;
        var label = byId("gl-v2-dd-shown");
        if (label && (state.search || state.scope || state.aud || state.unit || state.perceel)) label.textContent = total + " gevonden · gefilterd";
    }

    var searchInput = byId("gl-v2-dd-search");
    var searchClear = byId("gl-v2-dd-search-clear");
    if (searchInput) {
        searchInput.addEventListener("input", function () {
            state.search = searchInput.value.trim();
            if (searchClear) searchClear.hidden = !state.search;
            refresh();
        });
    }
    if (searchClear) {
        searchClear.hidden = true;
        searchClear.addEventListener("click", function () { searchInput.value = ""; state.search = ""; searchClear.hidden = true; refresh(); searchInput.focus(); });
    }

    qa(".gl-v2-dd-chipbtn").forEach(function (b) {
        b.addEventListener("click", function () {
            if (b.disabled) return;
            state.scope = b.getAttribute("data-scope") || "";
            qa(".gl-v2-dd-chipbtn").forEach(function (x) { x.classList.toggle("is-active", x === b); });
            refresh();
        });
    });

    function bindMenuFilter(menuId, attr, key, labelId, btnId, allLabel) {
        var menu = byId(menuId);
        if (!menu) return;
        menu.addEventListener("click", function (e) {
            var item = e.target.closest("[data-" + attr + "]");
            if (!item) return;
            e.preventDefault();
            var v = item.getAttribute("data-" + attr) || "";
            state[key] = v;
            var label = byId(labelId);
            if (label) label.textContent = v ? item.textContent.trim() : allLabel;
            var btn = byId(btnId);
            if (btn) btn.classList.toggle("is-set", !!v);
            if (window.GlV2Menu) window.GlV2Menu.closeAll();
            refresh();
        });
    }
    bindMenuFilter("gl-v2-dd-aud-menu", "aud", "aud", "gl-v2-dd-aud-label", "gl-v2-dd-aud-btn", "iedereen");
    bindMenuFilter("gl-v2-dd-unit-menu", "unit", "unit", "gl-v2-dd-unit-label", "gl-v2-dd-unit-btn", "alle");
    bindMenuFilter("gl-v2-dd-perceel-menu", "perceel", "perceel", "gl-v2-dd-perceel-label", "gl-v2-dd-perceel-btn", "alle");

    if (table) {
        table.addEventListener("click", function (e) {
            var toggle = e.target.closest("[data-group-toggle]");
            if (toggle) {
                var key = toggle.getAttribute("data-group-toggle");
                collapsed[key] = !collapsed[key];
                toggle.setAttribute("aria-expanded", collapsed[key] ? "false" : "true");
                refresh();
                return;
            }
            // Klik op de rij (buiten knoppen/menu's/links) opent het paneel
            if (e.target.closest(".js-gl-v2-menu-trigger, .gl-v2-menu, a")) return;
            var row = e.target.closest("[data-doc-row]");
            if (row) openPanel(row.getAttribute("data-kind"), row.getAttribute("data-id"));
        });
    }

    // ── Detailpaneel ──────────────────────────────────────────────────────────────────────────
    var panelCtx = { kind: null, id: null };

    function markSelected() {
        qa("[data-doc-row]").forEach(function (r) {
            r.classList.toggle("is-selected", r.getAttribute("data-kind") === panelCtx.kind && r.getAttribute("data-id") === String(panelCtx.id));
        });
    }

    function openPanel(kind, id) {
        if (!panel || !id) return;
        panelCtx = { kind: kind, id: id };
        markSelected();
        panelBody.innerHTML = '<div class="gl-v2-dd-panel-loading">Laden …</div>';
        panel.hidden = false;
        root.classList.add("is-panel-open");
        if (!wideQuery.matches) {
            backdrop.hidden = false;
            requestAnimationFrame(function () { panel.classList.add("is-open"); });
        } else panel.classList.add("is-open");
        var url = (kind === "request" ? cfg.urls.requestPanel : kind === "plan" ? cfg.urls.planPanel : cfg.urls.panel) + "?projectid=" + cfg.projectId + "&id=" + encodeURIComponent(id);
        fetch(url, { credentials: "same-origin" }).then(function (r) {
            if (!r.ok) throw new Error("HTTP " + r.status);
            return r.text();
        }).then(function (html) {
            if (panelCtx.id !== id) return;
            panelBody.innerHTML = html;
            drawPlanPreview();
        }).catch(function () {
            panelBody.innerHTML = '<div class="gl-v2-dd-panel-loading">Het detail kon niet geladen worden.</div>';
        });
    }

    // Voorbeeld van een plan: de afbeelding zelf, of de eerste pagina van de pdf (pdf.js, enkel geladen in de mappen Plannen en Verkoop)
    function drawPlanPreview() {
        var box = q("[data-plan-preview]", panelBody);
        if (!box) return;
        var url = box.getAttribute("data-plan-preview"), ph = q(".gl-v2-dd-p-preview-ph", box);
        function show(node) { if (ph) ph.replaceWith(node); }
        function fail() { var t = q("[data-plan-preview-text]", box); if (t) t.textContent = "Geen voorbeeld beschikbaar"; }
        if (!url) { fail(); return; }
        if (box.getAttribute("data-ext") !== "PDF") {
            var img = new Image(); img.alt = "Voorbeeld van het plan";
            img.onload = function () { show(img); }; img.onerror = fail; img.src = url;
            return;
        }
        var lib = window.pdfjsLib;
        if (!lib) { fail(); return; }
        lib.GlobalWorkerOptions.workerSrc = "/lib/vendor/pdfjs-3.11.174/pdf.worker.min.js";
        lib.getDocument(url).promise.then(function (pdf) { return pdf.getPage(1); }).then(function (page) {
            var size = page.getViewport({ scale: 1 });
            // zo breed als het kader; 2x zo scherp, zodat de lijnen leesbaar blijven
            var scale = (box.clientWidth || 320) / size.width * 2;
            var view = page.getViewport({ scale: scale });
            var canvas = document.createElement("canvas");
            canvas.width = Math.floor(view.width); canvas.height = Math.floor(view.height);
            return page.render({ canvasContext: canvas.getContext("2d"), viewport: view }).promise.then(function () { show(canvas); });
        }).catch(fail);
    }

    function closePanel() {
        if (!panel || panel.hidden) return;
        panel.classList.remove("is-open");
        if (backdrop) backdrop.hidden = true;
        panelCtx = { kind: null, id: null };
        markSelected();
        root.classList.remove("is-panel-open");
        if (wideQuery.matches) panel.hidden = true;
        else setTimeout(function () { if (!panel.classList.contains("is-open")) panel.hidden = true; }, 230);
    }

    document.addEventListener("click", function (e) {
        if (e.target.closest(".js-gl-v2-dd-close")) { e.preventDefault(); closePanel(); }
        var opener = e.target.closest("[data-open-panel]");
        if (opener) {
            e.preventDefault();
            var row = opener.closest("[data-doc-row]");
            var kind = opener.getAttribute("data-kind") || (row && row.getAttribute("data-kind"));
            var id = opener.getAttribute("data-id") || (row && row.getAttribute("data-id"));
            if (window.GlV2Menu) window.GlV2Menu.closeAll();
            if (kind && id) openPanel(kind, id);
        }
    });
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && panel && !panel.hidden && !q(".modal.show")) closePanel();
    });
    wideQuery.addEventListener("change", function () {
        // Bij wisselen van breedte de open/dicht-toestand van het paneel opnieuw rechtzetten
        if (!panel || panel.hidden) return;
        if (wideQuery.matches) { backdrop.hidden = true; panel.classList.add("is-open"); }
        else { backdrop.hidden = false; panel.classList.add("is-open"); }
    });

    // ── Upload-dialoog (17b) ──────────────────────────────────────────────────────────────────
    var up = {
        form: byId("gl-v2-dd-upload-form"),
        file: byId("gl-v2-dd-up-file"),
        drop: byId("gl-v2-dd-up-file_zone"),
        links: [],           // [{ key: "unit:12", label: "Lot 1", type: "unit" }]
        options: null        // cache van DocumentReplaceOptionsV2
    };

    // "Wat is dit?": het gedeelde GlV2/_Segmented (knoppen, data-mode); de gekozen waarde gaat via het verborgen veld "mode" mee
    function upModeRadio() { var b = q("#gl-v2-dd-up-what button.is-active", up.form); return b ? b.getAttribute("data-mode") : "new"; }
    function upSetMode(v) { qa("#gl-v2-dd-up-what button", up.form).forEach(function (b) { var on = b.getAttribute("data-mode") === v; b.classList.toggle("is-active", on); b.setAttribute("aria-pressed", on ? "true" : "false"); }); }

    function upRenderLinks() {
        var host = byId("gl-v2-dd-up-linkchips");
        host.innerHTML = "";
        up.links.forEach(function (l) {
            var chip = document.createElement("span");
            chip.className = "gl-v2-dd-linkchip is-" + (l.type === "company" ? "company" : l.type);
            chip.appendChild(document.createTextNode(l.label));
            var b = document.createElement("button");
            b.type = "button";
            b.setAttribute("aria-label", l.label + " ontkoppelen");
            b.innerHTML = '<i class="ph ph-x" aria-hidden="true"></i>';
            b.addEventListener("click", function () {
                up.links = up.links.filter(function (x) { return x.key !== l.key; });
                upRenderLinks();
            });
            chip.appendChild(b);
            host.appendChild(chip);
        });
        var hasClient = up.links.some(function (l) { return l.type === "unit" || l.type === "client"; });
        var hasCompany = up.links.some(function (l) { return l.type === "company"; });
        byId("gl-v2-dd-up-share-clients-hint").textContent = hasClient ? "zichtbaar voor de koper van de gekoppelde eenheid of de gekoppelde klant" : "zonder koppeling: zichtbaar voor alle kopers van het project (bv. een brochure)";
        var sup = byId("gl-v2-dd-up-share-suppliers");
        sup.disabled = !hasCompany;
        if (!hasCompany) sup.checked = false;
        byId("gl-v2-dd-up-share-suppliers-hint").textContent = hasCompany ? "zichtbaar voor de gekoppelde leverancier(s)" : "koppel eerst een leverancier";
    }

    function upAddLink(key, label) {
        if (!key) return;
        var type = key.split(":")[0];
        if (up.links.some(function (l) { return l.key === key; })) return;
        up.links.push({ key: key, label: label, type: type });
        upRenderLinks();
    }

    /** Voegt een koppeling toe op basis van de sleutel ("unit:12") als die bekend is; een leeg/0-id doet niets. */
    function upAddLinkByKey(key, id) {
        var meta = id ? (cfg.linkMeta || {})[key] : null;
        if (meta) upAddLink(key, meta.label);
    }

    function upSuggestFor(select, boxId, textId, yesId) {
        var meta = (cfg.linkMeta || {})[select.value];
        var box = byId(boxId);
        if (!meta || !meta.buyer || select.value.indexOf("unit:") !== 0) { if (box) box.hidden = true; return null; }
        var buyerId = meta.buyer;
        var buyerName = meta.buyerName;
        if (!buyerId || !buyerName) { if (box) box.hidden = true; return null; }
        byId(textId).textContent = buyerName + " is koper van " + (meta.label || selText(select.id)) + " — ook koppelen?";
        if (box) box.hidden = false;
        return { key: "client:" + buyerId, label: buyerName };
    }

    var upSuggestion = null;
    var upAddSelect = byId("gl-v2-dd-up-linkadd");
    if (upAddSelect) {
        upAddSelect.addEventListener("change", function () {
            var meta = (cfg.linkMeta || {})[upAddSelect.value];
            if (!upAddSelect.value) return;
            upAddLink(upAddSelect.value, (meta && meta.label) || selText("gl-v2-dd-up-linkadd"));
            var sug = upSuggestFor(upAddSelect, "gl-v2-dd-up-suggest", "gl-v2-dd-up-suggest-text");
            upSuggestion = sug && !up.links.some(function (l) { return l.key === sug.key; }) ? sug : null;
            if (!upSuggestion) byId("gl-v2-dd-up-suggest").hidden = true;
            selSet("gl-v2-dd-up-linkadd", "");
        });
    }
    var upSuggestYes = byId("gl-v2-dd-up-suggest-yes");
    if (upSuggestYes) upSuggestYes.addEventListener("click", function () {
        if (upSuggestion) upAddLink(upSuggestion.key, upSuggestion.label);
        upSuggestion = null;
        byId("gl-v2-dd-up-suggest").hidden = true;
    });

    // Bestand kiezen of slepen: het gedeelde GlV2/_Dropzone (inline) toont naam en grootte en controleert; wij vullen de naam van het document in.
    if (up.drop) up.drop.addEventListener("gl-v2:dropzone-change", function (e) {
        var file = e.detail.file; if (!file) return;
        var name = byId("gl-v2-dd-up-name");
        if (name && !name.value.trim() && upModeRadio() === "new" && !byId("gl-v2-dd-up-request").value) name.value = file.name.replace(/\.[^.]+$/, "");
    });

    /** Toont/verbergt velden naargelang nieuw / revisie / vervulling van een verwacht document. */
    function upApplyMode() {
        var revision = upModeRadio() === "revision";
        var hasDoc = !!byId("gl-v2-dd-up-document").value;
        byId("gl-v2-dd-up-replaces-field").hidden = !revision;
        // Bij een revisie van een bestaand document worden naam/map/koppelingen/delen overgenomen
        var inherit = revision && hasDoc;
        qa("[data-dd-new-only]", up.form).forEach(function (el) { el.hidden = inherit; });
        byId("gl-v2-dd-up-links-field").hidden = inherit;
        byId("gl-v2-dd-up-what-field").hidden = !!byId("gl-v2-dd-up-request").value && !revision;
        byId("gl-v2-dd-up-mode").value = inherit ? "revision" : "new";
        // Uitvoeringsplan: enkel bestand, naam, map en eenheid
        var plan = upIsPlan();
        qa("[data-dd-plan-only]", up.form).forEach(function (el) { el.hidden = !plan; });
        qa("[data-dd-not-plan]", up.form).forEach(function (el) {
            el.hidden = plan || (inherit && (el.hasAttribute("data-dd-new-only") || el.id === "gl-v2-dd-up-links-field"));
        });
        upApplyFolderKind();
    }

    function upIsPlan() {
        return upModeRadio() === "new" && !byId("gl-v2-dd-up-request").value && byId("gl-v2-dd-up-type").value === "plan";
    }

    function upApplyFolderKind() {
        var offer = ((cfg.folderKinds || {})[byId("gl-v2-dd-up-folder").value] === "offertes") || (upModeRadio() === "revision" && !!byId("gl-v2-dd-up-document").value);
        byId("gl-v2-dd-up-offer").style.display = offer && !upIsPlan() ? "contents" : "none";
        var perceelWrap = byId("gl-v2-dd-up-perceel").closest(".gl-v2-field");
        if (perceelWrap) perceelWrap.hidden = upModeRadio() === "revision" && !!byId("gl-v2-dd-up-document").value;
    }

    function upLoadOptions() {
        if (up.options) return Promise.resolve(up.options);
        return fetch(cfg.urls.replaceOptions + "?projectid=" + cfg.projectId, { credentials: "same-origin" })
            .then(function (r) { return r.json(); })
            .then(function (list) { up.options = list; return list; })
            .catch(function () { up.options = []; return []; });
    }

    function upFillReplaces(selected) {
        return upLoadOptions().then(function (list) {
            var items = [];
            up.replaceNames = {};
            list.forEach(function (o) {
                if (o.frozen) return;
                var key = (o.kind === "request" ? "req:" : "doc:") + o.id;
                up.replaceNames[key] = o.name;
                items.push({ value: key, text: o.name + (o.missing ? " · ontbreekt" : "") + " — " + o.folder + (o.units && o.units.length ? " · " + o.units.join(", ") : "") });
            });
            window.GlV2Select.setItems(byId("gl-v2-dd-up-replaces_select"), items, selected || "", "Kies een document …");
        });
    }

    var upReplaces = byId("gl-v2-dd-up-replaces");
    if (upReplaces) upReplaces.addEventListener("change", function () {
        var v = upReplaces.value;
        byId("gl-v2-dd-up-document").value = "";
        byId("gl-v2-dd-up-request").value = "";
        if (v.indexOf("doc:") === 0) byId("gl-v2-dd-up-document").value = v.substring(4);
        if (v.indexOf("req:") === 0) {
            byId("gl-v2-dd-up-request").value = v.substring(4);
            byId("gl-v2-dd-up-name").value = (up.replaceNames || {})[v] || "";
        }
        upApplyMode();
    });
    qa("#gl-v2-dd-up-what button", up.form).forEach(function (btn) {
        btn.addEventListener("click", function () {
            upSetMode(btn.getAttribute("data-mode"));
            if (upModeRadio() === "revision") upFillReplaces(); else { byId("gl-v2-dd-up-document").value = ""; byId("gl-v2-dd-up-request").value = ""; }
            upApplyMode();
        });
    });
    var upFolder = byId("gl-v2-dd-up-folder");
    // Een uitvoeringsplan hoort altijd in de map Plannen: soort en map volgen elkaar
    var upType = byId("gl-v2-dd-up-type");
    if (upFolder) upFolder.addEventListener("change", function () {
        var plans = String(cfg.plansFolderId);
        if (upFolder.value === plans && !upType.value) selSet("gl-v2-dd-up-type", "plan");
        else if (upFolder.value !== plans && upType.value === "plan") selSet("gl-v2-dd-up-type", "");
        upApplyMode();
    });
    if (upType) upType.addEventListener("change", function () {
        if (upType.value === "plan") {
            selSet("gl-v2-dd-up-folder", cfg.plansFolderId);
            var unit = up.links.filter(function (l) { return l.type === "unit"; })[0];
            if (unit) selSet("gl-v2-dd-up-planunit", unit.key.split(":")[1]);
        }
        upApplyMode();
    });

    function openUpload(opts) {
        opts = opts || {};
        up.form.reset();
        // form.reset() zet enkel de verborgen waarden terug, niet de tekst in de aangepaste keuzelijsten.
        selSet("gl-v2-dd-up-folder", cfg.activeFolderId || "");
        // vanuit de map Plannen staat "Uitvoeringsplan" al klaar
        var inPlans = !opts.documentId && !opts.requestId && cfg.plansFolderId && cfg.activeFolderId === cfg.plansFolderId;
        selSet("gl-v2-dd-up-type", inPlans ? "plan" : "");
        selSet("gl-v2-dd-up-planunit", cfg.filterUnitId || "0");
        selSet("gl-v2-dd-up-status", "2");
        selSet("gl-v2-dd-up-linkadd", "");
        selSet("gl-v2-dd-up-replaces", "");
        up.links = [];
        upSuggestion = null;
        byId("gl-v2-dd-up-suggest").hidden = true;
        if (window.GlV2Dropzone) window.GlV2Dropzone.reset(up.drop);
        showError("gl-v2-dd-up-error", "");
        setDate("gl-v2-dd-up-date", new Date().getFullYear() + "-" + pad2(new Date().getMonth() + 1) + "-" + pad2(new Date().getDate()));
        setDate("gl-v2-dd-up-expires", "");
        byId("gl-v2-dd-up-document").value = opts.documentId || "";
        byId("gl-v2-dd-up-request").value = opts.requestId || "";
        byId("gl-v2-dd-up-mode").value = opts.documentId ? "revision" : "new";

        // Standaard koppelen aan het actieve entiteitsfilter (bv. ?unit=12)
        if (!opts.documentId) {
            upAddLinkByKey("unit:" + cfg.filterUnitId, cfg.filterUnitId);
            upAddLinkByKey("client:" + cfg.filterClientId, cfg.filterClientId);
            upAddLinkByKey("company:" + cfg.filterCompanyId, cfg.filterCompanyId);
        }
        upRenderLinks();

        upSetMode(opts.documentId ? "revision" : "new");
        if (opts.documentId) {
            byId("gl-v2-dd-upload-title").textContent = "Nieuwe revisie uploaden";
            upFillReplaces("doc:" + opts.documentId).then(upApplyMode);
        } else if (opts.requestId) {
            byId("gl-v2-dd-upload-title").textContent = "Verwacht document uploaden";
            byId("gl-v2-dd-up-name").value = opts.requestName || "";
            if (opts.folderId) selSet("gl-v2-dd-up-folder", opts.folderId);
            upAddLinkByKey("unit:" + opts.unitId, opts.unitId);
            upAddLinkByKey("company:" + opts.companyId, opts.companyId);
            if (opts.expiryYears && opts.dateIso) { /* vervaldatum volgt server-side uit de aanvraag */ }
            upApplyMode();
        } else {
            byId("gl-v2-dd-upload-title").textContent = "Document uploaden";
            upApplyMode();
        }
        modalOf("gl-v2-dd-upload-modal").show();
    }

    if (up.form) up.form.addEventListener("submit", function (e) {
        e.preventDefault();
        showError("gl-v2-dd-up-error", "");
        var mode = byId("gl-v2-dd-up-mode").value;
        var documentId = byId("gl-v2-dd-up-document").value;
        var requestId = byId("gl-v2-dd-up-request").value;
        if (!up.file.files || !up.file.files[0]) return showError("gl-v2-dd-up-error", "Kies eerst een bestand.");
        if (upModeRadio() === "revision" && !documentId && !requestId) return showError("gl-v2-dd-up-error", "Kies het document dat je vervangt.");
        if (mode !== "revision" && !requestId && !byId("gl-v2-dd-up-name").value.trim()) return showError("gl-v2-dd-up-error", "Geef het document een naam.");
        var fd = new FormData(up.form);
        if (upIsPlan()) return upSendPlan(fd);
        fd.delete("whatIsThis");
        up.links.forEach(function (l) { fd.append("links", l.key); });
        var btn = byId("gl-v2-dd-up-submit");
        // Uploaden met voortgangsbalk (het gedeelde GlV2/_Dropzone); zelfde url, zelfde antwoord (JSON) als voorheen
        var uploadCall = function () {
            if (!window.GlV2Dropzone || !up.drop) return post(cfg.urls.upload, fd);
            return window.GlV2Dropzone.upload(up.drop, { url: cfg.urls.upload, formData: fd, headers: { "RequestVerificationToken": token() } }).then(function (r) {
                try { return JSON.parse(r.text); } catch (err) { return { ok: false, message: "De actie is mislukt (netwerk- of serverfout). Probeer opnieuw." }; }
            }, function () { return { ok: false, message: "De actie is mislukt (netwerk- of serverfout). Probeer opnieuw." }; });
        };
        withLoading(btn, uploadCall).then(function (res) {
            if (res.ok) reload({ open: res.id });
            else showError("gl-v2-dd-up-error", res.message);
        });
    });

    function upSendPlan(fd) {
        withLoading(byId("gl-v2-dd-up-submit"), function () { return post(cfg.urls.planUpload, fd); }).then(function (res) {
            if (!res.ok) return showError("gl-v2-dd-up-error", res.message);
            var go = function () { window.location.assign(res.redirect); };
            if (!res.openPins || !window.GlV2PlanPins) return go();
            // nieuwe versie met punten op de vorige: eerst vragen om de pins over te zetten
            up.form.addEventListener("plan:vervangen", function (ev) { ev.preventDefault(); go(); }, { once: true });
            modalOf("gl-v2-dd-upload-modal").hide();
            window.GlV2PlanPins(up.form, res);
        });
    }

    // ── Verwacht document (aanvragen) ─────────────────────────────────────────────────────────
    var rq = { form: byId("gl-v2-dd-request-form") };

    function rqApplyKind() {
        var kind = byId("gl-v2-dd-rq-kind").value;
        qa("[data-rq-who]", rq.form).forEach(function (el) {
            el.hidden = (" " + el.getAttribute("data-rq-who") + " ").indexOf(" " + kind + " ") < 0;
        });
    }
    if (rq.form) byId("gl-v2-dd-rq-kind").addEventListener("change", rqApplyKind);

    function openRequest(prefill, sendNow) {
        prefill = prefill || {};
        rq.form.reset();
        showError("gl-v2-dd-rq-error", "");
        byId("gl-v2-dd-rq-id").value = prefill.id || "";
        byId("gl-v2-dd-request-title").textContent = prefill.id ? (sendNow ? "Document aanvragen" : "Aanvraag bewerken") : "Document aanvragen";
        byId("gl-v2-dd-rq-name").value = prefill.name || "";
        selSet("gl-v2-dd-rq-folder", prefill.folderId || cfg.activeFolderId || "");
        selSet("gl-v2-dd-rq-unit", prefill.unitId || (prefill.id ? "" : (cfg.filterUnitId || "")));
        selSet("gl-v2-dd-rq-kind", prefill.kind && prefill.kind !== "" ? prefill.kind : "leverancier");
        selSet("gl-v2-dd-rq-company", prefill.companyId || (prefill.id ? "" : (cfg.filterCompanyId || "")));
        selSet("gl-v2-dd-rq-client", prefill.clientId || (prefill.id ? "" : (cfg.filterClientId || "")));
        byId("gl-v2-dd-rq-who").value = prefill.who || "";
        setDate("gl-v2-dd-rq-due", prefill.due || "");
        byId("gl-v2-dd-rq-duelabel").value = prefill.dueLabel || "";
        byId("gl-v2-dd-rq-remind").value = prefill.remind || "";
        byId("gl-v2-dd-rq-expiry").value = prefill.expiry || "";
        byId("gl-v2-dd-rq-perceel").value = prefill.perceel || "";
        byId("gl-v2-dd-rq-note").value = prefill.note || "";
        byId("gl-v2-dd-rq-shareafter").checked = prefill.shareAfter !== "0";
        byId("gl-v2-dd-rq-sendnow").checked = !!sendNow || (!prefill.id && prefill.kind !== "intern");
        rqApplyKind();
        modalOf("gl-v2-dd-request-modal").show();
    }

    if (rq.form) rq.form.addEventListener("submit", function (e) {
        e.preventDefault();
        showError("gl-v2-dd-rq-error", "");
        if (!byId("gl-v2-dd-rq-name").value.trim()) return showError("gl-v2-dd-rq-error", "Geef het gevraagde document een naam.");
        var kind = byId("gl-v2-dd-rq-kind").value;
        if (byId("gl-v2-dd-rq-sendnow").checked && kind === "leverancier" && !byId("gl-v2-dd-rq-company").value)
            return showError("gl-v2-dd-rq-error", "Kies een leverancier om de aanvraag naar te sturen.");
        var fd = new FormData(rq.form);
        var params = new URLSearchParams();
        fd.forEach(function (v, k) { params.append(k, v); });
        withLoading(byId("gl-v2-dd-rq-submit"), function () { return post(cfg.urls.requestSave, params); }).then(function (res) {
            if (res.ok) reload({ request: res.id });
            else showError("gl-v2-dd-rq-error", res.message);
        });
    });

    // ── Gegevens bewerken ─────────────────────────────────────────────────────────────────────
    var ed = { form: byId("gl-v2-dd-edit-form") };
    function openEdit(root) {
        byId("gl-v2-dd-ed-id").value = root.getAttribute("data-doc-id");
        byId("gl-v2-dd-ed-name").value = root.getAttribute("data-doc-name") || "";
        selSet("gl-v2-dd-ed-folder", root.getAttribute("data-folder-id") || "");
        byId("gl-v2-dd-ed-number").value = root.getAttribute("data-number") || "";
        byId("gl-v2-dd-ed-author").value = root.getAttribute("data-author") || "";
        byId("gl-v2-dd-ed-perceel").value = root.getAttribute("data-perceel") || "";
        selSet("gl-v2-dd-ed-type", root.getAttribute("data-doc-type") || "");
        setDate("gl-v2-dd-ed-date", root.getAttribute("data-date") || "");
        setDate("gl-v2-dd-ed-expires", root.getAttribute("data-expires") || "");
        showError("gl-v2-dd-ed-error", "");
        modalOf("gl-v2-dd-edit-modal").show();
    }
    if (ed.form) ed.form.addEventListener("submit", function (e) {
        e.preventDefault();
        if (!byId("gl-v2-dd-ed-name").value.trim()) return showError("gl-v2-dd-ed-error", "Geef het document een naam.");
        var params = new URLSearchParams(new FormData(ed.form));
        withLoading(byId("gl-v2-dd-ed-submit"), function () { return post(cfg.urls.update, params); }).then(function (res) {
            if (res.ok) reload({ open: byId("gl-v2-dd-ed-id").value }); else showError("gl-v2-dd-ed-error", res.message);
        });
    });

    // ── Koppelen ──────────────────────────────────────────────────────────────────────────────
    var lk = { form: byId("gl-v2-dd-link-form") };
    function openLink(docId) {
        byId("gl-v2-dd-lk-doc").value = docId;
        selSet("gl-v2-dd-lk-target", "");
        byId("gl-v2-dd-lk-share").checked = false;
        byId("gl-v2-dd-lk-suggest").hidden = true;
        showError("gl-v2-dd-lk-error", "");
        modalOf("gl-v2-dd-link-modal").show();
    }
    var lkTarget = byId("gl-v2-dd-lk-target");
    if (lkTarget) lkTarget.addEventListener("change", function () {
        var meta = (cfg.linkMeta || {})[lkTarget.value];
        var box = byId("gl-v2-dd-lk-suggest");
        if (meta && lkTarget.value.indexOf("unit:") === 0 && meta.buyerName) {
            byId("gl-v2-dd-lk-suggest-text").textContent = meta.buyerName + " is koper van " + meta.label + ". Koppel het ook aan de klant als de koper het moet kunnen zien.";
            box.hidden = false;
        } else box.hidden = true;
    });
    if (lk.form) lk.form.addEventListener("submit", function (e) {
        e.preventDefault();
        var v = lkTarget.value;
        if (!v) return showError("gl-v2-dd-lk-error", "Kies waaraan je het document wil koppelen.");
        var parts = v.split(":");
        var docId = byId("gl-v2-dd-lk-doc").value;
        withLoading(byId("gl-v2-dd-lk-submit"), function () {
            return post(cfg.urls.linkAdd, { projectid: cfg.projectId, id: docId, type: parts[0], targetId: parts[1], share: byId("gl-v2-dd-lk-share").checked ? "true" : "false" });
        }).then(function (res) { if (res.ok) reload({ open: docId }); else showError("gl-v2-dd-lk-error", res.message); });
    });

    // ── Ter ondertekening sturen ──────────────────────────────────────────────────────────────
    var sg = { form: byId("gl-v2-dd-sign-form"), rows: byId("gl-v2-dd-sg-rows") };
    function sgAddRow(name, role, clientId) {
        var row = document.createElement("div");
        row.className = "gl-v2-dd-sign-row";
        row.setAttribute("data-client-id", clientId || "");
        row.innerHTML = '<div class="gl-v2-field-box"><input type="text" class="gl-v2-field-input" data-sg="name" maxlength="150" placeholder="Naam" /></div>' +
            '<div class="gl-v2-field-box"><select class="gl-v2-field-input" data-sg="role"><option value="koper">koper</option><option value="verkoper">verkoper</option><option value="notaris">notaris</option><option value="andere">andere</option></select></div>' +
            '<button type="button" class="gl-v2-icon-btn" aria-label="Verwijderen"><i class="ph ph-trash" aria-hidden="true"></i></button>';
        q('[data-sg="name"]', row).value = name || "";
        q('[data-sg="role"]', row).value = role || "koper";
        q("button", row).addEventListener("click", function () { row.remove(); });
        sg.rows.appendChild(row);
    }
    function openSign(docId, signers) {
        byId("gl-v2-dd-sg-doc").value = docId;
        sg.rows.innerHTML = "";
        (signers || []).forEach(function (s) { sgAddRow(s.name, "koper", s.clientId); });
        sgAddRow(cfg.userName || "", "verkoper", "");
        showError("gl-v2-dd-sg-error", "");
        modalOf("gl-v2-dd-sign-modal").show();
    }
    var sgAdd = byId("gl-v2-dd-sg-add");
    if (sgAdd) sgAdd.addEventListener("click", function () { sgAddRow("", "koper", ""); });
    if (sg.form) sg.form.addEventListener("submit", function (e) {
        e.preventDefault();
        var names = [], roles = [], clients = [];
        qa(".gl-v2-dd-sign-row", sg.rows).forEach(function (r) {
            var n = q('[data-sg="name"]', r).value.trim();
            if (!n) return;
            names.push(n); roles.push(q('[data-sg="role"]', r).value); clients.push(r.getAttribute("data-client-id") || "");
        });
        if (!names.length) return showError("gl-v2-dd-sg-error", "Voeg minstens één ondertekenaar toe.");
        var docId = byId("gl-v2-dd-sg-doc").value;
        withLoading(byId("gl-v2-dd-sg-submit"), function () {
            return post(cfg.urls.signSend, { projectid: cfg.projectId, id: docId, names: names, roles: roles, clientIds: clients });
        }).then(function (res) { if (res.ok) reload({ open: docId }); else showError("gl-v2-dd-sg-error", res.message); });
    });

    // ── Acties in het paneel (delegated) ──────────────────────────────────────────────────────
    function simplePost(url, data, params, btn) {
        return withLoading(btn, function () { return post(url, data); }).then(function (res) { return done(res, params); });
    }

    function panelRoot() { return q("[data-panel-doc]", panelBody) || q("[data-panel-request]", panelBody); }

    function onPanelAct(el) {
        var act = el.getAttribute("data-dd-act");
        var pr = panelRoot();
        if (!pr) return;
        var docId = pr.getAttribute("data-doc-id");
        var reqId = pr.getAttribute("data-request-id");
        var reopen = docId ? { open: docId } : { request: reqId };
        var base = { projectid: cfg.projectId };

        switch (act) {
            case "edit": openEdit(pr); break;
            case "link": openLink(docId); break;
            case "unlink":
                confirmDialog({ tone: "warning", icon: "ph-link-break", title: "Ontkoppelen?", desc: "Het document blijft bestaan, maar verschijnt niet meer bij deze koppeling (en verdwijnt daar uit het portaal).", okText: "Ontkoppelen",
                    onOk: function () { return post(cfg.urls.linkRemove, Object.assign({ id: docId, linkId: el.getAttribute("data-link-id") }, base)).then(function (r) { return done(r, reopen); }); } });
                break;
            case "approve": simplePost(cfg.urls.approve, Object.assign({ revisionId: el.getAttribute("data-revision-id") }, base), reopen, el); break;
            case "reject":
                confirmDialog({ tone: "warning", icon: "ph-x-circle", title: "Revisie " + el.getAttribute("data-label") + " afwijzen?", desc: "De revisie wordt niet de huidige versie. Geef eventueel een reden mee.", okText: "Afwijzen", withNote: true,
                    onOk: function (note) { return post(cfg.urls.reject, Object.assign({ revisionId: el.getAttribute("data-revision-id"), note: note }, base)).then(function (r) { return done(r, reopen); }); } });
                break;
            case "share":
                post(cfg.urls.share, Object.assign({ id: docId, audience: el.getAttribute("data-audience"), share: el.checked ? "true" : "false" }, base)).then(function (r) { done(r, reopen); if (!r.ok) el.checked = !el.checked; });
                break;
            case "link-share":
                post(cfg.urls.linkShare, Object.assign({ id: docId, linkId: el.getAttribute("data-link-id"), share: el.checked ? "true" : "false" }, base)).then(function (r) { done(r, reopen); if (!r.ok) el.checked = !el.checked; });
                break;
            case "new-revision": openUpload({ documentId: docId }); break;
            case "sign-send":
                var signers = []; try { signers = JSON.parse(pr.getAttribute("data-signers") || "[]"); } catch (e) { signers = []; }
                openSign(docId, signers);
                break;
            case "sign-mark":
                // Een handmatige handtekening vraagt een bewijs (getekende versie, scan of mail) en kan nadien niet terug.
                var proofInput = document.createElement("input");
                proofInput.type = "file";
                proofInput.accept = ".pdf,.png,.jpg,.jpeg,.eml,.msg";
                proofInput.addEventListener("change", function () {
                    var proofFile = proofInput.files && proofInput.files[0];
                    if (!proofFile) return;
                    confirmDialog({ tone: "success", icon: "ph-signature", title: "Getekend registreren?", desc: el.getAttribute("data-name") + " heeft getekend. Bewijs: " + proofFile.name + ". Dit wordt handmatig geregistreerd en kan niet teruggedraaid worden; als alle partijen getekend hebben, is het document bevroren.", okText: "Ja, getekend",
                        onOk: function () {
                            var fd = new FormData();
                            Object.keys(base).forEach(function (k) { fd.append(k, base[k]); });
                            fd.append("signatureId", el.getAttribute("data-signature-id"));
                            fd.append("method", "manueel");
                            fd.append("proof", proofFile);
                            return post(cfg.urls.signMark, fd).then(function (r) { return done(r, reopen); });
                        } });
                });
                proofInput.click();
                break;
            case "sign-remind": simplePost(cfg.urls.signRemind, Object.assign({ signatureId: el.getAttribute("data-signature-id") }, base), reopen, el); break;
            case "award":
                confirmDialog({ tone: "success", icon: "ph-seal-check", title: "Offerte gunnen?", desc: "\"" + el.getAttribute("data-name") + "\" wordt gegund. Andere ingediende offertes voor hetzelfde perceel gaan op \"Niet gegund\" en de bestelbon komt als verwacht document klaar.", okText: "Gunnen",
                    onOk: function () { return post(cfg.urls.award, Object.assign({ id: docId }, base)).then(function (r) { return done(r, reopen); }); } });
                break;
            case "delete":
                confirmDialog({ tone: "danger", title: "Document verwijderen?", desc: "\"" + pr.getAttribute("data-doc-name") + "\" en al zijn revisies en koppelingen worden verwijderd. Dit kan niet ongedaan gemaakt worden.", okText: "Verwijderen",
                    onOk: function () { return post(cfg.urls.del, Object.assign({ id: docId }, base)).then(function (r) { return done(r, {}); }); } });
                break;

            // Verwachte documenten
            case "request-edit": openRequest(requestPrefill(pr), false); break;
            case "request-send": openRequest(requestPrefill(pr), true); break;
            case "request-upload":
                openUpload({ requestId: reqId, requestName: pr.getAttribute("data-request-name"), folderId: pr.getAttribute("data-folder-id"), unitId: pr.getAttribute("data-unit-id"), companyId: pr.getAttribute("data-company-id") });
                break;
            case "request-remind": simplePost(cfg.urls.requestRemind, Object.assign({ id: reqId }, base), reopen, el); break;
            case "request-notrequired": simplePost(cfg.urls.requestNotRequired, Object.assign({ id: reqId, notRequired: el.getAttribute("data-not-required") }, base), reopen, el); break;
            case "request-delete":
                confirmDialog({ tone: "danger", title: "Verwacht document verwijderen?", desc: "\"" + pr.getAttribute("data-request-name") + "\" verdwijnt uit de lijst van verwachte documenten.", okText: "Verwijderen",
                    onOk: function () { return post(cfg.urls.requestDelete, Object.assign({ id: reqId }, base)).then(function (r) { return done(r, {}); }); } });
                break;
        }
    }

    function requestPrefill(pr) {
        return {
            id: pr.getAttribute("data-request-id"), name: pr.getAttribute("data-request-name"), folderId: pr.getAttribute("data-folder-id"),
            unitId: pr.getAttribute("data-unit-id"), kind: pr.getAttribute("data-kind"), companyId: pr.getAttribute("data-company-id"),
            clientId: pr.getAttribute("data-client-id"), who: pr.getAttribute("data-who"), due: pr.getAttribute("data-due"),
            dueLabel: pr.getAttribute("data-due-label"), remind: pr.getAttribute("data-remind"), expiry: pr.getAttribute("data-expiry"),
            perceel: pr.getAttribute("data-perceel"), note: pr.getAttribute("data-note"), shareAfter: pr.getAttribute("data-share-after")
        };
    }

    if (panelBody) {
        panelBody.addEventListener("click", function (e) {
            var el = e.target.closest("[data-dd-act]");
            if (!el || el.type === "checkbox") return;
            e.preventDefault();
            onPanelAct(el);
        });
        panelBody.addEventListener("change", function (e) {
            var el = e.target.closest('input[data-dd-act]');
            if (el && el.type === "checkbox") onPanelAct(el);
        });
    }

    // ── Knoppen buiten het paneel (topbar, tabelmenu, lege staat) ─────────────────────────────
    document.addEventListener("click", function (e) {
        var t;
        if ((t = e.target.closest(".js-gl-v2-dd-open-upload"))) { e.preventDefault(); openUpload({}); return; }
        if ((t = e.target.closest(".js-gl-v2-dd-open-request"))) { e.preventDefault(); openRequest({}, false); return; }
        if ((t = e.target.closest(".js-gl-v2-dd-new-revision"))) { e.preventDefault(); if (window.GlV2Menu) window.GlV2Menu.closeAll(); openUpload({ documentId: t.getAttribute("data-doc-id") }); return; }
        if ((t = e.target.closest(".js-gl-v2-dd-upload-for-request"))) {
            e.preventDefault(); if (window.GlV2Menu) window.GlV2Menu.closeAll();
            var row = t.closest("[data-doc-row]");
            openUpload({ requestId: t.getAttribute("data-request-id"), requestName: row ? row.querySelector(".gl-v2-dd-doc-name").textContent : "" });
            return;
        }
        if ((t = e.target.closest(".js-gl-v2-dd-delete-doc"))) {
            e.preventDefault(); if (window.GlV2Menu) window.GlV2Menu.closeAll();
            var docId = t.getAttribute("data-doc-id");
            confirmDialog({ tone: "danger", title: "Document verwijderen?", desc: "\"" + t.getAttribute("data-doc-name") + "\" en al zijn revisies en koppelingen worden verwijderd. Dit kan niet ongedaan gemaakt worden.", okText: "Verwijderen",
                onOk: function () { return post(cfg.urls.del, { projectid: cfg.projectId, id: docId }).then(function (r) { return done(r, {}); }); } });
            return;
        }
        if ((t = e.target.closest(".js-gl-v2-dd-generate"))) {
            e.preventDefault();
            simplePost(cfg.urls.generate, { projectid: cfg.projectId }, {}, t);
        }
    });

    // ── Start ─────────────────────────────────────────────────────────────────────────────────
    refresh();
    var openDoc = root.getAttribute("data-open-doc");
    var openReq = root.getAttribute("data-open-request");
    if (openDoc) openPanel("doc", openDoc);
    else if (openReq) openPanel("request", openReq);
})();
