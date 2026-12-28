// Lost Postman, #96. Pose the saved cuts at the same scale as the Night twins.
import assert from 'node:assert/strict';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import { readPng } from './sheet.mjs';
import { Picture, lay, move, sized, turned, chain } from './painted.mjs';
import { drawn, real } from './drawn.mjs';
import { signal, dangers } from './painted-light.mjs';
import { light } from './night-twin-view.mjs';
import { background } from './trap-views.mjs';
import { save, spirit } from './side-ground-view.mjs';

const Mask=createRequire(import.meta.url)('../art/mask-art.js');
const B=77, scale=B/160;
const compose=(...m)=>m.reduce(chain);
const at=([a,b,c,d,e,f],[x,y])=>[x*a+y*c+e,x*b+y*d+f];
const hinge=p=>move(-p.hingeX,-p.hingeY);

// Leg positions, bag drop, and clockwise angles of the pieces change together.
// All angles are absolute so the stamp can stay level and the badge upright.
export const poses={
  step:{lean:14,feet:[-38,0,24,0],bag:[-4,10,-9],cap:7,arm:38,cards:33},
  pass:{lean:11,feet:[8,-13,-15,0],bag:[-7,16,-3],cap:4,arm:32,cards:27},
  warn:{lean:5,feet:[-30,0,23,0],bag:[0,19,-6],cap:-3,arm:-129,cards:-31,tint:true},
  release:{lean:18,feet:[-30,0,23,0],bag:[-10,12,-16],cap:9,arm:-8},
  rest:{lean:11,feet:[-23,0,19,0],bag:[0,14,-2],cap:9,arm:61},
  lower:{lean:6,feet:[-23,0,19,0],bag:[-2,48,6],cap:11,arm:53,peace:true},
  follow:{lean:3,feet:[-36,0,25,0],bag:[-8,72,5],cap:12,clasp:true,peace:true},
  close:{lean:0,feet:[6,0,-14,-12],bag:[-10,72,-4],cap:15,clasp:true,peace:true},
  wait:{lean:0,feet:[-19,0,17,0],bag:[-8,72,0],cap:12,clasp:true,peace:true},
  ready:{lean:0,feet:[-23,0,20,-12],bag:[-10,72,-4],cap:8,arm:-6,stamp:true,peace:true},
  stamp:{lean:4,feet:[-23,0,20,0],bag:[-8,72,2],cap:14,arm:10,stamp:true,peace:true},
  doff:{lean:-6,feet:[-20,0,17,0],bag:[0,74,4],cap:-12,arm:-14,doff:[55,-4]},
  bow:{lean:48,feet:[-20,0,17,0],bag:[-38,62,16],cap:22,arm:56,doff:[32,10]}
};

function put(page,cuts,rgb) {
  return function(id,root,x,y,angle=0,tint=false,zoom=1) {
    const p=cuts.get(id);
    assert(p,'Unknown cut '+id);
    const m=compose(root,move(x,y),turned(angle),sized(zoom),hinge(p));
    if (tint) lay(page,signal(p.q,rgb,dangers[p.signal]),m);
    else lay(page,p.q,m,{dark:p.ownLight?1:rgb});
    return m;
  };
}

export function actor(page,cuts,pose,x,y,rgb,left=false) {
  const draw=put(page,cuts,rgb), root=compose(move(x,y),sized(left?-scale:scale,scale));
  const body=cuts.get('postman-body'), [hx,hy]=body.hip;
  const m=compose(move(hx-body.hingeX,hy-body.hingeY),turned(pose.lean),move(-hx,-hy));
  const pos=p=>at(m,p);
  const [a,b,c,d]=pose.feet;
  draw('postman-leg',root,a,b);
  draw('postman-leg',root,c,d);
  const [bx,by]=pos(body.strap), [dx,dy,tilt]=pose.bag;
  if (dy>25) {
    const degrees=Math.atan2(-dx,dy)*180/Math.PI;
    draw('postman-strap',chain(root,compose(move(bx,by),turned(degrees),sized(1,Math.hypot(dx,dy)/80))),0,0);
  }
  draw('postman-bag',root,bx+dx,by+dy,tilt);
  const palm=pose.stamp && draw('postman-palm',root,...pos(body.far));
  lay(page,body.q,chain(root,m),{dark:rgb});
  if (!pose.doff) draw('postman-cap',root,...pos(body.cap),pose.cap);
  if (pose.clasp) draw('postman-hands-follow',root,...pos(body.shoulder));
  else {
    const arm=draw('postman-arm-throw',root,...pos(body.shoulder),pose.arm);
    const [u,v]=cuts.get('postman-arm-throw').hand;
    const hand=compose(arm,move(u,v),turned(-pose.arm));
    if (pose.cards!==undefined) draw('postman-fan-cards',hand,0,0,pose.cards,pose.tint);
    if (pose.stamp) {
      const seal=draw('postman-stamp',hand,0,0);
      const [x,y]=at(seal,cuts.get('postman-stamp').base);
      const [px,py]=at(palm,cuts.get('postman-palm').pad);
      assert(pose.feet[3]<0 ? py-y>6 : Math.hypot(px-x,py-y)<2,'Stamp misses the open hand');
    }
    if (pose.doff) draw('postman-cap',hand,...pose.doff,pose.cap);
    if (pose.stamp || pose.doff || pose.cards!==undefined) draw('postman-grip',hand,0,0,pose.arm);
  }
  if (pose.peace) draw('letter-hand',root,-19,-318,0,false,.55);
}

