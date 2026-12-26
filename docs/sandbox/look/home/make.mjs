// Draws the wireframes for Nobody Home (ticket 2L) and measures the longest lines in their places.
//   node docs/sandbox/look/home/make.mjs
// Uses Microsoft Edge once for each picture and once to measure. Shapes and places only: figures, house and land are stand-ins.
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { badgeSvg, done, edge, friendRow, ghost as sharedGhost, ink, page, player, shot } from '../wire.mjs';

const home = dirname(fileURLToPath(import.meta.url));
const words = [1, 2].map(step => readFileSync(join(home, `../../words-step-${step}.md`), 'utf8')).join('\n');
const say = (key, put = {}) => {
  const found = words.match(new RegExp('`' + key.replaceAll('.', '\\.') + '` \\| (.*?) \\|'));
  if (!found) throw new Error('No words for ' + key);
  return found[1].replace(/\{(\w+)\}/g, (_, name) => put[name] ?? _);
};
const WICK = '#ffcf5c', REED = '#53c88f', TALLOW = '#f7f1d0', GLIM = '#4b78fc', PALE = '#fff3cf';

// One Block is 1080 / 14 pixels. The room's inside is columns 2 to 17, rows 0 to 7, and stands between all displays.
const B = 1080 / 14, X = c => 270 + c * B, Y = r => 840 - r * B;
const box = (c, r, w, h, look) => `<rect x="${X(c)}" y="${Y(r + h)}" width="${w * B}" height="${h * B}" ${look}/>`;

const css = `<style>
.said{position:absolute;left:540px;top:110px;width:840px;height:40px;line-height:40px;text-align:center;font-size:27px;background:#0b111bd0}
.bar{position:absolute;left:540px;top:24px;width:840px;height:78px;background:#0b111bd0;padding:4px 16px;font-size:27px;line-height:36px}
.bar .h{height:20px;border:2px solid #efe8d8;margin-top:4px} .bar .h i{display:block;height:100%;background:#efe8d8}
.bar .s{position:absolute;right:12px;top:4px}
.run{position:absolute;right:48px;height:36px;line-height:36px;font-size:27px;background:#0b111bb0;padding:0 12px}
.you{position:absolute;left:48px;top:48px;width:446px;height:128px;background:#0b111bb0;font-size:27px;line-height:36px;padding:12px 20px;display:flex;align-items:center;gap:16px}
.quick{position:absolute;left:48px;top:1014px;width:550px;height:56px;display:flex;gap:6px} .quick i{width:56px;height:56px;background:#0b111bcc;border:1px solid #4b7a82} .quick i.in{border:3px solid #efe8d8}
</style>`;
// The three signs of what the house likes: full when its kind has counted.
const SIGNS = ['M12 4 L20 14 L16 26 H8 L4 14Z', 'M2 10 H28 M6 10 V26 M24 10 V26', 'M6 3 V26 M6 15 H21 V26'];
const signs = counted => `<svg class="s" width="126" height="34" viewBox="0 0 126 34">${SIGNS.map((d, i) => `<path transform="translate(${4 + i * 42} 2)" d="${d}" fill="${counted[i] && !i ? '#efe8d8' : 'none'}" stroke="${counted[i] ? '#efe8d8' : '#7fa9ae'}" stroke-width="${counted[i] ? 5 : 2}" ${counted[i] ? '' : 'stroke-dasharray="4 4"'}/>`).join('')}</svg>`;
const bar = (share, counted) => `<div class="bar">${say('home.name')}${counted ? signs(counted) : ''}<div class="h"><i style="width:${share * 100}%"></i></div></div>`;
const said = key => `<div class="said">${say(key)}</div>`;
const friends = names => names.map((name, i) => friendRow(name, 240 + i * 70)).join('');
const always = names => `<div class="you">${badgeSvg('wick', 52)}<span>Wick (you)</span></div>${friends(names)}<div class="quick">${Array.from({ length: 8 }, (_, i) => `<i class="${i === 1 ? 'in' : ''}"></i>`).join('')}</div>`;
const help = (key, text, pad) => `<div class="at help ${pad ? 'pad' : ''}"><kbd>${key}</kbd>${text}</div>`;
const run = (text, up) => `<div class="run" style="top:${966 - up * 40}px">${text}</div>`;

