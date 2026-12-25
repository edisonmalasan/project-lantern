// What the wireframes of the screens share: the look of a card, stand-in figures, and Microsoft Edge for drawing and measuring.
import { execFileSync } from 'node:child_process';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';

const EDGE = process.env.EDGE || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
export const css = `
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

export const ink = 'stroke="#0b111b" stroke-width="3" stroke-linejoin="round" stroke-linecap="round"';
export const player = (x, y, colour, bag) => `<g transform="translate(${x} ${y})"><path d="M-17 -8 L-13 -62 Q0 -74 13 -62 L17 -8Z" fill="#26323d" ${ink}/><path d="M-19 -76 Q0 -132 5 -136 Q12 -108 19 -76 Q16 -56 0 -54 Q-16 -56 -19 -76Z" fill="${colour}" ${ink}/><path d="M-7 -80 l3 10 M7 -80 l-3 10" ${ink} fill="none"/><path d="M-8 -8V0M8 -8V0" ${ink}/>${bag ? '<g transform="translate(0 -168)"><path d="M-17 -4 L-13 17 H13 L17 -4Z" fill="#efe8d8" '+ink+'/><path d="M-17 -4 Q-9 -18 0 -4 Q9 -18 17 -4" fill="none" '+ink+'/></g>' : ''}</g>`;
export const crumb = (x, y) => `<g transform="translate(${x} ${y})"><path d="M-22 -8 Q-26 -46 0 -48 Q26 -46 22 -8Z" fill="#efe8d8" ${ink}/><circle cy="-62" r="19" fill="#c9a77d" ${ink}/><path d="M-21 -70 Q-34 -98 -8 -100 Q22 -110 26 -84 Q26 -72 19 -70Z" fill="#efe8d8" ${ink}/><path d="M-9 -61v4M2 -61v4" ${ink}/><path d="M-10 -8V0M10 -8V0" ${ink}/></g>`;
export const page = (body, zoom = 1) => `<!doctype html><meta charset="utf-8"><style>${css}</style><body style="zoom:${zoom}">${body}`;

const work = mkdtempSync(join(tmpdir(), 'lantern-wire-'));
export const edge = (html, ...more) => {
  const file = join(work, 'page.html');
  writeFileSync(file, html);
  return execFileSync(EDGE, ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', `--user-data-dir=${join(work, 'edge')}`, '--force-device-scale-factor=1', ...more, pathToFileURL(file).href], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'], timeout: 90000 });
};
export const shot = (file, w, h, html) => { edge(html, `--window-size=${w},${h}`, `--screenshot=${file}`); console.log(file.split(/[\\/]/).pop(), `${w} x ${h}`); };
export const done = () => rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 });
