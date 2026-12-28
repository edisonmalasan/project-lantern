// W5 review. Draw only from the exported sheets and their lists.
import { readFileSync } from 'node:fs';
import { Picture, chain, clamp, lay, move, sized, smooth } from './painted.mjs';
import { mix, real } from './drawn.mjs';
import { save, stamp, spirit } from './side-ground-view.mjs';

const path = file => new URL('../' + file, import.meta.url);
const S = 77, W = 18*S, H = 618;
const cool = [.066,.116,.143], ink = real('#0b111b');
const foot = x => 430 + S*smooth(5.3,7.3,x/S)*smooth(12.9,11.3,x/S);
const soilAt = x => 495 + 7*Math.cos(x/47) + 5*Math.sin(x/15);

// Keep the same anchors when going from game size to the black strip.
export function atlas(file) {
  const sheet = Picture.open(path(file+'.png')), {parts, trees, per} = JSON.parse(readFileSync(path(file+'.json')));
  const pieces = {};
  for (const [name,{box:[l,t,r,b],pivot:[u,v]}] of Object.entries(parts)) {
    const q = new Picture(r-l,b-t);
    lay(q, sheet, move(-l,-t));
    pieces[name] = {q, pivot:move(l-u,t-v)};
  }
  return (page, name, x, y, dark, much=1, pixels=S) => {
    for (const [piece,right,up,k,flip] of trees[name] ?? [[name,0,0,1,0]]) {
      const {q,pivot} = pieces[piece], s = k*pixels/per;
      const place = move(x+right*pixels, y-up*pixels);
      lay(page, q, chain(place,chain(sized(flip ? -s : s, s),pivot)), {dark, much});
    }
  };
}

function landscape(spec, light, night, mint, fir, snow, soil) {
  const page = new Picture(W,H), sky = spec.sky[+night].map(real);
  const day = night ? spec.dim : spec.day, lamp = 10.6*S, bulb = foot(lamp)-63;
  const lit = (x,y,base) => light(day,1,Math.max(0,1-Math.hypot(x-lamp,y-bulb)/370),1.25,base);
  for (let y=0; y<H; y++) {
    const air = [...mix(...sky,smooth(0,510,y)),1];
    for (let x=0; x<W; x++) page.p.set(air,(y*W+x)*4);
  }
  // Distant trees have no dark rim. Give them the sky haze and no local lamp.
  for (const [i,b] of [[1,2.1],[2,6.5],[3,13.3]]) {
    // Plant the full width of the distant trunk below the foreground slope.
    mint(page,'birch-'+i,b*S,foot(b*S)+34,light(day,1,0,1),.44);
  }
  for (const [tall,b] of [[6,.65],[7,17.5]]) {
    fir(page,'fir-'+tall,b*S,foot(b*S),lit(b*S,foot(b*S)));
  }
  for (const [name,b] of [['boulder-1',2.1],['boulder-2',13.45],['mint-1',4.5],['mint-2',9.5],['mint-3',14.5]]) {
    const x = b*S, y = foot(x);
    mint(page,name,x,y+1,lit(x,y-34));
  }

  // The ground covers the feet. Cool the snow and darken the soil with depth.
  const sample = [0,0,0,0], snowLip = real('#e6eff5'), soilLip = real('#7d909e');
  for (let x=0; x<W; x++) {
    const edge = foot(x), seam = soilAt(x), top = edge<seam ? snowLip : soilLip;
    for (let y=Math.round(edge); y<H; y++) {
      const d = y-edge, tile = y<seam ? snow : soil;
      tile.at(clamp((x+21)%(16*S)*tile.w/(16*S),.5,tile.w-.5), (y+50)*tile.h/(16*S),sample);
      const lip = edge<seam ? 9 + 2*Math.sin(x/17) + 2*Math.cos(x/9) : 6;
      const rgb = d<2.5 ? ink : d<lip ? top : sample;
      const shade = (1-.6*smooth(24,210,d)) * (1-.22*smooth(23,0,Math.abs(y-seam)));
      const m = lit(x,y,cool), j=(y*W+x)*4;
      for (let k=0; k<3; k++) page.p[j+k] = rgb[k]*shade*m[k];
    }
  }
  for (const [name,b,d] of [['root-1',.65,4],['pebble-1',3.2,50],['pebble-2',3.68,43],['root-2',5.8,6],
    ['pebble-3',7.7,55],['pebble-1',10.9,56],['root-3',13.7,10],['pebble-2',16.3,69]]) {
    const x = b*S, y = Math.max(soilAt(x),foot(x)+15)+d;
    mint(page,name,x,y,lit(x,y,cool).map(v=>v*.68),.68);
  }

  for (let y=Math.floor(bulb)-80; y<bulb+80; y++) for (let x=Math.floor(lamp)-80; x<lamp+80; x++) {
    const r = Math.hypot(x-lamp,y-bulb), i = (y*W+x)*4;
    const a = (night ? .24 : .035) * (Math.exp(-r*r/490) + .3*smooth(80,0,r));
    page.p[i] += a; page.p[i+1] += .76*a; page.p[i+2] += .4*a;
  }
  stamp(page,'painted-lamp',lamp,bulb+63,lit(lamp,bulb));
  stamp(page,'painted-lamp-light',lamp,bulb+63);
  for (const [who,b] of [['wick',3.3],['reed',8.15],['glim',15.7]]) {
    spirit(page,who,b*S,foot(b*S),'idle',night ? .3 : .075);
  }
  return page;
}

export function viewMint(spec, dir, out, light) {
  const mint = atlas(out), fir = atlas(dir+'plants-cuts');
  const snow = Picture.open(path(dir+'snow-cuts.png')), soil = Picture.open(path(dir+'frozen-soil-cuts.png'));
  const strip = H+46, page = new Picture(W,strip*3+226), labels = [];
  for (let i=0; i<page.p.length; i+=4) page.p[i+3] = 1;
  const day = landscape(spec,light,false,mint,fir,snow,soil);
  for (const [i,title] of ['Bright','Dim with lamp','One third light, greyscale'].entries()) {
    const scene = i===1 ? landscape(spec,light,true,mint,fir,snow,soil) : day;
    if (i===2) for (let j=0; j<scene.p.length; j+=4) {
      const v = (.2126*scene.p[j]+.7152*scene.p[j+1]+.0722*scene.p[j+2])/3;
      scene.p[j] = scene.p[j+1] = scene.p[j+2] = v;
    }
    page.p.set(scene.p,(strip*i+46)*W*4);
    labels.push([20,strip*i+10,title,19,'#eae6d8'], [W-206,strip*i+10,'77 px per Block',18]);
  }
  const y = strip*3;
  labels.push([22,y+13,'Frost mint    /    160 px per Block',18], [650,y+13,'Bag icon',18], [868,y+13,'Snow boulders',18]);
  for (let i=1; i<=3; i++) mint(page,'mint-'+i,122+(i-1)*192,y+194,1,1,160);
  stamp(page,'painted-icon-frost-mint',691,y+126);
  mint(page,'boulder-1',986,y+194,1,1,160);
  mint(page,'boulder-2',1238,y+194,1,1,160);
  save(page,'whitewood-frost-mint',labels);
}
