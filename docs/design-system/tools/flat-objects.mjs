// Lamp, Scrap heap and Workbench drawn anew in large flat shapes, as style.md asks ("Script"): at the places and with the outlines of the three passed paintings. Plain Node.
// first-world.mjs objects cuts and lays them like the paintings before, so nothing about size, place or name changes.
import { drawn } from './drawn.mjs';
import { Picture, cut, hexLab, lab, unlab, smooth } from './painted.mjs';
import { toLinear } from './sheet.mjs';

const LOW = hexLab('#2f4a28'), HIGH = hexLab('#5b7c30'), DEEP = [toLinear(17 / 255), toLinear(32 / 255), toLinear(36 / 255)]; // The greens of tools/turf.mjs.
const W = 1536, H = 1024, INK = '#0b111b';
const BRASS = ['#857a50', '#574f38', '#b0a477'], WOOD = ['#7b6a53', '#4f443a', '#9d8b6e'], IRON = ['#66727a', '#414b54', '#93a0a5'], ENAMEL = ['#33626a', '#1f424c', '#558489'], GLASS = ['#587c87', '#3c606d', '#a3bdbf'];
const fill = (d, c) => `<path d="${d}" fill="${c}"/>`, line = (d, c, w) => `<path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"/>`;
const round = (x, y, r, q = r) => `M${x - r} ${y}A${r} ${q} 0 1 1 ${x + r} ${y}A${r} ${q} 0 1 1 ${x - r} ${y}Z`, plank = (l, t, r, b, k = 7) => `M${l + k} ${t}L${r - k} ${t + 2}Q${r} ${t} ${r} ${t + k}L${r - 2} ${b - k}Q${r} ${b} ${r - k} ${b}L${l + k} ${b - 2}Q${l} ${b} ${l} ${b - k}L${l + 2} ${t + k}Q${l} ${t} ${l + k} ${t}Z`;
/** A stroke that begins thick and runs out: from one point over a second to a third. */
const sliver = ([x, y], [a, b], [u, v], w) => { const d = Math.hypot(u - x, v - y), nx = -(v - y) / d * w, ny = (u - x) / d * w; return `M${x} ${y}Q${a + nx} ${b + ny} ${u} ${v}Q${a - nx} ${b - ny} ${x} ${y}Z`; };
const pic = svg => drawn(svg, W, H);
/** Lays a layer over the page, but only where the mask is solid. */
function over(page, q, mask) { for (let i = 0; i < page.p.length; i += 4) { const m = mask ? mask.p[i + 3] : 1, a = q.p[i + 3] * m; if (a < .002) continue; for (let k = 0; k < 3; k++) page.p[i + k] = q.p[i + k] * m + page.p[i + k] * (1 - a); page.p[i + 3] = a + page.p[i + 3] * (1 - a); } return page; }
/** One material: its outline in one colour, and on it shapes of shadow and light, which never leave it. */
const piece = (page, d, [mid], marks = []) => { const base = pic(fill(d, mid)); over(page, base); if (marks.length) over(page, pic(marks.map(([shape, c]) => fill(shape, c)).join('')), base); };
/** The painting's own outline, filled with ink. */
const silhouette = q => { const page = new Picture(q.w, q.h), c = pic(fill('M0 0H8V8H0Z', INK)).p.slice(4 * (W * 3 + 3), 4 * (W * 3 + 3) + 3); for (let i = 0; i < q.p.length; i += 4) { const a = q.p[i + 3]; if (!a) continue; for (let k = 0; k < 3; k++) page.p[i + k] = c[k] * a; page.p[i + 3] = a; } return page; };
/** What reaches over the outline is cut off. */
const keep = (page, mask) => { for (let i = 0; i < page.p.length; i += 4) { const a = page.p[i + 3], m = mask.p[i + 3]; if (a <= m) continue; for (let k = 0; k < 4; k++) page.p[i + k] *= m / a; } return page; };

