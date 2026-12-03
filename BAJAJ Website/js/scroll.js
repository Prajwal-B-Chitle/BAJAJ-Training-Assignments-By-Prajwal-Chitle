/* Converts the page scroll position into a smooth progress value (0 to 1)
   and tells every module where its part of the scroll lives. */
const Scroll = (() => {
  const track = document.getElementById('track');
  const root = document.documentElement;
  let target = 0;    // where the scrollbar really is
  let current = 0;   // smoothed value that chases the target
  let oldFrac = 1;   // share of the whole scroll that belongs to the ORIGINAL scenes
  let layoutData = {
    old: 1,
    founders: { start: 1, exit: 1, end: 1 },
    pages: []
  };

  function readTarget() {
    const max = track.offsetHeight - window.innerHeight;
    target = max > 0 ? Anim.clamp(window.scrollY / max) : 0;
  }

  function cssNumber(name, fallback) {
    const raw = getComputedStyle(root).getPropertyValue(name).trim();   // e.g. "650vh"
    const v = parseFloat(raw);
    return isFinite(v) ? v : fallback;
  }

  /* The page is now: [original scenes] + [founders] + [page 1] + [page 2] + ...
     Every part is turned into a fraction of the total scroll distance.
     Each page fades in during the LAST part of the previous section, so they overlap. */
  function readLayout() {
    const vh = window.innerHeight;
    const totalMax = track.offsetHeight - vh;
    const oldTrackPx = cssNumber('--old-track', NaN) / 100 * vh;
    const oldMax = oldTrackPx - vh;

    if (!isFinite(oldTrackPx) || oldMax <= 0 || totalMax <= 0) {
      oldFrac = 1;
      layoutData = { old: 1, founders: { start: 1, exit: 1, end: 1 }, pages: [] };
      return;
    }

    const f = px => Anim.clamp(px / totalMax);
    const foundersPx = cssNumber('--founders-track', 0) / 100 * vh;
    const pagePx = cssNumber('--page-track', 0) / 100 * vh;
    const blendPx = cssNumber('--page-blend', 0) / 100 * vh;
    const count = Math.max(0, Math.round(cssNumber('--pages-count', 0)));

    const b0 = oldMax;              // original scenes finish here
    const b1 = b0 + foundersPx;     // founders finish here
    oldFrac = f(b0);

    const pages = [];
    for (let i = 0; i < count; i++) {
      const s = b1 + i * pagePx;
      const e = s + pagePx;
      const last = i === count - 1;
      pages.push({
        enter: f(s - blendPx),            // starts arriving from the back
        start: f(s),                      // fully arrived
        exit: f(last ? e : e - blendPx),  // starts rushing toward the camera
        end: f(e),
        last
      });
    }

    layoutData = {
      old: oldFrac,
      founders: {
        start: f(b0),
        exit: count > 0 ? f(b1 - blendPx) : f(b1),
        end: f(b1)
      },
      pages
    };
  }

  function readAll() {
    readLayout();
    readTarget();
  }

  // Called every frame: moves "current" smoothly towards "target" with natural inertia
  function update() {
    current += (target - current) * 0.22;
    if (Math.abs(target - current) < 0.0001) current = target;
    return current;
  }

  function oldFraction() { return oldFrac; }
  function layout() { return layoutData; }

  // Call after the page height changed (pages.js does this once it counts the pages)
  function refresh(snap) {
    readAll();
    if (snap) current = target;
  }

  window.addEventListener('scroll', readTarget, { passive: true });
  window.addEventListener('resize', readAll);
  readAll();
  current = target;

  return { update, oldFraction, layout, refresh };
})();