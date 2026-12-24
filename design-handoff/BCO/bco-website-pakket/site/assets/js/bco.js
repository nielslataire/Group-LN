/* BCO Aannemingen. Gedrag bij het ontwerp van december 2026. Geen bibliotheken nodig.
   Alles werkt per onderdeel: staat een onderdeel niet op de pagina, dan gebeurt er niets. */
(() => {
  'use strict';
  const alle = (kiezer, van = document) => [...van.querySelectorAll(kiezer)];

  /* Menu op gsm */
  const menuknop = document.querySelector('[aria-controls="mobiel-menu"]');
  const menu = document.getElementById('mobiel-menu');
  if (menuknop && menu) {
    const zet = (open) => {
      menu.hidden = !open;
      menuknop.setAttribute('aria-expanded', String(open));
      menuknop.textContent = open ? 'Sluiten' : 'Menu';
    };
    menuknop.addEventListener('click', () => zet(menu.hidden));
    document.addEventListener('keydown', (e) => {
      if (e.key === 'Escape' && !menu.hidden) { zet(false); menuknop.focus(); }
    });
  }

  /* Metsellagen in Vlaams verband, geteld in kwart stenen: strek = 4, kop = 2, klezoor = 1.
     Laag A begint met een strek, laag B met een kop en een klezoor. Elke laag eindigt op een hele steen. */
  function verband(even, kwarten) {
    const laag = [];
    if (even) {
      for (let som = 0, i = 0; som < kwarten; i++) { const w = i % 2 ? 2 : 4; laag.push(w); som += w; }
    } else {
      laag.push(2, 1);
      for (let i = 0; i < Math.floor((kwarten - 6) / 3); i++) laag.push(i % 2 ? 2 : 4);
      laag.push(1, 2);
    }
    return laag;
  }
  function metsellaag(stenen, kwarten, kies) {
    const rij = document.createElement('span');
    rij.className = 'metsellaag';
    rij.style.setProperty('--kwarten', kwarten);
    stenen.forEach((breedte, i) => {
      const steen = document.createElement('span');
      steen.style.gridColumn = 'span ' + breedte;
      steen.className = kies(i);
      rij.append(steen);
    });
    return rij;
  }

  /* Bouwmuur. <ol class="muur" data-fase="4"> met zes <li>, de bovenste is fase 6.
     Fasen onder de huidige zijn vol. De huidige fase stopt halverwege de derde laag. */
  alle('.muur[data-fase]').forEach((muur) => {
    const fase = Number(muur.dataset.fase);
    const groot = muur.classList.contains('muur-groot');
    const kwarten = groot ? 22 : 10;  /* enkel 10, 16, 22, 28 ... laten beide lagen gelijk eindigen */
    let zaad = 11;
    const lot = () => (zaad = (zaad * 16807) % 2147483647) / 2147483647;
    alle(':scope > li', muur).forEach((li, index) => {
      const nummer = 6 - index;
      const vak = document.createElement('span');
      vak.className = 'lagen';
      vak.setAttribute('aria-hidden', 'true');
      for (let z = 3; z >= 0; z--) {
        let stenen = nummer <= fase ? verband(z % 2 === 0, kwarten) : [];
        if (nummer === fase && z === 3) stenen = [];
        if (nummer === fase && z === 2) stenen = stenen.slice(0, groot ? 3 : 1);
        let vorige = 0;
        vak.append(metsellaag(stenen, kwarten, () => {
          let toon;
          do { toon = 1 + Math.floor(lot() * 5); } while (toon === vorige);
          vorige = toon;
          return 't' + toon;
        }));
      }
      li.prepend(vak);
    });
  });

  /* Lader. Zet <span class="lader" role="status" aria-label="Pagina laadt"></span> waar iets langer dan 0,3 s duurt. */
  alle('.lader').forEach((lader) => {
    const start = [0, 3, 8];
    for (let z = 2; z >= 0; z--) {
      const rij = metsellaag(verband(z % 2 === 0, 10), 10, (i) => ((i + z) % 3 ? 't1' : 't2'));
      [...rij.children].forEach((steen, i) => { steen.style.animationDelay = ((start[z] + i) * 0.12).toFixed(2) + 's'; });
      lader.append(rij);
    }
  });

  /* Fotomuur: strek, kop, kop, strek. De laatste rij wordt altijd vol gemaakt. */
  function legMuur(wand) {
    const zichtbaar = alle('.steen', wand).filter((s) => !s.hidden);
    zichtbaar.forEach((steen, i) => {
      const laatste = i === zichtbaar.length - 1;
      const soort = [laatste ? 'a' : 's', laatste ? 'c' : 'k', laatste ? 'b' : 'k', 's'][i % 4];
      steen.classList.remove('a', 'b', 'c', 'k', 's');
      steen.classList.add(soort);
    });
  }
  alle('.wand[data-verband]').forEach(legMuur);

  /* Foto's die nog laden: eerst een zacht vlak, dan schuift de foto van onder naar boven open. */
  alle('.steen img').forEach((foto) => {
    if (foto.complete) return;
    const tegel = foto.closest('.steen');
    tegel.classList.add('laadt');
    foto.addEventListener('load', () => { tegel.classList.remove('laadt'); foto.classList.add('onthul'); }, { once: true });
    foto.addEventListener('error', () => tegel.classList.remove('laadt'), { once: true });
  });

  /* Contactformulier: rust, bezig, klaar of fout.
     data-demo doet alsof er verstuurd wordt. Haal dat attribuut weg zodra action naar de echte verwerking wijst. */
  alle('form[data-formulier]').forEach((form) => {
    const toon = (toestand) => alle('[data-toestand]', form).forEach((e) => {
      e.hidden = !(e.dataset.toestand === toestand || (toestand === 'fout' && e.dataset.toestand === 'rust'));
    });
    const keur = (veld) => {
      const id = veld.id + '-fout';
      let regel = document.getElementById(id);
      const goed = veld.checkValidity();
      if (goed) {
        regel?.remove();
        veld.removeAttribute('aria-invalid');
        veld.removeAttribute('aria-describedby');
      } else {
        if (!regel) {
          regel = document.createElement('p');
          regel.id = id;
          regel.className = 'veldfout';
          veld.after(regel);
        }
        regel.textContent = veld.dataset.fout;
        veld.setAttribute('aria-invalid', 'true');
        veld.setAttribute('aria-describedby', id);
      }
      return goed;
    };
    const velden = alle('.veld', form);
    velden.forEach((veld) => veld.addEventListener('input', () => { if (veld.hasAttribute('aria-invalid')) keur(veld); }));
    /* Na een geslaagde verzending komt de knop terug zodra iemand opnieuw begint te typen. */
    form.addEventListener('input', () => { if (form.querySelector('[data-toestand="klaar"]:not([hidden])')) toon('rust'); });
    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      const fouten = velden.filter((veld) => !keur(veld));
      if (fouten.length) { fouten[0].focus(); return; }
      const gegevens = new FormData(form);
      toon('bezig');
      try {
        if (form.hasAttribute('data-demo')) await new Promise((klaar) => setTimeout(klaar, 1800));
        else {
          const antwoord = await fetch(form.action, { method: 'POST', body: gegevens });
          if (!antwoord.ok) throw new Error('status ' + antwoord.status);
        }
        form.reset();
        toon('klaar');
      } catch {
        toon('fout');
      }
    });
  });
})();
