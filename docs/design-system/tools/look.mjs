// Shows what the game's own code draws, without starting Unity: the real BellLook, SpiritFigure and SpiritLook place the
// real pictures from Resources, and this paints them the way Unity mixes light. The scenes are in look/Scenes.cs.
//   node docs/design-system/tools/look.mjs <folder> [scene…] [--boxes]
// --boxes also draws the boxes that hurt. With or without it, it says how much of the edge of each is covered by a danger.
// It is for looking, not proof: Unity's own effects, the camera and the network are not in it.
import { writeFileSync, readFileSync, mkdtempSync, mkdirSync, rmSync, readdirSync, existsSync, statSync } from 'node:fs';
import { createRequire } from 'node:module';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { dirname, join, resolve } from 'node:path';
import { tmpdir } from 'node:os';
import { draw, readPng, writePng, toLinear, fromLinear } from './sheet.mjs';

const here = dirname(fileURLToPath(import.meta.url)), home = join(here, '..'), load = createRequire(import.meta.url);
const lantern = join(home, '../../game/Assets/Lantern'), code = join(lantern, 'Runtime'), resources = join(lantern, 'Resources');
const sdk = join(process.env.UNITY_DATA || 'C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data', 'DotNetSdk');
const newest = (...path) => join(sdk, ...path, readdirSync(join(sdk, ...path)).filter(n => /^\d/.test(n)).sort((a, b) => a.localeCompare(b, 'en', { numeric: true })).pop());
if (!process.argv[2]) { console.log('Say where to write: node docs/design-system/tools/look.mjs <folder> [scene…]'); process.exit(1); }
const out = resolve(process.argv[2]), scenes = process.argv.slice(3).filter(a => a !== '--boxes'), boxes = process.argv.includes('--boxes');
mkdirSync(out, { recursive: true });

// The game's code that draws, and what it only calculates with.
const real = ['Boss/BellLook.cs', 'Boss/BellLook.Attacks.cs', 'Boss/BellPattern.cs', 'Boss/BellSettings.cs', 'Combat/CombatSettings.cs', 'Combat/HitFlash.cs',
  'Figure/PictureSheet.cs', 'Figure/PlainShapes.cs', 'Figure/SpiritPictures.cs', 'Figure/SpiritRig.cs', 'Figure/SpiritMotion.cs', 'Figure/SpiritFigure.cs', 'SpiritLook.cs'].map(f => join(code, f));
const work = mkdtempSync(join(tmpdir(), 'lantern-look-'));
let shows;
try {
  const refs = join(newest('packs', 'Microsoft.NETCore.App.Ref'), 'ref'), lib = join(refs, readdirSync(refs)[0]), dll = join(work, 'look.dll');
  const mine = readdirSync(join(here, 'look')).filter(f => f.endsWith('.cs')).map(f => join(here, 'look', f));
  try {
    execFileSync(join(sdk, 'dotnet.exe'), [join(newest('sdk'), 'Roslyn/bincore/csc.dll'), '-nologo', '-langversion:10', '-optimize', '-nowarn:0067,0649,0414,0169,8632,0108,0660,0661', `-out:${dll}`, ...readdirSync(lib).filter(f => f.endsWith('.dll')).map(f => '-r:' + join(lib, f)), ...mine, ...real], { stdio: 'pipe' });
  } catch (e) { console.log(String(e.stdout)); process.exit(1); }
  writeFileSync(join(work, 'look.runtimeconfig.json'), JSON.stringify({ runtimeOptions: { framework: { name: 'Microsoft.NETCore.App', version: readdirSync(join(sdk, 'shared/Microsoft.NETCore.App')).pop() } } }));
  execFileSync(join(sdk, 'dotnet.exe'), [dll, resources, join(work, 'shows.json'), ...scenes], { stdio: ['ignore', 'inherit', 'inherit'] });
  shows = JSON.parse(readFileSync(join(work, 'shows.json')));
} finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }

