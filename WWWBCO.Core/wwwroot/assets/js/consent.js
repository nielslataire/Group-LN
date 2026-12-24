/* Cookietoestemming: enkel Google Tag Manager is optioneel en laadt pas na "Aanvaarden". De keuze blijft 180 dagen bewaard. */
(() => {
  const NAAM = 'bco_toestemming';
  const GTM = 'GTM-59FLTJNQ';
  const melding = document.getElementById('cookiemelding');
  if (!melding) return;
  const lees = () => (document.cookie.split('; ').find((c) => c.startsWith(NAAM + '=')) || '').split('=')[1] || '';
  const bewaar = (waarde) => {
    document.cookie = NAAM + '=' + waarde + '; max-age=' + 180 * 24 * 3600 + '; path=/; SameSite=Lax' + (location.protocol === 'https:' ? '; Secure' : '');
  };
  const laadGtm = () => {
    if (window.__gtmGeladen) return;
    window.__gtmGeladen = true;
    window.dataLayer = window.dataLayer || [];
    window.dataLayer.push({ 'gtm.start': Date.now(), event: 'gtm.js' });
    const s = document.createElement('script');
    s.async = true;
    s.src = 'https://www.googletagmanager.com/gtm.js?id=' + GTM;
    document.head.appendChild(s);
  };
  const rest = () => [...document.body.children].filter((e) => e !== melding && e.tagName !== 'SCRIPT');
  const toon = () => { rest().forEach((e) => e.setAttribute('inert', '')); document.body.classList.add('cookie-open'); melding.hidden = false; melding.querySelector('[data-keuze="ja"]').focus({ preventScroll: true }); };
  const kies = (waarde) => {
    bewaar(waarde);
    melding.hidden = true;
    rest().forEach((e) => e.removeAttribute('inert'));
    document.body.classList.remove('cookie-open');
    if (waarde === 'ja') laadGtm();
  };
  melding.querySelectorAll('[data-keuze]').forEach((k) => k.addEventListener('click', () => kies(k.dataset.keuze)));
  document.querySelectorAll('[data-cookie-instellingen]').forEach((k) => k.addEventListener('click', toon));
  const huidig = lees();
  if (huidig === 'ja') laadGtm();
  else if (huidig !== 'nee') toon();
})();
