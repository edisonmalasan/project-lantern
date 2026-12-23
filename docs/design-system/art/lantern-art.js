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
