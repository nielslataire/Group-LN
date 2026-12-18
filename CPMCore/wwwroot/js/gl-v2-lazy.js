/* Zware stukken van een pagina apart laden (skeleton → inhoud). Zie DESIGN.md "Gegevens laden met skeleton".
   Gebruik: <div data-gl-v2-lazy="/url"> met een skeleton erin. De server geeft enkel de HTML van dat stuk terug.
   Lukt het laden niet of is het antwoord leeg, dan verdwijnt het skeleton (het stuk is een extra, geen vereiste).
   Met data-gl-v2-lazy-required (het hoofdstuk van de pagina) komt er in plaats daarvan een foutmelding met "Probeer opnieuw". */
(function () {
    "use strict";
    function load(el) {
        var url = el.getAttribute("data-gl-v2-lazy");
        if (!url || el.getAttribute("data-gl-v2-lazy-state")) return;
        el.setAttribute("data-gl-v2-lazy-state", "loading");
        fetch(url, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error(r.status); return r.text(); })
            .then(function (html) {
                el.removeAttribute("aria-busy");
                el.setAttribute("data-gl-v2-lazy-state", "done");
                if (!html.trim()) { if (!el.hasAttribute("data-gl-v2-lazy-required")) { el.remove(); return; } }
                el.innerHTML = html;
                el.dispatchEvent(new CustomEvent("gl-v2:lazy-loaded", { bubbles: true }));
            })
            .catch(function () {
                if (el.hasAttribute("data-gl-v2-lazy-required")) {
                    el.removeAttribute("aria-busy");
                    el.setAttribute("data-gl-v2-lazy-state", "error");
                    el.innerHTML = '<div class="gl-v2-notice is-danger" role="alert"><i class="ph ph-warning" aria-hidden="true"></i><span>Het laden is mislukt. <a href="">Probeer opnieuw</a></span></div>';
                } else el.remove();
            });
    }
    function init() { document.querySelectorAll("[data-gl-v2-lazy]").forEach(load); }
    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", init); else init();
})();
