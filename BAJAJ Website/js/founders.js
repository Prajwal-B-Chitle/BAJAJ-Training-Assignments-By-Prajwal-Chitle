const Founders = (() => {
  'use strict';

  const TAU = Math.PI * 2;
  const NUM_FOUNDERS = 5;
  const STEP_DEG = 360 / NUM_FOUNDERS;   // 72 degrees between cards

  /* Wheel feel: each card glides to the top, then rests */
  const GLIDE_MS = 1300;      // how long one glide takes
  const DWELL_MS = 2300;      // how long a card rests at the top
  const RESUME_MS = 1000;     // pause before gliding again after a hover
  const FOCUS_DEG = 14;       // a card is "highlighted" when this close to the top

  /* ----- Founder Heritage Data for Hover Projection & Showcase ----- */
  const FOUNDERS_DATA = [
    {
      badge: '01',
      tag: 'Generation 1 \u00B7 Founder',
      nameFirst: 'Jamnalal',
      nameLast: 'Bajaj',
      years: '1889 \u2013 1942',
      role: 'Founder, Bajaj Group',
      bio: 'A devoted follower of Mahatma Gandhi, he donated 20 acres of land to help make Wardha a centre of the freedom movement. He believed wealth should serve the nation, not personal enrichment.',
      img: 'assets/people/jamnalal-bajaj.webp'
    },
    {
      badge: '02',
      tag: 'Generation 2 \u00B7 Industrialist',
      nameFirst: 'Kamalnayan',
      nameLast: 'Bajaj',
      years: '1915 \u2013 1972',
      role: 'Industrialist & Parliamentarian',
      bio: 'The elder son of Jamnalal Bajaj, he led the group\u2019s diversification into new industries while serving three terms in Parliament.',
      img: 'assets/people/kamalnayan-bajaj.webp'
    },
    {
      badge: '03',
      tag: 'Generation 2 \u00B7 Freedom Fighter',
      nameFirst: 'Ramkrishna',
      nameLast: 'Bajaj',
      years: '1923 \u2013 1994',
      role: 'Chairman & Freedom Fighter',
      bio: 'A freedom fighter and a close associate of Mahatma Gandhi, he led industry bodies such as FICCI and the Indian Merchants\u2019 Chamber. The Ramkrishna Bajaj National Quality Award carries his name.',
      img: 'assets/people/ramkrishna-bajaj.png'
    },
    {
      badge: '04',
      tag: 'Generation 3 \u00B7 Auto Legend',
      nameFirst: 'Rahul',
      nameLast: 'Bajaj',
      years: '1938 \u2013 2022',
      role: 'Auto Legend & Former Chairman',
      bio: 'Under his leadership, Bajaj Auto\u2019s turnover grew from \u20B97.5 crore to \u20B912,000 crore, with the iconic Chetak scooter as its main growth driver. He also served twice as President of the CII.',
      img: 'assets/people/rahul-bajaj.png'
    },
    {
      badge: '05',
      tag: 'Generation 4 \u00B7 Modern Architect',
      nameFirst: 'Sanjiv',
      nameLast: 'Bajaj',
      years: 'Born 1969',
      role: 'Chairman & MD, Bajaj Finserv',
      bio: 'Chairman and Managing Director of Bajaj Finserv and Chairman of Bajaj Finance, he has built the group into a diversified financial-services powerhouse with a consumer-first, digital approach.',
      img: 'assets/people/sanjiv-bajaj.png'
    }
  ];

  /* ----- Timeline (local progress 0..1 across the founders section) ----- */
  const T = {
    warpRise:   [0.02, 0.10],   // speed lines build up (the portal)
    warpFall:   [0.12, 0.20],   // speed lines die away
    finalMove:  [0.02, 0.13],   // final scene rushes toward camera
    finalFade:  [0.05, 0.12],   // ...and fades out
    bg:         [0.06, 0.18],   // clean light background fades in
    wheelIn:    [0.12, 0.22]    // wheel materializes cleanly
  };

  function win(v, w) {
    return Anim.range(v, w[0], w[1]);
  }

  function glideEase(u) {
    // cubic in-out: soft start, soft landing
    return u < 0.5 ? 4 * u * u * u : 1 - Math.pow(-2 * u + 2, 3) / 2;
  }

  function mod(n, m) {
    return ((n % m) + m) % m;
  }

  /* ----- DOM References & State ----- */
  let scene = null, bg = null, canvas = null, ctx = null;
  let blurBackdrop = null;
  let finalScene = null;
  let wheelContainer = null, wheelStage = null, wheelDisk = null;
  let founderNav = null, backToWheelBtn = null;
  let frames = [];
  let wheelItems = [];
  let quickPills = [];
  let streaks = [];
  let itemPos = [];
  let W = 0, H = 0;

  /* Projection Elements (Left Image, Right Info) */
  let projLayer = null, projImg = null, projBadge = null, projGhost = null;
  let projTag = null, projName = null, projYears = null, projRole = null, projBio = null;

  /* Wheel state */
  let rot = 0;                 // wheel rotation in degrees (continuous)
  let lastRot = null;
  let gliding = false;
  let glideFrom = 0, glideTo = 0, glideStart = 0;
  let nextGlideAt = 0;
  let autoOn = false;
  let wheelRaf = 0;
  let wheelLive = false;       // true while the wheel is visible on screen
  let focusIndex = -2;
  let shownIndex = -1;
  let hoverIndex = -1;
  let isHoverPaused = false;
  let activeFounder = -1;      // -1 = wheel view, 0..4 = founder view
  let lastIntensity = 0, lastTravel = 0;

  /* ----- Initialize Module ----- */
  function init() {
    scene = document.getElementById('scene-founders');
    if (!scene) return;

    bg             = document.getElementById('foundersBg');
    canvas         = document.getElementById('foundersCanvas');
    blurBackdrop   = document.getElementById('foundersBlurBackdrop');
    wheelContainer = document.getElementById('wheelContainer');
    wheelStage     = document.getElementById('wheelStage');
    wheelDisk      = document.getElementById('wheelDisk');
    founderNav     = document.getElementById('founderPageNav');
    backToWheelBtn = document.getElementById('backToWheelBtn');
    finalScene     = document.getElementById('scene-final');

    projLayer = document.getElementById('founderProjectionLayer');
    projImg   = document.getElementById('projImg');
    projBadge = document.getElementById('projBadge');
    projGhost = document.getElementById('projGhost');
    projTag   = document.getElementById('projTag');
    projName  = document.getElementById('projName');
    projYears = document.getElementById('projYears');
    projRole  = document.getElementById('projRole');
    projBio   = document.getElementById('projBio');

    frames = Array.from(scene.querySelectorAll('.founder-frame')).map((el, idx) => ({
      el,
      idx,
      photo: el.querySelector('.founder-photo'),
      info: el.querySelector('.founder-info')
    }));

    wheelItems = Array.from(document.querySelectorAll('.wheel-item'));
    quickPills = Array.from(document.querySelectorAll('.founder-pill-btn'));

    makeStreaks(180);

    if (canvas) {
      ctx = canvas.getContext('2d');
      resize();
      window.addEventListener('resize', resize);
    }

    setupWheelGeometry();
    setupNavigation();
  }

  /* ----- Spotlight Projection Controls (Image Left, Info Right) ----- */
  function showHoverProjection(index) {
    if (activeFounder !== -1) return;
    const data = FOUNDERS_DATA[index];
    if (!data || !projLayer) return;

    if (projImg) projImg.src = data.img;
    if (projBadge) projBadge.textContent = data.badge;
    if (projGhost) projGhost.textContent = data.badge;
    if (projTag) projTag.textContent = data.tag;
    if (projName) {
      projName.innerHTML = `${data.nameFirst} <span class="proj-name-accent">${data.nameLast}</span>`;
    }
    if (projYears) projYears.textContent = data.years;
    if (projRole) projRole.textContent = data.role;
    if (projBio) projBio.textContent = data.bio;

    projLayer.classList.add('is-projecting');
    if (blurBackdrop) blurBackdrop.classList.add('is-active');
  }

  function hideHoverProjection() {
    shownIndex = -1;
    if (projLayer) {
      projLayer.classList.remove('is-projecting');
    }
    if (blurBackdrop && activeFounder === -1) {
      blurBackdrop.classList.remove('is-active');
    }
  }

  /* Keep the projection panel in step with the card nearest the top */
  function nearestIndex() {
    return mod(Math.round(rot / STEP_DEG), NUM_FOUNDERS);
  }

  function syncProjection(force) {
    if (activeFounder !== -1 || hoverIndex !== -1) return;
    const nearest = nearestIndex();
    if (force || nearest !== shownIndex) {
      shownIndex = nearest;
      showHoverProjection(nearest);
    }
  }

  function setFocus(idx) {
    if (idx === focusIndex) return;
    focusIndex = idx;
    wheelItems.forEach((item, i) => item.classList.toggle('is-top-focus', i === idx));
  }

  /* ----- Wheel: smooth, frame-by-frame rotation ----- */
  function setupWheelGeometry() {
    if (!wheelDisk) return;

    const radius = 200;
    itemPos = wheelItems.map((item, i) => {
      const angle = (i * STEP_DEG) * (Math.PI / 180);
      return {
        x: Math.round(Math.sin(angle) * radius),
        y: Math.round(-Math.cos(angle) * radius)
      };
    });

    wheelItems.forEach((item, i) => {
      // Hover on card: hold the wheel & spotlight this card
      item.addEventListener('mouseenter', () => {
        isHoverPaused = true;
        hoverIndex = i;
        stopAutoRotation();
        showHoverProjection(i);
        setFocus(i);
      });

      item.addEventListener('mouseleave', () => {
        isHoverPaused = false;
        hoverIndex = -1;
        applyWheel(true);
        syncProjection(true);
        startAutoRotation();
      });

      // Click card: open the full founder showcase page
      item.addEventListener('click', (e) => {
        e.stopPropagation();
        stopAutoRotation();
        hideHoverProjection();
        openFounder(i);
      });
    });

    if (wheelStage) {
      wheelStage.addEventListener('mouseenter', () => {
        isHoverPaused = true;
        stopAutoRotation();
      });
      wheelStage.addEventListener('mouseleave', () => {
        isHoverPaused = false;
        hoverIndex = -1;
        startAutoRotation();
      });
    }

    snapTo(0);
  }

  /* Write the current rotation to the DOM */
  function applyWheel(force) {
    if (!wheelDisk) return;
    if (!force && rot === lastRot) return;
    lastRot = rot;

    wheelDisk.style.transform = `rotateZ(${(-rot).toFixed(3)}deg)`;
    const counter = `rotateZ(${rot.toFixed(3)}deg)`;   // keeps portraits upright
    for (let i = 0; i < wheelItems.length; i++) {
      const p = itemPos[i];
      wheelItems[i].style.transform = `translate3d(${p.x}px, ${p.y}px, 0px) ${counter}`;
    }

    if (hoverIndex === -1) {
      const nearestStep = Math.round(rot / STEP_DEG);
      const off = Math.abs(rot - nearestStep * STEP_DEG);
      setFocus(off <= FOCUS_DEG ? mod(nearestStep, NUM_FOUNDERS) : -1);
      if (wheelLive) syncProjection(false);
    }
  }

  /* Jump (no animation) so card number `step` is at the top */
  function snapTo(step) {
    rot = step * STEP_DEG;
    gliding = false;
    applyWheel(true);
  }

  function wheelTick(now) {
    wheelRaf = 0;

    if (gliding) {
      const u = Anim.clamp((now - glideStart) / GLIDE_MS);
      rot = glideFrom + (glideTo - glideFrom) * glideEase(u);
      if (u >= 1) {
        rot = glideTo;
        gliding = false;
        nextGlideAt = now + DWELL_MS;
      }
    } else if (autoOn && now >= nextGlideAt) {
      glideFrom = rot;
      glideTo = Math.round(rot / STEP_DEG) * STEP_DEG + STEP_DEG;
      glideStart = now;
      gliding = true;
    }

    applyWheel(false);

    // keep running while moving or waiting for the next glide
    if (gliding || autoOn) wheelRaf = requestAnimationFrame(wheelTick);
  }

  function kickWheel() {
    if (!wheelRaf) wheelRaf = requestAnimationFrame(wheelTick);
  }

  function startAutoRotation() {
    if (autoOn || activeFounder !== -1 || isHoverPaused) return;
    autoOn = true;
    nextGlideAt = performance.now() + RESUME_MS;
    kickWheel();
  }

  function stopAutoRotation() {
    // a glide that already started still finishes smoothly
    autoOn = false;
  }

  /* ----- Founder Showcase Navigation ----- */
  function openFounder(index) {
    if (index < 0 || index >= frames.length) return;
    const prevIndex = activeFounder;
    activeFounder = index;

    stopAutoRotation();
    hideHoverProjection();

    if (wheelContainer) {
      wheelContainer.classList.remove('wheel-active');
      wheelContainer.classList.add('wheel-fade-out');
    }

    frames.forEach((f, i) => {
      if (i === index) {
        f.el.style.display = 'flex';
        f.el.classList.remove('is-departing');
        requestAnimationFrame(() => {
          f.el.classList.add('is-active-page');
        });
      } else if (i === prevIndex) {
        f.el.classList.remove('is-active-page');
        f.el.classList.add('is-departing');
        setTimeout(() => {
          if (activeFounder !== i) {
            f.el.classList.remove('is-departing');
            f.el.style.display = 'none';
          }
        }, 350);
      } else {
        f.el.classList.remove('is-active-page', 'is-arriving', 'is-departing');
        f.el.style.display = 'none';
      }
    });

    if (founderNav) {
      founderNav.classList.add('nav-visible');
    }

    quickPills.forEach((p, i) => {
      p.classList.toggle('is-current', i === index);
    });
  }

  function returnToWheel() {
    if (activeFounder === -1) return;

    const currentFrame = frames[activeFounder];
    if (currentFrame) {
      currentFrame.el.classList.remove('is-active-page');
      currentFrame.el.classList.add('is-departing');

      setTimeout(() => {
        currentFrame.el.classList.remove('is-departing');
        currentFrame.el.style.display = 'none';
      }, 350);
    }

    activeFounder = -1;

    if (founderNav) {
      founderNav.classList.remove('nav-visible');
    }

    if (wheelContainer) {
      wheelContainer.classList.remove('wheel-fade-out');
      wheelContainer.classList.add('wheel-active');
    }

    quickPills.forEach(p => p.classList.remove('is-current'));

    isHoverPaused = false;
    hoverIndex = -1;
    applyWheel(true);
    syncProjection(true);
    startAutoRotation();
  }

  /* Close a founder page instantly (used when scrolling on to the next page) */
  function closeFounderInstant() {
    frames.forEach(f => {
      f.el.classList.remove('is-active-page', 'is-arriving', 'is-departing');
      f.el.style.display = 'none';
    });
    activeFounder = -1;
    if (founderNav) founderNav.classList.remove('nav-visible');
    quickPills.forEach(p => p.classList.remove('is-current'));
    if (wheelContainer) wheelContainer.classList.remove('wheel-fade-out');
    if (blurBackdrop) blurBackdrop.classList.remove('is-active');
  }

  function deactivate() {
    stopAutoRotation();
    wheelLive = false;
    hideHoverProjection();
    if (wheelContainer) wheelContainer.classList.remove('wheel-active', 'wheel-fade-out');
    if (founderNav) founderNav.classList.remove('nav-visible');
    quickPills.forEach(p => p.classList.remove('is-current'));
    frames.forEach(f => {
      f.el.classList.remove('is-active-page', 'is-arriving', 'is-departing');
      f.el.style.display = 'none';
    });
    activeFounder = -1;
    scene.classList.remove('is-leaving');
  }

  function setupNavigation() {
    if (backToWheelBtn) {
      backToWheelBtn.addEventListener('click', (e) => {
        e.preventDefault();
        e.stopPropagation();
        returnToWheel();
      });
    }

    quickPills.forEach((pill) => {
      pill.addEventListener('click', (e) => {
        e.preventDefault();
        e.stopPropagation();
        const targetIdx = parseInt(pill.getAttribute('data-target'), 10);
        if (targetIdx === activeFounder) return;
        openFounder(targetIdx);
      });
    });
  }

  /* ----- Original Warp Speed Lines Portal Canvas ----- */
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
        o: rand(i * 3 + 7),
        s: 0.6 + rand(i * 5 + 11) * 0.9,
        w: rand(i * 7 + 13),
        c: i % 3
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

  function drawWarp(intensity, travel) {
    if (!ctx) return;
    ctx.clearRect(0, 0, W, H);
    if (intensity < 0.01) return;

    const cx = W / 2;
    const cy = H / 2;
    const maxR = Math.hypot(cx, cy) * 1.08;

    const glow = ctx.createRadialGradient(cx, cy, 0, cx, cy, maxR * 0.55);
    glow.addColorStop(0, `rgba(0, 87, 168, ${(0.32 * intensity).toFixed(3)})`);
    glow.addColorStop(1, 'rgba(0, 87, 168, 0)');
    ctx.fillStyle = glow;
    ctx.fillRect(0, 0, W, H);

    const colours = ['0, 87, 168', '0, 180, 216', '124, 196, 255'];
    ctx.lineCap = 'round';

    for (let i = 0; i < streaks.length; i++) {
      const s = streaks[i];
      const phase = (((s.o + travel * s.s) % 1) + 1) % 1;
      const e = Math.pow(phase, 1.7);
      const r0 = 10 + maxR * e;
      const len = intensity * (24 + 340 * e * (0.5 + 0.5 * s.w));
      const r1 = r0 + len;
      const alpha = Math.min(1, intensity * (0.15 + 0.95 * e));

      ctx.strokeStyle = `rgba(${colours[s.c]}, ${alpha.toFixed(3)})`;
      ctx.lineWidth = 0.8 + 2.4 * e;
      ctx.beginPath();
      ctx.moveTo(cx + s.cos * r0, cy + s.sin * r0);
      ctx.lineTo(cx + s.cos * r1, cy + s.sin * r1);
      ctx.stroke();
    }
  }

  /* ----- Main Render (called from Scenes.render on every scroll change) ----- */
  function render(g, oldFrac) {
    if (!scene) return;

    const L = (typeof Scroll !== 'undefined' && Scroll.layout) ? Scroll.layout() : null;
    const seg = L ? L.founders : { start: oldFrac, exit: 1, end: 1 };

    const local = Anim.range(g, seg.start, seg.end);
    const exitP = seg.exit < seg.end ? Anim.range(g, seg.exit, seg.end) : 0;

    /* Before the founders section: reset everything (fixes the half-faded final scene) */
    if (local <= 0) {
      deactivate();
      scene.classList.remove('is-active');
      scene.style.transform = '';
      scene.style.opacity = '';
      if (finalScene) {
        finalScene.style.transform = '';
        finalScene.style.filter = '';
        finalScene.style.opacity = '';
        finalScene.style.visibility = '';
      }
      return;
    }

    /* 1. "Engineering the Future" zooms and blurs away */
    const fMove = Anim.easeIn(win(local, T.finalMove));
    const fFade = Anim.easeInOut(win(local, T.finalFade));
    if (finalScene) {
      const op = 1 - fFade;
      finalScene.style.transform  = fMove > 0 ? `scale(${Anim.lerp(1, 3.2, fMove).toFixed(4)})` : '';
      finalScene.style.filter     = fMove > 0.02 ? `blur(${(fMove * 10).toFixed(1)}px)` : '';
      finalScene.style.opacity    = op.toFixed(3);
      finalScene.style.visibility = op <= 0.001 ? 'hidden' : '';
    }

    /* 2. Exit: the whole founders scene rushes toward the camera while page 1 arrives from behind */
    if (exitP >= 1) {
      deactivate();
      scene.classList.remove('is-active');
      return;
    }

    scene.classList.add('is-active');
    scene.classList.toggle('is-leaving', exitP > 0.02);

    if (exitP > 0) {
      scene.style.transform = `scale(${(1 + 0.6 * Anim.easeIn(exitP)).toFixed(4)})`;
      scene.style.opacity = (1 - Anim.easeInOut(Anim.range(exitP, 0.2, 1))).toFixed(3);
    } else {
      scene.style.transform = '';
      scene.style.opacity = '';
    }

    if (exitP > 0.02 && activeFounder !== -1) closeFounderInstant();

    /* 3. Warp Speed Lines Portal */
    const rise = Anim.easeIn(win(local, T.warpRise));
    const fall = 1 - Anim.easeOut(win(local, T.warpFall));
    const intensity = Math.min(rise, fall);
    const travel = local * 18;
    lastIntensity = intensity;
    lastTravel = travel;
    drawWarp(intensity, travel);

    /* 4. Clean Light Background */
    if (bg) {
      bg.style.opacity = Anim.easeOut(win(local, T.bg)).toFixed(3);
    }

    /* 5. Wheel: appears, then glides on its own */
    const wheelProgress = Anim.easeOut(win(local, T.wheelIn));
    const wheelVisible = wheelProgress > 0.15 && exitP < 0.5;

    if (wheelVisible) {
      if (activeFounder === -1 && wheelContainer && !wheelContainer.classList.contains('wheel-active')) {
        wheelContainer.classList.add('wheel-active');
        wheelContainer.classList.remove('wheel-fade-out');
      }
      wheelLive = true;
      startAutoRotation();
      syncProjection(false);
    } else {
      stopAutoRotation();
      wheelLive = false;
      hideHoverProjection();
      if (activeFounder === -1 && wheelContainer) {
        wheelContainer.classList.remove('wheel-active');
      }
    }
  }

  return { init, render, openFounder, returnToWheel, stopAutoRotation };
})();