// node docs/design-system/tools/lost-postman.mjs [make | check | picture]
import assert from 'node:assert/strict';
import { readFileSync,writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { drawn } from './drawn.mjs';
import { readPng,writePng } from './sheet.mjs';
import { Picture,lay,move } from './painted.mjs';
import { nearestDanger,minDanger66,dangers,signal } from './painted-light.mjs';
import { light } from './night-twin-view.mjs';
import { parts } from './postman-parts.mjs';
import { actor,poses,proof,fan,shots } from './postman-view.mjs';

const base=fileURLToPath(new URL('../art/first-world/lost-postman',import.meta.url));
const width=1024,height=512;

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
  return {png,json:{name:'lost-postman',pixelsPerUnit:160,width,height,parts:list,poses}};
}

const sweeps=['city','meadow'].map(land=>{
  const levels=[];
  for (const dim of [false,true]) for (let d=0;d<=10;d++) for (let l=0;l<=5;l++)
    levels.push(light(land,dim,d/10,l/5));
  return levels;
});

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
      assert(x && y && x<w-1 && y<h-1,name+' clipped');
      if (alpha>=.5) bottom=y;
    }
    assert(bottom>0,name+' empty');
    if (['postman-leg','letter-ground','delivery-door'].includes(name))
      assert(Math.abs(bottom+1-p.hingeY)<=1,name+' floor contact');
    const raw=nearestDanger(q,[[1,1,1]]);
    if (name!=='door-halo') assert.equal(raw.brightEdge,0,name+' bright edge');
    if (name==='letter-fly' || name==='postman-needle') {
      assert(p.ownLight && raw.best<1 && raw.of==='sweep',name+' missing Sweep');
      continue;
    }
    const tests=[raw,nearestDanger(q,[[1/3,1/3,1/3]]),nearestDanger(q,[[1.21,.97,.73]]),
      minDanger66(q),...sweeps.map(levels=>nearestDanger(q,levels))];
    tests.forEach(({best,of},i)=>{
      assert(best>=8,name+' within '+best.toFixed(2)+' of '+of+' in test '+i);
      lows[i]=Math.min(lows[i],best);
    });
  }
  console.log(cuts.size+' cuts. Nearest danger (raw, third, lamp, 66, City 132, Meadow 132): '+
    lows.map(n=>n.toFixed(2)).join(' / '));
  return cuts;
}

function warnings(cuts) {
  const cards=cuts.get('postman-fan-cards');
  assert.equal(cards.signal,'sweep');
  for (const rgb of [[1,1,1],light('city',true,0,1),light('meadow',true,1,0)]) {
    const a=cards.q.p,b=signal(cards.q,rgb,dangers.sweep).p;
    let rose=0,ink=0;
    for (let i=0;i<a.length;i+=4) {
      const alpha=a[i+3];
      assert.equal(b[i+3],alpha);
      if (.2126*a[i]+.7152*a[i+1]+.0722*a[i+2]<=.015*alpha) {
        for (let k=0;k<3;k++) assert(Math.abs(b[i+k]-a[i+k]*rgb[k])<1e-6,'Tint spilled into ink');
        if (alpha>.95) ink++;
      }
      if (alpha>.95 && b[i]>.7 && b[i+1]<.5 && b[i+2]>.38) rose++;
    }
    assert(rose>1500 && ink>300,'Sheaf lost its tint or outline');
  }
  assert.deepEqual(shots(),[15,0,-15]);
  // A flat throw reaches the floor early. Tilt the proof throw 15 degrees
  // upward so the complete fan is still visible at 3.2 Blocks.
  const page=new Picture(330,260);
  fan(page,cuts,25,205,false,-15,3.2);
  const rows=[];
  for (let y=0;y<page.h;y++) {
    const hit=page.p.subarray(y*page.w*4,(y+1)*page.w*4).some((v,i)=>i%4===3 && v>.1);
    if (hit && !rows.at(-1)?.open) rows.push({start:y,open:true});
    if (!hit && rows.at(-1)?.open) Object.assign(rows.at(-1),{end:y,open:false});
  }
  assert.equal(rows.length,3);
  const gaps=rows.slice(1).map((r,i)=>r.start-rows[i].end);
  assert(Math.min(...gaps)>=20,'Letters merge at 77 px per Block');
  for (const id of ['letter-back','letter-trail']) {
    const q=cuts.get(id).q.bytes().data;
    assert(q.some((v,i)=>i%4===0 && v===99 && q[i+1]===226 && q[i+2]===255 && q[i+3]===255),id+' missing cyan');
  }
  console.log('Sweep keeps the ink. Clear rows between the flying letters: '+gaps.join(' / '));
}

function motions(cuts,keys) {
  for (const [id,pose] of Object.entries(keys)) for (const left of [true,false]) {
    const q=new Picture(260,220);
    actor(q,cuts,pose,130,196,light('meadow',true,1,0),left);
    let contact=0;
    for (let y=0;y<q.h;y++) for (let x=0;x<q.w;x++) {
      if (q.p[(y*q.w+x)*4+3]<.5) continue;
      assert(x>0 && x<q.w-1 && y>0 && y<=196,id+' clipped or below floor');
      if (y===195) contact++;
    }
    assert(contact>5,id+' floats');
    assert.equal(!!pose.tint,id==='warn');
    if (pose.peace) assert(pose.cards===undefined,'Sheaf while following');
  }
  console.log(Object.keys(keys).length+' poses face both ways and meet the floor.');
}

const action=process.argv[2]??'make';
assert(['make','check','picture'].includes(action),'Use make, check or picture');
const made=build();
if (action==='make') {
  writePng(base+'.png',made.png);
  writeFileSync(base+'.json',JSON.stringify(made.json,null,2)+'\n');
}
const cuts=check(made);
warnings(cuts);
motions(cuts,made.json.poses);
proof(cuts,made.json.poses,action!=='check');
