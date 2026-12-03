/* ============================================================
   PAGES — scroll-driven light pages that arrive from behind.
   data-page="what"    → pillar focus behavior
   data-page="journey" → timeline fill + step light-up
   data-page="finale"  → pure black, thread pull, logo reveal
   ============================================================ */
const Pages = (() => {
  'use strict';

  let pages = [];
  const behaviors = {};

  /* ------------------------------------------------------------------ */
  /* PAGE 1 — What Bajaj Does: focus marches across the three pillars     */
  /* ------------------------------------------------------------------ */
  behaviors.what = {
    init(p) {
      p.pillars = Array.from(p.el.querySelectorAll('.pillar'));
      p.focus = -1;
    },
    update(p, c) {
      const n = p.pillars.length;
      if (!n) return;
      const idx = Math.min(n - 1, Math.floor(c.hold * n));
      if (idx !== p.focus) {
        p.focus = idx;
        p.pillars.forEach((el, k) => el.classList.toggle('is-focus', k === idx));
      }
    }
  };

  /* ------------------------------------------------------------------ */
  /* PAGE 2 — Journey: line fills, steps light up one by one             */
  /* ------------------------------------------------------------------ */
  behaviors.journey = {
    init(p) {
      p.fill  = p.el.querySelector('.j-fill');
      p.steps = Array.from(p.el.querySelectorAll('.j-step'));
      p.on    = [];
    },
    update(p, c) {
      const prog = Anim.easeInOut(Anim.range(c.hold, 0.05, 0.92));
      if (p.fill) p.fill.style.transform = `scaleX(${prog.toFixed(4)})`;
      const n = p.steps.length;
      p.steps.forEach((el, k) => {
        const on = n > 1 ? prog >= k / (n - 1) - 0.0001 : true;
        if (on !== p.on[k]) { p.on[k] = on; el.classList.toggle('is-on', on); }
      });
    }
  };

  /* ------------------------------------------------------------------ */
  /* PAGE 3 — Finale: pure black, thread dblclick → Bajaj logo           */
  /* ------------------------------------------------------------------ */
  behaviors.finale = {
    init(p) {
      p.threadWrap = document.getElementById('finaleThreadWrap');
      p.reveal     = document.getElementById('finaleReveal');
      p.pulled     = false;

      // If the HTML has no #finaleReveal, create it so the logo always has a home
      if (!p.reveal) {
        p.reveal = document.createElement('div');
        p.reveal.id = 'finaleReveal';
        (p.el.querySelector('.finale-stage') || p.el).appendChild(p.reveal);
      }
      p.reveal.classList.add('finale-reveal');
      console.log('[finale] ready - double-click to show / hide the Bajaj logo');

      // Bajaj logo (drawn as SVG) with the BAJAJ name below it.
      // Built here so no HTML edit is needed.
      if (p.reveal) {
        p.reveal.innerHTML = `<svg class="finale-mark" viewBox="0 0 1000 849" xmlns="http://www.w3.org/2000/svg" aria-label="Bajaj"><path class="f-path f-top" pathLength="1" style="--d:0s;--fd:1.3s;--sw:3" d="M547.2 10.2C543.3 10.4 534.1 11.1 527.5 11.4C520.9 11.7 514.3 11.7 507.8 12.2C501.2 12.7 494.6 13.5 488.0 14.3C481.4 15.0 474.9 16.0 468.3 16.8C461.7 17.6 455.1 18.1 448.5 19.0C442.0 19.9 435.4 21.2 428.8 22.4C422.2 23.7 415.6 25.1 409.1 26.6C402.5 28.0 395.9 29.5 389.3 31.0C382.7 32.5 376.2 33.9 369.6 35.6C363.0 37.3 356.4 39.2 349.8 41.3C343.3 43.5 334.9 44.5 330.1 48.7C325.3 52.9 319.2 62.3 320.9 66.4C322.5 70.5 333.5 72.4 340.0 73.5C346.4 74.5 353.1 73.6 359.7 72.9C366.3 72.2 372.9 70.6 379.4 69.4C386.0 68.1 392.6 66.6 399.2 65.4C405.8 64.2 412.3 63.2 418.9 62.3C425.5 61.4 432.1 60.6 438.7 59.9C445.2 59.2 451.8 58.5 458.4 58.1C465.0 57.7 471.6 57.6 478.1 57.5C484.7 57.4 491.3 57.4 497.9 57.5C504.5 57.5 511.0 57.2 517.6 57.6C524.2 58.0 530.8 58.9 537.4 60.0C543.9 61.1 550.5 62.3 557.1 64.4C563.7 66.5 570.5 68.5 576.8 72.7C583.2 77.0 590.9 83.7 595.0 89.9C599.1 96.1 600.6 103.1 601.4 109.6C602.3 116.2 601.5 122.8 600.3 129.4C599.2 136.0 597.2 142.5 594.6 149.1C591.9 155.7 588.4 162.3 584.4 168.9C580.5 175.4 575.8 182.0 570.8 188.6C565.8 195.2 560.1 201.8 554.3 208.3C548.5 214.9 542.2 225.2 535.9 227.9C529.6 230.5 522.8 226.7 516.2 224.3C509.6 221.9 503.1 217.0 496.5 213.6C489.9 210.2 483.3 207.0 476.7 203.7C470.2 200.4 463.6 197.0 457.0 193.8C450.4 190.5 443.8 187.2 437.3 184.1C430.7 180.9 424.1 177.9 417.5 175.0C410.9 172.0 404.4 169.2 397.8 166.4C391.2 163.5 384.6 160.7 378.0 157.8C371.5 155.0 364.9 152.2 358.3 149.4C351.7 146.7 345.1 143.9 338.6 141.3C332.0 138.8 325.4 136.4 318.8 134.2C312.2 131.9 305.7 129.4 299.1 127.5C292.5 125.7 285.9 123.2 279.3 123.1C272.8 122.9 264.8 123.1 259.6 126.7C254.4 130.2 248.6 138.2 248.4 144.4C248.1 150.6 253.3 158.3 258.2 164.0C263.2 169.7 271.4 174.4 277.9 178.7C284.5 182.9 291.1 186.1 297.7 189.7C304.2 193.3 310.8 196.7 317.4 200.1C324.0 203.6 330.6 206.7 337.1 210.4C343.7 214.0 350.3 218.3 356.9 222.2C363.5 226.1 370.0 229.8 376.6 233.7C383.2 237.7 389.8 241.7 396.4 245.8C402.9 249.8 409.5 253.9 416.1 258.0C422.7 262.1 429.3 266.1 435.8 270.5C442.4 274.9 453.3 279.3 455.6 284.6C457.8 289.8 453.8 297.0 449.5 302.3C445.2 307.5 436.3 311.7 429.7 316.2C423.2 320.7 416.6 325.1 410.0 329.3C403.4 333.4 396.8 337.1 390.3 341.0C383.7 344.8 377.1 348.5 370.5 352.2C363.9 355.8 357.4 359.3 350.8 362.9C344.2 366.5 337.6 370.2 331.0 373.8C324.5 377.4 317.9 380.9 311.3 384.5C304.7 388.1 298.1 391.7 291.6 395.5C285.0 399.4 278.2 402.6 271.8 407.4C265.4 412.3 256.9 418.4 253.3 424.5C249.8 430.7 248.3 438.8 250.7 444.3C253.1 449.7 261.5 455.2 267.6 457.4C273.7 459.5 280.7 458.2 287.3 457.3C293.9 456.4 300.5 454.0 307.1 451.9C313.6 449.8 320.2 447.2 326.8 444.8C333.4 442.3 340.0 439.9 346.5 437.3C353.1 434.8 359.7 432.3 366.3 429.6C372.9 427.0 379.4 424.3 386.0 421.4C392.6 418.6 399.2 415.6 405.8 412.7C412.3 409.7 418.9 406.8 425.5 403.7C432.1 400.7 438.7 397.6 445.2 394.3C451.8 391.1 458.4 387.7 465.0 384.3C471.6 380.9 478.1 377.5 484.7 374.0C491.3 370.5 497.9 366.9 504.5 363.2C511.0 359.5 517.6 355.7 524.2 351.9C530.8 348.0 537.4 344.0 543.9 339.9C550.5 335.9 557.1 331.7 563.7 327.4C570.3 323.1 576.8 318.7 583.4 314.1C590.0 309.6 596.6 305.0 603.2 300.2C609.7 295.3 616.3 290.3 622.9 285.1C629.5 280.0 636.1 274.8 642.6 269.2C649.2 263.7 655.9 257.8 662.4 251.7C668.9 245.6 675.5 239.2 681.6 232.8C687.7 226.3 693.5 219.6 699.0 213.0C704.5 206.5 709.8 199.9 714.5 193.3C719.3 186.7 723.6 180.1 727.5 173.6C731.4 167.0 735.0 160.4 738.1 153.8C741.2 147.2 744.1 140.7 746.1 134.1C748.1 127.5 749.4 120.9 750.1 114.3C750.7 107.8 750.8 101.2 749.8 94.6C748.7 88.0 747.5 81.4 744.0 74.9C740.5 68.3 734.5 60.9 728.7 55.2C722.8 49.5 715.5 44.8 708.9 40.8C702.3 36.9 695.8 34.2 689.2 31.5C682.6 28.8 676.0 26.4 669.4 24.4C662.9 22.5 656.3 21.0 649.7 19.7C643.1 18.3 636.5 17.2 630.0 16.3C623.4 15.3 616.8 14.7 610.2 14.0C603.6 13.3 597.1 12.5 590.5 11.9C583.9 11.4 577.3 11.2 570.7 10.9C564.2 10.5 554.9 10.1 551.0 10.0C547.1 9.9 551.2 10.0 547.2 10.2Z"/><path class="f-path f-bot" pathLength="1" style="--d:0.3s;--fd:1.6s;--sw:3" d="M651.6 326.9C648.9 327.7 645.0 330.7 641.7 332.8C638.4 334.9 635.1 337.1 631.8 339.3C628.5 341.4 625.3 343.7 622.0 345.8C618.7 348.0 615.4 350.0 612.1 352.1C608.8 354.2 605.5 356.3 602.2 358.4C598.9 360.5 595.6 362.7 592.4 364.9C589.1 367.0 585.8 369.2 582.5 371.4C579.2 373.5 575.4 375.4 572.6 377.7C569.8 380.1 565.9 382.6 565.7 385.5C565.4 388.5 569.0 392.1 571.1 395.4C573.1 398.7 575.6 402.0 577.7 405.3C579.9 408.6 582.0 411.9 584.0 415.1C585.9 418.4 587.9 421.7 589.6 425.0C591.3 428.3 592.8 431.6 594.1 434.9C595.4 438.2 596.5 441.5 597.5 444.7C598.5 448.0 599.4 451.3 599.9 454.6C600.3 457.9 600.2 461.2 600.2 464.5C600.2 467.8 600.2 471.1 599.9 474.4C599.5 477.6 599.2 480.9 598.1 484.2C597.0 487.5 595.6 490.9 593.4 494.1C591.2 497.3 587.9 500.9 584.8 503.7C581.8 506.4 578.3 508.5 575.0 510.4C571.7 512.3 568.4 513.7 565.1 515.1C561.8 516.4 558.5 517.5 555.2 518.6C551.9 519.6 548.6 520.3 545.4 521.1C542.1 521.8 538.8 522.5 535.5 523.0C532.2 523.4 528.9 523.5 525.6 523.8C522.3 524.2 519.0 524.7 515.7 525.0C512.5 525.4 509.2 525.9 505.9 526.1C502.6 526.2 499.3 526.1 496.0 526.1C492.7 526.1 489.4 526.1 486.1 526.1C482.8 526.1 479.6 526.2 476.3 526.0C473.0 525.8 469.7 525.2 466.4 524.9C463.1 524.5 459.8 524.1 456.5 523.8C453.2 523.5 449.9 523.4 446.7 523.1C443.4 522.7 440.1 522.2 436.8 521.6C433.5 521.1 430.2 520.3 426.9 519.7C423.6 519.1 420.3 518.6 417.0 518.1C413.8 517.6 410.5 517.0 407.2 516.5C403.9 515.9 400.6 515.2 397.3 514.6C394.0 514.0 390.7 513.2 387.4 512.6C384.1 512.0 380.9 511.5 377.6 511.0C374.3 510.6 371.0 510.2 367.7 509.7C364.4 509.2 361.1 508.4 357.8 508.1C354.5 507.7 351.2 507.6 348.0 507.8C344.7 507.9 341.4 508.6 338.1 509.2C334.8 509.8 331.4 509.8 328.2 511.1C325.0 512.5 320.3 514.5 319.0 517.2C317.6 519.8 318.4 524.1 320.2 527.0C322.0 529.8 326.4 532.5 329.6 534.5C332.8 536.4 336.2 537.4 339.5 538.7C342.8 539.9 346.1 541.1 349.4 542.1C352.7 543.2 355.9 544.2 359.2 545.1C362.5 546.1 365.8 546.8 369.1 547.7C372.4 548.5 375.7 549.4 379.0 550.2C382.3 551.0 385.6 551.6 388.8 552.3C392.1 553.0 395.4 553.6 398.7 554.3C402.0 555.0 405.3 555.8 408.6 556.5C411.9 557.1 415.2 557.8 418.5 558.4C421.7 559.1 425.0 559.8 428.3 560.3C431.6 560.9 434.9 561.3 438.2 561.8C441.5 562.3 444.8 562.8 448.1 563.3C451.4 563.9 454.6 564.7 457.9 565.2C461.2 565.7 464.5 565.9 467.8 566.3C471.1 566.8 474.4 567.5 477.7 567.9C481.0 568.2 484.3 568.0 487.5 568.3C490.8 568.6 494.1 569.6 497.4 569.9C500.7 570.2 504.0 570.2 507.3 570.2C510.6 570.3 513.9 570.2 517.2 570.4C520.4 570.6 523.7 571.1 527.0 571.4C530.3 571.7 533.6 571.9 536.9 572.1C540.2 572.3 543.5 572.5 546.8 572.6C550.1 572.7 553.3 572.6 556.6 572.6C559.9 572.6 563.2 572.7 566.5 572.6C569.8 572.5 573.1 572.3 576.4 572.1C579.7 571.9 583.0 571.5 586.2 571.2C589.5 570.9 592.8 570.4 596.1 570.3C599.4 570.1 602.7 570.4 606.0 570.2C609.3 570.0 612.6 569.4 615.9 569.0C619.1 568.6 622.4 568.3 625.7 567.9C629.0 567.4 632.3 566.8 635.6 566.2C638.9 565.7 642.2 565.3 645.5 564.7C648.8 564.1 652.0 563.5 655.3 562.7C658.6 562.0 661.9 561.2 665.2 560.3C668.5 559.4 671.8 558.5 675.1 557.4C678.4 556.4 681.7 555.3 684.9 554.1C688.2 552.9 691.5 551.6 694.8 550.1C698.1 548.7 701.4 547.3 704.7 545.5C708.0 543.7 711.3 541.8 714.6 539.6C717.8 537.4 721.2 535.0 724.4 532.2C727.6 529.4 731.1 526.0 733.8 522.8C736.5 519.6 738.7 516.2 740.6 512.9C742.6 509.6 744.1 506.3 745.4 503.0C746.7 499.7 747.6 496.4 748.3 493.2C749.1 489.9 749.6 486.6 749.8 483.3C750.0 480.0 749.9 476.7 749.8 473.4C749.7 470.1 749.7 466.8 749.3 463.5C748.9 460.3 748.1 457.0 747.3 453.7C746.4 450.4 745.5 447.1 744.4 443.8C743.3 440.5 741.9 437.2 740.5 433.9C739.1 430.6 737.5 427.4 735.8 424.1C734.1 420.8 732.1 417.5 730.2 414.2C728.3 410.9 726.4 407.6 724.3 404.3C722.3 401.0 720.0 397.8 717.7 394.5C715.4 391.2 713.0 387.9 710.5 384.6C708.1 381.3 705.5 378.0 703.0 374.7C700.4 371.4 697.9 368.1 695.2 364.9C692.5 361.6 689.5 358.3 686.6 355.0C683.6 351.7 680.6 348.3 677.4 345.1C674.3 341.9 670.8 338.6 667.6 335.7C664.3 332.9 660.3 329.5 657.7 328.0C655.0 326.5 654.2 326.1 651.6 326.9Z"/><path class="f-path f-let" pathLength="1" style="--i:0;--d:1.70s;--fd:2.80s;--sw:2.5" d="M59.519605504413875 827.4955468750001H143.0541438056456C181.4895510297166 827.4955468750001 204.21760917150473 808.5838305827493 204.21760917150473 782.6599048787651C204.21760917150473 760.3483294777951 186.8443291259494 745.0489634885585 163.9972759153561 744.3052443085262V744.0927531142312C184.58342281865112 740.5866484083645 198.26785573124604 727.093457570635 198.26785573124604 708.7129692641216C198.26785573124604 685.6576746831192 176.84874334631485 669.1896071252604 136.39041995255587 669.1896071252604H59.519605504413875ZM107.59361330170393 794.3469205649875V763.1107150036295H133.77252843884207C145.7910303881646 763.1107150036295 153.52570986050085 769.2729596381831 153.52570986050085 778.7288177843085C153.52570986050085 788.1846759304339 145.7910303881646 794.3469205649875 133.77252843884207 794.3469205649875ZM107.59361330170393 731.8745094422715V702.3382334352731H130.79765171871276C141.7451980487887 702.3382334352731 148.7659071082939 708.1817412783843 148.7659071082939 717.1063714387723C148.7659071082939 726.0310015991603 141.7451980487887 731.8745094422715 130.79765171871276 731.8745094422715Z"/><path class="f-path f-let" pathLength="1" style="--i:1;--d:1.98s;--fd:3.08s;--sw:2.5" d="M229.33564234601474 827.4955468750001H283.47839865236864L292.1650386751463 801.4653755738684H351.42458294012266L359.87323282528996 827.4955468750001H415.5629250261111L355.4704152794985 669.1896071252604H288.83317674860143ZM303.58856528044294 767.466784486676 304.06454555566364 766.0855917237589C310.490279271143 746.9613842372131 316.44003271140167 728.4746503335522 322.27079108285517 709.244197249859C327.9825543855035 728.4746503335522 333.813312756957 746.9613842372131 340.001056334826 766.0855917237589L340.4770366100467 767.466784486676Z"/><path class="f-path f-let" pathLength="1" style="--i:2;--d:2.26s;--fd:3.36s;--sw:2.5" d="M504.7003052178043 830.0454412065395C546.4675743684202 830.0454412065395 569.671612785429 811.5587073028786 569.671612785429 778.410080992866V669.1896071252604H520.1696641624769V777.5601162156862C520.1696641624769 787.759693541844 514.3389057910234 793.4969557878077 503.8673397361681 793.4969557878077C493.39577368131285 793.4969557878077 487.56501530985935 787.759693541844 487.56501530985935 777.5601162156862V764.5981533636941H441.8709088886728V777.1351338270963C441.8709088886728 811.1337249142887 464.36097689285054 830.0454412065395 504.7003052178043 830.0454412065395Z"/><path class="f-path f-let" pathLength="1" style="--i:3;--d:2.54s;--fd:3.64s;--sw:2.5" d="M600.1444240561718 827.4955468750001H654.2871803625258L662.9738203853034 801.4653755738684H722.2333646502798L730.682014535447 827.4955468750001H786.3717067362682L726.2791969896556 669.1896071252604H659.6419584587585ZM674.3973469906 767.466784486676 674.8733272658208 766.0855917237589C681.2990609813 746.9613842372131 687.2488144215588 728.4746503335522 693.0795727930123 709.244197249859C698.7913360956605 728.4746503335522 704.622094467114 746.9613842372131 710.809838044983 766.0855917237589L711.2858183202038 767.466784486676Z"/><path class="f-path f-let" pathLength="1" style="--i:4;--d:2.82s;--fd:3.92s;--sw:2.5" d="M875.5090869279614 830.0454412065395C917.2763560785772 830.0454412065395 940.4803944955861 811.5587073028786 940.4803944955861 778.410080992866V669.1896071252604H890.978445872634V777.5601162156862C890.978445872634 787.759693541844 885.1476875011805 793.4969557878077 874.6761214463252 793.4969557878077C864.20455539147 793.4969557878077 858.3737970200165 787.759693541844 858.3737970200165 777.5601162156862V764.5981533636941H812.6796905988299V777.1351338270963C812.6796905988299 811.1337249142887 835.1697586030076 830.0454412065395 875.5090869279614 830.0454412065395Z"/></svg>`;
      }

      // Toggle the logo:
      //   1st double-click / double-tap -> logo draws in slowly
      //   2nd double-click / double-tap -> logo fades out and is gone
      // Listens on the whole document (not just the finale element) so no
      // overlay layer can block it; it only reacts while the finale is on screen.
      const finaleOn = () =>
        p.el.classList.contains('is-active') &&
        parseFloat(p.el.style.opacity || '0') > 0.6;

      // A touch double-tap can fire BOTH a dblclick and our double-tap detector:
      // ignore a second toggle that arrives right after the first one.
      let lastToggle = -1e9;
      let leaveTimer = 0;

      const showLogo = () => {
        clearTimeout(leaveTimer);
        p.leaving = false;
        p.pulled = true;
        if (p.threadWrap) p.threadWrap.classList.add('pulled');
        if (p.reveal) {
          p.reveal.classList.remove('is-leaving');
          p.reveal.classList.add('is-on');
        }
      };

      // Different exit: the logo splits apart and drifts away (instead of just fading)
      const hideLogo = () => {
        p.pulled = false;
        if (p.threadWrap) p.threadWrap.classList.remove('pulled');
        if (!p.reveal) return;
        p.reveal.classList.remove('is-on');
        p.reveal.classList.add('is-leaving');
        p.leaving = true;
        leaveTimer = setTimeout(() => {
          p.reveal.classList.remove('is-leaving');
          p.leaving = false;
        }, 1700);
      };

      p.resetLogo = () => {
        clearTimeout(leaveTimer);
        p.leaving = false;
        p.pulled = false;
        if (p.threadWrap) p.threadWrap.classList.remove('pulled');
        if (p.reveal) p.reveal.classList.remove('is-on', 'is-leaving');
      };

      const toggle = () => {
        const now = performance.now();
        if (now - lastToggle < 700) return;
        if (p.leaving) return;              // wait for the exit animation to finish
        if (!finaleOn()) {
          console.log('[finale] double-click ignored: finale not on screen yet',
            { active: p.el.classList.contains('is-active'), opacity: p.el.style.opacity });
          return;
        }
        lastToggle = now;
        if (p.pulled) hideLogo(); else showLogo();
        const sel = window.getSelection && window.getSelection();
        if (sel && sel.removeAllRanges) sel.removeAllRanges();
      };

      document.addEventListener('dblclick', toggle);

      // Phones/tablets do not fire dblclick reliably: detect a double tap
      let lastTap = 0, lastX = 0, lastY = 0;
      document.addEventListener('pointerup', (e) => {
        if (e.pointerType === 'mouse') return;
        const now = performance.now();
        const near = Math.abs(e.clientX - lastX) < 40 && Math.abs(e.clientY - lastY) < 40;
        if (now - lastTap < 350 && near) { lastTap = 0; toggle(); }
        else { lastTap = now; lastX = e.clientX; lastY = e.clientY; }
      });
    },
    update(p, c) {
      // Reset only if the user scrolls back up and the finale is leaving the screen
      if (c.enterRaw < 0.3 && (p.pulled || p.leaving) && p.resetLogo) p.resetLogo();
    }
  };

  /* ------------------------------------------------------------------ */
  /* ENGINE                                                               */
  /* ------------------------------------------------------------------ */
  function init() {
    pages = Array.from(document.querySelectorAll('.page-scene')).map((el, i) => {
      el.style.zIndex = String(49 - i);
      return {
        el,
        i,
        key:    el.getAttribute('data-page') || '',
        inner:  el.querySelector('.page-inner') || el.querySelector('.finale-stage'),
        stagger: Array.from(el.querySelectorAll('[data-stagger]'))
      };
    });

    document.documentElement.style.setProperty('--pages-count', String(pages.length));
    if (typeof Scroll !== 'undefined' && Scroll.refresh) Scroll.refresh(true);

    pages.forEach(p => {
      const b = behaviors[p.key];
      if (b && b.init) b.init(p);
    });
  }

  function render(g) {
    if (!pages.length || typeof Scroll === 'undefined') return;
    const L = Scroll.layout();

    pages.forEach((p, i) => {
      const seg = L.pages[i];
      if (!seg) return;

      const enterRaw = Anim.range(g, seg.enter, seg.start);
      const exitRaw  = seg.last ? 0 : Anim.range(g, seg.exit, seg.end);
      const active   = g >= seg.enter && exitRaw < 1;

      p.el.classList.toggle('is-active', active);
      if (!active) return;

      const hold = Anim.range(g, seg.start, seg.exit);

      /* --- Finale: flat fade-in only, no 3-D depth, no perspective --- */
      if (p.key === 'finale') {
        const fadeIn = Anim.easeOut(Anim.range(enterRaw, 0, 0.75));
        p.el.style.opacity = fadeIn.toFixed(3);
        // No transform on inner — keep it static
        const inner = p.el.querySelector('.finale-stage');
        if (inner) inner.style.transform = '';

        const b = behaviors.finale;
        if (b && b.update) b.update(p, { hold, enterRaw, exitRaw, g });
        return;
      }

      /* --- Normal pages: 3-D arrive from behind + leave toward camera --- */
      const arrive  = Anim.easeOut(enterRaw);
      const leave   = Anim.easeIn(exitRaw);
      const z       = Anim.lerp(-650, 0, arrive) + Anim.lerp(0, 420, leave);
      if (p.inner) p.inner.style.transform = `translate3d(0,0,${z.toFixed(1)}px)`;

      const fadeIn  = Anim.easeOut(Anim.range(enterRaw, 0, 0.6));
      const fadeOut = Anim.easeInOut(Anim.range(exitRaw, 0.35, 1));
      p.el.style.opacity = (fadeIn * (1 - fadeOut)).toFixed(3);

      /* Stagger: each element grows in one after another */
      const step = Math.min(0.06, 0.45 / Math.max(1, p.stagger.length));
      p.stagger.forEach((node, k) => {
        const t = Anim.easeOut(Anim.range(enterRaw, k * step, k * step + 0.5));
        node.style.opacity   = t.toFixed(3);
        node.style.transform = `scale(${(0.84 + 0.16 * t).toFixed(4)})`;
      });

      /* Stop wheel auto-rotation once page 1 is in view */
      if (p.key === 'what' && enterRaw > 0.5) {
        if (typeof Founders !== 'undefined' && typeof Founders.stopAutoRotation === 'function') {
          Founders.stopAutoRotation();
        }
      }

      const b = behaviors[p.key];
      if (b && b.update) b.update(p, { hold, arrive, leave, enterRaw, exitRaw, g });
    });
  }

  return { init, render, behaviors };
})();