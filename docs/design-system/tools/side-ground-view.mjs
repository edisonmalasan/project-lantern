// Reviews only. The cuts contain no light, outlines, turf or silhouettes.
import { createRequire } from 'node:module';
import { unlinkSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { write } from '../../sandbox/look/words.mjs';
import { writePng } from './sheet.mjs';
import { Picture, chain, clamp, lay, move, sized, smooth } from './painted.mjs';
import { drawn, mix, real, P } from './drawn.mjs';

const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const load = createRequire(import.meta.url);
const Mask = load('../art/mask-art.js'), Bell = load('../art/bell-art.js');
const S = 77, W = 25 * S, H = 570;
const ink = real('#0b111b');
function sheet(w, h) {
  const q = new Picture(w,h), colour = [...ink, 1];
  for (let i = 0; i < q.p.length; i += 4) q.p.set(colour, i);
  return q;
}

export function save(page, name, labels) {
  const work = path('pictures/' + name + '-plain.png');
  writePng(work, page.bytes());
  try { write(work, path('pictures/' + name + '.png'), labels); }
  finally { unlinkSync(work); }
}

// Reduce a whole tile once, then butt nine exact copies with no gutters or hidden edges.
function repeats(land, tiles) {
  const names = Object.keys(tiles), side = 232, cols = names.length === 3 ? 3 : 2;
  const w = side * 3 + 20, h = w + 40;
  const page = sheet(cols * w + 20, Math.ceil(names.length / cols) * h + 20), labels = [];
  for (const [i, name] of names.entries()) {
    const { q } = tiles[name], x = i % cols * w + 20, y = Math.floor(i / cols) * h + 20;
    const tile = new Picture(side, side);
    lay(tile, q, sized(1/5));
    for (let v = 0; v < 3; v++) for (let u = 0; u < 3; u++) {
      for (let j = 0; j < side; j++) {
        const row = tile.p.subarray(j * side * 4, (j + 1) * side * 4);
        page.p.set(row, ((y + v * side + j) * page.w + x + u * side) * 4);
      }
    }
    labels.push([x, y + 3 * side + 8, name.replace('-', ' ') + '    /    3 × 3', 18, '#d9e3ea']);
  }
  save(page, land + '-repeat', labels);
}

// Reuse the delivered art, including the packed pivots of the lamp, hook and turf.
const list = load('../art/first-world/first-world.json').parts;
const turf = load('../art/first-world/turf.json').parts;
const sheets = new Map();
export function stamp(page, name, x, y, dark = 1) {
  const grass = name.startsWith('turf-');
  const p = (grass ? turf : list).find(v => v.name === name);
  const file = grass ? path('art/first-world/turf.png') : path('../../' + p.file);
  if (!sheets.has(file)) sheets.set(file, Picture.open(file));
  const q = new Picture(p.width, p.height);
  lay(q, sheets.get(file), move(-p.x, -p.y));
  const scale = grass ? S / 80 : S * p.blocksWide / p.width;
  lay(page, q, chain(move(x, y), chain(sized(scale), move(-p.hingeX, -p.hingeY))), { dark });
}

export function spirit(page, who, x, y, pose, glow, hook) {
  const scale = .8 * S / 100, o = { who, pose, scale, x, y, glow, time: .3 };
  if (hook) {
    const swing = Mask.POSE.swing, s = Mask.handsOf(who, swing).shoulder;
    const to = Math.atan2(hook[0]-x-s[0]*scale, hook[1]-y+s[1]*scale) * 180 / Math.PI;
    o.pose = { ...swing, arms: [[to-10,to+8], swing.arms[1]] };
    const [hx,hy] = Mask.handIn(o);
    stamp(page,'hook',...hook);
    lay(page, drawn(Bell.thread(hx,hy,...hook,{time:.3}), W, 320), move(0,0));
  }
  lay(page, drawn(Mask.spirit({...o,x:130,y:212}), 260, 260), move(x-130,y-212));
}

const views = { whitewood: {
  // Show a forked stress crack between the two surface glints at game size.
  origin: [867,290],
  sky: [['#94b7d4','#e5e2d5'],['#122042','#3a5e82']],
  // Left edge (Blocks), exposed material, lit lip, start and end height.
  ledges: [
    [0, 'snow', '#e6eff5', 227, 304],
    [7, 'frozen-soil', '#7d909e', 304, 304],
    [12, 'ice', '#d4ebf4', 227, 227],
    [19, 'earth', '#bcd585', 227, 227]
  ],
  cast: [['wick',3,'idle'],['reed',8,'swing'],['tallow',15,'run'],['glim',22,'idle']],
  lamp: 11, hook: 11, under: 'frozen-soil',
  depth: { snow: 152, ice: 235 },
  gleam: P('M963 360L1075 237H1090Z M1001 335L1089 243L1094 244Z M1260 412L1395 237H1406Z','#d4ebf4')
}, dunes: {
  origin: [420,81],
  sky: [['#67adc0','#ede4c8'],['#1b2350','#57648c']],
  ledges: [
    [0, 'earth', '#bcd585', 304, 304],
    [5, 'sand', '#e6dba9', 304, 304],
    [12, 'packed-sand', '#cab382', 304, 304],
    [16, 'sandstone', '#a38968', 304, 304],
    [19, 'cut-sandstone', '#b89f7d', 227, 227]
  ],
  cast: [['glim',2,'idle'],['wick',8,'run'],['reed',12.7,'swing'],['tallow',21,'idle']],
  lamp: 17, hook: 15.7, under: 'sandstone',
  depth: { sand: 193, 'packed-sand': 145 }
}};

function scene(view, tiles, light, night, profile) {
  const page = new Picture(W,H), sky = view.sky[+night].map(real);
  const ledges = view.ledges.map(([start,name,lip,y,end],i) => {
    const stop = view.ledges[i+1]?.[0] ?? 25;
    const top = name === 'sand'
      ? x => y - 102*smooth(5,10.2,x/S)*smooth(12,10.2,x/S)
      : x => y + (end-y)*smooth(start+.85,stop-.4,x/S);
    return {start:start*S, stop:stop*S, name, lip:real(lip), top};
  });
  const ledge = x => ledges.find(s => x < s.stop);
  const bulb = view.lamp*S, height = ledge(bulb).top(bulb)-63;
  const lit = (x,y) => light(night, 1, clamp(1-Math.hypot(x-bulb,y-height)/420));
  for (let y = 0; y < H; y++) {
    const air = [...mix(...sky, smooth(0,355,y)),1];
    for (let x = 0; x < W; x++) page.p.set(air, (y*W+x)*4);
  }
  // The same World coordinates feed every filling. No reset at a change of material.
  const f = S * 16, sample = [0,0,0,0];
  for (let x = 0; x < W; x++) {
    const {name,top,lip,start,stop} = ledge(x), snow = name === 'snow';
    const y0 = top(x), depth = view.depth[name];
    const roll = snow ? Math.sqrt(smooth(0, 2.6*S, stop-x)) : 1;
    const bottom = depth ? y0+roll*(depth+13*Math.sin(x/63)+6*Math.cos(x/21)) : H+10;
    const side = start && x-start < 4 ? ledge(start-1).top(start-1) : 0;
    const u = (x+view.origin[0])%f * 1160/f;
    const grain = Math.sin(.13*x) + .65*Math.sin(.43*x) + .46*Math.sin(.73*x);
    const bevel = snow ? 7 + 3*Math.sin(x/23) + 2*Math.cos(x/8)
      : name === 'sand' ? Math.max(0, 4 + 4*grain)
      : name === 'packed-sand' ? Math.max(0, 3 + 3*grain) : 5;
    for (let y = Math.floor(y0); y < H; y++) {
      const d = y-y0, q = tiles[y > bottom ? view.under : name].q;
      q.at(clamp(u,.5,q.w-.5), (y+view.origin[1])*q.h/f, sample);
      const edge = d < 3 || y < side ? ink : d < bevel+3 ? lip : sample;
      const m = lit(x,y), i = (y*W+x)*4;
      const lee = name === 'sand' ? .19*smooth(0,9,x-10.2*S+.64*d)*smooth(12,11.5,x/S) : 0;
      const shade = 1 - .45*smooth(105,365,d) - .29*smooth(24,0,y-bottom)*(y>bottom)
        - (snow ? .14*smooth(25,0,bottom-y)*(y<=bottom) : 0)
        - lee*smooth(110,0,d);
      for (let k = 0; k < 3; k++) page.p[i+k] = edge[k]*m[k]*shade;
      page.p[i+3] = 1;
      if (profile) profile.p[i+3] = 1;
    }
  }
  if (view.gleam) lay(page,drawn(view.gleam,W,H),move(0,0),{dark:lit(1270,275),much:.75});
  const meadow = ledges.find(s => s.name === 'earth');
  for (let x = meadow.start; x < meadow.stop; x+=S) for (const part of ['tl','tr']) {
    const y = meadow.top(x);
    const name = 'turf-'+part+'-level-'+(1+x/S%4);
    stamp(page,name,x+S/2,y+S/2,lit(x,y));
    if (profile) stamp(profile,name,x+S/2,y+S/2);
  }
  // A small bloom over the lamp, separate from the light falling on the Blocks.
  for (let y = height-88; y < height+88; y++) for (let x = bulb-88; x < bulb+88; x++) {
    const r = Math.hypot(x-bulb,y-height);
    const glow = (night ? .23 : .035) * (Math.exp(-r*r/490) + .3*smooth(88,0,r));
    const j = (Math.floor(y)*W+x)*4;
    page.p[j] += glow; page.p[j+1] += glow*.76; page.p[j+2] += glow*.4;
  }
  stamp(page,'painted-lamp',bulb,height+63,lit(bulb,height));
  stamp(page,'painted-lamp-light',bulb,height+63);
  for (const [who,b,pose] of view.cast) {
    const x = b*S, hook = pose === 'swing' ? [view.hook*S,63] : null;
    spirit(page,who,x,ledge(x).top(x)+(hook ? -45 : pose==='run' ? 6 : 0),pose,night ? .3 : .075,hook);
  }
  return page;
}

// Keep the repeat plain. Show the three loose carvings once, on separate courses.
function ruin(page, y, labels, tile, {sheet: cuts, parts}, light) {
  const wall = new Picture(16*S, cuts.h), left = 60, right = W - wall.w - left;
  labels.push([left,y+15,'Loose stones    /    160 px per Block',19,'#eae6d8']);
  labels.push([right,y+15,'On a ruin wall    /    77 px per Block',19,'#eae6d8']);
  lay(page, cuts, move(left,y+52));
  lay(wall, tile, sized(wall.w/tile.w));
  for (const [name,x,v] of [['lizard',234,90],['bucket-bird',930,178],['pot-mouse',614,442]]) {
    const {box:[l,t,r,b],pivot:[px,py]} = parts[name];
    const q = new Picture(r-l,b-t);
    lay(q, cuts, move(-l,-t));
    lay(wall, q, chain(move(x,v),chain(sized(S/160),move(l-px,t-py))));
  }
  lay(page, wall, move(right,y+52), {dark:light(false,1,0,.9)});
}

export function proofs(land, tiles, light, carvings) {
  repeats(land, tiles);
  tiles.earth = {q: Picture.open(path('art/meadow-cuts/earth-cuts.png'))};
  const view = views[land], strip = (H+50)*3, labels = [];
  const page = sheet(W,strip+240+(carvings ? carvings.sheet.h+80 : 0));
  const profile = new Picture(W,H);
  const day = scene(view,tiles,light,false,profile), night = scene(view,tiles,light,true);
  for (let i = 0; i < 3; i++) {
    const y = i*(H+50);
    labels.push([22,y+12,['Bright','Dim with lamp','One third light, greyscale'][i],19,'#eae6d8']);
    labels.push([W-215,y+12,'77 px per Block',18]);
    if (i === 2) for (let k = 0; k < day.p.length; k += 4) {
      const v = (.2126*day.p[k] + .7152*day.p[k+1] + .0722*day.p[k+2])/3;
      day.p[k] = day.p[k+1] = day.p[k+2] = v;
    }
    page.p.set((i === 1 ? night : day).p,(y+50)*W*4);
  }
  labels.push([22,strip+12,'Walking edge alone',19,'#eae6d8']);
  for (let i = 0; i < W*190; i++) {
    const v = .83*(1-profile.p[(i+W*161)*4+3]), j = (i+W*(strip+50))*4;
    page.p[j] = page.p[j+1] = page.p[j+2] = v;
  }
  if (carvings) ruin(page,strip+240,labels,tiles['cut-sandstone'].q,carvings,light);
  save(page, land+'-ground', labels);
}
