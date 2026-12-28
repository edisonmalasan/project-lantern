// node docs/design-system/tools/step-2-ui.mjs
// Draw at twice the reference sizes. Text, selection frames and counts belong to the screen.
import { writeFileSync } from 'node:fs';
import { P, E, L, out, drawn } from './drawn.mjs';
import { Picture } from './painted.mjs';
import { writePng } from './sheet.mjs';
import { rooms, walls, paints, checkUI } from './step-2-ui-check.mjs';

const ink = '#0b111b', ivory = '#efe8d8', brass = '#d1b675', wood = '#b48d60', oak = '#70533a';
const sea = '#55978d', dark = '#31565b', steel = '#b4cdd0', slate = '#65848b';
const shape = (d, colour, w = 2.5) => P(d, colour, out(w));
const rim = (d, colour, w) => L(d, ink, w+3.6) + L(d, colour, w);
const dot = (x,y,r,c) => E(x,y,r,r,c);
// The gaps are chosen by hand so the handle, rungs, roof corners and other clues survive at 32 px.
const broken = d => rim(d, '#c4d6d4', 2.6);
const checks = {
  door: [
    shape('M12 42V17C12 0 36 0 36 17V42Z', wood)
    + shape('M16 41V18C16 6 32 6 32 18V41Z', sea, 2)
    + P('M17 40V35Q26 34 31 18V40Z', dark)
    + L('M16 21H20M16 33H20', ink, 2.5)
    + E(28,28,3,3,brass,out(1.4))
    + shape('M8 44L10 40H38L40 44Z', brass, 2),
    broken('M12 29V17Q12 9 20 6M29 6Q36 9 36 17V21M36 31V35M29 42H39M19 42H9M12 38V37')
    + E(29,27,3,3,ivory,out(1.8))
  ],
  light: [
    rim('M6 11L10 15M24 5V7M38 15L42 11M5 25H8M40 25H43', brass, 2.4)
    + shape('M22 32C8 27 19 18 18 13L22 16Q26 14 28 9C28 16 38 24 27 32Z', '#dec175', 2)
    + P('M24 30Q18 26 25 20Q29 24 24 30Z', ivory)
    + shape('M10 30Q24 27 38 30Q37 37 29 38L31 42H17L19 38Q11 37 10 30Z', sea)
    + L('M13 31H35', steel, 2.5),
    broken('M6 12L10 16M38 16L42 12M24 4V7M16 25Q16 20 20 15M28 13Q34 20 31 25M9 31L15 37M21 42H29M34 37L39 31M20 31H28')
  ],
  table: [
    shape('M12 22H19L15 40H8ZM29 22H36L40 40H33Z', wood)
    + shape('M14 29H34V33H14Z', oak, 1.8)
    + shape('M5 14L11 9H37L43 14V22H5Z', wood)
    + P('M6 15L12 10H36L42 15Z', '#dbbd8b')
    + L('M6 16H42', oak, 1.6)
    + dot(12,19,1.4,ink) + dot(36,19,1.4,ink),
    broken('M5 21V14L11 10H19M28 10H37L43 14V21M13 21H35M12 29L9 40H15M36 29L39 40H33M20 32H28')
  ],
  chair: [
    shape('M9 7Q15 4 23 7L24 16H18L19 25H36Q40 28 38 32H34L36 42H30L27 32H19L17 42H11L13 30Z', wood)
    + shape('M12 23Q22 21 37 23L40 29H13Z', sea, 2)
    + L('M14 24H35', steel, 1.8) + L('M12 9L21 9', brass, 2.6),
    broken('M10 15L9 7H22L23 14M18 16V22M11 24L13 32L11 42H16M26 23H36L39 30H32M21 31H25M33 37L35 42H30')
  ],
  walls: [
    // A closed perimeter and a real hole. No filling the middle with the card colour.
    rim('M9 21V40H39V21', steel, 5)
    + rim('M35 16V8', slate, 5)
    + rim('M6 22L24 7L42 22', sea, 5.5)
    + L('M9 30H11M37 31H39M22 39V42', dark, 2),
    broken('M5 22L14 15M20 10L24 7L31 13M37 17L43 22M9 24V31M9 38V41H19M29 41H39V35M39 27V24')
  ],
  back: [
    shape('M4 10H34V19H44V29H34V38H4V29H14V19H4Z', slate)
    + P('M5 11H19V18H5ZM15 20H29V28H15ZM20 30H33V37H20Z', steel)
    + L('M10 19H34M14 29H35M19 11V18M29 19V29M19 30V37', ink, 2.3),
    broken('M5 18V10H14M23 10H34V14M37 19H43V29H37M34 35V38H23M14 38H5V30M14 26V19H20M28 19V29H22')
  ],
  size: [
    // A carpenter's diagonal rule with a pointed end at each limit.
    shape('M5 43L7 29L10 32L31 11L28 8L43 5L40 20L37 17L16 38L19 41Z', brass)
    + L('M13 29L16 32M19 23L21 25M25 17L28 20', ink, 2)
    + L('M15 35L34 16', ivory, 1.5),
    broken('M6 31L5 43L17 41M31 7L43 5L41 17M11 28L17 22M24 15L29 10M19 36L25 30M32 23L37 18')
  ],
  safe: [
    shape('M24 4Q33 8 44 7C43 24 39 34 24 44C9 34 5 24 4 7Q15 8 24 4Z', sea)
    + P('M24 7Q32 10 41 10Q39 30 24 41Z', dark)
    + rim('M14 23L21 30L34 16', ivory, 3.6),
    broken('M6 17L5 8H13M21 6L24 5L29 7M37 8H43L42 18M39 26Q37 32 32 36M26 41L24 43L18 38M11 32L7 25')
  ]
};

