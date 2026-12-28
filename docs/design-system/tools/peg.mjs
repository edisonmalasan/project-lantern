// node docs/design-system/tools/peg.mjs [make | check | picture]
import assert from 'node:assert/strict';
import { readFileSync,writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { drawn } from './drawn.mjs';
import { readPng,writePng } from './sheet.mjs';
import { Picture,lay,move } from './painted.mjs';
import { nearestDanger,minDanger66 } from './painted-light.mjs';
import { light } from './night-twin-view.mjs';
import { parts } from './peg-parts.mjs';
import { actor,crowd,posesFor,proof,B } from './peg-view.mjs';

const base=fileURLToPath(new URL('../art/first-world/peg',import.meta.url));
const width=512,height=512;

function build() {
  const png={width,height,data:Buffer.alloc(width*height*4)},list=[];
  for (const {svg,...p} of parts) {
    const {name,x,y,width:w,height:h,hingeX,hingeY}=p;
    assert([x,y,w,h].every(v=>Number.isInteger(v) && v%4===0),name+' off BC7 grid');
    assert(x>=4 && y>=4 && x+w<=width-4 && y+h<=height-4,name+' outside sheet');
    assert(hingeX>=0 && hingeX<=w && hingeY>=0 && hingeY<=h,name+' pivot');
    for (const o of list) {
      assert.notEqual(o.name,name);
      assert(x+w+4<=o.x || y+h+4<=o.y || o.x+o.width+4<=x || o.y+o.height+4<=y,name+' touches '+o.name);
    }
    const q=drawn(svg,3*w,3*h,{scale:3}).smaller(0,0,w,h,1/3).bytes();
    for (let j=0;j<h;j++) q.data.copy(png.data,4*((y+j)*width+x),4*j*w,4*(j+1)*w);
    list.push(p);
  }
  return {png,json:{name:'peg',pixelsPerUnit:160,width,height,parts:list,poses:posesFor(list)}};
}

const sweeps=['city','meadow'].map(land=>{
  const levels=[];
  for (const dim of [false,true]) for (let d=0;d<=10;d++) for (let l=0;l<=5;l++) levels.push(light(land,dim,d/10,l/5));
  return levels;
});
const wrong=[], need=(ok,words)=>ok || wrong.push(words);

function check({png,json}) {
  const list=JSON.parse(readFileSync(base+'.json')), saved=readPng(base+'.png');
  assert.deepEqual(list,json,'Stale list');
  assert(saved.width===width && saved.height===height && saved.data.equals(png.data),'Stale sheet');
  const sheet=Picture.open(base+'.png'), cuts=new Map(), lows=Array(6).fill(Infinity);
  for (const p of list.parts) {
    const {name,width:w,height:h}=p, q=new Picture(w,h);
    lay(q,sheet,move(-p.x,-p.y));
    cuts.set(name,{...p,q});
    let bottom=-1;
    for (let y=0;y<h;y++) for (let x=0;x<w;x++) {
      const alpha=q.p[4*(y*w+x)+3];
      if (!alpha) continue;
      if (!(x && y && x<w-1 && y<h-1)) need(false,name+' clipped');
      if (alpha>=.5) bottom=y;
    }
    if (['peg-leg','peg-leg-sit','peg-board','peg-stool'].includes(name)) need(Math.abs(bottom+1-p.hingeY)<=1,`${name} floor contact, ${bottom+1} for ${p.hingeY}`);
    const raw=nearestDanger(q,[[1,1,1]]);
    need(raw.brightEdge===0,name+' bright edge');
    [raw,nearestDanger(q,[[1/3,1/3,1/3]]),nearestDanger(q,[[1.21,.97,.73]]),minDanger66(q),...sweeps.map(levels=>nearestDanger(q,levels))].forEach(({best,of},i)=>{
      need(best>=8,name+' within '+best.toFixed(2)+' of '+of+' in test '+i);
      lows[i]=Math.min(lows[i],best);
    });
  }
  console.log(cuts.size+' cuts. Nearest danger (raw, third, lamp, 66, City 132, Meadow 132): '+lows.map(n=>n.toFixed(2)).join(' / '));
  return cuts;
}

const solid=(q,x,y)=>x>=0 && y>=0 && x<q.w && y<q.h && q.p[(y*q.w+x)*4+3]>=.5;
function motions(cuts,poses) {
  const X=130, Y=220, lit=light('meadow',true,1,0), draw=(pose,left,only)=>{ const q=new Picture(260,232); actor(q,cuts,pose,X,Y,lit,left,only); return q; };
  const box=q=>{ let l=q.w,r=-1,t=q.h,b=-1; for (let y=0;y<q.h;y++) for (let x=0;x<q.w;x++) if (solid(q,x,y)) { l=Math.min(l,x); r=Math.max(r,x); t=Math.min(t,y); b=Math.max(b,y); } return [l,r,t,b]; };
  let widest=0;
  for (const [id,pose] of Object.entries(poses)) for (const left of [false,true]) {
    const [l,r,t,b]=box(draw(pose,left));
    need(l>0 && r<259 && t>0,id+' clipped');
    if (id!=='drop') need(b===Y-1 || b===Y-2,id+' stands at '+b+' for '+(Y-1));
    // The whole stroke in Crumb's kind of pocket: one Block wide, two high.
    if (['stopped','raise','knock'].includes(id)) {
      widest=Math.max(widest,X-l,r+1-X);
      need(X-l<=B/2-1 && r+1-X<=B/2-1 && Y-t<=2*B-1,`${id} leaves the pocket: ${X-l} left, ${r+1-X} right`);
    }
  }
  console.log(Object.keys(poses).length+' poses face both ways. In the knock at most '+widest+' px to a side of 38.5.');
  // Air between the head of the mallet and the apron: only those two pieces of the cuts are left.
  const less=(id,keep)=>{ const c=cuts.get(id), q=new Picture(c.q.w,c.q.h); for (let y=0;y<q.h;y++) if (keep(y)) q.p.set(c.q.p.subarray(y*q.w*4,(y+1)*q.w*4),y*q.w*4); return {...c,q}; };
  const bare=new Map([...cuts,['peg-mallet',less('peg-mallet',y=>y<42)],['peg-body',less('peg-body',y=>y>=42)]]);
  const gap=(pose,a,b,from=cuts)=>{ const one=id=>{ const q=new Picture(260,232),to=[]; actor(q,from,pose,X,Y,lit,false,new Set([id])); for (let y=0;y<q.h;y++) for (let x=0;x<q.w;x++) if (solid(q,x,y)) to.push([x,y]); return to; };
    const A=one(a),C=one(b); let best=Infinity; for (const [x,y] of A) for (const [u,v] of C) best=Math.min(best,Math.hypot(x-u,y-v)); return best-1; };
  const air=Object.entries(poses).map(([id,pose])=>[gap(pose,'peg-mallet','peg-body',bare),id]).sort((a,b)=>a[0]-b[0]);
  console.log('Nearest head of the mallet to the apron: '+air.slice(0,5).map(([d,id])=>id+' '+d.toFixed(1)+' px').join(', '));
  need(air[0][0]>=2,air[0][1]+': the mallet touches the apron');
  need(gap(poses.knock,'peg-mallet','peg-board')<=1,'The knock misses the board');
  need(gap(poses.raise,'peg-mallet','peg-board',bare)>=5,'The raised mallet rests on the board');
  need(gap(poses.tap,'peg-mallet','peg-stool')<=1,'The tap misses the stool');
  need(gap(poses.lift,'peg-mallet','peg-stool',bare)>=5,'The lifted mallet rests on the stool');
}

function outlines(cuts,poses) {
  const all=crowd(cuts,poses).map(([name,q])=>[name,Uint8Array.from({length:q.w*q.h},(_,i)=>q.p[i*4+3]>=.5)]), pairs=[];
  for (const [a,m] of all.filter(v=>v[0].startsWith('Peg'))) for (const [b,n] of all.filter(v=>!v[0].startsWith('Peg'))) {
    let any=0,not=0; m.forEach((v,i)=>{ any+=v|n[i]; not+=v^n[i]; }); pairs.push([100*not/any,a,b]);
  }
  pairs.sort((a,b)=>a[0]-b[0]);
  console.log('Nearest outlines: '+pairs.slice(0,4).map(([d,a,b])=>`${a} and ${b} ${d.toFixed(1)}%`).join(' · '));
  need(pairs[0][0]>=25,'Outlines too alike');
}

const action=process.argv[2]??'make';
assert(['make','check','picture'].includes(action),'Use make, check or picture');
const made=build();
if (action==='make') { writePng(base+'.png',made.png); writeFileSync(base+'.json',JSON.stringify(made.json,null,2)+'\n'); }
const cuts=check(made);
proof(cuts,made.json.poses,action!=='check');
motions(cuts,made.json.poses);
outlines(cuts,made.json.poses);
// Last, so that a new drawing can be looked at before it passes.
assert(!wrong.length,'\n'+[...new Set(wrong)].join('\n'));
