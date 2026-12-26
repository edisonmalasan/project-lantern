// Project Lantern: how the painted Gulp and Crumb move. All poses and times are the data in GULP and CRUMB; the two puppets below only play them.
// Places are in Blocks, right and up from the middle of the feet, for a figure that looks to the right. Turns are in degrees, clockwise. Times are in seconds and are the rules' own (gulp-crumb-moves.md says which).
// A part is only moved, turned and sized, never slanted, so that Unity can do the same. gulp-crumb.mjs writes this data to moves.json.
const TAU = Math.PI * 2, clamp = (v, a = 0, b = 1) => v < a ? a : v > b ? b : v, ease = t => { t = clamp(t); return t * t * (3 - 2 * t); }, mix = (a, b, t) => a + (b - a) * t, px = v => +(v / 77).toFixed(4);
export const spring = (s, target, beats, loose, dt) => { const w = TAU * beats, n = Math.max(1, Math.ceil(dt / .008)), h = dt / n; for (let i = 0; i < n; i++) { s.speed += (w * w * (target - s.at) - 2 * loose * w * s.speed) * h; s.at += s.speed * h; } };
const between = (a, b, t) => { const to = {}; for (const k of Object.keys(b)) if (k !== 'time') to[k] = typeof b[k] === 'number' ? mix(a[k] ?? b[k], b[k], t) : t < .5 ? a[k] ?? b[k] : b[k]; return to; };
/** The pose of a move at a time. steady: evenly from key to key; otherwise it starts and stops softly. */
export function pose(move, at) { const { keys, seconds, loop, steady } = move, t = loop ? (at % seconds + seconds) % seconds : clamp(at, 0, seconds); let i = 0; while (i < keys.length - 2 && t >= keys[i + 1].time) i++; const a = keys[i], b = keys[i + 1] ?? a, k = b === a ? 0 : clamp((t - a.time) / (b.time - a.time)); return between(a, b, steady ? k : ease(k)); }

