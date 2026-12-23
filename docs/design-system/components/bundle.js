/* @ds-bundle: {"format":4,"namespace":"Lantern","components":[{"name":"Spirit"},{"name":"Ghost"},{"name":"Bell"},{"name":"Fight"},{"name":"PlayerDisplay"},{"name":"BossBar"},{"name":"Picture"},{"name":"prompt"},{"name":"menuItem"}]} */
/* Made by tools/build.mjs from art/*.js. Change those, not this. */
/* Project Lantern: every drawing of the design system, as code that returns SVG text.
   One world unit in Unity is 100 here. A Lantern Spirit's feet are at 0,0 and up is negative.
   Runs in Node (tools/build.mjs) and in a page (window.LanternArt). */
(function (root) {
  'use strict';

  const C = {
    abyss: '#080c14', ink: '#0b111b', deep: '#111c28', cloth: '#1c2a38', haze: '#203a44', mid: '#2f5560',
    far: '#4b7a82', fog: '#8fb6b5', mist: '#9fb8bd', paper: '#efe8d8', lit: '#cfe6df', edge: '#7fa9ae',
    bronze: '#8a6b3c', bronzeLight: '#c19c5c', bronzeDark: '#3d3020', verdigris: '#3f7f78',
    steel: '#d9e6e8', steelDark: '#6f8a94',
    thread: '#63e2ff', threadCore: '#e9fcff', gold: '#ffcf5c',
    slam: '#f3443b', sweep: '#e950b1', toll: '#c390ff', snare: '#fe7d1d', white: '#ffffff'
  };

  // The four Lantern Spirits. `cloak` runs from shade to light. `flame` runs from the heart outwards.
  const WHO = {
    wick: { name: 'Wick', colour: '#ffc566', cloak: ['#130e10', '#3a2719', '#a8712c'], line: '#f5bd62', flame: ['#fffaf0', '#ffe2a6', '#f2c84a'], glass: '#3a2e10', hip: 42, body: 38, head: 'round' },
    reed: { name: 'Reed', colour: '#7fdcb4', cloak: ['#0a1518', '#143b37', '#2f8f74'], line: '#92e6c6', flame: ['#f5fffa', '#c2f3dc', '#4fb98c'], glass: '#0f2f29', hip: 52, body: 44, head: 'tall' },
    tallow: { name: 'Tallow', colour: '#f3ead0', cloak: ['#161517', '#403c39', '#a0967f'], line: '#eadfc4', flame: ['#ffffff', '#fbf3dc', '#c9b88c'], glass: '#37322a', hip: 31, body: 34, head: 'wide' },
    glim: { name: 'Glim', colour: '#8fb0ff', cloak: ['#0c1126', '#1d2c5e', '#4d6cc4'], line: '#a9c0ff', flame: ['#f6f9ff', '#c0d2ff', '#5f86ee'], glass: '#131f45', hip: 42, body: 40, head: 'hook' }
  };

  // How each coat is cut, and the size of its five panels. Everyone's coat must be told apart by its outline alone.
  // Wick: a pleated travelling coat. Reed: a long narrow coat. Tallow: a broad mantle. Glim: a short cape, long behind.
  const CUT = {
    wick: { lengths: [56, 64, 67, 60, 50], width: 22, gap: 3.6, spread: 0.92, cowl: 17, top: 0.42, middle: 0.8, end: 1, slant: 0.05, folds: [-0.42, 0.2], trim: [0.93] },
    reed: { lengths: [78, 84, 87, 82, 72], width: 17, gap: 3.6, spread: 0.72, cowl: 14, top: 0.56, middle: 0.9, end: 1, slant: 0.03, folds: [0.1], trim: [0.9, 0.95] },
    tallow: { lengths: [44, 50, 52, 48, 41], width: 30, gap: 6, spread: 1.15, cowl: 23, top: 0.5, middle: 0.94, end: 1, slant: 0.09, folds: [-0.3, 0.35], trim: [0.9] },
    glim: { lengths: [58, 42, 45, 40, 34], width: 23, gap: 3.4, spread: 1, cowl: 17, top: 0.44, middle: 0.9, end: 1, slant: 0.16, folds: [0], trim: [0.92] }
  };
  for (const who in CUT) WHO[who].cut = CUT[who];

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
    const a = Math.atan2(y2 - y1, x2 - x1) + Math.PI / 2, c = Math.cos(a) * 0.55, s = Math.sin(a) * 0.55;
    w1 *= 0.72; w2 *= 0.72;
    return taper(x1, y1, x2, y2, w1, w2, C.ink) + line(`M${n(x1 - c * w1)} ${n(y1 - s * w1)}L${n(x2 - c * w2)} ${n(y2 - s * w2)}`, w.line, 0.8, 'opacity=".6"');
  }
  const foot = w => p('M-1.5 -4C-0.4 -4.4 1 -3.6 1.8 -2.2L9 0.2C9 0.9 7.6 1 6.4 1H-1C-2 0.4 -2.2 -2.6 -1.5 -4Z', C.ink) + line('M1.4 -2.2L7 -0.2', w.line, 0.8, 'opacity=".6"');

  function leg(x, y, angles, length, w) {
    const [kx, ky] = at(x, y, angles[0], length * 0.48);
    const [fx, fy] = at(kx, ky, angles[1], length * 0.52);
    const toe = angles[2] ?? 0;
    return limb(x, y, kx, ky, 4, 2.7, w) + limb(kx, ky, fx, fy, 2.8, 1.5, w) +
      g(foot(w), `translate(${n(fx)} ${n(fy)}) rotate(${toe})`);
  }

  // One strip of the cloak: a rigid piece hinged at the collar. The lamp lights its top, its torn tip is in shadow.
  // One panel of a coat: a clean hem with a lit trim, never torn points. How it is cut comes from CUT.
  function strip(x, y, angle, length, width, bend, w, front) {
    const h = width / 2, l = length, k = w.cut, q = (a, b) => `${n(a * h + bend * b * b)} ${n(b * l)}`;
    const [id, def] = linear(front
      ? [[0, w.cloak[2]], [0.34, w.cloak[1]], [0.72, w.cloak[1]], [1, w.cloak[0]]]
      : [[0, w.cloak[1]], [0.5, w.cloak[0]], [1, w.cloak[0]]]);
    // The hem is cut at a slant, so that the panels overlap in clean steps.
    const hem = (b, e) => `C${q(-e * 0.3, b + k.slant * 0.1)} ${q(e * 0.3, b + k.slant * 0.5)} ${q(e, b + k.slant)}`;
    const d = `M${q(-k.top, -0.06)}C${q(-k.top - 0.1, 0.2)} ${q(-k.middle, 0.5)} ${q(-k.end, 0.98 - k.slant)}${hem(1 - k.slant * 0.8, k.end)}C${q(k.middle, 0.5)} ${q(k.top + 0.1, 0.2)} ${q(k.top, -0.06)}Z`;
    const wide = b => k.top + (k.end - k.top) * b;
    const folds = k.folds.map(a => line(`M${q(a * wide(0.16), 0.16)}C${q(a * wide(0.45), 0.45)} ${q(a * wide(0.7), 0.7)} ${q(a * wide(0.94), 0.955 - k.slant)}`, C.ink, 1.3, `opacity="${front ? 0.5 : 0.35}"`) + line(`M${q(a * wide(0.16) + 0.08, 0.2)}C${q(a * wide(0.45) + 0.08, 0.45)} ${q(a * wide(0.7) + 0.08, 0.7)} ${q(a * wide(0.9) + 0.08, 0.9 - k.slant)}`, w.line, 0.7, `opacity="${front ? 0.4 : 0.15}"`)).join('');
    const trim = k.trim.map(b => line(`M${q(-wide(b) + 0.05, b - k.slant)}${hem(b - k.slant * 0.8, wide(b) - 0.05)}`, w.line, 0.9, `opacity="${front ? 0.55 : 0.2}"`)).join('');
    return g(def + p(d, `url(#${id})`, `stroke="${C.ink}" stroke-width="0.8" stroke-linejoin="round"`) + folds + trim +
      line(`M${q(-k.top - 0.02, 0.02)}C${q(-k.top - 0.08, 0.2)} ${q(-k.middle + 0.07, 0.5)} ${q(-k.end + 0.06, 0.92)}`, w.line, 0.9, `opacity="${front ? 0.6 : 0.25}"`), `translate(${n(x)} ${n(y)}) rotate(${n(-angle)})`);
  }

  function eyes(kind, x, y, s, colour) {
    const e = (dx, d, turn, sx, sy) => g(p(d, colour || '#ffffff'), `translate(${n(x + dx * s)} ${n(y)}) rotate(${turn}) scale(${n(sx * s)} ${n(sy * s)})`);
    const tongue = 'M0 8.4C-2.6 8 -3.4 4.8 -2.7 1.6C-2 -1.8 -0.4 -4.6 0.6 -9.6C1.6 -5 3 -2 3 1.6C3 5.2 2.4 8 0 8.4Z', closed = 'M-4 0.6C-2 -1.6 2 -1.6 4 0.6C2 0 -2 0 -4 0.6Z';
    const [a, b] = { open: [[-6, tongue, -4, 1, 1], [6, tongue, 4, 1, 1]], fierce: [[-6, tongue, -34, 1, 0.82], [6, tongue, 34, 1, 0.82]], soft: [[-6, closed, 0, 1, 1.3], [6, closed, 0, 1, 1.3]], hurt: [[-6, tongue, 58, 0.8, 0.6], [6, tongue, -58, 0.8, 0.6]], wide: [[-6.4, tongue, -2, 1.24, 1.12], [6.4, tongue, 2, 1.24, 1.12]] }[kind];
    return e(...a) + e(...b);
  }

  // The flame is the face. `h` is its height (1 is calm), `tilt` leans it away from the movement.
  function flame(x, y, w, s, f) {
    const h = 32 * f.h, t = f.tilt, [id, def] = radial([[0, w.flame[1], 0.8], [0.5, w.flame[2], 1], [1, w.flame[2], 0.25]], { cx: 0.5, cy: 0.66, r: 0.6 });
    const d = `M0 1C-11 0 -15 -7 -14 -14C-13 -21 -7 -${n(h * 0.62)} ${n(t * 0.5 - 3)} -${n(h * 0.84)}C${n(t * 0.8 - 1)} -${n(h * 0.94)} ${n(t)} -${n(h * 1.04)} ${n(t + 1)} -${n(h * 1.1)}C${n(t * 0.7 + 4)} -${n(h * 0.88)} ${n(t * 0.3 + 8)} -${n(h * 0.72)} 12 -20C16 -11 12 0 0 1Z`;
    return g(def + p(d, `url(#${id})`) + (f.eyes ? eyes(f.eyes, 2.6, -11.5, 0.98, w.flame[0]) : ''), `translate(${n(x)} ${n(y)}) scale(${s})`);
  }

  // Fine metal: a dark shape with one hair-thin light along its top.
  const collar = width => p(`M${-width * 0.8} -7L${width * 0.8} -7L${width} -3C${width * 0.6} -1.4 ${width * 0.7} 1 ${width * 0.5} 3.4C${width * 0.2} 5 ${-width * 0.2} 5 ${-width * 0.5} 3.4C${-width * 0.7} 1 ${-width * 0.6} -1.4 ${-width} -3Z`, C.ink) +
    line(`M${-width * 0.86} -3.6C${-width * 0.3} -5 ${width * 0.3} -5 ${width * 0.86} -3.6`, C.edge, 0.8, 'opacity=".6"');

  // The mantle that joins the strips. It catches the most light.
  // The shoulders: a short cape of four angular panels, lit from the lamp above.
  const cowl = (w, half) => {
    const [id, def] = linear([[0, w.line], [0.14, w.cloak[2]], [1, w.cloak[1]]]);
    const panel = (d, edge) => p(d, `url(#${id})`, `stroke="${C.ink}" stroke-width="0.9" stroke-linejoin="round"`) + line(edge, w.line, 0.9, 'opacity=".8"');
    const h = half, at = (x, y) => `${n(x * h)} ${y}`;
    const outer = panel(`M${at(0.1, -2)}L${at(0.66, -3)}C${at(0.92, 2)} ${at(1.06, 9)} ${at(1.14, 18)}L${at(0.66, 22)}Z`, `M${at(1.12, 17.4)}L${at(0.68, 21)}`), inner = panel(`M${at(-0.06, -2)}L${at(0.44, -2.5)}C${at(0.6, 6)} ${at(0.7, 14)} ${at(0.74, 21)}L${at(0.06, 25)}Z`, `M${at(0.72, 20.4)}L${at(0.1, 24)}`);
    return def + g(outer, 'scale(-1 1)') + outer + g(inner, 'scale(-1 1)') + inner;
  };

  function glassFill(w, lit) {
    return lit
      ? radial([[0, w.flame[2], 1], [0.42, w.flame[2], 0.82], [1, w.glass, 0.98]], { cx: 0.5, cy: 0.62, r: 0.78 })
      : radial([[0, C.mid, 0.4], [1, C.abyss, 0.9]]);
  }

  // Heads sit on the collar at 0,0. Each has its own outline, because shape is what tells friends apart.
  // `base` is behind the lamp. The lamp hangs at `lamp.at` and turns by `lamp.swing` of the loose angle. Inside it are the
  // glass, the flame and the `front`. `loose` is the small piece on top that swings by itself.
  const HEAD = {
    round(w, lit) {
      const [id, def] = glassFill(w, lit);
      return {
        glass: def + p('M-11 -6C-20 -11 -23 -29 -15 -42L15 -42C23 -29 20 -11 11 -6Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="1.8"`),
        flame: { x: 0, y: -12, s: 0.96, h: 0.92 },
        front: line('M-9.6 -6.6C-15 -18 -15 -32 -10 -42', C.ink, 1.3) + line('M9.6 -6.6C15 -18 15 -32 10 -42', C.ink, 1.3) + line('M-19.4 -25C-8 -21.6 8 -21.6 19.4 -25', C.ink, 0) +
          line('M-18.4 -14C-21.6 -21 -21 -32 -17 -39', w.line, 0.9, `opacity="${lit ? 0.9 : 0.3}"`) +
          p('M-25 -40.4C-14 -43 14 -43 25 -40.4C21 -43.4 17 -45 15.4 -47C14.6 -54 8 -59 2.4 -60.4L1.6 -66L0 -71L-1.6 -66L-2.4 -60.4C-8 -59 -14.6 -54 -15.4 -47C-17 -45 -21 -43.4 -25 -40.4Z', C.ink) +
          line('M-12.6 -48.4C-11.4 -53.6 -7 -57.4 -2.4 -58.6', C.edge, 1, 'opacity=".85"') + line('M-14 -46.8C-6 -48.6 6 -48.6 14 -46.8', C.edge, 0.7, 'opacity=".45"') +
          (lit ? line('M-21 -41.6C-10 -43.4 10 -43.4 21 -41.6', w.flame[2], 0.9, 'opacity=".9"') : '') + collar(14),
        loose: { at: [0, -46], swing: 0.8, art: line('M-17 1C-23 -18 -13 -36 0 -37C13 -36 23 -18 17 1', C.ink, 1.9) + line('M-19 -8C-20 -22 -11 -34 -1 -35.6', C.edge, 0.7, 'opacity=".6"') + dot(-17, 1, 2, C.ink) + dot(17, 1, 2, C.ink) }
      };
    },
    tall(w, lit) {
      const [id, def] = glassFill(w, lit);
      return {
        glass: def + p('M-9 -5L-15 -45L15 -45L9 -5Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="1.8" stroke-linejoin="round"`),
        flame: { x: 0, y: -13, s: 0.88, h: 1 },
        front: line('M-11.2 -40C-8 -47 8 -47 11.2 -40', C.ink, 1.1) + line('M0 -45V-40', C.ink, 1.1) + line('M-9.2 -10L-13.8 -42', w.line, 0.9, `opacity="${lit ? 0.9 : 0.3}"`) +
          p('M-21 -43L-20 -49L-17.4 -45.6L-13 -47C-8 -56 -4 -74 0 -100C4 -74 8 -56 13 -47L17.4 -45.6L20 -49L21 -43C10 -45 -10 -45 -21 -43Z', C.ink) +
          line('M-10.6 -49C-6.6 -58 -3 -74 -0.6 -90', C.edge, 1, 'opacity=".85"') + line('M-6.4 -62C-2 -63.4 2 -63.4 6.4 -62', C.edge, 0.7, 'opacity=".4"') + p('M-2.6 -55C-2.4 -59 -1 -61 0 -62C1 -61 2.4 -59 2.6 -55Z', w.line, 'opacity=".55"') +
          (lit ? line('M-17 -44.4C-8 -46 8 -46 17 -44.4', w.flame[2], 0.9, 'opacity=".9"') : '') + collar(12),
        loose: { at: [0, -92], swing: 0.9, art: p('M0 -1.4C-9 -4 -15 1 -23 -1C-19 1.6 -21 3 -25 4.4C-17 5.6 -9 2.4 0 2Z', w.cloak[2]) + line('M0 -1.4C-9 -4 -15 1 -23 -1', w.line, 0.8, 'opacity=".8"') }
      };
    },
    wide(w, lit) {
      const [id, def] = glassFill(w, lit);
      return {
        glass: def + p('M-17 -4C-27 -8 -31 -16 -28 -24C-25 -31 -18 -33 0 -33C18 -33 25 -31 28 -24C31 -16 27 -8 17 -4Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="1.8"`),
        flame: { x: 0, y: -5, s: 0.94, h: 0.74, most: 1.05 },
        front: line('M-16 -5C-21 -13 -21 -23 -17 -32', C.ink, 1.3) + line('M16 -5C21 -13 21 -23 17 -32', C.ink, 1.3) + line('M-25 -12C-28 -18 -27 -25 -23 -29', w.line, 0.9, `opacity="${lit ? 0.9 : 0.3}"`) +
          p('M-47 -27C-34 -31 -24 -33 -18 -38.6C-14 -43 -8 -45.4 -4 -46L-3 -51L-5 -53.4L0 -59L5 -53.4L3 -51L4 -46C8 -45.4 14 -43 18 -38.6C24 -33 34 -31 47 -27C32 -30 16 -31.6 0 -31.6C-16 -31.6 -32 -30 -47 -27Z', C.ink) +
          line('M-15 -38.6C-11.6 -41.8 -7 -43.6 -2.6 -44', C.edge, 1, 'opacity=".85"') + (lit ? line('M-38 -29C-24 -32 -12 -32.6 0 -32.6C12 -32.6 24 -32 38 -29', w.flame[2], 0.9, 'opacity=".9"') : '') + collar(17)
      };
    },
    // The body's own hood climbs over and carries the lamp in front, like a street lamp that has woken up.
    hook(w, lit) {
      const [id, def] = glassFill(w, lit);
      return {
        base: p('M-15 3C-19 -12 -19 -30 -12 -44C-5 -58 12 -65 24 -59C32 -55 34 -47 31 -41C28 -48 21 -50 14 -46C5 -41 3 -29 7 -17C10 -9 13 -3 14 3C5 7 -7 7 -15 3Z', C.ink) +
          line('M-12 -20C-12 -34 -5 -48 8 -54C14 -56.6 20 -56 24 -53', C.edge, 1, 'opacity=".85"') + line('M-6 0C-9 -14 -7 -30 0 -40', w.line, 0.8, 'opacity=".4"') + line('M29.6 -45L29.6 -38', C.ink, 1.6) + g(collar(14), 'translate(0 1)'),
        lamp: { at: [29.6, -34], swing: 1 },
        glass: def + p('M-10 4C-17 8 -19 19 -15 28C-12 33 -7 35 0 35C7 35 12 33 15 28C19 19 17 8 10 4Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="1.8"`),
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
    // The hour hand of a tower clock: bronze, broad at the grip and running to a point, one side lit and the other dark,
    // with the heavy round end that balanced it. No eye, not thin, not silver.
    blade: () => {
      const [id, def] = linear([[0, '#fff0c4'], [1, '#d6a04c']]), [dark, darkDef] = linear([[0, '#94672f'], [1, '#54371a']]), edge = `stroke="${C.ink}" stroke-width="1.7" stroke-linejoin="round"`;
      return def + darkDef + p('M-6 -2.2H12V2.2H-6Z', C.ink) + dot(-9, 0, 5, `url(#${dark})`, edge) + p('M-13 -1.6A4.6 4.6 0 0 1 -6 -3.2', 'none', 'stroke="#ffe3a6" stroke-width="1.2" stroke-linecap="round"') +
        p('M8 0L21 -8.4L74.6 0L21 8.4Z', C.ink, edge) + p('M8 0L21 -8.4L74.6 0Z', `url(#${id})`) + p('M8 0L21 8.4L74.6 0Z', `url(#${dark})`) + p('M12 -6.4L16 -9.6L17.4 9.6L12 6.4Z', C.bronzeDark, `stroke="${C.ink}" stroke-width="1"`) + line('M15.6 -8L16.4 7', C.bronzeLight, 0.9);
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
    fall: { lean: 6, head: 6, lift: 44, legs: [[-16, -40, 40], [26, -6, 30]], arms: [[-118, -146], [84, 120]], weapon: 128, strips: [-50, -26, -2, 26, 50], bend: 7, flame: { h: 1.16, tilt: -3, eyes: 'wide' } },
    dash: { lean: 66, head: -50, lift: 16, legs: [[-74, -82, 66], [-60, -88, 66]], arms: [[-88, -84], [-62, -78]], weapon: -90, strips: [-97, -92, -87, -82, -76], bend: -3, flame: { h: 0.72, tilt: -20, eyes: 'fierce' } },
    attack: { lean: 23, head: -14, lift: 0, legs: [[-46, -40, 0], [44, 4, 0]], arms: [[-86, -54], [78, 92]], weapon: 97, strips: [-66, -52, -36, -18, 6], bend: -10, flame: { h: 1.18, tilt: -8, eyes: 'fierce' } },
    downhit: { lean: -5, head: 9, lift: 52, legs: [[-38, -92, 50], [30, -48, 40]], arms: [[-94, -120], [24, 4]], weapon: 2, strips: [-52, -30, -6, 20, 46], bend: 5, flame: { h: 1.1, tilt: 2, eyes: 'fierce' } },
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
    const [cx, cy] = at(0, hipY, 180 - base.lean, w.body + breathe * 0.6);
    const shoulder = at(0, hipY, 180 - base.lean, w.body - 7);
    const strips = base.strips.map((a, i) => ({ a: a * w.cut.spread + sway * (i - 2 ? 1.6 : 1), l: w.cut.lengths[i], x: (i - 2) * w.cut.gap }));
    const piece = (i, front) => strip(cx + strips[i].x, cy + 4, strips[i].a, strips[i].l, w.cut.width, base.bend + sway, w, front);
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
      g(cowl(w, w.cut.cowl), `translate(${n(cx)} ${n(cy)}) rotate(${n(base.lean * 0.92)})`) +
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

  const BODY = 'M-46 -160C-70 -158 -84 -147 -88 -124C-93 -92 -90 -40 -94 12C-97 62 -104 104 -120 138L-120 160H120L120 138C104 104 97 62 94 12C90 -40 93 -92 88 -124C84 -147 70 -158 46 -160Z';

  function clapper(o) {
    const [id, def] = linear([[0, '#1a140f'], [0.3, '#5c4527'], [0.42, '#b48d50'], [0.56, '#4e3a20'], [1, '#120f0d']], 0, 0, 1, 0.2), swing = o.swing || 0;
    return g(def + line('M0 -14V20', C.ink, 9) + line('M-1.6 -10V14', C.bronze, 1.8) + p('M-9 14C-10 20 -16 22 -16 27C-16 32 16 32 16 27C16 22 10 20 9 14Z', C.ink) +
      p('M-10 28C-14 42 -38 50 -40 68C-41 82 -22 86 -8 87L0 96L8 87C22 86 41 82 40 68C38 50 14 42 10 28Z', `url(#${id})`, `stroke="${C.ink}" stroke-width="2.6" stroke-linejoin="round"`) +
      line('M-39 64C-20 72 20 72 39 64', C.ink, 1.8) + line('M-38 67C-20 75 4 76 14 74.6', '#f0d9a4', 0.8, 'opacity=".7"') + line('M-34 77C-16 83 16 83 34 77', C.ink, 1.4) +
      p('M0 38C5 46 5 53 0 58C-5 53 -5 46 0 38Z', C.ink) + p('M0 42C3 47 3 52 0 55C-3 52 -3 47 0 42Z', C.gold) + glow(0, 49, 22, C.gold, 0.5) + line('M-30 56C-26 50 -16 46 -12 38', '#f6e3b6', 1.2, 'opacity=".8"'),
      `translate(0 160) rotate(${n(swing)})`);
  }

  function eye(side, kind, colour, dim) {
    // Drawn for the right eye and turned round for the left. A long lid, as on a sleeping face.
    const socket = 'M9 -24C17 -38 38 -48 62 -47C59 -31 43 -17 25 -17C14 -17 8 -19 9 -24Z';
    let inside = p(socket, C.ink);
    if (kind === 'closed') inside += line('M10 -24C24 -14 48 -22 62 -48', C.edge, 1.4, 'opacity=".8"') + line('M20 -16L17 -8M31 -17L31 -7M42 -22L46 -12M52 -31L59 -22', C.ink, 2) + line('M12 -29C26 -22 46 -30 58 -50', C.edge, 0.8, 'opacity=".45"');
    else if (dim) inside += line('M18 -40L50 -22M46 -44L26 -19', C.steelDark, 1.8, 'opacity=".8"');
    else {
      const slit = { open: 'M14 -23C22 -37 40 -46 58 -47C52 -32 38 -21 25 -20C18 -20 13 -21 14 -23Z', fierce: 'M14 -20C26 -27 42 -39 60 -49C55 -31 40 -19 26 -18C19 -18 14 -18 14 -20Z', wide: 'M11 -24C18 -42 38 -52 61 -50C56 -32 42 -17 25 -17C16 -17 10 -19 11 -24Z', half: 'M14 -21C30 -22 46 -30 60 -44C54 -29 40 -19 26 -18C19 -18 14 -19 14 -21Z' }[kind];
      inside += glow(36, -32, 62, colour, 0.75) + p(slit, colour) + p('M31 -41C35 -36 36 -28 33 -21C29 -26 28 -34 31 -41Z', C.white);
    }
    return g(inside + line('M9 -24C17 -38 38 -48 62 -47C70 -47 75 -51 78 -58', C.ink, 3) + line('M8 -31C17 -46 40 -55 64 -53', '#e8cf9c', 0.9, 'opacity=".5"'), side < 0 ? 'scale(-1 1)' : '');
  }

  // Everything the Bell is drawn from, each piece by itself: the game puts the same pieces together (sheets.js, BellLook.cs).
  function pieces(o) {
    o = o || {};
    const grown = o.attack ? o.grown ?? 1 : 0, hue = ATTACK[o.attack];
    const cold = o.broken || o.defeated;
    let light = cold ? '#a88c55' : '#c09a5a', base = cold ? '#564527' : '#66492a', dark = cold ? '#1d1812' : '#1d1610';
    if (o.defeated) { light = '#4b5559'; base = '#2c3438'; dark = '#12171b'; }
    if (hue) { light = mix(light, hue, 0.24 * grown); base = mix(base, hue, 0.16 * grown); }
    const [metal, metalDef] = linear([[0, light], [0.025, base], [0.12, dark], [0.28, base], [0.38, light], [0.47, base], [0.74, dark], [0.95, dark], [1, base]], 0, 0, 1, 0.08);
    const [shade, shadeDef] = linear([[0, C.ink, 0.62], [0.2, C.ink, 0.06], [0.55, C.ink, 0.16], [0.86, C.ink, 0.62], [1, C.ink, 0.3]]);
    const clip = uid('c');
    const flare = o.attack === 'slam' ? 1 + 0.32 * grown : 1;
    const eyesKind = o.defeated || !(o.awake || o.attack) ? 'closed' : { slam: 'fierce', sweep: 'half', toll: 'wide', snare: 'half' }[o.attack] || 'open';
    const eyeColour = hue || C.gold;

    const rim = mix(light, '#fff2d0', 0.45);
    const cutIn = (d, wide, o2) => line(d, C.ink, wide, 'opacity=".85"') + g(line(d, rim, wide * 0.42, `opacity="${o2 || 0.5}"`), `translate(0 ${n(wide * 0.7)})`);
    const patina = o.defeated ? '' : p('M-92 -118C-86 -140 -66 -154 -44 -156C-50 -138 -58 -132 -60 -112C-64 -122 -70 -118 -72 -96C-76 -108 -82 -104 -84 -72C-88 -90 -92 -92 -96 -84Z', C.verdigris, 'opacity=".5"') +
      p('M92 -120C86 -140 70 -152 54 -156C58 -140 66 -134 68 -116C72 -124 78 -116 80 -92C84 -102 88 -100 94 -96Z', C.verdigris, 'opacity=".34"') + p('M-118 138C-106 112 -100 92 -98 66C-92 88 -90 104 -80 110C-84 122 -76 130 -78 144H-120Z', C.verdigris, 'opacity=".42"') +
      p('M-34 88C-32 100 -36 116 -30 134L-24 118C-22 128 -18 124 -16 112L-12 90Z', C.verdigris, 'opacity=".26"');
    // Two bands: the hours as flames, and the minutes.
    const hours = [-72, -48, -24, 0, 24, 48, 72].map(x => { const y = -130 + 5 * (1 - (x / 90) ** 2); return p(`M${x} ${n(y - 9)}C${x + 4.4} ${n(y - 2)} ${x + 4} ${n(y + 6)} ${x} ${n(y + 7)}C${x - 4} ${n(y + 6)} ${x - 4.4} ${n(y - 2)} ${x} ${n(y - 9)}Z`, o.attack === 'toll' ? C.toll : C.ink, o.attack === 'toll' ? `opacity="${n(0.3 + 0.7 * grown)}"` : `stroke="${rim}" stroke-width=".7" stroke-opacity=".6"`); }).join('');
    let minutes = '';
    for (let i = -24; i <= 24; i++) { const x = i * 4.2, y = 104 - (x / 100) ** 2 * 7, tall = i % 5 ? 4 : 9; minutes += line(`M${n(x)} ${n(y - tall / 2)}V${n(y + tall / 2)}`, rim, i % 5 ? 0.8 : 1.5, `opacity="${n(0.75 - Math.abs(i) * 0.012)}"`); }
    const bands = cutIn('M-90 -146C-50 -138 50 -138 90 -146', 1.8) + cutIn('M-93 -116C-50 -108 50 -108 93 -116', 1.8) + cutIn('M-93 -110C-50 -102 50 -102 93 -110', 1) + cutIn('M-104 92C-60 101 60 101 104 92', 1.8) + cutIn('M-112 118C-60 128 60 128 112 118', 1.8) + hours + minutes;
    // The face: a calm mask cast into the bronze, with the minutes of a clock round it like a halo.
    let halo = '';
    for (let i = 0; i < 60; i++) { const a = i * Math.PI / 30, long = i % 5 === 0, c = Math.sin(a), d = -Math.cos(a); halo += `M${n(c * 76)} ${n(-10 + d * 84)}L${n(c * (long ? 90 : 81))} ${n(-10 + d * (long ? 97 : 89))}`; }
    const face = 'M0 -98C34 -96 62 -78 65 -46C67 -8 46 34 22 64C12 76 5 82 0 88C-5 82 -12 76 -22 64C-46 34 -67 -8 -65 -46C-62 -78 -34 -96 0 -98Z';
    const [skin, skinDef] = linear([[0, light], [0.4, base], [1, dark]], 0.1, 0, 0.9, 1);
    const half = cutIn('M10 -66C22 -80 44 -84 62 -72', 1.6) + cutIn('M14 -2C18 14 14 32 6 50', 1.1, 0.4) + cutIn('M26 -8C32 8 26 28 14 46', 1.1, 0.4) + cutIn('M39 -14C46 2 40 20 26 38', 1.1, 0.4) + cutIn('M16 -86C34 -84 48 -78 56 -68', 0.9, 0.4);
    const mask = line(halo, C.ink, 2.2) + line(halo, rim, 0.8, 'opacity=".45"') + skinDef + p(face, `url(#${skin})`) + half + g(half, 'scale(-1 1)') +
      p('M0 -90C5 -74 9 -60 8 -44C7 -18 5 8 0 34C-5 8 -7 -18 -8 -44C-9 -60 -5 -74 0 -90Z', mix(light, '#fff2d0', 0.1), `stroke="${C.ink}" stroke-width="1.6" stroke-linejoin="round"`) + p('M0 -90C5 -74 9 -60 8 -44C7 -18 5 8 0 34Z', C.ink, 'opacity=".5"') +
      line('M-7 56C-3 53 3 53 7 56', C.ink, 1.8) + line(face, C.ink, 2.6) + line('M-63 -48C-58 -74 -30 -90 -2 -92', rim, 1.1, 'opacity=".75"');
    const flutes = [-0.94, -0.84, 0.84, 0.94].map(k => cutIn(`M${n(k * 86)} -104C${n(k * 92)} -80 ${n(k * 90)} -30 ${n(k * 94)} 12C${n(k * 97)} 46 ${n(k * 100)} 66 ${n(k * 104)} 86`, 1, k < 0 ? 0.5 : 0.24)).join('');

    const lipShape = side => p('M0 2C40 6 80 4 118 -5C120 6 124 14 128 21C84 32 40 33 0 31Z', `url(#${metal})`, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round" transform="scale(${side} 1)"`);
    const lipY = 130;
    const wholeLip = p('M-118 -5C-60 7 60 7 118 -5C120 6 124 14 128 21C70 34 -70 34 -128 21C-124 14 -120 6 -118 -5Z', `url(#${metal})`, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round"`) +
        line('M-114 3C-60 14 -10 15 30 13', rim, 1.4, 'opacity=".85"') + line('M-120 14C-60 26 60 26 120 14', C.ink, 1.4, 'opacity=".8"');
    const lips = o.broken
      ? g(lipShape(-1), `translate(${o.open ? -16 : -6} ${lipY}) rotate(${o.open ? 15 : 7})`) + g(lipShape(1), `translate(${o.open ? 16 : 6} ${lipY}) rotate(${o.open ? -15 : -7})`)
      : g(wholeLip, `translate(0 ${lipY}) scale(${n(flare)} 1)`);
    const teeth = o.attack === 'slam'
      ? [-2, -1, 0, 1, 2].map(i => p(`M${i * 46 * flare - 17} 156L${n(i * 48 * flare)} ${n(156 + 46 * grown)}L${n(i * 46 * flare + 17)} 156Z`, C.slam, `stroke="${C.ink}" stroke-width="3.5" stroke-linejoin="round"`)).join('') : '';
    // A Sweep grows a clock hand out of the side it will swing towards.
    const way = o.direction || 1;
    const fin = o.attack === 'sweep'
      ? g(p('M0 -15L78 -10C86 -26 116 -26 122 -9L186 0L122 9C116 26 86 26 78 10L0 15Z', C.steel, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round"`) + dot(101, 0, 8, C.sweep, `stroke="${C.ink}" stroke-width="3"`),
        `translate(${way * 96} 58) scale(${n(way * grown)} 1) rotate(8)`) : '';
    const inner = o.attack === 'toll' ? glow(0, 150, 150 * (0.4 + 0.6 * grown), C.toll, 0.75 * grown) : o.attack === 'slam' ? glow(0, 170, 140, C.slam, 0.5 * grown) : '';

    // What the Clapper kept shut: a jagged opening with the stolen light inside. It is centred on the weak point.
    let wound = '';
    if (o.broken) {
      const cracks = 'M52 -158L40 -128L58 -108L34 -78L48 -52L26 -26M34 -78L10 -86M40 -128L18 -134M26 -26L30 4L8 30M-70 8L-46 26L-52 48L-22 58M60 60L38 66L30 58';
      wound = line(cracks, C.ink, 4) + line(cracks, o.open ? C.thread : C.steelDark, 1.3);
      wound += o.open
        ? p('M4 -14C8 14 18 26 27 40L22 52L38 70L30 86L40 104C30 122 22 132 14 146L6 138L-2 162L-12 140L-20 146C-26 128 -34 120 -38 102L-28 88L-40 68L-24 50L-28 38C-14 26 -4 10 4 -14Z', C.ink) + glow(0, 80, 170, C.thread, 0.9) +
          p('M3 8C8 26 14 36 19 44L14 54L29 72L21 86L30 103C23 117 16 125 11 132L5 124L-2 146L-10 126L-16 131C-20 119 -26 114 -29 101L-19 87L-31 69L-16 52L-19 42C-10 32 -2 22 3 8Z', C.thread) +
          p('M2 34C8 54 21 66 20 88C20 106 11 116 0 116C-11 116 -20 106 -20 88C-21 68 -4 56 2 34Z', C.threadCore) + p('M0 66C5 76 9 84 8 94C8 102 4 106 0 106C-4 106 -8 102 -8 94C-9 84 -4 76 0 66Z', C.white)
        : p('M0 34L12 52L28 62L22 84L30 100L10 118L0 140L-12 116L-30 100L-22 82L-28 60L-10 52Z', C.ink) + glow(0, 86, 44, C.thread, 0.5) + p('M0 58L8 74L4 100L0 112L-6 98L-8 74Z', C.thread, 'opacity=".55"');
    }
    const arm = line('M50 -166C66 -178 62 -204 42 -206C28 -207 24 -192 34 -188M26 -168C34 -188 24 -202 10 -204', C.ink, 6) + line('M52 -169C64 -180 60 -201 42 -203.6', C.edge, 1, 'opacity=".8"') + p('M58 -176C68 -184 72 -194 71 -206C64 -198 58 -190 54 -182Z', C.ink);
    const crown = p('M-66 -160C-62 -172 -34 -178 0 -178C34 -178 62 -172 66 -160C40 -152 -40 -152 -66 -160Z', C.ink) + line('M-58 -165C-36 -173 6 -174.6 34 -172', C.edge, 1.2, 'opacity=".8"') + arm + g(arm, 'scale(-1 1)') +
      p('M-7 -176C-4 -186 -10 -192 -8 -200C-6 -206 6 -206 8 -200C10 -192 4 -186 7 -176Z', C.ink) + `<circle cx="0" cy="-216" r="10" fill="none" stroke="${C.ink}" stroke-width="6"/>` + line('M-10 -221C-8 -226 -4 -228 0 -228', C.edge, 1, 'opacity=".8"');

    const clipped = `<clipPath id="${clip}"><path d="${BODY}"/></clipPath>`, line3 = p(BODY, 'none', `stroke="${C.ink}" stroke-width="3.4"`);
    return {
      hue, grown, eyesKind, eyeColour, fin, teeth, crown, line: line3, lips, inner, clipped, metalDef, wholeLip, lipShape,
      body: metalDef + shadeDef + clipped + p(BODY, `url(#${metal})`) + g(patina + bands + flutes + p(BODY, `url(#${shade})`) + mask + p(BODY, `url(#${shade})`, 'opacity=".5"'), '', `clip-path="url(#${clip})"`),
      wound: wound && g(wound, '', `clip-path="url(#${clip})"`)
    };
  }

  // The Bell's outline in the colour of its attack, with a pale line inside it, so that it also shows without colour.
  const outline = (hue, grown) => p(BODY, 'none', `stroke="${hue}" stroke-width="${n(24 * grown)}" stroke-linejoin="round" opacity=".22"`) + p(BODY, 'none', `stroke="${hue}" stroke-width="${n(8 * grown)}" stroke-linejoin="round"`);
  const paleLine = (colour, share) => g(p(BODY, 'none', `stroke="${colour}" stroke-width="2.1" opacity="${n(share)}"`), 'translate(0 2) scale(0.955 0.965)');
  const diamond = p('M0 -16L14 0L0 16L-14 0Z', C.snare, `stroke="${C.ink}" stroke-width="3"`);

  // Options: attack ('slam' 'sweep' 'toll' 'snare'), grown (0 to 1), awake, broken, open, defeated, direction, x, y, scale, turn.
  function bell(o) {
    o = o || {};
    const q = pieces(o), { hue, grown, lips } = q;
    const art = (o.halo === false ? '' : hue ? glow(0, 0, 330, hue, 0.3 * grown) : '') + q.fin + (o.broken || o.clapper === false ? '' : clapper({ swing: o.swing })) + q.teeth + q.crown + q.body +
      eye(1, q.eyesKind, q.eyeColour, false) + eye(-1, q.eyesKind, q.eyeColour, o.broken && q.eyesKind !== 'closed') +
      q.wound + (hue ? outline(hue, grown) : '') + q.line + (hue ? paleLine(mix(hue, '#ffffff', 0.82), grown) : '') +
      (hue ? lips.split(`stroke="${C.ink}" stroke-width="3"`).join(`stroke="${hue}" stroke-width="${n(3 + 5 * grown)}" paint-order="stroke"`) : '') + lips + q.inner +
      (o.attack === 'snare' ? g(diamond, `translate(0 -118) scale(${n(0.6 + 0.6 * grown)})`) : '');
    const s = o.scale || 1;
    return g(art, `translate(${n(o.x || 0)} ${n(o.y || 0)}) rotate(${n(o.turn || 0)}) scale(${s})`);
  }

  // ---- What can hurt, and what helps. Sizes are in world units times 100. ----

  // A Slam's wave: three tongues of flame that lean the way it runs. The dark-edged flame covers the whole box that hurts.
  function wave(x, y, way, w, h) {
    return glow(x, y - h / 2, w * 1.5, C.slam, 0.5) + g(
      p('M-38 0C-34 -18 -36 -38 -50 -62C-38 -60 -30 -57 -22 -54C-20 -62 -14 -70 -4 -78C-4 -68 2 -60 12 -55C19 -62 30 -68 46 -70C38 -60 35 -50 36 -38C37 -24 36 -12 39 0Z', C.slam, `stroke="${C.ink}" stroke-width="4" stroke-linejoin="round"`) +
      p('M-25 0C-22 -20 -18 -36 -6 -56C-5 -44 2 -38 9 -34C14 -40 20 -44 29 -47C25 -34 26 -16 27 0Z', '#ffd9cf'), `translate(${n(x)} ${n(y)}) scale(${n(way * w / 60)} ${n(h / 50)})`);
  }

  // The sound that a moving Bell pushes along, drawn round it for as long as it hurts. It is never smaller than what hurts,
  // which is 210 by 290 round 0,0. The front has the marks of a clock face, and the back trails off in tongues.
  // `falls`: straight down, for a Slam. Otherwise to the right, for a Sweep.
  function strike(falls) {
    const hue = falls ? C.slam : C.sweep, pale = falls ? '#ffe3dc' : '#ffe1f3';
    const edge = falls
      ? 'M-136 92C-136 140 -114 168 -62 174C-20 178 20 178 62 174C114 168 136 140 136 92C139 30 133 -40 126 -100C124 -140 124 -190 114 -238C102 -200 88 -178 70 -163C58 -190 42 -226 32 -264C22 -222 12 -188 0 -167C-12 -188 -22 -222 -32 -264C-42 -226 -58 -190 -70 -163C-88 -178 -102 -200 -114 -238C-124 -190 -124 -140 -126 -100C-133 -40 -139 30 -136 92Z'
      : 'M72 -167C108 -163 130 -130 136 -80C141 -20 141 40 136 92C132 132 120 156 98 166L-96 166C-130 166 -162 158 -198 140C-162 134 -138 126 -123 112C-150 96 -198 72 -240 44C-188 50 -146 38 -124 16C-150 -2 -192 -28 -226 -58C-182 -56 -142 -64 -121 -84C-136 -106 -154 -136 -180 -164C-132 -152 -92 -164 -60 -168Z';
    const front = falls ? 'M-122 98C-120 134 -102 156 -58 161C-20 165 20 165 58 161C102 156 120 134 122 98' : 'M76 -154C102 -148 118 -120 123 -78C128 -20 128 40 123 90C120 124 111 143 94 152';
    let ticks = '';
    for (let i = -5; i <= 5; i++) { const long = i % 5 === 0 ? 20 : 12; ticks += falls ? `M${i * 19} ${n(155 - i * i * 0.5)}v${-long}` : `M${n(118 - i * i * 0.35)} ${i * 22}h${-long}`; }
    const [id, def] = falls ? linear([[0, hue, 0.16], [1, hue, 0.62]]) : linear([[0, hue, 0.16], [1, hue, 0.62]], 0, 0, 1, 0);
    return def + p(edge, `url(#${id})`) + line(edge, C.ink, 12, 'opacity=".75"') + line(edge, hue, 7) + line(front, pale, 4) + line(ticks, pale, 3);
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
    const sides = `M${x - 120} -660V0M${x + 120} -660V0` + [-540, -380, -220].map(y => `M${x - 46} ${y - 30}L${x} ${y + 16}L${x + 46} ${y - 30}`).join(''), strong = `opacity="${n(0.35 + 0.65 * share)}"`;
    return colDef + `<rect x="${x - 120}" y="-660" width="240" height="660" fill="url(#${col})"/>` + line(sides, C.ink, 10, strong) + line(sides, '#ffe3dc', 4, strong) + p(teeth + 'Z', C.slam, `opacity="${n(0.3 + 0.35 * share)}"`) + line(teeth, C.ink, 13, `opacity="${n(0.35 + 0.4 * share)}"`) + line(teeth, C.slam, 9, `opacity="${n(0.5 + 0.5 * share)}"`) + line(teeth, '#ffe3dc', 4, `opacity="${n(0.4 + 0.6 * share)}"`);
  }

  // Where a Sweep will hurt: a band right across the room, with clock hands pointing the way it will go.
  function warnSweep(l, r, way, share, time) {
    let hands = '';
    const step = 260, slide = ((time || 0) * 420) % step;
    for (let q = l - step; q < r + step; q += step) { const x = q + (way > 0 ? slide : -slide); if (x > l + 40 && x < r - 40) hands += p(`M${n(x - way * 46)} -178L${n(x + way * 16)} -174C${n(x + way * 22)} -190 ${n(x + way * 42)} -188 ${n(x + way * 46)} -174L${n(x + way * 80)} -170L${n(x + way * 46)} -166C${n(x + way * 42)} -152 ${n(x + way * 22)} -150 ${n(x + way * 16)} -166L${n(x - way * 46)} -162Z`, C.sweep, `opacity="${n(0.25 + 0.65 * share)}" stroke="#ffe1f3" stroke-width="4" stroke-linejoin="round"`); }
    return `<rect x="${l}" y="-330" width="${r - l}" height="320" fill="${C.sweep}" opacity="${n(0.1 + 0.16 * share)}"/>` + line(`M${l} -330H${r}M${l} -10H${r}`, C.ink, 11, 'opacity=".6"') + line(`M${l} -330H${r}M${l} -10H${r}`, '#ffe1f3', 3) + line(`M${l} -322H${r}M${l} -18H${r}`, C.sweep, 6, `stroke-dasharray="34 18" opacity="${n(0.4 + 0.6 * share)}"`) + hands;
  }

  // The mark over the player who is about to be snared. `share` runs from 0 to 1 as it closes.
  function mark(x, y, share) {
    const q = 78 - 40 * share;
    return glow(x, y, 90, C.snare, 0.4) + line(`M${x} ${n(y - q)}L${n(x + q * 0.74)} ${y}L${x} ${n(y + q)}L${n(x - q * 0.74)} ${y}Z`, C.ink, 12) + line(`M${x} ${n(y - q)}L${n(x + q * 0.74)} ${y}L${x} ${n(y + q)}L${n(x - q * 0.74)} ${y}Z`, C.snare, 8) + line(`M${x} ${n(y - q)}L${n(x + q * 0.74)} ${y}L${x} ${n(y + q)}L${n(x - q * 0.74)} ${y}Z`, '#fff0df', 2.6);
  }

  // The Snare: three bands round the held player, one for each hit left. The box is 120 by 120.
  function snare(x, y, left) {
    let art = glow(x, y, 120, C.snare, 0.35) + `<rect x="${x - 60}" y="${y - 60}" width="120" height="120" rx="26" fill="${C.snare}" opacity=".15"/>`;
    for (let i = 0; i < left; i++) {
      const dy = -30 + i * 30, tilt = i % 2 ? -13 : 13;
      art += g(line('M-62 0C-30 12 30 12 62 0', C.ink, 15) + line('M-62 0C-30 12 30 12 62 0', C.snare, 9) + line('M-60 -1C-30 10 30 10 60 -1', '#fff0df', 2.6) + [-40, 0, 40].map(q => p(`M${q - 6} ${n(9 - Math.abs(q) / 9)}L${q} ${n(24 - Math.abs(q) / 9)}L${q + 6} ${n(9 - Math.abs(q) / 9)}Z`, C.snare, `stroke="${C.ink}" stroke-width="2.4"`)).join(''), `translate(${x} ${y + dy}) rotate(${tilt})`);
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
    for (let i = 0; i < 6; i++) {
      const t = (i / 6 + (o.time || 0) * 0.6) % 1, u = 1 - t, bx = u * u * x1 + 2 * u * t * mx + t * t * x2, by = u * u * y1 + 2 * u * t * my + t * t * y2;
      beads += o.light ? dot(bx, by, 6, core) + glow(bx, by, 26, colour, 0.8) : glow(bx, by, 13, core, 0.9);
    }
    const far = Math.hypot(x2 - x1, y2 - y1), nx = -(y2 - y1) / far, ny = (x2 - x1) / far, strand = (way, wide) => {
      let q = '';
      for (let i = 0; i <= 28; i++) { const t = i / 28, u = 1 - t, off = Math.sin(t * far / 26 + way + (o.time || 0) * 5) * wide * Math.sin(Math.PI * t) ** 0.5; q += `${i ? 'L' : 'M'}${n(u * u * x1 + 2 * u * t * mx + t * t * x2 + nx * off)} ${n(u * u * y1 + 2 * u * t * my + t * t * y2 + ny * off)}`; }
      return line(q, core, 0.9, 'opacity=".75"');
    };
    return line(d, colour, 46, 'opacity=".1"') + line(d, colour, 26, 'opacity=".2"') + line(d, colour, o.light ? 15 : 12, 'opacity=".75"') + line(d, core, o.light ? 6.4 : 5.4) + strand(0, 8) + strand(Math.PI, 8) + beads;
  }

  // A blade swing: 160 long and 100 wide, like the box that hits. `turn` is 0 for forward, -90 up, 90 down.
  const blade = (colour, k) => p('M2 -44C62 -76 146 -54 165 2C150 40 92 58 26 50C92 46 132 26 132 0C128 -32 74 -54 2 -44Z', colour, `opacity="${n(0.5 * k)}"`) +
    p('M22 -52C86 -68 146 -44 163 2C150 32 112 47 62 50C116 38 142 20 142 0C138 -30 90 -52 22 -52Z', C.white, `opacity="${n(k)}"`) +
    p('M-6 -30C54 -46 108 -34 122 -2C106 -24 62 -36 -6 -30Z', C.white, `opacity="${n(0.6 * k)}"`) + p('M10 36C62 40 100 28 116 8C104 34 66 48 10 36Z', C.white, `opacity="${n(0.45 * k)}"`) + p('M40 -10C74 -16 98 -10 108 0C94 -6 72 -10 40 -10Z', colour, `opacity="${n(0.7 * k)}"`);
  function slash(x, y, turn, colour, way, share) {
    const k = share === undefined ? 1 : share;
    return g(glow(96, 0, 110, colour, 0.28 * k) + blade(colour, k), `translate(${n(x)} ${n(y)}) scale(${way || 1} 1) rotate(${turn || 0})`);
  }

  function spark(x, y, size, colour) {
    let art = glow(x, y, size * 1.7, colour, 0.7);
    [12, 47, 78, 131, 160, 196, 248, 281, 311].forEach((a, i) => { art += g(p(`M0 -2L${n(size * [0.8, 0.4, 1.5, 0.7, 0.45, 1.25, 0.6, 0.35, 1.1][i])} 0L0 2Z`, i % 2 ? colour : C.white), `translate(${x} ${y}) rotate(${a})`); });
    return art + dot(x, y, size * 0.2, C.white);
  }

  root.BellArt = { bell, pieces, eye, outline, paleLine, diamond, BODY, clapper, wave, strike, ring, snare, warnSlam, warnSweep, mark, thread, blade, slash, spark, ATTACK, mix };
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

  // ---- Shapes the city is built from ----
  // A pointed arch, as a hole or a window: x is its middle, `spring` where it starts to bend, `base` its foot.
  const lancet = (x, w, spring, base) => `M${n(x - w / 2)} ${n(base)}V${n(spring)}A${n(w)} ${n(w)} 0 0 1 ${n(x)} ${n(spring - w * 0.866)}A${n(w)} ${n(w)} 0 0 1 ${n(x + w / 2)} ${n(spring)}V${n(base)}Z`;
  function foil(x, y, r, lobes, turn) {
    const q = r * 0.62, c = 2 * q * Math.sin(Math.PI / lobes) * 0.62;
    let d = '';
    for (let i = 0; i <= lobes; i++) { const a = rad((turn || 0) + i * 360 / lobes); d += `${i ? `A${n(c)} ${n(c)} 0 1 1 ` : 'M'}${n(x + Math.cos(a) * q)} ${n(y + Math.sin(a) * q)}`; }
    return d + 'Z';
  }
  // The same outline on both sides of a middle line. Points are [half width, y]; a third number rounds the way there.
  function turned(x, points, colour, more) {
    const go = (from, to, side) => to[2] || from[2] ? `Q${n(x + side * (to[2] ? to[0] : from[0]))} ${n(to[2] ? from[1] : to[1])} ${n(x + side * to[0])} ${n(to[1])}` : `L${n(x + side * to[0])} ${n(to[1])}`;
    let d = `M${n(x + points[0][0])} ${n(points[0][1])}`;
    for (let i = 1; i < points.length; i++) d += go(points[i - 1], points[i], 1);
    d += `L${n(x - points[points.length - 1][0])} ${n(points[points.length - 1][1])}`;
    for (let i = points.length - 2; i >= 0; i--) d += `L${n(x - points[i][0])} ${n(points[i][1])}`;
    return p(d + 'Z', colour, more);
  }

  // A tower of the city: tiers, each with its own row of pointed windows and small spires at the corners.
  function tower(x, y, w, h, colour, seed, lit) {
    const r = chance(seed), tiers = 2 + Math.floor(r() * 3);
    let art = '', holes = '', lights = '', top = y, half = w / 2;
    const spike = (cx, cy, sw, sh) => p(`M${n(cx - sw)} ${n(cy)}C${n(cx - sw * 0.7)} ${n(cy - sh * 0.2)} ${n(cx - sw * 0.2)} ${n(cy - sh * 0.5)} ${n(cx)} ${n(cy - sh)}C${n(cx + sw * 0.2)} ${n(cy - sh * 0.5)} ${n(cx + sw * 0.7)} ${n(cy - sh * 0.2)} ${n(cx + sw)} ${n(cy)}Z`, colour) + `<circle cx="${n(cx)}" cy="${n(cy - sh * 0.97)}" r="${n(Math.max(1.6, sw * 0.13))}" fill="${colour}"/>`;
    for (let i = 0; i < tiers; i++) {
      const tall = h * (0.5 - i * 0.09) * (0.8 + r() * 0.4) / (tiers * 0.42), next = top - tall;
      let d = `M${n(x - half)} ${n(top)}L${n(x - half * 0.94)} ${n(next)}H${n(x + half * 0.94)}L${n(x + half)} ${n(top)}Z`;
      const count = half > 30 ? 3 : half > 16 ? 2 : 1, ww = half * 1.2 / count * 0.44;
      for (let k = 0; k < count; k++) { const wx = x + (k - (count - 1) / 2) * half * 1.24 / count, hole = lancet(wx, ww, next + tall * 0.4, next + Math.min(tall * 0.74, tall * 0.4 + ww * 2.4)); if (lit && r() > 0.62) lights += p(hole, lit); else holes += hole; }
      art += p(d + holes, colour, 'fill-rule="evenodd"') + p(`M${n(x - half * 1.16)} ${n(next + 5)}H${n(x + half * 1.16)}L${n(x + half * 1.02)} ${n(next + 15)}H${n(x - half * 1.02)}Z`, colour) +
        spike(x - half * 1.02, next + 6, half * 0.17, tall * 0.36) + spike(x + half * 1.02, next + 6, half * 0.17, tall * 0.36);
      holes = ''; top = next + 4; half *= 0.68;
    }
    return art + spike(x, top + 4, half * 1.5, h * (0.3 + r() * 0.22)) + lights;
  }

  // The great clock: a rose window. Its hours are lamp flames in stone, not numerals.
  function clockFace(x, y, r, colour, hands) {
    const ringOf = (q, w) => `<circle cx="${x}" cy="${y}" r="${n(r * q)}" fill="none" stroke="${colour}" stroke-width="${n(r * w)}"/>`, at = (a, q) => [x + Math.sin(rad(a)) * r * q, y - Math.cos(rad(a)) * r * q];
    let art = ringOf(1, 0.055) + ringOf(0.93, 0.014) + ringOf(0.72, 0.03) + ringOf(0.4, 0.024) + ringOf(0.17, 0.03);
    for (let i = 0; i < 60; i++) { const [a, b] = at(i * 6, 0.93), [c, d] = at(i * 6, i % 5 ? 0.965 : 0.99); art += line(`M${n(a)} ${n(b)}L${n(c)} ${n(d)}`, colour, n(r * 0.01)); }
    for (let i = 0; i < 12; i++) {
      const petal = (from, to, half, w) => { const [a, b] = at(i * 30, from), [c, d] = at(i * 30, to), [e, f] = at(i * 30 - half, (from + to) / 2 + 0.04), [k, m] = at(i * 30 + half, (from + to) / 2 + 0.04); return line(`M${n(a)} ${n(b)}Q${n(e)} ${n(f)} ${n(c)} ${n(d)}Q${n(k)} ${n(m)} ${n(a)} ${n(b)}`, colour, n(r * w)); };
      const [fx, fy] = at(i * 30 + 15, 0.62), [hx, hy] = at(i * 30, 0.82), [s1, s2] = at(i * 30 + 15, 0.17), [s3, s4] = at(i * 30 + 15, 0.55);
      art += petal(0.17, 0.4, 14, 0.012) + petal(0.4, 0.72, 13, 0.016) + `<circle cx="${n(fx)}" cy="${n(fy)}" r="${n(r * 0.06)}" fill="none" stroke="${colour}" stroke-width="${n(r * 0.013)}"/>` + line(`M${n(s1)} ${n(s2)}L${n(s3)} ${n(s4)}`, colour, n(r * 0.01)) +
        `<circle cx="${n(hx)}" cy="${n(hy)}" r="${n(r * 0.088)}" fill="none" stroke="${colour}" stroke-width="${n(r * 0.012)}"/>` + g(p(`M0 ${n(-r * 0.07)}C${n(r * 0.03)} ${n(-r * 0.02)} ${n(r * 0.028)} ${n(r * 0.05)} 0 ${n(r * 0.055)}C${n(-r * 0.028)} ${n(r * 0.05)} ${n(-r * 0.03)} ${n(-r * 0.02)} 0 ${n(-r * 0.07)}Z`, colour), `translate(${n(hx)} ${n(hy)}) rotate(${i * 30})`);
    }
    (hands || []).forEach(([a, l]) => { art += g(p(`M${n(-r * 0.018)} ${n(r * 0.2)}L${n(-r * 0.011)} ${n(-r * l * 0.6)}C${n(-r * 0.075)} ${n(-r * l * 0.66)} ${n(-r * 0.06)} ${n(-r * l * 0.8)} 0 ${n(-r * l)}C${n(r * 0.06)} ${n(-r * l * 0.8)} ${n(r * 0.075)} ${n(-r * l * 0.66)} ${n(r * 0.011)} ${n(-r * l * 0.6)}L${n(r * 0.018)} ${n(r * 0.2)}Z`, colour), `translate(${x} ${y}) rotate(${a})`); });
    return art + dot(x, y, r * 0.05, colour);
  }

  // A pier: a bundle of thin shafts with a carved head, bands and a foot.
  function column(x, y1, y2, w, colour, light) {
    const half = w / 2, mid = y1 + (y2 - y1) * 0.5;
    let art = turned(x, [[half * 1.9, y1], [half * 1.75, y1 + w * 0.16], [half * 1.3, y1 + w * 0.5, 1], [half * 1.42, y1 + w * 0.56], [half * 1.42, y1 + w * 0.68], [half * 0.98, y1 + w * 0.8], [half * 0.92, y2 - w * 1.5], [half * 1.12, y2 - w * 1.4], [half * 1.12, y2 - w * 1.24], [half * 1.02, y2 - w * 1.1], [half * 1.3, y2 - w * 0.5, 1], [half * 1.5, y2 - w * 0.36], [half * 1.5, y2]], colour);
    [mid, mid - w * 1.9].forEach(q => { art += turned(x, [[half * 0.94, q - w * 0.12], [half * 1.14, q - w * 0.05], [half * 1.14, q + w * 0.05], [half * 0.94, q + w * 0.12]], colour); });
    // Leaves carved round the head.
    for (let i = -2; i <= 2; i++) art += p(`M${n(x + i * half * 0.52)} ${n(y1 + w * 0.62)}C${n(x + i * half * 0.6 - w * 0.12)} ${n(y1 + w * 0.36)} ${n(x + i * half * 0.7 - w * 0.08)} ${n(y1 + w * 0.2)} ${n(x + i * half * 0.86)} ${n(y1 + w * 0.08)}C${n(x + i * half * 0.72 + w * 0.1)} ${n(y1 + w * 0.22)} ${n(x + i * half * 0.6 + w * 0.12)} ${n(y1 + w * 0.38)} ${n(x + i * half * 0.52)} ${n(y1 + w * 0.62)}Z`, light, 'opacity=".45"');
    [-0.62, -0.3, 0.02, 0.34, 0.64].forEach((q, i) => { art += p(`M${n(x + q * half)} ${n(y1 + w * 0.86)}L${n(x + q * half + w * 0.035)} ${n(mid)}L${n(x + q * half)} ${n(y2 - w * 1.56)}L${n(x + q * half - w * 0.012)} ${n(mid)}Z`, light, `opacity="${[0.8, 0.5, 0.34, 0.24, 0.16][i]}"`); });
    return art;
  }

  // One bay of the hall: a pointed arch in stone, its upper part filled with a rose and two smaller arches. Some of it has fallen.
  function bay(l, r, top, spring, base, colour, light, seed, open) {
    const x = (l + r) / 2, w = r - l, apex = spring - w * 0.866, k = chance(seed), broken = k() > 0.5 ? 1 : -1;
    const wall = `M${l - 60} ${top}H${r + 60}V${n(spring)}H${l - 60}Z`, y = apex + w * 0.36, q = w * 0.17;
    let art = p(wall + lancet(x, w, spring, spring), colour, 'fill-rule="evenodd"');
    const bar = (d, wide) => line(d, colour, wide) + line(d, light, wide * 0.18, 'opacity=".6"');
    art += line(lancet(x, w - 14, spring, spring + 1).replace(/^M[^V]*V[^A]*/, `M${n(x - w / 2 + 7)} ${n(spring)}`).replace(/V[^V]*$/, ''), light, 3, 'opacity=".5"') + line(lancet(x, w + 46, spring, spring + 1).replace(/^M[^V]*V[^A]*/, `M${n(x - w / 2 - 23)} ${n(spring)}`).replace(/V[^V]*$/, ''), light, 2, 'opacity=".35"');
    // An inner rim of thin stone, with a drop hanging from the point of the arch.
    const inner = lancet(x, w - 56, spring, spring + 1).replace(/^M[^V]*V[^A]*/, `M${n(x - w / 2 + 28)} ${n(spring)}`).replace(/V[^V]*$/, '');
    art += line(inner, colour, 9) + line(inner, light, 1.6, 'opacity=".6"') + turned(x, [[7, apex + 20], [5, apex + 46], [14, apex + 60], [5, apex + 78], [8, apex + 88], [0, apex + 124]], colour);
    for (let i = 1; i < 12; i++) [1, -1].forEach(side => { const a = rad(60 * i / 12), cx = x - side * w / 2, at = q => `${n(cx + side * q * Math.cos(a))} ${n(spring - q * Math.sin(a))}`; art += line(`M${at(w)}L${at(w - 30)}`, colour, 5); });
    if (open) return art;
    art += `<circle cx="${n(x)}" cy="${n(y)}" r="${n(q)}" fill="none" stroke="${colour}" stroke-width="15"/>` + bar(foil(x, y, q * 0.86, 6, 30), 9) + `<circle cx="${n(x)}" cy="${n(y)}" r="${n(q * 0.2)}" fill="none" stroke="${colour}" stroke-width="8"/>` + `<circle cx="${n(x)}" cy="${n(y)}" r="${n(q + 5)}" fill="none" stroke="${light}" stroke-width="1.6" opacity=".6"/>`;
    // Ribs from the rose to the arch. The ones on the broken side end in the air.
    [1, -1].forEach(side => {
      const e = side * w;
      art += bar(`M${n(x + e * 0.02)} ${n(y - q)}V${n(apex + 6)}M${n(x + e * 0.17)} ${n(y - q * 0.3)}C${n(x + e * 0.24)} ${n(y - q * 0.2)} ${n(x + e * 0.27)} ${n(y + q * 0.2)} ${n(x + e * 0.36)} ${n(y + q * 0.1)}`, 13);
      if (side === broken) art += bar(`M${n(x + e * 0.13)} ${n(y + q * 0.76)}C${n(x + e * 0.2)} ${n(y + q * 1.1)} ${n(x + e * 0.24)} ${n(y + q * 1.6)} ${n(x + e * 0.25)} ${n(y + q * 2)}`, 12) + p(`M${n(x + e * 0.243)} ${n(y + q * 1.9)}l${n(e * 0.02)} 0l${n(-e * 0.008)} 26Z`, colour);
      else art += bar(`M${n(x)} ${n(y + q)}C${n(x + e * 0.02)} ${n(y + q * 1.6)} ${n(x + e * 0.03)} ${n(y + q * 1.8)} ${n(x + e * 0.02)} ${n(y + q * 2.5)}M${n(x + e * 0.02)} ${n(y + q * 2.3)}C${n(x + e * 0.1)} ${n(y + q * 1.5)} ${n(x + e * 0.2)} ${n(y + q * 1.1)} ${n(x + e * 0.25)} ${n(y + q * 0.9)}C${n(x + e * 0.31)} ${n(y + q * 1.3)} ${n(x + e * 0.42)} ${n(y + q * 1.9)} ${n(x + e * 0.46)} ${n(y + q * 2.7)}`, 13);
    });
    return art;
  }

  // A stone keeper of the city: a hooded figure with a dead lamp. Stands on a bracket on a pier.
  function statue(x, y, s, colour, light, way) {
    return g(p('M-15 0C-19 -44 -21 -80 -13 -112C-10 -126 -9 -140 0 -154C9 -141 11 -126 14 -112C22 -80 19 -44 16 0Z', colour) + p('M-4 -106C-24 -96 -34 -78 -36 -62L-30 -60C-24 -76 -12 -86 2 -90Z', colour) + line('M-33 -62V-50', colour, 1.6) + p('M-41 -50H-25L-28 -46L-26 -28L-33 -22L-40 -28L-38 -46Z', colour) +
      p('M-7 -134C-6 -142 -3 -147 0 -150C-2 -140 -2 -132 -3 -122C-6 -124 -8 -128 -7 -134Z', light, 'opacity=".5"') + [-9, -3, 4].map((q, i) => p(`M${q * 0.6} -108C${q} -70 ${q * 1.3} -36 ${q * 1.1} -2C${q * 1.3 + 2.4} -36 ${q + 2.4} -70 ${q * 0.6} -108Z`, light, `opacity="${[0.6, 0.4, 0.22][i]}"`)).join('') +
      p('M-26 0H26L20 9C10 13 6 24 0 40C-6 24 -10 13 -20 9Z', colour) + line('M-25 1H25', light, 1.6, 'opacity=".7"'), `translate(${n(x)} ${n(y)}) scale(${n(s * (way || 1))} ${n(s)})`);
  }

  // A hook to swing from: a drop of cold light held by four thin thorns. 45 across, with a glow about twice as wide.
  function hook(x, y, o) {
    o = o || {};
    const [id, def] = radial([[0, C.white], [0.34, C.threadCore], [1, C.thread]]);
    const thorn = p('M-3 -47C-26 -44 -37 -22 -34 0C-32 15 -22 25 -11 33C-18 21 -25 12 -26 -1C-27 -18 -18 -34 2 -41Z', C.ink) + line('M-13 -43C-28 -35 -34 -18 -32 -1', C.edge, 1.1, 'opacity=".9"') + p('M-31 -20L-43 -29L-33 -11Z', C.ink);
    return (o.chain ? chain(x, o.chain, y - 62, 7, C.ink) : '') + (o.bare ? '' : glow(x, y, o.chosen ? 170 : 116, C.thread, o.chosen ? 0.8 : 0.5) + glow(x, y, 44, C.threadCore, 0.6)) +
      g(def + thorn + g(thorn, 'scale(-1 1)') + p('M-6 -46C-3 -52 -4 -58 0 -66C4 -58 3 -52 6 -46C4 -40 -4 -40 -6 -46Z', C.ink) + p('M0 -28C5 -17 17 -9 17 4C17 14 9 20 0 20C-9 20 -17 14 -17 4C-17 -9 -5 -17 0 -28Z', `url(#${id})`) + p('M-7 -2C-8 4 -6 10 -2 13C-11 12 -13 4 -7 -2Z', C.white, 'opacity=".8"') +
        (o.chosen ? `<circle cx="0" cy="-4" r="54" fill="none" stroke="${C.threadCore}" stroke-width="2" stroke-dasharray="3 12" stroke-linecap="round"/>` : ''), `translate(${n(x)} ${n(y)})`);
  }

  // A scroll of thin iron, for brackets and trim.
  const scroll = (x, y, s, way, colour, w) => g(line('M0 0C26 2 48 16 46 38C44 56 20 58 16 42C13 30 28 24 33 34M44 26C62 22 74 32 72 44C70 54 58 53 58 45', colour, w), `translate(${n(x)} ${n(y)}) scale(${n(s * way)} ${n(s)})`);

  function ledge(x, y, w, h) {
    const l = x - w / 2, r = x + w / 2, k = chance(7 + Math.round(Math.abs(x)));
    let art = '';
    [-1, 1].forEach(q => { art += scroll(x + q * 22, y + h - 6, 1.5, q, C.ink, 5) + scroll(x + q * 22, y + h - 6, 1.5, q, C.edge, 0.7); });
    art += turned(x, [[13, y + h - 6], [8, y + h + 18], [15, y + h + 30], [15, y + h + 38], [6, y + h + 54], [9, y + h + 64], [0, y + h + 104]], C.ink) + line(`M${x - 8} ${y + h + 8}L${x - 6} ${y + h + 20}M${x - 14} ${y + h + 32}V${y + h + 37}`, C.edge, 1, 'opacity=".8"');
    art += p(`M${l} ${y}H${r}C${r - 2} ${y + 9} ${r - 8} ${y + 12} ${r - 12} ${y + 14}L${r - 16} ${y + 25}C${r - 24} ${y + h * 0.9} ${r - 40} ${y + h} ${r - 62} ${y + h}H${l + 62}C${l + 40} ${y + h} ${l + 24} ${y + h * 0.9} ${l + 16} ${y + 25}L${l + 12} ${y + 14}C${l + 8} ${y + 12} ${l + 2} ${y + 9} ${l} ${y}Z`, C.ink) + worn(l + 3, r - 3, y + 1.6, 3.2, 31 + Math.round(x)) + line(`M${l + 13} ${y + 14}H${r - 13}`, C.edge, 0.9, 'opacity=".5"');
    for (let q = l + 40; q < r - 30; q += 32) art += line(`M${q} ${y + 34}C${q - 7} ${y + 26} ${q - 4} ${y + 19} ${q} ${y + 17}C${q + 4} ${y + 19} ${q + 7} ${y + 26} ${q} ${y + 34}`, C.edge, 0.9, `opacity="${n(0.25 + k() * 0.4)}"`);
    return art + weed(l + 46, y + h - 4, 52, C.ink, 31 + Math.round(x), true) + weed(r - 60, y + h - 4, 74, C.ink, 57 + Math.round(x), true) + moss(l + 8, l + 90, y, 12, 5 + Math.round(x)) + moss(r - 70, r - 10, y, 9, 8 + Math.round(x));
  }

  // The lit edge of something to stand on: one thin light, brighter and dimmer along the way, with small breaks.
  function worn(l, r, y, w, seed) {
    const k = chance(Math.abs(seed) + 3);
    let art = line(`M${l} ${y}H${r}`, C.edge, w * 0.5, 'opacity=".55"');
    for (let x = l; x < r;) { const long = Math.min(r - x, 40 + k() * 170); art += p(`M${n(x)} ${n(y - w * 0.4)}C${n(x + long * 0.3)} ${n(y - w * 0.6)} ${n(x + long * 0.7)} ${n(y - w * 0.6)} ${n(x + long)} ${n(y - w * 0.4)}C${n(x + long * 0.7)} ${n(y + w * 0.5)} ${n(x + long * 0.3)} ${n(y + w * 0.7)} ${n(x)} ${n(y - w * 0.4)}Z`, C.lit, `opacity="${n(0.45 + k() * 0.5)}"`); x += long * (0.86 + k() * 0.3); }
    return art;
  }
  // Short growth on an edge. It is lower than a Lantern Spirit's shoes are high, so that it never hides a fight.
  function moss(l, r, y, h, seed) {
    const k = chance(Math.abs(seed) + 11);
    let art = '';
    for (let x = l; x < r; x += 3 + k() * 6) { const tall = h * (0.3 + k() * 0.7) * Math.sin(Math.PI * Math.min(1, Math.max(0.12, (x - l) / (r - l)))), lean = (k() - 0.5) * tall; art += p(`M${n(x - 1.3)} ${y + 1}Q${n(x)} ${n(y - tall * 0.5)} ${n(x + lean)} ${n(y - tall)}Q${n(x + 1.6)} ${n(y - tall * 0.4)} ${n(x + 1.5)} ${y + 1}Z`, C.ink); }
    return art;
  }

  function floor(l, r, y, deep) {
    const k = chance(23), [fade, fadeDef] = linear([[0, C.edge, 0.62], [0.55, C.edge, 0.2], [1, C.edge, 0.02]]);
    let art = p(`M${l} ${y}H${r}V${y + deep}H${l}Z`, C.ink), cut = '';
    // A frieze of small pointed niches, each with a carved flame, worn away here and there.
    for (let x = Math.ceil(l / 64) * 64, i = 0; x < r; x += 64, i++) {
      if (k() < 0.16) continue;
      cut += lancet(x, 38, y + 52, y + 86).replace('Z', '') + lancet(x, 48, y + 50, y + 90).replace('Z', '') + `M${x} ${y + 54}C${x + 6} ${y + 64} ${x + 6} ${y + 74} ${x} ${y + 78}C${x - 6} ${y + 74} ${x - 6} ${y + 64} ${x} ${y + 54}M${x + 32} ${y + 28}V${y + 90}`;
    }
    art += fadeDef + `<g>${line(cut, `url(#${fade})`, 1.2).replace('/>', ` style="stroke:${C.edge}" opacity=".3"/>`)}</g>` + line(`M${l} ${y + 13}H${r}`, C.edge, 1, 'opacity=".45"') + line(`M${l} ${y + 19}H${r}`, C.edge, 0.7, 'opacity=".28"') + line(`M${l} ${y + 94}H${r}`, C.edge, 1, 'opacity=".2"') + worn(l, r, y + 1.6, 3.4, 40);
    for (let x = l + 60; x < r; x += 170 + k() * 260) art += moss(x, x + 40 + k() * 110, y, 8 + k() * 9, Math.round(x));
    return art;
  }

  // Everything behind the fight, from far to near. The view is l..r wide and t..b high. It is lightest where the players
  // are. In Unity each layer is a picture of its own that follows the camera by its share, so that the room feels deep.
  // The haze between two layers lies on the nearer edge of the further one: `alone` gives a layer its haze by itself.
  function layers(l, t, r, b, alone) {
    const w = r - l, h = b - t, X = q => l + q * w, Y = q => t + q * h, area = `filterUnits="userSpaceOnUse" x="${l - 60}" y="${t - 60}" width="${w + 120}" height="${h + 120}"`;
    const [sky, skyDef] = linear([[0, '#0b1821'], [0.28, '#142a34'], [0.6, '#284a55'], [0.86, '#2f545d'], [1, '#1a343e']]);
    const [mist, mistDef] = linear([[0, '#4c777e', 0], [0.5, '#4c777e', 0.1], [0.86, '#4c777e', 0.5], [1, '#4c777e', 0.26]]);
    const [beam, beamDef] = linear([[0, '#cfe8e0', 0.24], [0.5, '#cfe8e0', 0.07], [1, '#e4f4ea', 0]]);
    const blurry = uid('q'), soft = uid('s'), cloud = uid('c'), wash = uid('w');
    // Paint: a wandering outline, blotches as in thin ink, and an edge lit from the window behind.
    const paint = (blur, light, strength, seed, rough) => {
      const id = uid('p');
      return [id, `<filter id="${id}" ${area}><feTurbulence type="fractalNoise" baseFrequency=".021" numOctaves="3" seed="${seed}" result="n"/><feDisplacementMap in="SourceGraphic" in2="n" scale="${rough}" xChannelSelector="R" yChannelSelector="G" result="a"/>` +
        `<feTurbulence type="fractalNoise" baseFrequency=".006 .011" numOctaves="5" seed="${seed + 5}"/><feColorMatrix values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 1.7 0 0 0 -.78" result="q"/><feFlood flood-color="${light}" flood-opacity="${strength * 0.3}"/><feComposite in2="q" operator="in"/><feComposite in2="a" operator="in" result="blot"/>` +
        `<feOffset in="a" dx="2.6" dy="3" result="o"/><feComposite in="a" in2="o" operator="out" result="e"/><feFlood flood-color="${light}" flood-opacity="${strength}"/><feComposite in2="e" operator="in" result="edge"/>` +
        `<feMerge><feMergeNode in="a"/><feMergeNode in="blot"/><feMergeNode in="edge"/></feMerge>${blur ? `<feGaussianBlur stdDeviation="${blur}"/>` : ''}</filter>`];
    };
    const [pCity, dCity] = paint(2.2, '#a9cfc9', 0.42, 3, 5), [pMid, dMid] = paint(1.5, '#a3cbc7', 0.4, 8, 4), [pNear, dNear] = paint(0, '#8db9bb', 0.5, 14, 2.6);
    const defs = skyDef + mistDef + beamDef + dCity + dMid + dNear + `<filter id="${soft}" ${area}><feGaussianBlur stdDeviation="2.2"/></filter><filter id="${blurry}" ${area}><feGaussianBlur stdDeviation="1.3"/></filter><filter id="${wash}" ${area}><feGaussianBlur stdDeviation="26"/></filter>` +
      `<filter id="${cloud}" ${area}><feTurbulence type="fractalNoise" baseFrequency=".0014 .0046" numOctaves="4" seed="21"/><feColorMatrix values="0 0 0 0 .34 0 0 0 0 .52 0 0 0 0 .55 2.6 0 0 0 -1.02"/><feComposite in2="SourceGraphic" operator="in"/></filter>`;
    const veil = o => `<rect x="${l - 40}" y="${t}" width="${w + 80}" height="${h}" fill="url(#${mist})" opacity="${n(o)}"/>`;
    const clouds = o => g(`<rect x="${l - 40}" y="${n(Y(0.3))}" width="${w + 80}" height="${n(h * 0.7)}" fill="url(#${mist})"/>`, '', `filter="url(#${cloud})" opacity="${o}"`);
    // Haze over the shapes of one layer only. With all layers together one veil does for everything behind it.
    const hazed = (art, ...veils) => {
      if (!alone) return art + veils.map(veil).join('') + clouds(veils[0]);
      const m = uid('m');
      return `<mask id="${m}" style="mask-type:alpha" maskUnits="userSpaceOnUse" x="${l - 40}" y="${t}" width="${w + 80}" height="${h}">${art}</mask>` + art + g(veils.map(veil).join(''), '', `mask="url(#${m})"`);
    };
    const k = chance(12);
    // Piers grow paler towards the floor, so that a dark coat is never lost in front of one.
    const pier = uid('l'), pierDef = `<linearGradient id="${pier}" gradientUnits="userSpaceOnUse" x1="0" y1="${n(Y(0.62))}" x2="0" y2="${n(Y(0.8))}"><stop offset="0" stop-color="#0c1e28"/><stop offset="1" stop-color="#2f5560"/></linearGradient>`;
    let city = '', mid = '', near = '', motes = '', lamps = '';
    const [CITY, MID, NEAR, LIT] = ['#20444e', '#15323c', '#0c1e28', '#5f8d94'];
    for (let i = 0; i < 26; i++) { const q = i / 25, hill = 0.3 + 0.34 * Math.abs(q - 0.5) * 2; city += tower(X(q) + (k() - 0.5) * 70, b, 50 + k() * 78, h * (hill * 0.86 + k() * 0.22), CITY, 100 + i * 7, i % 3 === 0 ? '#e9dcae' : null); }
    // The hall beyond: thin piers and high arches, a stopped wheel, and chains that hold nothing.
    mid += gear(X(0.18), Y(0.42), h * 0.21, 34, MID, { spokes: 8, turn: 7, arm: 5, depth: h * 0.014 }) + gear(X(0.292), Y(0.62), h * 0.1, 20, MID, { spokes: 6, turn: 3, arm: 6, depth: h * 0.012 }) + gear(X(0.95), Y(0.58), h * 0.19, 30, MID, { spokes: 8, arm: 5, depth: h * 0.014 });
    for (let i = 0; i <= 7; i++) if (i !== 3 && i !== 4) mid += column(X(0.035 + i * 0.1328), Y(0.16), b, 34, MID, LIT);
    for (let i = 0; i < 7; i++) if (i < 2 || i > 4) { const a = X(0.035 + i * 0.1328), e = X(0.035 + (i + 1) * 0.1328), wide = e - a - 30, x = (a + e) / 2; mid += p(`M${n(a - 4)} ${t - 20}H${n(e + 4)}V${n(Y(0.2))}H${n(a - 4)}Z` + lancet(x, wide, Y(0.2), Y(0.2)) + foil(x, Y(0.018), 30, 5, -90), MID, 'fill-rule="evenodd"'); }
    [[0.4, 0.36], [0.605, 0.27], [0.83, 0.36], [0.11, 0.24]].forEach(([q, e]) => { mid += chain(X(q), t, Y(e), 9, MID) + turned(X(q), [[3, Y(e)], [13, Y(e) + 10], [13, Y(e) + 34], [5, Y(e) + 44], [0, Y(e) + 60]], MID); });
    [[0.075, 0.5], [0.255, 0.33], [0.385, 0.56], [0.635, 0.5], [0.74, 0.62], [0.9, 0.36]].forEach(([q, e]) => { lamps += line(`M${n(X(q))} ${t}V${n(Y(e))}`, MID, 1.6) + glow(X(q), Y(e) + 16, 78, '#ffdf9e', 0.5) + p(`M${n(X(q) - 8)} ${n(Y(e) + 5)}H${n(X(q) + 8)}L${n(X(q) + 5)} ${n(Y(e) + 27)}H${n(X(q) - 5)}Z`, '#fff0c9') + p(`M${n(X(q) - 12)} ${n(Y(e) + 6)}L${n(X(q))} ${n(Y(e) - 10)}L${n(X(q) + 12)} ${n(Y(e) + 6)}Z`, MID); });
    // The window the fight stands in front of.
    const bays = Math.round(w / 830), wide = w / bays;
    for (let i = 0; i < bays; i++) near += bay(X(i / bays) + 52, X((i + 1) / bays) - 52, t - 60, Y(0.52), b, NEAR, LIT, 71 + i * 5, bays % 2 && i === (bays - 1) / 2);
    for (let i = 0; i <= bays; i++) { near += column(X(i / bays), Y(0.44), b, 104, `url(#${pier})`, LIT); if (i && i < bays) near += statue(X(i / bays), Y(0.7), 1.25, '#234651', LIT, i % 2 ? 1 : -1); }
    for (let i = 0; i < bays; i++) near += weed(X(i / bays) + 90, Y(0.36), 150, NEAR, 71 + i, true) + weed(X((i + 1) / bays) - 120, Y(0.3), 190, NEAR, 91 + i, true);
    // Torn cloth hung between the piers.
    for (let i = 0; i < bays; i++) { const x = X((i + (i % 2 ? 0.2 : 0.8)) / bays), y = Y(0.1); near += p(`M${n(x - 34)} ${n(y)}H${n(x + 34)}C${n(x + 28)} ${n(y + 110)} ${n(x + 40)} ${n(y + 210)} ${n(x + 26)} ${n(y + 330)}L${n(x + 16)} ${n(y + 270)}L${n(x + 9)} ${n(y + 372)}L${n(x - 4)} ${n(y + 290)}L${n(x - 15)} ${n(y + 344)}L${n(x - 30)} ${n(y + 250)}C${n(x - 40)} ${n(y + 160)} ${n(x - 28)} ${n(y + 80)} ${n(x - 34)} ${n(y)}Z`, NEAR) + [-20, -4, 14].map(q => p(`M${n(x + q)} ${n(y)}C${n(x + q + 8)} ${n(y + 90)} ${n(x + q - 6)} ${n(y + 160)} ${n(x + q + 3)} ${n(y + 250)}C${n(x + q)} ${n(y + 160)} ${n(x + q + 12)} ${n(y + 90)} ${n(x + q)} ${n(y)}Z`, LIT, 'opacity=".4"')).join(''); }
    const beams = g([[0.3, 0.35, 0.12, 0.26], [0.45, 0.5, 0.36, 0.5], [0.58, 0.67, 0.6, 0.8], [0.74, 0.77, 0.9, 1]].map(q => p(`M${n(X(q[0]))} ${t}H${n(X(q[1]))}L${n(X(q[3]))} ${b}H${n(X(q[2]))}Z`, `url(#${beam})`)).join(''), '', `filter="url(#${wash})"`);
    for (let i = 0; i < 110; i++) { const s = k() ** 3; motes += dot(X(k()), Y(0.08 + k() * 0.86), 0.9 + s * 4, '#e6f3e6', `opacity="${n(0.12 + k() * 0.5)}"`); }
    const cx = X(0.5), cy = Y(0.42);
    return {
      defs,
      far: `<rect x="${l}" y="${t}" width="${w}" height="${h}" fill="url(#${sky})"/>` + glow(cx, cy, w * 0.5, '#7fb0ac', 0.5) + glow(cx, cy, w * 0.2, '#f6f4d8', 0.72) + g(clockFace(cx, cy, h * 0.35, '#2b525c', [[-52, 0.62], [128, 0.42]]), '', `filter="url(#${soft})" opacity=".85"`) + (alone ? [0.8, 0.62, 0.3].map(veil).join('') : clouds(0.7)),
      city: hazed(g(city, '', `filter="url(#${pCity})" opacity=".8"`), ...(alone ? [0.8, 0.62, 0.3] : [0.8])),
      mid: hazed(g(mid, '', `filter="url(#${pMid})" opacity=".92"`) + g(lamps, '', `filter="url(#${blurry})"`), ...(alone ? [0.62, 0.3] : [0.62])),
      beams,
      near: hazed(pierDef + g(near, '', `filter="url(#${pNear})"`), 0.3),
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
    const blur = uid('b'), far = uid('b'), h = b - t, w = r - l;
    const [edge, edgeDef] = radial([[0, C.abyss, 0], [0.62, C.abyss, 0], [0.86, C.abyss, 0.42], [1, C.abyss, 0.84]], { cx: 0.53, cy: 0.56, r: 0.72 });
    const [low, lowDef] = linear([[0, C.abyss, 0.7], [0.14, C.abyss, 0], [0.9, C.abyss, 0], [1, C.abyss, 0.86]]);
    const drape = (x, s) => g(p('M-150 -20H170C150 60 96 96 40 100C58 150 30 214 -8 262C-4 190 -34 150 -66 118C-110 96 -140 40 -150 -20Z', C.abyss) + line('M60 -20C70 120 30 220 44 330', C.abyss, 6) + line('M-90 -20C-96 90 -70 150 -84 236', C.abyss, 4), `translate(${n(x)} ${t}) scale(${s})`);
    return edgeDef + lowDef + `<filter id="${blur}" filterUnits="userSpaceOnUse" x="${l - 90}" y="${t - 90}" width="${w + 180}" height="${h + 180}"><feGaussianBlur stdDeviation="9"/></filter>` +
      g(drape(l + 40, 1.1) + drape(r - 30, -1.2).replace('scale(-1.2)', 'scale(-1.2 1.2)') + weed(l + w * 0.16, b + 16, 116, C.abyss, 3) + weed(r - w * 0.05, b + 14, 128, C.abyss, 8) + weed(r - w * 0.13, b + 16, 108, C.abyss, 9) + weed(l + w * 0.05, b + 16, 120, C.abyss, 19) + weed(l + w * 0.62, b + 20, 96, C.abyss, 29), '', `filter="url(#${blur})"`) +
      `<rect x="${l}" y="${t}" width="${w}" height="${h}" fill="url(#${edge})"/><rect x="${l}" y="${t}" width="${w}" height="${h}" fill="url(#${low})"/>`;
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
    const shape = 'M1 -21C3 -12 11 -6 11 5C11 14 6 19 0 19C-6 19 -11 14 -11 5C-11 -4 -4 -9 1 -21Z';
    const [id, def] = radial([[0, C.white], [0.42, C.white], [0.7, colour], [1, colour]], { cy: 0.72, r: 0.62 });
    return g((full ? glow(0, 3, 34, colour, 0.5) + def + p(shape, `url(#${id})`) : p(shape, C.abyss, `stroke="${C.edge}" stroke-width="1.1" opacity=".75"`)) + line('M-15 6C-15 18 -8 25 0 25C8 25 15 18 15 6', C.ink, 3.6) + line('M-15 6C-15 18 -8 25 0 25C8 25 15 18 15 6', C.edge, 0.9, 'opacity=".8"') + p('M-2.4 24L0 33L2.4 24Z', C.edge, 'opacity=".8"'), `translate(${n(x)} ${n(y)}) scale(${s || 1})`);
  }

  // Light, nine beads on a wick. Every third is larger, because three are one heal.
  function wick(x, y, light, colour, s) {
    let art = line('M0 0H236', C.ink, 6) + line('M0 0H236', C.edge, 0.9, 'opacity=".7"') + p('M236 -3L252 0L236 3Z', C.edge, 'opacity=".8"');
    for (let i = 0; i < 9; i++) {
      const cx = 14 + i * 26, third = i % 3 === 2, r = third ? 9 : 5, on = i < light;
      if (on) art += glow(cx, 0, r * 2.8, colour, 0.5);
      art += p(`M${cx} ${n(-r * 1.4)}L${cx + r * 0.8} 0L${cx} ${n(r * 1.4)}L${cx - r * 0.8} 0Z`, on ? (third ? '#fff3cf' : colour) : C.abyss, `stroke="${on ? C.ink : C.edge}" stroke-width="1.1"`);
    }
    return g(art, `translate(${n(x)} ${n(y)}) scale(${s || 1})`);
  }

  // The face in a small pointed window, in a frame of thin iron.
  function badge(x, y, who, s, fallen) {
    const clip = uid('m'), window = lancet(0, 84, -14, 40), frame = lancet(0, 96, -14, 46);
    return g(p(frame, C.ink) + `<clipPath id="${clip}"><path d="${window}"/></clipPath>` + p(window, C.abyss) + glow(0, 0, 70, WHO[who].colour, 0.26) + g(fallen ? A.ghost({ who, x: 0, y: 26, scale: 0.95 }) : A.spirit({ who, x: who === 'glim' ? -13 : 0, y: { tall: 118, wide: 84, round: 104, hook: 100 }[WHO[who].head], scale: 1.02, glow: 0.4, weapon: null }), '', `clip-path="url(#${clip})"`) +
      line(window, WHO[who].colour, 1.3) + line(frame, C.edge, 1) + p('M-52 45H52V55H-52Z', C.ink, `stroke="${C.edge}" stroke-width="1"`) + [-44, -30, -15, 0, 15, 30, 44].map((q, i) => i % 3 ? line(`M${q} 48V52`, C.edge, 1.1) : dot(q, 50, 2, C.edge)).join('') + p('M0 -108C4 -100 4 -96 0 -90C-4 -96 -4 -100 0 -108Z', WHO[who].colour), `translate(${n(x)} ${n(y)}) scale(${s})`);
  }

  function playerHud(x, y, who, health, light, s, name) {
    const colour = WHO[who].colour;
    let art = badge(58, 76, who, 0.8, health === 0);
    for (let i = 0; i < 5; i++) art += pane(134 + i * 38, 46, i < health, colour, 0.9);
    art += wick(116, 96, light, C.gold, 0.84);
    if (name) art += `<text x="126" y="122" class="ui" fill="${C.mist}" font-size="22">${name}</text>`;
    return g(art, `translate(${x} ${y}) scale(${s || 1})`);
  }

  function bossBar(x, y, w, share, name) {
    const h = w / 2, end = way => g(p('M0 -9H9L52 0L9 9H0Z', C.ink, `stroke="${C.edge}" stroke-width="1.1" stroke-linejoin="round"`) + dot(9, 0, 2.6, C.edge), `translate(${way * h} 0) scale(${way} 1)`);
    let marks = '';
    for (let i = 0; i <= 60; i++) marks += line(`M${n(-h + w * i / 60)} 10V${i % 5 ? 13 : 18}`, C.edge, i % 5 ? 1 : 1.8, 'opacity=".8"');
    return g(marks + p(`M${-h} -7H${h}V7H${-h}Z`, C.abyss, `stroke="${C.edge}" stroke-width="1.2"`) + p(`M${-h + 3} -4H${n(-h + 3 + (w - 6) * share)}V4H${-h + 3}Z`, C.paper) + line(`M${n(-h + 3 + (w - 6) * share)} -8V8`, C.white, 2.4) + end(1) + end(-1) +
      `<text x="0" y="-24" text-anchor="middle" class="display" fill="${C.paper}" font-size="34" letter-spacing="2">${name}</text>`, `translate(${x} ${y})`);
  }

  // Marks which Lantern Spirit is yours.
  // A plain white arrow head, its tip at x, y. Large, with a dark edge, so that it is found at a glance.
  const marker = (x, y) => p(`M${x - 21} ${y - 34}L${x} ${y - 23}L${x + 21} ${y - 34}L${x} ${y}Z`, C.white, `stroke="${C.ink}" stroke-width="5" stroke-linejoin="round" paint-order="stroke"`);

  root.WorldArt = { gear, chain, weed, tower, clockFace, column, hook, ledge, floor, wall, lancet, foil, turned, bay, statue, scroll, worn, moss, layers, backdrop, foreground, rail, trolley, pane, wick, badge, playerHud, bossBar, marker, chance };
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
