// Packs drawn pictures into an MP4 (H.264) with the browser that is already on this PC. The browser is open only while it packs, and talks only to this script.
import { spawn } from 'node:child_process';
import { createServer } from 'node:http';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const EDGE = process.env.EDGE || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const PAGE = `<!doctype html><script type="module">
const { wide, high, rate, many, bits } = await (await fetch('/about')).json(), sizes = [], keys = [], parts = []; let head, wrong;
const e = new VideoEncoder({ error: x => { wrong = String(x); }, output: (c, m) => { if (m?.decoderConfig?.description) head = new Uint8Array(m.decoderConfig.description); const b = new Uint8Array(c.byteLength); c.copyTo(b); if (c.type === 'key') keys.push(sizes.length + 1); sizes.push(b.length); parts.push(b); } });
try { e.configure({ codec: 'avc1.640028', width: wide, height: high, framerate: rate, bitrate: bits, hardwareAcceleration: 'prefer-software', latencyMode: 'quality', avc: { format: 'avc' } });
for (let i = 0; i < many && !wrong; i++) { const f = new VideoFrame(await (await fetch('/' + i)).arrayBuffer(), { format: 'I420', codedWidth: wide, codedHeight: high, timestamp: Math.round(i * 1e6 / rate), duration: Math.round(1e6 / rate), colorSpace: { primaries: 'bt709', transfer: 'bt709', matrix: 'bt709', fullRange: false } }); e.encode(f, { keyFrame: i % 60 === 0 }); f.close(); while (e.encodeQueueSize > 3) await new Promise(r => setTimeout(r, 4)); }
await e.flush(); } catch (x) { wrong ??= String(x); }
await fetch('/done', { method: 'POST', body: new Blob([JSON.stringify({ wrong, sizes, keys, head: head ? [...head] : [] }) + '\\n', ...parts]) });
</script>`;
const u32 = (...v) => { const b = Buffer.alloc(v.length * 4); v.forEach((x, i) => b.writeUInt32BE(x >>> 0, i * 4)); return b; }, u16 = (...v) => { const b = Buffer.alloc(v.length * 2); v.forEach((x, i) => b.writeUInt16BE(x, i * 2)); return b; };
const box = (name, ...b) => { const all = Buffer.concat(b); return Buffer.concat([u32(all.length + 8), Buffer.from(name, 'latin1'), all]); }, whole = [u32(0x10000, 0, 0, 0, 0x10000, 0, 0, 0, 0x40000000)];
function mp4({ sizes, keys, head }, data, { wide, high, rate }) {
  const many = sizes.length, first = box('ftyp', Buffer.from('isom'), u32(512), Buffer.from('isomiso2avc1mp41')), time = many * 1000;
  const entry = box('avc1', u32(0), u16(0, 1), u32(0, 0, 0, 0), u16(wide, high), u32(0x480000, 0x480000, 0), u16(1), Buffer.alloc(32), u16(24, 0xffff), box('avcC', Buffer.from(head)), box('colr', Buffer.from('nclx'), u16(1, 1, 1), Buffer.from([0])));
  const moov = at => box('moov', box('mvhd', u32(0, 0, 0, rate * 1000, time, 0x10000), u16(0x100, 0), u32(0, 0), ...whole, u32(0, 0, 0, 0, 0, 0, 2)), box('trak', box('tkhd', u32(3, 0, 0, 1, 0, time, 0, 0), u16(0, 0, 0, 0), ...whole, u32(wide * 65536, high * 65536)), box('mdia', box('mdhd', u32(0, 0, 0, rate * 1000, time), u16(0x55c4, 0)), box('hdlr', u32(0, 0), Buffer.from('vide'), u32(0, 0, 0), Buffer.from('film\0')),
    box('minf', box('vmhd', u32(1), u16(0, 0, 0, 0)), box('dinf', box('dref', u32(0, 1), box('url ', u32(1)))), box('stbl', box('stsd', u32(0, 1), entry), box('stts', u32(0, 1, many, 1000)), box('stss', u32(0, keys.length, ...keys)), box('stsc', u32(0, 1, 1, many, 1)), box('stsz', u32(0, 0, many, ...sizes)), box('stco', u32(0, 1, at)))))));
  const size = first.length + moov(0).length + 8; return Buffer.concat([first, moov(size), box('mdat', data)]);
}
/** read(i): picture i as I420 bytes. bits: a second. */
export async function pack(file, { wide, high, rate, many, read, bits = 14e6 }) {
  const work = mkdtempSync(join(tmpdir(), 'lantern-film-')); let browser, server, clock; try {
    const answer = await new Promise((ok, no) => {
      server = createServer((q, a) => { if (q.url === '/') { a.setHeader('content-type', 'text/html'); a.end(PAGE); } else if (q.url === '/about') a.end(JSON.stringify({ wide, high, rate, many, bits })); else if (q.url === '/done') { const b = []; q.on('data', d => b.push(d)); q.on('end', () => { a.end(); ok(Buffer.concat(b)); }); } else { const i = Number(q.url.slice(1)); if (Number.isInteger(i) && i < many) a.end(read(i)); else { a.statusCode = 404; a.end(); } } });
      server.listen(0, '127.0.0.1', () => { browser = spawn(EDGE, ['--headless=new', '--disable-gpu', '--no-first-run', '--disable-extensions', '--mute-audio', `--user-data-dir=${join(work, 'edge')}`, `http://127.0.0.1:${server.address().port}/`], { stdio: 'ignore' }); browser.on('error', no); }); clock = setTimeout(() => no(new Error('The browser did not finish in 5 minutes')), 300000);
    });
    const line = answer.indexOf(10), about = JSON.parse(answer.subarray(0, line)); if (about.wrong || about.sizes.length !== many || !about.head.length) throw new Error('Packing failed: ' + (about.wrong ?? about.sizes.length + ' pictures'));
    writeFileSync(file, mp4(about, answer.subarray(line + 1), { wide, high, rate })); return `${file}: ${many} pictures, ${(many / rate).toFixed(1)} s`;
  } finally { clearTimeout(clock); if (browser?.pid) { const gone = new Promise(r => browser.once('exit', r)); browser.kill(); await Promise.race([gone, new Promise(r => setTimeout(r, 3000))]); } server?.closeAllConnections(); server?.close(); try { rmSync(work, { recursive: true, force: true, maxRetries: 8, retryDelay: 300 }); } catch { /* Edge may still hold a file for a moment; it lies in the PC's own folder for such files. */ } }
}
