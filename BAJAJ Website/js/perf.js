/* ============================================================
   BAJAJ FINANCE – CINEMATIC EXPERIENCE
   Performance guard (automatic, invisible on fast computers)
   ------------------------------------------------------------
   While the user scrolls, this watches how long frames take.
   If the computer cannot keep up, it adds the class "lite" to <html>.
   css/founders.css then switches off the heaviest effects (blur and
   drop-shadow filters, backdrop blur, pulsing glows) so scrolling
   stays smooth. Fast computers never see any change.

   Test it by hand:   index.html?lite=1  (force on)
                      index.html?lite=0  (guard off, full effects)
   ============================================================ */

(function () {
  'use strict';

  const root = document.documentElement;
  const params = new URLSearchParams(window.location.search);

  if (params.get('lite') === '1') { root.classList.add('lite'); return; }
  if (params.get('lite') === '0') { return; }

  const WINDOW_FRAMES = 30;     // how many scrolling frames we judge at once
  const SLOW_AVG_MS = 26;       // average above this = slower than ~38 fps

  const times = [];
  let last = performance.now();
  let lastY = window.scrollY;
  let lastMove = 0;

  function tick(now) {
    const dt = now - last;
    last = now;

    // only judge frames while the page is actually being scrolled,
    // and ignore huge gaps (tab switch, window dragged, etc.)
    const y = window.scrollY;
    if (y !== lastY) { lastMove = now; lastY = y; }

    if (now - lastMove < 200 && dt < 250) {
      times.push(dt);
      if (times.length > WINDOW_FRAMES) times.shift();

      if (times.length === WINDOW_FRAMES) {
        const avg = times.reduce((a, b) => a + b, 0) / WINDOW_FRAMES;
        if (avg > SLOW_AVG_MS) {
          root.classList.add('lite');
          return;               // decision made, stop watching
        }
      }
    }
    requestAnimationFrame(tick);
  }

  requestAnimationFrame(tick);
})();