// ---------------------------------------------------------------- The Gulp
const G = (time, wide, high, turn = 0, rim = 0, under = 0) => ({ time, wide, high, turn, rim, under });
export const GULP = {
  // Passed by the Art Director. garden: what it ate, in front of the jelly. gate: its three pieces; leaf and tall post hang at the same place.
  places: { eyeA: [px(33), px(30)], eyeB: [px(39), px(23)], garden: { flowers: [px(-6), px(9)], gate: [px(-5), px(12)], wall: [px(-6), px(9)], hive: [px(-6), px(9)], lamp: [px(-6), px(9)], bag: [px(-6), px(9)] }, gatePost: +((334 - 210.5) * .9 / 421).toFixed(4), gateMiddles: { post: .344, short: -.34, shut: .17 } },
  // wide, high: the size of the jelly, from its foot. turn: the whole Gulp, round the middle of its foot. rim: the edge that warns. under: the underside that hurts.
  moves: [
    { name: 'calm', loop: true, seconds: 1.8, eyes: 'wander', keys: [G(0, 1, 1), G(.9, 1.025, .965), G(1.8, 1, 1)] },
    { name: 'air', share: true, seconds: 1, eyes: 'front', keys: [G(0, .88, 1.14), G(.5, 1.02, .98), G(1, .93, 1.09)] },
    { name: 'ground', loop: false, seconds: .3, eyes: 'front', keys: [G(0, 1.2, .8), G(.14, .95, 1.06), G(.22, 1.06, .93), G(.3, 1.1, .88)] },
    { name: 'warning', seconds: .6, eyes: 'narrow', keys: [G(0, 1.05, .95), G(.06, 1.12, .86, 0, 1), G(.3, 1.34, .52, 0, 1), G(.38, 1.31, .55, 0, 1), G(.46, 1.35, .5, 0, 1), G(.54, 1.32, .54, 0, 1), G(.6, 1.38, .47, 0, 1)] },
    { name: 'leap', share: true, seconds: 1, eyes: 'narrow', keys: [G(0, .8, 1.24, 8), G(.3, .92, 1.1, 5), G(.499, 1.02, .98, 0), G(.5, 1.02, .98, 0, 0, 1), G(.75, .97, 1.05, -3, 0, 1), G(1, .92, 1.1, 0, 0, 1)] },
    { name: 'rest', seconds: 1.2, eyes: 'dizzy', keys: [G(0, 1.36, .6, 0, 0, 1), G(.05, 1.34, .62, 0, 0, 0), G(.2, .9, 1.13, -4), G(.36, 1.14, .85, 4), G(.52, .94, 1.07, -3), G(.68, 1.08, .92, 2.5), G(.84, .97, 1.03, -1.5), G(1, 1.03, .97, 1), G(1.2, 1, 1)] },
    { name: 'hurtAhead', seconds: .4, eyes: 'shut', keys: [G(0, .8, 1.06, -11), G(.12, 1.13, .88, 7), G(.24, .95, 1.05, -3), G(.4, 1, 1)] },
    { name: 'hurtBehind', seconds: .4, eyes: 'shut', keys: [G(0, .8, 1.06, 11), G(.12, 1.13, .88, -7), G(.24, .95, 1.05, 3), G(.4, 1, 1)] },
    { name: 'hurtAbove', seconds: .4, eyes: 'shut', keys: [G(0, 1.26, .66), G(.12, .9, 1.12), G(.24, 1.06, .94), G(.4, 1, 1)] },
    { name: 'blocked', seconds: .25, eyes: 'narrow', keys: [G(0, .97, 1.02, -2), G(.1, 1.02, .98, 1), G(.25, 1, 1)] },
    { name: 'held', loop: true, seconds: .5, eyes: 'wide', keys: [G(0, .86, 1.15, -5), G(.25, .9, 1.1, 5), G(.5, .86, 1.15, -5)] },
    { name: 'beaten', seconds: .22, eyes: 'wide', keys: [G(0, .85, 1.2), G(.1, 1.45, .5), G(.22, 1.9, .06)] }
  ],
  feel: {
    follow: { beats: 2.2, loose: .32 },              // What it ate follows the jelly: half a beat late, and swings on. The same for its height and its turn.
    wind: 1.6, most: 16,                             // Degrees it leans back for each Block a second across, and never more.
    kick: { hurtAhead: -210, hurtBehind: 210, hurtAbove: 60, blocked: 0, ground: 40, rest: 120, beaten: 90 }, // A push on its turn, in degrees a second, when the move begins.
    eyes: { beats: 5, loose: .5 },
    flatter: { wide: .18, low: .28 },                // With all its health lost it would be this much wider and lower; with half of it lost, half as much. For good: jelly runs out.
    blend: .05,                                      // Seconds from one move into the next.
    gate: { shuts: .35, goesOver: .12, high: .35, opens: .22, rattle: 9, rattles: 26, rattleFor: .25 },
    hive: { warning: .6, apart: .2, shakes: 14, shake: 4.5 },
    beaten: { falls: .22, swings: 34, drops: 7, sinks: .25, fades: 1.2, blades: 5 }, // What it ate falls, lies there, sinks this far into the ground while grass springs up over it, and is clear over the last seconds.
    beatenHold: 6, beatenFade: 2, lampFade: 1.5,     // Seconds since it was beaten: until it sinks, how long that takes, and how long a lamp post's light still lasts.
    lamp: { reach: 4 }
  },
  // Offsets of the two eyes in Blocks, their height and their width. wander and dizzy go round by themselves, each eye at its own pace.
  eyes: { wander: { far: [px(4.5), px(3.5)], beats: [[.34, .23], [.27, .41]], high: 1, wide: 1 }, front: { at: [px(4), 0], high: .95, wide: 1 }, narrow: { at: [px(4), px(-1)], high: .55, wide: 1.15 }, dizzy: { far: [px(4), px(4)], beats: [[1.7, 1.7], [-1.9, -1.9]], high: 1.1, wide: 1.1 }, shut: { at: [px(-2), 0], high: .2, wide: 1.5 }, wide: { at: [0, px(2)], high: 1.3, wide: 1.3 }, back: { at: [px(-9), px(3)], high: 1.25, wide: 1.2 } }
};
const byName = list => Object.fromEntries(list.moves.map(m => [m.name, m]));
export class GulpPuppet {
  /** ate: flowers, gate, wall, hive, lamp or bag. guards: the side of its gate, 1 is right. */
  constructor(ate, { faces = 1, guards = faces } = {}) { Object.assign(this, { ate, faces, guards, lost: 0, time: 0, since: 0, turning: 0, shut: 0, over: null, rattled: 9, buzzed: 9, gone: false, look: null, now: byName(GULP).calm, seconds: 1.8, was: null, moves: byName(GULP) }); const [x, y] = GULP.places.garden[ate]; this.g = { y: { at: y, speed: 0 }, turn: { at: 0, speed: 0 } }; this.home = [x, y]; this.e = [0, 1].map(() => ({ x: { at: 0, speed: 0 }, y: { at: 0, speed: 0 }, high: 1, wide: 1 })); }
  /** seconds: how long the flight takes, for air and leap. look: other eyes than the move's own. */
  play(name, { seconds, look = null } = {}) { this.was = this.body(); this.now = this.moves[name]; this.since = 0; this.seconds = seconds ?? this.now.seconds; this.look = look; const k = GULP.feel.kick[name]; if (k) this.g.turn.speed += k * (name.startsWith('hurt') || name === 'rest' ? 1 : this.guards * this.faces); }
  /** lost: how much of its health is gone after this hit, from 0 to 1. */
  hurt(side, lost) { this.lost = clamp(lost); this.play({ ahead: 'hurtAhead', behind: 'hurtBehind', above: 'hurtAbove' }[side]); if (this.ate === 'hive') this.buzzed = 0; }
  blocked() { this.play('blocked'); this.rattled = 0; }
  body() { const m = this.now, p = pose(m, m.share ? this.since / this.seconds : this.since), F = GULP.feel, k = this.was ? clamp(this.since / F.blend) : 1, q = k < 1 ? { ...between(this.was, p, ease(k)), rim: p.rim, under: p.under } : p; return q; }
  /** ahead: Blocks a second towards where it faces. up: upwards. turning: how long its gate has been turning (GardenGate), 0 if it is not. */
  update(dt, { ahead = 0, turning = 0, guards = this.guards } = {}) {
    this.time += dt; this.since += dt; this.rattled += dt; this.buzzed += dt; const F = GULP.feel, b = this.body(), flat = 1 - F.flatter.low * this.lost;
    spring(this.g.y, this.home[1] * b.high * flat, F.follow.beats, F.follow.loose, dt); spring(this.g.turn, clamp(-ahead * F.wind, -F.most, F.most), F.follow.beats, F.follow.loose, dt);
    const L = GULP.eyes[this.look ?? this.now.eyes]; this.e.forEach((e, i) => { const [x, y] = L.at ?? L.far.map((far, k) => far * Math.sin(TAU * this.time * L.beats[i][k] + k * 1.6 + i)); spring(e.x, x, F.eyes.beats, F.eyes.loose, dt); spring(e.y, y, F.eyes.beats, F.eyes.loose, dt); e.high += (L.high - e.high) * Math.min(1, dt * 18); e.wide += (L.wide - e.wide) * Math.min(1, dt * 18); });
    // The gate: it shuts against its tall post, which stays on the old side as long as that side still guards. Then it goes over, and opens again.
    const g = F.gate; if (guards !== this.guards) { this.guards = guards; this.over = 0; this.shut = 1; } else if (this.over !== null && (this.over += dt) >= g.goesOver) this.over = null;
    if (this.over === null) this.shut = clamp(this.shut + (turning > 0 ? dt / g.shuts : -dt / g.opens));
  }
  /** What is to be drawn, from back to front: part, place, turn, size, and how much of it. All of it turns round the foot by `turn`. */
  parts() {
    const b = this.body(), F = GULP.feel, P = GULP.places, flat = 1 - F.flatter.low * this.lost, broad = 1 + F.flatter.wide * this.lost, w = b.wide * broad, h = b.high * flat, list = [], add = (part, x, y, more = {}) => list.push({ part, x, y, turn: 0, wide: 1, high: 1, much: 1, ...more });
    if (this.now.name === 'beaten' && this.since >= this.now.seconds) this.gone = true;
    if (!this.gone) { if (b.rim) add('glow', 0, 0, { wide: w, high: h, much: b.rim * .8, danger: true }); add('jelly', 0, 0, { wide: w, high: h }); if (b.rim) { add('rim', 0, 0, { wide: w, high: h, much: b.rim, danger: true }); add('pale', 0, 0, { wide: w, high: h, much: b.rim * (.55 + .45 * Math.cos(TAU * this.since / .15)) }); } }
    if (!this.gone) for (const [i, n] of ['eyeA', 'eyeB'].entries()) { const e = this.e[i], [x, y] = P[n]; add(n, (x + e.x.at) * w, (y + e.y.at) * h, { high: e.high, wide: e.wide }); }
    const left = this.gone || this.now.name === 'beaten', end = left ? this.since - F.beatenHold : -1, sunk = F.beaten.sinks * ease(end / F.beatenFade), seen = left ? clamp((F.beatenFade - end) / F.beaten.fades) : 1, x = this.home[0] * (left ? 1 : w), y = left ? this.g.y.at * clamp(1 - this.since / F.beaten.falls) : this.g.y.at, buzz = this.buzzed < F.hive.warning + 2 * F.hive.apart ? F.hive.shake * Math.sin(TAU * F.hive.shakes * this.buzzed) : 0, turn = (left ? this.g.turn.at * clamp(1 - this.since / .3) : this.g.turn.at) + (this.ate === 'hive' ? buzz : 0);
    if (this.ate !== 'gate') add(this.ate, x, y, { turn });
    else { const s = this.guards * this.faces, r = this.rattled < F.gate.rattleFor ? F.gate.rattle * Math.sin(TAU * F.gate.rattles * this.rattled) * (1 - this.rattled / F.gate.rattleFor) : 0, k = this.over === null ? 1 : ease(this.over / F.gate.goesOver), across = 2 * k - 1, up = this.over === null ? 0 : F.gate.high * Math.sin(Math.PI * k), swing = left ? .5 + .5 * Math.cos(this.since * 5) * Math.exp(-this.since * .9) : 1 - ease(this.shut) * .92, t = turn * Math.PI / 180, at = X => [x + s * X * Math.cos(t) * 1, y + up - s * X * Math.sin(t)];
      const m = P.gateMiddles, post = m.post * across - (m.post - P.gatePost), end = left ? 0 : mix(0, (m.post - m.shut) * across - m.short, ease(this.shut)), [a, c] = at(end), [d, f] = at(post); add('short', a, c, { turn, wide: s }); add('leaf', d, f, { turn, wide: s * Math.max(.06, swing) }); add('post', d, f, { turn: turn + r, wide: s }); }
    if (!this.gone) { if (b.under) for (const n of ['underInk', 'under', 'underPale']) add(n, 0, 0, { wide: w, high: h, much: b.under, danger: n === 'under' }); }
    for (const l of list) if (['short', 'leaf', 'post', this.ate].includes(l.part)) { l.y -= sunk; l.much *= seen; }
    // ground: nothing is drawn below it. grass: how far the blades over what it left behind have come up; they are drawn by code. light: what is left of a lamp post's.
    return { turn: b.turn, faces: this.faces, list: seen > 0 ? list : [], ground: left, grass: end > 0 ? Math.sin(Math.PI * .5 * clamp(end / .5)) * (1 - ease((end - F.beatenFade + .7) / .7)) : 0, light: left ? clamp(1 - this.since / F.lampFade) : 1 };
  }
}

