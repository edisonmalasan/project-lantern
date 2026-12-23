/* Project Lantern: the pictures of the display on screen, each in its own colours. tools/build-hud.mjs makes one file of
   each in Resources/Hud, where HudPictures finds it by its name. size: how large it is shown on a 1920 by 1080 screen.
   scale: how many times larger the file is. Needs lantern-art.js and world-art.js first. */
(function (root) {
  'use strict';
  const need = (name, file) => root[name] || (typeof require !== 'undefined' ? require(file) : null);
  const A = need('LanternArt', './lantern-art.js'), W = need('WorldArt', './world-art.js');
  const { C, WHO, line, path: p, dot, group: g, glow, radial, linear, n, uid } = A;

  // The colour of a player's light on screen. Wick's is the yellow of his own flame: more orange, it would look like a Snare.
  const LIGHT = { wick: WHO.wick.flame[2], reed: WHO.reed.colour };

  // One point of health: a flame in an iron cradle. 28 by 44, round its middle.
  const DROP = 'M1.5 -21C4 -12 12.4 -7 12.4 4.6C12.4 13 7 17.6 0 17.6C-7 17.6 -12.4 13 -12.4 4.6C-12.4 -4 -5 -9 1.5 -21Z';
  const cradle = line('M-12.6 9C-11 18 -6 19.4 0 19.4C6 19.4 11 18 12.6 9', C.ink, 4) + line('M-12.6 9C-11 18 -6 19.4 0 19.4C6 19.4 11 18 12.6 9', C.steel, 1.3) + p('M-2.8 18.6L0 22L2.8 18.6Z', C.steel);
  function flame(who, lit) {
    const colour = LIGHT[who];
    if (!lit)
      // Lost: empty, cracked right across, and with no light at all.
      return p(DROP, C.abyss, `stroke="${C.ink}" stroke-width="3.4"`) + p(DROP, 'none', `stroke="${C.edge}" stroke-width="1.5"`) + line('M-7.5 11L-1.6 3.4L-3.4 0.6L6.4 -8.6', C.ink, 4.4) + line('M-7.5 11L-1.6 3.4L-3.4 0.6L6.4 -8.6', C.edge, 1.7) + cradle;
    const [id, def] = radial([[0, C.white], [0.34, '#fffbe9'], [0.66, colour], [1, colour]], { cy: 0.72, r: 0.66 });
    return def + p(DROP, C.ink, `stroke="${C.ink}" stroke-width="3.4" stroke-linejoin="round"`) + p(DROP, `url(#${id})`) + cradle;
  }

  // Light: cut beads. Every third is larger, because three are one heal.
  function bead(r, lit, third) {
    const cut = q => `M0 ${n(-q)}L${n(q)} 0L0 ${n(q)}L${n(-q)} 0Z`, k = r - 1;
    if (!lit) return p(cut(k), C.abyss, `stroke="${C.ink}" stroke-width="2" stroke-linejoin="round" paint-order="stroke"`) + p(cut(k * 0.78), C.abyss, `stroke="${C.edge}" stroke-width="${third ? 1.7 : 1.3}" stroke-linejoin="round"`);
    return p(cut(k), C.ink, `stroke="${C.ink}" stroke-width="2" stroke-linejoin="round"`) + p(cut(k * 0.86), C.gold) + p(`M0 ${n(-k * 0.86)}L${n(k * 0.86)} 0L0 0Z`, '#fff3cf') + p(`M0 ${n(k * 0.86)}L${n(-k * 0.86)} 0L0 0Z`, C.ink, 'opacity=".22"') + (third ? p(cut(k * 0.4), C.white) : '');
  }

  // The player's own lamp, close by, in a pointed window. 84 by 112, round its middle.
  function lamp(who, lit) {
    const clip = uid('m'), frame = W.lancet(0, 82, 15.5, 55), pane = W.lancet(0, 71, 12.5, 47), colour = LIGHT[who];
    const inside = who === 'reed' ? { x: 0, y: 118, scale: 1.02 } : { x: 0, y: 112, scale: 1.1 };
    return p(frame, C.ink) + `<clipPath id="${clip}"><path d="${pane}"/></clipPath>` + p(pane, lit ? C.deep : C.abyss) +
      g((lit ? glow(0, 4, 62, colour, 0.34) + A.spirit({ who, ...inside, glow: 0.4, weapon: null }) : A.ghost({ who, x: 0, y: who === 'reed' ? 30 : 26, scale: who === 'reed' ? 0.94 : 1.02 })), '', `clip-path="url(#${clip})"`) +
      line(pane, lit ? colour : C.steelDark, 1.8) + line(frame, C.edge, 1.2) +
      p('M-41 47H41V55.4H-41Z', C.ink, `stroke="${C.edge}" stroke-width="1.1"`) + [-33, -22, -11, 0, 11, 22, 33].map((q, i) => i % 3 ? line(`M${q} 49.4V53`, C.edge, 1.2) : dot(q, 51.2, 1.9, C.edge)).join('');
  }

  // Lies over the boss's bar, which is 720 by 12 in the middle of it, and leaves it free. 840 by 48, round its middle.
  function bossFrame() {
    let marks = '';
    for (let i = 0; i <= 60; i++) { const x = n(-360 + 12 * i), long = i % 5 === 0; marks += line(`M${x} 11V${long ? 21 : 15.5}`, C.ink, long ? 5 : 3.6) + line(`M${x} 11V${long ? 21 : 15.5}`, long ? C.mist : C.steel, long ? 2.2 : 1.3); }
    // A clock hand points outwards at each end.
    const end = way => g(p('M0 -10.5H7C9 -17 22 -17 24 -7L57 0L24 7C22 17 9 17 7 10.5H0Z', C.ink, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round"`) + p('M0 -9H8C10 -14.6 21 -14.6 22.6 -5.4L53 0L22.6 5.4C21 14.6 10 14.6 8 9H0Z', C.bronze, `stroke="${C.bronzeLight}" stroke-width="1.1" stroke-linejoin="round"`) + dot(15, 0, 5, C.ink) + dot(15, 0, 2.2, C.bronzeLight), `translate(${way * 361} 0) scale(${way} 1)`);
    // The bar's own edge: a hollow frame.
    const edge = (o, i) => `M-${360 + o} -${6 + o}H${360 + o}V${6 + o}H-${360 + o}ZM-${360 + i} -${6 + i}V${6 + i}H${360 + i}V-${6 + i}Z`;
    return marks + p(edge(4.4, 0), C.ink) + p(edge(3.2, 1.6), C.steel) + end(1) + end(-1);
  }

  const picture = (name, width, height, scale, art) => ({ name, size: [width, height], scale, art });
  root.LanternHud = () => [
    ...['wick', 'reed'].flatMap(who => [
      picture('flame-' + who, 28, 44, 4, flame(who, true)), picture('flame-out-' + who, 28, 44, 4, flame(who, false)),
      picture('lamp-' + who, 84, 112, 3, lamp(who, true)), picture('lamp-out-' + who, 84, 112, 3, lamp(who, false))
    ]),
    picture('bead', 14, 14, 4, bead(7, true, false)), picture('bead-out', 14, 14, 4, bead(7, false, false)),
    picture('bead-third', 22, 22, 4, bead(11, true, true)), picture('bead-third-out', 22, 22, 4, bead(11, false, true)),
    picture('boss-frame', 840, 48, 2, bossFrame())
  ];
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternHud;
})(typeof window !== 'undefined' ? window : globalThis);
