/* Project Lantern: the pictures of the display on screen, each in its own colours. tools/build-hud.mjs makes one file of
   each in Resources/Hud, where HudPictures finds it by its name. size: how large it is shown on a 1920 by 1080 screen.
   scale: how many times larger the file is. Needs lantern-art.js, world-art.js and mask-art.js first. */
(function (root) {
  'use strict';
  const need = (name, file) => root[name] || (typeof require !== 'undefined' ? require(file) : null);
  const A = need('LanternArt', './lantern-art.js'), W = need('WorldArt', './world-art.js'), M = need('LanternMask', './mask-art.js');
  const { C, WHO, line, path: p, dot, group: g, glow, radial, linear, n, uid } = A;

  // The colour of a player's light on screen: that of their fire.
  const LIGHT = Object.fromEntries(Object.keys(M.TONE).map(who => [who, M.TONE[who].flame[1]]));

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

  /**
   * Mask and fire as one filled shape: for the arrow to a friend, the map and the sign over a head, 24 pixels high there. 32 by 32, round its middle.
   * One colour for the fire, one dark for the mask, two large eyes. Nothing else can be seen at that size.
   */
  const EYES = [[-4.6, -14], [10.4, -14]], BIGGER = 1.3, THIN = 1.7; // The mask is drawn larger than its fire, or its eyes would be lost.
  function sign(who) {
    const size = who === 'reed' ? THIN : BIGGER, face = M.MASK[who].d, mid = [2.5, -18], big = `translate(${n(mid[0] - mid[0] * size)} ${n(mid[1] - mid[1] * size)}) scale(${size})`, tongues = M.FIRE[who].map((_, i) => M.tongue(who, i)), fire = tongues.map(t => t.body).join('');
    const all = [...tongues.flatMap(t => t.points), ...[...face.matchAll(/(-?[\d.]+) (-?[\d.]+)/g)].map(m => [0, 1].map(i => mid[i] + (m[i + 1] - mid[i]) * size))], [l, r] = [Math.min, Math.max].map(f => f(...all.map(v => v[0]))), [t, b] = [Math.min, Math.max].map(f => f(...all.map(v => v[1]))), k = 26 / Math.max(r - l, b - t);
    const edge = (d, w, c, by = 1) => p(d, c, `stroke="${c}" stroke-width="${n(w / k / by)}" stroke-linejoin="round"`), eye = ([a, b]) => p(`M${a - 3.9} ${b}C${a - 3.9} ${b - 5} ${a - 1} ${b - 8} ${a + 1.4} ${b - 10}C${a + 3.6} ${b - 6} ${a + 4} ${b - 3} ${a + 3.9} ${b}C${a + 3.6} ${b + 8} ${a - 3.6} ${b + 8} ${a - 3.9} ${b}Z`, C.white);
    return `<g transform="scale(${k}) translate(${n(-(l + r) / 2)} ${n(-(t + b) / 2)})">` + edge(fire, 3, C.ink) + g(edge(face, 5, C.ink, size), big) + p(fire, LIGHT[who]) + g(edge(face, 2, LIGHT[who], size) + p(face, C.ink) + EYES.map(eye).join(''), big) + '</g>';
  }

  // Lies over the boss's bar, which is 720 by 12 in the middle of it, and leaves it free. 840 by 48, round its middle.
  function bossFrame() {
    let marks = '';
    for (let i = 0; i <= 12; i++) { const x = n(-360 + 60 * i); marks += line(`M${x} 11V17`, C.ink, 4.4) + line(`M${x} 11V17`, C.steel, 1.5); }
    // A clock hand points outwards at each end.
    const end = way => g(p('M0 -10.5H7C9 -17 22 -17 24 -7L57 0L24 7C22 17 9 17 7 10.5H0Z', C.ink, `stroke="${C.ink}" stroke-width="3" stroke-linejoin="round"`) + p('M0 -9H8C10 -14.6 21 -14.6 22.6 -5.4L53 0L22.6 5.4C21 14.6 10 14.6 8 9H0Z', C.bronze, `stroke="${C.bronzeLight}" stroke-width="1.1" stroke-linejoin="round"`) + dot(15, 0, 5, C.ink) + dot(15, 0, 2.2, C.bronzeLight), `translate(${way * 361} 0) scale(${way} 1)`);
    // The bar's own edge: a hollow frame.
    const edge = (o, i) => `M-${360 + o} -${6 + o}H${360 + o}V${6 + o}H-${360 + o}ZM-${360 + i} -${6 + i}V${6 + i}H${360 + i}V-${6 + i}Z`;
    return marks + p(edge(4.4, 0), C.ink) + p(edge(2.6, 1.5), C.steel) + end(1) + end(-1);
  }

  const picture = (name, width, height, scale, art) => ({ name, size: [width, height], scale, art });
  root.LanternHud = () => [
    ...['wick', 'reed', 'tallow', 'glim'].flatMap(who => [
      picture('flame-' + who, 28, 44, 4, flame(who, true)), picture('flame-out-' + who, 28, 44, 4, flame(who, false)),
      picture('lamp-' + who, 84, 112, 3, W.portrait(who, true)), picture('lamp-out-' + who, 84, 112, 3, W.portrait(who, false)), picture('sign-' + who, 32, 32, 4, sign(who))
    ]),
    picture('bead', 14, 14, 4, bead(7, true, false)), picture('bead-out', 14, 14, 4, bead(7, false, false)),
    picture('bead-third', 22, 22, 4, bead(11, true, true)), picture('bead-third-out', 22, 22, 4, bead(11, false, true)),
    picture('boss-frame', 840, 48, 2, bossFrame())
  ];
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternHud;
})(typeof window !== 'undefined' ? window : globalThis);
