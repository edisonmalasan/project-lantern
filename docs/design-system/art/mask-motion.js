/* Project Lantern: how a player with a mask moves. Legs, coat and body move as in lantern-motion.js. New here: where the head looks and what
   the arms and hands do, and the fire: four tongues that are drawings on a hinge and follow the wind late, each at its own pace.
   All numbers of the fire's movement stand in FIRE_FEEL and all poses in clipsFor, nowhere else. Needs lantern-art.js, lantern-motion.js and mask-art.js. */
(function (root) {
  'use strict';
  const node = typeof module !== 'undefined' && module.exports, Motion = node ? require('./lantern-motion.js') : root.LanternMotion, Mask = node ? require('./mask-art.js') : root.LanternMask, { WHO } = node ? require('./lantern-art.js') : root.LanternArt;
  const { BEND, POSE, knee, ducked, topOf, leaning, placed, FIRE, STIRS } = Mask, TAU = Math.PI * 2, clamp = (v, a, b) => v < a ? a : v > b ? b : v, mix = (a, b, t) => a + (b - a) * t;

  // ---------------------------------------------------------------- Moves
  /** The moves of one player. Heads are turned less than the lamps were: the face looks where it goes. */
  function clipsFor(who) {
    const keys = (name, more) => ({ ...Motion.CLIPS[name], keys: Motion.CLIPS[name].keys.map((k, i) => ({ ...k, ...more(i, k) })) }), heads = (...l) => i => ({ head: l[i] }), hip = WHO[who].hip;
    // In a gap 1 Block high it scurries: each foot stands, slides back under the body and is lifted forward again.
    const low = POSE.bent.crouch * hip, foot = t => { t = (t % 1 + 1) % 1; return t < 0.6 ? [22 - 44 * t / 0.6, 0] : [-22 + 44 * (t - 0.6) / 0.4, 7 * Math.sin((t - 0.6) / 0.4 * Math.PI)]; };
    const gap = Array.from({ length: 9 }, (_, i) => { const t = i / 8; return { t: t * 0.3, crouch: low + 1.5 * Math.cos(t * TAU * 2), head: 9 + 1.5 * Math.sin(t * TAU * 2), legs: [0.5, 0].map((o, f) => { const [x, up] = foot(t + o); return knee(f ? 4 : -3, hip - low - up, x, hip * 0.48, hip * 0.52); }) }; });
    return {
      idle: keys('idle', i => ({ head: [0, 2, 0][i], arms: [[[-52, -100], [36, 66]], [[-50, -96], [35, 63]], [[-52, -100], [36, 66]]][i] })),
      // The open hand trails above the blade and keeps clear of it through the whole stride.
      run: keys('run', i => { const s = Math.sin(i / 8 * TAU), c = Math.cos(i / 8 * TAU * 2); return { head: 6 + 1.6 * c, arms: [[-90 + 4 * s, -94 + 5 * s], [-26 - 3 * s, -52 - 3 * s]] }; }),
      turn: keys('turn', heads(12, 4)), jump: keys('jump', heads(-2, -8, -4)), fall: keys('fall', heads(7, 8, 7)), land: keys('land', heads(8, 10, 0)), dash: keys('dash', heads(8, 13, 12, 5)),
      attack: keys('attack', heads(10, 8, 8, 6, 0)), upswing: keys('upswing', heads(-4, -10, -10, 0)), downhit: keys('downhit', heads(12, 14, 14, 4)),
      swing: keys('swing', () => ({})), throw: keys('throw', i => ({ head: [-3, -8, -8][i], arms: [[[60, 104], [-40, -30]], [[100, 118], [-30, -6]], [[97, 120], [-27, 3]]][i] })),
      heal: keys('heal', i => ({ head: [6, 9, 11, -4][i], ...(i === 3 ? { eyes: 'wide' } : {}) })), hurt: keys('hurt', heads(-20, -6)),
      gap: { base: 'bent', loop: true, length: 0.3, keys: gap }
    };
  }
  const POSES = { ...POSE, bent: { ...POSE.bent, flame: { h: 1, tilt: 0 } } };
  /** Between two poses. Hands and eyes change at once, half way. */
  const blend = (a, b, k) => { const q = k < 0.5 ? a : b; return { ...Motion.blend(a, b, k), hands: q.hands, eyes: q.eyes, turn: q.turn }; };

  // ---------------------------------------------------------------- Fire
  const FIRE_FEEL = {
    calm: 5.5,                    // At this speed (Blocks a second) the wind has bent the fire half way.
    rise: 2, risen: 0.35, falls: 0.6, // Heat pulls up. Going up presses the fire back a little; falling pulls it up.
    beats: [3.3, 2.7, 3, 2.3], loose: [0.42, 0.36, 0.4, 0.34], // How quickly each tongue follows, and how long it swings on.
    down: 0.07, up: 0.55,         // Seconds to duck the whole way, and to come up again.
    hit: 0.7, hitFor: 0.4,        // How far a hit makes it duck, and for how long.
    health: 0.18,                 // Seconds until it has its new height.
    stirs: 9, apart: [0, 1.1, 2.2, 0.6], // Drawings a second, and by how much the tongues are apart.
    sway: 4, swayBeats: [0.9, 1.3, 1.1, 1.6], breath: 0.05,
    sparks: 3, sparkEvery: 0.28, sparkFor: 0.5, sparkUp: 95, sparkWind: 26,
    blinkEvery: 2.9, blinkFor: 0.09
  };
  const HEIGHT = flames => 0.45 + 0.55 * (clamp(flames, 1, 5) - 1) / 4;

  class MaskPuppet extends Motion.Puppet {
    /** flame: whose fire, if it is not their own. tongues: 3 on a weak PC. seed: so that two players never burn alike. */
    constructor(who, { flame = who, tongues = 4, seed = 0 } = {}) {
      const clips = clipsFor(who); super(clips, Motion.sampler(clips, POSES, blend), blend); Object.assign(this, { who, shape: flame, tongues: Math.min(tongues, FIRE[flame].length), seed, burn: seed, flames: 5, high: 1, low: 0, struck: 9, crawl: 0, sparks: [], nextSpark: 0 });
      this.wind = Array.from({ length: this.tongues }, () => ({ x: { at: 0, speed: 0 }, y: { at: 0, speed: 0 } }));
    }
    turn() { super.turn(); for (const w of this.wind) { w.x.at = -w.x.at; w.x.speed = -w.x.speed; } for (const s of this.sparks) { s.x = -s.x; s.vx = -s.vx; } }
    /** Being hit: the fire ducks for a moment. */
    hit() { this.struck = 0; this.play('hurt', true); }
    /** Of a Ghost: only the wind in its smoke and fire. */
    drift(dt, ahead, up) { this.burn += dt; return this.blow(dt, ahead, up); }

    /** The wind of each tongue, [how much, where to], and what it does by itself. */
    blow(dt, ahead, up) {
      const F = FIRE_FEEL, t = this.burn; this.flow = this.wind.map((w, i) => { Motion.Puppet.spring(w.x, -ahead - F.risen * Math.max(0, up), F.beats[i], F.loose[i], dt); Motion.Puppet.spring(w.y, F.falls * Math.min(0, up), F.beats[i], F.loose[i], dt); const x = w.x.at, y = w.y.at, much = Math.hypot(x, y); return [much / (much + F.calm), Math.atan2(y - F.rise, x) * 180 / Math.PI]; });
      this.own = this.wind.map((_, i) => ({ stir: Math.floor(t * F.stirs + F.apart[i]) % STIRS, turn: F.sway * Math.sin(t * TAU * F.swayBeats[i] + i * 1.7), long: 1 + F.breath * Math.sin(t * 13.1 + i * 2.1) + F.breath * 0.6 * Math.sin(t * 22.7 + i) })); return { flow: this.flow, own: this.own };
    }

    /** ahead, up: speed as in Puppet. roof: how high above the feet solid rock begins, in the units of the drawing, or nothing. */
    update(dt, ahead, up, roof) {
      const F = FIRE_FEEL, body = super.update(dt, ahead, up), who = this.who, w = WHO[who]; this.burn += dt; this.struck += dt; this.blow(dt, ahead, up);
      this.crawl = clamp(this.crawl + (this.clip === 'gap' ? dt : -dt) / 0.09, 0, 1);
      const strips = body.strips.map((a, i) => mix(a * w.cut.spread, POSE.bent.strips[i], this.crawl));
      // Its height: health, a hit, and in a heal it draws in and then flares.
      this.high += (HEIGHT(this.flames) - this.high) * Math.min(1, dt / F.health * 2.5); let h = this.high * (this.clip === 'heal' ? 1 + (body.flame.h - 1) * 0.35 : 1);
      const hipY = w.hip + body.lift - body.crouch, a = body.lean * Math.PI / 180, cx = Math.sin(a) * w.body, cy = -hipY - Math.cos(a) * w.body, at = e => { const q = this.flow.map(f => ducked(h, f, 0, e)); return { h: q[0].h, flow: q.map(v => v.flow) }; };
      let need = this.struck < F.hitFor ? F.hit * (1 - this.struck / F.hitFor) : 0; if (roof) for (; need < 1; need += 0.1) { const q = at(need); if (topOf(this.shape, q.h, q.flow.map(f => [f[0], f[1] - body.head]), body.head, cx, cy, this.tongues, this.own) + 3 <= roof) break; }
      need = Math.min(1, need); this.low = need > this.low ? Math.min(need, this.low + dt / F.down) : Math.max(need, this.low - dt / F.up); const fire = at(this.low);
      this.shed(dt, fire, body.head);
      const eyes = body.eyes ?? 'open'; this.pose = { ...body, strips, flat: true, bend: BEND, eyes: eyes === 'open' && (this.burn + 1.3 * this.seed) % F.blinkEvery < F.blinkFor ? 'soft' : eyes };
      return { ...this.pose, h: fire.h, flow: fire.flow, own: this.own, loose: this.sparks.map(s => [s.x, s.y, 4.6 * (1 - (s.age / F.sparkFor) ** 2), s.turn]) };
    }

    /** Bits that tear off the tips, in the head's own places. None at the last flames, and none while it is ducked. */
    shed(dt, fire, head) {
      const F = FIRE_FEEL; for (const s of this.sparks) { s.age += dt; s.x += s.vx * dt; s.y += s.vy * dt; } this.sparks = this.sparks.filter(s => s.age < F.sparkFor); this.nextSpark -= dt; if (this.nextSpark > 0 || fire.h < 0.6 || this.low > 0.3 || this.sparks.length >= F.sparks) return; this.nextSpark = F.sparkEvery;
      this.turnOf = ((this.turnOf ?? -1) + 1) % Math.min(3, this.tongues); const i = this.turnOf, t = FIRE[this.shape][i], q = leaning(t, i, fire.h, [fire.flow[i][0], fire.flow[i][1] - head], this.own[i]), [x, y] = placed(q, t.spine[t.spine.length - 1]), W = this.wind[i];
      this.sparks.push({ x, y, vx: W.x.at * F.sparkWind, vy: W.y.at * F.sparkWind - F.sparkUp, turn: q.a + q.turn + 90, age: 0 });
    }
  }

  const api = { POSES, clipsFor, FIRE_FEEL, HEIGHT, MaskPuppet, blend }; root.LanternMaskMotion = api;
  if (node) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
