/* Project Lantern: how a Lantern Spirit moves. Limbs follow keyframes. The cloak, the lamp and the flame are springs
   that react to speed, so they trail, overshoot and settle by themselves. Times are the game's own (Movement.asset,
   CombatSettings.asset). Written to be carried over to C# line by line. Needs lantern-art.js first. */
(function (root) {
  'use strict';
  const { POSES } = root.LanternArt || (typeof require !== 'undefined' ? require('./lantern-art.js') : {});

  // A key is a time in seconds and what changes from the clip's base pose. legs and arms: [upper, lower, toe], 0 = down, 90 = ahead.
  const stride = (t, a, b, lift, lean) => ({ t, legs: [a, b], lift, lean });
  const S = {
    contactLead: [44, 10, -16], contactTrail: [-36, -80, 52], downLead: [28, -14, 0], downTrail: [-20, -98, 56],
    passStand: [2, -18, 0], passSwing: [24, -78, 34], upPush: [-30, -46, 26], upSwing: [54, -14, 6]
  };
  const CLIPS = {
    idle: { base: 'idle', loop: true, length: 2.4, keys: [{ t: 0, lift: 0, lean: 2, head: 0 }, { t: 1.2, lift: -1.4, lean: 3, head: 2 }, { t: 2.4, lift: 0, lean: 2, head: 0 }] },
    // One full stride covers about four units at 9 units a second.
    run: { base: 'run', loop: true, length: 0.44, keys: [
      stride(0, S.contactTrail, S.contactLead, 3, 24), stride(0.055, S.downTrail, S.downLead, 0, 26), stride(0.11, S.passSwing, S.passStand, 4, 24), stride(0.165, S.upSwing, S.upPush, 8, 22),
      stride(0.22, S.contactLead, S.contactTrail, 3, 24), stride(0.275, S.downLead, S.downTrail, 0, 26), stride(0.33, S.passStand, S.passSwing, 4, 24), stride(0.385, S.upPush, S.upSwing, 8, 22),
      stride(0.44, S.contactTrail, S.contactLead, 3, 24)] },
    turn: { base: 'run', length: 0.1, keys: [{ t: 0, lean: -16, head: 10, legs: [[26, 6, 0], [-22, -34, 20]] }, { t: 0.1, lean: 14, head: -6 }] },
    jump: { base: 'jump', length: 0.36, keys: [{ t: 0, lean: 12, lift: 6, legs: [[-32, -40, 60], [6, -6, 60]] }, { t: 0.07, lean: 8, lift: 8, legs: [[-26, -52, 50], [46, -38, 30]] }, { t: 0.36, lean: 4, lift: 8, legs: [[-10, -44, 44], [34, -26, 26]] }] },
    fall: { base: 'fall', loop: true, length: 0.5, keys: [{ t: 0, lift: 8 }, { t: 0.25, lift: 8, legs: [[-22, -46, 40], [32, -2, 26]] }, { t: 0.5, lift: 8 }] },
    land: { base: 'idle', length: 0.14, keys: [{ t: 0, crouch: 15, lean: 14, head: -6, legs: [[-58, 24, 0], [62, -30, 0]] }, { t: 0.05, crouch: 17, lean: 16, head: -4, legs: [[-62, 28, 0], [66, -34, 0]] }, { t: 0.14, crouch: 0 }] },
    dash: { base: 'dash', length: 0.16, keys: [{ t: 0, lean: 44, head: -32, lift: 8 }, { t: 0.03, lean: 68, head: -52, lift: 4 }, { t: 0.13, lean: 66, head: -50, lift: 4 }, { t: 0.16, lean: 34, head: -20, lift: 6 }] },
    // The blade can hit from 0 to 0.1 s, so there is no wind-up: the first frame is already a swing.
    attack: { base: 'attack', length: 0.33, keys: [{ t: 0, lean: 6, head: -2, weapon: 172, arms: [[-40, -10], [130, 158]] }, { t: 0.05, lean: 27, head: -16, weapon: 92 }, { t: 0.1, lean: 25, head: -14, weapon: 62, arms: [[-92, -60], [62, 72]] }, { t: 0.2, lean: 18, head: -10, weapon: 50, arms: [[-70, -40], [50, 62]] }, { t: 0.33, lean: 6, head: -2, weapon: 58, arms: [[-24, 6], [34, 62]], legs: [[-14, -2, 0], [14, -3, 0]] }] },
    upswing: { base: 'attack', length: 0.33, keys: [{ t: 0, lean: 8, head: -16, weapon: 96, arms: [[-50, -30], [86, 100]] }, { t: 0.05, lean: -4, head: -20, weapon: 178, arms: [[-60, -40], [160, 176]] }, { t: 0.1, lean: -8, head: -18, weapon: 214, arms: [[-60, -40], [186, 204]] }, { t: 0.33, lean: 2, head: 0, weapon: 58, arms: [[-24, 6], [34, 62]] }] },
    downhit: { base: 'downhit', length: 0.33, keys: [{ t: 0, lean: -14, lift: 8, weapon: -52 }, { t: 0.05, lean: -5, lift: 8, weapon: 2 }, { t: 0.12, lean: -2, lift: 8, weapon: 14 }, { t: 0.33, lean: 4, lift: 8, weapon: 60 }] },
    swing: { base: 'swing', loop: true, length: 1.2, keys: [{ t: 0, lift: 8, legs: [[4, -22, 30], [34, 12, 30]] }, { t: 0.6, lift: 8, legs: [[-6, -40, 30], [20, -4, 30]] }, { t: 1.2, lift: 8, legs: [[4, -22, 30], [34, 12, 30]] }] },
    throw: { base: 'attack', length: 0.18, keys: [{ t: 0, lean: -6, weapon: -70, arms: [[60, 110], [-40, -30]] }, { t: 0.05, lean: 14, weapon: -84, arms: [[118, 122], [-52, -40]] }, { t: 0.18, lean: 4, weapon: -60, arms: [[110, 118], [-34, -20]] }] },
    // Heal takes 0.8 s. The flame climbs the whole time, so a friend can see how far it has got.
    heal: { base: 'heal', length: 0.8, keys: [{ t: 0, crouch: 4, head: 6, flame: { h: 0.7 } }, { t: 0.12, crouch: 13, head: 17, flame: { h: 0.86 } }, { t: 0.74, crouch: 14, head: 19, flame: { h: 1.45 } }, { t: 0.8, crouch: 3, head: -8, flame: { h: 1.7, eyes: 'wide' } }] },
    hurt: { base: 'hurt', length: 0.18, keys: [{ t: 0, lean: -34, head: -22, lift: 6 }, { t: 0.18, lean: -14, head: -4, lift: 6 }] }
  };

  const TAU = Math.PI * 2;
  const mix = (a, b, t) => a + (b - a) * t;
  const nearest = (a, b) => a + ((b - a + 540) % 360 + 360) % 360 - 180;
  const angle = (a, b, t) => mix(a, nearest(a, b), t);
  const ease = t => t * t * (3 - 2 * t);

  /** Reads a table of moves: which pose at which time. mask-motion.js has a table of its own. */
  const sampler = (clips, poses, blended) => function (name, time) {
    const clip = clips[name], base = poses[clip.base];
    const full = key => ({ ...base, ...key, flame: { ...base.flame, ...(key.flame || {}) } });
    const t = clip.loop ? ((time % clip.length) + clip.length) % clip.length : Math.min(clip.length, Math.max(0, time));
    let i = 0;
    while (i < clip.keys.length - 2 && t >= clip.keys[i + 1].t) i++;
    const a = full(clip.keys[i]), b = full(clip.keys[i + 1]);
    const span = clip.keys[i + 1].t - clip.keys[i].t;
    const raw = span > 0 ? Math.min(1, Math.max(0, (t - clip.keys[i].t) / span)) : 1;
    return blended(a, b, name === 'run' ? raw : ease(raw));
  };
  const sample = sampler(CLIPS, POSES, blend);

  function blend(a, b, k) {
    const limb = q => a[q].map((l, i) => [0, 1, 2].map(j => angle(l[j] || 0, b[q][i][j] || 0, k)));
    return {
      lean: angle(a.lean, b.lean, k), head: angle(a.head, b.head, k), lift: mix(a.lift || 0, b.lift || 0, k), crouch: mix(a.crouch || 0, b.crouch || 0, k),
      legs: limb('legs'), arms: limb('arms'), weapon: a.weapon === null || b.weapon === null ? null : angle(a.weapon, b.weapon, k),
      strips: a.strips.map((q, i) => angle(q, b.strips[i], k)), bend: mix(a.bend, b.bend, k),
      flame: { h: mix(a.flame.h, b.flame.h, k), tilt: mix(a.flame.tilt, b.flame.tilt, k), eyes: k < 0.5 ? a.flame.eyes : b.flame.eyes }
    };
  }

  /** The springs. `wind` is how strongly speed lifts the cloak, `beats` how quickly it follows, `loose` how long it swings on. */
  const FEEL = { wind: 0.17, beats: [2.5, 2.9, 3.3, 3.1, 2.7], loose: 0.36, fan: 0.17, lampBeats: 2.6, lampLoose: 0.16, flameBeats: 4.2, flameLoose: 0.45, blendSeconds: 0.06 };

  // Wind from below never lifts the coat past the body: it opens like a bell instead. OPENS: how far each panel may
  // swing out during a fast fall, in degrees, so that the body stays covered.
  const LEAST_DROP = 0.35, FAST_FALL = 6, OPENS = [60, 45, 24, 45, 60];

  // The coat stays one coat: working outwards from the middle panel, each lies near its inner neighbour.
  // They swing round the same side of the body, so that no panel ever flips over.
  const APART = 25, OUTWARDS = [[2, 2], [1, 2], [0, 1], [3, 2], [4, 3]];
  function together(angles) {
    const out = [...angles];
    for (const [i, inner] of OUTWARDS) out[i] = out[inner] + Math.max(-APART, Math.min(APART, out[i] - out[inner]));
    return out;
  }

  class Puppet {
    constructor(clips = CLIPS, read = sample, mixed = blend) {
      Object.assign(this, { clips, read, blend: mixed });
      this.cloth = [-20, -11, -2, 8, 17].map(a => ({ at: a, speed: 0 }));
      this.lamp = { at: 0, speed: 0 };
      this.lean = { at: 0, speed: 0 };
      this.clip = 'idle'; this.time = 0; this.from = null; this.since = 1; this.clock = 0; this.over = null; this.overTime = 0;
      this.health = 1; // Share of full health. The flame burns lower as it falls.
    }

    /** Plays a swing or a throw with the body and arms only, while the legs go on with what they were doing. */
    act(name) { this.over = name; this.overTime = 0; }

    play(name, restart) {
      if (name === this.clip && !restart) return;
      this.from = this.pose; this.since = 0; this.clip = name; this.time = 0;
    }

    /** Call when it turns round: the cloak, the lamp and the flame stay where they were and then swing after it. */
    turn() {
      this.cloth = this.cloth.map(c => ({ at: -c.at, speed: -c.speed })).reverse();
      for (const s of [this.lamp, this.lean]) { s.at = -s.at; s.speed = -s.speed; }
    }

    get done() { return !this.clips[this.clip].loop && this.time >= this.clips[this.clip].length; }

    static spring(s, target, beats, loose, dt) {
      const w = TAU * beats;
      const steps = Math.max(1, Math.ceil(dt / 0.008)), h = dt / steps;
      for (let i = 0; i < steps; i++) { s.speed += (w * w * (target - s.at) - 2 * loose * w * s.speed) * h; s.at += s.speed * h; }
    }

    /** ahead: speed towards where it faces. up: speed upwards. Both in world units a second. */
    update(dt, ahead, up) {
      this.time += dt; this.since += dt; this.clock += dt;
      const pose = this.read(this.clip, this.time);
      let mixed = this.from && this.since < FEEL.blendSeconds ? this.blend(this.from, pose, ease(this.since / FEEL.blendSeconds)) : pose;
      if (this.over) {
        const over = this.clips[this.over], left = over.length - this.overTime;
        const top = this.read(this.over, this.overTime), share = Math.min(1, Math.max(0, left / 0.08));
        const both = this.blend(mixed, top, share);
        mixed = { ...both, legs: this.clip === 'idle' ? both.legs : mixed.legs, lift: mixed.lift, crouch: mixed.crouch };
        this.overTime += dt;
        if (left <= 0) this.over = null;
      }
      const breeze = Math.sin(this.clock * 1.7) * 0.05;
      const falls = this.clip === 'fall' ? Math.min(1, Math.max(0, -up / FAST_FALL)) : 0;
      for (const [i, inner] of OUTWARDS) {
        const c = this.cloth[i];
        const drop = Math.max(LEAST_DROP, 1 + up * FEEL.wind);
        // It spreads as it falls.
        const side = -ahead * FEEL.wind + (i - 2) * (FEEL.fan + 0.62 * Math.max(0, 1 - drop)) - 0.03 + breeze;
        const target = nearest(this.cloth[inner].at, Math.atan2(side, drop) * 180 / Math.PI);
        const most = 120 + (OPENS[i] - 120) * falls;
        Puppet.spring(c, Math.min(most, Math.max(-most, target)), FEEL.beats[i], FEEL.loose, dt);
        if (falls > 0) c.at = Math.min(most, Math.max(-most, c.at));
      }
      Puppet.spring(this.lamp, -ahead * 3.2, FEEL.lampBeats, FEEL.lampLoose, dt);
      Puppet.spring(this.lean, -ahead * 1.25, FEEL.flameBeats, FEEL.flameLoose, dt);
      const flicker = 1 + 0.045 * Math.sin(this.clock * 17) + 0.03 * Math.sin(this.clock * 29.3);
      const curl = Math.max(-16, Math.min(16, -this.cloth[2].speed * 0.02 - 4));
      this.pose = {
        ...mixed, strips: together(this.cloth.map(c => c.at)), bend: curl,
        flame: { h: mixed.flame.h * (0.62 + 0.38 * this.health) * flicker * (1 - Math.max(-0.22, Math.min(0.22, up * 0.012))), tilt: Math.max(-22, Math.min(22, this.lean.at)), eyes: mixed.flame.eyes, ring: Math.max(-70, Math.min(70, -this.lamp.at)) - mixed.lean * 0.4 }
      };
      return this.pose;
    }
  }

  root.LanternMotion = { CLIPS, FEEL, Puppet, sample, sampler, blend };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternMotion;
})(typeof window !== 'undefined' ? window : globalThis);
