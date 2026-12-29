// Things that stand in the World and had no picture: the boat, the apple tree, the empty plot, the signposts and Old Hush's memory lamp.
// 160 units a Block; 0,0 is the cell's top left corner and the floor is its lower edge. The hand and ink are the House's things' (house-parts.mjs).
import { Cell, INK, IRON, PALE, TIMBER, BRASS } from './house-parts.mjs';
import { E, G, L, P, drawn } from './drawn.mjs';
import { flatten } from './raster.mjs';
import { Picture } from './painted.mjs';

const f = v => Math.round(v * 10) / 10;
// Each material: its colour, its shadow, its light.
const HULL = ['#637a78', '#40544f', '#8fa29a'], KEEL = ['#8a7a62', '#5b4d3d', '#b3a384'], RIM = ['#b9b094', '#80785f', '#d3cbb0'], INSIDE = ['#3a3a35', '#282b2a'];
const BARK = ['#6e6252', '#463e36', '#92856f'], LIME = ['#c3bfae', '#8a887c', '#dad6c6'], WEED = ['#6f8a5e', '#485f45', '#8fa77a'];
const LEAF = ['#2f4a3c', '#4d7845', '#7d9c58', '#a9b872'], APPLE = ['#b9a55c', '#86763f', '#dccd8c'], BLOSSOM = '#d9d3c3';
const STONE = ['#8c8d86', '#5c605f', '#b2b2a6'], BRICK = ['#85705f', '#5a4a41', '#a28d78'], SOOT = '#1d2226', PAPER = ['#d6cfb9', '#a29b87', '#e6e0cd'];
const SNOW = ['#c9d8de', '#93adba', '#e4edef'], ICE = ['#8fb3c4', '#64899c', '#d3e4ea'], SAND = ['#bfa574', '#8a7450', '#d9c497'], WORN = ['#a3967e', '#736850', '#c4b89d'];
const BRONZE = ['#83714a', '#50462f', '#b9a56f'], GREEN = '#6f9088', WOOL = ['#7b8f95', '#566a72', '#a4b4b6'];
let seed = 1; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647, r = (a, b) => a + rnd() * (b - a);