/** The room behind it or its solid parts, kept until its drawing changes: x −15 to 15 and y −1 to 13, 80 pixels for a unit. */
const ROOM = 80;
function room(which) {
  const kept = join(tmpdir(), `lantern-look-${which}.png`), art = ['world-art.js', 'lantern-art.js'].map(f => join(home, 'art', f));
  if (!existsSync(kept) || art.some(f => statSync(f).mtimeMs > statSync(kept).mtimeMs)) {
    const W = load(join(home, 'art/world-art.js')), q = W.layers(-1500, -1300, 1500, 100, true);
    const hooks = [[-800, -600], [0, -550], [800, -600]].map(([x, y]) => W.hook(x, y, {})).join('');
    const solid = W.rail(-1500, 1500, -1200) + W.ledge(-800, -260, 400, 40) + W.ledge(800, -260, 400, 40) + W.wall(-1400, -1300, 0, 100, -1) + W.wall(1400, -1300, 0, 100, 1) + W.floor(-1500, 1500, 0, 100);
    const art = which === 'solid' ? solid : q.defs + q.far + q.city + q.mid + q.beams + q.near + hooks;
    writePng(kept, draw(`<svg xmlns="http://www.w3.org/2000/svg" width="${30 * ROOM}" height="${14 * ROOM}" viewBox="-1500 -1300 3000 1400" style="display:block">${art}</svg>`, 30 * ROOM, 14 * ROOM));
  }
  return levels(readPng(kept));
}

const LINEAR = Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255));
/** A picture in real light, and smaller copies of it, as a graphics card keeps. Colour is held together with how clear it is. */
function levels({ width, height, data }) {
  const first = { w: width, h: height, d: new Float32Array(width * height * 4) }, list = [first];
  for (let i = 0; i < data.length; i += 4) { const a = data[i + 3] / 255; first.d[i + 3] = a; for (let k = 0; k < 3; k++) first.d[i + k] = LINEAR[data[i + k]] * a; }
  for (let from = first; from.w > 8 && from.h > 8;) {
    const w = from.w >> 1, h = from.h >> 1, d = new Float32Array(w * h * 4);
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) for (let k = 0; k < 4; k++) {
      const i = (y * 2 * from.w + x * 2) * 4 + k; d[(y * w + x) * 4 + k] = (from.d[i] + from.d[i + 4] + from.d[i + from.w * 4] + from.d[i + from.w * 4 + 4]) / 4;
    }
    list.push(from = { w, h, d });
  }
  return list;
}
const pick = new Float32Array(4);
function sample(list, level, u, v) {
  const q = list[Math.min(level, list.length - 1)], x = u * q.w - 0.5, y = v * q.h - 0.5, x0 = Math.floor(x), y0 = Math.floor(y), fx = x - x0, fy = y - y0;
  pick.fill(0);
  for (let j = 0; j < 2; j++) for (let i = 0; i < 2; i++) {
    const at = (Math.min(q.h - 1, Math.max(0, y0 + j)) * q.w + Math.min(q.w - 1, Math.max(0, x0 + i))) * 4, k = (i ? fx : 1 - fx) * (j ? fy : 1 - fy);
    for (let c = 0; c < 4; c++) pick[c] += q.d[at + c] * k;
  }
}

