// The four lamps of the lands, drawn in the plain lamp's own cell with the hand and ink of the House's things (house-parts.mjs).
// Each is told by its outline: a turnip hanging from an arm, a cone, a wide shade on a thin bone, a bowl of crystals on a stalagmite.
import { Cell, INK, PALE, TIMBER } from './house-parts.mjs';
import { E, G, L, P, drawn } from './drawn.mjs';

const W = 112, H = 176;
// Each material: its colour, its shadow, its light.
const TURNIP = ['#cdc6b2', '#918d80', '#e2ddcb'], SKIN = ['#7d6c7a', '#584c58', '#9c8b97'], LEAF = ['#6f8a5e', '#485f45', '#8fa77a'];
const CONE = ['#80664f', '#513f33', '#a58a6e'], ICE = ['#6f9db5', '#466f88', '#cfe6ee'], SACK = ['#a3936f', '#6f644c', '#beb08d'];
const BONE = ['#cfc7b2', '#938c7c', '#e3ddcb'], CLOTH = ['#c3bca9', '#898476', '#dad4c3'], DRIP = ['#8b8b84', '#585b5a', '#b3b3a8'], CRYSTAL = ['#a9c3c4', '#6c8b91', '#dcebe8'];
const HOLE = '#26313a', f = v => Math.round(v * 10) / 10;

// ---------------------------------------------------------------- Turnip lamp
// No face. Two holes in the dark are what a Mob looks like before you see it, and a mask is a player's. So a leaf is cut into it.
const LEAVES = ['M69 113C58 103 59 85 69 72C79 85 80 103 69 113Z', 'M60 111C46 108 40 96 41 82C53 86 60 97 60 111Z', 'M78 111C92 108 97 96 97 82C85 86 78 97 78 111Z'];
function turnip() {
  const c = new Cell(W, H);
  c.part('M9 163L98 160L101 173Q101 179 97 179H11Q7 179 7 173Z', TIMBER, [['M0 171L104 168V182H0Z', TIMBER[1]], ['M10 165L60 163V165.6L10 168Z', TIMBER[2]]]);
  c.part('M15 166L18 22L31 20L33 165Z', TIMBER, [['M26 16H40V170H27Z', TIMBER[1]]]);
  c.part('M31 60L62 27L70 32L33 73Z', TIMBER, [['M30 72L70 30L74 34L34 80Z', TIMBER[1]]], 4);
  c.part('M9 16L90 9Q98 10 97 16Q96 22 89 23L10 31Z', TIMBER, [['M8 26L98 17V28L8 36Z', TIMBER[1]], ['M20 18L70 13.6V15.6L20 20.4Z', TIMBER[2]]]);
  c.nail(24, 24, 4).nail(24, 168, 4);
  c.line('M69 20V30M69 29L46 64M69 29L92 64', 6).line('M69 20V30M69 29L46 64M69 29L92 64', 2, PALE[1]);
  c.part('M66 62Q56 52 53 41Q63 44 68 54Q72 40 83 37Q83 50 73 62Z', LEAF, [['M69 52Q74 42 83 38Q83 52 72 64Z', LEAF[1]]], 4);
  c.part('M69 59C95 57 106 70 105 87C104 108 88 122 76 128Q72 138 73 150Q65 143 64 128C50 122 34 108 34 87C33 70 44 57 69 59Z', TURNIP,
    [['M30 56H110V76Q88 66 69 68Q50 66 30 78Z', SKIN[0]], ['M84 56H110V80Q98 70 84 68Z', SKIN[1]], ['M97 74H110V130L66 156Q72 130 88 116Q99 104 97 74Z', TURNIP[1]]]);
  for (const d of LEAVES) c.part(d, [HOLE], [], 5);
  // The cut edge, on the side the light comes from.
  c.line('M62 88Q60 101 66.6 108.6', 2, TURNIP[2]).line('M44 88Q46 100 54.6 106.4', 2, TURNIP[2]);
  return c;
}

