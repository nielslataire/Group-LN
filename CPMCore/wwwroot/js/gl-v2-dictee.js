// gl-v2 — titel van een punt inspreken met de spraakherkenning van het toestel zelf (iPhone/iPad: Apple, Chrome/Edge: de browser).
// Eén tik op de microfoon, geen OpenAI. Werkt de browser niet mee, dan verschijnt de knop niet en blijft het toetsenbord over.
(function () {
    "use strict";
    var Recognition = window.SpeechRecognition || window.webkitSpeechRecognition;
    if (!Recognition) return;
    // Safari op iPhone/iPad meldt niet altijd dat een opname gedaan is (geen onend). De knop wacht daar daarom nooit op:
    // hij sluit zelf af na de definitieve tekst, na een stilte of bij een tweede tik, en breekt de oude opname af voor een nieuwe start.
    var SILENCE_MS = 2000, FIRST_MS = 8000;
    var active = null;   // de opname die nu luistert
    var last = null;     // de recentste herkenner, ook als hij al afgesloten is

    // Fout in Safari op iPhone/iPad (WebKit-bug 321436): na de eerste opname hoort hij niets meer. Wat helpt: vlak voor elke
    // opname een zinnetje laten voorlezen (op volume 0, je hoort het niet), en een opname nooit zelf afbreken (geen stop/abort), hij eindigt vanzelf.
    var IOS = /iP(ad|hone|od)/.test(navigator.userAgent) || (navigator.platform === "MacIntel" && navigator.maxTouchPoints > 1);
    var utterance = null;   // bewaren, anders ruimt Safari hem op vóór onend
    function cut(rec, how) { if (rec && !IOS) { try { rec[how](); } catch (x) { } } }
    function announce(then) {
        if (!IOS || !window.speechSynthesis) { then(); return; }
        var done = false, fallback = setTimeout(go, 3000);
        function go() { if (done) return; done = true; clearTimeout(fallback); setTimeout(then, 400); }
        speechSynthesis.cancel();
        utterance = new SpeechSynthesisUtterance("Zeg het maar");
        utterance.lang = "nl-BE"; utterance.volume = 0; utterance.onend = go; utterance.onerror = go;
        speechSynthesis.speak(utterance);
    }

    // opslaan stopt de opname: nakomende woorden belanden niet in het volgende punt (op iPad/iPhone sluit de microfoon even later vanzelf)
    function cancel() {
        var rec = last;
        last = null;
        if (active) active.finish();
        cut(rec, "abort");
    }
    // in de capture-fase, dus vóór het opslaan zelf de titel leest of leegmaakt
    document.addEventListener("click", function (e) { if (e.target.closest("#qp-save, #qp-save-next, #pt-new-save, #pt-new-save-next")) cancel(); }, true);
    document.addEventListener("keydown", function (e) { if (e.key === "Enter" && (e.target.id === "qp-title" || e.target.id === "pt-new-title")) cancel(); }, true);

    ["qp-title", "pt-new-title"].forEach(function (id) {
        var input = document.getElementById(id), box = input && input.closest(".gl-v2-field-box");
        if (!box) return;
        var button = document.createElement("button");
        button.type = "button"; button.className = "gl-v2-dictee";
        button.setAttribute("aria-label", "Titel inspreken"); button.setAttribute("aria-pressed", "false");
        button.innerHTML = '<i class="ph ph-microphone" aria-hidden="true"></i>';
        box.appendChild(button);
        var note = document.createElement("span");
        note.className = "gl-v2-field-help gl-v2-dictee-note"; note.setAttribute("role", "alert"); note.hidden = true;
        box.insertAdjacentElement("afterend", note);

        function state(on) {
            button.classList.toggle("is-recording", on);
            button.setAttribute("aria-pressed", on ? "true" : "false");
            button.querySelector("i").className = on ? "ph ph-stop" : "ph ph-microphone";
        }
        function say(text) { note.textContent = text; note.hidden = false; }

        function start() {
            note.hidden = true;
            cut(last, "abort");
            last = null;
            var rec = null, before = input.value.trim(), heard = false, timer = null;
            var session = { button: button, finish: finish };
            function wait(ms) { clearTimeout(timer); timer = setTimeout(function () { finish(); if (!heard) say("Niets gehoord. Tik nog eens op de microfoon."); }, ms); }
            // knop meteen vrijgeven; stop() levert eventueel nog de laatste woorden
            function finish() {
                clearTimeout(timer);
                if (active !== session) return;
                active = null; state(false); note.hidden = true;
                cut(rec, "stop");
                setTimeout(function () { if (last === rec && !active) cut(rec, "abort"); }, 1500);
            }
            function listen() {
                if (active !== session) return;   // intussen opnieuw getikt of opgeslagen
                rec = new Recognition();
                rec.lang = "nl-BE"; rec.interimResults = true; rec.continuous = false;
                rec.onresult = function (e) {
                    if (last !== rec) return;
                    if (!input.offsetParent) { finish(); return; }   // formulier intussen gesloten
                    var results = Array.prototype.slice.call(e.results);
                    var text = results.map(function (r) { return r[0].transcript; }).join("").trim().replace(/[.!?]+$/, "");
                    if (!text) return;
                    heard = true;
                    input.value = before ? before + " " + text : text.charAt(0).toUpperCase() + text.slice(1);
                    input.dispatchEvent(new Event("input", { bubbles: true }));
                    if (results[results.length - 1].isFinal) finish();
                    else if (active === session) wait(SILENCE_MS);
                };
                rec.onerror = function (e) {
                    if (last !== rec || e.error === "aborted") return;
                    finish();
                    if (e.error === "no-speech") { if (!heard) say("Niets gehoord. Tik nog eens op de microfoon."); return; }
                    say(e.error === "not-allowed" || e.error === "service-not-allowed"
                        ? "Geen toegang tot de microfoon of dicteren staat uit. Kijk de instellingen van je toestel na."
                        : "Inspreken lukt nu niet. Gebruik de microfoon op je toetsenbord.");
                };
                rec.onend = function () { finish(); };
                try { rec.start(); last = rec; wait(FIRST_MS); if (IOS) say("Spreek maar …"); }
                catch (x) { finish(); say("Inspreken lukt nu niet. Tik nog eens of gebruik de microfoon op je toetsenbord."); }
            }
            active = session; state(true);
            if (IOS) say("Even wachten …");   // Safari heeft eerst een seconde nodig
            announce(listen);
        }

        button.addEventListener("click", function () {
            if (active) { var same = active.button === button; active.finish(); if (same) return; }
            start();
        });
    });
})();