/** The bolted oil lamp. Light comes from the upper left. The flame stays as it was painted. */
export function lamp(file) {
  const cold = cut(file), flame = new Picture(W, H); for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const i = (y * W + x) * 4; if (x > 900) { flame.p.set(cold.p.subarray(i, i + 4), i); cold.p.fill(0, i, i + 4); } }
  const p = silhouette(cold), shade = 'M560 60H800V960H500C590 860 640 760 610 640C700 560 690 330 560 60Z';
  piece(p, 'M388 164C386 205 372 232 342 262C304 302 288 348 288 405C288 466 322 514 380 550H598C654 514 688 466 688 405C688 348 676 302 634 262C606 232 596 205 594 164Z', GLASS, [['M594 150C596 230 640 320 622 410C606 490 520 530 400 540V570H760V150Z', GLASS[1]], [sliver([330, 316], [306, 356], [306, 430], 13), GLASS[2]], [sliver([352, 284], [342, 292], [336, 302], 7), GLASS[2]]]);
  piece(p, 'M356 124C356 104 420 98 489 98C560 98 626 104 626 124C626 142 560 148 489 148C420 148 356 142 356 124Z', GLASS, [['M400 120C440 110 540 110 580 120C540 130 440 130 400 120Z', GLASS[1]], ['M540 80H700V170H560C580 150 580 110 540 80Z', GLASS[1]]]);
  piece(p, 'M476 488L500 486L502 534H474Z', ['#4b4535']); piece(p, 'M442 540H532V562H442Z', IRON, [['M500 530H560V570H500Z', IRON[1]]]);
  for (const s of [1, -1]) { const X = x => s > 0 ? x : 978 - x; piece(p, `M${X(322)} 264C${X(262)} 312 ${X(246)} 358 ${X(246)} 414C${X(248)} 482 ${X(284)} 536 ${X(322)} 562C${X(318)} 596 ${X(338)} 604 ${X(350)} 594C${X(362)} 578 ${X(352)} 556 ${X(332)} 542C${X(294)} 512 ${X(268)} 470 ${X(268)} 412C${X(268)} 362 ${X(284)} 322 ${X(334)} 272Z`, s > 0 ? IRON : [IRON[1]]); }
  piece(p, plank(378, 574, 596, 596, 5), BRASS, [[shade, BRASS[1]], ['M370 566H540L520 580H370Z', BRASS[2]]]);
  piece(p, 'M388 606H588V648H388Z', BRASS, [['M380 600H600V616H380Z', BRASS[1]], [shade, BRASS[1]], ...[418, 470, 522].map(x => [`M${x - 9} 620H${x + 9}V642H${x - 9}Z`, INK])]);
  piece(p, 'M604 638H664V652H604Z', [BRASS[1]]); piece(p, plank(676, 612, 708, 682, 8), BRASS, [['M692 600H720V700H692Z', BRASS[1]]]);
  piece(p, plank(354, 662, 618, 684, 5), BRASS, [[shade, BRASS[1]]]);
  piece(p, 'M344 700H624C676 712 702 740 706 768H262C268 740 294 712 344 700Z', ENAMEL, [['M584 690H740V780H540C600 760 612 730 584 690Z', ENAMEL[1]], ['M288 744C306 722 330 712 372 708C346 722 326 736 316 752Z', ENAMEL[2]]]);
  piece(p, plank(254, 784, 714, 804, 6), BRASS, [[shade, BRASS[1]]]);
  piece(p, 'M264 816H706C706 846 700 868 692 888H280C270 868 264 846 264 816Z', ENAMEL, [['M250 806H720V836H250Z', ENAMEL[1]], ['M560 806H720V900H500C550 880 566 850 560 806Z', ENAMEL[1]]]);
  for (const x of [276, 684]) piece(p, plank(x - 22, 868, x + 22, 892, 6), x < 400 ? [BRASS[2]] : BRASS); piece(p, plank(212, 904, 752, 928, 4), BRASS, [[shade, BRASS[1]]]);
  return over(keep(p, cold), flame);
}

/** Bent iron, cog and trampled grass, each at its place in the painting. */
export function scrap(file) {
  const all = cut(file), only = test => { const q = new Picture(W, H); for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (test(x, y)) q.p.set(all.p.subarray((y * W + x) * 4, (y * W + x) * 4 + 4), (y * W + x) * 4); return q; }, metal = only((x, y) => y < 700), grass = only((x, y) => y >= 700), p = silhouette(metal);
  piece(p, 'M136 152L152 122L206 108L240 118L372 216L506 272C546 284 572 298 574 322C566 344 540 340 520 336L306 278L164 200Z', IRON, [['M120 170L300 262L520 326L600 330V380H120Z', IRON[1]], [sliver([372, 226], [470, 270], [556, 300], 9), IRON[2]]]); over(p, pic(fill(round(196, 150, 46), INK)));
  piece(p, 'M508 366L552 358L566 372L560 392L446 544L428 594L426 618C390 612 366 576 362 532Z', [IRON[1]], [['M420 440L380 540L400 600L350 620V500Z', IRON[0]]]); piece(p, 'M462 558H606L614 594L624 622H444L450 588Z', IRON, [['M440 604H640V640H440Z', IRON[1]]]);
  const X = 1145, Y = 362, at = (r, a) => `${(X + r * Math.sin(a)).toFixed(1)} ${(Y - r * Math.cos(a)).toFixed(1)}`; let d = ''; for (let k = 0; k < 8; k++) { const a = k * Math.PI / 4; d += `${k ? 'L' : 'M'}${at(204, a - .245)}L${at(262, a - .15)}L${at(262, a + .15)}L${at(204, a + .245)}`; }
  piece(p, d + 'Z', BRASS, [['M1420 60V680H820C900 640 960 560 1000 520C1130 560 1270 500 1310 380C1330 300 1330 180 1420 60Z', BRASS[1]], [sliver([958, 300], [990, 226], [1060, 184], 13), BRASS[2]]]); over(p, pic(fill(round(X, Y + 1, 132), INK)));
  keep(p, metal);
  // Trampled grass: darker, its many lights drawn together into two greens, the nail left as it is.
  for (let i = 0; i < grass.p.length; i += 4) { const a = grass.p[i + 3]; if (!a) continue; const [l, u, v] = lab(grass.p[i] / a, grass.p[i + 1] / a, grass.p[i + 2] / a); if (l < .34 && v < .03) { for (let k = 0; k < 3; k++) grass.p[i + k] = DEEP[k] * a; continue; } if (v < .05) continue; const m = smooth(.5, .66, l), c = unlab(LOW.map((q, k) => q + (HIGH[k] - q) * m)); for (let k = 0; k < 3; k++) grass.p[i + k] = Math.max(0, c[k]) * a; }
  return over(p, grass);
}

