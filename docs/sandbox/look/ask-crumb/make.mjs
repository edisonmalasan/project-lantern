// Draws the wireframes of "Ask Crumb" and measures Crumb's lines in the balloon.
//   node docs/sandbox/look/ask-crumb/make.mjs
// Uses Microsoft Edge once for each picture and once to measure. Shapes and places only: the figures and the land are stand-ins.
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { crumb, done, edge, page, player, shot } from '../wire.mjs';

const home = dirname(fileURLToPath(import.meta.url));
const words = readFileSync(join(home, '../../words-step-2.md'), 'utf8');
const lines = [...words.matchAll(/\| `((?:now|rumour|crumb)\.[\w.]+)` \| \*"(.*?)"\*/g)].map(m => ({ key: m[1], text: `"${m[2]}"` }));
const longest = lines.filter(q => /^(now|rumour)/.test(q.key)).sort((a, b) => b.text.length - a.text.length)[0];

const land = (shift = 0) => `<svg class="w" viewBox="0 0 1920 1080"><path d="M0 560 Q400 420 800 540 T1500 500 T1920 540 V1080 H0Z" fill="#b5c8c1"/><g transform="translate(${-shift} 0)"><path d="M-60 752 H2900 V1080 H-60Z" fill="#53615f"/><path d="M-60 752 H2900" stroke="#0b111b" stroke-width="4"/>
${player(1040, 752, '#ffcf5c')}${crumb(1192, 752)}${player(1300, 752, '#53c88f', true)}${player(1500, 752, '#f7f1d0')}${player(760, 752, '#4b78fc')}</g></svg>`;
const friends = ['Reed', 'Tallow', 'Glim'].map((name, i) => `<div class="at friend" style="top:${240 + i * 70}px">${name}</div>`).join('');
const help = pad => pad
  ? '<div class="at help pad"><kbd>A</kbd>Choose<kbd>B</kbd>Close</div>'
  : '<div class="at help"><kbd>Enter</kbd>Choose<kbd>Esc</kbd>Close</div>';

// The tail is long, so that the open bag over a friend beside Crumb stays in view.
// The upper edge grows, the lower one stays: so the rows never move under the finger.
const balloon = (text, dots, of) => `<div class="balloon" style="left:850px;bottom:522px"><svg viewBox="0 0 684 340" preserveAspectRatio="none"><path vector-effect="non-scaling-stroke" d="M10 5 Q340 -4 676 7 Q686 170 677 334 Q350 344 7 336 Q-3 170 10 5Z" fill="#111c28" fill-opacity=".96" stroke="#0b111b" stroke-width="3"/></svg>
<svg style="inset:auto auto -72px 320px;width:44px;height:76px;z-index:0" viewBox="0 0 44 76"><path d="M4 2 Q18 30 22 73 Q26 30 40 2" fill="#111c28" stroke="#0b111b" stroke-width="3"/></svg>
<div class="say">${text}</div><div class="rule"></div><div class="row">Shop</div><div class="row">What is this for?</div><div class="row on">What now?<span class="dots">${Array.from({ length: of }, (_, i) => `<i class="${i === dots - 1 ? 'f' : ''}"></i>`).join('')}</span></div><div class="row">Carry the bun to Peg</div></div>`;

const slots = ['Tool', 'Hand', 'Bow', 'Ston', 'Hamr', 'Lamp', '', '', 'Can', 'Ston', 'Butn', 'Wing', 'Bras', 'Bell', 'Oil', 'Felt', ...Array(32).fill('')];
const card = `<div class="half"><svg viewBox="0 0 960 1080"><path d="M0 0H960V1080H0Q-7 540 0 0Z" fill="#111c28" stroke="#0b111b" stroke-width="3"/></svg>
<div style="font-size:36px;line-height:44px;margin-bottom:12px">Which thing?</div>
<div class="grid">${slots.map((s, i) => `<div class="slot${i === 10 ? ' on' : ''}" ${i === 7 ? 'style="margin-bottom:10px"' : ''}>${s}</div>`).join('')}</div><div class="rule" style="margin:20px 0 14px"></div>
<div style="display:flex;justify-content:space-between"><span style="font-size:36px">Button</span><span>You have 21</span></div><div class="mute" style="text-align:right">In your bag: 17 &nbsp; In chests near you: 4</div>
<div class="q"><b>You make from it</b><span><u>Bed</u></span></div><div class="q"><b>You can swap it for</b><span><u>Paper wing</u> · <u>Scrap</u> · <u>Felt</u></span></div><div class="q"><b>Somebody wants it</b><span>Crumb: 3 coins each</span></div><div class="q"><b>It comes from</b><span>Button Thief, often<br>Chests you find</span></div><div class="rule"></div><div class="mute">And one thing you do not know yet.</div></div>`;

const measure = page(`<pre id="out"></pre><script>
const lines=${JSON.stringify(lines)}, out=[];
for (const font of ['Segoe UI','Arial','Verdana']) for (const more of [1,4/3]) {
  let most=0, which='';
  for (const q of lines) { const e=document.createElement('div'); e.style.cssText='position:absolute;width:'+620/more+'px;font:500 30px/38px "'+font+'"'; e.textContent=q.text; document.body.append(e); const n=e.offsetHeight/38; if(n>most){most=n;which=q.key} e.remove(); }
  out.push(font+(more>1?', a third longer':'')+': at most '+most+' lines ('+which+')');
}
document.getElementById('out').textContent=out.join('\\n');</script>`);

try {
  shot(join(home, 'balloon-1920.png'), 1920, 1080, page(land() + friends + balloon(longest.text, 3, 3) + help(false)));
  shot(join(home, 'balloon-1280.png'), 1280, 720, page(land() + friends + balloon(longest.text, 3, 3) + help(true), 2 / 3));
  shot(join(home, 'card-1920.png'), 1920, 1080, page(land(560) + friends + card + help(false).replace('class="at help"', 'class="at help" style="left:130px"')));
  console.log(edge(measure, '--dump-dom').match(/<pre id="out">([^<]*)/)[1]);
} finally { done(); }