const sheets = new Map(), sheet = name => { if (!sheets.has(name)) sheets.set(name, levels(readPng(join(resources, name + '.png')))); return sheets.get(name); };
/** How solid the dangers are at a place in the room, from 0 to 1: the Bell itself, the sound round it and the waves. */
function danger(shapes, wx, wy) {
  let clear = 1;
  for (const s of shapes) {
    if (!s.n || !/^(Body|Lip|LeftLip|RightLip|Strike|Wave)\//.test(s.n)) continue;
    const list = sheet(s.t), [a, b, c, d, e, f] = s.m, [rx, ry, rw, rh] = s.r, det = a * d - b * c, x = wx - e, y = wy - f;
    const px = (d * x - c * y) / det * s.u + s.p[0] * rw, py = (a * y - b * x) / det * s.u + s.p[1] * rh;
    if (px < 0 || px > rw || py < 0 || py > rh) continue;
    sample(list, 0, (rx + px) / list[0].w, 1 - (ry + py) / list[0].h);
    clear *= 1 - Math.min(1, pick[3] * s.c[3]);
  }
  return 1 - clear;
}
/** The least solid place along the edge of a box that hurts. */
const least = (shapes, [x, y, hw, hh]) => { let low = 1; for (let i = 0; i <= 40; i++) { const k = i / 20 - 1; for (const [px, py] of [[x + k * hw, y + hh], [x + k * hw, y - hh + 0.02], [x - hw, y + k * (hh - 0.02)], [x + hw, y + k * (hh - 0.02)]]) low = Math.min(low, danger(shapes, px, py)); } return low; };

const behind = room('behind');
sheets.set('solid', room('solid'));
// The floor, walls and ledges: in front of the Bell and behind the players.
const SOLID = { t: 'solid', o: 1, r: [0, 0, 30 * ROOM, 14 * ROOM], p: [0.5, 0.5], u: ROOM, m: [1, 0, 0, 1, 0, 6], c: [1, 1, 1, 1], f: 0 };

function paint({ view, shapes, hurts }, scale) {
  const [cx, cy, vw, vh] = view, w = Math.round(vw * scale), h = Math.round(vh * scale), light = new Float32Array(w * h * 3), left = cx - vw / 2, top = cy + vh / 2;
  const back = Math.max(0, Math.round(Math.log2(ROOM / scale)));
  for (let y = 0, i = 0; y < h; y++) for (let x = 0; x < w; x++, i += 3) {
    const wx = left + (x + 0.5) / scale, wy = top - (y + 0.5) / scale;
    if (wx < -15 || wx > 15 || wy < -1 || wy > 13) { light[i] = LINEAR[15]; light[i + 1] = LINEAR[18]; light[i + 2] = LINEAR[28]; continue; }
    sample(behind, back, (wx + 15) / 30, (13 - wy) / 14); light[i] = pick[0]; light[i + 1] = pick[1]; light[i + 2] = pick[2];
  }
  const after = shapes.findIndex(s => s.o > SOLID.o), all = shapes.slice();
  all.splice(after < 0 ? all.length : after, 0, SOLID);
  for (const s of all) {
    if (s.width) { thread(s); continue; }
    const list = sheet(s.t), W = list[0].w, H = list[0].h, [a, b, c, d, e, f] = s.m, [rx, ry, rw, rh] = s.r, det = a * d - b * c;
    if (Math.abs(det) < 1e-9) continue;
    const x0 = -s.p[0] * rw / s.u, y0 = -s.p[1] * rh / s.u, x1 = x0 + rw / s.u, y1 = y0 + rh / s.u;
    const xs = [[x0, y0], [x1, y0], [x0, y1], [x1, y1]].map(([x, y]) => (a * x + c * y + e - left) * scale), ys = [[x0, y0], [x1, y0], [x0, y1], [x1, y1]].map(([x, y]) => (top - (b * x + d * y + f)) * scale);
    const tint = s.c.map((v, k) => k < 3 ? toLinear(Math.min(1, v)) : v), level = Math.max(0, Math.round(Math.log2(s.u / (scale * Math.max(Math.hypot(a, b), Math.hypot(c, d))))));
    for (let py = Math.max(0, Math.floor(Math.min(...ys))); py < Math.min(h, Math.ceil(Math.max(...ys))); py++) for (let px = Math.max(0, Math.floor(Math.min(...xs))); px < Math.min(w, Math.ceil(Math.max(...xs))); px++) {
      const wx = left + (px + 0.5) / scale - e, wy = top - (py + 0.5) / scale - f, lx = (d * wx - c * wy) / det, ly = (a * wy - b * wx) / det;
      if (lx < x0 || lx > x1 || ly < y0 || ly > y1) continue;
      sample(list, level, (rx + (lx - x0) * s.u) / W, 1 - (ry + (ly - y0) * s.u) / H);
      if (pick[3] <= 0) continue;
      const alpha = Math.min(1, pick[3] * tint[3]), i = (py * w + px) * 3;
      for (let k = 0; k < 3; k++) { let v = pick[k] / pick[3] * tint[k]; v += (1 - v) * s.f; light[i + k] += (v - light[i + k]) * alpha; }
    }
  }
  function thread({ from, to, width, c }) {
    const [ax, ay] = from, [bx, by] = to, len = Math.hypot(bx - ax, by - ay), tint = c.map((v, k) => k < 3 ? toLinear(v) : v);
    for (let py = 0; py < h; py++) for (let px = 0; px < w; px++) {
      const x = left + (px + 0.5) / scale - ax, y = top - (py + 0.5) / scale - ay, along = (x * (bx - ax) + y * (by - ay)) / len, off = Math.abs(x * (by - ay) - y * (bx - ax)) / len;
      if (along < 0 || along > len || off > width / 2) continue;
      for (let k = 0, i = (py * w + px) * 3; k < 3; k++) light[i + k] += (tint[k] - light[i + k]) * tint[3];
    }
  }
  if (boxes) for (const [x, y, hw, hh] of hurts) for (let py = 0; py < h; py++) for (let px = 0; px < w; px++) {
    const dx = Math.abs(left + (px + 0.5) / scale - x) - hw, dy = Math.abs(top - (py + 0.5) / scale - y) - hh;
    if (dx <= 0 && dy <= 0 && Math.max(dx, dy) > -1.5 / scale) light.fill(1, (py * w + px) * 3, (py * w + px) * 3 + 3);
  }
  return { w, h, light };
}

for (const [name, frames] of Object.entries(shows)) {
  // All moments of one scene on one page, two or more to a row, each at most as sharp as on a 1920 x 1080 screen.
  const [, , vw, vh] = frames[0].view, across = frames[0].row ? frames.filter(f => f.row === frames[0].row).length : frames.length <= 4 ? Math.min(2, frames.length) : Math.ceil(frames.length / 2), scale = Math.min(77, 1900 / across / vw);
  const made = frames.map(f => paint(f, scale)), { w, h } = made[0], rows = Math.ceil(made.length / across), gap = 6;
  const page = { width: across * w + (across - 1) * gap, height: rows * h + (rows - 1) * gap }; page.data = new Uint8Array(page.width * page.height * 4).fill(255);
  made.forEach((m, n) => { const ox = n % across * (w + gap), oy = Math.floor(n / across) * (h + gap); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) for (let k = 0; k < 3; k++) page.data[((oy + y) * page.width + ox + x) * 4 + k] = Math.round(255 * fromLinear(Math.min(1, Math.max(0, m.light[(y * w + x) * 3 + k])))); });
  if (frames[0].row) {
    const say = draw(`<svg xmlns="http://www.w3.org/2000/svg" width="${page.width}" height="${page.height}" style="display:block" font-family="Segoe UI" font-size="20" fill="#e8f1ff">${Array.from({ length: rows }, (_, r) => `<text x="12" y="${r * (h + gap) + 28}">${frames[r * across].row}</text>`).join('')}</svg>`, page.width, page.height);
    for (let i = 0; i < page.data.length; i += 4) for (let k = 0, a = say.data[i + 3] / 255; k < 3; k++) page.data[i + k] += (say.data[i + k] - page.data[i + k]) * a;
  }
  writePng(join(out, name + '.png'), page);
  frames.forEach((f, i) => f.hurts.forEach(box => console.log(`  ${name} ${i + 1}: a box of ${(box[2] * 2).toFixed(2)} x ${(box[3] * 2).toFixed(2)} that hurts, covered at least ${Math.round(100 * least(f.shapes, box))}% along its edge`)));
  console.log(name.padEnd(10), `${page.width} x ${page.height}, ${frames.length} moments, ${frames.map(f => f.shapes.length).join('/')} pictures`);
}
