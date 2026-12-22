/* Teampagina: elk raam is een persoon. Hover, tik of aanbellen doet het licht aan
   en speelt de video. Het licht blijft aan bij de laatst gekozen persoon.
   Een video wordt pas gedownload wanneer ze voor het eerst moet spelen. */
(function () {
    'use strict';

    var gevel = document.getElementById('gevel');
    if (!gevel) { return; }

    var minderBeweging = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var bewoners = {};
    var speelt = null;

    function lichtAan(sleutel) {
        gevel.querySelectorAll('.woning, .bel').forEach(function (el) {
            el.classList.toggle('is-aan', el.getAttribute('data-lid') === sleutel);
        });
        gevel.querySelectorAll('[data-info]').forEach(function (el) {
            el.hidden = el.getAttribute('data-info') !== sleutel;
        });
    }

    function maakBewoner(woning) {
        var video = woning.querySelector('.raam-video');
        var gewenst = false;
        var terugspoelen = 0;

        function start() {
            if (!video || gewenst) { return; }
            if (speelt) { speelt.stop(); }
            speelt = bewoner;
            gewenst = true;
            clearTimeout(terugspoelen);
            // Geweigerd door de browser of bestand onbruikbaar: terug naar de still.
            var belofte = video.play();
            if (belofte && belofte.catch) { belofte.catch(function () { if (gewenst && video.paused) { stop(); } }); }
            // Speelt ze nog na een korte mouseleave, dan komt er geen nieuw 'playing'-event.
            if (!video.paused && video.readyState > 2) { woning.classList.add('speelt'); }
        }

        function stop() {
            if (!gewenst) { return; }
            gewenst = false;
            if (speelt === bewoner) { speelt = null; }
            woning.classList.remove('speelt');
            // Eerst uitfaden, dan pas terug naar het begin.
            terugspoelen = setTimeout(function () {
                video.pause();
                if (video.readyState > 0) { video.currentTime = 0; }
            }, 350);
        }

        if (video) {
            video.addEventListener('playing', function () {
                if (gewenst) { woning.classList.add('speelt'); }
            });
            // Op een telefoon is er geen mouseleave: stoppen zodra het raam uit beeld scrolt.
            if ('IntersectionObserver' in window) {
                new IntersectionObserver(function (entries) {
                    if (!entries[entries.length - 1].isIntersecting) { stop(); }
                }).observe(woning);
            }
        }

        var bewoner = {
            start: start,
            stop: stop,
            wissel: function () { if (gewenst) { stop(); } else { start(); } }
        };
        return bewoner;
    }

    function koppel(el, knop, sleutel) {
        el.addEventListener('pointerenter', function (e) {
            if (e.pointerType !== 'mouse') { return; }
            lichtAan(sleutel);
            if (!minderBeweging) { bewoners[sleutel].start(); }
        });
        el.addEventListener('pointerleave', function (e) {
            if (e.pointerType === 'mouse') { bewoners[sleutel].stop(); }
        });
        knop.addEventListener('click', function () {
            lichtAan(sleutel);
            bewoners[sleutel].wissel();
        });
    }

    gevel.querySelectorAll('.woning').forEach(function (woning) {
        var sleutel = woning.getAttribute('data-lid');
        bewoners[sleutel] = maakBewoner(woning);
        koppel(woning.querySelector('.raam'), woning.querySelector('.raam-knop'), sleutel);
    });
    gevel.querySelectorAll('.bel').forEach(function (bel) {
        koppel(bel, bel, bel.getAttribute('data-lid'));
    });

    var eerste = gevel.querySelector('.woning');
    if (eerste) { lichtAan(eerste.getAttribute('data-lid')); }
})();