// ---------------------------------------------------------------- Cone lamp
const PANE = 'M47 58C58 70 62 86 59 102Q56 113 47 118Q38 113 35 102C32 86 36 70 47 58Z';
function cone() {
  const c = new Cell(W, H);
  c.part('M34 134H62L65 150L80 162L78 179H16L15 164L30 151Z', ICE, [['M50 130H70L68 150L84 160V182H56L60 160L50 152Z', ICE[1]], ['M20 165L33 153L42 152L30 166Z', ICE[2]], ['M26 176L37 164H42L31 178Z', ICE[2]]]);
  c.line('M16 165L57 164L79 162M57 164L51 151M57 164L56 177', 2.6);
  // A scale turns its tip up and out. The lower ones lie over the feet of the upper ones.
  const scale = (x, y, turn, k) => {
    const a = turn * Math.PI / 180, at = (u, v) => `${f(x + k * (u * Math.cos(a) - v * Math.sin(a)))} ${f(y + k * (u * Math.sin(a) + v * Math.cos(a)))}`;
    c.part(`M${at(-9, 12)}Q${at(-14, -4)} ${at(-7, -11)}L${at(0, -18)}L${at(7, -11)}Q${at(14, -4)} ${at(9, 12)}Z`, CONE,
      [[`M${at(2, -19)}L${at(16, -10)}L${at(16, 14)}L${at(1, 14)}Q${at(7, -2)} ${at(2, -19)}Z`, CONE[1]], [`M${at(-7, -7)}L${at(-1, -13)}L${at(-1, -9.6)}L${at(-6, -4)}Z`, CONE[2]]], 4);
  };
  scale(47, 25, 0, .95);
  for (const [y, half, n, k] of [[43, 11, 2, .95], [62, 19, 3, .98], [83, 22, 4, 1], [105, 21, 4, 1], [124, 15, 3, 1]])
    for (const i of [...Array(n).keys()].sort((a, b) => Math.abs(b - (n - 1) / 2) - Math.abs(a - (n - 1) / 2))) { const u = 2 * i / (n - 1) - 1; scale(47 + u * half, y + Math.abs(u) * -2, u * 66, k); }
  c.part(PANE, ICE, [['M49 50H74V126H44Q60 100 49 50Z', ICE[1]], ['M39 96L52 74L55 80L41 104Z', ICE[2]]], 6);
  // A small one stands beside it, on its own stalk.
  scale(93, 144, 0, .46);
  for (const [y, half, k] of [[152, 4, .48], [162, 5, .5]]) for (const u of [-1, 1, 0]) scale(93 + u * half, y + Math.abs(u) * -1, u * 60, k);
  c.part('M89 167H97L98 179H88Z', TIMBER, [], 4);
  return c;
}

// ---------------------------------------------------------------- Shade lamp
const SHADE = 'M40 24L72 23Q80 52 104 84L98 92L91 86L85 97L76 89L68 99L58 90L50 98L42 89L33 97L26 87L16 93L8 85Q32 52 40 24Z';
function shade() {
  const c = new Cell(W, H);
  c.part('M22 166Q22 157 56 157Q90 157 90 166L93 179H19Z', CLOTH, [['M62 152H98V182H50Q66 172 62 152Z', CLOTH[1]]]).line('M22 169Q56 175 91 168', 2.4);
  c.part('M50 60H62V146Q62 151 68 151Q75 153 74 160Q72 168 64 166Q58 163 56 162Q53 166 46 167Q38 166 38 159Q38 152 45 151Q50 150 50 146Z', BONE, [['M57 60H66V146Q66 150 78 152V170H57Z', BONE[1]]]);
  // Bandage round the bone, and its end in the draught.
  c.part('M58 128Q74 121 84 129Q93 136 104 128L102 141L106 148Q93 151 82 143Q72 137 59 141Z', CLOTH, [['M58 137Q74 131 84 139Q94 146 106 142V152H58Z', CLOTH[1]]], 4);
  for (const y of [104, 117, 130]) c.part(`M46 ${y + 5}L65 ${y - 3}L66 ${y + 6}L47 ${y + 14}Z`, CLOTH, [[`M57 ${y - 4}H70V${y + 14}H57Z`, CLOTH[1]]], 4);
  c.part('M50 28V18Q44 19 41 13Q41 5 49 5Q54 5 56 9Q59 4 65 5Q72 7 70 14Q68 19 62 18V28Z', BONE, [['M58 2H76V30H57Z', BONE[1]]]);
  c.part(SHADE, SACK, [['M66 18H112V104H76Q78 60 66 18Z', SACK[1]], ['M36 44L42 44L30 72L23 74Z', SACK[2]]]);
  c.part('M36 26L75 25L77 34L34 35Z', CLOTH, [['M60 20H82V40H60Z', CLOTH[1]]], 4);
  // One patch and a few threads: no more, or it is a net.
  c.part('M28 62L46 58L48 74L31 78Z', ['#6c7d86'], [], 4).line('M26 67L32 66M37 57L38 63M45 65L51 64M39 73L40 80', 2.4, PALE[2]).line('M66 66L72 65M82 74L87 73', 2.4, SACK[1]);
  return c;
}

