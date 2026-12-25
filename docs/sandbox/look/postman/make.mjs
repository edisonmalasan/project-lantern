// Draws the wireframes for the Lost Postman (ticket 2T) and measures how long his lines may be.
//   node docs/sandbox/look/postman/make.mjs
// Uses Microsoft Edge once for each picture and once to measure. Figures and land are stand-ins.
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { done, edge, ink, page, player, shot } from '../wire.mjs';

const home = dirname(fileURLToPath(import.meta.url));
// Only these two lines are proposals. A line from the Writer always wins.
const words = new Map([['help.letter_bat', 'Hit a letter back'], ['letter.friend', 'Do not hit the Postman.']]);
for (const row of readFileSync(join(home, '../../words-step-2.md'), 'utf8').split(/\r?\n/)) {
  const match = row.match(/^\| `([\w.]+)` \| ([^|]+) \|/);
  if (match) words.set(match[1], match[2]);
}
function line(key) {
  if (!words.has(key)) throw new Error('Missing words for ' + key);
  return words.get(key);
}
const WICK = '#ffcf5c', REED = '#53c88f', PALE = '#efe8d8', RED = '#f75869', G = 752;
const css = `<style>
.said{position:absolute;left:540px;top:110px;width:840px;height:40px;line-height:40px;text-align:center;font-size:27px;background:#0b111bd0}
.bar{position:absolute;left:540px;top:24px;width:840px;height:78px;background:#0b111bd0;padding:2px 16px 2px 96px;font-size:27px;line-height:37px} .bar svg{position:absolute;left:16px;top:8px}
.run{position:absolute;right:48px;top:966px;height:36px;line-height:36px;font-size:27px;display:flex;gap:12px;align-items:center;background:#0b111bb0;padding:0 12px}
.mark{position:absolute;display:flex;gap:12px;align-items:center;font-size:27px;line-height:34px;text-align:right}
.mark div{background:#0b111bd0;padding:0 10px}
.bar span{float:right}
.dim{background:#53647a}
.dim .hill{fill:#425466}
.dim .ground{fill:#26323d}
.over{position:absolute;transform:translateX(-50%);display:flex;gap:10px;align-items:center;font-size:27px;line-height:40px;background:#0b111bd0;padding:0 12px}
</style>`;
// The seal: the same small door on the letter, on its door, on the arrow and beside the friend's name.
const seal = (x, y, s = 1) => `<g transform="translate(${x} ${y}) scale(${s})"><path d="M-9 11 V-3 Q0 -15 9 -3 V11Z" fill="#26323d"/><circle cx="4" cy="3" r="2" fill="${PALE}"/></g>`;
const letter = (x, y, turn = 0, colour = PALE, plain) => `<g transform="translate(${x} ${y}) rotate(${turn})"><rect x="-22" y="-15" width="44" height="30" fill="${colour}" ${ink}/>${plain ? '<path d="M-22 -15L0 3L22 -15" fill="none" ' + ink + '/>' : seal(0, 2)}</g>`;
const sign = (left, size = 42) => { // the letter in its ring, as the bun
  const a = -Math.PI / 2 - left * 2 * Math.PI;
  return `<svg width="${size}" height="${size}" viewBox="0 0 36 36"><circle cx="18" cy="18" r="17" fill="#0b111b"/><path d="M18 3 A15 15 0 ${left > .5 ? 1 : 0} 0 ${18 + 15 * Math.cos(a)} ${18 + 15 * Math.sin(a)}" fill="none" stroke="${PALE}" stroke-width="3"/><rect x="8" y="11" width="20" height="14" fill="${PALE}"/><path d="M15 25v-6q3-4 6 0v6z" fill="#26323d"/></svg>`;
};
const postman = (x, y, arm = 'M-15 -90 L-44 -112') => `<g transform="translate(${x} ${y})"><path d="M-20 -8 Q-28 -70 -6 -98 L16 -92 Q24 -50 18 -8Z" fill="#53647a" ${ink}/><circle cx="-10" cy="-112" r="18" fill="#c9a77d" ${ink}/><path d="M-36 -118 H8 V-132 H-22Z" fill="#26323d" ${ink}/><path d="M-13 -116v5M-6 -116v5" ${ink}/><path d="M4 -66 H44 V-22 H4Z" fill="#a98a5e" ${ink}/><path d="${arm}" ${ink} stroke-width="8"/><path d="M-10 -8V0M10 -8V0" ${ink}/></g>`;
const lone = x => `<g transform="translate(${x} ${G})"><path d="M-77 0 V-180 Q0 -262 77 -180 V0Z" fill="#7b8b90" ${ink}/><path d="M-58 0 V-168 Q0 -232 58 -168 V0Z" fill="#a98a5e" ${ink}/><circle cx="38" cy="-90" r="6" fill="#0b111b"/>${seal(0, -130, 2.4).replace('#26323d', PALE).replace(`fill="${PALE}"/></g>`, 'fill="#a98a5e"/></g>')}</g>`;
const land = (figures, dim = true) => `<svg class="w ${dim ? 'dim' : ''}" viewBox="0 0 1920 1080"><path class="hill" d="M0 560 Q400 420 800 540 T1500 500 T1920 540 V1080 H0Z" fill="#b5c8c1"/><path class="ground" d="M-9 ${G}H1929V1090H-9Z" fill="#53615f" stroke="#0b111b" stroke-width="4"/>${figures}</svg>`;
const friends = (names, carrier) => names.map((name, i) => `<div class="at friend" style="top:${240 + i * 70}px">${name}</div>${name === carrier ? `<div class="at" style="left:370px;top:${250 + i * 70}px">${sign(41 / 45)}</div>` : ''}`).join('');
const help = (key, text, pad) => `<div class="at help ${pad ? 'pad' : ''}">${key ? `<kbd>${key}</kbd>` : ''}${text}</div>`;
const night = players => `<div class="bar"><svg width="62" height="62" viewBox="0 0 62 62"><circle cx="31" cy="31" r="28" fill="none" stroke="${PALE}" stroke-width="3"/><path d="M12 34 Q31 8 50 34Z M31 34V48" fill="none" stroke="${PALE}" stroke-width="3"/></svg>${line('night.lost_things').toUpperCase()}<br><span>${line('night.tickets').replace('{number}', 14)}</span>${line('night.pairs').replace('{number}', 12).replace('{need}', 10 + 10 * players)}</div>`;
const said = text => `<div class="said">${text}</div>`;
// What stands at the edge: a shape of its own for each kind, never the colour alone.
const SHAPE = {
  friend: `<circle cx="36" cy="36" r="33" fill="#26323d" ${ink}/><path d="M36 14 Q24 38 36 54 Q48 38 36 14Z" fill="${REED}"/>`,
  ping: `<circle cx="36" cy="36" r="33" fill="#26323d" ${ink}/><circle cx="36" cy="36" r="27" fill="none" stroke="${PALE}" stroke-width="3"/><circle cx="36" cy="36" r="17" fill="none" stroke="${PALE}" stroke-width="3"/>`,
  door: `<path d="M8 68 V26 Q36 -8 64 26 V68Z" fill="${PALE}" ${ink}/>${seal(36, 40, 2.2)}`,
  chest: `<path d="M5 8 L25 14 L47 8 L67 14 V64 L47 58 L25 64 L5 58Z" fill="${PALE}" ${ink}/><path d="M25 14V64M47 8V58" stroke="#9fa89f" stroke-width="2"/><path d="M20 34 Q36 22 52 34 V50 H20Z M20 38H52 M36 38v6" fill="none" stroke="#26323d" stroke-width="4"/>`,
};
const mark = (kind, y, ...lines) => `<div class="mark" style="right:24px;top:${y - 36}px"><div>${lines.join('<br>')}</div><svg width="72" height="72" viewBox="0 0 72 72"><g transform="translate(0 6) scale(.83)">${SHAPE[kind]}</g><path d="M56 21 L70 36 L56 51Z" fill="${kind === 'friend' ? REED : PALE}" ${ink}/></svg></div>`;
const over = (x, y, inner) => `<div class="over" style="left:${x}px;top:${y}px">${inner}</div>`;

