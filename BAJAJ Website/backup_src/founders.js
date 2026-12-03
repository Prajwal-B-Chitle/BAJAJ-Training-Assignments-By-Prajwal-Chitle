/* ============================================================
   BAJAJ FINANCE – CINEMATIC EXPERIENCE
   Founders Section: forward warp + the five pillars of Bajaj
   ------------------------------------------------------------
   Everything here is driven by scroll (like the other scenes):
   Scenes.render() calls Founders.render(g, oldFrac) every frame.
     g       = progress over the whole page (0..1)
     oldFrac = where the ORIGINAL experience ends inside g
   The founders section runs from oldFrac to 1, which we turn into
   its own local progress 0..1 (called "local" below).

   local 0.02 - 0.20  Camera flies forward out of "Engineering the Future":
                      the final scene rushes toward you and fades while
                      speed lines streak past (warp).
   local 0.10 - 0.19  Frame 1 (Jamnalal) comes in from the front.
   then, for each next pillar, one crossfade window:
                      old photo moves back, zooms out and fades;
                      new photo arrives from the front on the other side.
   ============================================================ */

const Founders = (() => {

  const REDUCED = !!(window.matchMedia &&
                     window.matchMedia('(prefers-reduced-motion: reduce)').matches);
  const TAU = Math.PI * 2;

  /* ----- Timeline (local progress 0..1) ----- */
  const T = {
    warpRise:   [0.02, 0.10],   // speed lines build up
    warpFall:   [0.12, 0.20],   // speed lines die away
    finalMove:  [0.02, 0.13],   // final scene rushes toward the camera
    finalFade:  [0.05, 0.12],   // ...and fades out
    bg:         [0.06, 0.16],   // deep blue background fades in
    rail:       [0.14, 0.22],   // progress rail appears
    first:      [0.10, 0.19],   // frame 1 arrives
    firstBoundary: 0.19,        // frame 2 crossfade is centred 0.16 after this
    step:       0.16,
    halfWindow: 0.035           // each crossfade window = 0.07 wide
  };

  // The window in which frame i arrives (it is also the window in which
  // frame i-1 leaves).
  function enterWindow(i) {
    if (i === 0) return T.first;
    const b = T.firstBoundary + i * T.step;
    return [b - T.halfWindow, b + T.halfWindow];
  }

  function win(v, w) {
    return Anim.range(v, w[0], w[1]);
  }

  /* ----- State ----- */
  let scene = null, bg = null, canvas = null, ctx = null, rail = null;
  let finalScene = null, orbA = null, orbB = null;
  let frames = [];
  let railNodes = [];
  let streaks = [];
  let W = 0, H = 0;
  let wasActive = false;
  let lastIntensity = 0, lastTravel = 0;
  let activeIdx = -1;

  /* ----- Setup ----- */
  function init() {
    scene = document.getElementById('scene-founders');
    if (!scene) return;

    bg         = document.getElementById('foundersBg');
    canvas     = document.getElementById('foundersCanvas');
    rail       = document.getElementById('founderRail');
    orbA       = document.getElementById('foundersOrbA');
    orbB       = document.getElementById('foundersOrbB');
    finalScene = document.getElementById('scene-final');

    frames = Array.from(scene.querySelectorAll('.founder-frame')).map(el => ({
      el,
      photo: el.querySelector('.founder-photo'),
      info: el.querySelector('.founder-info'),
      reveals: Array.from(el.querySelectorAll('.reveal')),
      hidden: null
    }));

    railNodes = rail ? Array.from(rail.querySelectorAll('.rail-node')) : [];

    makeStreaks(180);

    if (canvas) {
      ctx = canvas.getContext('2d');
      resize();
      window.addEventListener('resize', resize);
    }
  }

  /* ----- Warp speed lines ----- */
  function rand(seed) {
    const x = Math.sin(seed * 127.1 + 311.7) * 43758.5453;
    return x - Math.floor(x);
  }

  function makeStreaks(n) {
    streaks = [];
    for (let i = 0; i < n; i++) {
      const a = rand(i + 1) * TAU;
      streaks.push({
        cos: Math.cos(a),
        sin: Math.sin(a),
        o: rand(i * 3 + 7),                 // starting phase along the ray
        s: 0.6 + rand(i * 5 + 11) * 0.9,    // speed factor
        w: rand(i * 7 + 13),                // length factor
        c: i % 3                            // colour group
      });
    }
  }

  function resize() {
    if (!canvas || !ctx) return;
    const dpr = Math.min(window.devicePixelRatio || 1, 2);
    W = window.innerWidth;
    H = window.innerHeight;
    canvas.width  = Math.round(W * dpr);
    canvas.height = Math.round(H * dpr);
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    drawWarp(lastIntensity, lastTravel);
  }

  // intensity 0..1 = how strong the streaks are, travel = how far they have flown.
  // Both come from scroll position, so scrolling back plays it in reverse.
  function drawWarp(intensity, travel) {
    if (!ctx) return;
    ctx.clearRect(0, 0, W, H);
    if (intensity < 0.01 || REDUCED) return;

    const cx = W / 2;
    const cy = H / 2;
    const maxR = Math.hypot(cx, cy) * 1.08;

    // soft glow at the vanishing point
    const glow = ctx.createRadialGradient(cx, cy, 0, cx, cy, maxR * 0.55);
    glow.addColorStop(0, `rgba(120, 200, 255, ${(0.28 * intensity).toFixed(3)})`);
    glow.addColorStop(1, 'rgba(0, 87, 168, 0)');
    ctx.fillStyle = glow;
    ctx.fillRect(0, 0, W, H);

    const colours = ['255, 255, 255', '0, 180, 216', '124, 196, 255'];
    ctx.lineCap = 'round';

    for (let i = 0; i < streaks.length; i++) {
      const s = streaks[i];
      const phase = (((s.o + travel * s.s) % 1) + 1) % 1;   // 0 = centre, 1 = edge
      const e = Math.pow(phase, 1.7);                       // accelerates outward
      const r0 = 10 + maxR * e;
      const len = intensity * (24 + 340 * e * (0.5 + 0.5 * s.w));
      const r1 = r0 + len;
      const alpha = Math.min(1, intensity * (0.12 + 0.95 * e));

      ctx.strokeStyle = `rgba(${colours[s.c]}, ${alpha.toFixed(3)})`;
      ctx.lineWidth = 0.6 + 2.4 * e;
      ctx.beginPath();
      ctx.moveTo(cx + s.cos * r0, cy + s.sin * r0);
      ctx.lineTo(cx + s.cos * r1, cy + s.sin * r1);
      ctx.stroke();
    }
  }

  /* ----- Frames ----- */
  function hideFrame(f) {
    if (f.hidden === true) return;
    f.photo.style.visibility = 'hidden';
    f.info.style.visibility = 'hidden';
    f.hidden = true;
  }

  // Put everything back when the user scrolls above the founders section
  function reset() {
    if (finalScene) {
      finalScene.style.transform = '';
      finalScene.style.filter = '';
      finalScene.style.visibility = '';
    }
    lastIntensity = 0;
    lastTravel = 0;
    drawWarp(0, 0);
    if (bg) bg.style.opacity = 0;
    if (rail) rail.style.opacity = 0;
    frames.forEach(hideFrame);
    activeIdx = -1;
  }

  /* ----- Main update ----- */
  function render(g, oldFrac) {
    if (!scene) return;

    const local = Anim.range(g, oldFrac, 1);
    const active = local > 0;

    scene.classList.toggle('is-active', active);

    if (!active) {
      if (wasActive) reset();
      wasActive = false;
      return;
    }
    wasActive = true;

    /* 1. The final scene rushes toward the camera and fades away */
    const fMove = Anim.easeIn(win(local, T.finalMove));
    const fFade = Anim.easeInOut(win(local, T.finalFade));
    if (finalScene) {
      const op = 1 - fFade;
      finalScene.style.transform  = fMove > 0 ? `scale(${Anim.lerp(1, 3.2, fMove).toFixed(4)})` : '';
      finalScene.style.filter     = fMove > 0.02 ? `blur(${(fMove * 10).toFixed(1)}px)` : '';
      finalScene.style.opacity    = op.toFixed(3);
      finalScene.style.visibility = op <= 0.001 ? 'hidden' : '';
    }

    /* 2. Speed lines */
    const rise = Anim.easeIn(win(local, T.warpRise));
    const fall = 1 - Anim.easeOut(win(local, T.warpFall));
    const intensity = Math.min(rise, fall);
    const travel = local * 18;
    lastIntensity = intensity;
    lastTravel = travel;
    drawWarp(intensity, travel);

    /* 3. Deep blue world fades in behind everything, with slow parallax */
    if (bg) bg.style.opacity = Anim.easeOut(win(local, T.bg)).toFixed(3);
    if (orbA) orbA.style.transform = `translate3d(${(-local * 10).toFixed(2)}vw, ${(local * 6).toFixed(2)}vh, 0)`;
    if (orbB) orbB.style.transform = `translate3d(${(local * 10).toFixed(2)}vw, ${(-local * 6).toFixed(2)}vh, 0)`;

    /* 4. The five founder frames */
    frames.forEach((f, i) => {
      const inWin  = enterWindow(i);
      const outWin = i < frames.length - 1 ? enterWindow(i + 1) : null;

      const start = inWin[0] - 0.01;
      const end   = outWin ? outWin[1] + 0.01 : 2;
      if (local < start || local > end) {
        hideFrame(f);
        return;
      }
      f.hidden = false;

      const inW  = win(local, inWin);                       // 0..1 while arriving
      const outW = outWin ? win(local, outWin) : 0;         // 0..1 while leaving

      // Photo: arrives from the front, leaves by moving back and fading
      const photoIn  = Anim.easeOut(Anim.range(inW, 0.30, 1.00));
      const photoOut = Anim.easeInOut(Anim.range(outW, 0.00, 0.65));
      // Story text: leaves first, arrives last, so the two never pile up
      const infoLin  = Anim.range(inW, 0.55, 1.00);
      const infoOut  = Anim.easeIn(Anim.range(outW, 0.00, 0.40));

      const photoOp = photoIn * (1 - photoOut);
      const tz   = Anim.lerp(280, 0, photoIn) + Anim.lerp(0, -560, photoOut);
      const blur = Anim.lerp(7, 0, photoIn) + Anim.lerp(0, 5, photoOut);

      f.photo.style.opacity    = photoOp.toFixed(3);
      f.photo.style.transform  = `translateZ(${tz.toFixed(1)}px)`;
      f.photo.style.filter     = blur > 0.3 ? `blur(${blur.toFixed(1)}px)` : 'none';
      f.photo.style.visibility = photoOp > 0.001 ? '' : 'hidden';

      const showInfo = infoLin > 0.001 && infoOut < 0.999;
      f.info.style.visibility = showInfo ? '' : 'hidden';
      f.info.style.opacity    = (1 - infoOut).toFixed(3);
      f.info.style.transform  = `translateZ(${Anim.lerp(0, -320, infoOut).toFixed(1)}px)`;

      // Story lines appear one after another
      const n = f.reveals.length;
      f.reveals.forEach((r, k) => {
        const s0 = n > 1 ? k * (0.45 / (n - 1)) : 0;
        const rv = Anim.easeOut(Anim.range(infoLin, s0, s0 + 0.55));
        r.style.opacity   = rv.toFixed(3);
        r.style.transform = `translateY(${((1 - rv) * 22).toFixed(1)}px)`;
      });
    });

    /* 5. Progress rail */
    if (rail) {
      const railOp = Anim.easeOut(win(local, T.rail));
      rail.style.opacity   = railOp.toFixed(3);
      rail.style.transform = `translateY(${((1 - railOp) * 16).toFixed(1)}px)`;

      let act = 0;
      frames.forEach((f, i) => {
        const w = enterWindow(i);
        if (local >= (w[0] + w[1]) / 2) act = i;
      });
      if (act !== activeIdx) {
        activeIdx = act;
        railNodes.forEach((node, i) => node.classList.toggle('is-active', i === act));
      }
    }
  }

  return { init, render };
})();