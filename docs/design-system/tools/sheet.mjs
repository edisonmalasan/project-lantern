// Helpers for the tools that turn drawings into pictures for Unity: draw with Microsoft Edge, read and write PNG files,
// and put many small drawings on one sheet with a list of where each lies.
import { writeFileSync, mkdtempSync, rmSync, readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { pathToFileURL } from 'node:url';
import { join } from 'node:path';
import { tmpdir } from 'node:os';
import { deflateSync, inflateSync, crc32 } from 'node:zlib';

const EDGE = process.env.EDGE || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';

/** Draws SVG text of this size in pixels on a clear ground and gives its pixels: { width, height, data } in RGBA. */
export function draw(svg, width, height) {
  const work = mkdtempSync(join(tmpdir(), 'lantern-draw-'));
  try {
    const page = join(work, 'page.html'), png = join(work, 'page.png');
    writeFileSync(page, `<!doctype html><meta charset="utf-8"><body style="margin:0;overflow:hidden">${svg}</body>`);
    // Edge makes no window narrower than this, so a small drawing is cut out of a larger page.
    const [w, h] = [Math.max(width, 512), Math.max(height, 256)];
    execFileSync(EDGE, ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', `--user-data-dir=${join(work, 'edge')}`, '--force-device-scale-factor=1', `--window-size=${w},${h}`, '--default-background-color=00000000', `--screenshot=${png}`, pathToFileURL(page).href], { stdio: 'ignore', timeout: 90000 });
    const all = readPng(png);
    if (all.width !== w || all.height !== h) throw new Error('Edge drew the wrong size');
    if (w === width && h === height) return all;
    const data = Buffer.alloc(width * height * 4);
    for (let y = 0; y < height; y++) all.data.copy(data, y * width * 4, y * w * 4, (y * w + width) * 4);
    return { width, height, data };
  } finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
}

/** Reads a PNG as Edge and these tools write it: 8 bits, with or without transparency. */
export function readPng(file) {
  const b = readFileSync(file), parts = [];
  let width, height, type;
  for (let p = 8; p < b.length;) {
    const size = b.readUInt32BE(p), name = b.toString('latin1', p + 4, p + 8), body = b.subarray(p + 8, p + 8 + size);
    if (name === 'IHDR') { width = body.readUInt32BE(0); height = body.readUInt32BE(4); type = body[9]; if (body[8] !== 8 || body[12]) throw new Error(file + ' is another kind of PNG'); }
    if (name === 'IDAT') parts.push(body);
    p += size + 12;
  }
  const each = { 2: 3, 6: 4 }[type], raw = inflateSync(Buffer.concat(parts)), row = width * each, data = Buffer.alloc(width * height * 4);
  if (!each) throw new Error(file + ' is another kind of PNG');
  let before = Buffer.alloc(row);
  for (let y = 0; y < height; y++) {
    const filter = raw[y * (row + 1)], now = raw.subarray(y * (row + 1) + 1, (y + 1) * (row + 1));
    for (let i = 0; i < row; i++) {
      const a = i < each ? 0 : now[i - each], up = before[i], c = i < each ? 0 : before[i - each];
      if (filter === 1) now[i] += a; else if (filter === 2) now[i] += up; else if (filter === 3) now[i] += (a + up) >> 1;
      else if (filter === 4) { const q = a + up - c, pa = Math.abs(q - a), pb = Math.abs(q - up), pc = Math.abs(q - c); now[i] += pa <= pb && pa <= pc ? a : pb <= pc ? up : c; }
    }
    for (let x = 0; x < width; x++) { for (let i = 0; i < 3; i++) data[(y * width + x) * 4 + i] = now[x * each + i]; data[(y * width + x) * 4 + 3] = each === 4 ? now[x * 4 + 3] : 255; }
    before = now;
  }
  return { width, height, data };
}

export function writePng(file, { width, height, data }) {
  const chunk = (name, body) => { const all = Buffer.alloc(body.length + 12); all.writeUInt32BE(body.length); all.write(name, 4, 'latin1'); body.copy(all, 8); all.writeUInt32BE(crc32(all.subarray(4, body.length + 8)), body.length + 8); return all; };
  const head = Buffer.alloc(13); head.writeUInt32BE(width, 0); head.writeUInt32BE(height, 4); head[8] = 8; head[9] = 6;
  const raw = Buffer.alloc((width * 4 + 1) * height);
  for (let y = 0; y < height; y++) {
    // Each row is stored as its change from the row above, which packs drawings well.
    raw[y * (width * 4 + 1)] = y ? 2 : 0;
    for (let i = 0; i < width * 4; i++) raw[y * (width * 4 + 1) + 1 + i] = data[y * width * 4 + i] - (y ? data[(y - 1) * width * 4 + i] : 0);
  }
  writeFileSync(file, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', head), chunk('IDAT', deflateSync(raw, { level: 9 })), chunk('IEND', Buffer.alloc(0))]));
}

export const toLinear = v => v <= 0.04045 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4;
export const fromLinear = v => v <= 0.0031308 ? v * 12.92 : 1.055 * v ** (1 / 2.4) - 0.055;

/**
 * Unity mixes light the way it really adds up, and a web page does not, so a faint light comes out too bright there and a
 * faint shadow too weak. This changes how clear each pixel is, so that over this shade of the room (0 to 1) both look the same.
 */
export function forGame(picture, over = 0.34) {
  const { data } = picture, table = new Map(), ground = toLinear(over);
  for (let i = 0; i < data.length; i += 4) {
    const a = data[i + 3];
    if (a === 0 || a === 255) continue;
    const shade = Math.round(0.2126 * data[i] + 0.7152 * data[i + 1] + 0.0722 * data[i + 2]), key = shade << 8 | a;
    if (!table.has(key)) {
      const c = shade / 255, far = toLinear(c) - ground;
      const share = Math.abs(c - over) < 0.06 ? a / 255 : (toLinear(over + (c - over) * a / 255) - ground) / far;
      table.set(key, Math.max(1, Math.min(254, Math.round(share * 255))));
    }
    data[i + 3] = table.get(key);
  }
  return picture;
}

/**
 * Puts drawings on one sheet. Each is { name, art, box: [left, top, width, height] } around its own 0,0, which becomes its hinge.
 * Gives the sheet's SVG, its size, and the list Unity reads.
 */
export function arrange(cells, scale, width, gap = 6) {
  cells = cells.map(q => ({ ...q, w: Math.ceil(q.box[2] * scale), h: Math.ceil(q.box[3] * scale) })).sort((a, b) => b.h - a.h);
  let x = gap, y = gap, row = 0;
  for (const c of cells) {
    if (c.w + gap * 2 > width) throw new Error(c.name + ' is wider than the sheet');
    if (x + c.w + gap > width) { x = gap; y += row + gap; row = 0; }
    Object.assign(c, { x, y }); x += c.w + gap; row = Math.max(row, c.h);
  }
  // Unity packs a picture smaller when both sides can be divided by four.
  const height = Math.ceil((y + row + gap) / 4) * 4;
  const art = cells.map(c => `<svg x="${c.x}" y="${c.y}" width="${c.w}" height="${c.h}" viewBox="${c.box[0]} ${c.box[1]} ${c.w / scale} ${c.h / scale}">${c.art}</svg>`).join('');
  return {
    width, height, svg: `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height}" style="display:block">${art}</svg>`,
    // hinge: the drawing's own 0,0, in pixels from the part's top left corner.
    parts: cells.map(c => ({ name: c.name, x: c.x, y: c.y, width: c.w, height: c.h, hingeX: -c.box[0] * scale, hingeY: -c.box[1] * scale }))
  };
}
