// The three whole stones from the first D4 painting. Trace the joints only.
// The figures, bevels and chips inside each outline are all original paint.
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { drawn, P } from './drawn.mjs';
import { lab, Picture } from './painted.mjs';
import { writePng } from './sheet.mjs';

const original = new URL('../dunes-cut-sandstone.png', import.meta.url);
const file = type => new URL('../art/dunes-cuts/carvings-cuts.' + type, import.meta.url);
const cuts = [
  ['lizard', 66,157,494,157,
    'M4 13 Q5 1 21 1 L94 0 L154 1 L271 0 L395 1 L475 0 Q491 0 492 14 L491 61 L494 97 L492 143 Q492 157 479 157 L336 156 L248 157 L168 156 L104 157 L16 156 Q2 155 2 144 L1 95 L0 76 L2 37 Z'],
  ['bucket-bird', 678,471,433,156,
    'M3 15 Q5 2 19 1 L96 0 L250 1 L328 0 L416 1 Q430 2 431 15 L433 60 L431 89 L432 139 Q431 155 421 155 L303 156 L182 155 L99 156 L12 155 Q1 155 1 142 L2 111 L0 59 Z'],
  ['pot-mouse', 81,941,329,157,
    'M2 16 Q2 1 16 1 L99 0 L200 1 L306 0 Q326 0 327 13 L329 48 L328 89 L329 143 Q328 156 315 157 L229 156 L122 157 L16 156 Q2 156 1 144 L0 99 L2 74 L1 43 Z']
];
const W = 512, H = 512;
function layout() {
  return Object.fromEntries(cuts.map(([name,,,w,h], i) => {
    const x = Math.floor((W-w)/2), y = 8 + 168*i;
    return [name, {box:[x,y,x+w,y+h], pivot:[x+w/2,y+h/2]}];
  }));
}

function cut(tint) {
  const source = Picture.open(original), sheet = new Picture(W,H), parts = layout();
  assert(source.w === 1254 && source.h === 1254);
  tint(source);
  for (const [name,x,y,w,h,edge] of cuts) {
    const [left,top] = parts[name].box;
    const mask = drawn(P(edge,'#ffffff'),w,h);
    for (let v = 0; v < h; v++) for (let u = 0; u < w; u++) {
      const a = mask.p[(v*w+u)*4+3];
      const src = ((v+y)*source.w+u+x)*4, dst = ((v+top)*W+u+left)*4;
      for (let k = 0; k < 4; k++) sheet.p[dst+k] = source.p[src+k]*a;
    }
  }
  writePng(file('png'), sheet.bytes());
  writeFileSync(file('json'), JSON.stringify(parts, null, 2) + '\n');
}

export function stones(action, tint) {
  if (action === 'make') cut(tint);
  const sheet = Picture.open(file('png')), parts = JSON.parse(readFileSync(file('json'), 'utf8'));
  assert(sheet.w === W && sheet.h === H);
  assert.deepEqual(parts, layout());
  const outside = sheet.p.slice();
  let peak = 0, chroma = 0;
  for (const {box:[l,t,r,b]} of Object.values(parts)) {
    assert(b-t <= 160);
    let solid = 0;
    for (let y = t; y < b; y++) for (let x = l; x < r; x++) {
      const i = (y*W+x)*4, a = sheet.p[i+3];
      outside[i+3] = 0;
      if (a < .5) continue;
      solid++;
      const [L,u,v] = lab(sheet.p[i]/a, sheet.p[i+1]/a, sheet.p[i+2]/a);
      peak = Math.max(peak, L*100);
      chroma = Math.max(chroma, 100*Math.hypot(u,v));
    }
    assert(solid > .95*(r-l)*(b-t) && solid < (r-l)*(b-t), 'Missing stone or uncut corners');
  }
  for (let i = 3; i < outside.length; i += 4) assert.equal(outside[i], 0, 'Paint in gutter');
  console.log('carvings L max, C max', peak.toFixed(2), chroma.toFixed(2));
  assert(peak <= 78 && chroma <= 8);
  return { sheet, parts };
}
