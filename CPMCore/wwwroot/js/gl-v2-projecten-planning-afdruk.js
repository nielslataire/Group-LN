// Planning afdrukken (design-handoff 59d): de instellingen links bepalen de PDF; rechts staat het voorbeeld, blad per blad, door de server gemaakt
// zodat het exact gelijk is aan de PDF. Het hoofdscript van de planning meldt via "gl-v2-pl:afdrukken" welke planning open staat.
(function () {
    "use strict";
    var cfgEl = document.getElementById("gl-v2-pl-config"), modalEl = document.getElementById("gl-v2-pl-af");
    if (!cfgEl || !modalEl) return;
    var cfg;
    try { cfg = JSON.parse(cfgEl.textContent); } catch (e) { return; }
    if (!cfg.afdrukUrl) return;

    var SLEUTEL = "gl-v2-pl-afdruk";   // de keuzes blijven per gebruiker in de browser staan (niet de periode)
    function $(id) { return document.getElementById(id); }
    var planningId = 0, bladen = [], blad = 0, timer = null, aanvraag = null;

    function keuze(naam) {
        var b = modalEl.querySelector("[data-keuze=\"" + naam + "\"] button.is-active");
        return b ? b.getAttribute("data-v") : "";
    }
    function zetKeuze(naam, waarde) {
        var knoppen = modalEl.querySelectorAll("[data-keuze=\"" + naam + "\"] button");
        if (!Array.prototype.some.call(knoppen, function (b) { return b.getAttribute("data-v") === waarde; })) return;
        knoppen.forEach(function (b) { var aan = b.getAttribute("data-v") === waarde; b.classList.toggle("is-active", aan); b.setAttribute("aria-pressed", aan ? "true" : "false"); });
    }
    function kolommen() {
        return Array.prototype.filter.call(modalEl.querySelectorAll("[data-kol]"), function (b) { return b.getAttribute("aria-pressed") === "true"; })
            .map(function (b) { return b.getAttribute("data-kol"); });
    }

    // Marges in mm: een vaste keuze of de eigen getallen (buiten 3–40 trekt de server ze binnen de grenzen)
    var MARGES = { normaal: { margeBoven: 7, margeOnder: 4, margeLinks: 18, margeRechts: 18 }, smal: { margeBoven: 3, margeOnder: 3, margeLinks: 7, margeRechts: 7 } };
    function marges() {
        var vast = MARGES[keuze("marges")];
        if (vast) return vast;
        var uit = {};
        modalEl.querySelectorAll("[data-marge]").forEach(function (i) {
            var n = i.getAttribute("data-marge"), w = parseFloat(String(i.value).replace(",", "."));
            uit[n] = isFinite(w) ? w : MARGES.normaal[n];
        });
        return uit;
    }

    function parameters() {
        var p = new URLSearchParams();
        if (planningId) p.set("planningId", planningId);
        ["papier", "liggend", "schaal", "periode", "detail"].forEach(function (n) { p.set(n, keuze(n)); });
        if (keuze("periode") === "eigen") {
            var van = $("gl-v2-pl-af-van"), tot = $("gl-v2-pl-af-tot");
            if (van && van.value) p.set("van", van.value);
            if (tot && tot.value) p.set("tot", tot.value);
        }
        p.set("kolommen", kolommen().join(","));
        var m = marges();
        Object.keys(m).forEach(function (n) { p.set(n, String(m[n])); });
        modalEl.querySelectorAll("[data-vlag]").forEach(function (c) { p.set(c.getAttribute("data-vlag"), c.checked ? "true" : "false"); });
        return p;
    }
    function url(basis, p) { return basis + (basis.indexOf("?") >= 0 ? "&" : "?") + p.toString(); }

    function onthoud() {
        try {
            var o = { kolommen: kolommen(), vlaggen: {}, eigenMarges: {} };
            modalEl.querySelectorAll("[data-marge]").forEach(function (i) { o.eigenMarges[i.id] = i.value; });
            ["papier", "liggend", "schaal", "detail", "marges"].forEach(function (n) { o[n] = keuze(n); });
            modalEl.querySelectorAll("[data-vlag]").forEach(function (c) { o.vlaggen[c.getAttribute("data-vlag")] = c.checked; });
            window.localStorage.setItem(SLEUTEL, JSON.stringify(o));
        } catch (e) { /* zonder opslag werkt het venster gewoon met de standaardkeuzes */ }
    }
    function herstel() {
        try {
            var o = JSON.parse(window.localStorage.getItem(SLEUTEL) || "null");
            if (!o) return;
            ["papier", "liggend", "schaal", "detail", "marges"].forEach(function (n) { if (o[n]) zetKeuze(n, o[n]); });
            modalEl.querySelectorAll("[data-marge]").forEach(function (i) { if (o.eigenMarges && o.eigenMarges[i.id]) i.value = o.eigenMarges[i.id]; });
            if (Array.isArray(o.kolommen)) modalEl.querySelectorAll("[data-kol]").forEach(function (b) { b.setAttribute("aria-pressed", o.kolommen.indexOf(b.getAttribute("data-kol")) >= 0 ? "true" : "false"); });
            modalEl.querySelectorAll("[data-vlag]").forEach(function (c) { var n = c.getAttribute("data-vlag"); if (o.vlaggen && typeof o.vlaggen[n] === "boolean") c.checked = o.vlaggen[n]; });
        } catch (e) { /* ongeldige opslag negeren */ }
    }

    function toonBlad() {
        var img = $("gl-v2-pl-af-img"), heeft = bladen.length > 0;
        img.hidden = !heeft;
        if (heeft) { img.src = bladen[blad]; img.alt = "Voorbeeld van blad " + (blad + 1); }
        $("gl-v2-pl-af-vorige").disabled = !heeft || blad === 0;
        $("gl-v2-pl-af-volgende").disabled = !heeft || blad >= bladen.length - 1;
    }
    function teller(totaal) {
        $("gl-v2-pl-af-teller").textContent = bladen.length ? "Blad " + (blad + 1) + " van " + totaal : "Voorbeeld";
        var staand = keuze("liggend") === "false";
        $("gl-v2-pl-af-voet").textContent = keuze("papier") + (staand ? " staand" : " liggend") + (totaal ? " · " + totaal + (totaal === 1 ? " blad" : " bladen") : "");
    }
    var totaalBladen = 0;

    function links() {
        teller(totaalBladen);
        var p = parameters(), pdf = $("gl-v2-pl-af-pdf"), print = $("gl-v2-pl-af-print");
        p.set("download", "true"); pdf.href = url(cfg.afdrukUrl, p);
        p.set("download", "false"); print.href = url(cfg.afdrukUrl, p);
    }

    // ── laadanimatie in het kader van het voorbeeld ──
    var scherm = window.GlV2ProgressScreen;
    function laadAan() {
        var host = $("gl-v2-pl-af-laad");
        if (!scherm || !host.hidden) return;
        scherm.render(host, { art: "report", kicker: "Voorbeeld", title: "Het voorbeeld wordt gemaakt", sub: "De bladen worden opgemaakt zoals in de PDF.", busy: true, foot: ["Taken en fases ophalen …", "De Gantt tekenen …", "De bladen verdelen …"] });
        host.hidden = false;
    }
    function laadUit() { var host = $("gl-v2-pl-af-laad"); if (scherm) scherm.stop(host); host.hidden = true; host.innerHTML = ""; }

    // ── downloaden met voortgangsscherm ──
    var dlTimer = null, dlAanvraag = null;
    function dlSluit() {
        var host = $("gl-v2-pl-af-download");
        window.clearInterval(dlTimer);
        if (dlAanvraag) { dlAanvraag.abort(); dlAanvraag = null; }
        if (scherm) scherm.stop(host);
        host.hidden = true; host.innerHTML = "";
        modalEl.classList.remove("is-downloaden");
    }
    function stappen(actief, fout) {
        return ["Planning ophalen", "Bladen opmaken", "PDF klaarzetten"].map(function (t, i) {
            return { t: t, s: i < actief ? "done" : i === actief ? (fout ? "err" : "act") : "todo" };
        });
    }
    function bestandsnaam(kop) {
        var m = /filename\*=UTF-8''([^;]+)/i.exec(kop || "");
        if (m) { try { return decodeURIComponent(m[1]); } catch (e) { /* val terug op filename */ } }
        m = /filename="?([^";]+)"?/i.exec(kop || "");
        return m ? m[1] : "Planning.pdf";
    }
    function bewaar(blob, naam) {
        var a = document.createElement("a"), href = URL.createObjectURL(blob);
        a.href = href; a.download = naam;
        a.addEventListener("click", function (e) { e.stopPropagation(); });   // anders vangt de algemene downloadafhandeling (pwa.js) deze klik en opent ze de PDF in een tab
        document.body.appendChild(a); a.click(); a.remove();
        window.setTimeout(function () { URL.revokeObjectURL(href); }, 60000);
    }
    function download(adres) {
        var host = $("gl-v2-pl-af-download");
        dlSluit();
        var actief = 0, begonnen = Date.now(), deze = window.AbortController ? new AbortController() : null;
        dlAanvraag = deze;
        scherm.render(host, { art: "report", kicker: "Download", title: "De PDF wordt gemaakt", sub: "Even geduld, de planning wordt op bladen gezet.", steps: stappen(0), busy: true,
            foot: ["Taken en fases ophalen …", "De Gantt tekenen …", "Logo en kerngegevens plaatsen …", "Bijna klaar …"] });
        host.hidden = false; modalEl.classList.add("is-downloaden");
        dlTimer = window.setInterval(function () { if (actief < 2) { actief++; scherm.updateSteps(host, stappen(actief)); } }, 700);
        fetch(adres, { credentials: "same-origin", signal: deze ? deze.signal : undefined })
            .then(function (r) {
                var type = r.headers.get("content-type") || "";
                if (!r.ok || type.indexOf("pdf") < 0) throw new Error(r.status);
                var naam = bestandsnaam(r.headers.get("content-disposition"));
                return r.blob().then(function (b) { return { blob: b, naam: naam }; });
            })
            .then(function (d) {
                // de animatie blijft minstens even staan, ook als de PDF er meteen is
                dlTimer = (window.clearInterval(dlTimer), window.setTimeout(function () {
                    if (dlAanvraag !== deze) return;
                    dlAanvraag = null; bewaar(d.blob, d.naam);
                    scherm.render(host, { art: "ok", kicker: "Klaar", title: "De PDF is gedownload", sub: d.naam, steps: stappen(3),
                        actions: [{ label: "Opnieuw downloaden", id: "opnieuw" }, { label: "Terug naar de afdruk", id: "terug", primary: true }] });
                    host.onclick = function (e) {
                        var k = e.target.closest("[data-pscr]"); if (!k) return;
                        if (k.getAttribute("data-pscr") === "opnieuw") bewaar(d.blob, d.naam); else dlSluit();
                    };
                }, Math.max(0, 1600 - (Date.now() - begonnen))));
            })
            .catch(function (e) {
                if (e && e.name === "AbortError") return;
                window.clearInterval(dlTimer); dlAanvraag = null;
                scherm.render(host, { art: "warn", kicker: "Niet gelukt", warn: true, title: "De PDF kon niet gemaakt worden", sub: "Probeer het zo opnieuw. Blijft het mislopen, meld het dan.", steps: stappen(actief, true),
                    actions: [{ label: "Terug naar de afdruk", id: "terug" }, { label: "Opnieuw proberen", id: "opnieuw", primary: true }] });
                host.onclick = function (ev) {
                    var k = ev.target.closest("[data-pscr]"); if (!k) return;
                    if (k.getAttribute("data-pscr") === "opnieuw") download(adres); else dlSluit();
                };
            });
    }
    modalEl.addEventListener("hidden.bs.modal", function () { dlSluit(); laadUit(); });
    // Op een gsm heet dit "Planning als PDF" en kan je de PDF delen (Web Share met een bestand); zonder die mogelijkheid blijft enkel het downloaden
    var delenKnop = $("gl-v2-pl-af-delen");
    function gsm() { return !!window.matchMedia && window.matchMedia("(max-width: 575.98px)").matches; }
    modalEl.addEventListener("show.bs.modal", function () {
        var titel = $("gl-v2-pl-af-titel"); if (titel) titel.textContent = gsm() ? "Planning als PDF" : "Planning afdrukken";
        delenKnop.hidden = !(gsm() && navigator.share && navigator.canShare);
    });
    delenKnop.addEventListener("click", function () {
        var p = parameters(); p.set("download", "true");
        var oud = delenKnop.innerHTML; delenKnop.disabled = true; delenKnop.textContent = "Even geduld …";
        fetch(url(cfg.afdrukUrl, p), { credentials: "same-origin" })
            .then(function (r) { var type = r.headers.get("content-type") || ""; if (!r.ok || type.indexOf("pdf") < 0) throw new Error(r.status); var naam = bestandsnaam(r.headers.get("content-disposition")); return r.blob().then(function (b) { return new File([b], naam, { type: "application/pdf" }); }); })
            .then(function (file) { if (!navigator.canShare({ files: [file] })) throw new Error("niet deelbaar"); return navigator.share({ files: [file], title: file.name }); })
            .catch(function (e) { if (e && e.name === "AbortError") return; $("gl-v2-pl-af-pdf").click(); })
            .then(function () { delenKnop.disabled = false; delenKnop.innerHTML = oud; });
    });
    $("gl-v2-pl-af-pdf").addEventListener("click", function (e) {
        if (!scherm || !window.fetch) return;                 // zonder onderdelen: de gewone downloadlink
        e.preventDefault(); e.stopPropagation();
        download(this.href);
    });

    function vernieuw() {
        links();
        window.clearTimeout(timer);
        timer = window.setTimeout(haalVoorbeeld, 350);
    }
    function haalVoorbeeld() {
        if (aanvraag) aanvraag.abort();
        aanvraag = window.AbortController ? new AbortController() : null;
        var vak = $("gl-v2-pl-af-blad"), leeg = $("gl-v2-pl-af-leeg");
        vak.classList.add("is-bezig"); vak.setAttribute("aria-busy", "true");
        leeg.hidden = true; laadAan();
        var deze = aanvraag;
        fetch(url(cfg.afdrukVoorbeeldUrl, parameters()), { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" }, signal: deze ? deze.signal : undefined })
            .then(function (r) { if (!r.ok) throw new Error(r.status); return r.json(); })
            .then(function (d) {
                bladen = d.bladen || []; totaalBladen = d.totaal || bladen.length; blad = Math.min(blad, Math.max(0, bladen.length - 1));
                leeg.hidden = bladen.length > 0;
                var m = (d.meldingen || []).join(" ");
                $("gl-v2-pl-af-melding").hidden = !m; $("gl-v2-pl-af-melding-tekst").textContent = m;
                toonBlad(); teller(totaalBladen);
                laadUit(); vak.classList.remove("is-bezig"); vak.removeAttribute("aria-busy");
            })
            .catch(function (e) {
                if (e && e.name === "AbortError") return;
                bladen = []; toonBlad(); teller(0);
                leeg.hidden = false; leeg.textContent = "Het voorbeeld kon niet gemaakt worden. Probeer het zo opnieuw.";
                laadUit(); vak.classList.remove("is-bezig"); vak.removeAttribute("aria-busy");
            });
    }

    document.addEventListener("gl-v2-pl:afdrukken", function (e) {
        planningId = e.detail && e.detail.planningId ? e.detail.planningId : 0;
        $("gl-v2-pl-af-sub").textContent = e.detail && e.detail.naam ? e.detail.naam : "";
        bladen = []; blad = 0; toonBlad(); teller(0); $("gl-v2-pl-af-melding").hidden = true;
        $("gl-v2-pl-af-datums").hidden = keuze("periode") !== "eigen";
        $("gl-v2-pl-af-marges").hidden = keuze("marges") !== "eigen";
        // een open gsm-blad ("Meer") eerst sluiten
        if (window.GlV2Menu) window.GlV2Menu.closeAll();
        if (window.bootstrap) window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
        vernieuw();
    });

    modalEl.addEventListener("click", function (e) {
        var k = e.target.closest("[data-keuze] button");
        if (k) {
            var naam = k.parentElement.getAttribute("data-keuze");
            zetKeuze(naam, k.getAttribute("data-v"));
            if (naam === "periode") $("gl-v2-pl-af-datums").hidden = k.getAttribute("data-v") !== "eigen";
            if (naam === "marges") $("gl-v2-pl-af-marges").hidden = k.getAttribute("data-v") !== "eigen";
            blad = 0; onthoud(); vernieuw(); return;
        }
        var kol = e.target.closest("[data-kol]");
        if (kol) { kol.setAttribute("aria-pressed", kol.getAttribute("aria-pressed") === "true" ? "false" : "true"); onthoud(); vernieuw(); return; }
        if (e.target.closest("#gl-v2-pl-af-vorige")) { if (blad > 0) blad--; toonBlad(); teller(totaalBladen); return; }
        if (e.target.closest("#gl-v2-pl-af-volgende")) { if (blad < bladen.length - 1) blad++; toonBlad(); teller(totaalBladen); return; }
        if (e.target.closest("#gl-v2-pl-af-zoom") || e.target.id === "gl-v2-pl-af-img") {
            var groot = $("gl-v2-pl-af-blad").classList.toggle("is-groot");
            $("gl-v2-pl-af-zoom").setAttribute("aria-pressed", groot ? "true" : "false");
        }
    });
    // schakelaars en datumvelden
    modalEl.addEventListener("change", function (e) {
        if (e.target.hasAttribute("data-vlag")) { onthoud(); vernieuw(); }
        else if (e.target.hasAttribute("data-marge")) { onthoud(); vernieuw(); }
        else if (e.target.id === "gl-v2-pl-af-van" || e.target.id === "gl-v2-pl-af-tot") { blad = 0; vernieuw(); }
    });

    herstel();
})();
