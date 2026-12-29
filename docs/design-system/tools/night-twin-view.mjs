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

// Host coordinates in Blocks, Y up. Only a warning projects a ray.
export function bearing({act,x,y,fromX,fromY,aimX,aimY},bounds) {
  if (act==='Strikes') return [fromX,fromY,aimX-fromX,aimY-fromY];
  if (act!=='Warns') return null;
  let u=aimX-x, v=aimY-y;
  if (Math.hypot(u,v)<.01) { u=0; v=-1; }
  const until=(p,d,a,b)=>d===0?Infinity:Math.max(0,((d>0?b:a)-p)/d);
  const t=Math.min(9/Math.hypot(u,v),until(x,u,bounds.left,bounds.right),until(y,v,bounds.floor,bounds.top));
  return [x,y,t*u,t*v];
}

const arrow='M5 4L26 13L5 22L9 13Z';
const hollow=drawn(L(arrow,'#0b111b',4)+L(arrow,'#f3ead2',2),32,26);
function dive(page,cuts,origin,state,rgb) {
  const line=bearing(state,{left:-10,right:10,floor:.45,top:8});
  if (!line) return;
  const [u,v,across,up]=line, x=origin+u*B, y=floor-v*B, dx=across*B, dy=-up*B;
  const preview=state.act==='Warns', tile=cuts.get('umbrella-dive');
  const angle=Math.atan2(dy,dx)*180/Math.PI;
  const length=Math.hypot(dx,dy), r=.45*B;
  const path='M'+lane(dx,dy,r).map(p=>p.join(' ')).join('L')+'Z';
  const mx=Math.min(0,dx)-r-3, my=Math.min(0,dy)-r-3;
  const fill=preview?'':P(path,'#f3443b','fill-opacity=".13"');
  const hull=drawn(fill+L(path,'#0b111b',4)+L(path,preview?'#f3ead2':'#f3443b',2),
    Math.ceil(Math.abs(dx)+2*r+6),Math.ceil(Math.abs(dy)+2*r+6),{x:-mx,y:-my});
  lay(page,hull,move(x+mx,y+my));
  const count=Math.max(1,Math.round(length/B)), step=length/count;
  const track=chain(move(x,y),turned(angle));
  for (let i=0;i<count && length>0;i++) {
    const mid=chain(track,move(step*(i+.5),0));
    if (preview) lay(page,hollow,chain(mid,move(-16,-13)));
    else lay(page,tile.q,compose(mid,sized(step/tile.width,scale),move(-tile.hingeX,-tile.hingeY)));
  }
  // The Host has already moved X,Y along the dive in a Strikes snapshot.
  const centre=preview ? point(track,[-.2*B,0]) : [origin+state.x*B,floor-state.y*B];
  pose(page,cuts,'umbrella-shut-dart',...centre,rgb,{turn:90+angle,stitch:4,warn:true});
}

export function turning(name,mood,crossAt,clock) {
  const left=crossAt-clock;
  if (mood!=='Calm' || crossAt<=0 || left<=0 || left>8) return {};
  const t=(8-left)%1;
  if (name==='umbrella-open' && t<.2) return {swap:'umbrella-shut-dart'};
  if (name!=='boot-calm') return {};
  if (t<.3) return {lift:14*Math.min(t/.2,(.3-t)/.1)};
  return {squash:Math.min(1,.80+(t-.3))};
}

function pose(page,cuts,name,x,y,rgb,{turn=0,left=false,glint=false,stitch,pulse=0,wait=false,warn=false,lift=0,squash=1}={}) {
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
  const canopy=name.startsWith('umbrella-');
  const root=compose(move(x,y-lift),sized(left?-scale:scale,scale*squash),turned(turn));
  const at=chain(root,canopy ? move(-80,-80) : move(-body.hingeX,-body.hingeY));
  if (canopy) {
    const [u,v]=point(at,[80,80]);
    assert(Math.hypot(u-x,v-y)<1e-6,'Umbrella off its sent centre');
  }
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
const w=38*B, head=66, floor=204, h=floor+56;
const pale='#f3ead2', mist='#c7d5d8';
export function proof(cuts,write) {
  const bottom=head+h*rows.length;
  const all=new Picture(w,bottom+139), ink=[...real('#0b111b'),1];
  for (let i=0;i<all.p.length;i+=4) all.p.set(ink,i);
  const labels=[[20,13,'Night of Lost Things',26,pale],[w-184,21,'77 px per Block',16,mist],
    [612,20,'Calm   /   the stitch stays with the pair',17,mist,true],
    [1280,20,'Boot   /   last 8 s and Cross',18,pale,true],
    [1848,20,'Umbrella   /   last 8 s and Cross',18,pale,true],
    [2325,20,'Target changes sides at release',18,pale,true]];
  for (const [row,[title,land,night]] of rows.entries()) {
    const y=head+h*row, warm=row===2;
    const lamps=warm?[.8,6.5,14.3,21,28,35]:[.8,w/B-1];
    const page=background(w,h,floor,night,lamps);
    const at=x=>light(land,night,warm ? .36 : 1,night?
      Math.max(0,1-Math.min(...lamps.map(l=>Math.abs(x/B-l)))/7):0);
    labels.push([18,y+10,title,16,'#ffffff']);
    function show(x,name,stitch,options={}) {
      const dy=name==='umbrella-stuck' ? .45*B :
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
    for (const [i,time] of [22.16,22.31].entries()) {
      show(1096+86*i,'boot-calm',3,turning('boot-calm','Calm',30,time));
      const {swap}=turning('umbrella-open','Calm',30,time);
      show(1776+82*i,swap??'umbrella-open',4);
    }
    label(1138,'Lift and stamp');
    show(1280,'boot-cross',3); label(1280,'Cross');
    show(1390,'boot-cross',3,{warn:true}); label(1460,'Kick   /   0.6 s');
    show(1600,'boot-calmed',3); label(1600,'Calmed');
    show(1690,'umbrella-open',4,{turn:-9}); label(1690,'Float');
    label(1817,'Snap and open');
    show(1950,'umbrella-cross-cone',4,{turn:122}); label(1950,'Cross');
    dive(page,cuts,2060,{act:'Warns',x:0,y:1.5,aimX:1.2,aimY:1},at(2060));
    label(2157,'Warns   /   right   /   0.7 s');
    dive(page,cuts,2550,{act:'Strikes',fromX:0,fromY:1.5,aimX:-2.52,aimY:.45,x:-.63,y:1.2375},at(2501));
    label(2453,'Strikes   /   left');
    show(2650,'umbrella-stuck',4); label(2650,'Stuck');
    pose(page,cuts,'umbrella-open',2744,floor-.45*B,at(2744),{stitch:4});
    label(2744,'Calmed');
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
      pose(strip,cuts,name,mid+(i-2)*79,119-(name==='umbrella-open'?.45*B:0),light('city',true,1,0),{stitch});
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
