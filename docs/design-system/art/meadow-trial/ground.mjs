// The ground follows the same stroke in the two exposures. Locations and
// heights are the camera marks in style.md. All vegetation grows from a mark.
import { E, G, L, P, n, out, r, seeded } from '../../tools/drawn.mjs';

const ink = '#0b131c';
const edge = 'M-4 675H190L344 829H498V752H1345V675H1924';
export const surface = x => x <= 190 ? 675 : x < 344 ? 485 + x : x < 498 ? 829 : x < 1345 ? 752 : 675;
const at = (x, y, shape, turn = 0) => G(shape, `translate(${n(x)} ${n(y)}) rotate(${n(turn)})`);
const point = (x, y) => n(x) + ' ' + n(y);
const pick = a => a[Math.floor(r(0, a.length))];
const stagger = (x, scale) => .62 + Math.sin(x / scale) * .21 + Math.sin(x / 17) * .11 + Math.sin(x / 8) * .06;
const slopes = x => x > 190 && x < 344 ? 45 : 0;

// The split blades and leaf pairs grow on a curved midrib.
function blade(x, y, w, h, lean, f) {
  return P(`M${point(x - w, y)}q${point(.18 * lean, -.68 * h)} ${point(w + lean, -h)}Q${point(x + .54 * lean + w, y - .63 * h)} ${point(x + w, y)}Z`, f);
}
function spray(h, lean, w, f, count, buds = false) {
  let s = P(`M-1.4 1Q${point(lean * .04, -h * .6)} ${point(lean, -h)}Q${point(lean * .14, -h * .56)} 1.2 1Z`, f);
  for (let i = 1; i <= count; i++) {
    const t = i / (count + 1), dx = i % 2 ? 1 : -1;
    const x = lean * (.18 * t + .82 * t * t), y = -h * (1.15 * t - .15 * t * t);
    const size = w * (1 - .43 * t) * r(.67, 1.09);
    const leaf = buds ? E(0, -size * .4, .25 * size, size * .62, f)
      : P(`M0 2Q${point(-size * .42, -size * .4)} ${point(0, -size)}Q${point(size * .31, -size * .3)} 0 2Z`, f);
    s += at(x, y, leaf, Math.atan2(lean * (1.65 * t + .14), h) * 57 + dx * r(24, 68));
  }
  return s;
}
function flower(x, h, lean, radius, petals) {
  const stem = '#223f31', atTip = point(lean, -h);
  let s = P(`M-1 0Q${point(lean, -.68 * h)} ${atTip}Q${point(lean + 2.2, -.6 * h)} 1.7 0Z`, stem);
  s += blade(0, 0, 3.5, h * .42, -14, stem) + blade(0, 0, 3, h * .31, 17, '#427742');
  const tilt = r(-40, 40);
  let head = '';
  for (let j = 0; j < 5; j++) head += at(0, 0, E(0, -radius * .52, radius * .42, radius * .64, petals), tilt + j * 72);
  return at(x, surface(x) + 1, s + at(lean, -h, head + E(0, 0, radius * .35, radius * .32, '#99814d'), tilt));
}

function field() {
  let back = '';
  for (const [x, tall, width] of [[12, 152, 150], [139, 73, 123], [365, 67, 108], [505, 47, 78],
    [751, 31, 74], [1289, 56, 75], [1463, 53, 96], [1691, 91, 168], [1903, 187, 241]]) {
    for (let i = 0; i < width * .6; i++) {
      const u = r(-.5, .5), t = x + u * width, h = tall * r(.18, 1) * (1 - Math.abs(1.65 * u));
      const col = pick(['#174135', '#183837', '#336139', '#48763e', '#0c282b']);
      back += blade(t, surface(t) + 3, r(1.2, 5.2), h, h * (u + r(-.45, .71)), col);
    }
    for (let i = 0; i < 6; i++) {
      const t = x + r(-.34, .34) * width;
      back += at(t, surface(t), spray(tall * r(.44, 1.03), r(-.56, .42) * tall, tall * .26, pick(['#11272a', '#1b4c39', '#213f31']), 11));
    }
  }
  for (const [x,h,b] of [[81,133,28],[97,107,45],[120,58,36],[394,93,-40],[407,86,-15],[419,67,12],
    [1284,55,-21],[1417,64,35],[1715,115,13],[1726,86,35],[1815,144,-57],[1854,174,-9]]) {
    back += at(x, surface(x), spray(h, b, h * .14, '#3e532d', 13, true));
    back += at(x, surface(x), blade(0, 0, 1.3, h, b, '#849240'));
  }
  for (const [x,h,b,size,col] of [[147,39,-9,5,0],[163,30,2,4,1],[376,26,-8,4,1],[424,46,4,6,0],[443,31,-3,4,0],
    [464,35,-8,4,2],[542,32,9,5,2],[726,22,7,3,0],[756,33,-3,5,1],[768,26,6,4,0],
    [1246,33,8,4,2],[1268,40,-1,5,0],[1450,27,-4,4,1],[1466,41,7,6,0],[1742,44,12,5,2]]) {
    back += flower(x, h, b, size, ['#d3d4b7','#a6c6d5','#d6c27c'][col]);
  }
  return back;
}

