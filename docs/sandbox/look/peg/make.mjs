// Draws the wireframes for Peg (ticket 2J) and measures the longest lines in their places.
//   node docs/sandbox/look/peg/make.mjs
// Uses Microsoft Edge once for each picture and once to measure. Shapes and places only: the figures and the land are stand-ins.
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { crumb, done, edge, ink, page, player, shot } from '../wire.mjs';

const home = dirname(fileURLToPath(import.meta.url));
const words = readFileSync(join(home, '../../words-step-2.md'), 'utf8');
const say = (key, put = {}) => {
  const found = words.match(new RegExp('\\| `' + key.replaceAll('.', '\\.') + '` \\| (.*?) \\|'));
  if (!found) throw new Error('No words for ' + key);
  return found[1].replace(/^\*(.*)\*$/, '$1').replace(/\{(\w+)\}/g, (_, name) => put[name] ?? _);
};
const WICK = '#ffcf5c', REED = '#53c88f', TALLOW = '#f7f1d0', GLIM = '#4b78fc';

const css = `<style>
.words{position:absolute;width:684px;padding:24px 32px;z-index:1} .words>svg.f{position:absolute;inset:0;width:100%;height:100%;overflow:visible;z-index:-1}
.words p{margin:0} .words p+p{margin-top:8px}
.run{position:absolute;height:36px;line-height:36px;font-size:27px;display:flex;gap:12px;align-items:center;justify-content:flex-end;background:#0b111bb0;padding:2px 12px}
.said{position:absolute;left:540px;top:110px;width:840px;height:40px;line-height:40px;text-align:center;font-size:27px;background:#0b111bb0}
.shop{display:grid;grid-template-columns:1fr 1fr;gap:0 36px} .shop .row{display:flex;justify-content:space-between;padding-right:16px}
.patch{display:inline-block;width:26px;height:26px;border:2px solid #0b111b;margin-left:6px}
</style>`;
const bun = (left, size = 36, cold) => { // left: how much of the ring is left, 0 to 1
  const a = -Math.PI / 2 - left * 2 * Math.PI, r = 15, x = 18 + r * Math.cos(a), y = 18 + r * Math.sin(a);
  return `<svg width="${size}" height="${size}" viewBox="0 0 36 36"><circle cx="18" cy="18" r="17" fill="#0b111b"/><path d="M18 3 A15 15 0 ${left > .5 ? 1 : 0} 0 ${x} ${y}" fill="none" stroke="#efe8d8" stroke-width="3"/><path d="M8 23 Q8 13 18 13 Q28 13 28 23Z" fill="#c9a77d"/><path d="M14 18l3 3M20 17l3 3" stroke="#0b111b" stroke-width="2"/></svg>`;
};
const run = (inner, left = 1500, right = 1872, up = 0) => `<div class="run" style="right:${1920 - right}px;top:${966 - up * 40}px">${inner}</div>`;
const peg = (x, y) => `<g transform="translate(${x} ${y})"><path d="M-18 -8 L-15 -62 H15 L18 -8Z" fill="#a98a5e" ${ink}/><path d="M-14 -34H14M0 -62V-8" ${ink} stroke-width="2"/><rect x="-14" y="-96" width="28" height="32" rx="5" fill="#c9a77d" ${ink}/><path d="M-8 -82v4M3 -82v4" ${ink}/><path d="M18 -48 L36 -58 M30 -70 L44 -50" ${ink}/><path d="M-8 -8V0M8 -8V0" ${ink}/></g>`;
const land = (figures, shift = 0) => `<svg class="w" viewBox="0 0 1920 1080"><path d="M0 560 Q400 420 800 540 T1500 500 T1920 540 V1080 H0Z" fill="#b5c8c1"/><g transform="translate(${-shift} 0)"><path d="M-60 752 H2900 V1080 H-60Z" fill="#53615f"/><path d="M-60 752 H2900" stroke="#0b111b" stroke-width="4"/>${figures}</g></svg>`;
const friends = (names, carrier) => names.map((name, i) => `<div class="at friend" style="top:${240 + i * 70}px">${name}</div>${name === carrier ? `<div class="at" style="left:370px;top:${250 + i * 70}px">${bun(.4, 42)}</div>` : ''}`).join('');
const help = (key, text, pad, left = 610) => `<div class="at help ${pad ? 'pad' : ''}" style="left:${left}px"><kbd>${key}</kbd>${text}</div>`;

