/* Project Lantern: how the Bell moves. Where it is and when it hurts follows BellPattern.cs and BellSettings.asset
   exactly. Squash, sway, dust and shake are only for show and never change what can be hit.
   Distances are world units with up positive, as in Unity. Needs bell-art.js first. */
(function (root) {
  'use strict';
  const need = (name, file) => root[name] || (typeof require !== 'undefined' ? require(file) : null);
  const A = need('LanternArt', './lantern-art.js'), B = need('BellArt', './bell-art.js');
  const { C, line, group: g, glow, dot, n } = A;

  const T = { hang: 5, half: 1.6, slamWarn: 0.7, raise: 1.5, drop: 0.15, stuck: 1.2, held: 2, rise: 0.4, stuckAt: 0.4, wave: 11, sweepWarn: 0.6, sweep: 20, sweepAt: 0.1, tollWarn: 0.9, rings: 3, spacing: 0.6, ring: 8, reach: 18, snareWarn: 1, snareHold: 4, room: 14 };
  const clamp = v => Math.min(1, Math.max(0, v));
  const smooth = v => { const t = clamp(v); return t * t * (3 - 2 * t); };
  const mix = (a, b, t) => a + (b - a) * clamp(t);
  // Rings like struck metal: starts at 1 and dies away.
  const settle = (t, beats, fade) => (t < 0 ? 0 : Math.cos(t * beats * Math.PI * 2) * Math.exp(-t * fade));

  const MOVES = {
    slam(t, o) {
      const lands = T.slamWarn + T.drop, until = lands + (o.held ? T.held : T.stuck), high = T.hang + T.raise;
      const s = { attack: t < until ? 'slam' : null, length: until + T.rise, hurts: t >= T.slamWarn && t < lands + 0.05, stuck: t >= lands && t < until, sx: 1, sy: 1, waves: [] };
      if (t < T.slamWarn) {
        const q = t / T.slamWarn;
        s.x = mix(o.from, o.to, smooth(q * 1.4)) + 0.12 * q * Math.sin(t * 70); s.rim = mix(T.hang, high, smooth(q)); s.grown = smooth(q * 2.4); s.warn = q;
        s.sy = 1 + 0.05 * smooth(q * 3 - 2); s.sx = 1 - 0.04 * smooth(q * 3 - 2);
      } else if (t < lands) {
        const q = (t - T.slamWarn) / T.drop;
        s.x = o.to; s.rim = mix(high, T.stuckAt, q * q); s.grown = 1; s.warn = 1; s.sy = 1.12; s.sx = 0.93;
      } else {
        const after = t - lands;
        s.x = o.to; s.rim = t < until ? T.stuckAt : mix(T.stuckAt, T.hang, smooth((t - until) / T.rise));
        s.grown = 1 - smooth((after - 0.1) / 0.3); if (s.grown <= 0) s.attack = null;
        s.sy = 1 - 0.13 * settle(after, 5, 13); s.sx = 1 + 0.1 * settle(after, 5, 13);
        s.shake = 0.16 * Math.max(0, 1 - after / 0.28); s.dust = after;
        if (t > until) s.turn = 5 * settle(t - until, 2.2, 5) * Math.sin(clamp((t - until) / 0.1) * 1.57);
        for (const way of [-1, 1]) { const x = o.to + way * (1.2 + T.wave * after); if (Math.abs(x) < T.room) s.waves.push([x, way]); }
      }
      return s;
    },
    sweep(t, o) {
      const speed = T.sweep * (o.fast ? 1.2 : 1), far = o.to, start = -far, way = Math.sign(far), travel = 2 * Math.abs(far) / speed;
      const s = { attack: 'sweep', direction: way, length: T.sweepWarn + travel + T.rise, hurts: t >= T.sweepWarn && t < T.sweepWarn + travel, sx: 1, sy: 1, turn: 0 };
      if (t < T.sweepWarn) {
        const q = t / T.sweepWarn;
        s.x = mix(o.from, start, smooth(q * 1.5)); s.rim = mix(T.hang, T.sweepAt, smooth(q * 2 - 1)); s.grown = smooth(q * 2.4); s.warn = q;
        s.turn = -way * 25 * smooth(q * 2) * (1 - smooth((t - T.sweepWarn + 0.12) / 0.12));
      } else if (s.hurts) {
        s.x = mix(start, far, (t - T.sweepWarn) / travel); s.rim = T.sweepAt; s.grown = 1; s.sx = 1.06; s.sy = 0.96; s.streak = way;
      } else {
        const after = t - T.sweepWarn - travel;
        s.x = far; s.rim = mix(T.sweepAt, T.hang, smooth(after / T.rise)); s.grown = 1 - smooth(after / 0.18); if (s.grown <= 0) s.attack = null;
        s.turn = way * 16 * settle(after, 1.6, 4) * Math.sin(clamp(after / 0.14) * 1.57);
      }
      return s;
    },
    toll(t, o) {
      const s = { attack: 'toll', length: T.tollWarn + (T.rings - 1) * T.spacing + T.reach / T.ring, x: mix(o.from, 0, smooth(t / T.tollWarn)), rim: T.hang, sx: 1, sy: 1, turn: 0, rings: [] };
      const last = T.tollWarn + (T.rings - 1) * T.spacing;
      s.grown = t < last ? smooth(t / T.tollWarn * 1.3) : 1 - smooth((t - last - 0.15) / 0.5); if (s.grown <= 0) s.attack = null;
      for (let i = 0; i < T.rings; i++) {
        const since = t - T.tollWarn - i * T.spacing, r = T.ring * since;
        if (r >= 0 && r <= T.reach) s.rings.push([r, o.gaps[i]]);
        // Each ring leaves with a strike of the Clapper: the Bell swells, then hums.
        if (since > -0.08 && since < T.spacing) { s.sx += 0.09 * settle(since, 7, 9); s.sy -= 0.05 * settle(since, 7, 9); s.strike = i % 2 ? 1 : -1; s.struck = since; }
      }
      return s;
    },
    snare(t, o) {
      return { attack: 'snare', length: T.snareWarn + T.snareHold, x: o.from, rim: T.hang, grown: smooth(t / 0.4) * (0.88 + 0.12 * Math.sin(t * 4)), sx: 1, sy: 1, marked: t < T.snareWarn ? t / T.snareWarn : null, holding: t >= T.snareWarn, left: 3 - Math.min(3, Math.floor(Math.max(0, t - T.snareWarn - 1.1) / 0.34)) };
    },
    rest(t, o) { return { attack: null, length: Infinity, x: o.from, rim: T.hang + 0.05 * Math.sin(t * 1.9), sx: 1, sy: 1, turn: 0.9 * Math.sin(t * 1.3) }; },
    // The Clapper breaks: the fight holds its breath for a second while the lips split.
    shatter(t, o) { return { attack: null, length: 1, x: o.from + 0.1 * settle(t, 9, 4), rim: T.hang, turn: 6 * settle(t, 3, 3.4), sx: 1 + 0.06 * settle(t, 8, 7), sy: 1, broken: t > 0.06, burst: t, shake: 0.12 * Math.max(0, 1 - t / 0.3) }; },
    // Beaten: the light goes home, the eyes close and it hangs crooked.
    beaten(t, o) { const q = smooth((t - 0.5) / 1.2); return { attack: null, length: 3, x: o.from, rim: mix(o.rim ?? T.hang, T.stuckAt + 0.25, clamp((t - 0.35) / 0.3) ** 2), turn: 11 * q + 5 * settle(t - 0.65, 2, 3.6), broken: true, open: t < 1.4, defeated: t > 1.4, sx: 1, sy: 1 - 0.1 * settle(t - 0.65, 5, 12), light: t, shake: 0.14 * (t > 0.65 ? Math.max(0, 1 - (t - 0.65) / 0.3) : 0) }; }
  };

  /** The Clapper hangs loose: it lags behind the Bell and swings on. */
  class BellPuppet {
    constructor() { this.angle = 0; this.speed = 0; this.x = null; }
    update(dt, s) {
      const moved = this.x === null || dt <= 0 ? 0 : (s.x - this.x) / dt;
      this.x = s.x;
      let target = Math.max(-34, Math.min(34, moved * 2.4)) - (s.turn || 0);
      if (s.strike && s.struck < 0.14) target = s.strike * 34;
      const w = Math.PI * 2 * 1.5, steps = Math.max(1, Math.ceil(dt / 0.008)), h = dt / steps;
      for (let i = 0; i < steps; i++) { this.speed += (w * w * (target - this.angle) - 2 * 0.13 * w * this.speed) * h; this.angle += this.speed * h; }
      return this.angle;
    }
  }

  // Draws one moment. Everything here is in art units: 100 to a world unit, up is negative.
  function draw(s, o) {
    o = o || {};
    const cx = s.x * 100, cy = -(s.rim + T.half) * 100, broken = s.broken ?? o.broken;
    let art = '';
    if (s.streak) for (let i = 0; i < 7; i++) art += line(`M${n(cx - s.streak * 130)} ${n(cy - 130 + i * 42)}h${-s.streak * (150 + (i * 67) % 130)}`, i % 2 ? C.sweep : C.white, i % 2 ? 7 : 3, `opacity="${i % 2 ? 0.45 : 0.5}"`);
    art += g(B.bell({ attack: s.attack, grown: s.grown, direction: s.direction, awake: o.awake !== false, broken, open: s.open ?? o.open, defeated: s.defeated, swing: o.swing }), `translate(${n(cx)} ${n(cy + 160)}) rotate(${n(s.turn || 0)} 0 -320) scale(${n(s.sx)} ${n(s.sy)}) translate(0 -160)`);
    // Stuck: the floor breaks up round the lip, so the Bell sits in it. The slabs drop back as it leaves.
    const sunk = s.stuck ? Math.min(1, s.dust / 0.05) : s.dust !== undefined ? clamp(1 - (s.rim - T.stuckAt) / 0.9) : 0;
    if (sunk > 0) art += [[-150, 34, -24, 56], [-104, 46, 13, 60], [-52, 40, -8, 58], [4, 45, 9, 62], [58, 38, -11, 56], [108, 47, 16, 58], [154, 32, 26, 52]].map(([q, h, a, w]) => g(`<path d="M${-w / 2} 8L${-w / 2 + 6} ${-h}L${w / 2 - 4} ${-h + 7}L${w / 2} 8Z" fill="${C.ink}"/><path d="M${-w / 2 + 6} ${-h + 1}L${w / 2 - 4} ${-h + 8}" stroke="${C.edge}" stroke-width="3.4" stroke-linecap="round"/>`, `translate(${n(cx + q)} ${n((1 - sunk) * 60)}) rotate(${a})`)).join('');
    if (s.dust !== undefined && s.dust < 0.6) {
      const q = s.dust / 0.6;
      for (let i = 0; i < 9; i++) { const way = i % 2 ? 1 : -1, reach = 120 + (40 + i * 26) * Math.sqrt(q); art += dot(cx + way * reach, -8 - (12 + i * 9) * Math.sqrt(q), (26 - i * 1.4) * (0.5 + q * 0.7), C.fog, `opacity="${n(0.42 * (1 - q))}"`); }
    }
    if (s.burst !== undefined && s.burst < 0.8) {
      const q = s.burst / 0.8;
      art += glow(cx, cy + 200, 240 * (0.5 + q), C.thread, 0.8 * (1 - q));
      for (let i = 0; i < 9; i++) { const a = i * 40 + 12, d = 60 + 380 * q; art += g(`<path d="M-10 -8L12 -5L6 11L-9 7Z" fill="${i % 3 ? C.bronze : C.bronzeLight}" stroke="${C.ink}" stroke-width="3"/>`, `translate(${n(cx + Math.sin(a) * d)} ${n(cy + 200 + Math.cos(a) * d * 0.7 + 420 * q * q)}) rotate(${n(a * 9 + q * 500)}) scale(${n(1.5 - q)})`); }
    }
    if (s.light > 0.6 && s.light < 2.9) {
      const q = (s.light - 0.6) / 2.3;
      for (let i = 0; i < 11; i++) { const r = clamp(q * 1.5 - i * 0.045); if (r > 0 && r < 1) { const x = cx + Math.sin(i * 2.4 + r * 5) * 60 * (1 - r * 0.4), y = cy + 80 - r * 640; art += glow(x, y, 40, C.thread, 0.8 * (1 - r)) + dot(x, y, 8 * (1 - r) + 2, C.threadCore); } }
    }
    (s.waves || []).forEach(([x, way]) => { art += B.wave(x * 100, 0, way, 60, 50); });
    (s.rings || []).forEach(([r, gap]) => { if (r > 0.3) art += B.ring(cx, -(T.hang + T.half) * 100, r * 100, -gap, 50, 0); });
    return art;
  }

  // Warnings go behind the players, so nobody is hidden by one.
  function warning(s, l, r) {
    if (s.warn === undefined) return '';
    return s.attack === 'slam' ? B.warnSlam(s.x * 100, l, r, s.warn) : B.warnSweep(l, r, s.direction, s.warn, s.warn * 0.6);
  }

  root.BellMotion = { T, MOVES, BellPuppet, draw, warning, settle, smooth };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.BellMotion;
})(typeof window !== 'undefined' ? window : globalThis);