// MothFan numbers shots from the lower one for a shot due right. Flip Y for the page.
export const shots=(aim=0)=>[aim+15,aim,aim-15];
export function fan(page,cuts,x,y,warning,aim=0,travel=0) {
  const draw=put(page,cuts,1), origin=compose(move(x,y),sized(scale));
  for (const angle of shots(aim)) {
    const line=chain(origin,turned(angle));
    if (warning) draw('postman-needle',line,130,0);
    else draw('letter-fly',line,travel*160,0);
  }
}

function carrier(page,cuts,x,y,rgb,glow) {
  const pose={...Mask.POSE.idle,arms:[[69,103],[-12,18]]};
  const o={who:'reed',x:130,y:212,scale:.8*B/100,pose,weapon:null,glow,time:.3};
  lay(page,drawn(Mask.spirit(o),260,260),move(x-o.x,y-o.y));
  const [u,v]=Mask.handIn(o);
  put(page,cuts,rgb)('letter-hand',compose(move(x-o.x+u,y-o.y+v),sized(scale)),0,0,9);
}

const rows=[
  ['Bright   /   Long Meadow','meadow',false],
  ['Dim   /   Long Meadow','meadow',true],
  ['Dim by lamplight   /   Sunk City','city',true],
  ['Grey at one-third light','city',false]
];
const width=32*B, floor=265, h=floor+52, head=60;
export function proof(cuts,keys,write) {
  const all=new Picture(width,head+h*4), ink=[...real('#0b111b'),1];
  for (let i=0;i<all.p.length;i+=4) all.p.set(ink,i);
  const pale='#f3ead2', mist='#c7d5d8';
  const labels=[[20,10,'Lost Postman',26,pale],[width-177,17,'77 px per Block',16,mist],
    [491,17,'The throw',18,pale,true],[1150,17,'The carrier',18,pale,true],
    [1930,17,'Delivery',18,pale,true],[2225,17,'Address',18,pale,true]];
  for (const [i,[title,land,dim]] of rows.entries()) {
    const warm=i===2, y=head+i*h, lamps=warm?[.75,4,9,13,17,21,25,28,31]:[.75,31];
    const page=background(width,h,floor,dim,lamps);
    const rgb=x=>light(land,dim,warm?.36:1,dim?Math.max(0,1-Math.min(...lamps.map(l=>Math.abs(x/B-l)))/7):0);
    const root=(x,up=0)=>compose(move(x,floor-up),sized(scale));
    const show=(x,id)=>actor(page,cuts,keys[id],x,floor,rgb(x));
    const draw=(x,id,up=0,turn=0)=>put(page,cuts,rgb(x))(id,root(x,up),0,0,turn);
    const label=(x,s)=>labels.push([x,y+floor+19,s,15,mist,true]);
    labels.push([18,y+9,title,16,'#ffffff']);
    spirit(page,'wick',54,floor,'idle',dim?.3:.075);
    show(184,'step'); label(184,'Walk');
    show(342,'warn'); fan(page,cuts,342,floor-.9*B,true,-15);
    label(385,'Warns   /   0.6 s');
    show(553,'release'); fan(page,cuts,553,floor-.9*B,false,-15,3.2);
    label(600,'Throw'); label(776,'Three paths');
    const back=chain(root(895,86),turned(-10));
    const returned=put(page,cuts,1);
    returned('letter-trail',back,98,0);
    returned('letter-back',back,0,0); label(908,'Batted');
    draw(1000,'letter-ground'); label(1000,'Take');
    show(1110,'lower'); label(1110,'Lower');
    show(1230,'follow'); label(1230,'Follow');
    carrier(page,cuts,1330,floor,rgb(1330),dim?.3:.075); label(1338,'Carry');
    show(1480,'ready'); show(1620,'stamp'); label(1550,'Waiting   /   stamp');
    const door=cuts.get('delivery-door');
    put(page,cuts,rgb(1790))('door-halo',root(1790),door.halo[0]-door.hingeX,door.halo[1]-door.hingeY,0,false,3.25);
    draw(1790,'delivery-door'); label(1790,'Door   /   2 × 3');
    show(1936,'doff'); label(1945,'Cap off');
    show(2090,'bow'); label(2110,'Bow   /   1.5 s');
    draw(2240,'address-mark',98,-9); draw(2240,'address-friend',46,-9); label(2240,'Own   /   friend');
    spirit(page,'reed',width-75,floor,'idle',dim?.3:.075);
    if (i===3) for (let j=0;j<page.p.length;j+=4) {
      const grey=(page.p[j]*.2126+page.p[j+1]*.7152+page.p[j+2]*.0722)/3;
      page.p.fill(grey,j,j+3);
    }
    all.p.set(page.p,y*width*4);
  }
  if (write) save(all,'lost-postman',labels);
  const path=fileURLToPath(new URL('../pictures/lost-postman.png',import.meta.url));
  const saved=readPng(path), expected=all.bytes();
  assert.deepEqual([saved.width,saved.height],[width,all.h]);
  for (let i=0;i<4;i++) {
    const y=head+h*i, a=4*width*(y+34), b=4*width*(y+floor+12);
    assert(expected.data.subarray(a,b).equals(saved.data.subarray(a,b)),'Stale proof row '+i);
  }
  console.log('Four game-size light rows match the saved picture.');
}
