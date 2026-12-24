/* Meet de ontwerpregels op de pagina die openstaat.
   Gebruik: plak dit in de console van de browser, of voer het uit met page.evaluate() in Playwright.
   Een leeg object {} betekent: geen fouten gevonden. */
(() => {
  const fouten = {};
  const meld = (soort, waar) => { (fouten[soort] ??= []).length < 8 && fouten[soort].push(waar); };
  const blad = document.querySelector('.blad') ?? document.body;
  if (document.documentElement.scrollWidth > innerWidth) meld('pagina breder dan het scherm', document.documentElement.scrollWidth);
  for (const e of blad.querySelectorAll('*')) {
    if (e.tagName === 'BR' || !e.getClientRects().length || e.closest('.skip')) continue;
    const c = getComputedStyle(e);
    const waar = `${e.tagName.toLowerCase()}.${e.className} "${e.textContent.trim().slice(0, 30)}"`;
    /* op schermen breder dan 1536 is de zijmarge berekend, dus die telt niet mee */
    const maten = ['paddingTop', 'paddingBottom', 'rowGap', 'columnGap', 'lineHeight', ...(innerWidth <= 1536 ? ['paddingLeft', 'paddingRight'] : [])];
    for (const m of maten) { const v = parseFloat(c[m]); if (v && v % 4) meld(`${m} ${v} is geen veelvoud van 4`, waar); }
    if (c.borderRadius !== '0px') meld('afgeronde hoek', waar);
    if (/^(A|BUTTON|INPUT|TEXTAREA)$/.test(e.tagName) && e.offsetHeight < 48) meld(`klikvlak ${e.offsetHeight} hoog, minstens 48`, waar);
    if (e.clientWidth && c.overflow === 'visible' && e.scrollWidth > e.clientWidth + 1) meld('inhoud steekt uit', waar);
    if (c.backgroundColor === 'rgb(216, 188, 133)' && !e.closest('a, button, [role="status"]')) meld('goud op iets wat geen actie is', waar);
    if (e.tagName === 'IMG' && !e.hasAttribute('alt')) meld('foto zonder alt', e.src);
  }
  const tekst = blad.textContent.match(/\[[^\]]{2,}\]/g);
  if (tekst) fouten['nog in te vullen'] = [...new Set(tekst)];
  return fouten;
})();
