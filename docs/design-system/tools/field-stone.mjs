// Meadow sheet 3. Keep the approved cut in place until the new square has been judged.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { joined } from '../art/meadow-repaint-1/recolour.mjs';
import { Picture, lab, lay, move, sized, chain, smooth } from './painted.mjs';
import { readPng, writePng } from './sheet.mjs';
import { minDanger66, nearestDanger } from './painted-light.mjs';
import { light } from './night-twin-view.mjs';
import { real, mix } from './drawn.mjs';
import { save, stamp, spirit } from './side-ground-view.mjs';

const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const old = name => path('art/meadow-cuts/' + name + '-cuts');
const file = name => path('art/field-stone/' + name + '.png');
const B = 77, span = 16 * B, width = 12 * B, top = 174, height = top + 4 * B;
const ink = real('#0b111b'), lip = real('#748089');

function square(name, side) {
  const q = Picture.open(name);
  assert.equal(q.w, side);
  assert.equal(q.h, side);
  for (let i = 3; i < q.p.length; i += 4) assert.equal(q.p[i], 1, 'transparent pixel');
  return q;
}

function measure(q) {
  const L = new Float32Array(q.w * q.h);
  for (let i = 0; i < L.length; i++) {
    const j = i * 4;
    L[i] = 100 * lab(q.p[j], q.p[j+1], q.p[j+2])[0];
  }
  for (const [axis, stride] of [['x',1],['y',q.w]]) {
    let wrap = 0, inside = 0;
    for (let i = 0; i < L.length; i++) {
      if (Math.floor(i / stride) % q.w === 0) wrap += Math.abs(L[i] - L[i+(q.w-1)*stride]);
      else inside += Math.abs(L[i] - L[i-stride]);
    }
    console.log(axis, 'wrap', (wrap/q.w).toFixed(3), 'inside', (inside/(L.length-q.w)).toFixed(3));
  }
  const levels = [];
  for (const dim of [false,true]) for (let d = 0; d <= 10; d++) for (let l = 0; l <= 5; l++)
    levels.push(light('meadow',dim,d/10,l/5));
  for (const [name, test] of [['unlit', nearestDanger(q,[[1,1,1]])],
    ['lamp 66', minDanger66(q)], ['Meadow 132', nearestDanger(q,levels)]]) {
    console.log(name, test.of, test.best.toFixed(2));
    assert.ok(test.best >= 8);
  }
}

// No filtering or gap between repeats. Use the pixels of the saved cut.
function repeats(q, mode) {
  const {data} = q.bytes(), side = q.w * 3, pixels = Buffer.alloc(side * side * 4);
  for (let y = 0; y < side; y++) {
    const start = (y % q.h) * q.w * 4;
    for (let x = 0; x < side; x += q.w)
      data.copy(pixels, (y * side + x) * 4, start, start + q.w * 4);
  }
  const name = path('pictures/meadow-field-stone-repeat.png');
  if (mode === 'make') writePng(name, {width:side, height:side, data:pixels});
  else {
    const image = readPng(name);
    assert.equal(image.width,side);
    assert.equal(image.height,side);
    assert.ok(pixels.equals(image.data),'repeat differs from the cut');
  }
}

const earth = square(old('earth') + '.png', 1160);
const roots = Picture.open(old('buried') + '.png');
const cuts = JSON.parse(readFileSync(old('buried') + '.json'));
function root(page, name, x, dark) {
  const {box:[l,t,r,b], pivot:[px,py]} = cuts[name];
  const q = new Picture(r-l,b-t);
  lay(q,roots,move(-l,-t));
  lay(page,q,chain(move(x,top+12),chain(sized(.17),move(l-px,t-py))),{dark});
}

// The World coordinates cross both wraps in the bank. Only the stone changes.
function bank(stone, dim) {
  const q = new Picture(width,height), lit = light('meadow',dim,1,0);
  const sky = (dim ? ['#111d34','#364255'] : ['#73969f','#d2dfc0']).map(real);
  const floor = [0,0,0,0,1,2,2,1,2,1,0,0].map(n => top+n*B);
  const sample = [0,0,0,0];
  for (let y = 0; y < height; y++) {
    const air = [...mix(...sky,smooth(0,top+2*B,y)),1];
    for (let x = 0; x < width; x++) {
      const i = 4*(y*width+x), c = Math.floor(x/B), depth = y-floor[c];
      if (depth < 0) { q.p.set(air,i); continue; }
      const side = (x%B < 3 && y < floor[c-1]) || (x%B >= B-3 && y < floor[c+1]);
      const tile = y < top+B ? earth : stone;
      const u = (x+.5+span-6*B)%span, v = (y+.5+span-top-3*B)%span;
      tile.at(u*tile.w/span,v*tile.h/span,sample);
      const colour = side || depth < 3 ? ink : depth < 7 ? lip : sample;
      // Shade continuously across adjacent columns, including the foot of a dug wall.
      const shade = 1-.4*smooth(2*B,5*B,y-top);
      for (let k = 0; k < 3; k++) q.p[i+k] = colour[k]*lit[k]*shade;
      q.p[i+3] = 1;
    }
  }
  for (const c of [0,1,2,3,10,11]) for (const part of ['tl','tr'])
    stamp(q,'turf-'+part+'-level-'+(1+c%4),(c+.5)*B,top+B/2,lit);
  for (const [n,x] of [[1,.8],[2,2.1],[3,3.4],[4,10.8]]) root(q,'root'+n,x*B,lit);
  spirit(q,'wick',3.25*B,top,'idle',dim ? .3 : .075);
  return q;
}

function comparison(after) {
  const before = square(old('stone') + '.png',1160);
  const row = height+42, page = new Picture(2*width+12,3*row), labels = [];
  const base = [...ink,1];
  for (let i = 0; i < page.p.length; i+=4) page.p.set(base,i);
  for (const [col,stone] of [before,after].entries()) {
    const bright = bank(stone,false), dim = bank(stone,true);
    for (const [r,name] of ['Bright','Dim','One-third light in grey'].entries()) {
      const q = r === 1 ? dim : bright, x = col*(width+12), y = r*row;
      if (r === 2) for (let i = 0; i < q.p.length; i+=4) {
        const l = (.2126*q.p[i]+.7152*q.p[i+1]+.0722*q.p[i+2])/3;
        q.p[i] = q.p[i+1] = q.p[i+2] = l;
      }
      labels.push([x+16,y+8,(col ? 'After' : 'Before')+'    /    '+name,18,'#eae6d8']);
      labels.push([x+width-168,y+9,'77 px per Block',17]);
      for (let j = 0; j < height; j++)
        page.p.set(q.p.subarray(j*width*4,(j+1)*width*4),((y+42+j)*page.w+x)*4);
    }
  }
  save(page,'meadow-field-stone-bank',labels);
}

const mode = process.argv[2];
assert.ok(['make','check'].includes(mode),'use make or check');
const source = square(file('stone-3'),1254);
// A cut through two matching planes is less conspicuous than a mismatch
// between slate and moss. Compare the ink itself as well as its surroundings.
function match(p, near, a, b) {
  const gap = q => Math.abs(q[a]-q[b]) + Math.abs(q[a+2]-q[b+2]);
  return 12*gap(p) + 8*gap(near) + near[a+1] + near[b+1];
}
const cut = joined(source,94,match), dest = file('stone-cuts');
if (mode === 'make') writePng(dest,cut.bytes());
const saved = square(dest,1160);
assert.ok(saved.bytes().data.equals(cut.bytes().data),'saved cut differs');
if (mode === 'make') comparison(saved);
repeats(saved,mode);
measure(saved);