/** A cell that draws each part only where it is: these are up to 30 times as large as a lamp. */
export class Thing extends Cell {
  /** Many small shapes as one: all their ink lies behind all their paint. */
  many(list, ink = 5) { this.front.push({ list, ink }); return this; }
  /** A line of ink and paint in it: ropes, stalks, cracks with an edge. */
  cord(d, w, c) { return this.line(d, w + 4.5).line(d, w, c); }
  picture() {
    const S = this.w * this.h > 200000 ? 2 : 3, pad = this.pad ?? 0, W = this.w * S, H = this.h * S, page = new Picture(W, H);
    const box = (d, more) => { const p = flatten(d).flat(), xs = p.map(v => v[0] + pad), ys = p.map(v => v[1] + pad); const x = Math.max(0, Math.floor(Math.min(...xs) - more) * S), y = Math.max(0, Math.floor(Math.min(...ys) - more) * S); return [x, y, Math.min(W, Math.ceil(Math.max(...xs) + more) * S) - x, Math.min(H, Math.ceil(Math.max(...ys) + more) * S) - y]; };
    const over = ([x, y, w, h], ...layers) => {
      if (w <= 0 || h <= 0) return;
      const pics = layers.map(({ svg, only }) => ({ q: drawn(svg, w, h, { x: pad * S - x, y: pad * S - y, scale: S }), only: only && drawn(only, w, h, { x: pad * S - x, y: pad * S - y, scale: S }) }));
      for (const { q, only } of pics) for (let v = 0; v < h; v++) for (let u = 0; u < w; u++) {
        const i = (v * w + u) * 4, o = ((y + v) * W + x + u) * 4, m = only ? only.p[i + 3] : 1, a = q.p[i + 3] * m; if (a < .002) continue;
        for (let k = 0; k < 3; k++) page.p[o + k] = q.p[i + k] * m + page.p[o + k] * (1 - a);
        page.p[o + 3] = a + page.p[o + 3] * (1 - a);
      }
    };
    for (const d of this.back) over(box(d, 8), { svg: L(d, INK, 7) + G(L(d, INK, 6), 'translate(1 1.6)') });
    for (const p of this.front) {
      if (p.list) { const all = p.list.map(v => v[0]).join(''); over(box(all, 8), { svg: p.list.map(([d,,ink = INK]) => L(d, ink, p.ink)).join('') }, { svg: p.list.map(([d, c]) => P(d, c)).join('') }); continue; }
      if (p.svg) { const d = [...p.svg.matchAll(/ d="([^"]+)"/g)].map(m => m[1]).join(''); over(d && !p.svg.includes('transform') ? box(d, 12) : [0, 0, W, H], { svg: p.svg }); continue; }
      const base = P(p.d, p.mid);
      over(box(p.edge, 8), { svg: L(p.edge, INK, p.ink) }, { svg: base }, ...p.marks.length ? [{ svg: p.marks.map(([m, c]) => P(m, c)).join(''), only: base }] : []);
    }
    return page.smaller(0, 0, this.w, this.h, 1 / S);
  }
}

// ---------------------------------------------------------------- The boat
// Upside down, as it came out of him: the keel is the Platform, level over all its 5 Blocks and 3 above the ground. It landed on its
// own four oars, still in their rowlocks, and stands on them as on legs. Between them is room for two.
function boat() {
  const c = new Thing(832, 488);
  const oar = (x, u, m) => {
    const at = (k, side) => { const y = 176 + k * 312, q = x + (u - x) * k; return `${f(q + side)} ${f(y)}`; };
    c.part(`M${at(0, -8)}L${at(.62, -6)}C${at(.7, -8)} ${at(.72, -21)} ${at(.8, -21)}L${at(1.01, -17)}L${at(1.01, 17)}L${at(.8, 21)}C${at(.72, 21)} ${at(.7, 8)} ${at(.62, 6)}L${at(0, 8)}Z`, m,
      [[`M${at(0, 1)}L${at(.66, 1)}L${at(.76, 6)}L${at(1.02, 5)}L${at(1.02, 40)}L${at(0, 40)}Z`, m[1]], [`M${at(.8, -15)}L${at(.8, -10)}L${at(.95, -8)}L${at(.95, -12)}Z`, m[2]]], 4.6);
  };
  // The far side, seen from below: dark, with ribs, two seats and the far pair of oars.
  oar(226, 172, [KEEL[1], '#40372d', KEEL[1]]); oar(600, 660, [KEEL[1], '#40372d', KEEL[1]]);
  c.part('M60 186H770C740 206 660 214 416 215C190 215 110 212 60 186Z', [INSIDE[0]], [['M40 170H790V202C640 196 192 196 40 202Z', INSIDE[1]]]);
  for (const x of [180, 340, 492, 650]) c.line(`M${x} 190V212`, 6).line(`M${x} 190V209`, 2.4, KEEL[1]);
  for (const x of [300, 530]) c.part(`M${x - 40} 200H${x + 40}L${x + 37} 213H${x - 37}Z`, KEEL, [[`M${x - 48} 206H${x + 48}V226H${x - 48}Z`, KEEL[1]]], 4);
  // The near side. Its planks run together into the stem on the left and end at a flat stern.
  const hull = 'M76 24H770L804 206C690 196 560 190 420 190C260 191 110 204 16 238C14 160 30 76 76 24Z';
  c.part(hull, HULL, [
    ['M18 214C70 150 170 104 330 90C480 80 640 82 830 96V260H10Z', '#58706d'],
    ['M16 230C80 184 200 148 370 140C520 134 660 138 830 150V260H10Z', HULL[1]],
    ['M690 20H820V260H730C742 180 728 90 690 20Z', HULL[1]],
    ['M96 40C200 36 380 34 520 36C380 42 220 48 88 62Z', HULL[2]],
    ['M62 164C120 128 220 106 340 98C240 112 130 142 66 180Z', HULL[2]]]);
  c.line('M20 212C72 150 170 104 330 91C480 81 640 83 780 94', 3.8).line('M18 228C80 186 200 148 370 141C520 135 660 139 792 151', 3.8);
  c.line('M56 60Q36 120 34 190', 3).line('M210 30L204 106M640 30L648 82M452 88L454 136M168 134L162 172M600 142L604 192M330 146L328 192', 2.8);
  // The stern board, and the irons on which a rudder hung.
  c.part('M752 24H772L806 208L784 206Z', KEEL, [['M766 20H812V212H796Z', KEEL[1]]], 4.4);
  for (const y of [70, 150]) c.part(`M${f(774 + (y - 24) * .19)} ${y - 7}H${f(794 + (y - 24) * .1)}V${y + 8}H${f(777 + (y - 24) * .19)}Z`, IRON, [], 4);
  // The rim, and the rowlocks.
  c.part('M14 226C110 190 260 180 420 178C560 178 700 184 808 194L810 213C700 203 560 197 420 197C260 198 116 210 18 248Q10 240 14 226Z', RIM, [['M10 244C120 206 260 190 420 189C560 189 700 194 820 206V260H10Z', RIM[1]], ['M40 224C120 198 230 188 360 184V188C240 192 130 204 42 230Z', RIM[2]]], 4.4);
  oar(150, 92, KEEL); oar(678, 740, KEEL);
  for (const x of [150, 678]) c.part(`M${x - 19} 178H${x + 19}L${x + 16} 206Q${x} 218 ${x - 16} 206Z`, IRON, [[`M${x + 2} 172H${x + 24}V220H${x + 2}Z`, IRON[1]], [`M${x - 13} 183H${x - 2}V187H${x - 13}Z`, IRON[2]]], 4.4).nail(x, 195, 3.4);
  // A patch of tin, and weed that he had for company.
  c.part('M262 48L332 45L336 88L267 92Z', IRON, [['M255 72L342 66V100H255Z', IRON[1]], ['M267 52L314 50V54L268 57Z', IRON[2]]], 4.4);
  for (const [x, y] of [[271, 57], [323, 54], [327, 80], [275, 83]]) c.nail(x, y, 3);
  for (const [x, y, to, len] of [[50, 236, -8, 62], [70, 230, 5, 38], [718, 204, 7, 44], [738, 206, -3, 66], [792, 212, 4, 34]]) c.many([[`M${x - 5} ${y}Q${x - 9 + to} ${y + len * .6} ${x + to} ${y + len}Q${x + 7 + to} ${y + len * .5} ${x + 6} ${y}Z`, WEED[1]], [`M${x - 11} ${y + 4}Q${x - 2} ${y - 12} ${x + 13} ${y + 3}Q${x + 2} ${y + 13} ${x - 11} ${y + 4}Z`, WEED[0]]], 4.4);
  // The keel: straight and pale, so that the eye finds where one stands.
  c.part('M20 11.5H812V25Q780 34 750 32H100Q50 36 20 25Z', KEEL, [['M10 8H822V16H10Z', KEEL[2]], ['M10 24H822V40H10Z', KEEL[1]]]);
  for (const x of [40, 226, 416, 606, 792]) c.nail(x, 21, 3.4);
  return c;
}

// ---------------------------------------------------------------- The apple tree
// The hook hangs in the open fork between its two halves: its middle is 6.5 Blocks above the ground, right over the trunk.
const TW = 800, TH = 1240, TX = 400, HOOK = TH - 6.5 * 160;
/** Keep all four layers of the original silhouette. The inner leaves share
 * one shadow across the fork. Only the outside edge needs ink down there. */
function crown(c, heaps) {
  for (const [tone, n, out, dx, dy] of [[0, .3, 1, 6, 14], [1, .24, .84, -2, -4], [2, .11, .66, -14, -20], [3, .04, .5, -26, -34]]) {
    const list = [];
    for (const [x, y, a, b] of heaps) {
      const A = a * out, B = b * out, X = x + dx, Y = y + dy, many = Math.round((a + b) / 2 * n);
      // The heart of a heap is full; only its rim shows single leaves.
      const paint = (d, u, v) => {
        const shadow = v > 420 + 24 * Math.sin(u / 48) - .055 * (u - 400);
        list.push([d, LEAF[tone && !shadow ? 1 : 0], tone && shadow ? LEAF[0] : INK]);
      };
      if (tone < 2) paint(`M${f(X - A * .88)} ${f(Y)}A${f(A * .88)} ${f(B * .88)} 0 1 1 ${f(X + A * .88)} ${f(Y)}A${f(A * .88)} ${f(B * .88)} 0 1 1 ${f(X - A * .88)} ${f(Y)}Z`, X, Y);
      for (let i = 0; i < many; i++) {
        const t = (i + r(-.4, .4)) / many * Math.PI * 2, q = tone < 2 ? r(.82, 1.06) : Math.sqrt(rnd()), px = X + Math.cos(t) * A * q, py = Y + Math.sin(t) * B * q;
        // They point outwards and hang a little.
        const turn = Math.atan2(Math.sin(t) * .8 + .5, Math.cos(t)) + r(-.6, .6), l = r(30, 42), w = r(10, 14), u = Math.cos(turn), v = Math.sin(turn), at = (g, h) => `${f(px + g * u - h * v)} ${f(py + g * v + h * u)}`;
        paint(`M${at(-l * .5, 0)}Q${at(-l * .3, -w)} ${at(l * .12, -w * .9)}Q${at(l * .45, -w * .6)} ${at(l * .62, 0)}Q${at(l * .4, w * .7)} ${at(l * .1, w * .95)}Q${at(-l * .3, w)} ${at(-l * .5, 0)}Z`, px, py);
      }
    }
    c.many(list, [8, 3.4, .01, .01][tone]);
  }
  return c;
}
// One spray lit from above left. Lengths are measured tip to tip in the sheet.
function spray(c, x, y, leaves, tips) {
  const leaf = ([dx,dy,angle,length], colour) => {
    const a = angle * Math.PI / 180, u = Math.cos(a), v = Math.sin(a);
    const pt = (l,w) => `${f(x+dx+length*(l*u-w*v))} ${f(y+dy+length*(l*v+w*u))}`;
    return [`M${pt(-.5,0)}Q${pt(-.12,-.52)} ${pt(.5,0)}Q${pt(.08,.46)} ${pt(-.5,0)}Z`, colour];
  };
  c.many([...leaves.map(p=>leaf(p,LEAF[2])), ...tips.map(p=>leaf(p,LEAF[3]))], .01);
}
function tree() {
  const c = new Thing(TW, TH), up = v => TH - v * 160; seed = 4711;
  // Torn roots: he had pulled it out, and it has taken hold again.
  c.part('M404 1160C452 1180 490 1186 520 1202Q556 1214 584 1238L560 1240C528 1226 500 1222 478 1222L520 1240H440Z', BARK, [['M400 1196L600 1226V1250H400Z', BARK[1]]]);
  c.part('M392 1150C352 1186 306 1186 270 1208Q240 1222 214 1239L240 1240C270 1230 296 1226 318 1226L280 1240H380Z', BARK, [['M200 1240C260 1222 330 1214 400 1210V1250H200Z', BARK[1]]]);
  // Back boughs, then the crooked trunk with its two arms.
  c.part('M414 640C470 600 520 590 580 540L592 556C540 610 486 640 430 684Z', BARK, [['M400 640L600 560V700H400Z', BARK[1]]]);
  c.part('M392 716C330 690 250 670 170 566L150 580C220 690 310 726 384 768Z', BARK, [['M150 590C220 700 326 724 400 742V790H150Z', BARK[1]]]);
  const trunk = 'M322 1238C352 1200 352 1130 340 1070C326 1000 352 950 366 900C380 850 356 800 350 750C344 690 310 640 262 590C230 556 214 500 206 440L228 434C240 486 262 530 296 560C340 598 372 634 396 672C420 630 462 590 506 556C546 522 566 470 572 412L594 416C594 480 580 540 544 580C500 628 454 670 446 730C440 790 466 840 456 906C446 966 432 1010 440 1070C450 1140 450 1200 490 1238Z';
  c.part(trunk, BARK, [
    ['M398 660C430 700 404 760 412 820C420 890 396 950 392 1010C388 1090 410 1160 416 1244H500V1000L520 640L620 440V400H590C580 520 480 600 398 660Z', BARK[1]],
    ['M222 470C240 540 300 590 344 648C370 690 376 750 380 790C366 740 350 690 318 650C270 600 230 560 214 480Z', BARK[2]],
    ['M372 900C360 950 344 990 354 1050C346 1010 340 980 352 936Z', BARK[2]]]);
  // Limewash, as in an orchard. The meadow's oaks have none.
  c.part('M342 1012C372 1024 412 1024 434 1010C436 1040 438 1060 442 1090C446 1122 450 1146 454 1168C424 1184 380 1186 350 1174C354 1140 350 1108 344 1080C340 1056 338 1036 342 1012Z', LIME, [['M398 1000C388 1080 404 1140 410 1200H470V1000Z', LIME[1]], ['M350 1030L362 1033Q356 1060 364 1090L356 1100Q346 1062 350 1030Z', LIME[2]]], 4);
  c.line('M372 1046Q368 1064 374 1084M388 1120Q384 1140 388 1160', 2.6, LIME[1]);
  // A knot, and the twist of the bark.
  c.part('M382 838Q400 822 414 842Q416 866 398 870Q380 862 382 838Z', [BARK[1]], [], 4).line('M392 846Q402 840 405 850Q404 860 396 858', 2.6);
  c.line('M366 780Q382 820 374 880M428 740Q420 800 438 850M360 960Q356 990 366 1006M424 930Q410 970 414 1002M300 584Q340 620 366 660M508 574Q470 608 440 650M374 1190Q376 1216 368 1236M424 1190Q428 1216 440 1236', 3);
  // One bough leans across the window: what the hook hangs from.
  c.part('M240 246C300 164 366 142 430 150C476 156 540 176 590 246L572 256C516 192 470 176 428 171C370 166 316 186 260 262Z', BARK, [['M240 262C320 170 420 154 596 240V270H240Z', BARK[1]]], 4.6);
  // One crown, wider on its left, with a window of sky for the hook.
  crown(c, [[132, 520, 84, 46], [250, 572, 82, 46], [560, 580, 90, 48], [672, 500, 84, 52], [112, 400, 72, 60], [226, 470, 112, 76], [330, 440, 100, 82], [462, 452, 104, 82], [590, 440, 104, 72], [178, 310, 96, 76], [250, 380, 78, 74], [566, 330, 76, 70], [652, 370, 78, 60], [226, 220, 74, 64], [580, 236, 72, 58]]);
  crown(c, [[262, 126, 84, 48], [524, 126, 78, 44], [340, 88, 66, 38]]);
  spray(c, 180, 300,
    [[-46,5,-27,40],[-26,18,-54,40],[-22,-11,38,45],[0,13,80,42],[14,-5,-33,34],[31,12,30,42],[52,-13,-25,30]],
    [[-36,-13,20,27],[-10,-23,59,24],[-3,-2,-21,25]]);
  spray(c, 260, 125,
    [[-48,-6,-39,35],[-27,5,94,40],[-18,-20,39,39],[0,10,57,42],[19,-9,13,40],[41,1,50,30]],
    [[-35,-21,-17,27],[-8,-9,62,25],[8,-25,25,23]]);
  spray(c, 340, 90,
    [[-42,-3,-36,34],[-19,-16,-19,37],[-4,0,43,38],[18,-15,61,39],[32,6,24,28]],
    [[-33,-16,-28,23],[-11,-29,9,28],[8,-21,58,26]]);
  c.cord('M400 158V176', 5, PALE[1]).cord('M388 160Q400 152 412 160', 4, PALE[0]);
  // The marks where its apples were: short stalks, nothing to take.
  for (const [x, y] of APPLES) c.line(`M${x} ${y - 34}Q${x + 3} ${y - 28} ${x} ${y - 21}`, 5).line(`M${x} ${y - 34}Q${x + 3} ${y - 28} ${x} ${y - 21}`, 2, BARK[2]);
  return c;
}
// The middle of each apple while it still hangs, in the tree's cell.
export const APPLES = [[118, 596], [262, 646], [566, 658], [690, 580]];
function apple() {
  const c = new Thing(68, 72);
  c.part('M34 22C44 12 62 18 61 38C60 56 48 67 40 65Q34 62 28 65C18 67 7 54 7 38C7 18 24 12 34 22Z', APPLE, [['M44 10H70V72H26Q52 60 44 10Z', APPLE[1]], ['M14 32Q18 21 27 23Q20 30 19 42Q14 40 14 32Z', APPLE[2]]]);
  c.line('M34 24Q33 13 38 6', 5.4).line('M34 23Q33 13 37.5 7', 2, BARK[2]);
  c.part('M38 15Q46 3 60 8Q54 20 38 15Z', [LEAF[2]], [['M38 15Q50 14 60 8V22H38Z', LEAF[1]]], 4);
  return c;
}

// ---------------------------------------------------------------- The empty plot: 8 wide, three things and the stones that stayed
function doorstep() {
  const c = new Thing(200, 128);
  c.part('M8 108Q8 103 14 103H186Q192 103 192 108L194 128H6Z', STONE, [['M0 117H200V130H0Z', STONE[1]]]);
  c.part('M24 82Q25 78 30 78C70 80 82 86 104 86C126 86 138 80 170 78Q175 78 176 82L178 106H22Z', STONE, [['M20 96C80 100 120 100 182 95V110H20Z', STONE[1]], ['M32 80C70 82 84 89 104 89L103 92C80 92 62 86 32 85Z', STONE[2]]]);
  c.line('M62 106L68 97M142 126L138 116', 2.6);
  // Boots, set down neatly with their toes towards the door that is not there.
  for (const [x, k] of [[58, 0], [92, 1]]) {
    c.part(`M${x} 32L${x + 25} 30L${x + 25} 58Q${x + 42} 60 ${x + 44} 72L${x + 43} 80H${x + 1}Z`, [k ? '#5f6d66' : '#57645f'], [[`M${x + 14} 28H${x + 26}V60Q${x + 40} 62 ${x + 48} 74V84H${x + 16}Z`, '#3d4946'], [`M${x + 4} 38L${x + 9} 37V62H${x + 5}Z`, '#82918a']], 4.4);
    c.part(`M${x - 3} 27L${x + 27} 25L${x + 28} 35L${x - 2} 37Z`, WOOL, [[`M${x + 14} 20H${x + 30}V40H${x + 14}Z`, WOOL[1]]], 4);
    c.line(`M${x} 78H${x + 43}`, 5);
  }
  return c;
}
function note() {
  const c = new Thing(144, 168);
  c.part('M62 34L78 32L84 168H66Z', TIMBER, [['M72 30H92V170H75Z', TIMBER[1]]]);
  c.part('M56 26L70 14L86 25L84 36L58 38Z', TIMBER, [['M72 10H92V40H73Z', TIMBER[1]]], 4.4);
  // Its text is the game's (plot.note): here are only the strokes of a hand in a hurry.
  c.part('M22 48C52 52 90 42 124 46C120 72 126 96 121 118L106 130C76 126 48 134 20 126C26 100 18 74 22 48Z', PAPER, [['M96 40H130V136H88C98 110 92 70 96 40Z', PAPER[1]], ['M28 54Q50 57 78 53L78 57Q50 61 28 59Z', PAPER[2]]]);
  c.part('M121 118L104 113Q108 122 106 130Z', [PAPER[1]], [], 3.6);
  c.line('M36 74Q42 66 47 74Q52 82 58 73Q64 66 70 74Q76 80 82 72Q90 66 98 73M40 97Q46 90 52 97Q58 104 66 95Q74 90 80 98', 4, '#4c5457');
  c.nail(73, 55, 4.4);
  c.many([['M50 168Q48 150 38 140Q56 146 60 168Z', WEED[1]], ['M88 168Q90 146 104 134Q100 152 98 168Z', WEED[0]], ['M76 168Q78 156 88 150Q86 160 86 168Z', WEED[1]]], 4.4);
  return c;
}
function chimney() {
  const c = new Thing(192, 344); seed = 99;
  c.part('M36 104L156 102L160 200L174 226L176 344H16L18 226L32 200Z', [BRICK[1]]);
  // Field stones, no two the same, in courses that a hand laid.
  const course = (y, h, l, rr, cuts) => {
    const xs = [l, ...cuts.map(k => l + (rr - l) * k), rr];
    for (let i = 0; i + 1 < xs.length; i++) {
      const a = xs[i] + 1.6, b = xs[i + 1] - 1.6, t = y + 1.6 + r(-1, 1), u = y + h - 1.6, tone = rnd() < .3 ? STONE : BRICK;
      c.part(`M${f(a + 4)} ${f(t)}L${f(b - 3)} ${f(t + r(-1, 1.5))}Q${f(b)} ${f(t + 1)} ${f(b)} ${f(t + 5)}L${f(b - r(0, 2))} ${f(u - 3)}Q${f(b - 2)} ${f(u)} ${f(b - 5)} ${f(u)}L${f(a + 3)} ${f(u - r(0, 1.4))}Q${f(a)} ${f(u)} ${f(a)} ${f(u - 5)}L${f(a + r(0, 1.5))} ${f(t + 4)}Q${f(a)} ${f(t)} ${f(a + 4)} ${f(t)}Z`, tone,
        [[`M${f(a - 2)} ${f(u - h * .26)}H${f(b + 2)}V${f(u + 4)}H${f(a - 2)}Z`, tone[1]], ...i === 0 || rnd() < .3 ? [[`M${f(a + 5)} ${f(t + 3)}H${f(a + (b - a) * .6)}V${f(t + 6)}H${f(a + 5)}Z`, tone[2]]] : [], ...b > 124 ? [[`M${f(Math.max(a - 2, 138))} ${f(t - 3)}H${f(b + 3)}V${f(u + 4)}H${f(Math.max(a - 2, 138))}Z`, tone[1]]] : []], 3.4);
    }
  };
  course(104, 25, 36, 156, [.42]); course(129, 24, 35, 157, [.24, .7]); course(153, 24, 34, 158, [.5]); course(177, 24, 33, 159, [.3, .72]);
  course(201, 27, 24, 168, [.34, .68]); course(228, 28, 18, 174, [.2, .52, .8]); course(256, 29, 17, 175, [.16, .84]); course(285, 29, 17, 175, [.13, .87]); course(314, 30, 16, 176, [.17, .83]);
  // The slab on top, and a pot. No smoke: nobody is at home.
  c.part('M26 88Q26 84 31 84L161 82Q167 82 167 87L165 104L28 106Z', STONE, [['M20 96H172V110H20Z', STONE[1]], ['M36 88L110 86.6V90L36 91.4Z', STONE[2]]]);
  c.part('M70 34L120 32L116 58L124 84H66L74 58Z', BRICK, [['M98 28H130V90H98Z', BRICK[1]], ['M77 42L84 41.6L84 74L77 76Z', BRICK[2]]]);
  c.part('M62 22Q62 19 66 19L124 17Q128 17 128 20L126 36L64 38Z', BRICK, [['M100 12H132V42H100Z', BRICK[1]], ['M68 23L96 22V25.6L68 26.6Z', BRICK[2]]], 4.4);
  // The hearth now looks out on the grass, the kettle still in it.
  c.part('M46 344V290C46 258 66 246 96 246C126 246 146 258 146 290V344Z', [SOOT]);
  c.part('M38 292C38 252 62 236 96 236C130 236 154 252 154 292L142 294C142 262 124 250 96 250C68 250 50 262 50 294Z', STONE, [['M100 230H160V300H136C140 262 126 250 100 250Z', STONE[1]]], 4.4);
  c.line('M84 238L88 250M108 238L104 250M62 250L70 259M130 250L122 259', 2.8);
  c.line('M96 250V286M78 304Q78 284 96 284Q114 284 114 304', 7, INK).line('M96 252V284M78 302Q78 284 96 284Q114 284 114 302', 2.8, IRON[2]);
  c.part('M72 302H120Q126 322 114 330H78Q66 322 72 302Z', IRON, [['M100 296H130V336H94Q108 318 100 296Z', IRON[1]], ['M77 307H84V318H78Z', IRON[2]]], 4).part('M120 308L134 300L137 305L123 320Z', IRON, [], 4).part('M74 298H118V304H74Z', IRON, [], 3.6);
  c.many([['M54 344Q62 334 74 336Q90 330 102 336Q122 332 138 344Z', '#5c605f']], 4);
  return c;
}
/** Two Blocks of what the walls stood on. Four in a row, every other one turned round, are the whole plot. */
function footing() {
  const c = new Thing(320, 40);
  // Flat earth with nothing growing in it.
  c.part('M0 30Q80 25 160 29Q240 25 320 30V40H0Z', ['#6b5a48'], [['M0 35H320V44H0Z', '#4a3d33']], 0.01);
  for (const [x, w, h] of [[8, 46, 17], [62, 30, 11], [150, 52, 15], [212, 26, 10], [262, 48, 18]]) c.part(`M${x} 40L${x + 3} ${40 - h + 3}Q${x + 5} ${40 - h} ${x + 10} ${40 - h}L${x + w - 8} ${40 - h + 1}Q${x + w - 2} ${40 - h + 2} ${x + w} 40Z`, STONE, [[`M${x - 2} ${40 - h * .4}H${x + w + 2}V44H${x - 2}Z`, STONE[1]], [`M${x + 9} ${40 - h + 3}H${x + w * .6}V${40 - h + 5.4}H${x + 9}Z`, STONE[2]]], 4);
  return c;
}

// ---------------------------------------------------------------- The signposts
// Each points left, to the land beyond the border, and is turned round at the other one. Its words are the game's (sign.to_...): the board only bears the land's mark.
const post = (c, m) => c.part('M112 34L134 32C132 110 142 190 138 270L144 344H106C112 250 104 140 112 34Z', m, [['M126 28C122 120 132 220 128 350H160V28Z', m[1]], ['M116 200Q113 240 116 290L120 291Q119 240 120 200Z', m[2]]]).line('M120 252Q117 280 121 310', 2.6);
const board = (c, m, d, marks) => c.part(d, m, marks);
function toSnow() {
  const c = new Thing(240, 344); post(c, TIMBER);
  board(c, TIMBER, 'M12 118L46 78L206 70L200 100L212 146L48 158Z', [['M0 134L220 122V170H0Z', TIMBER[1]], ['M52 86L130 82V86L50 90.6Z', TIMBER[2]]]);
  c.line('M172 76Q168 104 176 146', 2.8).nail(118, 90, 4.6).nail(121, 138, 4.6);
  // A fir, cut into the wood.
  for (const [w, k] of [[8, INK], [4.4, PALE[2]]]) c.line('M76 142V94M76 98L64 110M76 98L88 110M76 112L60 126M76 112L92 126', w, k);
  // Snow has blown over from there, on top and on one side of everything.
  c.part('M38 88Q44 60 68 66Q88 52 110 62Q136 48 158 60Q190 52 210 72Q208 82 196 78Q184 88 172 78Q156 88 144 78Q120 90 104 80Q84 94 68 84Q50 96 38 88Z', SNOW, [['M30 80Q80 78 120 73Q170 70 220 72V100H30Z', SNOW[1]], ['M62 72Q86 60 104 67L102 71Q84 67 64 77Z', SNOW[2]]]);
  c.part('M104 36Q104 16 124 14Q144 18 142 36Q134 44 124 37Q112 45 104 36Z', SNOW, [['M100 32Q124 36 146 30V48H100Z', SNOW[1]]], 4.4);
  for (const [x, y, l, w] of [[66, 156, 30, 6], [84, 154, 18, 5], [156, 150, 36, 6.6], [174, 149, 21, 5], [192, 148, 13, 4]]) c.part(`M${x - w} ${y}H${x + w}Q${x + w * .7} ${y + l * .5} ${x} ${y + l}Q${x - w * .8} ${y + l * .5} ${x - w} ${y}Z`, ICE, [[`M${x + 1} ${y - 2}H${x + w + 2}V${y + l}H${x + 1}Z`, ICE[1]]], 3.6);
  c.part('M56 344Q62 326 90 324Q104 306 128 314Q152 306 164 326Q188 328 194 344Z', SNOW, [['M50 338Q120 326 200 336V350H50Z', SNOW[1]], ['M98 324Q112 314 126 319L124 323Q110 320 100 329Z', SNOW[2]]]);
  return c;
}
function toSand() {
  const c = new Thing(240, 344); post(c, WORN);
  // Sand and sun have eaten the board: a bite below, a split, and one nail has let go.
  board(c, WORN, 'M10 92L52 62L208 88L202 112L206 160L176 152L168 164L150 148L44 132Z', [['M0 108L52 112L220 138V180H0Z', WORN[1]], ['M56 70L128 82V86L54 75Z', WORN[2]]]);
  c.line('M206 118L160 112L150 118L128 113', 3).nail(119, 88, 4.6).nail(121, 130, 4.6);
  // Hills, one behind the other, cut into the wood.
  for (const [w, k] of [[8, INK], [4.4, PALE[2]]]) c.line('M44 114Q62 82 80 104Q90 114 100 118M72 96Q88 78 104 100', w, k);
  // A cloth that somebody tied to it, for the next one to see.
  c.part('M108 176L142 172L144 190L110 194Z', WOOL, [['M126 168H150V200H128Z', WOOL[1]]], 4.4);
  c.part('M138 176Q160 166 176 180Q192 194 214 184Q206 206 188 208Q170 210 158 198Q148 190 138 192Z', WOOL, [['M138 188Q160 182 176 196Q192 206 214 188V216H138Z', WOOL[1]]], 4.4);
  c.part('M22 344Q50 336 72 316Q92 296 118 300Q138 304 156 322Q180 338 222 344Z', SAND, [['M104 296Q124 320 116 350H230V300H130Z', SAND[1]], ['M66 327Q86 306 104 306Q88 316 76 332Z', SAND[2]]]);
  c.line('M44 340Q66 334 80 324M60 342Q82 338 94 328', 2.6, SAND[1]);
  return c;
}

// ---------------------------------------------------------------- Old Hush's memory lamp
// Himself, as small as a lamp: his crown, his split lip, his crack. Where his Clapper hung there is a flame now.
const MOUTH = 'M56 146C54 120 56 92 72 76C88 92 90 120 88 146Z';
function memory() {
  const c = new Thing(144, 176);
  for (const s of [-1, 1]) c.cord(`M${72 + s * 6} 30Q${72 + s * 12} 14 ${72 + s * 24} 18Q${72 + s * 34} 24 ${72 + s * 25} 31`, 4, BRONZE[0]);
  c.part('M64 30V14Q72 4 80 14V30Z', BRONZE, [['M73 0H90V36H73Z', BRONZE[1]]], 4.4).mark('M69 24V17Q72 13 75 17V24Z');
  c.part('M38 40Q40 28 54 28H90Q104 28 106 40C108 80 112 112 126 142L120 152H24L18 142C32 112 36 80 38 40Z', BRONZE, [['M88 20H140V160H94Q100 84 88 20Z', BRONZE[1]], ['M46 42Q48 35 56 35L55 42Q50 44 49 56C48 84 44 104 38 120L32 126C42 96 45 70 46 42Z', BRONZE[2]], ['M30 48H54L51 54L45 51L42 60L36 55Z', GREEN], ['M96 48H114L112 64L106 57L102 66L98 55Z', '#4d6964']]);
  c.line('M39 50Q72 56 106 50M36 72Q46 75 55 75M89 75Q100 75 109 71', 3);
  // His lids are shut.
  c.line('M44 63Q51 68 58 62M86 62Q93 68 100 63', 3);
  c.part(MOUTH, [SOOT], [], 5);
  c.line('M72 76L69 66L75 58L71 50', 3.4);
  // The lip, split in the middle and bent up at both ends.
  c.part('M10 134L58 146L54 160L16 154Q6 146 10 134Z', BRONZE, [['M4 146L60 156V166H4Z', BRONZE[1]], ['M16 140L46 147V150L16 143Z', BRONZE[2]]], 4.6);
  c.part('M134 134L86 146L90 160L128 154Q138 146 134 134Z', BRONZE, [['M84 154L140 144V166H84Z', BRONZE[1]]], 4.6);
  // It stands on the foot that a lamp has.
  c.part('M56 146H88L92 158L110 168L112 176H32L34 168L52 158Z', IRON, [['M76 140H116V180H80Z', IRON[1]], ['M42 169L60 161H70L68 164L46 172Z', IRON[2]]], 4.6);
  c.part('M66 146V136H78V146Z', PALE, [], 3.6);
  return c;
}
const FLAME = [['M0 0C-13 -1 -15 -14 -8 -23C-3 -29 -1 -34 2 -42C7 -32 16 -23 14 -12C13 -4 8 0 0 0Z', '#fbeec4'], ['M1 -2C-6 -3 -7 -11 -3 -16C0 -20 1 -23 2 -27C6 -21 10 -16 9 -10C8 -5 5 -2 1 -2Z', '#fffbea']];
function memoryLight() {
  const S = 3, x = 72, y = 112;
  return drawn(`<defs><radialGradient id="g" gradientUnits="userSpaceOnUse" cx="${x}" cy="${y}" r="62"><stop offset="0" stop-color="#f7e3ae" stop-opacity=".5"/><stop offset=".5" stop-color="#f7e3ae" stop-opacity=".18"/><stop offset="1" stop-color="#f7e3ae" stop-opacity="0"/></radialGradient></defs>` +
    E(x, y, 62, 62, 'url(#g)') + P(MOUTH, '#eed9a0', 'fill-opacity=".8"') + G(FLAME.map(([d, c]) => P(d, c)).join(''), `translate(${x - .5} 139) scale(1.16)`) +
    L('M72 76L69 66L75 58L71 50', '#f7e8bd', 2.2), 144 * S, 176 * S, { scale: S }).smaller(0, 0, 144, 176, 1 / S);
}
/** The Reel at its foot. Each player sees it only until they have theirs. */
function reel() {
  const c = new Thing(88, 80);
  c.part('M20 24L58 18L64 60L26 66Z', WOOL, [['M42 16H70V70H44Z', WOOL[1]]]);
  c.line('M22 34L60 28M23.6 44L61.4 38M25 54L63 48', 2.8);
  c.part('M10 18Q9 14 13 13L58 7Q63 7 63 11L64 19L12 27Z', BRASS, [['M40 6H70V30H40Z', BRASS[1]], ['M16 17L38 14V17L16 20Z', BRASS[2]]], 4.4);
  c.part('M16 64L68 56Q73 56 73 61L74 70Q74 73 70 73L22 78Q17 78 17 74Z', BRASS, [['M46 52H80V82H46Z', BRASS[1]]], 4.4);
  c.cord('M62 46Q76 46 75 32Q73 22 78 18', 2.6, WOOL[2]);
  return c;
}

const cell = draw => () => draw().picture();
/** name, how much of its cell lies left of its hinge, the drawing. The hinge is on the floor; ownLight is never dimmed. */
export const things = [
  { name: 'boat', w: 832, h: 488, hingeX: 416, draw: cell(boat) }, { name: 'apple-tree', w: TW, h: TH, hingeX: TX, draw: cell(tree) }, { name: 'apple', w: 68, h: 72, hingeX: 34, draw: cell(apple) },
  { name: 'plot-doorstep', w: 200, h: 128, hingeX: 100, draw: cell(doorstep) }, { name: 'plot-note', w: 144, h: 168, hingeX: 72, draw: cell(note) }, { name: 'plot-chimney', w: 192, h: 344, hingeX: 96, draw: cell(chimney) }, { name: 'plot-footing', w: 320, h: 40, hingeX: 160, draw: cell(footing) },
  { name: 'signpost-whitewood', w: 240, h: 344, hingeX: 124, draw: cell(toSnow) }, { name: 'signpost-dunes', w: 240, h: 344, hingeX: 124, draw: cell(toSand) },
  { name: 'memory-lamp', w: 144, h: 176, hingeX: 72, draw: cell(memory) }, { name: 'memory-lamp-light', w: 144, h: 176, hingeX: 72, ownLight: true, draw: memoryLight }, { name: 'memory-lamp-reel', w: 88, h: 80, hingeX: 40, draw: cell(reel) }
];
export const hook = { x: TX, y: HOOK };
