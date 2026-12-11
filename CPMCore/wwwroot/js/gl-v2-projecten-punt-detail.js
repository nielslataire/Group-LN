// gl-v2 — Punt, detail (design-handoff 40o): statuswissel (afwijzen vraagt een reden, "in de wacht" opent de wacht-modal),
// zichtbaarheid van het bericht (intern / naar aannemer).
(function () {
    "use strict";
    var root = document.getElementById("gl-v2-pd-root");
    if (!root) return;
    function $(s, c) { return (c || document).querySelector(s); }
    function modal(id) { var m = document.getElementById(id); return m && window.bootstrap ? window.bootstrap.Modal.getOrCreateInstance(m) : null; }

    // Van welke pagina kwam je? Terug (pijl) en Verwijderen gaan daarheen. Bewaard per punt, want na een statuswissel of
    // bericht herlaadt de pagina en is de verwijzende pagina het punt zelf.
    (function () {
        var key = "gl-pd-terug-" + root.dataset.projectId + "-" + root.dataset.issueId, back = null;
        try {
            var ref = document.referrer ? new URL(document.referrer) : null;
            if (ref && ref.origin === window.location.origin && ref.pathname.toLowerCase() !== window.location.pathname.toLowerCase()
                && !/\/(account|create|edit)(\/|$)/i.test(ref.pathname)) window.sessionStorage.setItem(key, ref.pathname + ref.search);
            back = window.sessionStorage.getItem(key);
        } catch (e) { /* geen sessionStorage: de standaard (puntenlijst) blijft */ }
        if (!back) return;
        document.querySelectorAll("#gl-v2-topbar-back-link, .gl-v2-topbar-pin-back").forEach(function (a) { a.setAttribute("href", back); });
        var form = $("#pd-delete-modal form");
        if (form) {
            var input = document.createElement("input");
            input.type = "hidden"; input.name = "returnUrl"; input.value = back;
            form.appendChild(input);
        }
    })();

    function postStatus(status, comment) {
        var f = $("#pd-status-form"); if (!f) return;
        $("#pd-status-value").value = status; $("#pd-status-comment").value = comment || "";
        f.submit();
    }
    document.addEventListener("click", function (e) {
        var s = e.target.closest(".js-pd-status");
        if (s) {
            if (window.GlV2Menu) window.GlV2Menu.closeAll();
            var st = s.dataset.status;
            if (st === "12") { var h = modal("pd-hold-modal"); if (h) h.show(); }
            else if (st === "6") { var r = modal("pd-reject-modal"); if (r) r.show(); }
            else postStatus(st, "");
            return;
        }
        if (e.target.closest(".js-pd-hold")) { var hm = modal("pd-hold-modal"); if (hm) hm.show(); return; }
        var seg = e.target.closest(".gl-v2-pd-seg-btn");
        if (seg) {
            document.querySelectorAll(".gl-v2-pd-seg-btn").forEach(function (b) { b.classList.toggle("is-active", b === seg); });
            $("#pd-internal").value = seg.dataset.internal;
        }
    });
    // plan met de pin van dit punt (alleen lezen)
    var planEl = document.getElementById("pd-plan");
    if (planEl && window.PuntPlanViewer) {
        var x = parseFloat(planEl.dataset.x), y = parseFloat(planEl.dataset.y), pg = parseInt(planEl.dataset.page, 10) || 1;
        var v = window.PuntPlanViewer.create(planEl, {});
        if (planEl.dataset.pin === "1") v.setPins([{ id: 0, page: pg, x: x, y: y, status: parseInt(planEl.dataset.status, 10) || 10, label: "Dit punt", selected: true }]);
        v.load(planEl.dataset.url, pg);
    }
    var rc = $("#pd-reject-confirm");
    if (rc) rc.addEventListener("click", function () {
        var reason = $("#pd-reject-reason").value.trim();
        if (!reason) { $("#pd-reject-reason").focus(); return; }
        postStatus("6", reason);
    });
})();
