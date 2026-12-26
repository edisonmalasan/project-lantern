/* Project Lantern: small pieces that put the drawings on a page. Loaded after every other art file. */
(function (root) {
  'use strict';
  const A = root.LanternArt, B = root.BellArt, P = root.LanternMask, R = root.LanternMaskMotion, W = root.WorldArt, K = root.BellMotion, S = root.LanternStage;
  const quiet = root.matchMedia ? root.matchMedia('(prefers-reduced-motion: reduce)') : { matches: false, addEventListener() {} };
  const el = (tag, cls, html) => { const e = document.createElement(tag); if (cls) e.className = cls; if (html !== undefined) e.innerHTML = html; return e; };
  const svg = (box, inner, cls) => `<svg class="${cls || 'ln-art'}" viewBox="${box.join(' ')}" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">${inner}</svg>`;

  /** Runs step(seconds) and draw() while the element can be seen. With reduced motion it draws once and waits. */
  function live(host, step, draw, o) {
    o = o || {};
    const state = { speed: 1, playing: !quiet.matches, seen: true, last: 0, frame: 0 };
    const tick = now => {
      state.frame = 0;
      if (!state.playing || !state.seen) return;
      const dt = Math.min(0.05, (now - (state.last || now)) / 1000);
      state.last = now;
      step(dt * state.speed); draw();
      state.frame = requestAnimationFrame(tick);
    };
    const go = () => { if (!state.frame && state.playing && state.seen) { state.last = 0; state.frame = requestAnimationFrame(tick); } };
    state.play = on => { state.playing = on; go(); if (o.onPlay) o.onPlay(on); };
    quiet.addEventListener('change', () => { if (quiet.matches && o.rest) o.rest(); state.play(!quiet.matches); draw(); });
    if (root.IntersectionObserver) new IntersectionObserver(e => { state.seen = e[e.length - 1].isIntersecting; go(); }).observe(host);
    if (quiet.matches && o.rest) o.rest();
    draw(); go();
    return state;
  }

  // What each move feels like in the game: how long it lasts and how fast the player is going.
  const SHOW = {
    idle: { for: 2.4, v: () => [0, 0] }, run: { for: 1.76, v: () => [9, 0] }, turn: { for: 0.7, v: t => [t < 0.1 ? -9 + 180 * t : 9, 0], then: 'run', at: 0.1 },
    jump: { for: 0.8, v: t => [5, 19.4 - 54 * t], then: 'fall', at: 0.36 }, fall: { for: 0.7, v: t => [3, Math.max(-20, -54 * t)] }, land: { for: 0.7, v: t => [0, t < 0.02 ? -18 : 0], then: 'idle', at: 0.14 },
    dash: { for: 0.7, v: t => [t < 0.16 ? 22 : 0, 0], then: 'idle', at: 0.16 }, attack: { for: 0.8, v: () => [0, 0], then: 'idle', at: 0.33, slash: 0 }, upswing: { for: 0.8, v: () => [0, 0], then: 'idle', at: 0.33, slash: -90 }, downhit: { for: 0.7, v: t => [2, t < 0.1 ? -9 : 11 - 54 * (t - 0.1)], then: 'fall', at: 0.33, slash: 90 },
    gap: { for: 1.2, v: () => [5, 0], roof: 125 },
    swing: { for: 2.4, v: t => [7 * Math.cos(t * 5.2), -4 * Math.sin(t * 10.4)] }, throw: { for: 0.8, v: () => [0, 0], then: 'idle', at: 0.18 }, heal: { for: 1.4, v: () => [0, 0], then: 'idle', at: 0.8 }, hurt: { for: 0.8, v: t => [t < 0.18 ? -8 : 0, t < 0.18 ? 5 : 0], then: 'idle', at: 0.18 }
  };

  /** One Lantern Spirit playing one move again and again. Options: who, move, scale, box. */
  function Spirit(host, o) {
    o = Object.assign({ who: 'wick', move: 'idle', box: [-130, -250, 260, 270] }, o);
    let puppet = new R.MaskPuppet(o.who), pose, time = 0;
    const show = () => SHOW[o.move];
    const begin = () => { time = 0; puppet.play(o.move, true); };
    const wake = () => { for (let i = 0; i < 50; i++) puppet.update(1 / 60, ...show().v(0), show().roof); begin(); };
    wake();
    const step = dt => {
      time += dt;
      if (time >= show().for) { if (puppet.clips[o.move].loop) time -= show().for; else begin(); }
      if (show().then && time >= show().at) puppet.play(show().then);
      pose = puppet.update(dt, ...show().v(time), show().roof);
    };
    const draw = () => {
      let art = `<ellipse cx="0" cy="4" rx="40" ry="5" fill="#080c14" opacity=".35"/>` + P.spirit({ who: o.who, pose, weapon: o.weapon });
      if (show().roof) art += `<path d="M-140 -${show().roof}H140V-260H-140Z" fill="${A.C.ink}"/>`;
      if (show().slash !== undefined && time < 0.16) art += B.slash(12, -68, show().slash, A.WHO[o.who].colour, 1, Math.max(0, 1 - Math.max(0, time - 0.06) / 0.1));
      host.innerHTML = svg(o.box, art);
    };
    const run = live(host, step, draw, { rest() { begin(); for (let t = 0; t < (show().rest ?? 0.09); t += 0.01) step(0.01); } });
    return { set(change) { const other = change.who && change.who !== o.who; Object.assign(o, change); if (other) { puppet = new R.MaskPuppet(o.who); wake(); } begin(); step(0); draw(); }, run };
  }

  /** A fallen Lantern Spirit, floating about. Its smoke follows like the cloak did. `revive` shows a friend bringing it back. */
  function Ghost(host, o) {
    let time = 0;
    const puppet = new R.MaskPuppet(o.who), at = t => [26 * Math.sin(t * 1.5), 9 * Math.sin(t * 3)];
    const step = dt => { time += dt; const v = [3.4 * Math.cos(time * 1.5), 1.6 * Math.cos(time * 3)]; puppet.update(dt, v[0], -v[1]); };
    for (let i = 0; i < 40; i++) step(1 / 60);
    const draw = () => {
      const [x, y] = at(time), q = puppet.pose;
      host.innerHTML = svg([-112, -112, 224, 216], P.floating({ who: o.who, x, y, strips: q.strips.slice(1, 4), own: puppet.own, flow: puppet.flow, head: 5 * Math.cos(time * 1.5), revive: o.revive ? (time % 2.4) / 2.4 : 0 }));
    };
    return live(host, step, draw);
  }

  /** The Bell in one state, or doing one move in a small room. Options: move, order, broken, open, box, pause. */
  function Bell(host, o) {
    o = Object.assign({ move: 'rest', order: { from: 0 }, box: [-620, -1230, 1240, 1310], wait: 0.9 }, o);
    let t = o.start || 0, puppet = new K.BellPuppet(), swing = 0;
    const length = () => Math.min(o.length || 99, K.MOVES[o.move](0, o.order).length) + o.wait;
    const now = () => { const s = K.MOVES[o.move](t, o.order); return t > length() - o.wait && o.move !== 'beaten' ? K.MOVES.rest(t, { from: s.x }) : s; };
    const step = dt => { t += dt; if (o.move !== 'rest' && t > length()) { t = 0; puppet = new K.BellPuppet(); } swing = puppet.update(dt, now()); };
    const l = o.box[0], r = l + o.box[2];
    const draw = () => {
      const s = now(), cx = s.x * 100;
      let art = o.room ? W.rail(l, r, -1200) + W.floor(l, r, 0, 100) : '';
      art += W.chain(cx, o.room ? -1165 : o.box[1] - 20, -(s.rim + 3.2) * 100 - 46, 13, A.C.ink) + (o.room ? W.trolley(cx, -1200) : '') + K.warning(s, l, r);
      art += K.draw(s, { broken: o.broken, open: o.open, awake: o.awake, swing });
      if (o.move === 'snare') { if (s.marked !== null) art += B.mark(320, -190, s.marked); art += P.spirit({ who: 'glim', pose: s.holding && s.left ? 'hurt' : 'idle', x: 320, y: 0, scale: 0.8, time: t }); if (s.holding && s.left) art += B.snare(320, -50, s.left); }
      host.innerHTML = svg(o.box, art);
    };
    return live(host, step, draw, { rest() { t = o.still ?? 0.5; swing = 0; } });
  }

  /** The whole fight, playing by itself. The room is drawn once; only what moves is drawn again. */
  function Fight(host, o) {
    o = o || {};
    const v = S.VIEW, box = [v.l, v.t, v.w, v.h], room = S.room(), fight = new S.Fight();
    host.classList.add('ln-stage');
    host.innerHTML = svg(box, room.back) + svg(box, '<g></g>') + svg(box, room.front) + svg([0, 0, 1920, 1080], '');
    const [, play, , display] = host.querySelectorAll('svg'), moving = play.querySelector('g');
    let shown = '';
    const draw = () => {
      const f = fight.draw(v.l, v.l + v.w);
      moving.setAttribute('transform', `translate(${f.shake.map(q => q.toFixed(1)).join(' ')})`);
      moving.innerHTML = f.art;
      const key = [fight.wick.health, fight.wick.light, fight.reed.health, fight.reed.light, fight.hit].join();
      if (key !== shown) { shown = key; display.innerHTML = fight.display(); }
    };
    const run = live(host, dt => fight.advance(dt), draw, { rest() { fight.goTo(3.1); }, onPlay: o.onPlay });
    return { run, goTo(t) { fight.goTo(t); draw(); }, fight };
  }

  /** Health and Light of one player. */
  function PlayerDisplay(host, o) { host.innerHTML = svg([0, 0, 400, 132], W.playerHud(4, 4, o.who, o.health, o.light, 1, o.name)); }
  function BossBar(host, o) { host.innerHTML = svg([-390, -84, 780, 104], W.bossBar(0, 0, 720, o.share, o.name)); }
  const Picture = (host, box, art) => { host.innerHTML = svg(box, art); };

  /** A line of help: a key cap and what it does. */
  function prompt(key, words) { return `<span class="ln-prompt"><kbd class="ln-key">${key}</kbd><span>${words}</span></span>`; }
  /** A menu line. The flame beside it lights when it has focus. */
  function menuItem(words, extra) { return `<button type="button" class="ln-item"${extra || ''}><svg viewBox="-20 -26 40 46" aria-hidden="true"><path class="ln-wick" d="M0 -22C9 -13 13 -4 11 6C9 14 -9 14 -11 6C-13 -4 -9 -13 0 -22Z"/><path class="ln-wick-heart" d="M0 -6C4 0 5 5 4 8C3 11 -3 11 -4 8C-5 5 -4 0 0 -6Z"/></svg><span>${words}</span></button>`; }

  root.Lantern = { Art: A, BellArt: B, Mask: P, Motion: R, World: W, BellMotion: K, Stage: S, SHOW, live, svg, el, Spirit, Ghost, Bell, Fight, PlayerDisplay, BossBar, Picture, prompt, menuItem };
})(typeof window !== 'undefined' ? window : globalThis);