/** The Workbench, from simple shapes at the anchors of the painting: jaws open upwards on the left, the saw hangs on the right. */
export function workbench() {
  const M = d => d.replace(/([MLQ ])(\d+) (\d+)/g, (_, c, x, y) => `${c}${1538 - x} ${y}`), teeth = Array.from({ length: 8 }, (_, k) => `L${1074 - k * 34} ${456 - k * 4}L${1057 - k * 34} ${430 - k * 3}`).join('');
  const legs = [plank(184, 500, 308, 800, 4), plank(1230, 500, 1354, 800, 4)], brace = 'M300 560L400 504L462 504L300 640Z', shoe = 'M160 810L324 808L340 882L142 884Z', rail = plank(300, 730, 1238, 798, 4), apron = plank(170, 420, 1368, 494, 5), board = plank(98, 276, 1440, 416, 12), jaws = ['M290 290L288 204Q292 178 316 176L328 176L328 290Z', 'M424 290L424 176L444 176Q468 178 470 204L470 290Z'], slide = 'M328 246L424 246L424 290L328 290Z', plate = plank(290, 288, 470, 442, 6), ball = round(248, 466, 26), arm = 'M392 350L404 374L262 480L246 456Z', boss = round(382, 362, 38);
  const blade = `M812 404L1112 322L1098 458L1078 458${teeth}L812 428Z`, grip = 'M1132 316L1218 314Q1252 318 1250 350L1244 420Q1240 452 1204 458L1112 446Z', hole = 'M1172 350Q1212 340 1214 366L1208 412Q1204 432 1180 428Q1162 426 1162 404Z', peg = round(1192, 302, 17);
  const back = [...legs, brace, M(brace), rail, shoe, M(shoe), apron, board, ...jaws, slide], w = 42, page = pic(back.map(d => fill(d, INK) + line(d, INK, w)).join('') + `<g transform="translate(3 5)">${back.map(d => line(d, INK, w - 6)).join('')}</g>`), part = (d, c, marks) => piece(page, d, c, marks), edge = (d, wide = 20) => over(page, pic(line(d, INK, wide)));
  part(brace, [WOOD[1]]); part(M(brace), [WOOD[1]]); edge(rail); part(rail, WOOD, [['M280 770H1260V810H280Z', WOOD[1]]]);
  legs.forEach(d => { edge(d); part(d, WOOD, [[`M100 480H1400V566L1230 548L308 566L100 556Z`, WOOD[1]], [d === legs[0] ? 'M272 480H330V820H262Z' : 'M1318 480H1380V820H1308Z', WOOD[1]]]); }); for (const [d, x] of [[shoe, 300], [M(shoe), 1354]]) { edge(d); part(d, WOOD, [[`M${x} 790H${x + 70}V900H${x - 20}Z`, WOOD[1]]]); }
  edge(apron); part(apron, [WOOD[1]]); edge(board); part(board, WOOD, [['M80 384L500 392L900 380L1460 390V430H80Z', WOOD[1]], ['M90 262H1450V290L1100 296L700 288L90 298Z', WOOD[2]], [sliver([560, 346], [650, 336], [770, 350], 7), WOOD[1]], [sliver([1290, 340], [1340, 346], [1420, 338], 7), WOOD[1]]]);
  part(slide, [IRON[1]]); jaws.forEach((d, k) => { edge(d); part(d, IRON, [[k ? 'M452 160H500V300H446Z' : 'M314 160H340V300H314Z', IRON[1]]]); }); edge(plate); part(plate, [IRON[1]], [['M280 280H480V300L280 312Z', IRON[0]]]);
  edge(boss, 24); part(boss, BRASS, [['M400 310H440V420H350C400 410 420 370 400 310Z', BRASS[1]]]); edge(arm, 26); edge(ball, 26); part(arm, BRASS); part(ball, BRASS, [['M256 430H300V510H230C262 500 272 470 256 430Z', BRASS[1]]]);
  edge(blade, 24); part(blade, IRON, [['M800 440L1120 392V480H800Z', IRON[1]], [sliver([1090, 334], [980, 366], [850, 398], 6), IRON[2]]]); edge(grip, 26); part(grip, BRASS, [['M1100 430L1270 400V480H1100Z', BRASS[1]]]); over(page, pic(fill(hole, WOOD[1]) + line(hole, INK, 12))); edge(peg, 16); part(peg, WOOD);
  return page;
}
