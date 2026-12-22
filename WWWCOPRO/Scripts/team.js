/* Teampagina: still eerst, video bij hover (muis) of bij een klik/tik/Enter.
   De video wordt pas gedownload wanneer ze voor het eerst moet spelen. */
(function () {
    'use strict';

    var minderBeweging = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var actief = null;

    document.querySelectorAll('[data-team-media]').forEach(function (media) {
        var video = media.querySelector('.team-video');
        var knop = media.querySelector('.team-play');
        if (!video || !knop) { return; }

        var kaart = { stop: stop };
        var gewenst = false;
        var terugspoelen = 0;

        function label() {
            knop.setAttribute('aria-label', (gewenst ? 'Stop de video van ' : 'Speel de video van ') + knop.getAttribute('data-naam') + (gewenst ? '' : ' af'));
        }

        function start() {
            if (gewenst) { return; }
            if (actief && actief !== kaart) { actief.stop(); }
            actief = kaart;
            gewenst = true;
            clearTimeout(terugspoelen);
            label();
            // Afgebroken door een snelle mouseleave, of geweigerd door de browser: terug naar de still.
            var belofte = video.play();
            if (belofte && belofte.catch) { belofte.catch(function () { if (gewenst && video.paused) { stop(); } }); }
            // Speelt ze nog na een korte mouseleave, dan komt er geen nieuw 'playing'-event.
            if (!video.paused && video.readyState > 2) { media.classList.add('speelt'); }
        }

        function stop() {
            if (!gewenst) { return; }
            gewenst = false;
            if (actief === kaart) { actief = null; }
            media.classList.remove('speelt');
            label();
            // Eerst uitfaden, dan pas terug naar het begin.
            terugspoelen = setTimeout(function () {
                video.pause();
                if (video.readyState > 0) { video.currentTime = 0; }
            }, 350);
        }

        video.addEventListener('playing', function () {
            if (gewenst) { media.classList.add('speelt'); }
        });
        video.addEventListener('error', function () {
            stop();
            knop.hidden = true;
        });

        media.addEventListener('pointerenter', function (e) {
            if (e.pointerType === 'mouse' && !minderBeweging) { start(); }
        });
        media.addEventListener('pointerleave', function (e) {
            if (e.pointerType === 'mouse') { stop(); }
        });
        knop.addEventListener('click', function () {
            if (gewenst) { stop(); } else { start(); }
        });

        // Op een telefoon is er geen mouseleave: stoppen zodra het beeld uit het scherm scrolt.
        if ('IntersectionObserver' in window) {
            new IntersectionObserver(function (entries) {
                if (!entries[entries.length - 1].isIntersecting) { stop(); }
            }).observe(media);
        }

        knop.hidden = false;
    });
})();