// Words alone: nothing to choose, so nothing to close, and the player goes on playing.
const alone = (middle, ...lines) => `<div class="words" style="left:${middle - 342}px;bottom:522px"><svg class="f" viewBox="0 0 684 220" preserveAspectRatio="none"><path vector-effect="non-scaling-stroke" d="M10 5 Q340 -4 676 7 Q684 110 677 214 Q350 222 7 216 Q0 110 10 5Z" fill="#111c28" fill-opacity=".96" stroke="#0b111b" stroke-width="3"/></svg>
<svg style="position:absolute;left:320px;bottom:-72px;width:44px;height:76px" viewBox="0 0 44 76"><path d="M4 2 Q18 30 22 73 Q26 30 40 2" fill="#111c28" stroke="#0b111b" stroke-width="3"/></svg>${lines.map(q => `<p>${q}</p>`).join('')}</div>`;

const four = player(1040, 752, WICK) + crumb(1192, 752) + player(1500, 752, TALLOW) + player(760, 752, GLIM) + player(1660, 752, REED);
const take = pad => css + land(four) + friends(['Reed', 'Tallow', 'Glim']) + alone(1192, say('quest.bun.ask'), say('quest.bun.right', { number: 50 })) + run(bun(.99) + '5:00') + help(pad ? 'D-pad up' : 'E', say('help.talk', { resident: 'Crumb' }), pad);
const friend = css + land(player(960, 752, WICK) + peg(1240, 752) + player(1090, 752, REED)) + friends(['Reed', 'Tallow', 'Glim'], 'Reed') + help('D-pad up', say('help.talk', { resident: 'Peg' }), true);
const given = css + land(player(1040, 752, WICK) + peg(1192, 752) + player(1500, 752, TALLOW)) + friends(['Reed', 'Tallow', 'Glim']) + alone(1192, say('quest.bun.done'))
  + run('From Crumb', 1500, 1872, 2) + run('+ 2 Rest potion', 1500, 1872, 1) + run('+ 60 coins');
const told = css + land(player(960, 752, TALLOW) + player(1240, 752, GLIM)) + friends(['Wick', 'Reed', 'Glim']) + `<div class="said">${say('quest.door.all', { name: 'Wick' })}</div>`
  + run('From Peg', 1500, 1872, 2) + run('+ 3 Pot of paint' + ['#b1c55c', '#3c94c5', '#8b6a4b'].map(c => `<i class="patch" style="background:${c}"></i>`).join(''), 1500, 1872, 1) + run('+ 60 coins');
const frame = `<path d="M1186 440 H1720 V752 H1640 V520 H1266 V598 H1186Z" fill="#53615f" ${ink}/><rect x="1190" y="600" width="72" height="150" fill="none" stroke="#efe8d8" stroke-width="4" stroke-dasharray="18 9"/><path d="M1180 594 l14 -14 M1258 594 l14 -14" stroke="#efe8d8" stroke-width="4"/>`;
const door = css + land(frame + player(1060, 752, WICK) + `<rect x="1080" y="690" width="24" height="50" fill="#a98a5e" ${ink}/>` + peg(1440, 752)) + friends(['Reed', 'Tallow', 'Glim']) + help('RT', say('help.door_frame'), true);
const rows = [['Door', 12], ['Table', 40], ['Chair', 40], ['Chest', 40], ['Bed', 60]];
const shop = pad => css + land(player(1040, 752, WICK) + peg(1192, 752) + player(1300, 752, REED, true), 640) + friends(['Reed', 'Tallow', 'Glim'], 'Tallow')
  + `<div class="half"><svg viewBox="0 0 960 1080"><path d="M0 0H960V1080H0Q-7 540 0 0Z" fill="#111c28" stroke="#0b111b" stroke-width="3"/></svg>
<div style="display:flex;justify-content:space-between;line-height:44px"><span style="font-size:36px">Peg</span><span>${say('shop.coins', { number: 52 })}</span></div><div class="rule" style="margin:14px 0 18px"></div>
<div class="shop"><div>${rows.map(([name, price], i) => `<div class="row ${i === 1 ? 'on' : ''}"><span>${name}</span><span>${price}</span></div>`).join('')}</div>
<div><div style="font-size:36px;line-height:46px">Table</div><div>For a room that feels like home.</div><div class="mute" style="margin:14px 0 22px">${say('for.have', { number: 2 })}</div><div class="row" style="justify-content:flex-start;gap:24px;color:#efe8d8"><span>${say('shop.buy')}</span><span>${say('shop.price', { number: 40 })}</span></div></div></div>
<div class="rule" style="margin:24px 0 14px"></div><div class="mute">${say('refuse.peg_buys_nothing')}</div></div>` + run(say('shop.just_sold') + ' <svg width="36" height="36" viewBox="0 0 36 36"><path d="M18 3 A15 15 0 1 0 31 25" fill="none" stroke="#efe8d8" stroke-width="3"/></svg>42', 564, 936)
  + (pad ? help('A', 'Choose', true, 130).replace('</div>', '<kbd>B</kbd>Close</div>') : help('Enter', 'Choose', false, 130).replace('</div>', '<kbd>Esc</kbd>Close</div>'));

