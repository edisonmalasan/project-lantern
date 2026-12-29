// Nobody Home's furniture, drawn in the plain pieces' own cells: 160 px a Block, 0,0 is the cell's top left corner, the floor is its lower edge.
// What makes them one set: bowed dark timber, a thatch fringe, forged nails, feet with root toes and an EMPTY sign.
import { E, G, L, P, drawn, out } from './drawn.mjs';
import { Picture } from './painted.mjs';

export const INK = '#0b111b';
// Each material: its colour, its shadow, its light.
export const TIMBER = ['#7c6853', '#524335', '#a2917b'], THATCH = ['#8b7f61', '#5d533f', '#aea488'], IRON = ['#465059', '#2d353d', '#8b989f'];
export const PALE = ['#bdb59f', '#8b8475', '#d2cbb7'], QUILT = ['#53695f', '#3a4d49', '#758a7b'], GLASS = ['#4b626b', '#324650', '#93a8ab'], BRASS = ['#a4966c', '#6f6344', '#cfc59c'];
const f = v => Math.round(v * 10) / 10;

// The same hand-cut letters on every plaque. At 77 px per Block the
// board spans 35 pixels and the capitals run six pixels from cap to base.
const empty = [
  'M-19-6H-25V6H-19M-25 0H-20',
  'M-15 6V-6L-11-1L-7-6V6',
  'M-2 6V-6H3Q7-6 5-1Q4 1-2 1',
  'M9-6H16M12-6V6',
  'M19-6L23 0L27-6M23 0V6'
].join('');
const plaque = P('M-36-9L-33-12H32L36-8V9L32 12L-35 11Z', IRON[1], out(3)) +
  L(empty, '#e2dac1', 2.7) + E(-31, 0, 1.8, 1.8, BRASS[0]) + E(32, 0, 1.8, 1.8, BRASS[0]);

