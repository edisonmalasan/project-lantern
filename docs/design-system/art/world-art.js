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

  // The player's mask and fire, close by, on a quiet dark window. 84 by 112, round its middle. A Ghost's mask is empty, its fire is steam.
  // Where each stands: the collar's place and the size, so that every fire has room and all masks look equally large.
  const BUST = { wick: [4, 29, 0.66], reed: [2, 26, 0.55], tallow: [2, 31, 0.6], glim: [15.5, 27, 0.56] };
  function portrait(who, lit) {
    const M = root.LanternMask || require('./mask-art.js'), window = lancet(0, 78, 12, 56), [x, y, k] = BUST[who], w = WHO[who], half = w.cut.cowl * 1.5;
    const coat = p(`M${n(-half * 0.8)} 8C${n(-half)} 18 ${n(-half * 1.1)} 30 ${n(-half * 1.12)} 46H${n(half * 1.12)}C${n(half * 1.1)} 30 ${n(half)} 18 ${n(half * 0.8)} 8Z`, C.ink);
    const head = lit ? glow(-3, -34, 78, w.colour, 0.26) + M.fire(who, 1, { sparks: false }) + coat + M.cape(w) + M.neck() + M.mask(who) : M.ghost({ who });
    return p(window, C.ink) + p(lancet(0, 73, 12, 56), lit ? '#142028' : C.abyss) + g(head, `translate(${x} ${y}) scale(${k})`) + p('M-42 50H42V56H-42Z', C.ink) + line('M-35 52.6H35', lit ? M.TONE[who].flame[1] : C.steelDark, 1.6);
  }

  function playerHud(x, y, who, health, light, s, name) {
    const colour = (root.LanternMask || require('./mask-art.js')).TONE[who].flame[1];
    let art = `<svg x="14" y="11" width="86" height="114" viewBox="-42 -56 84 112">${portrait(who, health > 0)}</svg>`; // Its own small window cuts off what is below.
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

  root.WorldArt = { gear, chain, weed, tower, clockFace, column, hook, ledge, floor, wall, lancet, foil, turned, bay, statue, scroll, worn, moss, layers, backdrop, foreground, rail, trolley, pane, wick, portrait, playerHud, bossBar, marker, chance };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.WorldArt;
})(typeof window !== 'undefined' ? window : globalThis);
