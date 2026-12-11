// gl-v2 shell — Tablet (design-handoff punt 71): projectmenu open/dicht (liggend) of als overlay (staand),
// en de snelacties als paneel onder een knop in de kop. De opmaak staat in css/gl-v2/tablet.css.
(function () {
    "use strict";

    var shell = document.querySelector(".gl-v2");
    if (!shell) return;

    var portrait = window.matchMedia("(min-width: 768px) and (max-width: 1023.98px)");

    // ── Projectmenu ──
    var toggle = document.getElementById("gl-v2-pm-toggle");
    var slot = shell.querySelector(".gl-v2-project-menu-slot");
    if (toggle && slot) {
        // De keuze wordt per soort scherm onthouden: het pad zonder id's.
        var key = "gl-v2-pm:" + window.location.pathname.toLowerCase().replace(/\/\d+/g, "");
        try {
            var saved = window.localStorage.getItem(key);
            if (saved === "open" || saved === "closed") shell.setAttribute("data-pm", saved);
        } catch (e) { /* geen opslag: standaardstand */ }

        var setOverlay = function (open) {
            if (open) {
                var rail = shell.querySelector(".gl-v2-rail");
                if (rail) shell.style.setProperty("--gl-v2-pm-left", Math.round(rail.getBoundingClientRect().right + 8) + "px");
            }
            shell.classList.toggle("is-pm-overlay", open);
            toggle.setAttribute("aria-expanded", open ? "true" : "false");
        };

        var setPinned = function (open) {
            shell.setAttribute("data-pm", open ? "open" : "closed");
            try { window.localStorage.setItem(key, open ? "open" : "closed"); } catch (e) { /* niet onthouden */ }
            window.dispatchEvent(new Event("resize"));   // de inhoud wordt breder of smaller
        };

        toggle.addEventListener("click", function () {
            if (portrait.matches) setOverlay(!shell.classList.contains("is-pm-overlay"));
            else setPinned(true);
        });

        slot.addEventListener("click", function (e) {
            if (e.target.closest(".js-gl-v2-pm-tabclose")) {
                if (portrait.matches) { setOverlay(false); toggle.focus(); }
                else setPinned(false);
            } else if (portrait.matches && e.target.closest("a")) {
                setOverlay(false);   // sluit na een keuze
            }
        });

        var scrim = document.getElementById("gl-v2-pm-scrim");
        if (scrim) scrim.addEventListener("click", function () { setOverlay(false); });
        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape" && shell.classList.contains("is-pm-overlay")) { setOverlay(false); toggle.focus(); }
        });
        if (portrait.addEventListener) portrait.addEventListener("change", function () { setOverlay(false); });
    }

    // ── Snelacties ──
    var qa = document.getElementById("gl-v2-tb-qa");
    var bar = document.getElementById("gl-v2-mobile-quickactions");
    if (qa) {
        if (!bar) { qa.remove(); return; }
        var setQa = function (open) {
            shell.classList.toggle("is-qa-open", open);
            qa.setAttribute("aria-expanded", open ? "true" : "false");
        };
        qa.addEventListener("click", function (e) {
            e.stopPropagation();
            setQa(!shell.classList.contains("is-qa-open"));
        });
        // In de capture-fase: een actie die zelf stopPropagation doet, sluit het paneel ook.
        document.addEventListener("click", function (e) {
            if (!shell.classList.contains("is-qa-open") || qa.contains(e.target)) return;
            if (!bar.contains(e.target)) setQa(false);
            else if (e.target.closest(".gl-v2-mobile-quickaction:not([aria-disabled='true'])")) window.setTimeout(function () { setQa(false); }, 0);
        }, true);
        document.addEventListener("keydown", function (e) { if (e.key === "Escape") setQa(false); });
    }
})();
