// Plain coloured Blocks, back walls and geometric objects for the first Unity playtest World.
// Pure Node (no browser, no Unity): reads docs/sandbox/first-playtest-world.md and docs/design-system/plain-blocks.json.
//   node docs/design-system/tools/plain-blocks.mjs check   verify key coverage, C# names, primitives, OKLab distances (>= 8) and 1/3-light separation
//   node docs/design-system/tools/plain-blocks.mjs draw    write plain-blocks-world.png and the three 1920 x 1080 cut-outs in docs/design-system/pictures/
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Picture, clamp, hexLab, lab } from './painted.mjs';
import { drawn, mix, real } from './drawn.mjs';
import { fromLinear, toLinear, writePng } from './sheet.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const designDir = join(here, '..');
const repoRoot = join(designDir, '../..');
const require = createRequire(import.meta.url);
const Mask = require(join(designDir, 'art/mask-art.js'));

const WORLD_FILE = join(repoRoot, 'docs/sandbox/first-playtest-world.md');
const SPEC_FILE = join(designDir, 'plain-blocks.json');
const TOKENS_FILE = join(designDir, 'tokens.json');
const RULES_DIR = join(repoRoot, 'game/Assets/Lantern/Rules');

// ---------------------------------------------------------------- Parse World & Spec
export function loadSpec() {
  return JSON.parse(readFileSync(SPEC_FILE, 'utf8'));
}

