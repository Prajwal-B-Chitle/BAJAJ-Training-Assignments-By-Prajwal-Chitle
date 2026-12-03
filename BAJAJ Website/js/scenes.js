/* ============================================================
   BAJAJ FINANCE – CINEMATIC EXPERIENCE
   Scene Timeline & Animation Orchestrator (Clean & Premium)
   ============================================================ */

const Scenes = (() => {

  const list = [

    /* ------------------------------------------------------------
       SCENE 1: Official Bajaj Logo Reveal (Phase 2)
       0.00 - 0.30  Stroke draws itself
       0.15 - 0.42  White fill illuminates
       0.35 - 0.90  Logo pieces separate smoothly in 3D
       ------------------------------------------------------------ */
    {
      id: 'logo',
      start: 0.00,
      end: 0.35,
      showFrom: 0.00,
      showTo: 0.36,

      init() {
        this.wrap   = document.getElementById('logoWrap');
        this.top    = document.getElementById('pieceTop');
        this.bottom = document.getElementById('pieceBottom');
        this.hint   = document.getElementById('scrollHint');
        this.paths  = this.el.querySelectorAll('.logo-path');
      },

      update(local, p) {
        const draw  = Anim.easeOut  (Anim.range(local, 0.00, 0.30));
        const fill  = Anim.easeOut  (Anim.range(local, 0.15, 0.42));
        const push  = Anim.easeOut  (Anim.range(local, 0.00, 0.45));
        const split = Anim.easeInOut(Anim.range(local, 0.35, 0.90));
        const fade  = Anim.range(local, 0.78, 0.98);

        // Path stroke drawing & fill
        this.paths.forEach(path => {
          path.style.strokeDashoffset = 1 - draw;
          path.style.fillOpacity = fill;
        });

        // 3D camera zoom & tilt
        const scale = Anim.lerp(0.85, 1.05, push) + split * 0.5;
        this.wrap.style.transform =
          `rotateY(${-split * 20}deg) rotateX(${split * 10}deg) scale(${scale})`;

        // Physical separation of the two Bajaj logo curves
        this.top.style.transform =
          `translate(${-split * 130}px, ${-split * 100}px) rotate(${-split * 10}deg)`;
        this.bottom.style.transform =
          `translate(${split * 120}px, ${split * 95}px) rotate(${split * 14}deg)`;

        // Scroll hint disappears upon initial interaction
        if (this.hint) {
          this.hint.style.opacity = 1 - Anim.range(p, 0.00, 0.04);
        }

        this.el.style.opacity = 1 - fade;
      }
    },

    /* ------------------------------------------------------------
       SCENE 2: Physical Screen Tearing (Phase 3)
       0.18 - 0.35  Jagged crack opens, two halves pull apart
       ------------------------------------------------------------ */
    {
      id: 'tear',
      start: 0.18,
      end: 0.35,
      showFrom: 0.00,
      showTo: 0.36,

      init() {
        this.a = document.getElementById('tearA');
        this.b = document.getElementById('tearB');
      },

      update(local) {
        const t = Anim.easeInOut(local);

        // Upper-left torn half flies top-left
        this.a.style.transform =
          `translate(${-t * 70}vw, ${-t * 85}vh) rotate(${-t * 12}deg)`;

        // Lower-right torn half flies bottom-right
        this.b.style.transform =
          `translate(${t * 70}vw, ${t * 85}vh) rotate(${t * 10}deg)`;

        // Realistic shadow along the jagged fracture
        const shadow = t > 0
          ? `drop-shadow(0 0 ${Math.round(t * 48)}px rgba(0, 20, 60, ${(t * 0.6).toFixed(2)}))`
          : 'none';
        this.a.style.filter = shadow;
        this.b.style.filter = shadow;
      }
    },

    /* ------------------------------------------------------------
       SCENE 3: Mobile EMI (Character Zoom-In & Screen Split Transition)
       0.28 - 0.38  Revealed behind tearing screen
       0.30 - 0.45  Characters enter and meet at center
       0.52 - 0.95  Characters zoom in towards camera, screen splits
       ------------------------------------------------------------ */
    {
      id: 'emi',
      start: 0.28,
      end: 0.64,
      showFrom: 0.25,
      showTo: 0.66,

      init() {
        this.header     = document.getElementById('emiHeader');
        this.stage      = document.getElementById('emiVisualStage');
        this.charLeft   = document.getElementById('charLeft');
        this.charRight  = document.getElementById('charRight');
        this.badgePhone = document.getElementById('badgePhone');
        this.badgeCard  = document.getElementById('badgeCard');
        this.pills      = document.getElementById('emiPills');
        this.splitLeft  = document.getElementById('emiSplitLeft');
        this.splitRight = document.getElementById('emiSplitRight');
      },

      update(local) {
        // Entrance & settling
        const reveal    = Anim.easeOut(Anim.range(local, 0.00, 0.18));
        const enter     = Anim.easeOut(Anim.range(local, 0.05, 0.38));
        const badgeIn   = Anim.easeOut(Anim.range(local, 0.22, 0.48));
        
        // Character Zoom-In & Screen Split Transition (no dead scroll plateau!)
        const zoomIn    = Anim.easeInOut(Anim.range(local, 0.52, 0.92));
        const splitProg = Anim.easeInOut(Anim.range(local, 0.55, 0.98));

        // Initial background entrance scale
        const initialScale = Anim.lerp(1.10, 1.0, reveal);
        this.el.style.transform = `scale(${initialScale})`;

        // Mascot 1 (Left) enters from left, Mascot 2 (Right) enters from right
        // On exit, as they enlarge forward, they also separate slightly to frame the camera
        if (this.charLeft && this.charRight) {
          const leftX  = Anim.lerp(-80, 0, enter) - Anim.lerp(0, 140, zoomIn);
          const rightX = Anim.lerp(80, 0, enter)  + Anim.lerp(0, 140, zoomIn);
          const tiltL  = Anim.lerp(-3, 0, enter)  - Anim.lerp(0, 6, zoomIn);
          const tiltR  = Anim.lerp(3, 0, enter)   + Anim.lerp(0, 6, zoomIn);

          this.charLeft.style.transform  = `translateX(${leftX}px) rotate(${tiltL}deg)`;
          this.charRight.style.transform = `translateX(${rightX}px) rotate(${tiltR}deg)`;
        }

        // CHARACTERS ZOOM IN (ENLARGE) INDEPENDENTLY (Background stays steady!)
        if (this.stage) {
          const charScale = Anim.lerp(1.0, 2.8, zoomIn);
          const charZ     = Anim.lerp(0, 550, zoomIn);
          const charOp    = Anim.lerp(1.0, 0.0, Anim.range(local, 0.72, 0.94));

          this.stage.style.transform = `scale(${charScale}) translateZ(${charZ}px)`;
          this.stage.style.opacity   = charOp.toFixed(3);
        }

        // PHYSICAL SCREEN SPLIT: The two background halves part left and right
        if (this.splitLeft && this.splitRight) {
          const splitDist = splitProg * 105;
          const tiltAngle = splitProg * 12;

          this.splitLeft.style.transform  = `translateX(${-splitDist}%) rotateY(${-tiltAngle}deg)`;
          this.splitRight.style.transform = `translateX(${splitDist}%) rotateY(${tiltAngle}deg)`;

          const shadowVal = splitProg > 0.01
            ? `drop-shadow(0 0 ${Math.round(splitProg * 40)}px rgba(0, 30, 80, ${(splitProg * 0.45).toFixed(2)}))`
            : 'none';
          this.splitLeft.style.filter  = shadowVal;
          this.splitRight.style.filter = shadowVal;
        }

        // Header & Badges & Pills fade out gracefully as zoom begins
        const fadeOut = 1 - Anim.range(local, 0.50, 0.68);

        if (this.header) {
          const headerY  = Anim.lerp(-30, 0, enter);
          this.header.style.transform = `translateY(${headerY}px)`;
          this.header.style.opacity   = (enter * fadeOut).toFixed(3);
        }

        if (this.badgePhone) {
          const scaleP = Anim.lerp(0.4, 1.0, badgeIn);
          const yP     = Anim.lerp(20, 0, badgeIn);
          this.badgePhone.style.transform = `scale(${scaleP}) translateY(${yP}px)`;
          this.badgePhone.style.opacity   = (badgeIn * fadeOut).toFixed(3);
        }

        if (this.badgeCard) {
          const scaleC = Anim.lerp(0.4, 1.0, badgeIn);
          const yC     = Anim.lerp(20, 0, badgeIn);
          this.badgeCard.style.transform = `scale(${scaleC}) translateY(${yC}px)`;
          this.badgeCard.style.opacity   = (badgeIn * fadeOut).toFixed(3);
        }

        if (this.pills) {
          const pillY  = Anim.lerp(30, 0, badgeIn);
          this.pills.style.transform = `translateY(${pillY}px)`;
          this.pills.style.opacity   = (badgeIn * fadeOut).toFixed(3);
        }
      }
    },

    /* ------------------------------------------------------------
       SCENE 4: 3D Holographic Kinetic Carousel (Phase 5)
       0.58 - 0.85  Spatial 3D Turntable emerging through split
       ------------------------------------------------------------ */
    {
      id: 'services',
      start: 0.58,
      end: 0.85,
      showFrom: 0.56,
      showTo: 0.86,

      init() {
        this.header    = document.getElementById('servicesHeader');
        this.ambient   = document.getElementById('holoAmbient');
        this.core      = document.getElementById('turntableCore');
        this.cards     = [
          document.getElementById('cardTwoWheeler'),
          document.getElementById('cardDurables'),
          document.getElementById('cardHome')
        ];
        this.dialNodes = [
          document.getElementById('dialNode0'),
          document.getElementById('dialNode1'),
          document.getElementById('dialNode2')
        ];
        this.dialLaser = document.getElementById('dialLaser');
        this.dial      = document.getElementById('holoNavDial');
      },

      update(local) {
        const enter  = Anim.easeOut(Anim.range(local, 0.00, 0.20));
        const orbitP = Anim.range(local, 0.02, 0.85);
        const exit   = Anim.easeInOut(Anim.range(local, 0.80, 1.00));

        // Emerging scale through the split opening
        const sceneScale = Anim.lerp(0.92, 1.0, enter);
        this.el.style.transform = `scale(${sceneScale})`;

        // Header entrance
        if (this.header) {
          const hY = Anim.lerp(-30, 0, enter);
          this.header.style.transform = `translateY(${hY}px)`;
          this.header.style.opacity = enter;
        }

        // Ambient environment scale & perspective
        if (this.ambient) {
          this.ambient.style.opacity = (enter * (1 - exit)).toFixed(3);
        }

        // Continuous 3D spatial rotation around Y axis: 0 -> -240 deg
        const angle = Anim.lerp(0, -240, orbitP);
        const pitch = Math.sin(orbitP * Math.PI) * 4;

        if (this.core) {
          const exitZ = exit * 350;
          this.core.style.transform = `rotateY(${angle}deg) rotateX(${pitch}deg) translateZ(${-exitZ}px)`;
        }

        // Calculate frontness & optical depth blur for each card
        const cardBaseAngles = [0, 120, 240];
        let activeIdx = 0;
        let maxFrontness = -1;

        this.cards.forEach((card, i) => {
          if (!card) return;
          const currentFacing = (angle + cardBaseAngles[i]) % 360;
          let diff = Math.abs((currentFacing % 360 + 360) % 360);
          if (diff > 180) diff = 360 - diff;

          const frontness = Anim.clamp(1 - (diff / 105));

          if (frontness > maxFrontness) {
            maxFrontness = frontness;
            activeIdx = i;
          }

          const cardOpacity = Anim.lerp(0.38, 1.0, frontness) * (1 - exit);
          const cardScale   = Anim.lerp(0.85, 1.04, frontness);
          const blurVal     = Anim.lerp(2.5, 0, frontness);

          card.style.opacity = cardOpacity.toFixed(3);
          card.style.filter  = blurVal > 0.4 ? `blur(${blurVal.toFixed(1)}px)` : 'none';
        });

        // Update Spatial Navigation Dial
        this.dialNodes.forEach((node, idx) => {
          if (node) {
            node.classList.toggle('is-active', idx === activeIdx);
          }
        });

        if (this.dialLaser) {
          const laserX = orbitP * 26;
          this.dialLaser.style.transform = `translateX(${laserX}px)`;
        }

        if (this.dial) {
          const dY = Anim.lerp(30, 0, enter);
          this.dial.style.transform = `translateY(${dY}px)`;
          this.dial.style.opacity = (enter * (1 - exit)).toFixed(3);
        }

        this.el.style.opacity = (enter * (1 - exit)).toFixed(3);
      }
    },

    /* ------------------------------------------------------------
       SCENE 5: Final Scene – Engineering the Future (Logo Zoom & Docking)
       0.00 - 0.55  Giant Full-Screen Bajaj Logo appears and zooms down
       0.50 - 0.70  Logo docks onto exact image spot with radiant flare
                    and merges smoothly into the background composition
       0.70 - 1.00  Typography & Action CTA lock into focus
       ------------------------------------------------------------ */
    {
      id: 'final',
      start: 0.80,
      end: 1.00,
      showFrom: 0.78,
      showTo: 1.01,

      init() {
        this.masterImg   = document.getElementById('finalMasterImg');
        this.lightBurst  = document.getElementById('finalLightBurst');
        this.dockingLogo = document.getElementById('finalDockingLogo');
        this.dockingFlare= document.getElementById('dockingFlare');
        this.content     = document.getElementById('finalContent');
        this.elements    = document.getElementById('finalElements');
        this.signature   = document.getElementById('creatorSignature');
      },

      update(local) {
        const logoIn    = Anim.easeOut(Anim.range(local, 0.00, 0.18));
        const dockProg  = Anim.easeInOut(Anim.range(local, 0.04, 0.52));
        const flareProg = Anim.range(local, 0.46, 0.64);
        const bgFade    = Anim.easeOut(Anim.range(local, 0.18, 0.58));
        const content   = Anim.easeOut(Anim.range(local, 0.56, 0.92));

        // Master Background Image: softly emerges, then sharpens as logo docks
        if (this.masterImg) {
          const bgScale = Anim.lerp(1.08, 1.0, dockProg);
          const bgOp    = Anim.lerp(0.35, 1.0, bgFade);
          this.masterImg.style.transform = `scale(${bgScale})`;
          this.masterImg.style.opacity   = bgOp.toFixed(3);
        }

        // BIG FULL-SCREEN BAJAJ LOGO -> DOCKS ONTO THE IMAGE
        if (this.dockingLogo) {
          // Starts massive at viewport center, flies into exact docked position on the image
          const scaleVal = Anim.lerp(3.6, 1.0, dockProg);
          const offsetY  = Anim.lerp(13.8, 0, dockProg); // 13.8vh places it dead center of viewport initially
          const mergeOp  = 1 - Anim.range(local, 0.56, 0.72); // seamlessly merges into the photo's emblem!
          const logoOp   = Anim.lerp(0, 1.0, logoIn) * mergeOp;

          this.dockingLogo.style.transform =
            `translate(-50%, -50%) translateY(${offsetY}vh) scale(${scaleVal})`;
          this.dockingLogo.style.opacity   = logoOp.toFixed(3);
          this.dockingLogo.style.filter    =
            `drop-shadow(0 0 ${Anim.lerp(38, 12, dockProg)}px rgba(0, 110, 216, 0.55))`;
        }

        // Radiant Lens Flare Flash at the exact moment of docking
        if (this.dockingFlare) {
          const flareOp = Math.sin(flareProg * Math.PI);
          this.dockingFlare.style.opacity = (flareOp * 0.95).toFixed(3);
          this.dockingFlare.style.transform =
            `translate(-50%, -50%) scale(${Anim.lerp(0.5, 2.0, flareProg)})`;
        }

        // Center blue radiant ambient light bloom
        if (this.lightBurst) {
          const bScale = Anim.lerp(0.6, 1.35, dockProg);
          const bOp    = Anim.lerp(0, 0.55, dockProg);
          this.lightBurst.style.transform = `scale(${bScale})`;
          this.lightBurst.style.opacity   = bOp.toFixed(3);
        }

        // Floating geometric ambient cubes
        if (this.elements) {
          this.elements.style.opacity = bgFade;
        }

        // Final Typography & Brand CTA
        if (this.content) {
          const cY  = Anim.lerp(30, 0, content);
          const cOp = content;
          this.content.style.transform = `translateY(${cY}px)`;
          this.content.style.opacity   = cOp;
        }

        // Creator Signature – slides up and fades in after content settles
        if (this.signature) {
          const sigProg = Anim.easeOut(Anim.range(local, 0.78, 1.00));
          const sigY    = Anim.lerp(16, 0, sigProg);
          this.signature.style.opacity   = sigProg.toFixed(3);
          this.signature.style.transform = `translateY(${sigY}px)`;
        }

        this.el.style.opacity = (logoIn > 0 ? 1 : 0);
      }
    }

  ];

  function init() {
    list.forEach(s => {
      s.el = document.getElementById('scene-' + s.id);
      if (s.init) s.init();
    });

    // Founders section (js/founders.js) – optional, runs after the original scenes
    if (typeof Founders !== 'undefined') Founders.init();
  }

  // Update scene states on each frame.
  // g = progress over the WHOLE page (0 to 1).
  // The original five scenes only see p = progress over their own part of the
  // page, so their timings stay exactly as they were before the founders section.
  function render(g) {
    const activeNames = [];

    const oldFrac = (typeof Scroll !== 'undefined' && Scroll.oldFraction) ? Scroll.oldFraction() : 1;
    const p = oldFrac > 0 ? Anim.clamp(g / oldFrac) : 0;

    list.forEach(s => {
      const active = p >= s.showFrom && p <= s.showTo;
      s.el.classList.toggle('is-active', active);

      if (active) {
        const local = Anim.range(p, s.start, s.end);
        if (s.update) s.update(local, p);
        activeNames.push(`${s.id} ${(local * 100).toFixed(0)}%`);
      }
    });

    // Founders section: moves forward from the final scene
    if (typeof Founders !== 'undefined') Founders.render(g, oldFrac);

    return activeNames.join(' | ');
  }

  return { init, render };
})();