/** One cell. Parts go on back to front, each with its own ink. Shadow and light never leave their part. */
export class Cell {
  constructor(w, h) { Object.assign(this, { w, h, back: [], front: [] }); }
  part(d, [mid], marks = [], ink = 5, edge = d) { this.back.push(edge); this.front.push({ d, mid, marks, ink, edge }); return this; }
  /** Ink or paint in thin strokes on top of what is there. */
  line(d, w = 3, c = INK) { this.front.push({ svg: L(d, c, w) }); return this; }
  mark(d, c = INK) { this.front.push({ svg: P(d, c) }); return this; }
  nail(x, y, r = 5) { const q = r * .8; return this.mark(`M${x - r - 2} ${y - q}L${x - q} ${y - r - 2}L${x + r + 1} ${y - r}L${x + r + 2} ${y + q}L${x + q} ${y + r + 2}L${x - r} ${y + r + 1}Z`).mark(`M${x - r + 1} ${y - q + 1}L${x + q} ${y - r + 1}L${x + q} ${y + q}L${x - q} ${y + r - 1}Z`, IRON[0]).line(`M${x - r + 2} ${y - r / 3}L${x} ${y - r + 2}`, 2, IRON[2]); }
  /** Centre of the board. A hanging one has a nail this far above it. */
  sign(x, y, turn = 0, drop = 0) {
    if (drop) {
      const string = `M${x - 25} ${y - 5}L${x} ${y - drop}L${x + 25} ${y - 5}`;
      this.line(string, 5).line(string, 1.8, PALE[1]).nail(x, y - drop, 4);
    }
    this.front.push({ svg: G(plaque, `translate(${x} ${y}) rotate(${turn})`) });
    return this;
  }
  /** A foot of roots: it broadens to the floor and holds on with its toes. to: which way they point. */
  foot(x, a, w, h, to = 0, y = this.h) {
    a -= 1.5;
    // No line where it grows out of the leg.
    const l = x - w + to, r = x + w + to, edge = `M${x - a} ${y - h}C${x - a} ${y - h * .5} ${l} ${y - h * .72} ${l - 1} ${y - 5}Q${l} ${y + 3} ${l + 5} ${y + 3}H${r - 5}Q${r} ${y + 3} ${r + 1} ${y - 5}C${r} ${y - h * .72} ${x + a} ${y - h * .5} ${x + a} ${y - h}`;
    this.part(edge + 'Z', TIMBER, [[`M${x + a * .2} ${y - h - 2}C${x + a * .2} ${y - h * .3} ${x + to} ${y - h * .4} ${x + to + w * .3} ${y + 4}H${r + 6}V${y - h - 2}Z`, TIMBER[1]]], 5, edge);
    for (const k of [-.36, .34]) this.mark(`M${f(x + to + k * w - 2.6)} ${y}Q${f(x + to + k * w)} ${f(y - h * .3)} ${f(x + to * .6 + k * w * .6)} ${f(y - h * .52)}Q${f(x + to + k * w + 2)} ${f(y - h * .28)} ${f(x + to + k * w + 2.6)} ${y}Z`);
    return this;
  }
  /** Straw from a curve down to uneven locks. top, low: height at x. locks: how far each hangs. */
  thatch(x0, x1, top, low, locks, marks = []) {
    const n = locks.length, step = (x1 - x0) / n, up = Array.from({ length: 13 }, (_, i) => x0 + (x1 - x0) * i / 12), hem = [];
    for (let i = n - 1; i >= 0; i--) {
      const r = x0 + step * (i + 1), l = x0 + step * i, lean = (i - n / 2) * .7, y = low((l + r) / 2) + locks[i];
      hem.push(`Q${f(r + lean * .3)} ${f(y - locks[i] * .3)} ${f((l + r) / 2 + lean)} ${f(y)}Q${f(l + lean * .3)} ${f(y - locks[i] * .5)} ${f(l)} ${f(low(l))}`);
    }
    const d = `M${up.map(x => `${f(x)} ${f(top(x))}`).join('L')}L${f(x1)} ${f(low(x1))}${hem.join('')}Z`;
    const shade = `M${x0 - 9} ${f(low(x0) - 3)}${up.map(x => `L${f(x)} ${f(low(x) - 3 + 3 * Math.sin(x / 6))}`).join('')}L${x1 + 9} ${f(low(x1) + 60)}H${x0 - 9}Z`;
    const lit = x => top(x) + 6, a = x0 + (x1 - x0) * .16, b = x0 + (x1 - x0) * .3, e = x0 + (x1 - x0) * .52;
    this.straw = d;
    this.part(d, THATCH, [[shade, THATCH[1]], [`M${f(a)} ${f(lit(a) + 3)}Q${f(b)} ${f(lit(b) - 2)} ${f(e)} ${f(lit(e))}Q${f(b)} ${f(lit(b) + 5)} ${f(a)} ${f(lit(a) + 3)}Z`, THATCH[2]], ...marks]);
    // A few long gaps between the locks. Each ends in the quiet upper half.
    for (let i = 1; i < n; i += 2) { const x = x0 + step * i, y = low(x); this.mark(`M${f(x - 2)} ${f(y + 1)}Q${f(x - 1)} ${f(y - 8)} ${f(x + (x0 + x1 - 2 * x) * .04)} ${f(y - 8 - (i * 7 % 10))}Q${f(x + 2)} ${f(y - 6)} ${f(x + 2)} ${f(y + 1)}Z`); }
    return this;
  }
  picture() {
    const S = 3, W = this.w * S, H = this.h * S, pic = svg => drawn(svg, W, H, { scale: S });
    const over = (page, q, mask) => { for (let i = 0; i < page.p.length; i += 4) { const m = mask ? mask.p[i + 3] : 1, a = q.p[i + 3] * m; if (a < .002) continue; for (let k = 0; k < 3; k++) page.p[i + k] = q.p[i + k] * m + page.p[i + k] * (1 - a); page.p[i + 3] = a + page.p[i + 3] * (1 - a); } };
    // The outer ink is heavier below and to the right.
    const page = pic(this.back.map(d => L(d, INK, 7)).join('') + G(this.back.map(d => L(d, INK, 6)).join(''), 'translate(1 1.6)'));
    for (const { d, mid, marks, ink, edge, svg } of this.front) {
      if (svg) { over(page, pic(svg)); continue; }
      const base = pic(P(d, mid)); over(page, pic(L(edge, INK, ink))); over(page, base);
      if (marks.length) over(page, pic(marks.map(([m, c]) => P(m, c)).join('')), base);
    }
    return page.smaller(0, 0, this.w, this.h, 1 / S);
  }
}
/** A stroke that runs out at both ends. */
const cut = (x, y, u, v, bow = 0, w = 2) => { const d = Math.hypot(u - x, v - y), nx = -(v - y) / d, ny = (u - x) / d, mx = (x + u) / 2 + nx * bow, my = (y + v) / 2 + ny * bow; return `M${x} ${y}Q${f(mx + nx * w)} ${f(my + ny * w)} ${u} ${v}Q${f(mx - nx * w)} ${f(my - ny * w)} ${x} ${y}Z`; };
const strap = (c, d, light) => c.part(d, IRON, [[light, IRON[2]]], 4);

