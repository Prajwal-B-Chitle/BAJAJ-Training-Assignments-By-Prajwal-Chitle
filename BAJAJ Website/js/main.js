/* ============================================================
   BAJAJ FINANCE – CINEMATIC EXPERIENCE
   Main Animation Engine & Lifecycle Controller
   ============================================================ */

(function () {
  'use strict';

  const replayBtn = document.getElementById('replayBtn');
  let lastProgress = -1;

  // Initialize all scenes and pages
  Scenes.init();
  if (typeof Pages !== 'undefined') Pages.init();

  // Replay Experience button handler
  if (replayBtn) {
    replayBtn.addEventListener('click', () => {
      window.scrollTo({ top: 0, behavior: 'smooth' });
    });
  }

  // Layout changed (resize): force a redraw even if progress did not move
  window.addEventListener('resize', () => { lastProgress = -1; });

  // Main Render Loop (runs on requestAnimationFrame)
  function frame() {
    const p = Scroll.update();

    // Redraw whenever progress shifts
    if (Math.abs(p - lastProgress) > 0.00001) {
      Scenes.render(p);
      if (typeof Pages !== 'undefined') Pages.render(p);
      lastProgress = p;
    }

    requestAnimationFrame(frame);
  }

  // Kickstart animation loop
  requestAnimationFrame(frame);

  /* ============================================================
     Informative Loan & EMI Breakdown Modal Controller
     ============================================================ */
  const LOAN_DETAILS = {
    twowheeler: {
      badge: "TWO-WHEELER & EV MOBILITY",
      title: "Bajaj Two-Wheeler Loan Breakdown",
      img: "assets/images/twowheeler-loan.jpg",
      desc: "Get 100% on-road funding across the iconic Bajaj Pulsar, Avenger, Dominar, and Chetak Electric lineup with customized monthly EMIs and transparent charges.",
      stats: [
        { label: "Calculated Monthly EMI", value: "₹2,500 / mo" },
        { label: "On-Road Funding", value: "Up to 100%" },
        { label: "Approval Speed", value: "Under 3 Mins" },
        { label: "Flexible Tenure", value: "12 to 60 Mths" }
      ],
      checklist: [
        "100% on-road coverage including RTO, insurance & accessories",
        "Zero collateral required with instant digital approval",
        "Aadhaar-based paperless E-KYC with doorstep delivery",
        "Special subsidized interest rates for electric mobility (Chetak EV)"
      ]
    },
    homeloan: {
      badge: "HOUSING FINANCE & CAPITAL",
      title: "Bajaj Home Loan EMI Calculator",
      img: "assets/images/homeloan-calculator.jpg",
      desc: "Sample loan calculation: A principal amount of ₹50,00,000 at 8.5% interest rate per annum over a 20-year horizon results in an exact, predictable monthly EMI of ₹43,391.",
      stats: [
        { label: "Sample Monthly EMI", value: "₹43,391" },
        { label: "Starting Interest Rate", value: "8.5% p.a." },
        { label: "Sample Principal", value: "₹50,00,000" },
        { label: "Max Available Tenure", value: "Up to 30 Yrs" }
      ],
      checklist: [
        "Transparent principal vs. interest breakdown with zero hidden fees",
        "Tax deductions up to ₹1.5 Lakhs (Sec 80C) + ₹2 Lakhs (Sec 24b)",
        "Pre-approved offers with minimal documentation and fast disbursal",
        "Flexible top-up loan facility available for home renovation & interior"
      ]
    },
    durables: {
      badge: "CONSUMER ELECTRONICS & APPLIANCES",
      title: "Bajaj Finserv Insta EMI Card",
      img: "assets/characters/image.png",
      desc: "Turn big purchases into affordable monthly payments with zero down payment and 0% interest on over 1.5 Lakh partner electronic and appliance outlets.",
      stats: [
        { label: "Pre-Approved Limit", value: "₹5,00,000" },
        { label: "No Cost EMI", value: "0% Interest" },
        { label: "Partner Network", value: "1.5 Lakh+ Stores" },
        { label: "Card Processing", value: "100% Paperless" }
      ],
      checklist: [
        "Instant digital card activation via the Bajaj Finserv App",
        "Accepted across Croma, Reliance Digital, Vijay Sales & local stores",
        "Zero foreclosure charges and flexible payback terms up to 24 months",
        "Covers smartphones, 4K Smart TVs, laptops, ACs, and refrigerators"
      ]
    }
  };

  const modalOverlay = document.getElementById('loanModalOverlay');
  const modalClose = document.getElementById('loanModalClose');
  const modalBody = document.getElementById('loanModalBody');

  function openLoanModal(type) {
    const data = LOAN_DETAILS[type];
    if (!data || !modalOverlay || !modalBody) return;

    modalBody.innerHTML = `
      <div class="modal-grid">
        <div class="modal-img-wrap">
          <img src="${data.img}" alt="${data.title}">
        </div>
        <div class="modal-info-col">
          <span class="modal-badge">${data.badge}</span>
          <h3 class="modal-title">${data.title}</h3>
          <p class="modal-desc">${data.desc}</p>
          <div class="modal-stats-grid">
            ${data.stats.map(s => `
              <div class="modal-stat-box">
                <span class="ms-label">${s.label}</span>
                <span class="ms-value">${s.value}</span>
              </div>
            `).join('')}
          </div>
          <ul class="modal-checklist">
            ${data.checklist.map(c => `<li>${c}</li>`).join('')}
          </ul>
        </div>
      </div>
    `;

    modalOverlay.classList.add('is-open');
    modalOverlay.setAttribute('aria-hidden', 'false');
  }

  function closeLoanModal() {
    if (modalOverlay) {
      modalOverlay.classList.remove('is-open');
      modalOverlay.setAttribute('aria-hidden', 'true');
    }
  }

  if (modalClose) {
    modalClose.addEventListener('click', closeLoanModal);
  }

  if (modalOverlay) {
    modalOverlay.addEventListener('click', (e) => {
      if (e.target === modalOverlay) {
        closeLoanModal();
      }
    });
  }

  window.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') closeLoanModal();
  });

  // Attach to all breakdown buttons
  document.querySelectorAll('.card-breakdown-btn').forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.stopPropagation();
      const modalType = btn.getAttribute('data-modal');
      openLoanModal(modalType);
    });
  });

})();