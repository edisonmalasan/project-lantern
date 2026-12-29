// Peg the carpenter, #99. Poses the saved cuts, and the proof beside Crumb, the Postman and the Lantern Spirits.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { readPng } from './sheet.mjs';
import { Picture, lay, move, sized, turned, chain } from './painted.mjs';
import { real } from './drawn.mjs';
import { light } from './night-twin-view.mjs';
import { background } from './trap-views.mjs';
import { save, spirit } from './side-ground-view.mjs';
import { actor as postman, poses as postmanPoses } from './postman-view.mjs';
import { CrumbPuppet } from '../art/gulp-crumb/motion.mjs';

export const B=77, scale=B/160;
const file=name=>fileURLToPath(new URL('../'+name,import.meta.url));
const compose=(...m)=>m.reduce(chain);
const at=([a,b,c,d,e,f],[x,y])=>[x*a+y*c+e,x*b+y*d+f];
const UPPER=38, FORE=44, HIP=44, DARK=.8;

// Places are source pixels from the middle of the feet, right and down. Angles are clockwise and absolute.
// near, far: where that hand is and to which side its elbow goes. The far arm lies behind the body.
const keys={
  stopped:{x:-14,head:10,awake:0,board:[62,0,0],near:[46,-70,1],far:[26,-120,1],mallet:['far',78]},
  raise:{x:-14,head:4,awake:0,board:[62,0,0],near:[46,-70,1],far:[45,-126,1],mallet:['far',27]},
  knock:{x:-14,head:11,lean:1,awake:0,board:[62,0,0],near:[46,-70,1],far:[26,-120,1],mallet:['far',78]},
  wake:{head:-10,lean:-2,board:[66,0,4],near:[-42,-182,-1],far:[59,-76,1],mallet:'loop'},
  stand:{head:0,near:[-4,-66,1],far:[64,-72,-1],mallet:['far',164],board:[4,-34,-28]},
  talk:{head:-4,near:[-4,-66,1],far:[80,-112,1],mallet:'loop',board:[4,-34,-28]},
  walk:{head:2,lean:7,feet:[-24,0,20,0],near:[-38,-62,-1],far:[60,-94,1],mallet:'loop',board:[64,-92,-68]},
  pass:{head:-1,lean:6,up:5,feet:[8,-11,-6,0],near:[2,-60,-1],far:[60,-98,1],mallet:'loop',board:[64,-97,-66]},
  climb:{head:-10,lean:2,feet:[-10,0,16,-26],near:[48,-150,1],far:[70,-112,1],mallet:'loop',board:[4,-34,-28]},
  reach:{head:-10,lean:2,feet:[-10,-22,16,0],near:[52,-108,1],far:[68,-158,1],mallet:'loop',board:[4,-34,-28]},
  drop:{head:5,feet:[-15,5,17,-6],near:[-60,-134,-1],far:[72,-138,1],mallet:'loop',board:[4,-34,-34]},
  lift:{head:9,lean:2,near:[44,-62,1],far:[60,-128,1],mallet:['far',22],stool:[67,-66,180]},
  tap:{head:14,lean:4,near:[44,-62,1],far:[36,-120,1],mallet:['far',78],stool:[67,-66,180]},
  take:{head:6,lean:8,near:[62,-86,1],far:[88,-84,1],mallet:'loop',board:[4,-34,-28],bun:[76,-96]},
  bun:{head:14,lean:-1,near:[24,-92,1],far:[57,-92,1],mallet:'loop',board:[4,-34,-28],bun:[42,-102]},
  sit:{head:4,up:-15,lean:-3,sit:true,near:[34,-54,1],far:[54,-52,1],mallet:[-62,-56,188],stool:[0,0,0]},
  look:{head:-9,up:-15,lean:-5,sit:true,near:[10,-54,1],far:[50,-92,1],mallet:[-62,-56,188],stool:[0,0,0]}
};

/** Two straight pieces from a shoulder to a hand: the angle of each. */
const reach=[];
function bend([sx,sy],[hx,hy,side]) {
  const d=Math.hypot(hx-sx,hy-sy), r=Math.min(d,UPPER+FORE-.01), way=Math.atan2(hy-sy,hx-sx);
  if (d>UPPER+FORE+1 || d<FORE-UPPER) reach.push(`${hx},${hy}: ${(d-UPPER-FORE).toFixed(1)}`);
  const a=way+side*Math.acos((UPPER**2+r**2-FORE**2)/(2*UPPER*r));
  const ex=sx+UPPER*Math.cos(a), ey=sy+UPPER*Math.sin(a);
  return [a,Math.atan2(hy-ey,hx-ex)].map(v=>+(v*180/Math.PI).toFixed(1));
}

