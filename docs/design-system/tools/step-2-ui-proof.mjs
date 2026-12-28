// node docs/design-system/tools/step-2-ui-proof.mjs
// One contact sheet, assembled from the shipped rectangles. Only Windows adds the labels.
import { unlinkSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, lay, move } from './painted.mjs';
import { writePng } from './sheet.mjs';
import { real } from './drawn.mjs';
import { write } from '../../sandbox/look/words.mjs';
import { readUI, rooms, paints, walls, deep, sky } from './step-2-ui-check.mjs';

const { take } = readUI();
const page = new Picture(1536, 1048), words = [];
const ink = '#0b111b', light = '#efe8d8', quiet = '#a5bfc3', gold = '#ddc68e', line = '#36505c';
function box(x, y, w, h, colour) {
  const c = [...real(colour), 1];
  for (let v = y; v < y+h; v++) for (let u = x; u < x+w; u++) page.p.set(c, (v * page.w + u) * 4);
}
function label(x, y, text, size = 19, colour = light, centre = false) {
  words.push([x,y,text,size,colour,centre]);
}
function icon(name, x, y, size, mode = 'colour') {
  const q = take(name, size);
  if (mode !== 'colour') for (let i = 0; i < q.p.length; i += 4) {
    const grey = .2126*q.p[i] + .7152*q.p[i+1] + .0722*q.p[i+2];
    const a = mode === 'mask' ? +(q.p[i+3] >= .5) : q.p[i+3];
    q.p.set(mode === 'mask' ? [a,a,a,a] : [grey,grey,grey,a], i);
  }
  lay(page, q, move(Math.round(x - size/2), Math.round(y - size/2)));
}
const title = s => s[0].toUpperCase() + s.slice(1);
box(0,0,page.w,page.h,'#080e17');

// 632 by 470. The two hints start 332 down, with 138 pixels reserved for four lines.
const left = 36, top = 84;
label(left,25,'Door card',30);
label(left+427,35,'1920 × 1080     /     48 px',17,quiet);
box(left,top,632,470,deep);
box(left,top,632,3,'#72a59f');
label(left+20,top+10,'Not a room yet',36);
label(left+518,top+16,'6 of 8',30,gold);
box(left+24,top+67,584,1,line);
rooms.forEach((room,i) => {
  const x = left + 97 + 146 * (i%4), y = top + 76 + 126 * Math.floor(i/4);
  const missing = i === 3 || i === 4;
  icon('room-' + room + (missing ? '-missing' : ''), x, y+24, 48);
  label(x,y+48,title(room),27,light,true);
  label(x,y+80,['yes','yes','yes','missing','open!','yes','48','yes'][i],27,missing ? gold : quiet,true);
});
box(left+24,top+328,584,1,line);
label(left+20,top+353,'Something is open: 6 to the left, 3 up.',27);
label(left+20,top+394,'A chair is missing. Any kind will do.',27);

// A blind shape test. The silhouettes use the same threshold as checkShapes.
const right = 700;
label(right,25,'Full and missing',30);
label(1300,35,'1280 × 720     /     32 px',17,quiet);
box(right,top,800,470,deep);
box(right,top,800,3,'#72a59f');
const column = i => right + 162 + 84*i;
rooms.forEach((name,i) => label(column(i),top+22,title(name),19,light,true));
for (const [i, [name, mode, colour]] of [
  ['Sky','colour',sky], ['Greyscale','grey','#192129'], ['Shape only','mask',ink]
].entries()) {
  const y = top+62+i*136;
  box(right,y,800,136,colour);
  label(right+15,y+55,name,18,i ? quiet : ink);
  for (const [j, suffix] of ['', '-missing'].entries())
    rooms.forEach((room,k) => icon('room-'+room+suffix, column(k), y+39+58*j, 32, mode));
}

// Reference and small cuts side by side. The card supplies paint numbers and labels separately.
label(left,585,"Peg's paint",30);
label(616,595,'56 px   /   37 px',17,quiet);
box(left,642,720,370,deep);
paints.forEach((c,i) => {
  const x = left + 60 + (i%6)*120, y = 694 + 118*Math.floor(i/6);
  icon('paint-'+c.number, x-21, y, 56);
  icon('paint-'+c.number, x+28, y, 37);
  label(x,y+32,c.number + '   ' + c.name,17,light,true);
});
for (const y of [765,883]) box(left+16,y,688,1,line);
label(410,921,'The first twelve colours,',19,quiet);
label(410,949,'then Chalk, Ash and Soot.',19,quiet);

label(788,585,'Back walls',30);
label(1360,595,'56 px   /   37 px',17,quiet);
box(788,642,712,157,deep);
walls.forEach((wall,i) => {
  const x = 877 + i * 178;
  icon('wall-'+wall, x-23, 700, 56);
  icon('wall-'+wall, x+31, 700, 37);
  label(x,740,title(wall),22,light,true);
});
label(788,825,'Event face',30);
label(1360,835,'78 px   /   52 px',17,quiet);
box(788,881,712,131,deep);
icon('event-umbrella',855,946,78);
label(920,905,'The Night of Lost Things',29);
label(920,948,'12 of 20 pairs',27,quiet);
label(1205,948,'Tickets 14',27,quiet);
box(1369,881,131,131,sky);
icon('event-umbrella',1434,946,52);

const out = fileURLToPath(new URL('../pictures/step-2-ui.png', import.meta.url)), plain = out + '.raw.png';
writePng(plain, page.bytes());
try { write(plain, out, words); } finally { unlinkSync(plain); }