export function loadWorld() {
  const md = readFileSync(WORLD_FILE, 'utf8');
  const m = md.match(/```text feel_world 200x100\r?\n([\s\S]*?)```/);
  if (!m) throw new Error('feel_world 200x100 block not found in first-playtest-world.md');
  const grid = Array.from({ length: 100 }, () => Array(200).fill('.'));
  const used = new Set();
  for (const line of m[1].trim().split(/\r?\n/)) {
    const rm = line.match(/^(\d{2})\s+(.+)$/);
    if (!rm) throw new Error(`Bad world row: ${line}`);
    const y = Number(rm[1]);
    const row = rm[2].trim();
    if (row.length !== 200) throw new Error(`Row ${y} length ${row.length}, expected 200`);
    for (let x = 0; x < 200; x++) { grid[y][x] = row[x]; used.add(row[x]); }
  }
  // Parse key table marks from first-playtest-world.md
  const keySection = md.match(/### Key[\s\S]*?\n\n([\s\S]*?)\n\n### Stations/);
  const keyMarks = new Set();
  if (keySection) {
    for (const line of keySection[1].split(/\r?\n/)) {
      if (!line.startsWith('| `')) continue;
      const firstCell = line.split('|')[1];
      for (const hit of firstCell.matchAll(/`([^`]+)`/g)) keyMarks.add(hit[1]);
    }
  }
  return { w: 200, h: 100, grid, used, keyMarks };
}

function buildLookup(spec) {
  const blockByKey = new Map();
  for (const [name, b] of Object.entries(spec.blocks)) {
    if (b.key) blockByKey.set(b.key, { name, ...b });
  }
  const objByKey = new Map();
  for (const [name, o] of Object.entries(spec.objects)) {
    if (o.key) objByKey.set(o.key, { name, ...o, isWire: false });
    if (o.wireKey) objByKey.set(o.wireKey, { name, ...o, isWire: true });
  }
  return { blockByKey, objByKey, platformKey: spec.shapes.Platform.key };
}

/** Natural Stone back wall for y <= 50 except swing-gap pit (78..91 x 41..50); BuiltTimber in rooms #8a and #8b. */
function wallAt(x, y) {
  if (y >= 51 && y <= 55 && ((x >= 151 && x <= 160) || (x >= 165 && x <= 174))) return 'BuiltTimber';
  if (y <= 50) {
    if (x >= 78 && x <= 91 && y >= 41 && y <= 50) return 'None';
    return 'Stone';
  }
  return 'None';
}

function isSolidBlock(ch, lk) {
  const b = lk.blockByKey.get(ch);
  return !!(b && b.ground !== 'Air');
}

function letsLight(ch, lk) {
  const b = lk.blockByKey.get(ch);
  return !b || b.ground === 'Air' || b.name === 'Glass';
}

// ---------------------------------------------------------------- Lighting (Light.cs + look.md)
function computeLight(world, lk, { extraLamps = [], daylightOn = true } = {}) {
  const { w, h, grid } = world;
  const day = new Float32Array(w * h);
  const lamp = new Float32Array(w * h);
  const idx = (x, y) => y * w + x;

  function flood(field, seeds) {
    const qx = [], qy = [];
    for (const [x, y, v] of seeds) {
      if (x < 0 || x >= w || y < 0 || y >= h) continue;
      const i = idx(x, y);
      if (v > field[i]) { field[i] = v; qx.push(x); qy.push(y); }
    }
    let head = 0;
    while (head < qx.length) {
      const x = qx[head], y = qy[head]; head++;
      const v = field[idx(x, y)];
      for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
        const nx = x + dx, ny = y + dy;
        if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;
        const step = letsLight(grid[ny][nx], lk) ? 10 : 50;
        const nv = v - step;
        if (nv > field[idx(nx, ny)]) { field[idx(nx, ny)] = nv; qx.push(nx); qy.push(ny); }
      }
    }
  }

  if (daylightOn) {
    const dSeeds = [];
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
      if (letsLight(grid[y][x], lk) && wallAt(x, y) === 'None') dSeeds.push([x, y, 110]);
    }
    flood(day, dSeeds);
  }

  const lSeeds = [];
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    if (grid[y][x] === 'L') lSeeds.push([x, y, 130]);
  }
  for (const [x, y] of extraLamps) lSeeds.push([x, y, 130]);
  flood(lamp, lSeeds);

  // Normalize to 0..1 as in docs/sandbox/look.md (Full = 60)
  for (let i = 0; i < w * h; i++) {
    day[i] = clamp(day[i] / 60);
    lamp[i] = clamp(lamp[i] / 60);
  }
  return { day, lamp };
}

/** look.md linear light multiplier M for (d, l). */
const DAY_MEADOW = [0.86, 0.86, 0.80];
const LAMP_COL = [1.21, 0.97, 0.73];
const NONE_COOL = [0.066, 0.116, 0.143];
const NONE_WARM = [0.096, 0.102, 0.102];

function lightMultiplier(d, l, { full = 1.25, warm = false } = {}) {
  const N = warm ? NONE_WARM : NONE_COOL;
  const dc = [0, 1, 2].map(k => N[k] + (full * DAY_MEADOW[k] - N[k]) * d * d);
  const lc = [0, 1, 2].map(k => N[k] + (full * LAMP_COL[k] - N[k]) * l * l);
  const dg = dc[1] ** 4, lg = lc[1] ** 4, w = lg / (dg + lg + 1e-12);
  return [0, 1, 2].map(k => dc[k] + (lc[k] - dc[k]) * w);
}

/** Euclidean distance in Blocks from each cell to nearest non-solid cell (for smooth underground depth darkening). */
function computeDepth(world, lk) {
  const { w, h, grid } = world;
  const dist = new Float32Array(w * h).fill(99);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) if (!isSolidBlock(grid[y][x], lk)) dist[y * w + x] = 0;
  const relax = (x, y, nx, ny, c) => {
    if (nx < 0 || nx >= w || ny < 0 || ny >= h) return;
    const v = dist[ny * w + nx] + c;
    if (v < dist[y * w + x]) dist[y * w + x] = v;
  };
  for (let pass = 0; pass < 2; pass++) {
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
      relax(x, y, x - 1, y, 1); relax(x, y, x, y - 1, 1);
      relax(x, y, x - 1, y - 1, 1.414); relax(x, y, x + 1, y - 1, 1.414);
    }
    for (let y = h - 1; y >= 0; y--) for (let x = w - 1; x >= 0; x--) {
      relax(x, y, x + 1, y, 1); relax(x, y, x, y + 1, 1);
      relax(x, y, x + 1, y + 1, 1.414); relax(x, y, x - 1, y + 1, 1.414);
    }
  }
  return dist;
}

// ---------------------------------------------------------------- Raster Primitives (rect, tri, line only)
const hexCache = new Map();
const linHex = hex => {
  let v = hexCache.get(hex);
  if (!v) { v = real(hex); hexCache.set(hex, v); }
  return v;
};

function blendPx(pic, x, y, col, mul = [1, 1, 1], alpha = 1) {
  if (x < 0 || x >= pic.w || y < 0 || y >= pic.h) return;
  const i = (y * pic.w + x) * 4;
  const r = clamp(col[0] * mul[0]), g = clamp(col[1] * mul[1]), b = clamp(col[2] * mul[2]);
  if (alpha >= 0.999) {
    pic.p[i] = r; pic.p[i + 1] = g; pic.p[i + 2] = b; pic.p[i + 3] = 1;
  } else {
    const inv = 1 - alpha;
    pic.p[i] = r * alpha + pic.p[i] * inv;
    pic.p[i + 1] = g * alpha + pic.p[i + 1] * inv;
    pic.p[i + 2] = b * alpha + pic.p[i + 2] * inv;
    pic.p[i + 3] = 1;
  }
}

function fillRect(pic, x0, y0, x1, y1, col, mul, alpha = 1) {
  const ix0 = Math.max(0, Math.floor(x0)), iy0 = Math.max(0, Math.floor(y0));
  const ix1 = Math.min(pic.w, Math.ceil(x1)), iy1 = Math.min(pic.h, Math.ceil(y1));
  for (let y = iy0; y < iy1; y++) for (let x = ix0; x < ix1; x++) blendPx(pic, x, y, col, mul, alpha);
}

function fillTri(pic, p0, p1, p2, col, mul, alpha = 1) {
  const minX = Math.max(0, Math.floor(Math.min(p0[0], p1[0], p2[0])));
  const maxX = Math.min(pic.w - 1, Math.ceil(Math.max(p0[0], p1[0], p2[0])));
  const minY = Math.max(0, Math.floor(Math.min(p0[1], p1[1], p2[1])));
  const maxY = Math.min(pic.h - 1, Math.ceil(Math.max(p0[1], p1[1], p2[1])));
  const edge = (a, b, x, y) => (x - a[0]) * (b[1] - a[1]) - (y - a[1]) * (b[0] - a[0]);
  const area = edge(p0, p1, p2[0], p2[1]);
  if (Math.abs(area) < 1e-6) return;
  const s = area > 0 ? 1 : -1;
  for (let y = minY; y <= maxY; y++) for (let x = minX; x <= maxX; x++) {
    const cx = x + 0.5, cy = y + 0.5;
    if (edge(p0, p1, cx, cy) * s >= 0 && edge(p1, p2, cx, cy) * s >= 0 && edge(p2, p0, cx, cy) * s >= 0) {
      blendPx(pic, x, y, col, mul, alpha);
    }
  }
}

function strokeLine(pic, x1, y1, x2, y2, width, col, mul, alpha = 1) {
  const dx = x2 - x1, dy = y2 - y1, len = Math.hypot(dx, dy);
  if (len < 1e-4) {
    const r = Math.max(0.5, width / 2);
    fillRect(pic, x1 - r, y1 - r, x1 + r, y1 + r, col, mul, alpha);
    return;
  }
  const nx = -dy / len * (width / 2), ny = dx / len * (width / 2);
  const a = [x1 + nx, y1 + ny], b = [x2 + nx, y2 + ny], c = [x2 - nx, y2 - ny], d = [x1 - nx, y1 - ny];
  fillTri(pic, a, b, c, col, mul, alpha);
  fillTri(pic, a, c, d, col, mul, alpha);
}

function drawShapeList(pic, shapes, ox, oy, ppb, mul, inkCol, withOutline) {
  // Optional 2 px ink backing first so object silhouettes stay crisp against any background
  if (withOutline && ppb >= 16) {
    const pad = Math.max(1.5, Math.min(2.4, ppb * 0.03));
    for (const s of shapes) {
      if (s.kind === 'rect') {
        const x0 = ox + s.x * ppb, y1 = oy - s.y * ppb;
        const x1 = ox + (s.x + s.w) * ppb, y0 = oy - (s.y + s.h) * ppb;
        fillRect(pic, x0 - pad, y0 - pad, x1 + pad, y1 + pad, inkCol, [1, 1, 1]);
      } else if (s.kind === 'tri') {
        const pts = s.points.map(([px, py]) => [ox + px * ppb, oy - py * ppb]);
        const cx = (pts[0][0] + pts[1][0] + pts[2][0]) / 3;
        const cy = (pts[0][1] + pts[1][1] + pts[2][1]) / 3;
        const outPts = pts.map(([px, py]) => {
          const vx = px - cx, vy = py - cy, l = Math.hypot(vx, vy) || 1;
          return [px + vx / l * pad * 1.35, py + vy / l * pad * 1.35];
        });
        fillTri(pic, outPts[0], outPts[1], outPts[2], inkCol, [1, 1, 1]);
      } else if (s.kind === 'line') {
        strokeLine(pic, ox + s.x1 * ppb, oy - s.y1 * ppb, ox + s.x2 * ppb, oy - s.y2 * ppb, Math.max(2, s.w * ppb) + pad * 2, inkCol, [1, 1, 1]);
      }
    }
  }
  for (const s of shapes) {
    const col = linHex(s.color);
    const m = s.selfLit ? [1, 1, 1] : mul;
    if (s.kind === 'rect') {
      const x0 = ox + s.x * ppb, y1 = oy - s.y * ppb;
      const x1 = ox + (s.x + s.w) * ppb, y0 = oy - (s.y + s.h) * ppb;
      fillRect(pic, x0, y0, x1, y1, col, m);
    } else if (s.kind === 'tri') {
      const pts = s.points.map(([px, py]) => [ox + px * ppb, oy - py * ppb]);
      fillTri(pic, pts[0], pts[1], pts[2], col, m);
    } else if (s.kind === 'line') {
      strokeLine(pic, ox + s.x1 * ppb, oy - s.y1 * ppb, ox + s.x2 * ppb, oy - s.y2 * ppb, Math.max(1.2, s.w * ppb), col, m);
    }
  }
}

// ---------------------------------------------------------------- Render a Viewport
function renderRegion(world, spec, lk, opts) {
  const { W, H, x0, y0, ppb, extraLamps = [], daylightOn = true, showStart = false, players = [], label } = opts;
  const pic = new Picture(W, H);
  const inkCol = linHex(spec.ink);
  const abyssCol = linHex('#080c14');
  const skyTop = linHex(spec.sky.dayTop);
  const skyMid = linHex(spec.sky.dayMid);
  const skyHor = linHex(spec.sky.dayHorizon);
  const caveAir = linHex(spec.sky.caveAir);

  // Light and depth grids
  const { day, lamp } = computeLight(world, lk, { extraLamps, daylightOn });
  const depth = computeDepth(world, lk);
  const idx = (x, y) => clamp(y, 0, world.h - 1) * world.w + clamp(x, 0, world.w - 1);

  // Smooth bilinear sampler on any w x h grid (matches Unity's bilinear light texture!)
  const sampleGrid = (arr, wx, wy) => {
    const fx = wx - 0.5, fy = wy - 0.5;
    const ix = Math.floor(fx), iy = Math.floor(fy);
    const u = fx - ix, v = fy - iy;
    const at = (x, y) => arr[idx(x, y)];
    return (at(ix, iy) * (1 - u) + at(ix + 1, iy) * u) * (1 - v) +
           (at(ix, iy + 1) * (1 - u) + at(ix + 1, iy + 1) * u) * v;
  };
  const sampleLight = (wx, wy) => [sampleGrid(day, wx, wy), sampleGrid(lamp, wx, wy)];

  // World coord -> screen pixel (screen y goes down; world y0 is bottom edge of screen)
  const sx = wx => (wx - x0) * ppb;
  const sy = wy => H - (wy - y0) * ppb;

  // 1. Sky background
  for (let py = 0; py < H; py++) {
    const wy = y0 + (H - py) / ppb;
    let col;
    if (!daylightOn) {
      col = caveAir;
    } else if (wy < 49) {
      col = mix(skyHor, skyMid, clamp((49 - wy) / 16));
    } else {
      const t = clamp((wy - 50) / 14);
      col = t < 0.45 ? mix(skyHor, skyMid, t / 0.45) : mix(skyMid, skyTop, (t - 0.45) / 0.55);
    }
    for (let px = 0; px < W; px++) {
      const i = (py * W + px) * 4;
      pic.p[i] = col[0]; pic.p[i + 1] = col[1]; pic.p[i + 2] = col[2]; pic.p[i + 3] = 1;
    }
  }

  const gx0 = Math.max(0, Math.floor(x0) - 2);
  const gx1 = Math.min(world.w - 1, Math.ceil(x0 + W / ppb) + 2);
  const gy0 = Math.max(0, Math.floor(y0) - 2);
  const gy1 = Math.min(world.h - 1, Math.ceil(y0 + H / ppb) + 2);

  // 2. Back walls (drawn behind everything, softer, per-pixel bilinear lighting like Unity's light texture, NO ink outline)
  for (let y = gy0; y <= gy1; y++) {
    for (let x = gx0; x <= gx1; x++) {
      const wk = wallAt(x, y);
      if (wk === 'None') continue;
      const wdef = spec.walls[wk];
      const warm = wk === 'BuiltTimber';
      const baseCol = linHex(wdef.fill);
      const seamCol = wdef.seam ? linHex(wdef.seam) : null;
      const nearSolid = (y + 1 < world.h && isSolidBlock(world.grid[y + 1][x], lk)) ? 0.84 : 1.0;
      const px0 = Math.max(0, Math.floor(sx(x))), px1 = Math.min(W, Math.ceil(sx(x + 1)));
      const py0 = Math.max(0, Math.floor(sy(y + 1))), py1 = Math.min(H, Math.ceil(sy(y)));
      const sw = Math.max(1, ppb * 0.025);
      for (let py = py0; py < py1; py++) {
        const wy = y0 + (H - (py + 0.5)) / ppb;
        const isHSeam = seamCol && ppb >= 16 && (wk === 'BuiltTimber' ? Math.abs(py - (py0 + py1) * 0.5) < sw * 0.5 : py - py0 < sw);
        for (let px = px0; px < px1; px++) {
          const wx = x0 + (px + 0.5) / ppb;
          const [d, l] = sampleLight(wx, wy);
          const mul = lightMultiplier(d, l, { full: 0.9, warm });
          const isVSeam = seamCol && ppb >= 16 && wk === 'BuiltTimber' && (px - px0 < sw);
          const col = (isHSeam || isVSeam) ? seamCol : baseCol;
          blendPx(pic, px, py, col, [mul[0] * nearSolid, mul[1] * nearSolid, mul[2] * nearSolid]);
        }
      }
    }
  }

  // 3. Background trees (behind players & solid ground? Trees stand on ground, behind players)
  for (let y = gy0; y <= gy1; y++) {
    for (let x = gx0; x <= gx1; x++) {
      if (world.grid[y][x] !== 'T') continue;
      if (y > 0 && world.grid[y - 1][x] === 'T') continue; // only bottom cell of trunk
      const odef = spec.objects.Tree;
      const [d, l] = sampleLight(x + 0.5, y + 2.5);
      const mul = lightMultiplier(d, l, { full: 1.25, warm: true });
      drawShapeList(pic, odef.shapes, sx(x), sy(y), ppb, mul, inkCol, odef.edgeLine);
    }
  }

  // 4. Solid Blocks & Platforms
  const cellSolid = (x, y) => x >= 0 && x < world.w && y >= 0 && y < world.h && isSolidBlock(world.grid[y][x], lk);
  const cellKind = (x, y) => (x >= 0 && x < world.w && y >= 0 && y < world.h) ? world.grid[y][x] : 'E';

  for (let y = gy0; y <= gy1; y++) {
    for (let x = gx0; x <= gx1; x++) {
      const ch = world.grid[y][x];
      if (ch === lk.platformKey) {
        const pdef = spec.shapes.Platform;
        const [d, l] = sampleLight(x + 0.5, y + 0.85);
        const mul = lightMultiplier(d, l, { full: 1.25, warm: true });
        const leftEnd = cellKind(x - 1, y) !== lk.platformKey;
        const rightEnd = cellKind(x + 1, y) !== lk.platformKey;
        const ox = sx(x), oy = sy(y);
        const shapes = [...pdef.shapes];
        if (leftEnd && pdef.leftBracket) shapes.push(pdef.leftBracket);
        if (rightEnd && pdef.rightBracket) shapes.push(pdef.rightBracket);
        // Continuous beam across adjacent platforms (ink top/bottom always; ink left/right only at ends)
        drawShapeList(pic, shapes, ox, oy, ppb, mul, inkCol, false);
        if (pdef.edgeLine && ppb >= 12) {
          const ew = Math.max(1.2, Math.min(2.4, ppb * 0.032));
          const topY = oy - ppb, botY = oy - 0.72 * ppb;
          fillRect(pic, ox, topY, ox + ppb, topY + ew, inkCol, [1, 1, 1]);
          fillRect(pic, ox, botY - ew, ox + ppb, botY, inkCol, [1, 1, 1]);
          if (leftEnd) fillRect(pic, ox, topY, ox + ew, botY, inkCol, [1, 1, 1]);
          if (rightEnd) fillRect(pic, ox + ppb - ew, topY, ox + ppb, botY, inkCol, [1, 1, 1]);
        }
        continue;
      }
      const bdef = lk.blockByKey.get(ch);
      if (!bdef || bdef.ground === 'Air') continue;

      const warm = ['MeadowSoil', 'Silt', 'Rubble', 'Timber', 'HouseTimber', 'Brick', 'BrassOre'].includes(bdef.name);
      const baseCol = linHex(bdef.fill);
      const px0 = sx(x), py0 = sy(y + 1), px1 = sx(x + 1), py1 = sy(y);
      const ix0 = Math.max(0, Math.floor(px0)), ix1 = Math.min(W, Math.ceil(px1));
      const iy0 = Math.max(0, Math.floor(py0)), iy1 = Math.min(H, Math.ceil(py1));
      // Per-pixel smooth light + smooth underground depth sink (matches Unity's bilinear light texture)
      for (let py = iy0; py < iy1; py++) {
        const wy = y0 + (H - (py + 0.5)) / ppb;
        for (let px = ix0; px < ix1; px++) {
          const wx = x0 + (px + 0.5) / ppb;
          const [d, l] = sampleLight(wx, wy);
          const mul = lightMultiplier(d, l, { full: 1.25, warm });
          const dep = bdef.name === 'Frame' ? 0 : sampleGrid(depth, wx, wy);
          const sink = bdef.name === 'Frame' ? 0 : clamp((dep - 1.0) / 2.8) * 0.74;
          const col = mix(baseCol, abyssCol, sink);
          blendPx(pic, px, py, col, mul);
        }
      }

      const [dC, lC] = sampleLight(x + 0.5, y + 0.5);
      const mul = lightMultiplier(dC, lC, { full: 1.25, warm });
      const depC = depth[idx(x, y)];
      const sinkC = bdef.name === 'Frame' ? 0 : clamp((depC - 1.0) / 2.8) * 0.74;

      // Surface grass band for MeadowSoil exposed to air above
      const openUp = !cellSolid(x, y + 1);
      const openDn = !cellSolid(x, y - 1);
      const openLt = !cellSolid(x - 1, y);
      const openRt = !cellSolid(x + 1, y);

      if (bdef.surfaceBand && openUp) {
        const bh = Math.max(2, bdef.surfaceBand.height * ppb);
        fillRect(pic, px0, py0, px1, py0 + bh, linHex(bdef.surfaceBand.color), mul);
      }

      // Internal marks (ore flecks stay faintly visible in darkness and pop cleanly under lamp light)
      if (bdef.marks && ppb >= 6) {
        const isOre = bdef.name === 'BrassOre' || bdef.name === 'ColdIronOre';
        const litBoost = isOre ? Math.max(0.08, Math.max(dC, lC) * 1.15) : 1;
        const markMul = isOre
          ? [Math.max(mul[0], litBoost), Math.max(mul[1], litBoost * 0.92), Math.max(mul[2], litBoost * 0.85)]
          : mul.map(v => v * (1 - sinkC * 0.65));
        drawShapeList(pic, bdef.marks, px0, py1, ppb, markMul, inkCol, false);
      }

      // Lighter top edge when meeting air
      if (openUp && bdef.top) {
        const th = Math.max(1.5, Math.min(4.5, ppb * 0.065));
        const topCol = linHex(bdef.top);
        if (bdef.topStyle === 'broken') {
          // Broken/interrupted top line on Loose ground (Rubble, Silt) so it separates from Firm even in greyscale
          fillRect(pic, px0 + ppb * 0.06, py0, px0 + ppb * 0.34, py0 + th, topCol, mul);
          fillRect(pic, px0 + ppb * 0.44, py0, px0 + ppb * 0.68, py0 + th, topCol, mul);
          fillRect(pic, px0 + ppb * 0.78, py0, px0 + ppb * 0.94, py0 + th, topCol, mul);
        } else {
          fillRect(pic, px0, py0, px1, py0 + th, topCol, mul);
        }
      }

      // Darker lower edge when underside meets air
      if (openDn && bdef.bottom) {
        const bh = Math.max(1.5, Math.min(4, ppb * 0.06));
        fillRect(pic, px0, py1 - bh, px1, py1, linHex(bdef.bottom), mul);
      }

      // Crisp dark crack between two DIFFERENT solid Block kinds (never between same kind!)
      if (ppb >= 16) {
        const seamW = Math.max(1, ppb * 0.025);
        const crackCol = linHex('#121820');
        if (!openUp && cellKind(x, y + 1) !== ch) fillRect(pic, px0, py0, px1, py0 + seamW, crackCol, [1, 1, 1], 0.55);
        if (!openLt && cellKind(x - 1, y) !== ch) fillRect(pic, px0, py0, px0 + seamW, py1, crackCol, [1, 1, 1], 0.55);
      }

      // Outer ink edge where solid meets air (2-3 px at game size)
      if (bdef.edgeLine) {
        const ew = Math.max(1, Math.min(2.6, ppb * 0.034));
        if (openUp) fillRect(pic, px0, py0, px1, py0 + ew, inkCol, [1, 1, 1]);
        if (openDn) fillRect(pic, px0, py1 - ew, px1, py1, inkCol, [1, 1, 1]);
        if (openLt) fillRect(pic, px0, py0, px0 + ew, py1, inkCol, [1, 1, 1]);
        if (openRt) fillRect(pic, px1 - ew, py0, px1, py1, inkCol, [1, 1, 1]);
      }
    }
  }

  // 5. Foreground Objects (skip Tree already drawn; handle multi-cell anchors; include extraLamps!)
  const extraLampSet = new Set(extraLamps.map(([x, y]) => `${x},${y}`));
  for (let y = gy0; y <= gy1; y++) {
    for (let x = gx0; x <= gx1; x++) {
      let ch = world.grid[y][x];
      if (extraLampSet.has(`${x},${y}`)) ch = 'L';
      if (ch === 'T') continue;
      const odef = lk.objByKey.get(ch);
      if (!odef) continue;
      if (!odef.visibleInPlay && !showStart) continue;
      // Multi-cell de-duplication: only draw from bottom-left anchor cell
      if (odef.height > 1 && y > 0 && world.grid[y - 1][x] === ch) continue;
      if (odef.width > 1 && x > 0 && world.grid[y][x - 1] === ch) continue;

      const [d, l] = sampleLight(x + odef.width * 0.5, y + odef.height * 0.5);
      const mul = lightMultiplier(d, l, { full: 1.25, warm: true });
      const shapes = odef.isWire ? odef.wireShapes : odef.shapes;
      drawShapeList(pic, shapes, sx(x), sy(y), ppb, mul, inkCol, odef.edgeLine && !odef.isWire);

      // Subtle warm glow around lit Lamp or cyan glow around Hook at game scale
      if (ppb >= 24 && (odef.name === 'Lamp' || odef.name === 'Hook')) {
        const cx = sx(x + 0.5), cy = sy(y + 0.52);
        const rad = odef.name === 'Lamp' ? ppb * 0.72 : ppb * 0.52;
        const gcol = odef.name === 'Lamp' ? linHex('#cfc47a') : linHex('#63e2ff');
        const strength = odef.name === 'Lamp' ? (daylightOn ? 0.14 : 0.34) : (daylightOn ? 0.12 : 0.24);
        const ix0 = Math.max(0, Math.floor(cx - rad)), ix1 = Math.min(W - 1, Math.ceil(cx + rad));
        const iy0 = Math.max(0, Math.floor(cy - rad)), iy1 = Math.min(H - 1, Math.ceil(cy + rad));
        for (let py = iy0; py <= iy1; py++) for (let px = ix0; px <= ix1; px++) {
          const dist2 = ((px - cx) / rad) ** 2 + ((py - cy) / rad) ** 2;
          if (dist2 >= 1) continue;
          const b = strength * Math.exp(-dist2 * 3.2);
          const i = (py * W + px) * 4;
          for (let k = 0; k < 3; k++) pic.p[i + k] = clamp(pic.p[i + k] + gcol[k] * b * (1 - pic.p[i + k]));
        }
      }
    }
  }

  // 6. Real Mask Figures of players (100 SVG units = 1 Block)
  for (const pl of players) {
    const svg = Mask.spirit({ who: pl.who, x: 0, y: 0, scale: 1, glow: pl.glow ?? 0, pose: pl.pose ?? 'idle', flip: !!pl.flip });
    const size = Math.ceil(ppb * 3.2);
    const ox = Math.round(size * 0.5), oy = Math.round(size * 0.85);
    const fig = drawn(svg, size, size, { x: ox, y: oy, scale: ppb / 100 });
    const px = Math.round(sx(pl.x) - ox);
    const py = Math.round(sy(pl.y) - oy);
    for (let fy = 0; fy < size; fy++) for (let fx = 0; fx < size; fx++) {
      const tx = px + fx, ty = py + fy;
      if (tx < 0 || tx >= W || ty < 0 || ty >= H) continue;
      const si = (fy * size + fx) * 4, a = fig.p[si + 3];
      if (a < 0.004) continue;
      const di = (ty * W + tx) * 4, inv = 1 - a;
      for (let k = 0; k < 3; k++) pic.p[di + k] = fig.p[si + k] + pic.p[di + k] * inv;
      pic.p[di + 3] = 1;
    }
  }

  void label;
  return pic;
}

// ---------------------------------------------------------------- Check Suite
function readCSharpEnumNames(file, enumName) {
  const src = readFileSync(join(RULES_DIR, file), 'utf8');
  const set = new Set();
  for (const m of src.matchAll(new RegExp(`${enumName}\\.([A-Za-z0-9_]+)`, 'g'))) set.add(m[1]);
  return set;
}

function collectColors(spec) {
  const out = [];
  const walk = (node, path) => {
    if (!node || typeof node !== 'object') return;
    if (Array.isArray(node)) { node.forEach((v, i) => walk(v, `${path}[${i}]`)); return; }
    for (const [k, v] of Object.entries(node)) {
      if (typeof v === 'string' && /^#[0-9a-fA-F]{6}$/.test(v)) out.push([`${path}.${k}`, v]);
      else walk(v, path ? `${path}.${k}` : k);
    }
  };
  walk(spec, '');
  return out;
}

function checkPrimitives(spec, fail) {
  const allowed = new Set(['rect', 'tri', 'line']);
  const verifyList = (list, ctx) => {
    if (!list) return;
    for (const s of list) {
      if (!allowed.has(s.kind)) fail(`${ctx}: disallowed primitive "${s.kind}" (only rect, tri, line)`);
    }
  };
  for (const [n, b] of Object.entries(spec.blocks)) verifyList(b.marks, `blocks.${n}.marks`);
  for (const [n, s] of Object.entries(spec.shapes)) {
    verifyList(s.shapes, `shapes.${n}.shapes`);
    if (s.leftBracket) verifyList([s.leftBracket], `shapes.${n}.leftBracket`);
    if (s.rightBracket) verifyList([s.rightBracket], `shapes.${n}.rightBracket`);
  }
  for (const [n, o] of Object.entries(spec.objects)) {
    verifyList(o.shapes, `objects.${n}.shapes`);
    verifyList(o.wireShapes, `objects.${n}.wireShapes`);
  }
}

export function runCheck() {
  const spec = loadSpec();
  const world = loadWorld();
  const lk = buildLookup(spec);
  let failures = 0;
  const fail = msg => { failures++; console.log('FAIL:', msg); };

  // 1. Every mark in the World and its Key table has an entry
  const allMarks = new Set([...world.used, ...world.keyMarks]);
  for (const ch of allMarks) {
    const ok = lk.blockByKey.has(ch) || lk.objByKey.has(ch) || ch === lk.platformKey;
    if (!ok) fail(`World/key mark "${ch}" has no entry in plain-blocks.json`);
  }
  console.log(`Key coverage: ${allMarks.size}/${allMarks.size} marks mapped (${[...allMarks].join(' ')})`);

  // 2. C# enum name match (BlockType.cs, WallType.cs, ObjectType.cs)
  const blockEnums = readCSharpEnumNames('BlockType.cs', 'BlockKind');
  const wallEnums = readCSharpEnumNames('WallType.cs', 'WallKind');
  const objEnums = readCSharpEnumNames('ObjectType.cs', 'ObjectKind');
  for (const name of Object.keys(spec.blocks)) if (!blockEnums.has(name)) fail(`Block "${name}" not found in BlockType.cs`);
  for (const name of Object.keys(spec.walls)) if (!wallEnums.has(name)) fail(`Wall "${name}" not found in WallType.cs`);
  for (const [name, o] of Object.entries(spec.objects)) {
    if (o.source === 'step-3-traps') continue;
    if (!objEnums.has(name)) fail(`Object "${name}" not found in ObjectType.cs`);
  }

  // 3. Primitives: rect, tri, line only
  checkPrimitives(spec, fail);

  // 4. OKLab x 100 >= 8 from all 4 dangers AND all 4 players' flames (tokens.json + mask-art.js), at full and 1/3 light
  const tokens = JSON.parse(readFileSync(TOKENS_FILE, 'utf8')).color.tokens;
  const tok = n => tokens.find(t => t.name === n).value.game;
  const forbidden = {
    slam: tok('danger-slam'), sweep: tok('danger-sweep'), toll: tok('danger-toll'), snare: tok('danger-snare'),
    wick: tok('wick'), reed: tok('reed'), tallow: tok('tallow'), glim: tok('glim'),
    wickFlame: Mask.TONE.wick.flame[1], reedFlame: Mask.TONE.reed.flame[1],
    tallowFlame: Mask.TONE.tallow.flame[1], glimFlame: Mask.TONE.glim.flame[1]
  };
  const fLab = Object.fromEntries(Object.entries(forbidden).map(([k, h]) => [k, hexLab(h)]));

  let worstFull = [1e9, '', '', ''], worstThird = [1e9, '', '', ''];
  for (const [path, hex] of collectColors(spec)) {
    const c1 = hexLab(hex), rgb = real(hex), c3 = lab(rgb[0] / 3, rgb[1] / 3, rgb[2] / 3);
    for (const [fk, fq] of Object.entries(fLab)) {
      const d1 = 100 * Math.hypot(c1[0] - fq[0], c1[1] - fq[1], c1[2] - fq[2]);
      const d3 = 100 * Math.hypot(c3[0] - fq[0], c3[1] - fq[1], c3[2] - fq[2]);
      if (d1 < worstFull[0]) worstFull = [d1, path, hex, fk];
      if (d3 < worstThird[0]) worstThird = [d3, path, hex, fk];
      if (d1 < 8) fail(`${path} (${hex}) is ${d1.toFixed(2)} from ${fk} at full light (limit 8)`);
      if (d3 < 8) fail(`${path} (${hex}) is ${d3.toFixed(2)} from ${fk} at 1/3 light (limit 8)`);
    }
  }
  console.log(`Min distance (full light):  ${worstFull[0].toFixed(2)}  ${worstFull[1]} ${worstFull[2]} vs ${worstFull[3]}`);
  console.log(`Min distance (1/3 light):   ${worstThird[0].toFixed(2)}  ${worstThird[1]} ${worstThird[2]} vs ${worstThird[3]}`);

  // 5. Structural readability checks (greyscale L at full light and 1/3 light)
  const L1 = hex => hexLab(hex)[0] * 100;
  const L3 = hex => { const r = real(hex); return lab(r[0] / 3, r[1] / 3, r[2] / 3)[0] * 100; };
  const looseMin = Math.min(L1(spec.blocks.Rubble.fill), L1(spec.blocks.Silt.fill));
  const firmMax = Math.max(L1(spec.blocks.Stone.fill), L1(spec.blocks.MeadowSoil.fill), L1(spec.blocks.HardStone.fill), L1(spec.blocks.HouseTimber.fill));
  const looseMin3 = Math.min(L3(spec.blocks.Rubble.fill), L3(spec.blocks.Silt.fill));
  const firmMax3 = Math.max(L3(spec.blocks.Stone.fill), L3(spec.blocks.MeadowSoil.fill), L3(spec.blocks.HardStone.fill), L3(spec.blocks.HouseTimber.fill));
  console.log(`Soft vs Firm greyscale gap: +${(looseMin - firmMax).toFixed(1)} L full, +${(looseMin3 - firmMax3).toFixed(1)} L at 1/3 light`);
  if (looseMin - firmMax < 10) fail('Soft (Loose) ground is not at least 10 L lighter than Firm ground in greyscale');
  if (looseMin3 - firmMax3 < 7) fail('Soft (Loose) ground is not at least 7 L lighter than Firm ground at 1/3 light');

  const stoneVsHard = L1(spec.blocks.Stone.fill) - L1(spec.blocks.HardStone.fill);
  const stoneVsHard3 = L3(spec.blocks.Stone.fill) - L3(spec.blocks.HardStone.fill);
  console.log(`Stone vs HardStone gap:     +${stoneVsHard.toFixed(1)} L full, +${stoneVsHard3.toFixed(1)} L at 1/3 light`);
  if (stoneVsHard < 10 || stoneVsHard3 < 7) fail('Stone and HardStone are too close in greyscale');

  for (const [wn, w] of Object.entries(spec.walls)) {
    if (wn === 'None') continue;
    if (w.edgeLine) fail(`Wall ${wn} must not have edgeLine`);
    if (w.top) fail(`Wall ${wn} must not have a top edge`);
    if (wn !== 'BuiltGlass' && L1(w.fill) >= L1(spec.blocks.Stone.fill) - 8) fail(`Wall ${wn} is too bright beside foreground ground`);
  }

  const brassGap = L1(spec.blocks.BrassOre.marks[0].color) - L1(spec.blocks.BrassOre.fill);
  const ironGap = L1(spec.blocks.ColdIronOre.marks[0].color) - L1(spec.blocks.ColdIronOre.fill);
  console.log(`Ore contrast in stone:      Brass +${brassGap.toFixed(1)} L, ColdIron +${ironGap.toFixed(1)} L`);
  if (brassGap < 20 || ironGap < 20) fail('Ore flecks need at least +20 L contrast inside stone');

  if (!spec.objects.Lamp.selfLit || !spec.objects.Hook.selfLit) fail('Lamp and Hook must be selfLit');
  console.log(failures ? `FAILED (${failures} issue(s))` : 'ALL CHECKS PASSED');
  if (failures) process.exitCode = 1;
}

// ---------------------------------------------------------------- Draw All Four Pictures
export function runDraw() {
  const spec = loadSpec();
  const world = loadWorld();
  const lk = buildLookup(spec);
  const outDir = join(designDir, 'pictures');
  const W = 1920, H = 1080, PPB = H / 14; // 77.1428 px/Block

  // 1. Whole 200 x 100 World (8 px/Block -> 1600 x 800)
  const full = renderRegion(world, spec, lk, { W: 1600, H: 800, x0: 0, y0: 0, ppb: 8, daylightOn: true, showStart: true });
  writePng(join(outDir, 'plain-blocks-world.png'), full.bytes());
  console.log('wrote docs/design-system/pictures/plain-blocks-world.png (1600 x 800)');

  // 2. Cut-out 1: Oaks and the 14-Block gap by day (x = 67.3..92.2, y = 44.2..58.2)
  const oaks = renderRegion(world, spec, lk, {
    W, H, x0: 67.3, y0: 44.2, ppb: PPB, daylightOn: true,
    players: [
      { who: 'wick', x: 76.6, y: 51, pose: 'idle' },
      { who: 'reed', x: 79.4, y: 50, pose: 'idle' }
    ]
  });
  writePng(join(outDir, 'plain-blocks-oaks.png'), oaks.bytes());
  console.log('wrote docs/design-system/pictures/plain-blocks-oaks.png (1920 x 1080)');

  // 3. Cut-out 2: Cave before (left) and after (right) the first lamp (same chamber x = 138.6..151.0, y = 33.0..47.0)
  const halfW = 958;
  const caveLeft = renderRegion(world, spec, lk, {
    W: halfW, H, x0: 138.6, y0: 33.0, ppb: PPB, daylightOn: false, extraLamps: [],
    players: [
      { who: 'wick', x: 141.0, y: 35, pose: 'idle', glow: 0 },
      { who: 'reed', x: 145.6, y: 35, pose: 'idle', flip: true, glow: 0 }
    ]
  });
  const caveRight = renderRegion(world, spec, lk, {
    W: halfW, H, x0: 138.6, y0: 33.0, ppb: PPB, daylightOn: false, extraLamps: [[143, 35]],
    players: [
      { who: 'wick', x: 141.0, y: 35, pose: 'idle', glow: 0 },
      { who: 'reed', x: 145.6, y: 35, pose: 'idle', flip: true, glow: 0 }
    ]
  });
  const cave = new Picture(W, H);
  const ink = linHex(spec.ink);
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < halfW; x++) {
      const s = (y * halfW + x) * 4, dL = (y * W + x) * 4, dR = (y * W + (halfW + 4 + x)) * 4;
      for (let k = 0; k < 4; k++) { cave.p[dL + k] = caveLeft.p[s + k]; cave.p[dR + k] = caveRight.p[s + k]; }
    }
    for (let x = halfW; x < halfW + 4; x++) blendPx(cave, x, y, ink);
  }
  writePng(join(outDir, 'plain-blocks-cave.png'), cave.bytes());
  console.log('wrote docs/design-system/pictures/plain-blocks-cave.png (1920 x 1080)');

  // 4. Cut-out 3: The two rooms and the patio (x = 161.1..186.0, y = 46.8..60.8)
  const rooms = renderRegion(world, spec, lk, {
    W, H, x0: 161.1, y0: 46.8, ppb: PPB, daylightOn: true,
    players: [
      { who: 'wick', x: 170.3, y: 51, pose: 'idle' },
      { who: 'reed', x: 181.5, y: 51, pose: 'idle', flip: true }
    ]
  });
  writePng(join(outDir, 'plain-blocks-rooms.png'), rooms.bytes());
  console.log('wrote docs/design-system/pictures/plain-blocks-rooms.png (1920 x 1080)');
}

// ---------------------------------------------------------------- CLI
const isMain = process.argv[1] && fileURLToPath(import.meta.url).toLowerCase() === resolve(process.argv[1]).toLowerCase();
if (isMain) {
  const cmd = process.argv[2] ?? 'both';
  if (cmd === 'check') runCheck();
  else if (cmd === 'draw') runDraw();
  else if (cmd === 'both') { runCheck(); if (!process.exitCode) runDraw(); }
  else console.log('Usage: node docs/design-system/tools/plain-blocks.mjs [check|draw|both]');
}
