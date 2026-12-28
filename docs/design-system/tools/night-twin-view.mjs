// Night of Lost Things at 77 px/Block. Assemble the cuts read from the saved sheet.
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';
import { Picture, lay, move, sized, turned, chain } from './painted.mjs';
import { readPng } from './sheet.mjs';
import { real, drawn, L, P } from './drawn.mjs';
import { signal, dangers } from './painted-light.mjs';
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

// CrossUmbrella.At moves an axis-aligned 0.9 square between two centres.
// The diagonal sides touch the outer corners. Never rotate the square.
export function lane(dx,dy,r) {
  const x=Math.abs(dx), y=Math.abs(dy);
  return [[-r,-r],[r,-r],[x+r,y-r],[x+r,y+r],[x-r,y+r],[-r,r]]
    .map(([u,v])=>[dx<0?-u:u,dy<0?-v:v]);
}

function dive(page,tile,x,y,dx,dy) {
  const angle=Math.atan2(dy,dx)*180/Math.PI;
  const length=Math.hypot(dx,dy), r=.45*B;
  const path='M'+lane(dx,dy,r).map(p=>p.join(' ')).join('L')+'Z';
  const mx=Math.min(0,dx)-r-3, my=Math.min(0,dy)-r-3;
  const hull=drawn(P(path,'#f3443b','fill-opacity=".13"')+L(path,'#0b111b',4)+L(path,'#f3443b',2),
    Math.ceil(Math.abs(dx)+2*r+6),Math.ceil(Math.abs(dy)+2*r+6),{x:-mx,y:-my});
  lay(page,hull,move(x+mx,y+my));
  const count=Math.max(1,Math.round(length/B)), step=length/count;
  for (let i=0;i<count;i++) lay(page,tile.q,compose(move(x,y),turned(angle),
    move(step*(i+.5),0),sized(step/tile.width,scale),move(-tile.hingeX,-tile.hingeY)));
}

function pose(page,cuts,name,x,y,rgb,{turn=0,left=false,glint=false,stitch,pulse=0,wait=false,warn=false}={}) {
  const body=cuts.get(name);
  const paint=(part,at)=>{
    if (warn && part.signal && !part.ownLight) lay(page,signal(part.q,rgb,dangers[part.signal]),at);
    else lay(page,part.q,at,{dark:part.ownLight?1:rgb});
  };
  function attach(id,parent,u,v) {
    const item=cuts.get(id), m=chain(parent,move(u-item.hingeX,v-item.hingeY));
    paint(item,m);
    return m;
  }
  function mark(part,m) {
    const badge=cuts.get('stitch-'+stitch);
    const [u,v]=point(m,part.stitch);
    // Turn the anchor with its parent but keep the stitches upright.
    const stamp=compose(move(u,v),sized(scale),move(-badge.hingeX,-badge.hingeY));
    lay(page,badge.q,stamp,{dark:rgb.map(c=>c+pulse*Math.max(0,1-c))});
  }
  const root=compose(move(x,y),sized(left?-scale:scale,scale),turned(turn));
  const at=chain(root,move(-body.hingeX,-body.hingeY));
  if (wait) attach('wait-glow',root,0,0);
  if (body.lace && warn) attach('boot-kick',root,0,0);
  paint(body,at);
  if (body.lace) {
    attach('boot-sole-warn',root,0,0);
    const lace=attach('boot-lace-taut',at,...body.lace);
    if (warn) attach('boot-lace-glint',lace,...cuts.get('boot-lace-taut').glint);
  }
  if (body.nose) attach('umbrella-nose-warn',at,...body.nose);
  if (body.stitch) mark(body,at);
  if (body.bow) {
    const tag=cuts.get('odd-key-tag'), [u,v]=point(at,body.bow);
    const hangs=compose(move(u,v),sized(left?-scale:scale,scale),move(-tag.hingeX,-tag.hingeY));
    paint(tag,hangs);
    mark(tag,hangs);
    if (glint) attach('odd-key-glint',at,...body.glint);
  }
}