function trunk(pose,body) {
  const hem=[body.hingeX,body.hingeY];
  return compose(move(0,-HIP-(pose.up??0)),turned(pose.lean??0),move(-hem[0],-hem[1]));
}

/** What the sheet's list gets: angles instead of places for the arms, so that Unity needs no reckoning. */
export function posesFor(list) {
  const body=list.find(p=>p.name==='peg-body');
  const made=Object.fromEntries(Object.entries(keys).map(([name,k])=>{
    const m=trunk(k,body), arm=side=>{
      return bend(at(m,body[side]),k[side]);
    };
    return [name,{head:k.head,lean:k.lean??0,up:k.up??0,x:k.x??0,awake:k.awake??1,feet:k.feet??[-15,0,16,0],sit:!!k.sit,
      near:arm('near'),far:arm('far'),mallet:k.mallet,...(k.board && {board:k.board}),...(k.stool && {stool:k.stool}),...(k.bun && {bun:k.bun})}];
  }));
  assert(!reach.length,'Hands out of reach: '+reach.join(' | '));
  return made;
}

/** Peg on page x, y (the middle of the feet). only: a set of cuts to draw, for the checks. */
export function actor(page,cuts,pose,x,y,rgb,left=false,only) {
  const root=compose(move(x,y),sized(left?-scale:scale,scale),move(pose.x,0)), body=cuts.get('peg-body');
  const draw=(id,m,much=1)=>{
    const p=cuts.get(id); assert(p,'Unknown cut '+id);
    if (!only || only.has(id)) lay(page,p.q,compose(root,m,move(-p.hingeX,-p.hingeY)),{dark:rgb.map(v=>v*much)});
  };
  const put=(id,[u,v,turn=0],much)=>draw(id,compose(move(u,v),turned(turn)),much);
  const m=trunk(pose,body), hands={};
  const arm=(side,much)=>{
    const [a,b]=pose[side], s=at(m,body[side]), e=at(compose(move(...s),turned(a)),[UPPER,0]);
    hands[side]=at(compose(move(...e),turned(b)),[FORE,0]);
    return ()=>{ put('peg-upper',[...s,a],much); put('peg-fore',[...e,b],much); };
  };
  const near=arm('near',1), far=arm('far',DARK);
  const mallet=()=>put('peg-mallet',pose.mallet==='loop' ? [...at(m,[body.loop[0]-40,body.loop[1]+37]),0] :
    typeof pose.mallet[0]==='string' ? [...hands[pose.mallet[0]],pose.mallet[1]] : pose.mallet);
  const carried=pose.board && pose.board[2]<-50;
  if (pose.board && !carried) put('peg-board',pose.board);
  if (pose.stool && pose.sit) put('peg-stool',pose.stool);
  if (pose.mallet==='loop' || typeof pose.mallet[0]!=='string') mallet();
  if (pose.mallet==='loop') put('peg-loop',[...at(m,body.loop),-14]);
  const [a,b,c,d]=pose.feet;
  if (pose.sit) { put('peg-leg-sit',[14,0],DARK); }
  else put('peg-leg',[c,d],DARK);
  if (!pose.sit) put('peg-leg',[a,b]);
  const inFar=typeof pose.mallet[0]==='string' && pose.mallet!=='loop';
  if (!pose.bun && !pose.sit) { if (inFar) mallet(); far(); }
  draw('peg-body',compose(m,move(body.hingeX,body.hingeY)));
  if (carried) put('peg-board',pose.board);
  if (pose.sit) put('peg-leg-sit',[-1,0]);
  put('peg-head',[...at(m,body.neck),pose.head],pose.awake?1:.62);
  if (pose.stool && !pose.sit) { const p=cuts.get('peg-stool'); draw('peg-stool',compose(move(...pose.stool),turned(pose.stool[2]),move(p.hingeX-p.seat[0],p.hingeY-p.seat[1]))); }
  if (pose.sit) far();
  if (pose.bun) { far(); put('peg-bun',pose.bun); }
  near();
}