const wood = `fill="#4a4640" ${ink}`, thing = `fill="#a98a5e" ${ink}`;
const hook = c => `<circle cx="${X(c + .5)}" cy="${Y(5.5)}" r="17" fill="none" stroke="#63e2ff" stroke-width="6"/>`;
const stove = open => box(4, 0, 2, 2, `fill="#26323d" ${ink}`) + box(5.12, .12, .76, .76, open ? `fill="${PALE}" stroke="#63e2ff" stroke-width="6"` : `fill="#39434d" ${ink}`);
const house = (inner, { shut = true, open = false, set = 0 } = {}) => `<svg class="w" viewBox="0 0 1920 1080"><path d="M0 560 Q400 420 800 540 T1500 500 T1920 540 V1080 H0Z" fill="#b5c8c1"/><path d="M0 840H1920V1080H0Z" fill="#53615f"/>
${box(2, 0, 16, 8, 'fill="#8e9a93"')}${box(0, 8, 20, 2, wood)}${box(0, -2, 20, 2, wood)}${box(0, 3, 2, 5, wood)}${box(18, 3, 2, 5, wood)}${hook(6)}${hook(13)}${stove(open)}
${set === null ? '' : `<g opacity=".95">${box(set, 0, 1, 1.6, thing)}${box(set + 1, 0, 2, 2, thing)}${box(set + 3, 0, 1, 1.6, thing)}</g>`}
${shut ? [0, 18].map(c => box(c, 0, 2, 3, `fill="#6b645a" ${ink}`) + [1, 2].map(r => `<path d="M${X(c)} ${Y(r)}h${2 * B}" ${ink}/>`).join('')).join('') : ''}${inner}</svg>`;
const lamp = c => `<path d="M${X(c + .5)} ${Y(0)}V${Y(.5)}" ${ink}/><path transform="translate(${X(c + .5) - 21} ${Y(1)}) scale(1.75)" d="${SIGNS[0]}" fill="${PALE}" ${ink}/>`;
const table = c => box(c, .7, 2, .2, thing) + `<path d="M${X(c + .25)} ${Y(0)}V${Y(.7)}M${X(c + 1.75)} ${Y(0)}V${Y(.7)}" ${ink}/>`;
const chair = c => `<path d="M${X(c + .2)} ${Y(1.1)}V${Y(0)}M${X(c + .2)} ${Y(.5)}H${X(c + .8)}V${Y(0)}" stroke="#a98a5e" stroke-width="12" fill="none"/>`;
// The light on the floor reaches as far as somebody guards: 2 Blocks to each side of the thing's middle.
const glow = (middle, wide, high) => `<rect x="${X(middle - 2)}" y="${Y(.14)}" width="${4 * B}" height="${.14 * B}" fill="${PALE}"/><path d="M${X(middle - 2)} ${Y(0)}V${Y(.45)}M${X(middle + 2)} ${Y(0)}V${Y(.45)}" stroke="${PALE}" stroke-width="5"/><rect x="${X(middle - wide / 2) - 12}" y="${Y(high) - 12}" width="${wide * B + 24}" height="${high * B + 12}" rx="14" fill="${PALE}" fill-opacity=".5" stroke="${PALE}" stroke-width="4"/>`;
const at = (c, r, colour) => player(X(c), Y(r), colour);
const ghost = (c, r, colour) => sharedGhost(colour, X(c), Y(r));

const three = ['Reed', 'Tallow', 'Glim'];
const shuts = css + house(at(4.8, 0, WICK) + at(8, 0, REED)) + always(['Reed']) + bar(1) + said('home.start');
const moving = css + house(glow(10, 2, .9) + lamp(8) + table(9) + chair(11) + at(10.9, 0, WICK) + at(6.6, 0, REED) + ghost(12.4, 1.8, TALLOW) + at(16, 2, GLIM), { set: 14 }) + always(three) + bar(.62, [true, false, false]) + said('home.likes_light') + help('D-pad up', say('help.sit'), true);
const shadow = c => box(c, 0, 2, 2, 'fill="none" stroke="#d8475a" stroke-width="5" stroke-dasharray="14 8"') + box(c, 0, 2, .16, 'fill="#d8475a"') + box(c, 6, 2, 2, thing);
const fetch = css + house(lamp(8) + shadow(12) + `<path d="M${X(9.8)} ${Y(1)}L${X(5.9)} ${Y(.5)}" stroke="#63e2ff" stroke-width="5"/>` + at(9.8, 0, WICK) + at(6.7, 0, REED), { set: null, open: true }) + always(['Reed']) + bar(.34, [true, false, false]);
const outside = css + house(at(15.2, 0, REED) + at(7, 0, TALLOW) + `<g transform="translate(${X(20.7) - X(0)} 0)">${player(X(0), Y(0), WICK)}</g><path d="M${X(20.2)} ${Y(1.9)}h-60m20 -14l-20 14l20 14" stroke="#efe8d8" stroke-width="5" fill="none"/>`) + always(['Reed', 'Tallow']) + `<div class="at help pad">${say('help.home_in')}</div>`;
const mark = (door, lintel) => [box(door, 0, 1, 2, DASH), box(lintel, 2, 2, 1, DASH)].join('');
const DASH = 'fill="none" stroke="#efe8d8" stroke-width="4" stroke-dasharray="18 9"';
const won = css + house(lamp(8) + table(9) + chair(11) + mark(1, 0) + mark(18, 18) + at(18.5, 0, WICK) + at(13, 0, REED), { shut: false, set: null }) + always(['Reed']) + said('home.wait') + run('+ ' + 12 + ' ' + say('item.house_nail'), 1) + run('+ 1 ' + say('item.latchkey'), 0);

const lines = ['start', 'likes_light', 'likes_table', 'likes_chair', 'tipped', 'won', 'wait', 'yours', 'again', 'lost.quarter', 'lost.half', 'lost.most'].map(k => say('home.' + k));
const places = [
  ['Line under the bar', 816, lines],
  ['Name beside the three signs', 660, [say('home.name')]],
  ['Help line, no button', 676, [say('help.home_in'), say('refuse.home'), say('refuse.protected.wall')]],
  ['Help line beside its button', 560, [say('help.sit')]],
  ['Lower right', 348, ['+ 12 ' + say('item.house_nail'), '+ 1 ' + say('item.latchkey'), say('quest.reward_owed')]],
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
  const big = { 'door-shuts': shuts, fetch, won }, small = { 'moving-in': moving, outside };
  for (const [file, body] of Object.entries(big)) shot(join(home, file + '-1920.png'), 1920, 1080, page(body));
  for (const [file, body] of Object.entries(small)) shot(join(home, file + '-1280.png'), 1280, 720, page(body, 2 / 3));
  console.log(edge(measure, '--dump-dom').match(/<pre id="out">([^<]*)/)[1]);
} finally { done(); }
