/* Teampagina: hover (muis), tik of Enter brengt een persoon naar voren en speelt de video.
   Een video wordt pas gedownload wanneer ze voor het eerst moet spelen. */
(function () {
    'use strict';

    var lijst = document.getElementById('teamLijst');
    if (!lijst) { return; }
    lijst.classList.add('met-js');

    var minderBeweging = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var stopActieve = null;

    lijst.querySelectorAll('.team-lid').forEach(function (lid) {
        var video = lid.querySelector('video');
        var knop = lid.querySelector('.team-knop');
        var speelt = false;
        var terugspoelen = 0;

        function activeer() {
            if (stopActieve && stopActieve !== deactiveer) { stopActieve(); }
            stopActieve = deactiveer;
            lid.classList.add('is-actief');
            lijst.classList.add('heeft-actief');
        }

        function deactiveer() {
            stop();
            if (stopActieve !== deactiveer) { return; }
            stopActieve = null;
            lid.classList.remove('is-actief');
            lijst.classList.remove('heeft-actief');
        }

        function speel() {
            if (!video || speelt) { return; }
            speelt = true;
            clearTimeout(terugspoelen);
            // Geweigerd door de browser of bestand onbruikbaar: terug naar de still.
            var belofte = video.play();
            if (belofte && belofte.catch) { belofte.catch(function () { if (speelt && video.paused) { stop(); } }); }
            // Speelt ze nog na een korte mouseleave, dan komt er geen nieuw 'playing'-event.
            if (!video.paused && video.readyState > 2) { lid.classList.add('speelt'); }
        }

        function stop() {
            if (!speelt) { return; }
            speelt = false;
            lid.classList.remove('speelt');
            // Eerst uitfaden, dan pas terug naar het begin.
            terugspoelen = setTimeout(function () {
                video.pause();
                if (video.readyState > 0) { video.currentTime = 0; }
            }, 250);
        }

        lid.addEventListener('pointerenter', function (e) {
            if (e.pointerType !== 'mouse') { return; }
            activeer();
            if (!minderBeweging) { speel(); }
        });
        lid.addEventListener('pointerleave', function (e) {
            if (e.pointerType === 'mouse') { deactiveer(); }
        });

        if (!video || !knop) { return; }

        video.addEventListener('playing', function () {
            if (speelt) { lid.classList.add('speelt'); }
        });
        knop.addEventListener('click', function () {
            if (speelt) { deactiveer(); } else { activeer(); speel(); }
        });
        // Op een telefoon is er geen mouseleave: stoppen zodra het beeld uit het scherm scrolt.
        if ('IntersectionObserver' in window) {
            new IntersectionObserver(function (entries) {
                if (!entries[entries.length - 1].isIntersecting) { deactiveer(); }
            }).observe(lid);
        }
    });
})();