// A folded seam on each scallop, a brass ferrule and a crook. No clock marks on the step 2 face.
const umbrella = E(39,39,36,36,'#18333f',out(3)) + E(39,39,33,33,'none','stroke="'+brass+'" stroke-width="1.8"')
  + rim('M39 12V57C39 68 25 67 25 58', brass, 4)
  + shape('M11 40Q15 18 39 16Q63 18 67 40Q57 33 51 42Q39 34 27 42Q21 33 11 40Z', sea, 2.6)
  + P('M13 37Q19 20 38 18Q29 22 26 39Q21 33 13 37Z', '#87c5b8')
  + P('M41 18Q60 22 65 37Q57 33 52 39Q50 25 41 18Z', dark)
  + L('M27 40Q28 24 39 17Q50 24 51 40',ink,1.8)
  + P('M33 33Q35 23 39 21L37 33Z', '#b6d6c6');

// Peg's marks, in the order on the paint card. Keep a broad area of the actual paint on every patch.
const marks = {
  1: 'M14 24Q21 16 28 23Q35 30 42 23M14 34Q21 26 28 33Q35 40 42 33',
  2: 'M14 37L28 17M27 37L41 17',
  3: [[18,28],[28,28],[38,28]],
  4: 'M15 23H42M14 33H41M25 15L20 41M36 15L31 41',
  5: 'M22 16V40M34 16V40',
  6: [[20,28,5.5],[36,28,5.5]],
  7: 'M13 23L20 33L27 23M29 23L36 33L43 23',
  8: 'M15 23H41M15 33H41',
  9: [[22,22],[22,34],[34,22],[34,34]],
  10: 'M14 22L24 34M14 34L24 22M32 22L42 34M32 34L42 22',
  11: 'M12 28H24M18 22V34M32 28H44M38 22V34',
  12: 'M13 33L20 23L27 33M29 33L36 23L43 33',
  25: 'M18 18H38V38H18Z',
  26: 'M20 31L24 20M32 31L36 20',
  27: 'M17 39L39 17'
};
function patch({number, colour}) {
  const mark = marks[number], pen = [12,27].includes(number) ? ivory : ink;
  const symbol = typeof mark === 'string' ? L(mark, pen, number === 26 ? 5 : 3.6)
    : mark.map(([x,y,r]) => r ? E(x,y,r,r,'none','stroke="'+pen+'" stroke-width="3"') : dot(x,y,3.3,pen)).join('');
  return shape('M6 10L12 5H47L51 11V43L45 51H10L5 46Z', colour, 3)
    + L('M8 20V11L13 7H36M31 49H44L49 43V34', number === 27 ? steel : '#e7dfcb', 2)
    + symbol + (number === 27 ? dot(19,19,3,pen) + dot(37,37,3,pen) : '');
}

