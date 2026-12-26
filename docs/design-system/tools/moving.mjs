// Writes a moving PNG in plain Node, one picture after another, so that long ones do not fill the memory.
import { statSync, writeFileSync } from 'node:fs';
import { crc32, deflateSync } from 'node:zlib';
const clamp = (v, a, b) => v < a ? a : v > b ? b : v;
const chunk = (type, data) => { const b = Buffer.alloc(12 + data.length); b.writeUInt32BE(data.length, 0); b.write(type, 4, 'latin1'); data.copy(b, 8); b.writeUInt32BE(crc32(b.subarray(4, 8 + data.length)) >>> 0, 8 + data.length); return b; };
/** 256 colours that fit all pictures: the colours met, sorted into boxes that are halved where they spread most. */
function palette(samples, most = 256) {
  const seen = new Map(); for (const v of samples) seen.set(v, (seen.get(v) ?? 0) + 1); const all = [...seen].map(([v, m]) => [(v >> 16 & 255), (v >> 8 & 255), v & 255, Math.sqrt(m)]), spread = l => { let best = [0, 0]; for (let k = 0; k < 3; k++) { let s = 0, w = 0, q = 0; for (const c of l) { s += c[k] * c[3]; w += c[3]; q += c[k] * c[k] * c[3]; } const v = (q - s * s / w) * [0.8, 1.2, 0.5][k]; if (v > best[0]) best = [v, k, s / w]; } return best; };
  const boxes = [{ l: all, s: spread(all) }]; while (boxes.length < most) { boxes.sort((a, b) => b.s[0] - a.s[0]); const { l, s: [v, k, middle] } = boxes[0]; if (!v) break; const a = l.filter(c => c[k] <= middle), b = l.filter(c => c[k] > middle); if (!a.length || !b.length) break; boxes.splice(0, 1, { l: a, s: spread(a) }, { l: b, s: spread(b) }); }
  return boxes.map(({ l }) => { const w = l.reduce((s, c) => s + c[3], 0); return [0, 1, 2].map(k => Math.round(l.reduce((s, c) => s + c[k] * c[3], 0) / w)); });
}
/**
 * shoot(i): picture i as wide * high * 3 bytes. rate: pictures a second. It runs round and round.
 * still: for a camera that stands. Pixels that have not changed are stored as clear ones, which makes the file many times smaller.
 * rest: for how many pictures the last one stands before it begins again; 1 for a film without a seam.
 * The colours come from every eighth picture. Then one picture after another is drawn, packed and forgotten; only what has changed is stored.
 */
export function moving(file, { wide: W, high: H, rate, many, shoot, still = false, rest = 6 }) {
  const samples = []; for (let i = Math.min(4, many - 1); i < many; i += 8) { const b = shoot(i); for (let p = i * 7 % 23; p < W * H; p += 23) samples.push((b[p * 3] & 252) << 16 | (b[p * 3 + 1] & 252) << 8 | b[p * 3 + 2] & 252); } const table = palette(samples, still ? 255 : 256), known = new Int16Array(1 << 18).fill(-1);
  const index = (R, V, Q) => { const key = (R >> 2) << 12 | (V >> 2) << 6 | Q >> 2; if (known[key] < 0) { let best = 1e9; table.forEach((c, i) => { const d = 0.8 * (c[0] - R) ** 2 + 1.2 * (c[1] - V) ** 2 + 0.5 * (c[2] - Q) ** 2; if (d < best) { best = d; known[key] = i; } }); } return known[key]; };
  const head = Buffer.alloc(13); head.writeUInt32BE(W, 0); head.writeUInt32BE(H, 4); head.set([8, 3, 0, 0, 0], 8); const act = Buffer.alloc(8); act.writeUInt32BE(many, 0); const all = [Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', head), chunk('acTL', act), chunk('PLTE', Buffer.from(table.flat())), ...(still ? [chunk('tRNS', Buffer.from([...Array(table.length).fill(255), 0]))] : [])]; let before = null, order = 0;
  for (let i = 0; i < many; i++) {
    const b = shoot(i), now = Buffer.alloc(W * H); for (let p = 0; p < W * H; p++) now[p] = index(b[p * 3], b[p * 3 + 1], b[p * 3 + 2]); let l = 0, t = 0, r = W, u = H; if (before) { l = W; t = H; r = 0; u = 0; for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (now[y * W + x] !== before[y * W + x]) { l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); u = Math.max(u, y + 1); } if (r <= l) [l, t, r, u] = [0, 0, 1, 1]; }
    const w = r - l, h = u - t, full = still && before ? Buffer.from(now) : now; if (full !== now) for (let p = 0; p < W * H; p++) if (now[p] === before[p]) now[p] = table.length; const raw = Buffer.alloc((w + 1) * h); for (let y = 0; y < h; y++) now.copy(raw, y * (w + 1) + 1, (t + y) * W + l, (t + y) * W + r); const ctl = Buffer.alloc(26); [order++, w, h, l, t].forEach((v, k) => ctl.writeUInt32BE(v, k * 4)); ctl.writeUInt16BE(i === many - 1 ? rest : 1, 20); ctl.writeUInt16BE(rate, 22); if (still && i) ctl[25] = 1; all.push(chunk('fcTL', ctl));
    const data = deflateSync(raw, { level: 9 }); if (i) { const s = Buffer.alloc(4); s.writeUInt32BE(order++, 0); all.push(chunk('fdAT', Buffer.concat([s, data]))); } else all.push(chunk('IDAT', data)); before = full;
  }
  all.push(chunk('IEND', Buffer.alloc(0))); writeFileSync(file, Buffer.concat(all)); return `${file}: ${many} pictures, ${(many / rate).toFixed(1)} s, ${(statSync(file).size / 1048576).toFixed(1)} MB`;
}
