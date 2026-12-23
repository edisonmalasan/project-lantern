/* Project Lantern: which drawings the game needs as pictures, apart from the Lantern Spirits. tools/build-sheets.mjs
   makes one picture of each sheet. Every part is drawn round its own 0,0, which is where Unity holds and turns it.
   scale: pixels for one unit of the drawing, so 2 is 200 pixels for one unit in Unity.
   Parts that are white here get their colour in the game. */
(function (root) {
  'use strict';
  const need = (name, file) => root[name] || (typeof require !== 'undefined' ? require(file) : null);
  const A = need('LanternArt', './lantern-art.js'), B = need('BellArt', './bell-art.js'), W = need('WorldArt', './world-art.js');
  const { C, line, path: p, dot, group: g, glow, radial, linear, n } = A;

  const part = (name, box, art) => ({ name, box, art });
  const halo = (name, r, colour, stops) => { const [id, def] = radial(stops.map(([at, share]) => [at, colour, share])); return part(name, [-r - 1, -r - 1, r * 2 + 2, r * 2 + 2], def + dot(0, 0, r, `url(#${id})`)); };
  const GLOW = [[0, 1], [0.35, 0.42], [0.7, 0.12], [1, 0]];
  // A piece of something long, which the game stretches along x or repeats: it fills its box to both ends.
  const strip = (name, wide, top, high, art) => part(name, [-wide / 2, top, wide, high], art);

  const LINK = 13 * 1.45 * 2;

  // The Bell: its body is 240 by 320 round 0,0, as large as the box that can be hit.
  function bell() {
    const whole = B.pieces({ awake: true }), shut = B.pieces({ broken: true, awake: true }), open = B.pieces({ broken: true, open: true, awake: true });
    const eyes = [['open', 'open', C.gold], ['slam', 'fierce', C.slam], ['sweep', 'half', C.sweep], ['toll', 'wide', C.toll], ['snare', 'half', C.snare]];
    return {
      scale: 1.5, width: 1024, parts: [
        part('body', [-128, -232, 256, 396], whole.crown + whole.body + whole.line),
        // White, for the game to colour. The dark line stays dark in any colour.
        part('outline', [-140, -176, 280, 352], B.outline(C.white, 1) + whole.line),
        part('pale-line', [-122, -160, 244, 320], B.paleLine(C.white, 1)),
        part('hours', [-84, -150, 168, 36], [-72, -48, -24, 0, 24, 48, 72].map(x => { const y = -130 + 5 * (1 - (x / 90) ** 2); return p(`M${x} ${n(y - 9)}C${x + 4.4} ${n(y - 2)} ${x + 4} ${n(y + 6)} ${x} ${n(y + 7)}C${x - 4} ${n(y + 6)} ${x - 4.4} ${n(y - 2)} ${x} ${n(y - 9)}Z`, C.white); }).join('')),
        part('wound', [-104, -162, 208, 330], shut.wound),
        part('wound-open', [-122, -162, 244, 326], open.wound),
        ...eyes.map(([name, kind, colour]) => part('eye-' + name, [-28, -96, 128, 128], B.eye(1, kind, colour, false))),
        part('eye-closed', [0, -72, 90, 72], B.eye(1, 'closed', C.gold, false)),
        part('eye-dim', [0, -72, 90, 62], B.eye(1, 'open', C.gold, true)),
        part('lip', [-134, -12, 268, 50], whole.metalDef + whole.wholeLip),
        part('lip-half', [-6, -14, 140, 54], shut.metalDef + shut.lipShape(1)),
        // The clapper hangs from the lip: its 0,0 is where it swings.
        part('clapper', [-48, -20, 96, 122], g(B.clapper({}), 'translate(0 -160)')),
        part('tooth', [-22, -4, 44, 58], p('M-17 -2L0 46L17 -2Z', C.slam, `stroke="${C.ink}" stroke-width="3.5" stroke-linejoin="round"`) + line('M-7 4L0 26L7 4', '#ffe3dc', 2)),
        // The clock hand of a Sweep points right. 0,0 is where it grows out of the Bell.
        part('hand', [0, -30, 192, 60], p('M0 -15L78 -10C86 -26 116 -26 122 -9L186 0L122 9C116 26 86 26 78 10L0 15Z', C.steel, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round"`) + dot(101, 0, 8, C.sweep, `stroke="${C.ink}" stroke-width="3"`)),
        part('diamond', [-18, -20, 36, 40], B.diamond),
        // Two links of the chain, after which it repeats.
        strip('chain', 16, -LINK / 2, LINK, W.chain(0, -LINK * 1.5, LINK * 1.5, 13, C.ink)),
        part('trolley', [-60, -42, 120, 80], W.trolley(0, 0)),
        part('slab', [-34, -52, 68, 62], p('M-28 8L-22 -40L24 -33L28 8Z', C.ink) + line('M-22 -39L24 -32', C.edge, 3.4)),
        part('shard', [-14, -12, 30, 26], p('M-10 -8L12 -5L6 11L-9 7Z', C.bronze, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round"`) + line('M-7 -5L9 -3', C.bronzeLight, 1.6))
      ]
    };
  }

  // What the Bell does to the room: every danger has a dark edge and a pale line, so that it also shows without colour.
  function dangers() {
    const pale = { slam: '#ffe3dc', sweep: '#ffe1f3', toll: '#f0e2ff', snare: '#fff0df' };
    const [col, colDef] = linear([[0, C.slam, 0], [1, C.slam, 0.44]]);
    const sides = 'M-120 -660V-4M120 -660V-4' + [-540, -380, -220].map(y => `M-46 ${y - 30}L0 ${y + 16}L46 ${y - 30}`).join('');
    // The band of a Toll ring, cut so that x runs outwards from the middle and y along the ring. It is not see-through, so pieces can overlap.
    const violet = B.mix(C.ink, C.toll, 0.46);
    const ring = `<rect x="-29" y="-20" width="58" height="40" fill="${C.ink}"/><rect x="-25" y="-20" width="50" height="40" fill="${violet}"/><rect x="-25" y="-20" width="5" height="40" fill="${C.toll}"/><rect x="18.6" y="-20" width="6.4" height="40" fill="${C.toll}"/><rect x="22.4" y="-20" width="2.6" height="40" fill="${pale.toll}"/>`;
    const closing = 'M0 -58L43 0L0 58L-43 0Z', band = 'M-62 0C-30 12 30 12 62 0';
    return {
      scale: 1, width: 1024, parts: [
        // A Slam's wave runs to the right. Its box is 60 by 50 on the floor.
        part('wave', [-92, -117, 184, 122], B.wave(0, 0, 1, 60, 50)),
        // One tooth of the comb along the floor, 50 by 50, leaning the way the wave will run.
        part('slam-tooth', [-32, -58, 64, 60], p('M-25 0L13 -50L25 0Z', C.slam, 'opacity=".5"') + line('M-25 0L13 -50L25 0', C.ink, 13, 'opacity=".75"') + line('M-25 0L13 -50L25 0', C.slam, 9) + line('M-25 0L13 -50L25 0', pale.slam, 4)),
        part('slam-column', [-128, -666, 256, 668], colDef + `<rect x="-120" y="-660" width="240" height="660" fill="url(#${col})"/>` + line(sides, C.ink, 10) + line(sides, pale.slam, 4)),
        // An edge of the band a Sweep will hurt. The band is below it, and the line itself lies inside the band.
        strip('sweep-edge', 40, -8, 24, `<rect x="-22" y="-5" width="44" height="13" fill="${C.ink}" opacity=".6"/><rect x="-22" y="0" width="44" height="3.6" fill="${pale.sweep}"/><rect x="-22" y="7" width="44" height="6" fill="${C.sweep}"/>`),
        part('sweep-hand', [-54, -28, 142, 56], p('M-46 -8L16 -4C22 -20 42 -18 46 -4L80 0L46 4C42 18 22 20 16 4L-46 8Z', C.sweep, `stroke="${C.ink}" stroke-width="10" stroke-linejoin="round"`) + p('M-46 -8L16 -4C22 -20 42 -18 46 -4L80 0L46 4C42 18 22 20 16 4L-46 8Z', C.sweep, `stroke="${pale.sweep}" stroke-width="4" stroke-linejoin="round"`)),
        part('ring', [-29, -16, 58, 32], ring),
        part('ring-minute', [-12, -4, 24, 8], line('M-7 0H7', pale.toll, 4)),
        part('ring-hour', [-26, -4, 52, 8], line('M-18 0H18', pale.toll, 4)),
        // Shuts each end of a ring, so that its gap is plain.
        part('ring-end', [-34, -9, 68, 18], line('M-25 0H25', C.ink, 16) + line('M-25 0H25', C.toll, 10) + line('M-25 0H25', pale.toll, 4)),
        // Where the rings will come from: an hour of a clock, pointing out from the middle.
        part('origin', [-26, -16, 56, 32], p('M-18 0C-10 -9 4 -10 24 0C4 10 -10 9 -18 0Z', C.toll, `stroke="${C.ink}" stroke-width="7" stroke-linejoin="round" paint-order="stroke"`) + p('M-10 0C-6 -4 2 -5 12 0C2 5 -6 4 -10 0Z', pale.toll)),
        part('snare-mark', [-54, -70, 108, 140], line(closing, C.ink, 12) + line(closing, C.snare, 8) + line(closing, pale.snare, 2.6)),
        // The held player's box, 120 by 120, and one band for each hit left.
        part('snare-cage', [-64, -64, 128, 128], `<rect x="-60" y="-60" width="120" height="120" rx="26" fill="${C.snare}" opacity=".2"/><rect x="-59" y="-59" width="118" height="118" rx="25" fill="none" stroke="${C.snare}" stroke-width="2" opacity=".55"/>`),
        part('snare-band', [-72, -12, 144, 44], line(band, C.ink, 15) + line(band, C.snare, 9) + line('M-60 -1C-30 10 30 10 60 -1', pale.snare, 2.6) + [-40, 0, 40].map(q => p(`M${q - 6} ${n(9 - Math.abs(q) / 9)}L${q} ${n(24 - Math.abs(q) / 9)}L${q + 6} ${n(9 - Math.abs(q) / 9)}Z`, C.snare, `stroke="${C.ink}" stroke-width="2.4"`)).join('')),
        strip('streak', 200, -4, 8, (() => { const [id, def] = linear([[0, C.white, 0], [1, C.white, 1]], 0, 0, 1, 0); return def + `<rect x="-100" y="-3" width="200" height="6" fill="url(#${id})"/>`; })()),
        // Soft light and dust, white for the game to colour.
        halo('glow', 100, C.white, GLOW), halo('puff', 40, C.white, [[0, 1], [0.55, 0.8], [0.85, 0.25], [1, 0]]),
        part('flat', [-8, -8, 16, 16], `<rect x="-9" y="-9" width="18" height="18" fill="${C.white}"/>`)
      ]
    };
  }

  root.LanternSheets = {
    // Signs over the players' heads.
    signs: () => ({ scale: 2, width: 256, parts: [part('own-marker', [-26, -40, 52, 46], W.marker(0, 0))] }),
    bell, dangers
  };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternSheets;
})(typeof window !== 'undefined' ? window : globalThis);
