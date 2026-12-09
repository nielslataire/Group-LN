// Projecten/EditV2 — tab "SEO & website", kaart "Promobadge" (design-handoff "Promobadge - toepassing").
//  - toonkeuze (goud / groen / wit) via de segmented control -> verborgen veld Website.PromoTone;
//  - live voorbeeld van de drie vormen (zegel, lint, pill) met de ingevulde teksten;
//  - knop "Vul in met 6%-btw": vult de badge, het infovenster, de prijslijstzin en het blok "Actie" (incl. voorwaarden)
//    met de teksten uit het ontwerp. Staat er al iets ingevuld, dan eerst bevestigen.
// Elke wijziging vuurt een "input"-event zodat de pagina weet dat er onbewaarde wijzigingen zijn.
(function () {
    "use strict";
    var card = document.getElementById("websitePromoCard");
    if (!card) return;

    var $ = function (id) { return document.getElementById(id); };
    var preview = $("webPromoPreview");
    var toneInput = $("Website_PromoTone");
    var toneGroup = $("webPromoTone");
    var TONES = ["goud", "groen", "wit"];

    function fire(el, type) { el.dispatchEvent(new Event(type || "input", { bubbles: true })); }
    function val(id) { var el = $(id); return el ? el.value.trim() : ""; }

    // ── Voorbeeld ──
    function render() {
        var tone = TONES.indexOf(toneInput.value) >= 0 ? toneInput.value : "goud";
        TONES.forEach(function (t) { preview.classList.toggle("is-tone-" + t, t === tone && t !== "goud"); });
        var texts = {
            value: val("Website_PromoValue") || "6%",
            "short": val("Website_PromoShort") || "btw",
            title: val("Website_PromoTitle") || "btw op de woning",
            subtitle: val("Website_PromoSubtitle")
        };
        preview.querySelectorAll("[data-pb]").forEach(function (el) { el.textContent = texts[el.getAttribute("data-pb")] || ""; });
        var tilt = $("Website_PromoTilt");
        var seal = preview.querySelector("[data-pb-seal]");
        if (seal && tilt) seal.classList.toggle("is-flat", !tilt.checked);
        var active = $("Website_PromoActive");
        preview.classList.toggle("is-off", !!active && !active.checked);
    }

    function setTone(tone) {
        toneInput.value = tone;
        if (toneGroup) toneGroup.querySelectorAll("button[data-tone]").forEach(function (b) {
            var on = b.getAttribute("data-tone") === tone;
            b.classList.toggle("is-active", on);
            b.setAttribute("aria-pressed", on ? "true" : "false");
        });
        fire(toneInput);
        render();
    }

    if (toneGroup) toneGroup.addEventListener("click", function (e) {
        var b = e.target.closest("button[data-tone]");
        if (b && !b.disabled) setTone(b.getAttribute("data-tone"));
    });
    card.addEventListener("input", render);
    card.addEventListener("change", render);
    render();

    // ── Sjabloon 6% btw ──
    var btn = $("webPromoSjabloon");
    var conditionsBox = $("webPromoConditions");
    var FIELDS = {
        value: "Website_PromoValue", shortText: "Website_PromoShort", title: "Website_PromoTitle", subtitle: "Website_PromoSubtitle",
        infoTitle: "Website_PromoInfoTitle", infoText: "Website_PromoInfoText", infoLinkText: "Website_PromoInfoLinkText",
        priceNote: "Website_PromoPriceNote",
        explainTitle: "Website_PromoExplainTitle", explainText: "Website_PromoExplainText", explainNote: "Website_PromoExplainNote", explainCta: "Website_PromoExplainCta"
    };

    function hasContent() {
        var any = Object.keys(FIELDS).some(function (k) { return val(FIELDS[k]) !== ""; });
        return any || (conditionsBox && conditionsBox.querySelectorAll(".web-rep-row").length > 0);
    }

    function setField(id, value) {
        var el = $(id);
        if (!el) return;
        el.value = value || "";
        fire(el);
    }

    function setCheck(id, on) {
        var el = $(id);
        if (!el || el.checked === on) return;
        el.checked = on;
        fire(el, "change");
    }

    function fillConditions(list) {
        if (!conditionsBox) return;
        // bestaande rijen weg (via hun eigen verwijderknop, zodat de hernummering van de lijst meeloopt)
        conditionsBox.querySelectorAll(".web-rep-row .web-rep-remove").forEach(function (b) { b.click(); });
        var add = conditionsBox.querySelector("[data-rep-add]");
        (list || []).forEach(function (c) {
            add.click();
            var rows = conditionsBox.querySelectorAll(".web-rep-list .web-rep-row");
            var row = rows[rows.length - 1];
            var t = row.querySelector("input[name$='.Title']");
            var x = row.querySelector("textarea[name$='.Text']");
            if (t) { t.value = c.title; fire(t); }
            if (x) { x.value = c.text; fire(x); }
        });
    }

    function apply(s) {
        Object.keys(FIELDS).forEach(function (k) { setField(FIELDS[k], s[k]); });
        setTone(s.tone || "goud");
        setCheck("Website_PromoTilt", s.tilt !== false);
        fillConditions(s.conditions);
        render();
        if (btn) btn.focus();
    }

    if (btn) btn.addEventListener("click", function () {
        var s;
        try { s = JSON.parse(card.getAttribute("data-promo-sjabloon") || "{}"); } catch (e) { return; }
        if (!hasContent()) { apply(s); return; }
        var ask = window.GlV2Dialog
            ? GlV2Dialog.confirm({
                tone: "warning", icon: "ph-magic-wand",
                title: "Teksten vervangen?",
                description: "De promobadge, het infovenster, de zin onder de prijslijst en het blok “Actie” krijgen de standaardteksten voor 6% btw. Wat er nu staat, wordt overschreven. Je kan daarna alles nog aanpassen.",
                confirmLabel: "Vervangen", cancelLabel: "Annuleren"
            })
            : Promise.resolve(window.confirm("De huidige teksten van de promobadge vervangen door de standaardteksten voor 6% btw?"));
        ask.then(function (ok) { if (ok) apply(s); });
    });
})();
