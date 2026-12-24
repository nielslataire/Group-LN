/* reCAPTCHA v3 voor het contactformulier: het Google-script wordt pas geladen als iemand het formulier gebruikt,
   en het token wordt in het verborgen veld gezet zodat bco.js het meestuurt. */
(() => {
  const script = document.currentScript;
  const sleutel = script && script.dataset.sitekey;
  const actie = (script && script.dataset.actie) || 'contact';
  const form = document.querySelector('form[data-formulier]');
  if (!sleutel || !form) return;
  const veld = form.querySelector('input[name="captcha"]');
  let gestart = false;
  const token = () => window.grecaptcha.execute(sleutel, { action: actie }).then((t) => { veld.value = t; });
  const start = () => {
    if (gestart) return;
    gestart = true;
    const s = document.createElement('script');
    s.src = 'https://www.google.com/recaptcha/api.js?render=' + encodeURIComponent(sleutel);
    s.onload = () => window.grecaptcha.ready(() => { token(); setInterval(token, 90000); });
    document.head.appendChild(s);
  };
  form.addEventListener('focusin', start, { once: true });
  /* Na een verzending is het token verbruikt: vraag een nieuw. */
  form.addEventListener('reset', () => { if (window.grecaptcha) setTimeout(() => window.grecaptcha.ready(token), 500); });
})();