// ---------------------------------------------------------------- Cave lamp
/** A crystal: its foot, how wide, how long, which way it leans. */
const gem = (x, y, w, long, lean) => {
  const a = lean * Math.PI / 180, at = (u, v) => `${f(x + u * Math.cos(a) - v * Math.sin(a))} ${f(y + u * Math.sin(a) + v * Math.cos(a))}`;
  return { d: `M${at(-w * .8, 4)}L${at(-w, -long + w * 1.5)}L${at(-w * .1, -long)}L${at(w, -long + w * 1.2)}L${at(w * .8, 4)}Z`, dark: `M${at(w * .15, 8)}L${at(w * .15, -long + w * 1.8)}L${at(-w * .1, -long)}L${at(w * 1.6, -long)}L${at(w * 1.6, 8)}Z`, lit: `M${at(-w * .6, -long * .3)}L${at(-w * .7, -long + w * 1.7)}L${at(-w * .3, -long + w * 1.4)}L${at(-w * .3, -long * .3)}Z` };
};
const BACK = [gem(37, 88, 9, 58, -14), gem(80, 88, 8, 50, 20)], FRONT = [gem(24, 90, 7, 31, -32), gem(89, 91, 6.5, 25, 38)];
const RIM = 'M7 88Q30 95 56 94Q84 95 105 87L104 99Q99 101 98 108L95 118L91 107Q86 105 83 109L79 126L74 110Q70 112 69 120Q66 134 68 146Q74 158 96 170L98 179H14L16 170Q38 158 44 146Q47 133 43 120Q41 111 37 111L33 131L28 109Q24 106 21 108L17 116L14 106Q12 100 8 99Z';
function cave() {
  const c = new Cell(W, H), show = g => c.part(g.d, CRYSTAL, [[g.dark, CRYSTAL[1]], [g.lit, CRYSTAL[2]]], 4);
  BACK.forEach(show);
  c.part('M49 92V74Q56 70 64 74V92Z', PALE, [['M58 68H68V96H58Z', PALE[1]]], 4).line('M56.6 73Q56 67 58.6 63', 3);
  FRONT.forEach(show);
  c.part(RIM, DRIP, [['M62 92L108 82V182H60Q64 150 60 130Q58 110 62 92Z', DRIP[1]], ['M12 91Q32 97 52 97V100Q30 101 12 95Z', DRIP[2]]]);
  c.line('M31 160Q55 153 80 160M22 169Q56 161 91 169', 2.4).line('M50 128L61 126M51 139L62 137', 2.4, DRIP[1]);
  return c;
}

// ---------------------------------------------------------------- Their light
const FLAME = [['M0 0C-13 -1 -15 -14 -8 -23C-3 -29 -1 -34 2 -42C7 -32 16 -23 14 -12C13 -4 8 0 0 0Z', '#fbeec4'], ['M1 -2C-6 -3 -7 -11 -3 -16C0 -20 1 -23 2 -27C6 -21 10 -16 9 -10C8 -5 5 -2 1 -2Z', '#fffbea']];
const flame = (x, y, k) => G(FLAME.map(([d, c]) => P(d, c)).join(''), `translate(${x} ${y}) scale(${k})`);
/** Glow round x, y; what shines; and over it nothing that hangs in front (hides). It is drawn over the lamp and never dimmed. */
function shine(x, y, r, svg, hides = '') {
  const S = 3, pic = s => drawn(s, W * S, H * S, { scale: S });
  const page = pic(`<defs><radialGradient id="g" gradientUnits="userSpaceOnUse" cx="${x}" cy="${y}" r="${r}"><stop offset="0" stop-color="#f7e3ae" stop-opacity=".42"/><stop offset=".55" stop-color="#f7e3ae" stop-opacity=".16"/><stop offset="1" stop-color="#f7e3ae" stop-opacity="0"/></radialGradient></defs>` + E(x, y, r, r, 'url(#g)'));
  const top = pic(svg), over = hides && pic(hides);
  for (let i = 0; i < page.p.length; i += 4) {
    const s = over ? 1 - over.p[i + 3] : 1, a = top.p[i + 3] * s; if (!a) continue;
    for (let k = 0; k < 3; k++) page.p[i + k] = page.p[i + k] * (1 - a) + top.p[i + k] * s;
    page.p[i + 3] = a + page.p[i + 3] * (1 - a);
  }
  return page.smaller(0, 0, W, H, 1 / S);
}
const warm = '#eed9a0', soft = (d, c, o) => P(d, c, `fill-opacity="${o}"`);
const turnipLight = () => shine(69, 95, 40, LEAVES.map(d => P(d, warm)).join('') + flame(69, 110, .8));
const coneLight = () => shine(47, 90, 46, P(PANE, warm) + flame(46, 113, 1.05));
// Cloth lets some through: brightest low down, where the flame is.
const shadeLight = () => shine(56, 84, 54, soft(SHADE, '#e6cf96', .62) + soft('M46 44H67Q74 66 88 84L85 92L76 86L68 95L58 87L50 95L42 86L33 93L27 84Q41 66 46 44Z', '#f3e0ae', .75) + soft('M56 54C68 64 74 74 72 86L68 92L58 86L50 92L42 84C42 72 46 62 56 54Z', '#fff3cc', .85));
const caveLight = () => shine(57, 62, 50, BACK.map(g => soft(g.d, '#f0dfae', .8)).join('') + FRONT.map(g => soft(g.d, '#ecd9a4', .55)).join('') + flame(57, 72, 1.1), P(RIM, INK) + L(RIM, INK, 5));

/** name, the plain piece whose cell and foot it takes, the drawing. */
export const pieces = [
  ['turnip-lamp', turnip, turnipLight], ['cone-lamp', cone, coneLight], ['shade-lamp', shade, shadeLight], ['cave-lamp', cave, caveLight],
].flatMap(([name, lamp, light]) => [{ name, plain: 'lamp', ownLight: false, draw: () => lamp().picture() }, { name: name + '-light', plain: 'lamp-light', ownLight: true, draw: light }]);
