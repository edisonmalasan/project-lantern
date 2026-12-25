// Draws the wireframes of "Ask Crumb" and measures Crumb's lines in the balloon.
//   node docs/sandbox/look/ask-crumb/make.mjs
// Uses Microsoft Edge once for each picture and once to measure. Shapes and places only: the figures and the land are stand-ins.
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const EDGE = process.env.EDGE || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const home = dirname(fileURLToPath(import.meta.url));
const words = readFileSync(join(home, '../../words-step-2.md'), 'utf8');
const lines = [...words.matchAll(/\| `((?:now|rumour|crumb)\.[\w.]+)` \| \*"(.*?)"\*/g)].map(m => ({ key: m[1], text: `"${m[2]}"` }));
const longest = lines.filter(q => /^(now|rumour)/.test(q.key)).sort((a, b) => b.text.length - a.text.length)[0];

const css = `
*{box-sizing:border-box} html{overflow:hidden} body{margin:0;width:1920px;height:1080px;position:relative;overflow:hidden;background:#cfdcd6;color:#efe8d8;font:500 30px/38px "Segoe UI",sans-serif}
svg.w{position:absolute;inset:0} .at{position:absolute}
.balloon{position:absolute;width:684px;padding:26px 32px 14px}
.balloon>svg,.half>svg{position:absolute;inset:0;width:100%;height:100%;overflow:visible;z-index:-1}
.balloon,.half{z-index:1}
.rule{height:1px;margin:16px 0 10px;background:linear-gradient(90deg,transparent,#7fa9ae 12%,#7fa9ae 88%,transparent)}
.row{height:46px;line-height:46px;padding-left:40px;position:relative;color:#9fb8bd}
.on{color:#efe8d8}
.on:before,.on:after{content:"";position:absolute;inset:3px 0;pointer-events:none;
 background:linear-gradient(#63e2ff,#63e2ff) 0 0/14px 2px,linear-gradient(#63e2ff,#63e2ff) 0 0/2px 14px,linear-gradient(#63e2ff,#63e2ff) 100% 0/14px 2px,linear-gradient(#63e2ff,#63e2ff) 100% 0/2px 14px,linear-gradient(#63e2ff,#63e2ff) 0 100%/14px 2px,linear-gradient(#63e2ff,#63e2ff) 0 100%/2px 14px,linear-gradient(#63e2ff,#63e2ff) 100% 100%/14px 2px,linear-gradient(#63e2ff,#63e2ff) 100% 100%/2px 14px;background-repeat:no-repeat}
.on:after{inset:17px auto auto 14px;width:11px;height:11px;background:#63e2ff;transform:rotate(45deg)}
.dots{position:absolute;right:16px;top:14px;display:flex;gap:10px} .dots i{width:16px;height:16px;border:2px solid #9fb8bd;border-radius:50%} .dots i.f{background:#efe8d8;border-color:#efe8d8}
.help{left:610px;top:1014px;width:700px;height:56px;line-height:56px;text-align:center;font-size:27px;background:#0b111bcc}
kbd{font:inherit;border:2px solid #9fb8bd;border-radius:6px;padding:0 10px;margin:0 8px 0 24px} .pad kbd{border-radius:20px}
.friend{left:48px;width:316px;height:62px;background:#0b111bb0;line-height:62px;padding-left:64px;font-size:27px}
.half{position:absolute;left:960px;top:0;width:960px;height:1080px;padding:30px 40px;font-size:27px;line-height:36px}
.grid{display:grid;grid-template-columns:repeat(8,1fr);gap:8px} .slot{height:52px;border:1px solid #4b7a82;position:relative;font-size:27px;line-height:50px;text-align:center;color:#9fb8bd}
.slot.on{border:0} .slot.on:after{display:none} .q{display:grid;grid-template-columns:300px 1fr;margin:12px 0} .q b{font-weight:500;color:#9fb8bd} .mute{color:#9fb8bd}
u{text-decoration-color:#4b7a82;text-underline-offset:6px;text-decoration-thickness:1px}`;

const ink = 'stroke="#0b111b" stroke-width="3" stroke-linejoin="round" stroke-linecap="round"';
const player = (x, y, colour, bag) => `<g transform="translate(${x} ${y})"><path d="M-17 -8 L-13 -62 Q0 -74 13 -62 L17 -8Z" fill="#26323d" ${ink}/><path d="M-19 -76 Q0 -132 5 -136 Q12 -108 19 -76 Q16 -56 0 -54 Q-16 -56 -19 -76Z" fill="${colour}" ${ink}/><path d="M-7 -80 l3 10 M7 -80 l-3 10" ${ink} fill="none"/><path d="M-8 -8V0M8 -8V0" ${ink}/>${bag ? '<g transform="translate(0 -168)"><path d="M-17 -4 L-13 17 H13 L17 -4Z" fill="#efe8d8" '+ink+'/><path d="M-17 -4 Q-9 -18 0 -4 Q9 -18 17 -4" fill="none" '+ink+'/></g>' : ''}</g>`;
const crumb = (x, y) => `<g transform="translate(${x} ${y})"><path d="M-22 -8 Q-26 -46 0 -48 Q26 -46 22 -8Z" fill="#efe8d8" ${ink}/><circle cy="-62" r="19" fill="#c9a77d" ${ink}/><path d="M-21 -70 Q-34 -98 -8 -100 Q22 -110 26 -84 Q26 -72 19 -70Z" fill="#efe8d8" ${ink}/><path d="M-9 -61v4M2 -61v4" ${ink}/><path d="M-10 -8V0M10 -8V0" ${ink}/></g>`;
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

const page = (body, zoom = 1) => `<!doctype html><meta charset="utf-8"><style>${css}</style><body style="zoom:${zoom}">${body}`;
const measure = page(`<pre id="out"></pre><script>
const lines=${JSON.stringify(lines)}, out=[];
for (const font of ['Segoe UI','Arial','Verdana']) for (const more of [1,4/3]) {
  let most=0, which='';
  for (const q of lines) { const e=document.createElement('div'); e.style.cssText='position:absolute;width:'+620/more+'px;font:500 30px/38px "'+font+'"'; e.textContent=q.text; document.body.append(e); const n=e.offsetHeight/38; if(n>most){most=n;which=q.key} e.remove(); }
  out.push(font+(more>1?', a third longer':'')+': at most '+most+' lines ('+which+')');
}
document.getElementById('out').textContent=out.join('\\n');</script>`);

const work = mkdtempSync(join(tmpdir(), 'lantern-ask-'));
const edge = (html, ...more) => {
  const file = join(work, 'page.html');
  writeFileSync(file, html);
  return execFileSync(EDGE, ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', `--user-data-dir=${join(work, 'edge')}`, '--force-device-scale-factor=1', ...more, pathToFileURL(file).href], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'], timeout: 90000 });
};
const shot = (name, w, h, html) => { edge(html, `--window-size=${w},${h}`, `--screenshot=${join(home, name)}`); console.log(name, `${w} x ${h}`); };
try {
  shot('balloon-1920.png', 1920, 1080, page(land() + friends + balloon(longest.text, 3, 3) + help(false)));
  shot('balloon-1280.png', 1280, 720, page(land() + friends + balloon(longest.text, 3, 3) + help(true), 2 / 3));
  shot('card-1920.png', 1920, 1080, page(land(560) + friends + card + help(false).replace('class="at help"', 'class="at help" style="left:130px"')));
  console.log(edge(measure, '--dump-dom').match(/<pre id="out">([^<]*)/)[1]);
} finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
