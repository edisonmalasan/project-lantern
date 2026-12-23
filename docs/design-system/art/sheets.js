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
        part('wound', [-104, -162, 208, 330], shut.clipped + shut.wound),
        part('wound-open', [-122, -164, 244, 328], open.clipped + open.wound),
        // The light in the wound while a thread can take hold of it: the same drop of light as in a hook. 0,0 is its middle.
        part('ready', [-34, -58, 68, 112], g(p('M3 -50C10 -24 30 -14 28 14C28 36 14 46 0 46C-14 46 -28 36 -28 14C-29 -12 -6 -22 3 -50Z', C.thread, `stroke="${C.ink}" stroke-width="5" stroke-linejoin="round" paint-order="stroke"`) + p('M2 -30C7 -12 21 -4 20 14C20 29 10 38 0 38C-10 38 -20 29 -20 14C-20 -4 -3 -10 2 -30Z', C.threadCore) + p('M0 -6C5 4 10 11 9 20C9 27 4 31 0 31C-4 31 -9 27 -9 20C-10 11 -5 4 0 -6Z', C.white))),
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
        // Round the Bell while it hurts: falling, and swinging to the right.
        part('strike-fall', [-146, -274, 292, 460], B.strike(true)), part('strike-sweep', [-250, -178, 400, 354], B.strike(false)),
        // One tooth of the comb along the floor, 50 by 50, leaning the way the wave will run.
        part('slam-tooth', [-32, -58, 64, 60], p('M-25 0L13 -50L25 0Z', C.slam, 'opacity=".5"') + line('M-25 0L13 -50L25 0', C.ink, 13, 'opacity=".75"') + line('M-25 0L13 -50L25 0', C.slam, 9) + line('M-25 0L13 -50L25 0', pale.slam, 4)),
        part('slam-column', [-128, -666, 256, 668], colDef + `<rect x="-120" y="-660" width="240" height="660" fill="url(#${col})"/>` + line(sides, C.ink, 10) + line(sides, pale.slam, 4)),
        // An edge of the band a Sweep will hurt. The band is below it, and the line itself lies inside the band.
        strip('sweep-edge', 40, -8, 24, `<rect x="-22" y="-5" width="44" height="13" fill="${C.ink}" opacity=".6"/><rect x="-22" y="0" width="44" height="3.6" fill="${pale.sweep}"/><rect x="-22" y="7" width="44" height="6" fill="${C.sweep}"/>`),
        part('sweep-hand', [-54, -28, 142, 56], p('M-46 -8L16 -4C22 -20 42 -18 46 -4L80 0L46 4C42 18 22 20 16 4L-46 8Z', C.sweep, `stroke="${C.ink}" stroke-width="10" stroke-linejoin="round"`) + p('M-46 -8L16 -4C22 -20 42 -18 46 -4L80 0L46 4C42 18 22 20 16 4L-46 8Z', C.sweep, `stroke="${pale.sweep}" stroke-width="4" stroke-linejoin="round"`)),
        // Each piece has one minute mark of a clock, and some an hour mark.
        part('ring', [-29, -16, 58, 32], ring + line('M-7 0H7', pale.toll, 3)),
        part('ring-hour', [-29, -16, 58, 32], ring + line('M-19 0H19', pale.toll, 4)),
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
        halo('glow', 100, C.white, GLOW), halo('puff', 60, C.white, [[0, 0.8], [0.4, 0.5], [0.75, 0.14], [1, 0]]),
        // A drop of light that got away.
        part('mote', [-30, -36, 60, 66], glow(0, 0, 29, C.thread, 0.75) + p('M1 -16C3 -7 9 -4 8 4C8 9 4 12 0 12C-4 12 -8 9 -8 4C-9 -4 -2 -7 1 -16Z', C.threadCore) + p('M0 -6C2 -1 4 1 4 5C4 8 2 9 0 9C-2 9 -4 8 -4 5C-4 1 -2 -1 0 -6Z', C.white)),
        part('flat', [-8, -8, 16, 16], `<rect x="-9" y="-9" width="18" height="18" fill="${C.white}"/>`)
      ]
    };
  }

  // What can be stood on or touched in the Bell's room. The solid part of each is exactly as large as its box in
  // BossArena.prefab; 0,0 is the middle of that box, except for the wall and the rail.
  function room() {
    const TILE = 118 * 3, HANG = 7 * 1.45 * 2 * 10;
    return {
      scale: 1, width: 3024, parts: [
        // 30 units wide and 1 high, with its top at 0,0, and grass on it.
        part('floor', [-1500, -22, 3000, 122], W.floor(-1500, 1500, 0, 100)),
        // 4 units wide and 0.4 high. The right one is not the left one turned round: its growth is its own.
        ...[['ledge-left', -800], ['ledge-right', 800]].map(([name, x]) => part(name, [-206, -36, 412, 170], g(W.ledge(x, -20, 400, 40), `translate(${-x} 0)`))),
        // A piece of the wall on the right, which repeats upwards. The side that is touched is at 0, and 0,0 is its foot.
        part('wall', [0, -TILE, 100, TILE], g(W.wall(0, -TILE * 3, TILE, 110, 1), 'translate(0 30)')),
        strip('rail', 2800, -62, 74, W.rail(-1400, 1400, 0)),
        // Ten pairs of links, hanging down from 0,0.
        strip('hanging-chain', 12, 0, HANG, W.chain(0, -7 * 1.45 * 4, HANG + 40, 7, C.ink))
      ]
    };
  }

  // Thin marks round a middle, each from and to a distance and so wide at its thickest.
  const rays = (count, shape) => Array.from({ length: count }, (_, i) => { const [from, to, wide] = shape(i), at = from + (to - from) * 0.35; return g(p(`M0 ${-from}L${wide / 2} ${n(-at)}L0 ${-to}L${-wide / 2} ${n(-at)}Z`, C.white, `stroke="${C.ink}" stroke-width="2" stroke-linejoin="round" paint-order="stroke"`), `rotate(${n(i * 360 / count)})`); }).join('');

  root.LanternSheets = {
    // Small things that are looked at closely: the mark over the player's own head, a hook, and the ring round the chosen one.
    // Also the light of a hit, a clink and the thread: white, for the game to colour, with a dark edge.
    signs: () => ({
      scale: 2, width: 512, parts: [
        // A hit: the twelve hours of a clock. A clink: six short chips.
        part('hit-burst', [-62, -62, 124, 124], rays(12, i => i % 3 ? [24, 36, 2.6] : [10, 60, 5.4])),
        part('clink', [-50, -50, 100, 100], rays(6, i => i % 2 ? [10, 28, 5.4] : [8, 46, 7])),
        part('sliver', [-20, -6, 40, 12], p('M-17 0C-6 -2.6 6 -3 17 0C6 3 -6 2.6 -17 0Z', C.white, `stroke="${C.ink}" stroke-width="1.8" stroke-linejoin="round" paint-order="stroke"`)),
        // A piece of the thread, 32 wide with smooth sides, and of the light beside it, as wide as its box.
        strip('beam', 40, -20, 40, (() => { const [id, def] = linear([[0, C.white, 0], [0.12, C.white, 1], [0.88, C.white, 1], [1, C.white, 0]]); return def + `<rect x="-24" y="-18" width="48" height="36" fill="url(#${id})"/>`; })()),
        strip('beam-glow', 40, -20, 40, (() => { const [id, def] = linear([[0, C.white, 0], [0.2, C.white, 0.08], [0.36, C.white, 0.4], [0.5, C.white, 0.9], [0.64, C.white, 0.4], [0.8, C.white, 0.08], [1, C.white, 0]]); return def + `<rect x="-24" y="-20" width="48" height="40" fill="url(#${id})"/>`; })()),
        part('own-marker', [-26, -40, 52, 46], W.marker(0, 0)),
        part('hook', [-46, -70, 92, 118], glow(0, 0, 44, C.threadCore, 0.6) + W.hook(0, 0, { bare: true })),
        part('hook-ring', [-58, -58, 116, 116], `<circle r="54" fill="none" stroke="${C.ink}" stroke-width="5" stroke-dasharray="4 11.4" stroke-linecap="round"/><circle r="54" fill="none" stroke="${C.threadCore}" stroke-width="2.6" stroke-dasharray="4 11.4" stroke-linecap="round"/>`)
      ]
    }),
    bell, dangers, room
  };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternSheets;
})(typeof window !== 'undefined' ? window : globalThis);