// ---------------------------------------------------------------- Crumb, from the painted parts
const rig=JSON.parse(readFileSync(file('art/gulp-crumb/crumb.json'))), paint=Picture.open(file('art/gulp-crumb/crumb.png'));
const crumbs=new Map(rig.parts.map(p=>{ const q=new Picture(p.width,p.height); lay(q,paint,move(-p.x,-p.y)); return [p.name,{...p,q}]; }));
export function crumb(page,moveName,time,x,y,rgb,left=false) {
  const one=new CrumbPuppet(rig.rig); one.play(moveName); one.since=time; one.was=null;
  const s=B/rig.pixelsPerUnit;
  for (const it of one.parts().list) {
    const p=crumbs.get(it.part);
    lay(page,p.q,compose(move(x,y),sized(left?-1:1,1),move(it.x*B,-it.y*B),turned(it.turn),sized(it.wide*s,it.high*s),move(-p.hingeX,-p.hingeY)),{dark:rgb.map(v=>v*it.lit)});
  }
}

/** Cuts of another sheet by name. */
export function sheetCuts(path,names) {
  const sheet=Picture.open(file(path+'.png')), list=JSON.parse(readFileSync(file(path+'.json'))).parts;
  return new Map(list.filter(p=>!names || names.includes(p.name)).map(p=>{ const q=new Picture(p.width,p.height); lay(q,sheet,move(-p.x,-p.y)); return [p.name,{...p,q}]; }));
}
const stands=sheetCuts('../sandbox/look/step-1/stands',['door-shut','door-open','lamp','lamp-light']);
export const letters=sheetCuts('art/first-world/lost-postman');
const timber=Picture.open(file('../sandbox/look/step-1/ground-timber.png'));

// ---------------------------------------------------------------- The proof
const rows=[
  ['Bright   /   Long Meadow','meadow',false],
  ['Dim   /   Long Meadow','meadow',true],
  ['Dim by lamplight   /   Sunk City','city',true],
  ['Grey at one-third light','city',false]
];
const width=32*B, floor=225, h=floor+52, head=60, strip=250;
const greyed=page=>{ for (let j=0;j<page.p.length;j+=4) page.p.fill((page.p[j]*.2126+page.p[j+1]*.7152+page.p[j+2]*.0722)/3,j,j+3); };
/** Peg and those they must not be taken for, each alone on a picture of 200 x 220 with the feet at 100, 210. */
export function crowd(cuts,poses) {
  const one=draw=>{ const q=new Picture(200,220); draw(q); return q; }, lit=[1,1,1];
  return [
    ['Peg',one(q=>actor(q,cuts,poses.stand,100,210,lit))],['Peg, knocking',one(q=>actor(q,cuts,poses.raise,100,210,lit))],
    ['Peg, bun',one(q=>actor(q,cuts,poses.bun,100,210,lit))],['Peg, sitting',one(q=>actor(q,cuts,poses.sit,100,210,lit))],
    ['Crumb',one(q=>crumb(q,'stand',0,100,210,lit))],['Crumb, offering',one(q=>crumb(q,'offer',.5,100,210,lit))],
    ['Postman',one(q=>postman(q,letters,postmanPoses.wait,100,210,lit))],['Postman, walking',one(q=>postman(q,letters,postmanPoses.step,100,210,lit))],
    ...['wick','reed','tallow','glim'].map(who=>[who[0].toUpperCase()+who.slice(1),one(q=>spirit(q,who,100,210,'idle',0))])
  ];
}

