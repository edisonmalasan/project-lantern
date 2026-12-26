// The scene SwingOwn with the masks: Wick, the Host, strikes the Clapper while Reed swings on a thread from the hook behind them. Drawn from the drawings, not by the game's code: no Unity, no dotnet.
//   node docs/design-system/tools/swing-own.mjs          pictures/swing-own.png: the scene, the same moment close by with today's arm and with the new one, and one whole swing. Needs Edge, once
//   node docs/design-system/tools/swing-own.mjs check    how much of the thread is hidden behind the player's own body, for all four and 13 directions of the hook
// Places and moment are those of SwingOwn in tools/look/Scenes.cs. The layers are the game's: fire -20, thread 4 (ThreadLook), body with mask 5.
import { execFileSync } from 'node:child_process';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { drawn } from './drawn.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url), [Mask, Bell, World, Art, Motion] = ['mask-art', 'bell-art', 'world-art', 'lantern-art', 'mask-motion'].map(q => load(join(home, `art/${q}.js`)));
const SCALE = .8, RAD = Math.PI / 180, SWING = Mask.POSE.swing;

/** The new pose. to: where the hook is, seen from the shoulder: 0 down, 90 ahead, 180 up, 270 behind. The arm is a little bent, so that it never looks like a stick. */
export const aimed = to => ({ ...SWING, arms: [[to - 10, to + 8], SWING.arms[1]] });
const today = () => SWING;
/** Everything of one swinging player: x, y are the feet and hook its place, both 100 to a Block, down is positive. */
function swinging(who, poseOf, x, y, hook, time) {
  const s = Mask.handsOf(who, SWING).shoulder, to = Math.atan2(hook[0] - (x + s[0] * SCALE), hook[1] - (y - s[1] * SCALE)) / RAD, pose = poseOf((to + 360) % 360), o = { who, pose, x, y, scale: SCALE, time }, [hx, hy] = Mask.handIn(o);
  return Mask.spirit({ ...o, only: 'flame' }) + Bell.thread(hx, hy, ...hook, { time }) + Mask.spirit({ ...o, only: 'body' }) + Mask.spirit({ ...o, only: 'mask' });
}

function check() {
  const W = 360, H = 360, FOOT = [180, 250], at = Array.from({ length: 13 }, (_, i) => 90 + i * 15), MOST = 15; let bad = 0; // In the units of the drawing.
  /** How long the thread runs behind the body and the mask after it has left the hand. */
  const hidden = (who, poseOf, to) => { const pose = poseOf(to), q = drawn(Mask.player({ who, pose, only: 'body', glow: 0 }) + Mask.player({ who, pose, only: 'mask', glow: 0 }), W, H, { x: FOOT[0], y: FOOT[1], scale: 1 }), [hx, hy] = Mask.handAt(who, pose), s = Mask.handsOf(who, SWING).shoulder, hook = [s[0] + Math.sin(to * RAD) * 450, -s[1] + Math.cos(to * RAD) * 450], L = Math.hypot(hook[0] - hx, hook[1] - hy); let n = 0; for (let d = 11; d < Math.min(L, 170); d++) { const x = Math.floor(FOOT[0] + hx + (hook[0] - hx) * d / L), y = Math.floor(FOOT[1] + hy + (hook[1] - hy) * d / L); if (x >= 0 && y >= 0 && x < W && y < H && q.p[(y * W + x) * 4 + 3] > .5) n++; } return n; };
  console.log('hook at'.padEnd(20), at.map(a => String(a).padStart(4)).join('')); for (const who of ['wick', 'reed', 'glim', 'tallow']) for (const [name, pose] of [['today', today], ['new', aimed]]) { const l = at.map(a => hidden(who, pose, a)), most = Math.max(...l); console.log((who + ', ' + name).padEnd(20), l.map(v => String(v).padStart(4)).join(''), '  worst', most, ' mean', (l.reduce((a, b) => a + b) / l.length).toFixed(1)); if (pose === aimed && most > MOST) { bad++; console.log('WRONG: the thread runs back behind', who); } }
  if (bad) process.exitCode = 1; else console.log(`ok: never more than ${MOST} units, which is ${(MOST * SCALE / 100).toFixed(2)} of a Block: the rim of a cape or a mask`);
}

function picture() {
  const hook = [-800, -610], angle = .967, reed = [hook[0] + Math.sin(angle) * 360, -(600 - Math.cos(angle) * 360) + 18], [l, t, w, h] = [-1395, -1300, 2490, 1400];
  const room = World.backdrop(l, t, l + w, t + h) + World.rail(l, l + w, -1200) + [-800, 800].map(x => World.hook(x, -610, { chain: -1190 })).join('') + World.ledge(-800, -260, 400, 40) + World.ledge(800, -260, 400, 40) + World.floor(l, l + w, 0, 100);
  const bell = World.chain(0, -1165, -886, 13, Art.C.ink) + World.trolley(0, -1200) + Bell.bell({ x: 0, y: -640, awake: true }), strike = new Motion.MaskPuppet('wick'); strike.act('upswing'); for (let i = 0; i < 6; i++) strike.update(1 / 60, 0, 0);
  const wick = Mask.spirit({ who: 'wick', pose: strike.pose, x: 50, y: -300, scale: SCALE, time: .6 }) + Bell.slash(62, -372, -90, Art.WHO.wick.colour, 1, .9) + Bell.spark(20, -435, 54, Art.C.thread);
  const one = pose => swinging('reed', pose, ...reed, hook, .6), box = (x, y, wide, high, view, art, say) => `<svg style="position:absolute;left:${x}px;top:${y}px" width="${wide}" height="${high}" viewBox="${view}" preserveAspectRatio="xMidYMid slice">${art}</svg><div style="position:absolute;left:${x + 16}px;top:${y + high - 38}px;font:20px Segoe UI,sans-serif;color:#f3ead2;text-shadow:0 0 6px #000,0 0 3px #000">${say}</div>`;
  const use = '<use href="#room"/>', near = `${reed[0] - 300} ${reed[1] - 290} 480 336`, arc = [-68, -36, 0, 36, 68].map(a => swinging('reed', aimed, hook[0] + Math.sin(a * RAD) * 400, hook[1] + Math.cos(a * RAD) * 400 + 80, hook, .3)).join('');
  const body = box(0, 0, 1920, 1080, `${l} ${t} ${w} ${h}`, `<defs><g id="room">${room}</g></defs>${use}${bell}${one(aimed)}${wick}`, 'SwingOwn with the masks, on the screen of the Host. Drawn outside Unity') + box(0, 1084, 598, 420, near, use + one(today), 'Today: the arm stays ahead') + box(602, 1084, 598, 420, near, use + one(aimed), 'New: the free arm points at the hook') + box(1204, 1084, 716, 420, '-1330 -700 1060 622', use + arc, 'One swing to the right, five moments');
  const work = mkdtempSync(join(tmpdir(), 'swing-own-')), page = join(work, 'page.html'), out = join(home, 'pictures/swing-own.png'); writeFileSync(page, `<!doctype html><meta charset="utf-8"><body style="margin:0;background:#0b111b;overflow:hidden">${body}`);
  try { execFileSync(process.env.EDGE || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', `--user-data-dir=${join(work, 'edge')}`, '--force-device-scale-factor=1', '--window-size=1920,1504', '--virtual-time-budget=2000', `--screenshot=${out}`, pathToFileURL(page).href], { stdio: 'ignore', timeout: 90000 }); console.log(out); } finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
}
if (process.argv[2] === 'check') check(); else picture();