function doorShut() {
  const c = new Cell(96, 320);
  c.part('M27 12C20 70 33 120 29 170C26 220 19 262 25 310H72C78 262 66 226 70 172C74 120 64 70 70 12Z', TIMBER, [['M52 8C47 80 58 120 52 176C48 220 56 262 52 314H90V8Z', TIMBER[1]], [cut(36, 96, 38, 152, 2, 2), TIMBER[1]], [cut(34, 196, 33, 236, -2, 2), TIMBER[1]]]);
  for (const [y, k] of [[88, 2], [232, -2]]) { strap(c, `M22 ${y}L76 ${y + k}L75 ${y + 22 + k}L23 ${y + 21}Z`, `M20 ${y - 2}L48 ${y - 1}L46 ${y + 4}L20 ${y + 4}Z`); c.nail(36, y + 11, 5).nail(61, y + 11 + k, 5); }
  for (const s of [-1, 1]) c.part(`M${48 + s * 24} 156L${48 + s * 34} 154L${48 + s * 34} 166L${48 + s * 24} 166Z`, [BRASS[1]], [], 4).part(`M${48 + s * 36 - 6} 160A6.5 7 0 1 1 ${48 + s * 36 + 6} 160A6.5 7 0 1 1 ${48 + s * 36 - 6} 160Z`, [s < 0 ? BRASS[0] : BRASS[1]], [], 4);
  c.foot(48, 23, 37, 40, 0, 320);
  c.thatch(6, 90, () => -3, () => 17, [17, 30, 22, 34, 15, 25]);
  c.sign(48, 132, -3, 30);
  return c;
}
function doorOpen() {
  const c = new Cell(176, 320), slab = 'M40 26C70 24 98 17 128 10C122 70 134 130 128 190C124 240 134 280 129 314C100 311 70 303 40 298C45 230 35 180 41 130C44 90 37 60 40 24Z';
  c.part('M28 14L43 13C38 90 47 160 42 220C40 260 44 290 42 319H27C30 230 23 120 28 14Z', [TIMBER[1]]);
  c.part(slab, TIMBER, [['M106 0C101 80 112 140 106 200C102 250 112 290 108 330H150V0Z', TIMBER[1]], ['M30 288C70 292 100 302 140 304V330H30Z', TIMBER[1]]]);
  c.mark(cut(63, 40, 62, 300, 5, 2.2)).mark(cut(86, 40, 85, 306, -5, 2.2)).mark(cut(108, 30, 107, 310, 6, 2.2));
  strap(c, 'M36 78L92 70L106 76L93 86L37 93Z', 'M30 74L80 68L82 73L30 82Z'); strap(c, 'M36 240L94 246L108 254L94 262L37 256Z', 'M30 240L80 243L80 249L30 246Z');
  for (const [x, y] of [[48, 85], [73, 81], [48, 248], [75, 251]]) c.nail(x, y, 4.5);
  // Its window is an eye, and the straw hangs over it like a lid.
  c.part('M60 132C60 106 104 100 106 128C107 158 62 164 60 132Z', IRON, [], 5).part('M67 131C68 114 98 109 99 128C99 149 69 153 67 131Z', GLASS, [['M60 100H110V124C94 118 76 121 60 130Z', INK], [cut(75, 143, 91, 139, 2, 2), GLASS[2]]], 3);
  c.sign(83, 182, -4);
  c.part('M117 196A8 9 0 1 1 117 214A8 9 0 1 1 117 196Z', BRASS, [], 4).mark('M117 201A4 4.5 0 1 1 117 210A4 4.5 0 1 1 117 201Z', TIMBER[1]).nail(117, 194, 4);
  c.thatch(26, 134, x => 17 - (x - 26) * .1, x => 33 - (x - 26) * .1, [16, 29, 19, 33, 21, 30, 15]);
  return c;
}
function table() {
  const c = new Cell(320, 144);
  // Its far legs, its near fore leg, and the haunch it could get up on.
  c.part('M74 44L92 44C88 80 98 100 92 144H76C80 106 70 84 74 44Z', [TIMBER[1]]).part('M222 44L240 44C244 76 232 104 238 144H222C218 104 228 84 222 44Z', [TIMBER[1]]);
  c.part('M296 40C318 58 314 88 299 96C290 100 284 92 290 86C302 82 304 66 286 52Z', TIMBER, [['M300 40C330 60 320 100 290 104L296 92C308 84 308 62 292 48Z', TIMBER[1]]]);
  c.part('M28 42H62C60 66 48 82 52 134H36C38 92 24 72 28 42Z', TIMBER, [['M48 40C48 70 40 90 47 126H70V40Z', TIMBER[1]]]).foot(43, 11, 20, 26, -5);
  c.part('M246 42H292C296 66 286 80 270 88C266 100 276 108 271 136H254C254 104 240 96 244 78Z', TIMBER, [['M274 40C276 66 262 78 256 90C260 104 266 110 264 128H300V40Z', TIMBER[1]]]).foot(262, 11, 20, 26, -5);
  c.part('M22 32H300C300 46 294 54 284 54C252 50 236 62 204 58C180 52 140 52 116 59C86 63 66 50 38 55C28 55 22 48 22 32Z', [TIMBER[1]]);
  c.part('M9 12Q8 9 12 9L306 9Q313 9 313 15L310 29Q308 35 300 35L18 36Q9 36 8 30Z', TIMBER, [['M0 0H320V14.5L200 15.5L90 14L0 16Z', TIMBER[2]], ['M0 40V31C80 27 200 32 320 27V40Z', TIMBER[1]], [cut(66, 23, 128, 22, -1.5, 1.6), TIMBER[1]], [cut(214, 22, 250, 23, 1.5, 1.6), TIMBER[1]]]);
  c.nail(38, 22, 5).nail(283, 22, 5).sign(160, 80, 5, 33);
  return c;
}
function chair() {
  const c = new Cell(128, 192), dark = [TIMBER[1]];
  c.part('M36 128H48C46 150 52 160 50 176H38C40 160 34 148 36 128Z', dark).part('M80 128H92C96 146 88 160 90 176H78C76 160 82 148 80 128Z', dark);
  // Two posts end in ears: one is up, one has dropped.
  c.part('M23 122C28 92 18 64 21 46C18 29 22 15 31 6C41 17 41 32 36 46C32 66 39 96 35 122Z', TIMBER, [['M29 0C41 24 30 40 29 58C27 84 34 100 30 126H54V0Z', TIMBER[1]]]);
  c.part('M95 122C91 92 99 68 95 46C94 33 100 26 107 27C118 29 122 42 116 58C110 59 109 50 108 45C112 72 103 94 108 122Z', TIMBER, [['M103 26C126 24 128 52 116 62L108 45C112 72 103 94 108 126H101C98 94 106 68 102 48Z', TIMBER[1]]]);
  c.part('M29 48C42 36 53 29 65 28C79 29 91 38 102 50L99 63C78 52 53 52 31 62Z', TIMBER, [['M28 66C52 50 80 51 104 66V54C80 41 52 41 28 55Z', TIMBER[1]]]);
  c.sign(65, 79, -4, 34);
  c.part('M34 156L96 153V161L34 165Z', dark, [], 4);
  c.part('M22 130H38C38 150 32 158 33 181H22C22 158 16 148 22 130Z', TIMBER, [['M32 128C32 150 24 158 29 180H46V128Z', TIMBER[1]]]).foot(27, 8, 14, 21, -3);
  c.part('M91 130H107C112 148 105 158 106 181H95C95 158 88 148 91 130Z', TIMBER, [['M100 128C104 150 96 158 100 180H120V128Z', TIMBER[1]]]).foot(100, 8, 14, 21, -1);
  c.part('M15 119Q14 115 19 114L108 113Q115 114 114 120L111 131L18 132Z', TIMBER, [['M8 126C50 122 80 128 120 122V138H8Z', TIMBER[1]], ['M8 108H120V117L8 118.5Z', TIMBER[2]]]);
  c.nail(28, 124, 3.5).nail(101, 123, 3.5);
  return c;
}
function bed() {
  const c = new Cell(336, 176);
  // The head is the front of the cottage, thatch and one pricked chimney; the foot ends in the curl of its tail.
  c.part('M22 40C25 90 20 120 25 162H60C62 120 76 90 72 40Z', TIMBER, [['M56 30C60 90 50 120 54 172H90V30Z', TIMBER[1]]]);
  c.part('M36 74C37 60 57 60 58 74V92H36Z', GLASS, [['M50 50H70V100H48Z', GLASS[1]]], 5).line('M47 64V92M36 79H58', 3.4);
  c.part('M302 172C308 140 298 116 303 98C305 80 326 78 327 95C327 107 313 109 313 100C314 122 322 140 318 172Z', TIMBER, [['M312 98C312 124 312 140 310 176H336V110Z', TIMBER[1]]]);
  c.part('M22 134H312V152C240 148 100 158 22 152Z', TIMBER, [['M10 146C100 150 240 140 330 146V166H10Z', TIMBER[1]]]);
  c.foot(43, 17, 27, 27, 0).foot(309, 9, 17, 26, -3);
  c.part('M66 110H304V138H66Z', [PALE[1]]);
  c.part('M70 102C66 84 82 76 104 79C126 76 140 82 137 100C136 112 118 113 102 111C84 114 72 112 70 102Z', PALE, [['M60 98C84 106 120 108 144 92V124H60Z', PALE[1]]]);
  // Something breathes under the quilt, or it is the quilt.
  c.part('M124 100C142 88 168 76 206 77C246 79 258 98 280 97C296 96 304 100 306 112C308 126 306 134 308 143C298 151 290 141 280 145C270 152 258 142 246 145C234 151 222 143 210 146C198 152 184 143 172 146C160 152 146 143 134 147C124 149 118 142 120 134C124 122 118 110 124 100Z', QUILT,
    [['M112 128C150 116 190 124 228 116C262 110 284 116 316 110V160H112Z', QUILT[1]]]);
  c.part('M124 100C132 94 142 89 152 86C144 100 150 122 148 146C142 147 138 145 134 147C124 149 118 142 120 134C124 122 118 110 124 100Z', PALE, [['M140 84C134 108 140 124 136 152H160V84Z', PALE[1]]], 4);
  // The wallpaper's flowers, shut for the night.
  for (const [x, y, k] of [[186, 100, 1], [232, 107, .9], [276, 118, .8], [207, 128, .8]]) c.mark(`M${x} ${y + 9 * k}C${x - 9 * k} ${y + 2 * k} ${x - 6 * k} ${y - 8 * k} ${x} ${y - 11 * k}C${x + 6 * k} ${y - 8 * k} ${x + 9 * k} ${y + 2 * k} ${x} ${y + 9 * k}Z`, QUILT[2]).line(`M${x} ${y + 8 * k}Q${x + 1} ${y + 13 * k} ${x + 5 * k} ${y + 16 * k}`, 2.4, QUILT[2]);
  c.sign(107, 156, 2);
  c.part('M57 34L55 16L72 13L73 38Z', [IRON[0]], [['M64 8L66 40H80V8Z', IRON[1]]]);
  c.thatch(9, 85, x => 52 - 30 * Math.sin(Math.PI * (x - 4) / 86) , x => 58 - 13 * Math.sin(Math.PI * (x - 9) / 76), [13, 20, 12, 21, 14, 17]);
  return c;
}
const chestBody = c => {
  c.foot(31, 13, 21, 24, -2).foot(145, 13, 21, 24, 2);
  c.part('M17 106H159C163 126 154 144 157 164H19C22 144 13 126 17 106Z', TIMBER, [['M112 100C118 126 108 144 112 170H176V100Z', TIMBER[1]], ['M0 154C60 148 120 158 176 150V176H0Z', TIMBER[1]]]);
  c.mark(cut(20, 135, 154, 134, 2, 2.2));
  for (const x of [38, 125]) { strap(c, `M${x} 107H${x + 13}L${x + 12} 164H${x + 1}Z`, `M${x - 2} 104H${x + 4}V140H${x - 2}Z`); c.nail(x + 6.5, 122, 4).nail(x + 6.5, 150, 4); }
};
const chestLock = c => c.sign(88, 145, -2).part('M71 97L105 96L104 113C101 121 95 123 88 125C81 123 75 121 72 113Z', BRASS, [['M92 90H110V130H86C94 118 96 108 92 90Z', BRASS[1]]]).mark('M88 101A5 5 0 0 1 90.5 110L92 118H84L85.5 110A5 5 0 0 1 88 101Z');
function chestShut() {
  const c = new Cell(176, 176); chestBody(c);
  c.thatch(9, 167, x => 100 - 44 * Math.sin(Math.PI * (x - 1) / 174) ** .7, x => 98 - 5 * Math.sin(Math.PI * (x - 9) / 158), [11, 18, 12, 19, 8, 6, 8, 18, 11, 20, 12]);
  chestLock(c); return c;
}
function chestOpen(full) {
  const c = new Cell(176, 176), dome = x => 72 - 50 * Math.sin(Math.PI * (x - 3) / 170) ** .7;
  c.thatch(9, 167, dome, () => 88, [26, 19, 5, 8, 5, 7, 6, 17, 28]);
  c.part('M23 106C16 84 24 52 50 42C74 36 104 36 126 42C152 52 160 84 153 106Z', [TIMBER[1]], [['M10 78C60 70 120 74 170 84V112H10Z', '#33291f']], 5);
  c.mark(cut(62, 42, 58, 88, 2, 2)).mark(cut(114, 42, 118, 88, -2, 2));
  c.part('M24 92C60 87 116 87 152 92V110H24Z', [INK], [], 3);
  if (full) {
    c.part('M34 108C32 86 44 80 58 82C70 82 76 92 74 108Z', PALE, [['M56 78C64 90 60 100 58 112H80V78Z', PALE[1]]], 4);
    // The pale end of the roll stands well above the rim, even in Dim.
    const roll = P('M-12-32H11L15 24H-15Z', '#698575', out(4)) +
      E(0, -31, 12, 8, '#d3cdb5', out(4)) + E(0, -31, 5, 3, '#375651');
    c.front.push({ svg: G(roll, 'translate(94 85) rotate(24)') });
    c.part('M112 108V88H138V108Z', GLASS, [['M126 84V110H142V84Z', GLASS[1]]], 4).line('M138 92Q147 92 145 104', 8).line('M138 92Q147 92 145 104', 3.4, GLASS[0]);
  }
  chestBody(c); chestLock(c); return c;
}
// Four panes of one crooked window. The bars between them stay dark when it is lit.
const PANES = ['M31 90L52 88L52 113L30 114Z', 'M58 88L80 89L81 112L58 113Z', 'M30 120L52 119L53 144L32 145Z', 'M58 119L81 118L79 145L59 144Z'];
function lamp() {
  const c = new Cell(112, 176);
  c.part('M66 44L63 21L80 17L83 48Z', IRON, [['M73 10L76 50H92V10Z', IRON[1]]]).part('M59 22L58 14L83 9L85 17Z', IRON, [['M72 4V24H90V4Z', IRON[1]]], 4);
  c.foot(28, 9, 16, 23, -3).foot(82, 9, 16, 23, 3);
  c.part('M24 78H87C90 104 84 128 87 152H24C27 128 21 104 24 78Z', TIMBER, [['M62 70H100V160H55C60 130 66 100 62 70Z', TIMBER[1]]]);
  for (const [i, d] of PANES.entries()) c.part(d, i % 2 ? [GLASS[1]] : GLASS, i ? [] : [[cut(37, 107, 46, 94, 0, 2.4), GLASS[2]]], 4);
  // An unlit candle, so that it is a lamp by day too.
  c.line('M55 86L56 147M29 117L83 115.5', 7);
  c.part('M47 146V124C51 120 60 121 64 125V146Z', PALE, [['M57 116H68V150H57Z', PALE[1]]], 4).line('M55 122Q54 115 57 111', 3);
  c.part('M18 148L93 147L95 160L17 161Z', TIMBER, [['M10 155L100 153V170H10Z', TIMBER[1]]]).nail(27, 154, 3.5).nail(84, 154, 3.5);
  c.thatch(9, 101, x => 76 - 40 * Math.sin(Math.PI * (x - 2) / 106) ** .85, x => 79 - 8 * Math.sin(Math.PI * (x - 9) / 92), [15, 21, 12, 15, 11, 20, 14]);
  c.sign(56, 159);
  return c;
}
function lampLight() {
  const w = 112, h = 176, S = 3, page = drawn(`<defs><radialGradient id="g" gradientUnits="userSpaceOnUse" cx="56" cy="117" r="53"><stop offset="0" stop-color="#f7e3ae" stop-opacity=".42"/><stop offset=".55" stop-color="#f7e3ae" stop-opacity=".16"/><stop offset="1" stop-color="#f7e3ae" stop-opacity="0"/></radialGradient></defs>` + E(56, 117, 53, 53, 'url(#g)'), w * S, h * S, { scale: S });
  const glass = drawn(PANES.map(d => P(d, '#eed9a0')).join(''), w * S, h * S, { scale: S });
  const flame = drawn(P('M47 146V123H64V146Z', '#f3e0b0') + P('M55 126C41 124 40 110 47 102C52 96 53 91 56 83C61 93 71 102 70 113C69 121 63 126 55 126Z', '#fbeec4') + P('M56 124C49 123 48 115 52 110C55 106 56 103 57 99C61 105 65 110 64 116C63 121 60 124 56 124Z', '#fffbea'), w * S, h * S, { scale: S });
  // The straw that hangs over the glass stays dark.
  const { straw } = lamp(), hides = drawn(P(straw, INK) + L(straw, INK, 5), w * S, h * S, { scale: S });
  for (let i = 0; i < page.p.length; i += 4) { const s = 1 - hides.p[i + 3], a = flame.p[i + 3] * s, m = Math.max(glass.p[i + 3] * s, a); if (!m) continue; for (let k = 0; k < 3; k++) page.p[i + k] = page.p[i + k] * (1 - m) + (glass.p[i + k] * s * (1 - a) + flame.p[i + k] * s); page.p[i + 3] = m + page.p[i + 3] * (1 - m); }
  return page.smaller(0, 0, w, h, 1 / S);
}

/** name, the plain piece whose cell and foot it takes, the drawing. */
export const pieces = [
  ['house-door-shut', 'door-shut', doorShut], ['house-door-open', 'door-open', doorOpen], ['house-table', 'table', table], ['house-chair', 'chair', chair], ['house-bed', 'bed', bed],
  ['house-chest-1', 'chest-1', chestShut], ['house-chest-2', 'chest-2', () => chestOpen(true)], ['house-chest-3', 'chest-3', () => chestOpen(false)], ['house-lamp', 'lamp', lamp], ['house-lamp-light', 'lamp-light', lampLight, true]
].map(([name, plain, draw, ownLight = false]) => ({ name, plain, ownLight, draw: () => { const q = draw(); return q instanceof Picture ? q : q.picture(); } }));