const name = 'Wwwwwwwwwwwwwwww', deep = { number: 50 };
const places = [
  ['Words alone, two sentences', 620, 30, 38, ['ask', 'where', 'cold'].map(q => [say('quest.bun.' + q), say('quest.bun.right', deep)])],
  ['Words alone, one sentence', 620, 30, 38, ['quest.bun.where', 'quest.bun.out', 'quest.bun.cold_peg', 'quest.bun.done', 'quest.bun.thanks', 'quest.door.ask', 'quest.door.where', 'quest.door.done'].map(q => [say(q)])],
  ['Line under the bar, a name of 16 broad letters', 816, 27, 36, ['quest.bun.all', 'quest.door.all'].map(q => [say(q, { name })])],
  ['Help line beside its button', 560, 27, 36, [[say('help.bun')], [say('help.door_frame')], [say('help.talk', { resident: 'Crumb' })]]],
  ['Lower right, the reward as the ticket has it', 348, 27, 36, [[say('quest.reward', { resident: 'Peg', item: 'Pot of paint, Kite Blue', number: 1 })], [say('quest.reward', { resident: 'Crumb', item: 'Rest potion', number: 2 })], [say('quest.reward_coins', { resident: 'Crumb', number: 60 })]]],
  ['Lower right, the reward in short', 348, 27, 36, [['From Crumb'], ['+ 2 Rest potion'], ['+ 3 Pot of paint'], ['+ 60 coins']]],
  ['Foot of the shop, chest', 880, 27, 36, [[say('refuse.peg_buys_nothing')], [say('refuse.bun_chest')]]],
  ['Foot of the card in the bag', 880, 27, 36, [['For Peg. It stays warm for 5 minutes.', say('quest.bun.right', deep)]]],
];
const measure = page(`<pre id="out"></pre><script>
const out=[];
for (const [place,width,size,high,texts] of ${JSON.stringify(places)}) for (const font of ['Segoe UI','Arial','Verdana']) for (const more of [1,4/3]) {
  let most=0, which='';
  for (const parts of texts) { let n=0; for (const t of parts) { const e=document.createElement('div'); e.style.cssText='position:absolute;width:'+width/more+'px;font:500 '+size+'px/'+high+'px "'+font+'"'; e.textContent=t; document.body.append(e); n+=e.offsetHeight/high; e.remove(); } if(n>most){most=n;which=parts.join(' + ')} }
  out.push(place+' | '+font+(more>1?' and a third':'')+' | '+most+' | '+which);
}
document.getElementById('out').textContent=out.join('\\n');</script>`);

try {
  for (const [file, body] of Object.entries({ 'bun-taken': take, shop })) {
    shot(join(home, file + '-1920.png'), 1920, 1080, page(body(false)));
    shot(join(home, file + '-1280.png'), 1280, 720, page(body(true), 2 / 3));
  }
  shot(join(home, 'bun-friend-1280.png'), 1280, 720, page(friend, 2 / 3));
  shot(join(home, 'bun-given-1920.png'), 1920, 1080, page(given));
  shot(join(home, 'door-told-1920.png'), 1920, 1080, page(told));
  shot(join(home, 'door-1280.png'), 1280, 720, page(door, 2 / 3));
  console.log(edge(measure, '--dump-dom').match(/<pre id="out">([^<]*)/)[1]);
} finally { done(); }