// ---------------------------------------------------------------- Crumb
const C = (time, arm, o = {}) => ({ time, arm, head: 0, lean: 0, up: 0, high: 1, awake: 1, bun: 0, ...o }), dark = { awake: 0 };
export const CRUMB = {
  // arm: 0 is level, 90 hangs down. bun: how much of it is there; it lies level at the hand. awake: 0 is dark wood, 1 is lit. up: the body over the ground, the feet stay.
  moves: [
    { name: 'stopped', loop: true, seconds: 4, keys: [C(0, 40, { head: 9, ...dark }), C(4, 40, { head: 9, ...dark })] },
    { name: 'knock', loop: true, seconds: 4, keys: [C(0, 0, { head: 8, lean: 2, ...dark }), C(.15, -24, { head: 9, lean: .5, ...dark }), C(.3, 0, { head: 8, lean: 2, ...dark }), C(.45, -24, { head: 9, lean: .5, ...dark }), C(.6, 0, { head: 8, lean: 2, ...dark }), C(1.1, 40, { head: 9, ...dark }), C(3.75, 40, { head: 9, ...dark }), C(3.87, -24, { head: 9, lean: .5, ...dark }), C(4, 0, { head: 8, lean: 2, ...dark })] },
    { name: 'wake', seconds: .9, keys: [C(0, 40, { head: 9, ...dark }), C(.2, 40, { head: 11, up: -.012, high: .985, awake: .4 }), C(.42, 14, { head: -7, up: .01, high: 1.015 }), C(.56, 24, { head: 5 }), C(.7, 20, { head: -3 }), C(.9, 30)] },
    { name: 'offerInPocket', seconds: .5, stays: true, bunAt: [px(12), px(-8)], keys: [C(0, 30), C(.15, 38, { head: 4, bun: .4 }), C(.32, 44, { head: 7, lean: 1, bun: 1 }), C(.5, 44, { head: 5, bun: 1 })] },
    { name: 'offer', seconds: .5, stays: true, bunAt: [px(18), px(3)], keys: [C(0, 44, { bun: 1, head: 5 }), C(.3, -5, { head: -2, lean: 4, bun: 1 }), C(.5, 0, { lean: 3, head: 2, bun: 1 })] },
    { name: 'stand', loop: true, seconds: 2.4, keys: [C(0, 38), C(1.2, 35, { head: 1.6, up: -.006, high: .992 }), C(2.4, 38)] },
    { name: 'talk', loop: true, seconds: 1.6, keys: [C(0, 30), C(.25, -12, { head: -4 }), C(.5, 4, { head: 3 }), C(.75, -8, { head: -2 }), C(1.05, 26, { head: 4 }), C(1.6, 30)] },
    { name: 'walk', loop: true, seconds: .25, feet: 'run', keys: [C(0, 20, { lean: 6, up: 0, head: -1 }), C(.0625, 30, { lean: 7, up: .035, head: 1 }), C(.125, 36, { lean: 6, up: 0, head: -1 }), C(.1875, 28, { lean: 7, up: .035, head: 1 }), C(.25, 20, { lean: 6, up: 0, head: -1 })] },
    { name: 'climb', loop: true, seconds: .5, feet: 'climb', keys: [C(0, -62, { head: -9, lean: -2 }), C(.25, -20, { head: -6, lean: 2 }), C(.5, -62, { head: -9, lean: -2 })] },
    { name: 'drop', seconds: .25, stays: true, feet: 'hang', keys: [C(0, 10, { head: 4 }), C(.12, -38, { head: -8, high: 1.02 }), C(.25, -34, { head: -6, high: 1.02 })] },
    { name: 'arrive', seconds: .3, keys: [C(0, 30, { lean: -4, high: .95, head: 6 }), C(.14, 40, { lean: 1.5, high: 1.02, head: -3 }), C(.3, 38)] },
    { name: 'turn', seconds: .16, narrow: .55, keys: [C(0, 38), C(.08, 44, { head: 4 }), C(.16, 38)] }
  ],
  feel: { bun: .3, hat: { beats: 3, loose: .34, wind: 1.1, most: 9 }, blend: .08, darkWood: .5, stride: .14, contact: .07, lift: .07, together: .35, gather: .08, hang: .05, pocket: { arm: [-30, 44], wide: 1, high: 2 }, step: .25, knocks: [0, .3, .6], every: 4 }
};
export class CrumbPuppet {
  constructor(rig) { Object.assign(this, { rig, faces: 1, since: 0, time: 0, walked: 0, was: null, moves: byName(CRUMB), hat: { at: 0, speed: 0 } }); this.now = this.moves.stopped; }
  play(name) { if (this.now.name === name) return; this.was = this.body(); this.wasBun = this.now.bunAt ?? this.wasBun; this.now = this.moves[name]; this.since = 0; }
  body() { const p = pose(this.now, this.since), k = this.was ? clamp(this.since / CRUMB.feel.blend) : 1; return k < 1 ? between(this.was, p, ease(k)) : p; }
  /** ahead: Blocks a second. The feet go by the way it has gone, so that no shoe slides. */
  update(dt, { ahead = 0 } = {}) { this.time += dt; this.since += dt; const G = CRUMB.feel; this.near = clamp((this.near ?? 0) + (this.now.feet === 'run' ? dt : -dt) / G.gather); this.walked += Math.abs(ahead) * dt; const F = CRUMB.feel.hat; spring(this.hat, clamp(-ahead * F.wind, -F.most, F.most), F.beats, F.loose, dt); }
  /** Where a shoe is, from its place at rest: ahead, up. It stands for `contact` of its step and goes back as fast as the ground does. */
  static foot(kind, i, walked, since) { const F = CRUMB.feel; if (kind === 'run') { const speed = 1 / F.step, stands = F.contact / F.step, t = ((walked + i * .5) % 1 + 1) % 1; if (t < stands) return [F.stride - t / stands * F.contact * speed, 0, 0]; const k = (t - stands) / (1 - stands); return [mix(F.stride - F.contact * speed, F.stride, ease(k)), F.lift * Math.sin(Math.PI * k), 17 * Math.sin(TAU * k)]; } if (kind === 'climb') return [0, F.lift * .5 * (1 + Math.sin(TAU * (since / .5 + i * .5))), 0]; if (kind === 'hang') return [i ? .02 : -.02, -F.hang * .4 * i, 16 - i * 8]; return [0, 0, 0]; }
  parts() {
    const b = this.body(), R = this.rig, F = CRUMB.feel, list = [], lit = mix(F.darkWood, 1, b.awake), add = (part, x, y, more = {}) => list.push({ part, x, y, turn: 0, wide: 1, high: 1, much: 1, lit: 1, ...more }), t = b.lean * Math.PI / 180, up = ([x, y]) => { y = y * b.high; return [x * Math.cos(t) + y * Math.sin(t), y * Math.cos(t) - x * Math.sin(t) + b.up]; };
    const [ax, ay] = up(R.elbow); add('arm', ax, ay, { turn: b.arm });
    for (const [i, n] of ['shoeA', 'shoeB'].entries()) { const [x, y, turn] = CrumbPuppet.foot(this.now.feet, i, this.walked, this.since); const mid = (R.shoeA[0] + R.shoeB[0]) / 2; add(n, mix(R[n][0], mid + (R[n][0] - mid) * F.together, ease(this.near ?? 0)) + x, y, { turn }); }
    add('body', 0, b.up, { turn: b.lean, high: b.high }); const [hx, hy] = up(R.neck); add('head', hx, hy, { turn: b.head + b.lean * .4 + this.hat.at, lit });
    if (b.bun > .02) { const to = this.now.bunAt ?? this.wasBun ?? [0, 0], was = this.wasBun ?? to, k = ease(this.since / CRUMB.feel.bun), x = mix(was[0], to[0], k), y = mix(was[1], to[1], k); add('bun', ax + x, ay + y, { wide: b.bun, high: b.bun }); }
    const n = this.now.narrow ? 1 - (1 - this.now.narrow) * Math.sin(Math.PI * clamp(this.since / this.now.seconds)) : 1; return { turn: 0, faces: this.faces, narrow: n, list };
  }
}
