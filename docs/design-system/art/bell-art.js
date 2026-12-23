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