const rows=[
  ['Bright   /   Long Meadow','meadow',false],
  ['Dim   /   Long Meadow','meadow',true],
  ['Dim by lamplight   /   Sunk City','city',true],
  ['Grey at one-third light','city',false]
];
const w=30*B, head=66, floor=204, h=floor+56;
const pale='#f3ead2', mist='#c7d5d8';
export function proof(cuts,write) {
  const bottom=head+h*rows.length;
  const all=new Picture(w,bottom+139), ink=[...real('#0b111b'),1];
  for (let i=0;i<all.p.length;i+=4) all.p.set(ink,i);
  const labels=[[20,13,'Night of Lost Things',26,pale],[w-184,21,'77 px per Block',16,mist],
    [612,20,'Calm   /   the stitch stays with the pair',17,mist,true],
    [1240,20,'Cross Boot',18,pale,true],[1837,20,'Cross Umbrella',18,pale,true]];
  for (const [row,[title,land,night]] of rows.entries()) {
    const y=head+h*row, warm=row===2;
    const lamps=warm?[.8,6.5,14.3,21,28]:[.8,w/B-1];
    const page=background(w,h,floor,night,lamps);
    const at=x=>light(land,night,warm ? .36 : 1,night?
      Math.max(0,1-Math.min(...lamps.map(l=>Math.abs(x/B-l)))/7):0);
    labels.push([18,y+10,title,16,'#ffffff']);
    function show(x,name,stitch,options={}) {
      const dy=name==='umbrella-stuck' ? (152-cuts.get(name).hingeY)*scale :
        name.startsWith('umbrella-') ? 1.5*B : 0;
      pose(page,cuts,name,x,floor-dy,at(x),{stitch,...options});
    }
    function label(x,text) { labels.push([x,y+floor+21,text,15,mist,true]); }
    spirit(page,'wick',58,floor,'idle',night ? .3 : .075);
    show(194,'glove-walk-1',0); show(282,'glove-walk-2',0,{left:true}); show(370,'glove-wait',1,{wait:true});
    label(238,'Glove   /   scurry'); label(370,'Wait');
    show(510,'hat-walk',1); show(612,'hat-hop',1); label(561,'Hat   /   flee');
    show(762,'odd-key',2); show(870,'odd-key',2,{left:true,glint:true}); label(816,'Odd key   /   tag');
    show(1000,'boot-calm',3); label(1000,'Boot');
    show(1108,'boot-cross',3); label(1108,'Cross');
    show(1223,'boot-cross',3,{warn:true}); label(1292,'Kick   /   0.6 s');
    show(1452,'boot-calmed',3); label(1452,'Calmed');
    show(1562,'umbrella-open',4); label(1562,'Umbrella');
    show(1664,'umbrella-cross-cone',4,{turn:122}); label(1664,'Cross');
    const x0=1780, y0=floor-1.5*B, dx=2.55*B, dy=1.05*B;
    dive(page,cuts.get('umbrella-dive'),x0,y0,dx,dy);
    const a=Math.atan2(dy,dx);
    pose(page,cuts,'umbrella-shut-dart',x0-.2*B*Math.cos(a),y0-.2*B*Math.sin(a),
      at(x0),{turn:90+a*180/Math.PI,stitch:4,warn:true});
    label(1872,'Dive   /   0.7 s');
    show(2061,'umbrella-stuck',4); label(2061,'Stuck');
    pose(page,cuts,'umbrella-open',2151,floor-(152-57)*scale,at(2151),{stitch:4});
    label(2151,'Calmed');
    spirit(page,'reed',w-72,floor,'idle',night ? .3 : .075);
    if (row===3) for (let i=0;i<page.p.length;i+=4) {
      const grey=(page.p[i]*.2126+page.p[i+1]*.7152+page.p[i+2]*.0722)/3;
      page.p.fill(grey,i,i+3);
    }
    all.p.set(page.p,y*w*4);
  }
  // A second pair of the same kind can wear a different mark. Show every
  // possible calm pairing mark without a change of scale or illumination.
  const strip=new Picture(w,139);
  const ground=[...real('#283543'),1];
  for (let i=0;i<strip.p.length;i+=4) strip.p.set(ground,i);
  const samples=['glove-walk-1','hat-walk','odd-key','boot-calm','umbrella-open'];
  const stitches=['Cross','Button ring','Running dots','Chevron','Double bar'];
  for (const [stitch,title] of stitches.entries()) {
    const mid=(stitch+.5)*w/5;
    labels.push([mid,bottom+12,stitch+'    /    '+title,16,mist,true]);
    samples.forEach((name,i)=>{
      const p=cuts.get(name);
      pose(strip,cuts,name,mid+(i-2)*79,119-(152-p.hingeY)*scale,light('city',true,1,0),{stitch});
    });
  }
  all.p.set(strip.p,bottom*w*4);
  if (write) save(all,'night-twins',labels);
  const file=readPng(fileURLToPath(new URL('../pictures/night-twins.png',import.meta.url)));
  const expected=all.bytes();
  assert.deepEqual([file.width,file.height],[w,all.h]);
  // Compare the fully assembled actors. Font rendering is Windows-only.
  for (let r=0;r<rows.length;r++) {
    const y=head+r*h, a=4*w*(y+35), b=4*w*(y+floor+12);
    assert(expected.data.subarray(a,b).equals(file.data.subarray(a,b)),'Stale proof, row '+r);
  }
  const start=(bottom+38)*w*4;
  assert(expected.data.subarray(start).equals(file.data.subarray(start)),'Stale stitch strip');
  console.log('Four rows and 25 stitch placements match the saved game-size picture.');
}