const at = (x, colour) => player(x, G, colour);
const trail = (x, y, turn, colour) => `<path transform="translate(${x} ${y}) rotate(${turn})" d="M32 -8H92M32 8H72" stroke="${colour}" stroke-width="5"/>`;
const bat = css + land(at(760, WICK) + `<path d="M800 610 Q870 660 806 730" fill="none" stroke="${PALE}" stroke-width="10"/>` + postman(1454, G)
  + letter(795, 492, 15, RED, true) + trail(795, 492, 15, RED) + letter(945, 668, 0, PALE, true) + trail(945, 668, 180, PALE))
  + night(2) + friends(['Reed']) + help('Left mouse', line('help.letter_bat'));
const dropped = css + land(letter(930, 734, -8) + at(840, WICK) + postman(1550, G)) + night(2) + friends(['Reed'])
  + over(930, 560, `${sign(.65, 36)}16 Blocks <svg width="34" height="24" viewBox="0 0 34 24"><path d="M2 12H30M20 3L31 12L20 21" fill="none" stroke="${PALE}" stroke-width="4"/></svg>`) + help('D-pad up', line('help.letter_take'), true);
const follows = x => `<g transform="translate(${x} 0) scale(-1 1)">${postman(0, G)}</g>`;
const carried = css + land(at(900, WICK) + letter(934, 700, 10) + follows(620)) + night(2) + friends(['Reed']) + mark('door', 690, '16 Blocks')
  + `<div class="run">${sign(43 / 45, 36)}43</div>` + help('', line('help.letter_door'));
