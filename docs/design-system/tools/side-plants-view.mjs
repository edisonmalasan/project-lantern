// Art review only. Same camera, placements and packed pivots in all three rows.
import { Picture, smooth } from './painted.mjs';
import { nearestDanger } from './painted-light.mjs';
import { mix, real } from './drawn.mjs';
import { atlas } from './frost-mint-view.mjs';
import { save, spirit, stamp } from './side-ground-view.mjs';

const S = 77, W = 12*S, H = 550, foot = 490, bulb = foot-63;
const gutter = 12, caption = 44;
const layouts = {
  whitewood: {
    lamp: 7.2, lip: '#e6eff5',
    plants: [['fir-6',1.7], ['mint-1',3.5], ['mint-2',6.1], ['mint-3',10.5], ['boulder-2',11.55]],
    players: [['wick',4.65], ['reed',8.55,10.5]]
  },
  dunes: {
    lamp: 6.3, lip: '#e6dba9',
    plants: [['palm-6',2.45], ['thornbush',.9], ['saltwort',5.12],
      ['cactus-3',7.55], ['cactus-2',10.2], ['cactus-1',11.32]],
    players: [['glim',3.62], ['tallow',8.68]]
  }
};

function scene(layout, spec, tile, tree, herb, light, night) {
  const page = new Picture(W,H), sky = spec.sky[+night].map(real);
  const sun = night ? spec.dim : spec.day, lamp = layout.lamp*S;
  const range = (x,y) => Math.hypot(x-lamp,y-bulb);
  const lit = (x,y) => light(sun,1,Math.max(0,1-range(x,y)/370));
  for (let y=0; y<foot; y++) {
    const air = [...mix(...sky,smooth(0,foot,y)),1];
    for (let x=0; x<W; x++) page.p.set(air,(y*W+x)*4);
  }
  // Light the assembled tree pixel by pixel so the lamp reaches only its foot.
  const layer = new Picture(W,foot);
  for (const [name,b] of layout.plants) {
    const draw = name.startsWith('mint-') || name.startsWith('boulder-') ? herb : tree;
    draw(layer,name,b*S,foot+1,1);
  }
  const ink = real('#0b111b'), lip = real(layout.lip), sample = [0,0,0,0];
  for (let y=0; y<H; y++) for (let x=0; x<W; x++) {
    const j = (y*W+x)*4, m = lit(x,y), d = y-foot;
    if (d<0) {
      const a = layer.p[j+3];
      for (let k=0; k<3; k++) page.p[j+k] = layer.p[j+k]*m[k]+page.p[j+k]*(1-a);
    } else {
      tile.at((x+20)*tile.w/(16*S),(d+20)*tile.h/(16*S),sample);
      const colour = d<3 ? ink : d<8+2*Math.sin(x/15) ? lip : sample;
      for (let k=0; k<3; k++) page.p[j+k] = colour[k]*m[k];
      page.p[j+3] = 1;
    }
    const r = range(x,y);
    if (r<80) {
      const glow = (night ? .24 : .035)*(Math.exp(-r*r/490)+.3*smooth(80,0,r));
      page.p[j] += glow; page.p[j+1] += glow*.76; page.p[j+2] += glow*.4;
    }
  }
  stamp(page,'painted-lamp',lamp,foot,lit(lamp,bulb));
  stamp(page,'painted-lamp-light',lamp,foot);
  for (const [who,b,hook] of layout.players) {
    spirit(page,who,b*S,hook ? 326 : foot,hook ? 'swing' : 'idle',night ? .3 : .075,hook && [hook*S,90]);
  }
  return page;
}

// The cut check measures the middle of each piece. Also inspect the complete
// prick box (Cactus.Overlaps) through the joins, shoulders and flower.
function prickWidths(draw) {
  for (const h of [1,2,3]) {
    const cactus = new Picture(100,h*S);
    draw(cactus,'cactus-'+h,50,cactus.h,1);
    const top = Math.ceil((h-Math.min(h,2.5))*S-.5);
    const widths = [];
    for (let y=top; y<cactus.h; y++) {
      let covered = 0;
      for (let x=27; x<73; x++) if (cactus.p[(y*cactus.w+x)*4+3]>=.5) covered++;
      widths.push(covered);
    }
    console.log('cactus-'+h, 'solid pixels of 46 across the prick box at 77 px per Block',
      {first:widths[0], belowTop21:widths[21], middle:widths[Math.floor(widths.length/2)], last:widths.at(-1),
        shortRows:widths.filter(w=>w<46).length});
  }
}

export function compare(lands, light) {
  const page = new Picture(2*W+gutter,3*(H+caption)), labels = [];
  for (let i=3; i<page.p.length; i+=4) page.p[i] = 1;
  for (const [land,layout] of Object.entries(layouts)) {
    const wood = land==='whitewood', left = wood ? 0 : W+gutter;
    const spec = lands[land], dir = 'art/'+land+'-cuts/';
    const tile = Picture.open(new URL('../'+dir+spec.ground+'-cuts.png',import.meta.url));
    const tree = atlas(dir+'plants-cuts'), herb = wood && atlas(dir+'frost-mint-cuts');
    if (!wood) prickWidths(tree);
    for (const [row,title] of ['Bright','Dim with lamp','One third light, greyscale'].entries()) {
      const panel = scene(layout,spec,tile,tree,herb,light,row===1);
      if (row===2) for (let i=0; i<panel.p.length; i+=4) {
        const v = (.2126*panel.p[i]+.7152*panel.p[i+1]+.0722*panel.p[i+2])/3;
        panel.p[i] = panel.p[i+1] = panel.p[i+2] = v;
      }
      const y = row*(H+caption);
      for (let v=0; v<H; v++) page.p.set(panel.p.subarray(v*W*4,(v+1)*W*4),((y+caption+v)*page.w+left)*4);
      labels.push([left+16,y+10,(wood ? 'Whitewood' : 'Singing Dunes')+'    /    '+title,18,'#eae6d8'],
        [left+W-178,y+10,'77 px per Block',17]);
    }
  }
  save(page,'side-plants',labels);
  const result = Picture.open(new URL('../pictures/side-plants.png',import.meta.url));
  const {best,of} = nearestDanger(result,[[1,1,1]]);
  console.log('Finished comparison',best.toFixed(2),of);
  if (best<8) throw new Error('Comparison too near '+of);
}
