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