function root(x, len, drift, w) {
  const web = (l, d, t, col) => P(`M${-t} -8C${point(-t, l * .4)} ${point(d + t, l * .53)} ${point(d, l)}C${point(d + t * 2.1, l * .64)} ${point(t * .5, l * .3)} ${point(t, -8)}Z`,col);
  const thick = web(len, drift, w, '#201e22') + web(len * .83, drift, w * .71, '#654737')
    + web(len * .48, drift * .55, w * .36, '#977149');
  const fork = at(drift * .39, len * .36, web(len * .55, -drift * .68, w * .46, '#352925'), r(-34, 34));
  return at(x, surface(x) + 18, fork + thick);
}

function stone(x, y, w, h) {
  const base = 'M-1 .4Q-1 -.3 -.45 -.65L.22 -1Q.8 -.9 1 .37L.36 .93L-.72 .82Z';
  return at(x, y, G(P(base, '#1b1e21') + P('M-.88 .25L-.35 -.58L.26 -.86L.65 -.62L.86 .24L-.3 .53Z', '#645041')
    + P('M-.87 .28L-.35 -.55L.23 -.84L.37 -.47L-.08 -.15Z', '#826b53'), `scale(${n(w)} ${n(h)})`), Math.sin(x) * 27);
}

function earth() {
  let s = P(edge + 'V1100H-4Z', '#604331');
  for (let i = 0; i < 118; i++) {
    const x = r(0, 1920), y = surface(x) + r(45, 292), w = r(18, 108);
    if (x < 460 || x > 600 && x < 1330 || x > 1460) {
      s += at(x, y, P(`M0 0Q${point(w * .4, -14)} ${point(w, -7)}L${point(w * .6, 4)}L21 6Z`,pick(['#6b4936','#573c31','#614736'])), r(-26, 26));
    }
  }
  for (const [x,y,w,h] of [[73,97,37,22],[279,51,16,10],[554,101,24,14],[692,66,17,14],[724,79,9,6],[765,154,19,13],
    [916,85,10,6],[1051,56,7,5],[1105,105,21,16],[1133,110,10,7],[1265,130,8,5],[1510,73,25,16],[1580,171,30,23],[1630,194,13,9]]) {
    s += stone(x, surface(x) + y, w, h);
  }
  for (const [x,h,b,w] of [[109,117,-31,7],[142,63,-31,4],[351,51,37,4],[401,107,49,8],[570,70,-21,4],[593,156,57,6],
    [831,87,-32,6],[862,62,-14,4],[986,145,-51,6],[1030,101,-24,4],[1183,62,25,4],[1260,168,-57,9],
    [1392,157,36,11],[1459,93,-20,5],[1557,248,-77,16],[1667,191,33,14],[1705,121,23,4],[1888,103,-65,10]]) {
    s += root(x, h, b, w);
  }
  return s;
}

