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
