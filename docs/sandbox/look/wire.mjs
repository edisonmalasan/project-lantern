// What the wireframes of the screens share: the look of a card, stand-in figures, and Microsoft Edge for drawing and measuring.
import { execFileSync } from 'node:child_process';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const load = createRequire(import.meta.url);
const artDir = join(dirname(fileURLToPath(import.meta.url)), '../../design-system/art');
const Mask = load(join(artDir, 'mask-art.js'));
const Hud = load(join(artDir, 'hud.js'))();
export const hudPart = name => Hud.find(part => part.name === name).art;
const WHO = ['wick', 'reed', 'tallow', 'glim'];
const BY_COLOUR = {
  '#ffcf5c': 'wick', '#ffda72': 'wick',
  '#53c88f': 'reed', '#8fe6c0': 'reed',
  '#f7f1d0': 'tallow', '#f8ebc8': 'tallow',
  '#4b78fc': 'glim', '#98bbff': 'glim'
};
export const whoOf = v => {
  if (typeof v === 'number') return WHO[v] ?? 'wick';
  const k = String(v).toLowerCase();
  return WHO.includes(k) ? k : (BY_COLOUR[k] ?? 'wick');
};
const SIGNS = Object.fromEntries(WHO.map(who => [who, hudPart('sign-' + who)]));
export const LIGHT = Object.fromEntries(WHO.map(who => [who, Mask.TONE[who].flame[1]]));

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
.friend>svg{position:absolute;left:14px;top:12px}
.half{position:absolute;left:960px;top:0;width:960px;height:1080px;padding:30px 40px;font-size:27px;line-height:36px}
.grid{display:grid;grid-template-columns:repeat(8,1fr);gap:8px} .slot{height:52px;border:1px solid #4b7a82;position:relative;font-size:27px;line-height:50px;text-align:center;color:#9fb8bd}
.slot.on{border:0} .slot.on:after{display:none} .q{display:grid;grid-template-columns:300px 1fr;margin:12px 0} .q b{font-weight:500;color:#9fb8bd} .mute{color:#9fb8bd}
u{text-decoration-color:#4b7a82;text-underline-offset:6px;text-decoration-thickness:1px}`;

export const ink = 'stroke="#0b111b" stroke-width="3" stroke-linejoin="round" stroke-linecap="round"';
export const badge = (who, x = 0, y = 0, size = 32) =>
  `<g transform="translate(${x} ${y}) scale(${size / 32})">${SIGNS[whoOf(who)]}</g>`;
export const badgeSvg = (who, size = 38) =>
  `<svg width="${size}" height="${size}" viewBox="-16 -16 32 32">${SIGNS[whoOf(who)]}</svg>`;
export const figure = (who, x, y, s = 1, { glow = 0, weapon = null, pose = 'idle', flip = false } = {}) =>
  Mask.spirit({ who: whoOf(who), x, y, scale: 0.72 * s, glow, weapon, pose, flip });
export const ghost = (who, x, y, s = 1) =>
  Mask.floating({ who: whoOf(who), x, y: y - 48 * s, scale: 0.72 * s });
export const player = (x, y, colour, bag) =>
  figure(colour, x, y, 1) + (bag ? `<g transform="translate(${x} ${y - 186})"><path d="M-17 -4 L-13 17 H13 L17 -4Z" fill="#efe8d8" ${ink}/><path d="M-17 -4 Q-9 -18 0 -4 Q9 -18 17 -4" fill="none" ${ink}/></g>` : '');
export const friendRow = (name, top) =>
  `<div class="at friend" style="top:${top}px">${badgeSvg(name, 38)}${name}</div>`;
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