const frame = 'M5 5H51V51H5Z';
const swatches = {
  stone: shape(frame, dark)
    + shape('M6 7H23L26 19L16 28L6 25Z', steel, 2)
    + shape('M26 7H49V20L41 24L29 19Z', slate, 2)
    + shape('M18 30L28 21L40 26L37 38L21 40Z', '#99a9ad', 2)
    + shape('M6 28L16 31L20 49H6ZM42 26L50 23V49H42L39 38Z', '#849ca5', 2)
    + L('M10 11H19M25 30L29 26L35 28', ivory, 2),
  timber: shape(frame, wood)
    + P('M20 6H35V50H20ZM7 40L13 11L11 30ZM40 39L46 10L44 29Z', oak)
    + L('M20 6V50M36 6V50', ink, 2.5) + L('M9 8H16M23 8H32M39 8H47', brass, 2.5)
    + E(28,31,3.5,6,wood,out(1.8)) + dot(13,42,1.9,ink) + dot(43,42,1.9,ink),
  brick: shape(frame, '#976755')
    + P('M7 7H25V18H7ZM17 22H38V34H17ZM28 37H49V49H28Z','#c38e73')
    + L('M6 20H50M6 35H50M26 6V19M16 20V34M39 20V35M27 35V50', ink, 2.6)
    + L('M9 9H21M20 24H34M31 39H46', '#dbc3a6', 2),
  glass: shape(frame, '#619da7')
    + P('M7 37L37 7H48L7 48ZM19 49L49 19V25L25 49Z', '#cde5dc')
    + rim('M27 7V49M7 27H49', slate, 2.5)
    + L('M9 18V9H17M47 38V47H39', ivory, 2.4)
};

// A 4 px BC7 block never straddles two cuts. Leave 8 px between their boxes.
const atlas = new Picture(896, 576), parts = [];
function put(name, x, y, size, drawing) {
  const width = size * 2;
  const q = drawn(drawing, width * 3, width * 3, { scale: 6 }).smaller(0, 0, width, width, 1/3);
  for (let row = 0; row < width; row++)
    atlas.p.set(q.p.subarray(row * width * 4, (row + 1) * width * 4), ((y + row) * atlas.w + x) * 4);
  parts.push({ name, x, y, width, height: width, hingeX: size, hingeY: size });
}
for (const [state, suffix] of ['', '-missing'].entries())
  rooms.forEach((name,i) => put('room-' + name + suffix, 8 + 104*i, 8 + 104*state, 48, checks[name][state]));
paints.forEach((c,i) => put('paint-' + c.number, 8 + i%6 * 120, 216 + Math.floor(i/6)*120, 56, patch(c)));
walls.forEach((name,i) => put('wall-' + name, 368 + i*120, 456, 56, swatches[name]));
put('event-umbrella', 728, 216, 78, umbrella);

const file = ext => new URL('../art/first-world/step-2-ui.' + ext, import.meta.url);
writePng(file('png'), atlas.bytes());
writeFileSync(file('json'), JSON.stringify({
  name: 'step-2-ui', pixelsPerUnit: 112, width: atlas.w, height: atlas.h, parts
}, null, 1) + '\n');
checkUI();
