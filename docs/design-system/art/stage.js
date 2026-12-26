/* Project Lantern: a short fight that plays by itself, to judge the look in motion. The two Lantern Spirits run, jump,
   dash and swing with the numbers of Movement.asset and Tether.asset, simplified. Needs every other art file first. */
(function (root) {
  'use strict';
  const need = (name, file) => root[name] || (typeof require !== 'undefined' ? require(file) : null);
  const A = need('LanternArt', './lantern-art.js'), B = need('BellArt', './bell-art.js'), P = need('LanternMask', './mask-art.js'), R = need('LanternMaskMotion', './mask-motion.js'), W = need('WorldArt', './world-art.js'), K = need('BellMotion', './bell-motion.js');
  const { C, WHO, glow, dot, line, n } = A;
  const G = 2 * 3.5 / (0.36 * 0.36), JUMP = G * 0.36, STEP = 1 / 120, SCALE = 0.8;
  const HOOKS = [[-8, 6], [0, 5.5], [8, 6]];

  const FIGHT = {
    length: 13.6,
    bell: [[0, 'rest', { from: 0 }], [1, 'slam', { from: 0, to: 3, held: true }], [4.25, 'rest', { from: 3 }], [5.25, 'sweep', { from: 3, to: 12, fast: true }], [7.25, 'rest', { from: 12 }], [8.25, 'toll', { from: 12, gaps: [-90, -130, -115] }], [12.6, 'rest', { from: 0 }]],
    open: [2.55, 3.85],
    wick: { x: 3.2, face: -1, light: 5, does: [[1.22, { go: -0.6 }], [1.95, { jump: 1 }], [2.42, { face: 1, hold: 'bell' }], [3.85, { free: 1 }], [4.3, { go: -0.9 }], [6.0, { face: -1 }], [6.215, { dash: -1 }], [6.7, { go: -1.6 }], [8.7, { go: 0 }], [9.98, { go: -5.25 }], [10.84, { go: -2.9 }], [12.0, { go: 3.2 }], [12.75, { face: -1 }]] },
    reed: { x: 9, face: -1, light: 4, does: [[1.5, { go: 8.2 }], [2.02, { jump: 1, go: 5.5 }], [2.72, { swing: 1 }], [3.05, { swing: 1 }], [3.38, { swing: 1 }], [3.71, { swing: 1 }], [4.35, { go: 4.6 }], [4.62, { jump: 1 }], [4.76, { go: 7.3 }], [5.6, { face: -1 }], [6.13, { jump: 1, go: 5.6 }], [6.4, { hold: 2 }], [7.02, { free: 1, go: 9.6 }], [7.9, { go: 4.9 }], [10.02, { dash: -1 }], [10.46, { hurt: 1 }], [11.04, { dash: -1 }], [11.5, { heal: 1 }], [12.35, { go: 9 }], [13.3, { face: -1 }]] }
  };

  class Actor {
    constructor(who, plan) { this.who = who; this.plan = plan; this.reset(); }
    reset() {
      const p = this.plan;
      Object.assign(this, { x: p.x, y: 0, vx: 0, vy: 0, face: p.face, target: p.x, next: 0, ground: true, dash: 0, busy: 0, clip: 'idle', hold: null, light: p.light, health: 5, slash: null, trail: [], landed: 9, flash: 0 });
      this.puppet = new R.MaskPuppet(this.who);
      for (let i = 0; i < 60; i++) this.puppet.update(1 / 60, 0, 0);
    }
    step(t, dt, fight) {
      while (this.next < this.plan.does.length && t >= this.plan.does[this.next][0]) this.order(this.plan.does[this.next++][1], fight);
      const before = this.ground, faced = this.face;
      if (this.dash > 0) { this.dash -= dt; this.vx = this.dashWay * 22; this.vy = 0; if (this.dash <= 0) { this.vx = this.dashWay * 9; this.target = this.x + this.dashWay * 0.4; } }
      else if (Array.isArray(this.hold)) this.swing(dt);
      else if (this.busy > 0 && this.clip === 'hurt') this.vy -= G * dt;
      else {
        const gap = this.target - this.x, want = Math.abs(gap) < 0.12 ? 0 : Math.sign(gap) * Math.min(9, Math.abs(gap) * 14);
        const most = (want === 0 ? 110 : 95) * dt;
        this.vx += Math.max(-most, Math.min(most, want - this.vx));
        if (Math.abs(want) > 1 && !this.hold) this.face = Math.sign(want);
        this.vy = Math.max(-20, this.vy - G * (this.vy > 0 ? 1 : 1.25) * dt);
      }
      const from = this.y;
      this.x += this.vx * dt; this.y += this.vy * dt;
      const floor = Math.abs(Math.abs(this.x) - 8) < 2.3 && from >= 2.6 - 1e-6 ? 2.6 : 0;
      this.ground = false;
      if (!Array.isArray(this.hold) && this.y <= floor && this.vy <= 0) { this.y = floor; this.vy = 0; this.ground = true; }
      this.landed = this.ground && !before ? 0 : this.landed + dt;
      this.busy -= dt; this.flash -= dt;
      if (this.slash) { this.slash.age += dt; if (this.slash.age > 0.16) this.slash = null; }
      if (this.clip === 'heal' && this.busy <= 0 && this.healing) { this.healing = false; this.health = Math.min(5, this.health + 1); this.light -= 3; }
      let clip = 'idle';
      if (this.busy > 0) clip = this.clip;
      else if (this.dash > 0) clip = 'dash';
      else if (Array.isArray(this.hold)) clip = 'swing';
      else if (!this.ground) clip = this.vy > 0 ? 'jump' : 'fall';
      else if (Math.abs(this.vx) > 1.2) clip = 'run';
      else if (this.landed < 0.14) clip = 'land';
      this.clip = clip;
      this.puppet.flames = this.health;
      if (this.face !== faced) this.puppet.turn();
      this.puppet.play(clip);
      this.puppet.update(dt, this.vx * this.face, this.vy);
      this.trail = this.trail.filter(q => (q.age += dt) < 0.2);
      if (this.dash > 0 && (this.beat = (this.beat || 0) + 1) % 4 === 0) this.trail.push({ x: this.x, y: this.y, face: this.face, pose: this.puppet.pose, age: 0 });
    }
    order(o, fight) {
      if (o.go !== undefined) this.target = o.go;
      if (o.face) this.face = o.face;
      if (o.jump) { this.vy = JUMP; this.ground = false; this.y += 0.001; }
      if (o.dash) { this.dash = 0.16; this.dashWay = this.face = o.dash; this.vy = 0; }
      if (o.swing) { this.puppet.act('attack'); this.slash = { age: 0 }; fight.hit += 1; fight.struck = 0; this.light = Math.min(9, this.light + 1); }
      if (o.hold === 'bell') { this.hold = 'bell'; this.puppet.act('throw'); this.held = 0; }
      else if (o.hold !== undefined) { const h = HOOKS[o.hold]; this.hold = h; this.rope = Math.hypot(this.x - h[0], this.y + 0.62 - h[1]); }
      if (o.free) { this.hold = null; }
      if (o.hurt) { this.puppet.hit(); this.clip = 'hurt'; this.busy = 0.18; this.vx = -this.face * 7; this.vy = 6; this.health -= 1; this.flash = 0.6; this.target = this.x - this.face * 1.1; }
      if (o.heal) { this.clip = 'heal'; this.busy = 0.8; this.healing = true; this.target = this.x; this.vx = 0; }
    }
    swing(dt) {
      const [hx, hy] = this.hold;
      this.vy -= G * 0.62 * dt;
      let dx = this.x + this.vx * dt - hx, dy = this.y + 0.62 + this.vy * dt - hy;
      const d = Math.hypot(dx, dy);
      if (d > this.rope) { dx *= this.rope / d; dy *= this.rope / d; this.vx = (hx + dx - this.x) / dt; this.vy = (hy + dy - 0.62 - this.y) / dt; }
      if (Math.abs(this.vx) > 2) this.face = Math.sign(this.vx);
    }
    hand() { return P.handIn({ who: this.who, pose: this.puppet.pose, x: this.x * 100, y: -this.y * 100, scale: SCALE, flip: this.face < 0 }); }
    draw(time) {
      const at = q => ({ who: this.who, pose: q.pose, x: q.x * 100, y: -q.y * 100, scale: SCALE, flip: q.face < 0 });
      let art = this.trail.map(q => `<g opacity="${n(0.34 * (1 - q.age / 0.2))}">${P.spirit({ ...at(q), glow: 0 })}</g>`).join('');
      art += P.spirit({ ...at({ pose: this.puppet.pose, x: this.x, y: this.y, face: this.face }), glow: 0.3 });
      if (this.landed < 0.24 && this.ground) for (let i = 0; i < 4; i++) { const q = this.landed / 0.24; art += dot(this.x * 100 + (i % 2 ? 1 : -1) * (16 + i * 8 + 34 * q), -this.y * 100 - 5 - 9 * q, 8 * (1 - q) + 2, C.fog, `opacity="${n(0.5 * (1 - q))}"`); }
      if (this.slash) art += B.slash(this.x * 100 + this.face * 14, -this.y * 100 - 62, 0, WHO[this.who].colour, this.face, Math.max(0, 1 - Math.max(0, this.slash.age - 0.06) / 0.1));
      if (this.flash > 0.42) art += glow(this.x * 100, -this.y * 100 - 50, 120, C.white, 0.8 * (this.flash - 0.42) / 0.18);
      return art;
    }
  }

  class Fight {
    constructor() { this.wick = new Actor('wick', FIGHT.wick); this.reed = new Actor('reed', FIGHT.reed); this.restart(); }
    restart() { this.t = 0; this.hit = 0; this.struck = 9; this.puppet = new K.BellPuppet(); this.wick.reset(); this.reed.reset(); this.bellAt(); }
    bellAt() {
      let now = FIGHT.bell[0];
      for (const b of FIGHT.bell) if (this.t >= b[0]) now = b;
      this.bell = K.MOVES[now[1]](this.t - now[0], now[2]);
      this.move = now[1];
      return this.bell;
    }
    advance(seconds) {
      for (let left = seconds; left > 1e-9; left -= STEP) {
        this.t += STEP;
        if (this.t >= FIGHT.length) { this.restart(); continue; }
        this.struck += STEP; this.bellAt();
        this.wick.step(this.t, STEP, this); this.reed.step(this.t, STEP, this);
      }
    }
    goTo(t) { this.restart(); this.advance(t); }
    get share() { return Math.max(0, 0.62 - this.hit * 0.035); }
    // Everything that moves. The room behind it is still, so a page can draw that once.
    draw(l, r) {
      const s = this.bell, open = this.t > FIGHT.open[0] && this.t < FIGHT.open[1];
      let art = '';
      const cx = s.x * 100;
      art += W.chain(cx, -1165, -(s.rim + 3.2) * 100 - 46, 13, C.ink) + W.trolley(cx, -1200);
      art += K.warning(s, l, r);
      const nudge = this.struck < 0.12 ? 5 * Math.sin(this.struck * 90) * (1 - this.struck / 0.12) : 0;
      art += `<g transform="translate(${n(nudge)} 0)">${K.draw(s, { broken: true, open })}</g>`;
      for (const a of [this.wick, this.reed]) if (a.hold) { const h = a.hand(), to = a.hold === 'bell' ? [cx, -(s.rim + 0.8) * 100] : [a.hold[0] * 100, -a.hold[1] * 100]; art += B.thread(h[0], h[1], to[0], to[1], { time: this.t }); }
      art += this.reed.draw(this.t) + this.wick.draw(this.t);
      if (this.struck < 0.12) art += B.spark(this.reed.x * 100 + this.reed.face * 128, -92, 46 * (1 - this.struck / 0.2), C.thread);
      art += W.marker(this.wick.x * 100, -this.wick.y * 100 - 160);
      const k = s.shake ? s.shake * 100 : 0;
      return { art, shake: [Math.sin(this.t * 97) * k * 0.4, Math.cos(this.t * 83) * k] };
    }
    display() { return W.playerHud(34, 26, 'wick', this.wick.health, this.wick.light, 1) + W.playerHud(34, 170, 'reed', this.reed.health, this.reed.light, 0.74) + W.bossBar(960, 96, 720, this.share, 'The Bell'); }
  }

  const VIEW = { l: -1244, t: -1300, w: 2488, h: 1400 };
  function room() {
    const { l, t, w, h } = VIEW, r = l + w, b = t + h;
    return { back: W.backdrop(l, t, r, b) + W.rail(l, r, -1200) + HOOKS.map(q => W.hook(q[0] * 100, -q[1] * 100, { chain: -1190 })).join('') + W.ledge(-800, -260, 400, 40) + W.ledge(800, -260, 400, 40) + W.floor(l, r, 0, 100), front: W.foreground(l, t, r, b) };
  }

  root.LanternStage = { Fight, FIGHT, VIEW, HOOKS, room, Actor };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternStage;
})(typeof window !== 'undefined' ? window : globalThis);
