/* @ds-bundle: {"format":4,"namespace":"Lantern","components":[{"name":"Spirit"},{"name":"Ghost"},{"name":"Bell"},{"name":"Fight"},{"name":"PlayerDisplay"},{"name":"BossBar"},{"name":"Picture"},{"name":"prompt"},{"name":"menuItem"}]} */
/* Made by tools/build.mjs from art/*.js. Change those, not this. */
/* Project Lantern: every drawing of the design system, as code that returns SVG text.
   One world unit in Unity is 100 here. A Lantern Spirit's feet are at 0,0 and up is negative.
   Runs in Node (tools/build.mjs) and in a page (window.LanternArt). */
(function (root) {
  'use strict';

  const C = {
    abyss: '#080c14', ink: '#0b111b', deep: '#111c28', cloth: '#1c2a38', haze: '#203a44', mid: '#2f5560',
    far: '#4b7a82', fog: '#8fb6b5', mist: '#9fb8bd', paper: '#efe8d8', edge: '#7fa9ae',
    bronze: '#8a6b3c', bronzeLight: '#c19c5c', bronzeDark: '#3d3020', verdigris: '#3f7f78',
    steel: '#d9e6e8', steelDark: '#6f8a94',
    thread: '#63e2ff', threadCore: '#e9fcff', gold: '#ffcf5c',
    slam: '#f3443b', sweep: '#e950b1', toll: '#c390ff', snare: '#fe7d1d', white: '#ffffff'
  };

  // The four Lantern Spirits. `cloak` runs from shade to light. `flame` runs from the heart outwards.
  const WHO = {
    wick: { name: 'Wick', colour: '#ffcf5c', cloak: ['#1d1710', '#5e3c12', '#c98a2b'], flame: ['#fffbe8', '#ffe39a', '#ffb52e'], glass: '#6b420f', hip: 41, body: 36, head: 'round' },
    reed: { name: 'Reed', colour: '#53c88f', cloak: ['#0d1c19', '#17503c', '#38a075'], flame: ['#f4fff6', '#bdf7d3', '#53c88f'], glass: '#114632', hip: 50, body: 42, head: 'tall' },
    tallow: { name: 'Tallow', colour: '#f7f1d0', cloak: ['#1e1d1a', '#6b6450', '#c4ba9b'], flame: ['#ffffff', '#fdf8df', '#dccf9b'], glass: '#5f583f', hip: 31, body: 34, head: 'wide' },
    glim: { name: 'Glim', colour: '#4b78fc', cloak: ['#0f1530', '#21388a', '#4a6fe6'], flame: ['#f3f7ff', '#a9c2ff', '#4b78fc'], glass: '#16286b', hip: 41, body: 38, head: 'hook' }
  };

  let count = 0;
  const uid = p => p + '-' + (++count);
  const n = v => Math.round(v * 100) / 100;
  const rad = d => d * Math.PI / 180;
  // A point `length` away. 0 degrees points down, positive turns towards the right.
  const at = (x, y, degrees, length) => [x + Math.sin(rad(degrees)) * length, y + Math.cos(rad(degrees)) * length];
  const g = (inner, transform, extra) => `<g${transform ? ` transform="${transform}"` : ''}${extra ? ' ' + extra : ''}>${inner}</g>`;
  const p = (d, fill, extra) => `<path d="${d}" fill="${fill}"${extra ? ' ' + extra : ''}/>`;
  const dot = (x, y, r, fill, extra) => `<circle cx="${n(x)}" cy="${n(y)}" r="${n(r)}" fill="${fill}"${extra ? ' ' + extra : ''}/>`;
  const line = (d, colour, width, extra) => `<path d="${d}" fill="none" stroke="${colour}" stroke-width="${width}" stroke-linecap="round" stroke-linejoin="round"${extra ? ' ' + extra : ''}/>`;
  function radial(stops, box) {
    const id = uid('r');
    const b = box || {};
    return [id, `<radialGradient id="${id}" cx="${b.cx ?? 0.5}" cy="${b.cy ?? 0.5}" r="${b.r ?? 0.5}">${stops.map(s => `<stop offset="${s[0]}" stop-color="${s[1]}" stop-opacity="${s[2] ?? 1}"/>`).join('')}</radialGradient>`];
  }
  function linear(stops, x1, y1, x2, y2) {
    const id = uid('l');
    return [id, `<linearGradient id="${id}" x1="${x1 ?? 0}" y1="${y1 ?? 0}" x2="${x2 ?? 0}" y2="${y2 ?? 1}">${stops.map(s => `<stop offset="${s[0]}" stop-color="${s[1]}" stop-opacity="${s[2] ?? 1}"/>`).join('')}</linearGradient>`];
  }
  function glow(x, y, r, colour, strength) {
    const [id, def] = radial([[0, colour, strength], [0.35, colour, strength * 0.42], [1, colour, 0]]);
    return def + dot(x, y, r, `url(#${id})`);
  }

  // A limb that narrows from w1 to w2.
  function taper(x1, y1, x2, y2, w1, w2, fill) {
    const a = Math.atan2(y2 - y1, x2 - x1) + Math.PI / 2;
    const c = Math.cos(a), s = Math.sin(a);
    return p(`M${n(x1 + c * w1)} ${n(y1 + s * w1)}L${n(x2 + c * w2)} ${n(y2 + s * w2)}A${w2} ${w2} 0 0 0 ${n(x2 - c * w2)} ${n(y2 - s * w2)}L${n(x1 - c * w1)} ${n(y1 - s * w1)}A${w1} ${w1} 0 0 0 ${n(x1 + c * w1)} ${n(y1 + s * w1)}Z`, fill);
  }

  // An arm or a leg. The lamp above catches its front edge, so that it can still be seen where everything behind it is dark.
  function limb(x1, y1, x2, y2, w1, w2, w) {
    const a = Math.atan2(y2 - y1, x2 - x1) + Math.PI / 2, c = Math.cos(a) * 0.5, s = Math.sin(a) * 0.5;
    return taper(x1, y1, x2, y2, w1, w2, C.ink) + line(`M${n(x1 - c * w1)} ${n(y1 - s * w1)}L${n(x2 - c * w2)} ${n(y2 - s * w2)}`, w.cloak[2], 1.5, 'opacity=".75"');
  }
  const foot = w => p('M-1.8 -4C-0.6 -4.6 1.4 -3.8 2.2 -2.4L8 -0.3C8.6 0.5 7.6 1 6.4 1H-1.4C-2.6 0.4 -2.6 -2.6 -1.8 -4Z', C.ink) + line('M1.6 -2.2L6.6 -0.5', w.cloak[2], 1.3, 'opacity=".75"');

  function leg(x, y, angles, length, w) {
    const [kx, ky] = at(x, y, angles[0], length * 0.48);
    const [fx, fy] = at(kx, ky, angles[1], length * 0.52);
    const toe = angles[2] ?? 0;
    return limb(x, y, kx, ky, 4, 2.7, w) + limb(kx, ky, fx, fy, 2.8, 1.5, w) +
      g(foot(w), `translate(${n(fx)} ${n(fy)}) rotate(${toe})`);
  }

  // One strip of the cloak: a rigid piece hinged at the collar. The lamp lights its top, its torn tip is in shadow.
  function strip(x, y, angle, length, width, bend, w, front, inkLine) {
    const [id, def] = linear(front
      ? [[0, w.cloak[2]], [0.34, w.cloak[2]], [0.7, w.cloak[1]], [1, w.cloak[0]]]
      : [[0, w.cloak[1]], [0.5, w.cloak[1]], [1, w.cloak[0]]]);
    const h = width / 2, l = length;
    const d = `M${n(-h * 0.5)} -4C${n(-h * 0.85)} ${n(l * 0.2)} ${n(-h * 1.05 + bend * 0.2)} ${n(l * 0.44)} ${n(-h * 0.86 + bend * 0.5)} ${n(l * 0.72)}L${n(-h * 0.5 + bend * 0.6)} ${n(l * 0.7)}C${n(-h * 0.36 + bend * 0.8)} ${n(l * 0.84)} ${n(bend - h * 0.1)} ${n(l * 0.93)} ${n(bend * 1.25)} ${n(l * 1.08)}C${n(h * 0.3 + bend)} ${n(l * 0.92)} ${n(h * 0.74 + bend * 0.7)} ${n(l * 0.78)} ${n(h * 0.86 + bend * 0.45)} ${n(l * 0.58)}C${n(h * 0.98 + bend * 0.2)} ${n(l * 0.4)} ${n(h * 0.86)} ${n(l * 0.18)} ${n(h * 0.5)} -4Z`;
    const fold = `M${n(h * 0.1)} 7C${n(h * 0.2)} ${n(l * 0.3)} ${n(h * 0.24 + bend * 0.5)} ${n(l * 0.55)} ${n(bend * 0.95)} ${n(l * 0.84)}`;
    return g(def + p(d, `url(#${id})`, `stroke="${C.ink}" stroke-width="${inkLine ?? 2}" stroke-linejoin="round"`) +
      line(fold, C.ink, 1.1, 'opacity=".5"'), `translate(${n(x)} ${n(y)}) rotate(${n(-angle)})`);
  }

  function eyes(kind, x, y, s) {
    const e = (dx, d) => g(d, `translate(${n(x + dx)} ${n(y)}) scale(${s})`);
    const shapes = {
      open: ['M0.4 -7C2.6 -6.4 3 -2 2.5 1.4C2.1 4.6 1.2 6.2 0 6.2C-1.7 6 -2.7 3 -2.4 -0.6C-2.1 -4 -1.2 -6.8 0.4 -7Z', 'M-0.2 -7C1.7 -6.6 2.7 -3.4 2.5 0.2C2.3 3.6 1.3 6.2 0 6.2C-1.6 6 -2.6 3.4 -2.5 0C-2.4 -3.6 -1.8 -6.8 -0.2 -7Z'],
      fierce: ['M-3 -4.2L3 -0.6C3 2.6 1.6 4.6 -0.2 4.6C-2.4 4.4 -3.4 0.4 -3 -4.2Z', 'M3 -4.2L-3 -0.6C-3 2.6 -1.6 4.6 0.2 4.6C2.4 4.4 3.4 0.4 3 -4.2Z'],
      soft: ['M-3.4 1.2C-1.8 -2 1.8 -2 3.4 1.2C1.6 -0.2 -1.6 -0.2 -3.4 1.2Z', 'M-3.4 1.2C-1.8 -2 1.8 -2 3.4 1.2C1.6 -0.2 -1.6 -0.2 -3.4 1.2Z'],
      hurt: ['M-3.2 -3L3 0L-3.2 3L-1 0Z', 'M3.2 -3L-3 0L3.2 3L1 0Z'],
      wide: ['M0 -6.2C3 -6.2 3.6 -2 3.4 0.6C3.2 4 1.6 6 0 6C-2 6 -3.4 3.6 -3.4 0.4C-3.4 -3 -2.2 -6.2 0 -6.2Z', 'M0 -6.2C3 -6.2 3.6 -2 3.4 0.6C3.2 4 1.6 6 0 6C-2 6 -3.4 3.6 -3.4 0.4C-3.4 -3 -2.2 -6.2 0 -6.2Z']
    }[kind];
    return e(-5 * s, p(shapes[0], C.ink)) + e(5 * s, p(shapes[1], C.ink));
  }

  // The flame is the face. `h` is its height (1 is calm), `tilt` leans it away from the movement.
  function flame(x, y, w, s, f) {
    const [id, def] = radial([[0, w.flame[0]], [0.62, w.flame[0]], [0.86, w.flame[1]], [1, w.flame[2]]], { cx: 0.52, cy: 0.66, r: 0.62 });
    const h = 32 * f.h, t = f.tilt;
    const d = `M0 0C-10 0 -14 -7 -13 -14C-12 -21 -7 -${n(h * 0.62)} ${n(t * 0.5 - 3)} -${n(h * 0.8)}C${n(t * 0.8 - 1)} -${n(h * 0.9)} ${n(t)} -${n(h)} ${n(t + 1)} -${n(h * 1.02)}C${n(t * 0.7 + 4)} -${n(h * 0.84)} ${n(t * 0.3 + 8)} -${n(h * 0.7)} 11 -20C15 -11 11 0 0 0Z`;
    return g(def + p(d, `url(#${id})`) + (f.eyes ? eyes(f.eyes, 2.6, -11.5, 0.98) : ''), `translate(${n(x)} ${n(y)}) scale(${s})`);
  }

  const collar = width => p(`M${-width} -5C${-width * 0.6} -8 ${width * 0.6} -8 ${width} -5L${width * 0.84} 3C${width * 0.4} 5.6 ${-width * 0.4} 5.6 ${-width * 0.84} 3Z`, C.ink) +
    line(`M${-width * 0.72} -2.6C${-width * 0.3} -4.6 ${width * 0.3} -4.6 ${width * 0.72} -2.6`, C.edge, 1.1, 'opacity=".55"');

  // The mantle that joins the strips. It catches the most light.
  const cowl = (w, half) => {
    const [id, def] = linear([[0, w.flame[2]], [0.45, w.cloak[2]], [1, w.cloak[1]]]);
    return def + p(`M${-half * 0.62} -3C${-half * 0.9} 3 ${-half * 1.05} 8 ${-half * 1.16} 15C${-half * 0.8} 12.6 ${-half * 0.6} 13 ${-half * 0.42} 19C${-half * 0.1} 13.6 ${half * 0.2} 13.6 ${half * 0.44} 18C${half * 0.62} 12.6 ${half * 0.86} 11.6 ${half * 1.12} 13.4C${half * 1.02} 7 ${half * 0.88} 3 ${half * 0.62} -3Z`, `url(#${id})`, `stroke="${C.ink}" stroke-width="2" stroke-linejoin="round"`);
  };

  function glassFill(w, lit) {
    return lit
      ? radial([[0, w.flame[1], 0.95], [0.55, w.flame[2], 0.72], [1, w.glass, 0.96]], { cx: 0.52, cy: 0.66, r: 0.68 })
      : radial([[0, C.mid, 0.5], [1, C.deep, 0.85]]);
  }

  // Heads sit on the collar at 0,0. Each has its own outline, because shape is what tells friends apart.
  // `base` is behind the lamp. The lamp hangs at `lamp.at` and turns by `lamp.swing` of the loose angle. Inside it are the
  // glass, the flame and the `front`. `loose` is the small piece on top that swings by itself.
  const HEAD = {
    round(w, lit) {
      const [id, def] = glassFill(w, lit);
      return {
        glass: def + p('M-13 -4C-24 -9 -27 -22 -23 -33C-20 -41 -13 -45 0 -45C13 -45 20 -41 23 -33C27 -22 24 -9 13 -4Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="3"`),
        flame: { x: 0, y: -6, s: 1, h: 1 },
        front: line('M-17 -7C-22 -18 -22 -30 -17 -41', C.ink, 2) + line('M17 -7C22 -18 22 -30 17 -41', C.ink, 2) +
          p('M-30 -39C-26 -45 -20 -46 -17 -51C-12 -60 -6 -63 0 -63C7 -63 13 -59 17 -51C20 -46 26 -45 30 -39C20 -42 10 -42.5 0 -42.5C-10 -42.5 -20 -42 -30 -39Z', C.ink) +
          line('M-15 -50C-11 -57 -5 -60 1 -60', C.edge, 1.8, 'opacity=".9"') + (lit ? line('M-25 -41.6C-17 -44 -8 -44.4 0 -44.4C8 -44.4 17 -44 25 -41.6', w.flame[2], 1.5, 'opacity=\".7\"') : '') + collar(15),
        loose: { at: [0, -61], swing: 1, art: `<ellipse cx="0" cy="-9" rx="6.4" ry="8" fill="none" stroke="${C.ink}" stroke-width="3"/>` }
      };
    },
    tall(w, lit) {
      const [id, def] = glassFill(w, lit);
      return {
        glass: def + p('M-11 -4L-16 -44L16 -44L12 -4Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round"`),
        flame: { x: 0.5, y: -6, s: 0.93, h: 1 },
        front: line('M-13.4 -23L-6 -24M13.8 -23L8 -24', C.ink, 1.6) +
          p('M-22 -41C-17 -45 -13 -52 -10 -62C-8 -70 -5 -80 1 -91C3 -80 7 -70 10 -62C13 -52 17 -45 23 -40C16 -43 8 -44 0 -44C-8 -44 -16 -43.5 -22 -41Z', C.ink) +
          line('M-12 -52C-9 -60 -5 -74 0 -85', C.edge, 1.8, 'opacity=".9"') + (lit ? line('M-18 -43.4C-12 -45.6 -6 -46 0 -46C6 -46 12 -45.4 18 -43', w.flame[2], 1.5, 'opacity=\".7\"') : '') + collar(13),
        loose: { at: [1, -88], swing: 0.5, art: p('M0 0C-8 -1 -15 3 -20 9C-13 8 -8 9 -4 12C-3 8 -1 4 0 0Z', C.ink) }
      };
    },
    wide(w, lit) {
      const [id, def] = glassFill(w, lit);
      return {
        glass: def + p('M-19 -3C-29 -7 -33 -15 -31 -23C-29 -30 -23 -33 0 -33C23 -33 29 -30 31 -23C33 -15 29 -7 19 -3Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="3"`),
        flame: { x: -0.5, y: -5, s: 1, h: 0.78, most: 1.05 },
        front: line('M-21 -5C-26 -13 -26 -22 -22 -31', C.ink, 2) + line('M21 -5C26 -13 26 -22 22 -31', C.ink, 2) +
          p('M-44 -26C-33 -31 -25 -32 -20 -38C-15 -44 -8 -46 0 -46C9 -46 16 -44 20 -38C25 -32 34 -31 45 -26C30 -30 15 -31 0 -31C-15 -31 -30 -30 -44 -26Z', C.ink) +
          line('M-17 -38C-13 -42 -7 -43.5 0 -43.5', C.edge, 1.8, 'opacity=".9"') + (lit ? line('M-36 -29C-24 -32.4 -12 -33 0 -33C12 -33 24 -32.4 36 -29', w.flame[2], 1.5, 'opacity=\".7\"') : '') + p('M-5 -45L-3.4 -54C-1 -56 2 -56 4 -54L5.4 -45Z', C.ink) + collar(18)
      };
    },
    // The body's own hood climbs over and carries the lamp in front, like a street lamp that has woken up.
    hook(w, lit) {
      const [id, def] = glassFill(w, lit);
      return {
        base: p('M-15 3C-19 -12 -19 -30 -12 -44C-5 -58 12 -65 24 -59C32 -55 34 -47 31 -41C28 -48 21 -50 14 -46C5 -41 3 -29 7 -17C10 -9 13 -3 14 3C5 7 -7 7 -15 3Z', C.ink) +
          line('M-12 -20C-12 -34 -5 -48 8 -54C14 -56.6 20 -56 24 -53', C.edge, 1.8, 'opacity=".9"') + line('M29.6 -45L29.6 -38', C.ink, 2.6) + g(collar(14), 'translate(0 1)'),
        lamp: { at: [29.6, -34], swing: 1 },
        glass: def + p('M-10 4C-17 8 -19 19 -15 28C-12 33 -7 35 0 35C7 35 12 33 15 28C19 19 17 8 10 4Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="3"`),
        flame: { x: 0, y: 32, s: 0.82, h: 0.86 },
        front: p('M-15 6C-12 -1 -6 -6 0 -6C6 -6 12 -1 15 6C10 3.4 5 3 0 3C-5 3 -10 3.4 -15 6Z', C.ink) + p('M-8 34C-4 32 4 32 8 34L5 39C2 40.4 -2 40.4 -5 39Z', C.ink)
      };
    }
  };
  function head(w, f) {
    const q = HEAD[w.head](w, f.lit), ring = f.ring ?? 0;
    const height = Math.min(f.h, q.flame.most ?? 9) * q.flame.h;
    const lamp = q.glass + (f.lit ? flame(q.flame.x, q.flame.y, w, q.flame.s, { ...f, h: height }) : '') + q.front;
    return (q.base || '') + (q.lamp ? g(lamp, `translate(${q.lamp.at.join(' ')}) rotate(${n(ring * q.lamp.swing)})`) : lamp) +
      (q.loose ? g(q.loose.art, `translate(${q.loose.at.join(' ')}) rotate(${n(ring * q.loose.swing)})`) : '');
  }
  // Where the light sits inside each head, for glows and threads.
  const HEART = { round: [1, -21], tall: [1, -21], wide: [0, -17], hook: [29.6, -14] };

  // Weapons are parts of a clock. They start at the hand and point to the right.
  const WEAPON = {
    blade: () => {
      const [id, def] = linear([[0, C.white], [0.5, C.steel], [1, C.steelDark]]);
      return def + line('M-9 0H3', C.ink, 5) + dot(-9, 0, 3.6, C.ink) +
        p('M2 -3.4L34 -4.4C36 -9.4 47 -9.4 49.4 -4.2L73 0L49.4 4.2C47 9.4 36 9.4 34 4.4L2 3.4C0.6 2 0.6 -2 2 -3.4Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="2.2" stroke-linejoin="round"`) +
        dot(41.6, 0, 3.5, C.ink);
    },
    spear: () => {
      const [id, def] = linear([[0, C.white], [0.5, C.steel], [1, C.steelDark]]);
      return def + line('M-40 0H66', C.ink, 5) + line('M-38 -0.6H64', C.steelDark, 1.7) +
        p('M-56 0C-56 -7 -46 -7 -40 -1.6V1.6C-46 7 -56 7 -56 0Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="2.2"`) +
        p('M62 -2.4C68 -11 78 -8 102 0C78 8 68 11 62 2.4Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="2.2" stroke-linejoin="round"`) + line('M70 0H88', C.steelDark, 1.5);
    },
    hammer: () => {
      const [id, def] = radial([[0, '#e9cd92'], [0.55, C.bronzeLight], [1, C.bronze]], { cx: 0.36, cy: 0.3, r: 0.8 });
      return def + line('M-16 0H52', C.ink, 6.4) + line('M-14 -0.8H40', C.steelDark, 2) +
        dot(60, 0, 23, `url(#${id})`, `stroke="${C.ink}" stroke-width="3"`) + dot(60, 0, 15.5, 'none', `stroke="${C.bronzeDark}" stroke-width="1.6"`) +
        dot(60, 0, 4.4, C.ink) + line('M60 -13V-9M60 9V13M47 0H51M69 0H73', C.bronzeDark, 2);
    }
  };

  const POSES = {
    idle: { lean: 2, head: 0, legs: [[-9, 3, 0], [11, -3, 0]], arms: [[-24, 6], [34, 62]], weapon: 58, strips: [-20, -11, -2, 8, 17], bend: -4, flame: { h: 1, tilt: -2, eyes: 'open' } },
    run: { lean: 24, head: -13, lift: 4, legs: [[-34, -82, 50], [46, 6, -14]], arms: [[-64, -34], [-26, -52]], weapon: -98, strips: [-80, -72, -62, -50, -32], bend: -12, flame: { h: 0.92, tilt: -12, eyes: 'open' } },
    jump: { lean: 7, head: -4, lift: 34, legs: [[-30, -58, 46], [38, -22, 30]], arms: [[-62, -40], [70, 104]], weapon: 150, strips: [-30, -16, -4, 8, 24], bend: -7, flame: { h: 0.84, tilt: -5, eyes: 'open' } },
    fall: { lean: 6, head: 6, lift: 44, legs: [[-16, -40, 40], [26, -6, 30]], arms: [[-118, -146], [84, 120]], weapon: 128, strips: [-122, -140, -158, -176, 158], bend: 7, flame: { h: 1.16, tilt: -3, eyes: 'wide' } },
    dash: { lean: 66, head: -50, lift: 16, legs: [[-74, -82, 66], [-60, -88, 66]], arms: [[-88, -84], [-62, -78]], weapon: -90, strips: [-97, -92, -87, -82, -76], bend: -3, flame: { h: 0.72, tilt: -20, eyes: 'fierce' } },
    attack: { lean: 23, head: -14, lift: 0, legs: [[-46, -40, 0], [44, 4, 0]], arms: [[-86, -54], [78, 92]], weapon: 97, strips: [-66, -52, -36, -18, 6], bend: -10, flame: { h: 1.18, tilt: -8, eyes: 'fierce' } },
    downhit: { lean: -5, head: 9, lift: 52, legs: [[-38, -92, 50], [30, -48, 40]], arms: [[-94, -120], [24, 4]], weapon: 2, strips: [-70, -92, -108, 124, 88], bend: 5, flame: { h: 1.1, tilt: 2, eyes: 'fierce' } },
    swing: { lean: -29, head: 19, lift: 60, legs: [[4, -22, 30], [34, 12, 30]], arms: [[166, 174], [-26, 4]], weapon: -46, strips: [-52, -38, -24, -10, 6], bend: -9, flame: { h: 0.96, tilt: -9, eyes: 'open' } },
    heal: { lean: 5, head: 17, legs: [[-62, 30, 0], [70, -34, 0]], arms: [[30, 98], [42, 108]], weapon: null, strips: [-34, -17, 0, 17, 33], bend: 2, crouch: 13, flame: { h: 1.32, tilt: 0, eyes: 'soft' } },
    hurt: { lean: -26, head: -14, lift: 20, legs: [[14, -16, 24], [46, 28, 10]], arms: [[70, 104], [96, 128]], weapon: 164, strips: [12, 26, 40, 54, 68], bend: 9, flame: { h: 0.5, tilt: 11, eyes: 'hurt' } }
  };

  // A Lantern Spirit. Options: who, pose (a name or an object), weapon, glow, x, y, scale, flip, time (seconds, for idle movement).
  function spirit(o) {
    const w = WHO[o.who || 'wick'];
    const base = typeof o.pose === 'object' ? o.pose : POSES[o.pose || 'idle'];
    const t = o.time;
    const breathe = t === undefined ? 0 : Math.sin(t * 2.2);
    const sway = t === undefined ? 0 : Math.sin(t * 1.5 + 0.7);
    const f = { lit: o.lit !== false, ring: -base.lean * 0.6 + sway * 4, ...base.flame, ...(o.flame || {}) };
    if (t !== undefined) { f.h *= 1 + 0.05 * Math.sin(t * 7.1) + 0.03 * Math.sin(t * 12.7); f.tilt += 1.6 * Math.sin(t * 4.3); }
    const legLength = w.hip, crouch = base.crouch || 0;
    const hipY = -(legLength + (base.lift || 0) - crouch);
    const wide = w.head === 'wide', tall = w.head === 'tall';
    const [cx, cy] = at(0, hipY, 180 - base.lean, w.body + breathe * 0.6);
    const shoulder = at(0, hipY, 180 - base.lean, w.body - 7);
    const lengths = tall ? [66, 70, 74, 62, 54] : wide ? [42, 44, 46, 42, 36] : [56, 58, 58, 50, 44];
    const width = wide ? 27 : tall ? 18 : 19;
    const strips = base.strips.map((a, i) => ({ a: (wide ? a * 1.2 : a) + sway * (i - 2 ? 1.6 : 1), l: lengths[i], x: (i - 2) * (wide ? 6 : 3.4) }));
    const piece = (i, front) => strip(cx + strips[i].x, cy + 4, strips[i].a, strips[i].l, width, base.bend + sway, w, front);
    const armLength = 15;
    const arm = (which, dx) => {
      const a = base.arms[which];
      const [ex, ey] = at(shoulder[0] + dx, shoulder[1], a[0], armLength);
      const [hx, hy] = at(ex, ey, a[1], armLength);
      return { hand: [hx, hy], art: limb(shoulder[0] + dx, shoulder[1], ex, ey, 3.4, 2.8, w) + limb(ex, ey, hx, hy, 2.8, 2.5, w) + dot(hx, hy, 3.5, C.ink) };
    };
    const back = arm(0, -4), front = arm(1, 5);
    const heart = HEART[w.head];
    const headTurn = base.head;
    const cosine = Math.cos(rad(headTurn)), sine = Math.sin(rad(headTurn));
    const light = [cx + heart[0] * cosine - heart[1] * sine, cy + heart[0] * sine + heart[1] * cosine];
    const weapon = o.weapon === null || base.weapon === null || base.weapon === undefined ? '' :
      g(WEAPON[o.weapon || 'blade'](), `translate(${n(front.hand[0])} ${n(front.hand[1])}) rotate(${n(90 - base.weapon)})`);
    const inner =
      (o.glow === false || !f.lit ? '' : glow(light[0], light[1], 92 * (0.8 + f.h * 0.2), w.colour, o.glow ?? 0.34)) +
      back.art + piece(0, false) + piece(4, false) +
      leg(-3, hipY, base.legs[0], legLength, w) + leg(4, hipY, base.legs[1], legLength, w) +
      taper(cx, cy + 2, 0, hipY, 7.5, 6, C.ink) +
      piece(1, false) + piece(3, true) + piece(2, true) +
      weapon + front.art +
      g(cowl(w, wide ? 23 : tall ? 15 : 18), `translate(${n(cx)} ${n(cy)}) rotate(${n(base.lean * 0.92)})`) +
      g(head(w, f), `translate(${n(cx)} ${n(cy)}) rotate(${n(headTurn)})`);
    const s = o.scale || 1;
    return g(inner, `translate(${n(o.x || 0)} ${n(o.y || 0)}) scale(${o.flip ? -s : s} ${s})`, o.id ? `id="${o.id}"` : '');
  }

  // Where a Spirit's light and its hand are, for joining a thread.
  function heartOf(o) {
    const w = WHO[o.who || 'wick'], base = typeof o.pose === 'object' ? o.pose : POSES[o.pose || 'idle'], s = o.scale || 1, way = o.flip ? -1 : 1;
    const hipY = -(w.hip + (base.lift || 0) - (base.crouch || 0));
    const [cx, cy] = at(0, hipY, 180 - base.lean, w.body);
    return [(o.x || 0) + cx * s * way, (o.y || 0) + (cy + 1) * s];
  }

  // A Ghost: the lamp with its flame out. An ember is left, and smoke where the body was. The smoke is three tongues that
  // hang from the collar and trail behind it like the cloak did.
  const PALE = '#cfe6ea', SMOKE = [[64, 21], [86, 27], [58, 19]];
  const same = strength => strength;
  function smoke(i, k = same) {
    const [l, w] = SMOKE[i], [id, def] = linear([[0, PALE, k(0.62)], [0.5, PALE, k(0.34)], [1, PALE, 0]]);
    const q = (x, y) => `${n(x * w)} ${n(y * l)}`;
    return def + p(`M${q(-0.5, -0.03)}C${q(-0.66, 0.2)} ${q(-0.16, 0.42)} ${q(-0.34, 0.6)}C${q(-0.46, 0.76)} ${q(-0.02, 0.86)} ${q(0.12, 1)}C${q(0.02, 0.84)} ${q(0.5, 0.74)} ${q(0.36, 0.54)}C${q(0.24, 0.36)} ${q(0.66, 0.2)} ${q(0.5, -0.03)}Z`, `url(#${id})`);
  }
  const ember = (w, k = same) => glow(0, 0, 17, w.colour, k(0.85)) + dot(0, 0, 2.7, w.flame[0]);
  const wisp = (k = same) => line('M0 -4C-7 -14 8 -24 0 -36', PALE, 1.8, `opacity="${n(k(0.75))}"`);
  const rim = (k = same) => line('M-13 -2C-6 2 6 2 13 -2', PALE, 1.4, `opacity="${n(k(0.7))}"`);

  /** Options: who, x, y, scale, flip, time, head, ring, strips (the angles of the smoke, as in a pose) and revive, from 0 to 1. */
  function ghost(o) {
    const w = WHO[o.who || 'wick'], t = o.time ?? 0, heart = HEART[w.head], s = o.scale || 1, back = o.revive || 0;
    const strips = o.strips || [-18, -12 + 5 * Math.sin(t * 1.4), 4 * Math.sin(t * 1.1), 13 + 5 * Math.sin(t * 1.7), 18];
    const lamp = head(w, { lit: false, ring: o.ring ?? 6 * Math.sin(t * 1.4), h: 0, tilt: 0 });
    const size = (0.92 + 0.08 * Math.sin(t * 2.6)) * (1 + 1.6 * back);
    return g(glow(0, -20, 78, PALE, 0.2) + [0, 2, 1].map(i => g(smoke(i), `translate(${(i - 1) * 7} 0) rotate(${n(-strips[i + 1])})`)).join('') +
      g(g(lamp, '', 'opacity=".82"') + rim() + g(wisp(), `translate(${heart[0]} ${heart[1] + 12}) scale(${n(Math.sin(t * 1.3))} 1)`) + g(ember(w), `translate(${heart[0]} ${heart[1] + 12}) scale(${n(size)})`), `rotate(${n(o.head || 0)})`),
      `translate(${n(o.x || 0)} ${n(o.y || 0)}) scale(${o.flip ? -s : s} ${s})`);
  }

  const api = { C, WHO, POSES, WEAPON, HEAD, HEART, strip, cowl, flame, eyes, spirit, ghost, heartOf, glow, linear, radial, line, path: p, dot, group: g, at, uid, n, rad, taper, limb, foot, smoke, ember, wisp, rim, PALE };
  root.LanternArt = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);

/* Project Lantern: the Bell and its attacks. The body fills the box that can be hit: 240 wide, 320 high, centred
   on 0,0. The Clapper fills 80 by 90, centred on 0,205. Needs lantern-art.js first. */
(function (root) {
  'use strict';
  const A = root.LanternArt || (typeof require !== 'undefined' ? require('./lantern-art.js') : null);
  const { C, linear, radial, line, path: p, dot, group: g, glow, n, uid } = A;
  const ATTACK = { slam: C.slam, sweep: C.sweep, toll: C.toll, snare: C.snare };
  const mix = (a, b, t) => '#' + [1, 3, 5].map(i => Math.round(parseInt(a.slice(i, i + 2), 16) * (1 - t) + parseInt(b.slice(i, i + 2), 16) * t).toString(16).padStart(2, '0')).join('');

  const BODY = 'M-58 -160C-84 -158 -98 -146 -101 -122C-105 -76 -98 -22 -101 36C-103 82 -110 112 -120 138L-120 160H120L120 138C110 112 103 82 101 36C98 -22 105 -76 101 -122C98 -146 84 -158 58 -160Z';

  function clapper(o) {
    const [id, def] = radial([[0, '#e2c083'], [0.3, '#b08a4c'], [0.31, '#8a6b3c'], [0.66, '#6d5230'], [0.67, '#33261a'], [1, '#1d1712']], { cx: 0.3, cy: 0.26, r: 0.95 });
    const swing = o.swing || 0;
    return g(def + line('M0 -14V20', C.ink, 12) + line('M-2 -10V14', C.bronze, 3) +
      p('M-13 16C-20 32 -40 44 -40 66C-40 82 -22 90 0 90C22 90 40 82 40 66C40 44 20 32 13 16C6 12 -6 12 -13 16Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="5"`) +
      line('M-37 60C-20 68 20 68 37 60', C.ink, 3) + line('M-31 74C-16 81 16 81 31 74', C.ink, 2.4) +
      p('M0 26L7 40L0 54L-7 40Z', C.ink) + p('M0 32L3 40L0 48L-3 40Z', C.gold) + line('M-25 42C-20 36 -15 31 -11 25', '#f6e3b6', 2.6, 'opacity=".8"'),
      `translate(0 160) rotate(${n(swing)})`);
  }

  function eye(side, kind, colour, dim) {
    // Drawn for the right eye and turned round for the left.
    const socket = 'M12 -30C24 -50 58 -56 80 -40C74 -18 52 -4 30 -8C18 -10 10 -18 12 -30Z';
    let inside;
    if (kind === 'closed') {
      inside = p(socket, C.ink) + line('M13 -26C28 -9 58 -10 79 -37', C.edge, 2.4, 'opacity=".6"') + line('M13 -30C30 -16 58 -18 78 -40', C.ink, 3);
    } else if (dim) {
      inside = p(socket, C.ink) + line('M24 -36L62 -18M58 -42L34 -14', C.steelDark, 3.4);
    } else {
      const slit = { open: 'M22 -28C34 -40 56 -44 70 -37C62 -22 46 -14 32 -16C25 -18 21 -22 22 -28Z', fierce: 'M22 -20C36 -28 56 -40 74 -44C68 -24 50 -10 34 -11C27 -12 22 -15 22 -20Z', wide: 'M18 -29C28 -46 58 -52 75 -40C70 -20 50 -7 32 -10C22 -13 16 -19 18 -29Z', half: 'M20 -26C36 -22 58 -26 74 -36C68 -20 50 -9 34 -11C26 -13 20 -18 20 -26Z' }[kind];
      inside = p(socket, C.ink) + glow(47, -28, 54, colour, 0.6) + p(slit, colour) + p('M47 -36C51 -33 52 -26 48 -19C44 -23 43 -31 47 -36Z', C.white);
    }
    return g(inside + line('M12 -30C24 -50 58 -56 80 -40', C.ink, 5), side < 0 ? 'scale(-1 1)' : '');
  }

  // Options: attack ('slam' 'sweep' 'toll' 'snare'), grown (0 to 1), awake, broken, open, defeated, direction, x, y, scale, turn.
  function bell(o) {
    o = o || {};
    const grown = o.attack ? o.grown ?? 1 : 0, hue = ATTACK[o.attack];
    const cold = o.broken || o.defeated;
    let light = cold ? '#7d95a0' : '#a98146', base = cold ? '#3e525d' : '#6d5230', dark = cold ? '#141e27' : '#1d1712';
    if (o.defeated) { light = '#4b5559'; base = '#2c3438'; dark = '#12171b'; }
    if (hue) { light = mix(light, hue, 0.24 * grown); base = mix(base, hue, 0.16 * grown); }
    const [metal, metalDef] = linear([[0, dark], [0.12, dark], [0.13, base], [0.34, base], [0.36, light], [0.52, light], [0.55, base], [0.74, base], [0.76, dark], [1, dark]], 0, 0, 1, 0.12);
    const [shade, shadeDef] = linear([[0, C.ink, 0.72], [0.22, C.ink, 0.08], [0.62, C.ink, 0.12], [1, C.ink, 0.66]]);
    const clip = uid('c');
    const flare = o.attack === 'slam' ? 1 + 0.32 * grown : 1;
    const eyesKind = o.defeated || !(o.awake || o.attack) ? 'closed' : { slam: 'fierce', sweep: 'half', toll: 'wide', snare: 'half' }[o.attack] || 'open';
    const eyeColour = hue || C.gold;

    const patina = o.defeated ? '' : p('M-112 -122C-100 -138 -70 -150 -40 -152C-44 -128 -52 -126 -56 -104C-60 -122 -70 -118 -74 -92C-78 -110 -88 -108 -92 -66C-98 -92 -106 -90 -112 -96Z', C.verdigris, 'opacity=".7"') +
      p('M112 -122C104 -136 86 -148 66 -152C68 -134 76 -130 80 -112C84 -122 94 -116 98 -88C102 -100 108 -100 112 -104Z', C.verdigris, 'opacity=".5"') +
      p('M-120 138C-112 112 -109 96 -108 74C-100 92 -98 108 -88 116C-92 126 -84 132 -86 144H-120Z', C.verdigris, 'opacity=".55"');
    const band = y => line(`M-116 ${y}C-60 ${y + 11} 60 ${y + 11} 116 ${y}`, C.ink, 3.2) + line(`M-116 ${y + 22}C-60 ${y + 33} 60 ${y + 33} 116 ${y + 22}`, C.ink, 3.2) +
      [-84, -56, -28, 0, 28, 56, 84].map(x => {
        const dip = y + 11 + 7 * (1 - (x / 100) ** 2);
        const lit = o.attack === 'toll' ? C.toll : C.ink;
        return p(`M${x} ${n(dip - 8)}C${x + 5} ${n(dip - 2)} ${x + 4} ${n(dip + 6)} ${x} ${n(dip + 7)}C${x - 4} ${n(dip + 6)} ${x - 5} ${n(dip - 2)} ${x} ${n(dip - 8)}Z`, lit, o.attack === 'toll' ? `opacity="${n(0.3 + 0.7 * grown)}"` : '');
      }).join('');
    // A sleeping mask cast into the bronze.
    const rim = mix(light, '#fff2d0', 0.35);
    const face = 'M0 -112C30 -112 74 -96 86 -58C90 -34 74 -12 52 8C34 26 14 56 0 92C-14 56 -34 26 -52 8C-74 -12 -90 -34 -86 -58C-74 -96 -30 -112 0 -112Z';
    const ribs = [1, -1].map(k => g(
      line('M15 -92C36 -90 58 -80 70 -62M20 8C26 0 38 -4 48 -4M16 24C22 16 31 11 38 10M11 40C15 33 22 27 28 25M7 56C10 50 14 45 18 42', C.ink, 3.4) +
      line('M17 -88C36 -86 54 -77 65 -62M22 12C27 5 37 1 45 1M18 28C23 21 30 16 35 15M12 44C16 37 21 32 25 30', rim, 1.5, 'opacity=".5"'), k < 0 ? 'scale(-1 1)' : '')).join('');
    const mask = p(face, base) + p('M0 -112C-30 -112 -74 -96 -86 -58C-90 -34 -74 -12 -52 8C-34 26 -14 56 0 92Z', light, 'opacity=".55"') + ribs +
      p('M0 -100C5 -82 12 -70 11 -48C10 -22 6 20 0 78C-6 20 -10 -22 -11 -48C-12 -70 -5 -82 0 -100Z', mix(light, '#fff2d0', 0.12), `stroke="${C.ink}" stroke-width="3.2" stroke-linejoin="round"`) + p('M0 -100C5 -82 12 -70 11 -48C10 -22 6 20 0 78Z', C.ink, 'opacity=".34"') +
      line(face, C.ink, 4.4) + line('M-80 -62C-68 -92 -30 -106 -2 -106', rim, 2, 'opacity=".55"');

    const lipShape = side => p('M0 0C40 4 80 3 120 -6L126 22C84 32 40 32 0 30Z', `url(#${metal})`, `stroke="${C.ink}" stroke-width="5" stroke-linejoin="round" transform="scale(${side} 1)"`);
    const lipY = 130;
    const lips = o.broken
      ? g(lipShape(-1), `translate(${o.open ? -16 : -6} ${lipY}) rotate(${o.open ? 15 : 7})`) + g(lipShape(1), `translate(${o.open ? 16 : 6} ${lipY}) rotate(${o.open ? -15 : -7})`)
      : g(p('M-120 -6C-60 6 60 6 120 -6L126 22C70 34 -70 34 -126 22Z', `url(#${metal})`, `stroke="${C.ink}" stroke-width="5" stroke-linejoin="round"`) +
        line('M-112 4C-60 14 -10 14 20 13', mix(light, '#ffffff', 0.4), 2.6, 'opacity=".7"'), `translate(0 ${lipY}) scale(${n(flare)} 1)`);
    const teeth = o.attack === 'slam'
      ? [-2, -1, 0, 1, 2].map(i => p(`M${i * 46 * flare - 17} 156L${n(i * 48 * flare)} ${n(156 + 46 * grown)}L${n(i * 46 * flare + 17)} 156Z`, C.slam, `stroke="${C.ink}" stroke-width="3.5" stroke-linejoin="round"`)).join('') : '';
    // A Sweep grows a clock hand out of the side it will swing towards.
    const way = o.direction || 1;
    const fin = o.attack === 'sweep'
      ? g(p('M0 -15L78 -10C86 -26 116 -26 122 -9L186 0L122 9C116 26 86 26 78 10L0 15Z', C.steel, `stroke="${C.ink}" stroke-width="5" stroke-linejoin="round"`) + dot(101, 0, 8, C.sweep, `stroke="${C.ink}" stroke-width="3"`),
        `translate(${way * 96} 58) scale(${n(way * grown)} 1) rotate(8)`) : '';
    const inner = o.attack === 'toll' ? glow(0, 150, 150 * (0.4 + 0.6 * grown), C.toll, 0.75 * grown) : o.attack === 'slam' ? glow(0, 170, 140, C.slam, 0.5 * grown) : '';

    // What the Clapper kept shut: a jagged opening with the stolen light inside. It is centred on the weak point.
    let wound = '';
    if (o.broken) {
      const cracks = 'M52 -158L40 -128L58 -108L34 -78L48 -52L26 -26M34 -78L10 -86M40 -128L18 -134M26 -26L30 4L8 30M-70 8L-46 26L-52 48L-22 58M60 60L38 66L30 58';
      wound = line(cracks, C.ink, 7) + line(cracks, o.open ? C.thread : C.steelDark, 2);
      wound += o.open
        ? p('M0 2L22 26L40 34L46 66L66 82L44 104L38 132L14 140L0 160L-16 138L-40 130L-44 100L-66 80L-46 62L-38 32L-20 28Z', C.ink) + glow(0, 80, 150, C.thread, 0.85) +
          p('M0 18L16 36L32 44L36 70L52 82L34 100L30 124L10 130L0 146L-12 128L-32 122L-34 96L-52 80L-36 66L-30 42L-16 38Z', C.thread) +
          p('M0 36C10 54 25 66 24 88C24 106 14 118 0 118C-14 118 -24 106 -24 88C-25 66 -6 58 0 36Z', C.threadCore) + dot(0, 94, 8, C.white)
        : p('M0 34L12 52L28 62L22 84L30 100L10 118L0 140L-12 116L-30 100L-22 82L-28 60L-10 52Z', C.ink) + glow(0, 86, 44, C.thread, 0.5) + p('M0 58L8 74L4 100L0 112L-6 98L-8 74Z', C.thread, 'opacity=".55"');
    }
    const crown = p('M-88 -186C-70 -196 70 -196 88 -186L92 -168C60 -158 -60 -158 -92 -168Z', C.ink) + line('M-82 -183C-60 -190 40 -190 78 -184', C.edge, 2.6, 'opacity=".6"') +
      line('M-30 -164C-46 -186 -40 -212 -22 -212C-8 -212 -10 -190 -14 -170M30 -164C46 -186 40 -212 22 -212C8 -212 10 -190 14 -170', C.ink, 9) + line('M0 -170V-222', C.ink, 13) + dot(0, -222, 12, C.ink) + dot(0, -222, 4.6, C.edge);

    const art = (o.halo === false ? '' : hue ? glow(0, 0, 330, hue, 0.3 * grown) : '') + fin + (o.broken || o.clapper === false ? '' : clapper({ swing: o.swing })) + teeth + crown +
      metalDef + shadeDef + `<clipPath id="${clip}"><path d="${BODY}"/></clipPath>` +
      p(BODY, `url(#${metal})`) + g(patina + mask + band(-140) + band(94) + p(BODY, `url(#${shade})`), '', `clip-path="url(#${clip})"`) +
      eye(1, eyesKind, eyeColour, false) + eye(-1, eyesKind, eyeColour, o.broken && eyesKind !== 'closed') +
      g(wound, '', `clip-path="url(#${clip})"`) + (hue ? p(BODY, 'none', `stroke="${hue}" stroke-width="${n(15 * grown)}" stroke-linejoin="round"`) : '') + p(BODY, 'none', `stroke="${C.ink}" stroke-width="6"`) +
      (hue ? lips.split(`stroke="${C.ink}" stroke-width="5"`).join(`stroke="${hue}" stroke-width="${n(5 + 9 * grown)}" paint-order="stroke"`) : '') + lips + inner +
      (o.attack === 'snare' ? g(p('M0 -16L14 0L0 16L-14 0Z', C.snare, `stroke="${C.ink}" stroke-width="3"`), `translate(0 -118) scale(${n(0.6 + 0.6 * grown)})`) : '');
    const s = o.scale || 1;
    return g(art, `translate(${n(o.x || 0)} ${n(o.y || 0)}) rotate(${n(o.turn || 0)}) scale(${s})`);
  }

  // ---- What can hurt, and what helps. Sizes are in world units times 100. ----

  // A Slam's wave: a row of flames as big as the box that hurts.
  function wave(x, y, way, w, h) {
    return glow(x, y - h / 2, w * 1.5, C.slam, 0.5) + p(`M${x - way * w * 0.72} ${y}C${x - way * w * 0.3} ${y - h * 0.24} ${x - way * w * 0.34} ${y - h * 0.8} ${x + way * w * 0.24} ${y - h}C${x + way * w * 0.1} ${y - h * 0.7} ${x + way * w * 0.46} ${y - h * 0.56} ${x + way * w * 0.5} ${y}Z`, C.slam, `stroke="${C.ink}" stroke-width="4" stroke-linejoin="round"`) +
      p(`M${x - way * w * 0.2} ${y}C${x} ${y - h * 0.26} ${x - way * w * 0.06} ${y - h * 0.5} ${x + way * w * 0.12} ${y - h * 0.66}C${x + way * w * 0.08} ${y - h * 0.4} ${x + way * w * 0.28} ${y - h * 0.3} ${x + way * w * 0.28} ${y}Z`, '#ffd9cf');
  }

  // A Toll ring: the minute track of a clock, as thick as what hurts and open at the gap. `gap` is its middle in degrees, 0 to the right.
  function ring(x, y, r, gap, thickness, floor) {
    const t = thickness / 2, first = gap + 22.5, last = gap + 337.5, clip = uid('k');
    const on = (a, q) => `${n(x + Math.cos(a * Math.PI / 180) * q)} ${n(y + Math.sin(a * Math.PI / 180) * q)}`;
    const arc = q => `M${on(first, q)}A${n(q)} ${n(q)} 0 1 1 ${on(last, q)}`;
    const inside = Math.max(1, r - t);
    const band = `M${on(first, r + t)}A${n(r + t)} ${n(r + t)} 0 1 1 ${on(last, r + t)}L${on(last + Math.min(8, 700 / r), r)}L${on(last, inside)}A${n(inside)} ${n(inside)} 0 1 0 ${on(first, inside)}L${on(first - Math.min(8, 700 / r), r)}Z`;
    const count = Math.max(20, Math.min(120, Math.round(r / 5)));
    let ticks = '';
    for (let i = 1; i < count; i++) {
      const a = first + i * 315 / count, long = i % 5 === 0;
      ticks += `M${on(a, r - t * (long ? 0.74 : 0.3))}L${on(a, r + t * (long ? 0.74 : 0.3))}`;
    }
    const art = p(band, C.ink, `stroke="${C.ink}" stroke-width="8" stroke-linejoin="round" opacity=".7"`) + p(band, C.toll, `opacity=".42"`) + p(band, 'none', `stroke="${C.toll}" stroke-width="5" stroke-linejoin="round"`) + line(ticks, '#f0e2ff', 4) + line(arc(r + t * 0.98), '#f0e2ff', 2.4);
    return floor === undefined ? art : `<clipPath id="${clip}"><rect x="${n(x - r - 90)}" y="${n(y - r - 90)}" width="${n(2 * r + 180)}" height="${n(floor - y + r + 90)}"/></clipPath>` + g(art, '', `clip-path="url(#${clip})"`);
  }

  // Where a Slam will hurt: a comb of teeth along the whole floor, as high as the wave, and a column under the Bell.
  function warnSlam(x, l, r, share) {
    const [col, colDef] = linear([[0, C.slam, 0], [1, C.slam, 0.44 * share]]);
    let teeth = '';
    for (let q = Math.ceil(l / 50) * 50; q < r; q += 50) { const h = 50 * Math.min(1, Math.max(0, share * 1.7 - Math.abs(q - x) / 2600)); if (h > 4) teeth += `M${q} 0L${q + 25} ${n(-h)}L${q + 50} 0`; }
    return colDef + `<rect x="${x - 120}" y="-660" width="240" height="660" fill="url(#${col})"/>` + p(teeth + 'Z', C.slam, `opacity="${n(0.3 + 0.35 * share)}"`) + line(teeth, C.slam, 4, `opacity="${n(0.5 + 0.5 * share)}"`);
  }

  // Where a Sweep will hurt: a band right across the room, with clock hands pointing the way it will go.
  function warnSweep(l, r, way, share, time) {
    let hands = '';
    const step = 260, slide = ((time || 0) * 420) % step;
    for (let q = l - step; q < r + step; q += step) { const x = q + (way > 0 ? slide : -slide); if (x > l + 40 && x < r - 40) hands += p(`M${n(x - way * 46)} -178L${n(x + way * 16)} -174C${n(x + way * 22)} -190 ${n(x + way * 42)} -188 ${n(x + way * 46)} -174L${n(x + way * 80)} -170L${n(x + way * 46)} -166C${n(x + way * 42)} -152 ${n(x + way * 22)} -150 ${n(x + way * 16)} -166L${n(x - way * 46)} -162Z`, C.sweep, `opacity="${n(0.25 + 0.65 * share)}"`); }
    return `<rect x="${l}" y="-330" width="${r - l}" height="320" fill="${C.sweep}" opacity="${n(0.1 + 0.16 * share)}"/>` + line(`M${l} -330H${r}M${l} -10H${r}`, C.sweep, 5, `stroke-dasharray="34 18" opacity="${n(0.4 + 0.6 * share)}"`) + hands;
  }

  // The mark over the player who is about to be snared. `share` runs from 0 to 1 as it closes.
  function mark(x, y, share) {
    const q = 78 - 40 * share;
    return glow(x, y, 90, C.snare, 0.4) + p(`M${x} ${y - 26}L${x + 19} ${y}L${x} ${y + 26}L${x - 19} ${y}Z`, C.snare, `stroke="${C.ink}" stroke-width="5" stroke-linejoin="round"`) + line(`M${x} ${n(y - q)}L${n(x + q * 0.74)} ${y}L${x} ${n(y + q)}L${n(x - q * 0.74)} ${y}Z`, C.ink, 9) + line(`M${x} ${n(y - q)}L${n(x + q * 0.74)} ${y}L${x} ${n(y + q)}L${n(x - q * 0.74)} ${y}Z`, C.snare, 5);
  }

  // The Snare: three bands round the held player, one for each hit left. The box is 120 by 120.
  function snare(x, y, left) {
    let art = glow(x, y, 120, C.snare, 0.35) + `<rect x="${x - 60}" y="${y - 60}" width="120" height="120" rx="26" fill="${C.snare}" opacity=".15"/>`;
    for (let i = 0; i < left; i++) {
      const dy = -30 + i * 30, tilt = i % 2 ? -13 : 13;
      art += g(line('M-62 0C-30 12 30 12 62 0', C.ink, 15) + line('M-62 0C-30 12 30 12 62 0', C.snare, 9) + [-40, 0, 40].map(q => p(`M${q - 6} ${n(9 - Math.abs(q) / 9)}L${q} ${n(24 - Math.abs(q) / 9)}L${q + 6} ${n(9 - Math.abs(q) / 9)}Z`, C.snare, `stroke="${C.ink}" stroke-width="2.4"`)).join(''), `translate(${x} ${y + dy}) rotate(${tilt})`);
    }
    return art;
  }

  // The thread of the Tether. `light` turns it gold while Light is passed along it.
  function thread(x1, y1, x2, y2, o) {
    o = o || {};
    const colour = o.light ? C.gold : C.thread, core = o.light ? '#fffbe8' : C.threadCore;
    const sag = o.sag || 0, mx = (x1 + x2) / 2, my = (y1 + y2) / 2 + sag;
    const d = `M${n(x1)} ${n(y1)}Q${n(mx)} ${n(my)} ${n(x2)} ${n(y2)}`;
    let beads = '';
    for (let i = 1; i < 8; i++) {
      const t = (i / 8 + (o.time || 0) * 0.6) % 1, u = 1 - t;
      const bx = u * u * x1 + 2 * u * t * mx + t * t * x2, by = u * u * y1 + 2 * u * t * my + t * t * y2;
      beads += dot(bx, by, o.light ? 7 : 3.6, core) + (o.light ? glow(bx, by, 26, colour, 0.8) : '');
    }
    return line(d, colour, 20, 'opacity=".14"') + line(d, colour, o.light ? 13 : 8, 'opacity=".5"') + line(d, core, o.light ? 5 : 3.2) + beads;
  }

  // A blade swing: 160 long and 100 wide, like the box that hits. `turn` is 0 for forward, -90 up, 90 down.
  const blade = (colour, k) => p('M8 -52C70 -74 146 -50 164 2C148 36 96 54 34 50C86 40 116 24 116 0C114 -26 70 -46 8 -52Z', colour, `opacity="${n(0.75 * k)}"`) +
    p('M34 -52C88 -62 142 -40 160 2C146 28 110 42 70 45C108 32 130 18 128 -2C124 -28 86 -44 34 -52Z', C.white, `opacity="${n(k)}"`);
  function slash(x, y, turn, colour, way, share) {
    const k = share === undefined ? 1 : share;
    return g(glow(96, 0, 110, colour, 0.28 * k) + blade(colour, k), `translate(${n(x)} ${n(y)}) scale(${way || 1} 1) rotate(${turn || 0})`);
  }

  function spark(x, y, size, colour) {
    let art = glow(x, y, size * 1.7, colour, 0.7);
    [12, 78, 131, 196, 248, 311].forEach((a, i) => { art += g(p(`M0 -3.4L${size * (i % 2 ? 0.72 : 1.15)} 0L0 3.4Z`, i % 2 ? colour : C.white), `translate(${x} ${y}) rotate(${a})`); });
    return art + dot(x, y, size * 0.2, C.white);
  }

  root.BellArt = { bell, clapper, wave, ring, snare, warnSlam, warnSweep, mark, thread, blade, slash, spark, ATTACK, mix };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.BellArt;
})(typeof window !== 'undefined' ? window : globalThis);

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

  function sample(name, time) {
    const clip = CLIPS[name], base = POSES[clip.base];
    const full = key => ({ ...base, ...key, flame: { ...base.flame, ...(key.flame || {}) } });
    const t = clip.loop ? ((time % clip.length) + clip.length) % clip.length : Math.min(clip.length, Math.max(0, time));
    let i = 0;
    while (i < clip.keys.length - 2 && t >= clip.keys[i + 1].t) i++;
    const a = full(clip.keys[i]), b = full(clip.keys[i + 1]);
    const span = clip.keys[i + 1].t - clip.keys[i].t;
    const raw = span > 0 ? Math.min(1, Math.max(0, (t - clip.keys[i].t) / span)) : 1;
    return blend(a, b, name === 'run' ? raw : ease(raw));
  }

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

  class Puppet {
    constructor() {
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

    get done() { return !CLIPS[this.clip].loop && this.time >= CLIPS[this.clip].length; }

    static spring(s, target, beats, loose, dt) {
      const w = TAU * beats;
      const steps = Math.max(1, Math.ceil(dt / 0.008)), h = dt / steps;
      for (let i = 0; i < steps; i++) { s.speed += (w * w * (target - s.at) - 2 * loose * w * s.speed) * h; s.at += s.speed * h; }
    }

    /** ahead: speed towards where it faces. up: speed upwards. Both in world units a second. */
    update(dt, ahead, up) {
      this.time += dt; this.since += dt; this.clock += dt;
      const pose = sample(this.clip, this.time);
      let mixed = this.from && this.since < FEEL.blendSeconds ? blend(this.from, pose, ease(this.since / FEEL.blendSeconds)) : pose;
      if (this.over) {
        const over = CLIPS[this.over], left = over.length - this.overTime;
        const top = sample(this.over, this.overTime), share = Math.min(1, Math.max(0, left / 0.08));
        const both = blend(mixed, top, share);
        mixed = { ...both, legs: this.clip === 'idle' ? both.legs : mixed.legs, lift: mixed.lift, crouch: mixed.crouch };
        this.overTime += dt;
        if (left <= 0) this.over = null;
      }
      const breeze = Math.sin(this.clock * 1.7) * 0.05;
      this.cloth.forEach((c, i) => {
        const drop = 1 + up * FEEL.wind;
        // Falling turns the cloak inside out, and it spreads as it goes.
        const side = -ahead * FEEL.wind + (i - 2) * (FEEL.fan + 0.62 * Math.max(0, 1 - drop)) - 0.03 + breeze;
        const target = nearest(c.at, Math.atan2(side, drop) * 180 / Math.PI);
        Puppet.spring(c, target, FEEL.beats[i], FEEL.loose, dt);
      });
      Puppet.spring(this.lamp, -ahead * 3.2, FEEL.lampBeats, FEEL.lampLoose, dt);
      Puppet.spring(this.lean, -ahead * 1.25, FEEL.flameBeats, FEEL.flameLoose, dt);
      const flicker = 1 + 0.045 * Math.sin(this.clock * 17) + 0.03 * Math.sin(this.clock * 29.3);
      const curl = Math.max(-16, Math.min(16, -this.cloth[2].speed * 0.02 - 4));
      this.pose = {
        ...mixed, strips: this.cloth.map(c => c.at), bend: curl,
        flame: { h: mixed.flame.h * (0.62 + 0.38 * this.health) * flicker * (1 - Math.max(-0.22, Math.min(0.22, up * 0.012))), tilt: Math.max(-22, Math.min(22, this.lean.at)), eyes: mixed.flame.eyes, ring: Math.max(-70, Math.min(70, -this.lamp.at)) - mixed.lean * 0.4 }
      };
      return this.pose;
    }
  }

  root.LanternMotion = { CLIPS, FEEL, Puppet, sample, blend };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternMotion;
})(typeof window !== 'undefined' ? window : globalThis);

/* Project Lantern: the drowned clockwork city, the Bell's room and the display on screen.
   World art uses world units times 100, with the floor's top at y = 0. Needs lantern-art.js first. */
(function (root) {
  'use strict';
  const A = root.LanternArt || (typeof require !== 'undefined' ? require('./lantern-art.js') : null);
  const { C, WHO, linear, radial, line, path: p, dot, group: g, glow, n, uid, rad } = A;

  // The same numbers every time, so a drawing never changes by itself.
  function chance(seed) { let s = seed; return () => (s = (s * 16807) % 2147483647) / 2147483647; }

  function gear(x, y, r, teeth, colour, o) {
    o = o || {};
    const depth = o.depth || r * 0.13, turn = o.turn || 0;
    let d = '';
    for (let i = 0; i < teeth; i++) {
      const a = turn + i * 360 / teeth, w = 360 / teeth;
      [[0.04, r - depth], [0.16, r], [0.44, r], [0.56, r - depth]].forEach(([q, k], j) => { d += `${i || j ? 'L' : 'M'}${n(x + Math.cos(rad(a + q * w)) * k)} ${n(y + Math.sin(rad(a + q * w)) * k)}`; });
    }
    d += 'Z';
    const spokes = o.spokes ?? 5, inner = r * 0.7, hub = r * 0.24;
    for (let i = 0; i < spokes; i++) {
      const a = turn + i * 360 / spokes, w = 360 / spokes, e = o.arm || 9;
      const q = (deg, k) => `${n(x + Math.cos(rad(deg)) * k)} ${n(y + Math.sin(rad(deg)) * k)}`;
      d += `M${q(a + e, inner)}A${n(inner)} ${n(inner)} 0 0 1 ${q(a + w - e, inner)}L${q(a + w - e * 2.2, hub)}A${n(hub)} ${n(hub)} 0 0 0 ${q(a + e * 2.2, hub)}Z`;
    }
    return p(d, colour, `fill-rule="evenodd"${o.opacity ? ` opacity="${o.opacity}"` : ''}`);
  }

  function chain(x, y1, y2, size, colour, opacity) {
    let art = '';
    for (let y = y1, i = 0; y < y2; y += size * 1.45, i++) {
      art += i % 2 ? `<ellipse cx="${n(x)}" cy="${n(y + size * 0.7)}" rx="${n(size * 0.2)}" ry="${n(size)}" fill="${colour}"/>` : `<ellipse cx="${n(x)}" cy="${n(y + size * 0.7)}" rx="${n(size * 0.52)}" ry="${n(size)}" fill="none" stroke="${colour}" stroke-width="${n(size * 0.34)}"/>`;
    }
    return g(art, '', opacity ? `opacity="${opacity}"` : '');
  }

  function weed(x, y, h, colour, seed, down) {
    const r = chance(seed), way = down ? -1 : 1;
    let art = '';
    const blades = 4 + Math.floor(r() * 4);
    for (let i = 0; i < blades; i++) {
      const tall = h * (0.45 + r() * 0.6), lean = (r() - 0.5) * h * 0.5, bx = x + (i - blades / 2) * h * 0.07, w = h * (0.022 + r() * 0.022);
      art += p(`M${n(bx - w)} ${y}C${n(bx - w * 2 - lean * 0.4)} ${n(y - way * tall * 0.4)} ${n(bx + lean * 1.1)} ${n(y - way * tall * 0.6)} ${n(bx + lean)} ${n(y - way * tall)}C${n(bx + lean * 1.1 + w * 1.6)} ${n(y - way * tall * 0.6)} ${n(bx + w * 2 - lean * 0.3)} ${n(y - way * tall * 0.4)} ${n(bx + w)} ${y}Z`, colour);
    }
    return art;
  }

  // A tower of the city: narrow, uneven, with a cap like a lamp's.
  function tower(x, y, w, h, colour, seed, lit) {
    const r = chance(seed), cap = w * (1 + r() * 0.5), lean = (r() - 0.5) * w * 0.16;
    const top = y - h;
    let art = p(`M${x - w / 2} ${y}L${n(x - w * 0.42 + lean)} ${top}L${n(x + w * 0.42 + lean)} ${top}L${x + w / 2} ${y}Z`, colour) +
      p(`M${n(x - w * 0.66 + lean)} ${top + 6}C${n(x - w * 0.36 + lean)} ${n(top - cap * 0.2)} ${n(x - w * 0.1 + lean)} ${n(top - cap * 0.7)} ${n(x + lean)} ${n(top - cap * 1.5)}C${n(x + w * 0.1 + lean)} ${n(top - cap * 0.7)} ${n(x + w * 0.36 + lean)} ${n(top - cap * 0.2)} ${n(x + w * 0.66 + lean)} ${top + 6}Z`, colour) +
      p(`M${n(x - w * 0.56 + lean)} ${n(top + h * 0.22)}H${n(x + w * 0.56 + lean)}V${n(top + h * 0.22 + w * 0.12)}H${n(x - w * 0.56 + lean)}Z`, colour);
    if (lit) for (let i = 0; i < 3; i++) { const wy = top + h * (0.08 + i * 0.2 + r() * 0.05), wx = x + lean + (r() - 0.5) * w * 0.4; art += p(`M${n(wx - w * 0.06)} ${n(wy + w * 0.26)}V${n(wy + w * 0.08)}Q${n(wx)} ${n(wy - w * 0.1)} ${n(wx + w * 0.06)} ${n(wy + w * 0.08)}V${n(wy + w * 0.26)}Z`, lit); }
    return art;
  }

  function clockFace(x, y, r, colour, hands) {
    let art = `<circle cx="${x}" cy="${y}" r="${r}" fill="none" stroke="${colour}" stroke-width="${n(r * 0.05)}"/><circle cx="${x}" cy="${y}" r="${n(r * 0.76)}" fill="none" stroke="${colour}" stroke-width="${n(r * 0.016)}"/><circle cx="${x}" cy="${y}" r="${n(r * 0.3)}" fill="none" stroke="${colour}" stroke-width="${n(r * 0.02)}"/>`;
    for (let i = 0; i < 60; i++) if (i % 5) art += line(`M${n(x + Math.cos(rad(i * 6)) * r * 0.9)} ${n(y + Math.sin(rad(i * 6)) * r * 0.9)}L${n(x + Math.cos(rad(i * 6)) * r * 0.95)} ${n(y + Math.sin(rad(i * 6)) * r * 0.95)}`, colour, n(r * 0.008));
    // Hours are lamp flames, not numerals.
    for (let i = 0; i < 12; i++) art += g(p(`M0 ${n(-r * 0.075)}C${n(r * 0.03)} ${n(-r * 0.02)} ${n(r * 0.026)} ${n(r * 0.05)} 0 ${n(r * 0.06)}C${n(-r * 0.026)} ${n(r * 0.05)} ${n(-r * 0.03)} ${n(-r * 0.02)} 0 ${n(-r * 0.075)}Z`, colour), `translate(${n(x + Math.sin(rad(i * 30)) * r * 0.835)} ${n(y - Math.cos(rad(i * 30)) * r * 0.835)}) rotate(${i * 30})`);
    (hands || []).forEach(([a, l]) => { art += g(p(`M${n(-r * 0.02)} ${n(r * 0.14)}L${n(-r * 0.014)} ${n(-r * l * 0.62)}C${n(-r * 0.06)} ${n(-r * l * 0.7)} ${n(-r * 0.05)} ${n(-r * l * 0.82)} 0 ${n(-r * l)}C${n(r * 0.05)} ${n(-r * l * 0.82)} ${n(r * 0.06)} ${n(-r * l * 0.7)} ${n(r * 0.014)} ${n(-r * l * 0.62)}L${n(r * 0.02)} ${n(r * 0.14)}Z`, colour), `translate(${x} ${y}) rotate(${a})`); });
    return art + dot(x, y, r * 0.05, colour);
  }

  function column(x, y1, y2, w, colour, light) {
    return p(`M${x - w / 2} ${y2}L${x - w * 0.44} ${y1 + w * 0.7}C${x - w * 0.5} ${y1 + w * 0.4} ${x - w * 0.8} ${y1 + w * 0.3} ${x - w * 0.9} ${y1}H${x + w * 0.9}C${x + w * 0.8} ${y1 + w * 0.3} ${x + w * 0.5} ${y1 + w * 0.4} ${x + w * 0.44} ${y1 + w * 0.7}L${x + w / 2} ${y2}Z`, colour) +
      [-0.24, 0, 0.24].map(q => line(`M${n(x + q * w)} ${n(y1 + w * 0.9)}V${y2 - w * 0.8}`, light, n(w * 0.05), 'opacity=".5"')).join('') +
      p(`M${x - w * 0.6} ${y2 - w * 0.6}H${x + w * 0.6}L${x + w * 0.74} ${y2}H${x - w * 0.74}Z`, colour) + p(`M${x - w * 0.58} ${n((y1 + y2) / 2 - w * 0.1)}H${x + w * 0.58}V${n((y1 + y2) / 2 + w * 0.12)}H${x - w * 0.58}Z`, colour);
  }

  // A hook to swing from: a lamp of cold light in an iron claw. 45 across, with a glow about twice as wide.
  function hook(x, y, o) {
    o = o || {};
    const [id, def] = radial([[0, C.white], [0.4, C.threadCore], [1, C.thread]]);
    return (o.chain ? chain(x, o.chain, y - 58, 9, C.ink) : '') + (o.bare ? '' : glow(x, y, o.chosen ? 150 : 96, C.thread, o.chosen ? 0.75 : 0.46)) +
      g(def + line('M0 -60V-44', C.ink, 7) + `<circle cx="0" cy="-54" r="8" fill="none" stroke="${C.ink}" stroke-width="5"/>` + dot(0, 0, 21, `url(#${id})`) +
        line('M0 -44C-30 -40 -40 -10 -26 18C-22 26 -14 31 -8 32M0 -44C30 -40 40 -10 26 18C22 26 14 31 8 32', C.ink, 7) + line('M-25 -26C-33 -10 -31 6 -24 17', C.edge, 1.8, 'opacity=".8"') +
        (o.chosen ? `<circle cx="0" cy="-4" r="50" fill="none" stroke="${C.threadCore}" stroke-width="3" stroke-dasharray="4 11" stroke-linecap="round"/>` : ''), `translate(${n(x)} ${n(y)})`);
  }

  function ledge(x, y, w, h) {
    const l = x - w / 2, r = x + w / 2;
    return p(`M${l + 30} ${y + h - 4}C${l + 60} ${y + h + 60} ${x - 60} ${y + h + 26} ${x} ${y + h + 78}C${x + 60} ${y + h + 26} ${r - 60} ${y + h + 60} ${r - 30} ${y + h - 4}Z`, C.ink) +
      p(`M${l} ${y}H${r}L${r - 5} ${y + h * 0.5}L${r - 14} ${y + h}H${l + 14}L${l + 5} ${y + h * 0.5}Z`, C.ink) +
      line(`M${l + 3} ${y + 2.5}H${r - 3}`, C.edge, 5) + line(`M${l + 24} ${y + 15}H${r - 24}`, C.mid, 2) +
      Array.from({ length: Math.round(w / 40) - 1 }, (_, i) => dot(l + 40 + i * 40, y + 26, 3, C.mid)).join('') + weed(l + 46, y + h, 44, C.ink, 31 + Math.round(x), true) + weed(r - 60, y + h, 62, C.ink, 57 + Math.round(x), true);
  }

  function floor(l, r, y, deep) {
    let art = p(`M${l} ${y}H${r}V${y + deep}H${l}Z`, C.ink) + line(`M${l} ${y + 2.5}H${r}`, C.edge, 5) + line(`M${l} ${y + 17}H${r}`, C.mid, 2.4) + line(`M${l} ${y + 66}H${r}`, C.cloth, 3);
    for (let x = Math.ceil(l / 80) * 80, i = 0; x < r; x += 80, i++) art += p(`M${x} ${y + 26}C${x + 9} ${y + 38} ${x + 8} ${y + 52} ${x} ${y + 57}C${x - 8} ${y + 52} ${x - 9} ${y + 38} ${x} ${y + 26}Z`, i % 4 ? C.cloth : C.mid) + line(`M${x + 40} ${y + 24}V${y + 58}`, C.cloth, 2.4);
    return art;
  }

  // Everything behind the fight, from far to near. The view is l..r wide and t..b high. It is lightest where the players
  // are. In Unity each layer is a picture of its own that follows the camera by its share, so that the room feels deep.
  // The haze between two layers lies on the nearer edge of the further one: `alone` gives a layer its haze by itself.
  function layers(l, t, r, b, alone) {
    const w = r - l, h = b - t, X = q => l + q * w, Y = q => t + q * h;
    const [sky, skyDef] = linear([[0, '#0f1f2a'], [0.3, '#1b3843'], [0.62, '#305a63'], [0.84, '#2a515b'], [1, '#142a34']]);
    const [mist, mistDef] = linear([[0, C.fog, 0], [0.62, C.fog, 0.3], [1, C.fog, 0.02]]);
    const [beam, beamDef] = linear([[0, '#d8f0ea', 0.26], [1, '#d8f0ea', 0]]);
    const rough = uid('w'), soft = uid('s');
    const defs = skyDef + mistDef + beamDef + `<filter id="${rough}" x="-2%" y="-2%" width="104%" height="104%"><feTurbulence type="fractalNoise" baseFrequency=".018" numOctaves="3" seed="4"/><feDisplacementMap in="SourceGraphic" scale="9" xChannelSelector="R" yChannelSelector="G"/></filter>` +
      `<filter id="${soft}"><feGaussianBlur stdDeviation="5"/></filter>`;
    const veil = o => `<rect x="${l - 40}" y="${t}" width="${w + 80}" height="${h}" fill="url(#${mist})" opacity="${n(o)}"/>`;
    // Haze over the shapes of one layer only. With all layers together one veil does for everything behind it.
    const hazed = (art, ...veils) => {
      if (!alone) return art + veils.map(veil).join('');
      const m = uid('m');
      return `<mask id="${m}" style="mask-type:alpha" maskUnits="userSpaceOnUse" x="${l - 40}" y="${t}" width="${w + 80}" height="${h}">${art}</mask>` + art + g(veils.map(veil).join(''), '', `mask="url(#${m})"`);
    };
    const r1 = chance(12);
    const far = clockFace(X(0.64), Y(0.4), h * 0.34, '#7fa9a8', [[-52, 0.62], [128, 0.44]]);
    let city = '', near = '', motes = '';
    for (let i = 0; i < 17; i++) city += tower(X(i / 16) + (r1() - 0.5) * 90, b, 60 + r1() * 74, h * (0.26 + r1() * 0.36), '#39656d', 100 + i * 7, i % 3 === 0 ? '#a9c7b2' : null);
    const mid = gear(X(0.2), Y(0.34), h * 0.2, 22, '#2c525b', { spokes: 6, turn: 7 }) + gear(X(0.327), Y(0.55), h * 0.115, 14, '#2c525b', { spokes: 5, turn: 3 }) + gear(X(0.93), Y(0.6), h * 0.17, 20, '#2c525b', { spokes: 6 }) +
      chain(X(0.445), t, Y(0.5), 15, '#2c525b') + chain(X(0.82), t, Y(0.36), 15, '#2c525b') + tower(X(0.445), b, 120, h * 0.36, '#2c525b', 5) + tower(X(0.79), b, 150, h * 0.44, '#2c525b', 21);
    // The window the fight stands in front of.
    const bays = Math.round(w / 620);
    for (let i = 0; i <= bays; i++) near += column(X(i / bays), t - 60, b, 118, '#142a34', '#21434d');
    for (let i = 0; i < bays; i++) {
      const a = X(i / bays) + 50, e = X((i + 1) / bays) - 50, c = (a + e) / 2;
      near += p(`M${a - 20} ${t - 10}H${e + 20}V${Y(0.27)}C${e - 10} ${Y(0.13)} ${c + 90} ${Y(0.06)} ${c} ${Y(0.02)}C${c - 90} ${Y(0.06)} ${a + 10} ${Y(0.13)} ${a} ${Y(0.27)}H${a - 20}Z`, '#142a34') +
        line(`M${a} ${Y(0.3)}C${a + 20} ${Y(0.18)} ${c - 70} ${Y(0.1)} ${c} ${Y(0.06)}C${c + 70} ${Y(0.1)} ${e - 20} ${Y(0.18)} ${e} ${Y(0.3)}`, '#21434d', 5) +
        weed(a + 60, t + h * 0.09, 130, '#142a34', 71 + i, true) + weed(e - 30, t + h * 0.13, 170, '#142a34', 91 + i, true);
    }
    const beams = [[0.05, 0.13, 0.34, 0.52], [0.42, 0.47, 0.66, 0.76], [0.7, 0.8, 0.92, 1.1]].map(q => p(`M${n(X(q[0]))} ${t}H${n(X(q[1]))}L${n(X(q[3]))} ${b}H${n(X(q[2]))}Z`, `url(#${beam})`)).join('');
    for (let i = 0; i < 70; i++) { const s = r1(); motes += dot(X(r1()), Y(0.12 + r1() * 0.8), 1.4 + s * 3.4, '#d9efe6', `opacity="${n(0.12 + r1() * 0.4)}"`); }
    const rougher = art => g(art, '', `filter="url(#${rough})"`);
    return {
      defs,
      far: `<rect x="${l}" y="${t}" width="${w}" height="${h}" fill="url(#${sky})"/>` + glow(X(0.6), Y(0.52), w * 0.46, '#9cc9c2', 0.36) + g(g(far, '', 'opacity=".6"'), '', `filter="url(#${soft})"`) + (alone ? [0.9, 0.8, 0.34].map(veil).join('') : ''),
      city: hazed(g(city, '', `filter="url(#${rough})" opacity=".72"`), ...(alone ? [0.9, 0.8, 0.34] : [0.9])),
      mid: hazed(rougher(mid), ...(alone ? [0.8, 0.34] : [0.8])),
      beams,
      near: hazed(rougher(near), 0.34),
      motes
    };
  }
  function backdrop(l, t, r, b) { const q = layers(l, t, r, b); return q.defs + q.far + q.city + q.mid + q.beams + q.near + q.motes; }

  // A wall at the end of a room. x is the side players touch, way is 1 for a wall on the right and -1 for one on the left.
  function wall(x, y1, y2, wide, way) {
    const at = d => n(x + way * d);
    let art = p(`M${at(0)} ${y1}H${at(wide)}V${y2}H${at(0)}Z`, C.ink) + line(`M${at(2.5)} ${y1}V${y2}`, C.edge, 5, 'opacity=".75"') + line(`M${at(17)} ${y1}V${y2}`, C.mid, 2.4) + line(`M${at(66)} ${y1}V${y2}`, C.cloth, 3);
    for (let y = y2 - 60, i = 0; y > y1 + 40; y -= 118, i++) art += line(`M${at(24)} ${y}H${at(58)}`, C.cloth, 2.4) + (i % 3 ? dot(+at(41), y - 59, 5, C.cloth) : p(`M${at(41)} ${y - 80}C${at(52)} ${y - 64} ${at(50)} ${y - 48} ${at(41)} ${y - 42}C${at(32)} ${y - 48} ${at(30)} ${y - 64} ${at(41)} ${y - 80}Z`, C.mid));
    return art;
  }

  // In front of everything. It stays under the floor's top edge and above the rail, so it never hides a player or a danger.
  function foreground(l, t, r, b) {
    const blur = uid('b'), h = b - t, w = r - l;
    const [side, sideDef] = linear([[0, C.abyss, 0.5], [0.08, C.abyss, 0], [0.92, C.abyss, 0], [1, C.abyss, 0.5]], 0, 0, 1, 0);
    const [low, lowDef] = linear([[0, C.abyss, 0.62], [0.16, C.abyss, 0], [0.86, C.abyss, 0], [1, C.abyss, 0.7]]);
    return sideDef + lowDef + `<filter id="${blur}"><feGaussianBlur stdDeviation="3.2"/></filter>` +
      g(gear(l + 150, b + 150, 236, 18, C.abyss, { spokes: 5, turn: 12 }) + weed(l + w * 0.2, b + 12, 104, C.abyss, 3) + weed(r - w * 0.05, b + 12, 118, C.abyss, 8) + weed(r - w * 0.13, b + 12, 96, C.abyss, 9) + weed(l + w * 0.03, t - 8, 150, C.abyss, 14, true) + weed(r - w * 0.03, t - 8, 170, C.abyss, 15, true), '', `filter="url(#${blur})"`) +
      `<rect x="${l}" y="${t}" width="${w}" height="${h}" fill="url(#${side})"/><rect x="${l}" y="${t}" width="${w}" height="${h}" fill="url(#${low})"/>`;
  }

  // The rail the Bell slides along, 12 units up, and the trolley its chain hangs from.
  function rail(l, r, y) {
    return p(`M${l} ${y - 11}H${r}V${y + 11}H${l}Z`, C.ink) + line(`M${l} ${y - 7}H${r}`, C.edge, 3, 'opacity=".7"') +
      Array.from({ length: Math.floor((r - l) / 180) }, (_, i) => p(`M${l + 90 + i * 180 - 10} ${y - 60}H${l + 90 + i * 180 + 10}V${y}H${l + 90 + i * 180 - 10}Z`, C.ink)).join('');
  }
  const trolley = (x, y) => g(p('M-54 -20H54L36 34H-36Z', C.ink) + dot(-32, -20, 17, C.ink) + dot(32, -20, 17, C.ink) + dot(-32, -20, 6, C.edge) + dot(32, -20, 6, C.edge), `translate(${n(x)} ${y})`);

  // ---- The display on screen, for a 1920 by 1080 screen ----

  // One point of health is one lit pane of glass. A lost one is empty, not just darker.
  function pane(x, y, full, colour, s) {
    const shape = 'M0 -19C9 -13 13 -5 13 4C13 14 7 19 0 19C-7 19 -13 14 -13 4C-13 -5 -9 -13 0 -19Z';
    const [id, def] = radial([[0, C.white], [0.5, colour], [1, colour]], { cy: 0.66 });
    return g((full ? glow(0, 2, 32, colour, 0.4) + def + p(shape, `url(#${id})`, `stroke="${C.ink}" stroke-width="4"`) + p('M0 -5C4 1 5 5 4 9C3 13 -3 13 -4 9C-5 5 -4 1 0 -5Z', C.white)
      : p(shape, C.ink, `stroke="${C.edge}" stroke-width="2" opacity=".85"`) + line('M-5 8L3 -4', C.edge, 1.6, 'opacity=".7"')), `translate(${n(x)} ${n(y)}) scale(${s || 1})`);
  }

  // Light, nine beads on a wick. Every third is larger, because three are one heal.
  function wick(x, y, light, colour, s) {
    let art = line('M0 0H232', C.ink, 9) + line('M0 0H232', C.edge, 1.8, 'opacity=".6"');
    for (let i = 0; i < 9; i++) {
      const cx = 14 + i * 26, third = i % 3 === 2, r = third ? 10.5 : 7.5, on = i < light;
      const d = third ? `M${cx} ${-r * 1.3}L${cx + r} 0L${cx} ${r * 1.3}L${cx - r} 0Z` : null;
      if (on) art += glow(cx, 0, r * 2.4, colour, 0.5);
      art += d ? p(d, on ? colour : C.ink, `stroke="${on ? C.ink : C.edge}" stroke-width="2"`) : dot(cx, 0, r, on ? colour : C.ink, `stroke="${on ? C.ink : C.edge}" stroke-width="2"`);
    }
    return g(art, `translate(${n(x)} ${n(y)}) scale(${s || 1})`);
  }

  function badge(x, y, who, s, fallen) {
    const clip = uid('m');
    return g(dot(0, 0, 50, C.ink) + `<clipPath id="${clip}"><circle r="45"/></clipPath>` + dot(0, 0, 45, C.deep) + g(fallen ? A.ghost({ who, x: 0, y: 26, scale: 0.95 }) : A.spirit({ who, x: who === 'glim' ? -13 : 0, y: { tall: 116, wide: 82, round: 98, hook: 98 }[WHO[who].head], scale: 1, glow: 0.4, weapon: null }), '', `clip-path="url(#${clip})"`) +
      `<circle r="45" fill="none" stroke="${WHO[who].colour}" stroke-width="3"/><circle r="50" fill="none" stroke="${C.edge}" stroke-width="1.6"/>` + p('M-9 48L0 62L9 48Z', C.ink, `stroke="${C.edge}" stroke-width="1.6"`), `translate(${n(x)} ${n(y)}) scale(${s})`);
  }

  function playerHud(x, y, who, health, light, s, name) {
    const colour = WHO[who].colour;
    let art = badge(58, 62, who, 1.06, health === 0);
    for (let i = 0; i < 5; i++) art += pane(140 + i * 37, 42, i < health, colour, 1);
    art += wick(126, 88, light, C.gold, 0.86);
    if (name) art += `<text x="126" y="122" class="ui" fill="${C.mist}" font-size="22">${name}</text>`;
    return g(art, `translate(${x} ${y}) scale(${s || 1})`);
  }

  function bossBar(x, y, w, share, name) {
    const inner = w - 60;
    return g(p(`M${-w / 2} 0L${-w / 2 + 30} -13H${w / 2 - 30}L${w / 2} 0L${w / 2 - 30} 13H${-w / 2 + 30}Z`, C.ink, `stroke="${C.edge}" stroke-width="2"`) + p(`M${-inner / 2} -6H${n(-inner / 2 + inner * share)}L${n(-inner / 2 + inner * share - 7)} 6H${-inner / 2}Z`, C.slam) +
      line(`M${-inner / 2} -3.6H${n(-inner / 2 + inner * share - 3)}`, '#ffb4a6', 2, 'opacity=".8"') + p('M0 -30L9 -17L0 -4L-9 -17Z', C.ink, `stroke="${C.edge}" stroke-width="2"`) + dot(0, -17, 3.4, C.slam) +
      `<text x="0" y="-40" text-anchor="middle" class="display" fill="${C.paper}" font-size="38">${name}</text>`, `translate(${x} ${y})`);
  }

  // Marks which Lantern Spirit is yours.
  const marker = (x, y) => p(`M${x - 13} ${y - 14}L${x} ${y - 7}L${x + 13} ${y - 14}L${x} ${y + 6}Z`, C.white, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round"`);

  root.WorldArt = { gear, chain, weed, tower, clockFace, column, hook, ledge, floor, wall, layers, backdrop, foreground, rail, trolley, pane, wick, badge, playerHud, bossBar, marker, chance };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.WorldArt;
})(typeof window !== 'undefined' ? window : globalThis);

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

/* Project Lantern: a short fight that plays by itself, to judge the look in motion. The two Lantern Spirits run, jump,
   dash and swing with the numbers of Movement.asset and Tether.asset, simplified. Needs every other art file first. */
(function (root) {
  'use strict';
  const need = (name, file) => root[name] || (typeof require !== 'undefined' ? require(file) : null);
  const A = need('LanternArt', './lantern-art.js'), B = need('BellArt', './bell-art.js'), M = need('LanternMotion', './lantern-motion.js'), W = need('WorldArt', './world-art.js'), K = need('BellMotion', './bell-motion.js');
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
      this.puppet = new M.Puppet();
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
      this.puppet.health = this.health / 5;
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
      if (o.hurt) { this.clip = 'hurt'; this.busy = 0.18; this.vx = -this.face * 7; this.vy = 6; this.health -= 1; this.flash = 0.6; this.target = this.x - this.face * 1.1; }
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
    heart() { return A.heartOf({ who: this.who, pose: this.puppet.pose, x: this.x * 100, y: -this.y * 100, scale: SCALE, flip: this.face < 0 }); }
    draw(time) {
      const at = q => ({ who: this.who, pose: q.pose, x: q.x * 100, y: -q.y * 100, scale: SCALE, flip: q.face < 0 });
      let art = this.trail.map(q => `<g opacity="${n(0.34 * (1 - q.age / 0.2))}">${A.spirit({ ...at(q), glow: 0, time })}</g>`).join('');
      art += A.spirit({ ...at({ pose: this.puppet.pose, x: this.x, y: this.y, face: this.face }), time });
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
      for (const a of [this.wick, this.reed]) if (a.hold) { const h = a.heart(), to = a.hold === 'bell' ? [cx, -(s.rim + 0.8) * 100] : [a.hold[0] * 100, -a.hold[1] * 100]; art += B.thread(h[0], h[1], to[0], to[1], { time: this.t }); }
      art += this.reed.draw(this.t) + this.wick.draw(this.t);
      if (this.struck < 0.12) art += B.spark(this.reed.x * 100 + this.reed.face * 128, -92, 46 * (1 - this.struck / 0.2), C.thread);
      art += W.marker(this.wick.x * 100, -this.wick.y * 100 - 126);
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

/* Project Lantern: small pieces that put the drawings on a page. Loaded after every other art file. */
(function (root) {
  'use strict';
  const A = root.LanternArt, B = root.BellArt, M = root.LanternMotion, W = root.WorldArt, K = root.BellMotion, S = root.LanternStage;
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
    swing: { for: 2.4, v: t => [7 * Math.cos(t * 5.2), -4 * Math.sin(t * 10.4)] }, throw: { for: 0.8, v: () => [0, 0], then: 'idle', at: 0.18 }, heal: { for: 1.4, v: () => [0, 0], then: 'idle', at: 0.8 }, hurt: { for: 0.8, v: t => [t < 0.18 ? -8 : 0, t < 0.18 ? 5 : 0], then: 'idle', at: 0.18 }
  };

  /** One Lantern Spirit playing one move again and again. Options: who, move, scale, box. */
  function Spirit(host, o) {
    o = Object.assign({ who: 'wick', move: 'idle', box: [-110, -165, 220, 190] }, o);
    let puppet = new M.Puppet(), time = 0, all = 0;
    const show = () => SHOW[o.move];
    const begin = () => { time = 0; puppet.play(o.move, true); };
    for (let i = 0; i < 50; i++) puppet.update(1 / 60, ...show().v(0));
    begin();
    const step = dt => {
      time += dt; all += dt;
      if (time >= show().for) { if (M.CLIPS[o.move].loop) time -= show().for; else begin(); }
      if (show().then && time >= show().at) puppet.play(show().then);
      puppet.update(dt, ...show().v(time));
    };
    const draw = () => {
      let art = `<ellipse cx="0" cy="4" rx="40" ry="5" fill="#080c14" opacity=".35"/>` + A.spirit({ who: o.who, pose: puppet.pose, time: all, weapon: o.weapon });
      if (show().slash !== undefined && time < 0.16) art += B.slash(12, -68, show().slash, A.WHO[o.who].colour, 1, Math.max(0, 1 - Math.max(0, time - 0.06) / 0.1));
      host.innerHTML = svg(o.box, art);
    };
    const run = live(host, step, draw, { rest() { begin(); for (let t = 0; t < (show().rest ?? 0.09); t += 0.01) step(0.01); } });
    return { set(change) { Object.assign(o, change); begin(); draw(); }, run };
  }

  /** A fallen Lantern Spirit, floating about. Its smoke follows like the cloak did. `revive` shows a friend bringing it back. */
  function Ghost(host, o) {
    let time = 0;
    const puppet = new M.Puppet(), at = t => [26 * Math.sin(t * 1.5), 9 * Math.sin(t * 3)];
    const step = dt => { time += dt; const v = [3.4 * Math.cos(time * 1.5), 1.6 * Math.cos(time * 3)]; puppet.update(dt, v[0], -v[1]); };
    for (let i = 0; i < 40; i++) step(1 / 60);
    const draw = () => {
      const [x, y] = at(time), q = puppet.pose;
      host.innerHTML = svg([-112, -112, 224, 216], A.ghost({ who: o.who, x, y, time, strips: q.strips, head: 5 * Math.cos(time * 1.5), ring: q.flame.ring, revive: o.revive ? (time % 2.4) / 2.4 : 0 }));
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
      if (o.move === 'snare') { if (s.marked !== null) art += B.mark(320, -190, s.marked); art += A.spirit({ who: 'glim', pose: s.holding && s.left ? 'hurt' : 'idle', x: 320, y: 0, scale: 0.8, time: t }); if (s.holding && s.left) art += B.snare(320, -50, s.left); }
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

  root.Lantern = { Art: A, BellArt: B, Motion: M, World: W, BellMotion: K, Stage: S, SHOW, live, svg, el, Spirit, Ghost, Bell, Fight, PlayerDisplay, BossBar, Picture, prompt, menuItem };
})(typeof window !== 'undefined' ? window : globalThis);
