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
    if (w.draw) return w.draw(w, f);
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
    const armLength = w.arm ? 19 : 15;
    const arm = (which, dx) => {
      const a = base.arms[which];
      const [ex, ey] = at(shoulder[0] + dx, shoulder[1], a[0], armLength);
      const [hx, hy] = at(ex, ey, a[1], armLength);
      if (w.arm) return { hand: [hx, hy], art: w.arm(w, [shoulder[0] + dx, shoulder[1]], [ex, ey], [hx, hy], a[1], which, base, f) };
      return { hand: [hx, hy], art: limb(shoulder[0] + dx, shoulder[1], ex, ey, 3.4, 2.8, w) + limb(ex, ey, hx, hy, 2.8, 2.5, w) + dot(hx, hy, 3.5, C.ink) };
    };
    const back = arm(0, -4), front = arm(1, 5);
    const heart = w.heart || HEART[w.head];
    const headTurn = base.head;
    const cosine = Math.cos(rad(headTurn)), sine = Math.sin(rad(headTurn));
    const light = [cx + heart[0] * cosine - heart[1] * sine, cy + heart[0] * sine + heart[1] * cosine];
    const weapon = o.weapon === null || base.weapon === null || base.weapon === undefined ? '' :
      g(WEAPON[o.weapon || 'blade'](), `translate(${n(front.hand[0])} ${n(front.hand[1])}) rotate(${n(90 - base.weapon)})`);
    const inner =
      (o.glow === false || !f.lit ? '' : glow(light[0], light[1], 92 * (0.8 + f.h * 0.2), w.colour, o.glow ?? 0.34)) +
      (w.behind ? g(w.behind(w, f), `translate(0 ${n(hipY)}) rotate(${n(base.lean * 0.8)})`) : '') +
      (w.arm ? '' : back.art) + piece(0, false) + piece(4, false) +
      leg(-3, hipY, base.legs[0], legLength, w) + leg(4, hipY, base.legs[1], legLength, w) +
      taper(cx, cy + 2, 0, hipY, 7.5, 6, C.ink) +
      piece(1, false) + piece(3, true) + piece(2, true) +
      (w.arm && !base.up ? back.art : '') + weapon + front.art +
      g(cowl(w, w.cut.cowl), `translate(${n(cx)} ${n(cy)}) rotate(${n(base.lean * 0.92)})`) +
      g(head(w, f), `translate(${n(cx)} ${n(cy)}) rotate(${n(headTurn)})`) + (w.arm && base.up ? back.art : '');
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
