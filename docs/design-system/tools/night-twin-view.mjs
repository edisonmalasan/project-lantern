// Night of Lost Things at 77 px/Block. Assemble the cuts read from the saved sheet.
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';
import { Picture, lay, move, sized, turned, chain } from './painted.mjs';
import { readPng } from './sheet.mjs';
import { real } from './drawn.mjs';
import { background } from './trap-views.mjs';
import { worldLight } from './traps-step3.mjs';
import { save, spirit } from './side-ground-view.mjs';

const B=77, scale=B/160;
const compose=(...m)=>m.reduce(chain);
const point=([a,b,c,d,e,f],[x,y])=>[x*a+y*c+e,x*b+y*d+f];

// Brightness.Of for Mobs. The live sky is the City's. Also test the two
// planned Meadow skies in lands-look.md with the very same lamp mixing.
export function light(land,dim,d,l) {
  const rgb=worldLight(dim,d,l);
  if (land==='city') return rgb;
  const green=(tone,amount)=>.102+(1.25*tone-.102)*amount**2;
  const day=green(dim ? .37 : .86,d)**4, bulb=green(.97,l)**4;
  const shift=dim?[-.03,0,.04]:[.07,0,-.12];
  return rgb.map((v,i)=>v+shift[i]*1.25*d*d*day/(day+bulb));
}

function pose(page,cuts,name,x,y,rgb,{turn=0,left=false,glint=false,stitch,pulse=0}={}) {
  const body=cuts.get(name);
  const paint=(part,at)=>lay(page,part.q,at,{dark:part.ownLight?1:rgb});
  function mark(part,m) {
    const badge=cuts.get('stitch-'+stitch);
    const [u,v]=point(m,part.stitch);
    // Turn the anchor with its parent but keep the stitches upright.
    const stamp=compose(move(u,v),sized(scale),move(-badge.hingeX,-badge.hingeY));
    lay(page,badge.q,stamp,{dark:rgb.map(c=>c+pulse*Math.max(0,1-c))});
  }
  const root=compose(move(x,y),sized(left?-scale:scale,scale),turned(turn));
  const at=chain(root,move(-body.hingeX,-body.hingeY));
  paint(body,at);
  if (body.stitch) mark(body,at);
  if (body.bow) {
    const tag=cuts.get('odd-key-tag'), [u,v]=point(at,body.bow);
    const hangs=compose(move(u,v),sized(left?-scale:scale,scale),move(-tag.hingeX,-tag.hingeY));
    paint(tag,hangs);
    mark(tag,hangs);
    if (glint) {
      const star=cuts.get('odd-key-glint');
      paint(star,chain(at,move(body.glint[0]-star.hingeX,body.glint[1]-star.hingeY)));
    }
  }
}

const rows=[
  ['Bright   /   Long Meadow','meadow',false],
  ['Dim   /   Long Meadow','meadow',true],
  ['Dim by lamplight   /   Sunk City','city',true],
  ['Grey at one-third light','city',false]
];
const w=1320, head=66, floor=199, h=floor+56;
const pale='#f3ead2', mist='#c7d5d8';
export function proof(cuts,write) {
  const all=new Picture(w,head+h*rows.length), ink=[...real('#0b111b'),1];
  for (let i=0;i<all.p.length;i+=4) all.p.set(ink,i);
  const labels=[[20,13,'Night of Lost Things',26,pale],[w-204,21,'77 px per Block',16,mist]];
  for (const [row,[title,land,night]] of rows.entries()) {
    const y=head+h*row, warm=row===2;
    const lamps=warm?[.8,6.5,14.3]:[.8,w/B-1];
    const page=background(w,h,floor,night,lamps);
    const at=x=>light(land,night,warm ? .36 : 1,night?
      Math.max(0,1-Math.min(...lamps.map(l=>Math.abs(x/B-l)))/7):0);
    labels.push([18,y+10,title,16,'#ffffff']);
    function show(x,name,stitch,options={}) {
      const dy=name==='umbrella-open' ? 1.5*B : 0;
      pose(page,cuts,name,x,floor-dy,at(x),{stitch,...options});
    }
    function label(x,text) { labels.push([x,y+floor+21,text,15,mist,true]); }
    spirit(page,'wick',58,floor,'idle',night ? .3 : .075);
    show(194,'glove-walk-1',0); show(282,'glove-walk-2',0,{left:true}); show(370,'glove-wait',3);
    label(238,'Glove   /   scurry'); label(370,'Wait');
    show(510,'hat-walk',1); show(612,'hat-hop',1); label(561,'Hat   /   flee');
    show(762,'odd-key',2); show(870,'odd-key',2,{left:true,glint:true}); label(816,'Odd key   /   tag');
    show(1010,'boot-calm',3); label(1010,'Boot');
    show(1140,'umbrella-open',4); label(1140,'Umbrella');
    spirit(page,'reed',w-72,floor,'idle',night ? .3 : .075);
    if (row===3) for (let i=0;i<page.p.length;i+=4) {
      const grey=(page.p[i]*.2126+page.p[i+1]*.7152+page.p[i+2]*.0722)/3;
      page.p.fill(grey,i,i+3);
    }
    all.p.set(page.p,y*w*4);
  }
  if (write) save(all,'night-twins',labels);
  const file=readPng(fileURLToPath(new URL('../pictures/night-twins.png',import.meta.url)));
  const expected=all.bytes();
  assert.deepEqual([file.width,file.height],[w,all.h]);
  // Compare the fully assembled actors. Font rendering is Windows-only.
  for (let r=0;r<rows.length;r++) {
    const y=head+r*h, a=4*w*(y+35), b=4*w*(y+floor+12);
    assert(expected.data.subarray(a,b).equals(file.data.subarray(a,b)),'Stale proof, row '+r);
  }
  console.log('Four rows match the saved game-size picture.');
}
