/* Small math helpers used by every scene. */
const Anim = {
  // Keep a value between min and max
  clamp(v, min = 0, max = 1) {
    return Math.min(max, Math.max(min, v));
  },

  // Blend between a and b by t (0 to 1)
  lerp(a, b, t) {
    return a + (b - a) * t;
  },

  // Turn p inside [a, b] into 0..1 (stays 0 before a, 1 after b)
  range(p, a, b) {
    return Anim.clamp((p - a) / (b - a));
  },

  // Easing curves: natural, fluid sine & quadratic motion with zero dead-zones
  easeInOut(t) {
    // Smooth harmonic sine curve: effortless start and graceful finish
    return 0.5 * (1 - Math.cos(Math.PI * Anim.clamp(t)));
  },
  easeOut(t) {
    // Quadratic ease-out: responsive, immediate motion, natural deceleration
    const c = Anim.clamp(t);
    return c * (2 - c);
  },
  easeIn(t) {
    const c = Anim.clamp(t);
    return c * c;
  }
};