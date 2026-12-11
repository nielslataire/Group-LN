// gl-v2 — een plan vervangen (Documenten > Plannen en het eenheidsformulier).
// Knop:  <button type="button" data-plan-vervang="uitvoering|verkoop" data-id="…" data-project="…">
// Na het opladen: staan er nog open punten op de vorige versie, dan vraagt de modal (_PlanVervangenModal) om de pins over te zetten.
// Na afloop volgt het event "plan:vervangen" (detail = antwoord van de server + knop); zonder preventDefault herlaadt de pagina.
(function () {
    "use strict";

    function toast(tone, title, body) { if (window.GlV2Toast) window.GlV2Toast.show({ tone: tone, title: title, body: body }); }
    function token() { var t = document.querySelector("input[name=__RequestVerificationToken]"); return t ? t.value : ""; }

    // zonder preventDefault op het event: herladen, zodat de lijst klopt
    function finish(btn, res) {
        var ev = new CustomEvent("plan:vervangen", { bubbles: true, cancelable: true, detail: { result: res, button: btn } });
        if (btn.dispatchEvent(ev)) window.location.reload();
    }

    function askPins(btn, res) {
        var el = document.getElementById("gl-v2-plan-pins-modal");
        var text = (res.openPins === 1 ? "Er staat 1 open punt" : "Er staan " + res.openPins + " open punten") +
            " op de vorige versie van " + res.name + ". Zet de pins over op versie " + res.versie + ", dan staan ze op de juiste plaats.";
        if (!el || !window.bootstrap) { if (window.confirm(text)) window.location.href = res.transferUrl; else finish(btn, res); return; }
        el.querySelector("[data-plan-pins-text]").textContent = text;
        el.querySelector("[data-plan-pins-go]").href = res.transferUrl;
        el.addEventListener("hidden.bs.modal", function () { finish(btn, res); }, { once: true });
        // "Pins overzetten" verlaat de pagina: dan niet meer herladen
        el.querySelector("[data-plan-pins-go]").onclick = function () { finish = function () { }; };
        window.bootstrap.Modal.getOrCreateInstance(el).show();
    }

    window.GlV2PlanPins = askPins;   // ook na "Document uploaden" van een uitvoeringsplan

    function upload(btn, file) {
        var kind = btn.dataset.planVervang;
        var fd = new FormData();
        fd.append("__RequestVerificationToken", token());
        fd.append("projectid", btn.dataset.project);
        fd.append("kind", kind);
        fd.append("id", btn.dataset.id);
        fd.append("file", file);
        btn.disabled = true;
        fetch("/Projecten/DocumentPlanReplaceV2", { method: "POST", body: fd, credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (r) { if (!r.ok) throw new Error(r.status); return r.json(); })
            .then(function (res) {
                btn.disabled = false;
                if (!res.ok) { toast("error", "Niet vervangen", res.error || "Probeer het opnieuw."); return; }
                toast("success", "Plan vervangen", res.versie ? "Versie " + res.versie + " is bewaard." : "Het nieuwe plan is bewaard.");
                if (res.openPins > 0) askPins(btn, res);
                else finish(btn, res);
            })
            .catch(function () { btn.disabled = false; toast("error", "Niet vervangen", "Het plan kon niet opgeladen worden."); });
    }

    document.addEventListener("click", function (e) {
        var btn = e.target.closest("[data-plan-vervang]");
        if (!btn) return;
        e.preventDefault();
        var input = document.createElement("input");
        input.type = "file";
        input.accept = btn.dataset.planVervang === "verkoop" ? "application/pdf,.pdf" : "application/pdf,.pdf,image/png,image/jpeg";
        input.onchange = function () { if (input.files && input.files[0]) upload(btn, input.files[0]); };
        input.click();
    });
})();
