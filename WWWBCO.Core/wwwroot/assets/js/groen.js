/* Bco: gedrag bij het ontwerp "groen in balans". Geen bibliotheken; elk onderdeel doet niets als het niet op de pagina staat. */
(() => {
  'use strict';
  const alle = (kiezer, van = document) => [...van.querySelectorAll(kiezer)];

  /* Menu op gsm */
  const knop = document.querySelector('[aria-controls="mobiel-menu"]');
  const menu = document.getElementById('mobiel-menu');
  if (knop && menu) {
    const zet = (open) => { menu.hidden = !open; knop.setAttribute('aria-expanded', String(open)); knop.querySelector('.sr-only').textContent = open ? 'Menu sluiten' : 'Menu openen'; };
    knop.addEventListener('click', () => zet(menu.hidden));
    document.addEventListener('keydown', (e) => { if (e.key === 'Escape' && !menu.hidden) { zet(false); knop.focus(); } });
  }

  /* Openingsvideo: speelt stil af, stopt bij "minder beweging", met een pauzeknop */
  const video = document.querySelector('.opening video');
  const videoknop = document.querySelector('.videoknop');
  if (video && videoknop) {
    const toon = (speelt) => { videoknop.dataset.speelt = speelt ? 'ja' : 'nee'; videoknop.setAttribute('aria-label', speelt ? 'Video pauzeren' : 'Video afspelen'); };
    video.addEventListener('play', () => toon(true));
    video.addEventListener('pause', () => toon(false));
    const voorkeur = window.matchMedia('(prefers-reduced-motion: reduce)');
    const sync = () => { if (voorkeur.matches) video.pause(); else video.play().catch(() => toon(false)); };
    voorkeur.addEventListener('change', sync);
    sync();
    videoknop.addEventListener('click', () => { if (video.paused) video.play().catch(() => toon(false)); else video.pause(); });
  }

  /* Fotomuur: strek, kop, kop, strek. De laatste rij wordt altijd vol gemaakt. */
  alle('.wand[data-verband]').forEach((wand) => {
    const zichtbaar = alle('.steen', wand).filter((t) => !t.hidden);
    zichtbaar.forEach((steen, i) => {
      const laatste = i === zichtbaar.length - 1;
      const soort = [laatste ? 'a' : 's', laatste ? 'c' : 'k', laatste ? 'b' : 'k', 's'][i % 4];
      steen.classList.remove('a', 'b', 'c', 'k', 's');
      steen.classList.add(soort);
    });
  });

  /* Contactformulier: rust, bezig, klaar of fout */
  alle('form[data-formulier]').forEach((form) => {
    const toon = (toestand) => alle('[data-toestand]', form).forEach((e) => {
      e.hidden = !(e.dataset.toestand === toestand || (toestand === 'fout' && e.dataset.toestand === 'rust'));
    });
    const keur = (veld) => {
      const id = veld.id + '-fout';
      let regel = document.getElementById(id);
      const goed = veld.checkValidity();
      if (goed) { regel?.remove(); veld.removeAttribute('aria-invalid'); veld.removeAttribute('aria-describedby'); }
      else {
        if (!regel) { regel = document.createElement('p'); regel.id = id; regel.className = 'veldfout'; veld.after(regel); }
        regel.textContent = veld.dataset.fout;
        veld.setAttribute('aria-invalid', 'true');
        veld.setAttribute('aria-describedby', id);
      }
      return goed;
    };
    const velden = alle('.veld', form);
    velden.forEach((veld) => veld.addEventListener('input', () => { if (veld.hasAttribute('aria-invalid')) keur(veld); }));
    form.addEventListener('input', () => { if (form.querySelector('[data-toestand="klaar"]:not([hidden])')) toon('rust'); });
    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      const fouten = velden.filter((veld) => !keur(veld));
      if (fouten.length) { fouten[0].focus(); return; }
      const gegevens = new FormData(form);
      toon('bezig');
      try {
        const antwoord = await fetch(form.action, { method: 'POST', body: gegevens });
        if (!antwoord.ok) throw new Error('status ' + antwoord.status);
        form.reset();
        toon('klaar');
      } catch { toon('fout'); }
    });
  });
})();
