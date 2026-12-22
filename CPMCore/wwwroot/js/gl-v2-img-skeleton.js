// gl-v2 — foto's laden met een skeleton. Elke <img> binnen .gl-v2 die nog niet geladen is krijgt een rustige shimmer (.is-img-loading)
// en verschijnt met een zachte fade zodra hij er is (.is-img-in). Werkt ook voor afbeeldingen die later in de pagina komen
// (kaartlijsten, panelen, galerijen) en voor een gewijzigde src. Geen aanpassing per pagina nodig; zie DESIGN.md "Foto's laden".
(function () {
    "use strict";
    if (!("MutationObserver" in window)) return;

    function inScope(img) { return !!img.closest(".gl-v2"); }

    function finish(img, ok) {
        img.classList.remove("is-img-loading", "is-img-min");
        img.classList.add(ok ? "is-img-in" : "is-img-error");
    }

    function watch(img) {
        if (img.__glSkel === img.getAttribute("src")) return;       // al gevolgd voor deze src
        img.__glSkel = img.getAttribute("src");
        img.classList.remove("is-img-loading", "is-img-min", "is-img-in", "is-img-error");
        var src = img.getAttribute("src") || "";
        // geen skeleton voor wat meteen of altijd klaar is: data-/blob-URL's (voorbeelden, logo's in de pagina) en de vaste merkbeelden in /img/
        if (!src || /^(data:|blob:)/i.test(src) || /(^|\/)img\//i.test(src) || img.hasAttribute("data-no-skeleton") || !inScope(img)) return;
        if (img.complete) return;                                    // al binnen (cache): niets te tonen
        img.classList.add("is-img-loading");
        // een afbeelding zonder vaste afmetingen heeft nog geen hoogte: geef het skeleton een minimum
        if (img.offsetHeight < 24) img.classList.add("is-img-min");
        img.addEventListener("load", function () { finish(img, true); }, { once: true });
        img.addEventListener("error", function () { finish(img, false); }, { once: true });
    }

    function scan(node) {
        if (node.nodeType !== 1) return;
        if (node.tagName === "IMG") { watch(node); return; }
        var list = node.querySelectorAll ? node.querySelectorAll("img") : [];
        for (var i = 0; i < list.length; i++) watch(list[i]);
    }

    function start() {
        scan(document.body);
        new MutationObserver(function (muts) {
            muts.forEach(function (m) {
                if (m.type === "attributes") { if (m.target.tagName === "IMG") watch(m.target); return; }
                for (var i = 0; i < m.addedNodes.length; i++) scan(m.addedNodes[i]);
            });
        }).observe(document.body, { childList: true, subtree: true, attributes: true, attributeFilter: ["src"] });
    }
    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", start); else start();
})();