const friend = css + land(lone(1500) + at(1180, REED) + letter(1214, 700, 10) + follows(1010) + at(720, WICK))
  + night(4) + friends(['Reed', 'Tallow', 'Glim'], 'Reed') + said(line('letter.friend'));
const chest = css + land(at(960, WICK), false) + friends(['Reed']) + mark('friend', 440, 'Reed', '31 Blocks') + mark('chest', 560, '84 Blocks') + mark('ping', 680, 'Here', '22 Blocks') + said(line('letter.named'));
// The same fold and clasp when the chest comes into view, in the sixth picture.
const found = `<g transform="translate(200 ${G})"><path d="M-56 0V-62Q0 -96 56 -62V0Z" fill="#a98a5e" ${ink}/><path d="M-56 -44H56M0 -44v16" ${ink}/><g transform="translate(-36 -164)">${SHAPE.chest}</g></g>`;
const gulp = x => `<path d="M${x - 60} ${G} Q${x - 70} ${G - 100} ${x} ${G - 104} Q${x + 70} ${G - 100} ${x + 60} ${G}Z" fill="#8fb8a2" ${ink}/><path d="M${x - 16} ${G - 62}v8M${x + 6} ${G - 62}v8" ${ink}/>`;
const tag = (x, y, mine) => `<g transform="translate(${x} ${y})"><path d="M0 14V30" ${ink}/><path d="M-26 -4 L-14 -14 H30 V16 H-14 L-26 6Z" fill="${mine ? PALE : '#26323d'}" stroke="${mine ? '#0b111b' : PALE}" stroke-width="3"/><path d="M-6 -4H22${mine ? "M-6 6H22" : ""}" stroke="${mine ? '#26323d' : PALE}" stroke-width="3"/></g>`;
const address = css + land(`<path d="M1010 ${G}V440H1090V${G}Z" fill="#53615f" ${ink}/>` + at(620, WICK) + at(420, REED) + gulp(1330) + tag(1330, 616, true) + gulp(1640) + tag(1640, 616, false)
  + `<path d="M660 690 H814 L930 400 H1130 L1290 680" fill="none" stroke="#26323d" stroke-width="4" stroke-dasharray="4 14"/>` + letter(1190, 505, 60, PALE, true) + found, false) + friends(['Reed']);

const places = [
  ['Line under the bar', 816, ['letter.friend', 'letter.thanks', 'letter.back', 'letter.named'].map(line)],
  ['Help line', 676, ['help.letter_door', 'refuse.letter_named', 'refuse.letter_none'].map(line)],
  ['Help line beside its button', 520, ['help.letter_bat', 'help.letter_take', 'help.letter_read'].map(line)],
  ['Lower right', 348, ['+ 1 ' + line('item.returned_post'), '+ 4 ' + line('item.stamp'), '+ 1 ' + line('item.map_letter'), line('quest.reward_owed')]],
];
const measure = page(`<pre id="out"></pre><script>
const out=[];
for (const [place,width,texts] of ${JSON.stringify(places)}) for (const font of ['Segoe UI','Arial','Verdana']) for (const more of [1,4/3]) {
  let most=0, which='';
  for (const t of texts) { const e=document.createElement('div'); e.style.cssText='position:absolute;width:'+width/more+'px;font:500 27px/36px "'+font+'"'; e.textContent=t; document.body.append(e); const n=e.offsetHeight/36; e.remove(); if(n>most){most=n;which=t} }
  out.push(place+' | '+font+(more>1?' and a third':'')+' | '+most+' | '+which);
}
document.getElementById('out').textContent=out.join('\\n');</script>`);

try {
  for (const [file, body] of Object.entries({ bat, carried, chest })) shot(join(home, file + '-1920.png'), 1920, 1080, page(body));
  for (const [file, body] of Object.entries({ dropped, friend, address })) shot(join(home, file + '-1280.png'), 1280, 720, page(body, 2 / 3));
  const result = edge(measure, '--dump-dom').match(/<pre id="out">([^<]*)/)[1];
  console.log(result);
  if (result.split('\n').some(row => row.split(' | ')[2] !== '1')) throw new Error('A line no longer fits');
} finally { done(); }