function turf() {
  let dark = '', green = '', tips = '';
  const nearFoot = x => [652,883,1076,1192].some(c => Math.abs(c - x) < (c === 652 ? 54 : 32));
  for (let x = 0; x < 1924; x += r(1.7, 5)) {
    const y = surface(x), t = stagger(x, 43);
    const h = (nearFoot(x) ? .26 : 1) * t * r(8, 23);
    dark += at(x, y, blade(0, 4, r(1.4, 4.6), h + 4, h * r(-.63, .86), '#18261c'), slopes(x));
  }
  // Overhanging fans of uneven length with a single ink pocket underneath.
  for (let x = 0; x < 1926; x += r(10, 21)) {
    const y = surface(x), t = stagger(x, 31), drop = 7 + (20 * t + 9 * Math.sin(x / 19)) * (1 - .75 * Number(nearFoot(x)));
    let low = '', high = '', rim = '';
    for (let i = 0; i < 11; i++) {
      const a = r(-11, 11), b = a * .82 + r(-7, 4), h = drop * r(.58, 1.18);
      low += blade(a, 2, r(5, 11), -h - 6, b, '#112024');
      high += blade(a, 1, r(3, 7), -h, b, pick(['#395328','#38562e','#29422a','#4a652b']));
      rim += blade(a, 2, r(2, 6), -h * r(.21, .75), b, pick(['#65872d','#85a33f','#58772e']));
    }
    dark += at(x, y, low, slopes(x));
    green += at(x, y, high, slopes(x));
    tips += at(x, y, rim, slopes(x));
  }
  // Tiny opposing leaves and the deeper, interrupted groups of roots.
  for (const x of [55,104,178,306,373,562,593,782,829,911,975,999,1164,1292,1430,1538,1565,1776,1813]) {
    const y = surface(x);
    for (let j = 0; j < 3; j++) {
      const length = r(19, 54), lean = r(-11, 23);
      dark += at(x + j * 8, y + 8, spray(length, lean, 10, '#132626', 8), 180);
      green += at(x + j * 8, y + 9, spray(length * .91, lean, 8, '#3a592d', 8), 180);
    }
  }
  let grass = '';
  for (let x = 0; x < 1922; x += r(1.7, 5)) {
    const y = surface(x), t = stagger(x, 16);
    const h = (nearFoot(x) ? .21 : 1) * t * r(7, 20);
    grass += at(x, y, blade(0, 3, r(1, 3.4), h + 2, h * r(-.64, .94), pick(['#a2bc50','#759a34','#619238'])), slopes(x));
  }
  return undercut() + dark + green + tips + grass + L(edge, ink, 3.4)
    + L('M0 677H189L343 831H497M499 754H1344M1346 677H1920', '#d5e78b', 2.1);
}

// A wash of ink across the underside of the turf and a sparse scatter of
// clover leaves. Let the little curves die away into the soil.
function undercut() {
  let s = '';
  for (const [x, w, h] of [[18,65,22],[123,52,30],[351,59,24],[501,68,28],[594,122,13],[757,80,21],
    [879,69,17],[969,76,27],[1137,119,20],[1348,67,29],[1455,183,29],[1644,90,38],[1810,100,32]]) {
    const d = `M0 0H${w}Q${point(w * .86, .67 * h)} ${point(.71 * w, h * .62)}
      Q${point(.53 * w, h * 1.4)} ${point(.25 * w, h)}Q0 ${n(.78 * h)} 0 0Z`;
    s += at(x, surface(x) + 8, P(d, '#141920'));
  }
  for (const [x, w, count] of [[65,68,33],[168,44,19],[314,49,14],[462,42,24],[533,61,31],
    [790,106,60],[971,40,22],[1158,72,27],[1271,70,43],[1438,97,62],[1620,122,51],[1864,102,54]]) {
    for (let j = 0; j < count; j++) {
      const u = r(-.5, .5), X = x + u * w, a = r(2, 5), y = surface(X) + 8 + (1 - u * u * 4) * r(5, 24);
      const f = pick(['#507235','#365e32','#23462d','#324524']);
      s += at(X, y, E(0, 0, a * .7, a * 1.35, f, out(.9)), r(-55, 55));
    }
  }
  return s;
}

// Cropped sprays in the closest plane, wholly below the route.
function margins() {
  let s = '';
  for (const [x,y,h,lean,w] of [[0,998,253,42,73],[95,1097,245,-76,96],[103,1110,201,110,72],
    [269,1130,117,108,78],[1660,1160,221,131,105],[1850,1130,286,-137,91],[1918,1012,227,-58,89]]) {
    const col = '#0a131c';
    s += at(x,y,spray(h, lean, w, col, 11));
    for (let j = 0; j < 14; j++) {
      s += blade(x + r(-116, 108), y + 67, r(8, 34), h * r(.29, .87), lean * r(-.92, 1.2), col);
    }
  }
  return s;
}

export function ground() {
  seeded(8623);
  return { plants: field(), soil: earth(), lip: turf(), close: margins() };
}