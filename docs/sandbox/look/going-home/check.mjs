// Check the actual exports, including type edges and the painted sky.
import { readdirSync } from 'node:fs';
import { readPng, toLinear } from '../../../design-system/tools/sheet.mjs';
import { lab } from '../../../design-system/tools/painted.mjs';
import { dangers } from '../../../design-system/tools/painted-light.mjs';

const colours = Object.entries(dangers).map(([name,rgb])=>[name,lab(...rgb)]);
const linear = Array.from({length:256},(_,i)=>toLinear(i/255));
const dir = new URL('./',import.meta.url);
for (const file of readdirSync(dir).filter(name=>name.endsWith('.png'))) {
  const {width,height,data} = readPng(new URL(file,dir));
  if (!file.endsWith('-'+width+'.png') || ![1280,1920].includes(width) || height!==width*9/16)
    throw Error('Unexpected size for '+file);
  const seen = new Set();
  let min = Infinity, closest;
  for (let i=0;i<data.length;i+=4) {
    const r = data[i], g = data[i+1], b = data[i+2], rgb = r*65536+g*256+b;
    if (seen.has(rgb)) continue;
    seen.add(rgb);
    if (file.startsWith('grey-') && (r!==g || g!==b)) throw Error('Colour in grey proof');
    const [l,a,c] = lab(linear[r],linear[g],linear[b]);
    for (const [name,q] of colours) {
      const distance = 100*Math.hypot(l-q[0],a-q[1],c-q[2]);
      if (distance<min) { min=distance; closest=name; }
    }
  }
  console.log(file, width+' x '+height, closest, min.toFixed(2));
  if (min<8) process.exitCode=1;
}
