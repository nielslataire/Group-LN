// Promobadge: i-knop opent/sluit het infovenster met de voorwaarden (Esc, × of klik buiten sluit het).
// Het venster verhuist bij openen naar <body> met position: fixed, zodat een beeld met overflow: hidden (sticky foto op de
// projectpagina) of een geanimeerde ouder (transform) het niet afknipt. Bij sluiten gaat het terug naar zijn badge.
(function () {
    "use strict";
    var open = null; // { btn, pop, home }

    function place() {
        if (!open) return;
        var r = open.btn.getBoundingClientRect();
        var pop = open.pop;
        var w = pop.offsetWidth, h = pop.offsetHeight;
        var vw = document.documentElement.clientWidth, vh = window.innerHeight;
        var badge = open.btn.closest(".pb");
        var alignRight = badge && badge.classList.contains("pb--info-rechts");
        var anchor = badge ? badge.getBoundingClientRect() : r;
        var left = alignRight ? anchor.right - w : anchor.left;
        left = Math.max(12, Math.min(left, vw - w - 12));
        var top = r.bottom + 12;
        if (top + h > vh - 12 && r.top - 12 - h >= 12) top = r.top - 12 - h; // geen plaats eronder: erboven
        pop.style.left = Math.round(left) + "px";
        pop.style.top = Math.round(Math.max(12, top)) + "px";
    }

    function close(returnFocus) {
        if (!open) return;
        var o = open;
        open = null;
        o.pop.hidden = true;
        o.btn.setAttribute("aria-expanded", "false");
        if (o.home && o.pop.parentNode !== o.home) o.home.appendChild(o.pop);
        if (returnFocus) o.btn.focus();
    }

    function show(btn) {
        var pop = document.getElementById(btn.getAttribute("aria-controls"));
        if (!pop) return;
        close(false);
        open = { btn: btn, pop: pop, home: pop.parentNode };
        document.body.appendChild(pop);
        pop.hidden = false;
        btn.setAttribute("aria-expanded", "true");
        place();
        var x = pop.querySelector(".pb-pop__close");
        if (x) x.focus({ preventScroll: true });
    }

    document.addEventListener("click", function (e) {
        var toggle = e.target.closest("[data-pb-toggle]");
        if (toggle) {
            e.preventDefault();
            e.stopPropagation();
            if (open && open.btn === toggle) close(true); else show(toggle);
            return;
        }
        if (!open) return;
        var closer = e.target.closest("[data-pb-close]");
        if (closer && open.pop.contains(closer)) {
            // de link naar de voorwaarden mag gewoon navigeren; enkel het venster sluiten
            close(!closer.matches("a"));
            return;
        }
        if (!open.pop.contains(e.target)) close(false);
    });
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && open) { e.preventDefault(); close(true); }
    });
    window.addEventListener("resize", place);
    document.addEventListener("scroll", function () {
        if (!open) return;
        // knop uit beeld gescrold: venster sluiten, anders meeschuiven (capture: ook scrollende binnencontainers)
        var r = open.btn.getBoundingClientRect();
        if (r.bottom < 0 || r.top > window.innerHeight) close(false); else place();
    }, { passive: true, capture: true });
})();