export function proof(cuts,poses,write) {
  const all=new Picture(width,head+h*4+strip), ink=[...real('#0b111b'),1];
  for (let i=0;i<all.p.length;i+=4) all.p.set(ink,i);
  const pale='#f3ead2', mist='#c7d5d8';
  const labels=[[20,10,'Peg the carpenter',26,pale],[width-177,17,'77 px per Block',16,mist],
    [345,17,'In the cellar',18,pale,true],[840,17,'The way home',18,pale,true],[1225,17,'By the lamp',18,pale,true],
    [1500,17,'At work',18,pale,true],[1745,17,'The bun',18,pale,true],[2120,17,'In the room',18,pale,true]];
  for (const [i,[title,land,dim]] of rows.entries()) {
    const warm=i===2, y=head+i*h, lamps=warm?[.75,3.5,6.5,9.5,13,16.4,19.5,22.5,26,29,31.2]:[.75,15.05,31.2];
    const page=background(width,h,floor,dim,lamps);
    const rgb=x=>light(land,dim,warm?.36:1,dim?Math.max(0,1-Math.min(...lamps.map(l=>Math.abs(x/B-l)))/7):0);
    const show=(x,id,s,left)=>{ actor(page,cuts,poses[id],x,floor,rgb(x),left); if (s) labels.push([x,y+floor+19,s,15,mist,true]); };
    const place=(from,id,x,own)=>{ const p=from.get(id); lay(page,p.q,compose(move(x,floor),sized(scale),move(-p.hingeX,-p.hingeY)),{dark:own?1:rgb(x)}); };
    const say=(x,s)=>labels.push([x,y+floor+19,s,15,mist,true]);
    labels.push([18,y+9,title,16,'#ffffff']);
    spirit(page,'wick',56,floor,'idle',dim?.3:.075); say(56,'Wick');
    // The door that fell is two ordinary Timber Blocks.
    for (let v=0;v<2*B;v++) for (let u=0;u<B;u++) {
      const c=[0,0,0,0], X=150+u, Y=floor-2*B+v; timber.at((u+B)*80/B+.5,(v+3*B)*80/B+.5,c);
      const edge=u<2||u>B-3||v<2, l=rgb(X);
      for (let k=0;k<3;k++) page.p[(Y*width+X)*4+k]=edge?ink[k]:c[k]*l[k];
    }
    say(188,'The door that fell');
    show(320,'stopped','Stopped'); show(430,'raise'); show(540,'knock'); say(485,'Knocks   /   0, 0.3, 0.6 s');
    show(660,'wake','Wakes');
    show(790,'walk'); show(925,'pass'); say(858,'Walks'); show(1040,'climb','Climbs');
    crumb(page,'stand',0,1130,floor,rgb(1130)); say(1130,'Crumb');
    place(stands,'lamp',1159+36); place(stands,'lamp-light',1159+36,true);
    show(1270,'stand','Waits'); show(1375,'talk','Talks');
    show(1475,'lift'); show(1590,'tap'); say(1532,'Work   /   shop');
    crumb(page,'offer',.5,1705,floor,rgb(1705)); say(1705,'Crumb gives');
    show(1815,'take','Takes'); show(1925,'bun','Thanks   /   4 s');
    place(stands,'door-shut',2020); place(cuts,'door-chalk-mark',2020);
    place(cuts,'door-chalk-mark',2112); place(stands,'door-open',2205); say(2112,'Marked   /   empty   /   hung');
    show(2300,'sit','Sits');
    spirit(page,'reed',width-62,floor,'idle',dim?.3:.075); say(width-62,'Reed');
    if (i===3) greyed(page);
    all.p.set(page.p,y*width*4);
  }
  // Every outline alone.
  const top=head+4*h, flat=real('#93a5ab');
  labels.push([18,top+9,'Outlines alone',16,'#ffffff']);
  crowd(cuts,poses).forEach(([name,q],i)=>{
    const x=Math.round((i+.5)*width/12);
    for (let v=0;v<q.h;v++) for (let u=0;u<q.w;u++) {
      const a=q.p[(v*q.w+u)*4+3], o=((top+v)*width+x-100+u)*4; if (a<=0) continue;
      for (let k=0;k<3;k++) all.p[o+k]=all.p[o+k]*(1-a)+flat[k]*a;
    }
    labels.push([x,top+218,name,15,mist,true]);
  });
  if (write) save(all,'peg',labels);
  const saved=readPng(file('pictures/peg.png')), expected=all.bytes();
  assert.deepEqual([saved.width,saved.height],[width,all.h]);
  for (let i=0;i<4;i++) {
    const y=head+h*i, a=4*width*(y+34), b=4*width*(y+floor+12);
    assert(expected.data.subarray(a,b).equals(saved.data.subarray(a,b)),'Stale proof row '+i);
  }
  const a=4*width*(top+34), b=4*width*(top+212);
  assert(expected.data.subarray(a,b).equals(saved.data.subarray(a,b)),'Stale outlines');
  console.log('Four rows at game size and the outlines match the saved picture.');
}
