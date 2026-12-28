// node docs/design-system/tools/house-icons.mjs make | check | picture
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { drawn, real } from './drawn.mjs';
import { Picture, lay, move } from './painted.mjs';
import { nearestDanger } from './painted-light.mjs';
import { save } from './side-ground-view.mjs';
import { crop, pack, path } from './house-sheet.mjs';
import { icons } from './house-icon-parts.mjs';
import { deep } from './step-2-ui-check.mjs';

const cell=56, side=44, pad=(cell-side)/2;
const read=name=>JSON.parse(readFileSync(path(name+'.json'))).parts;
const fields=['House nail','Latchkey','House door','House table','House chair','House bed','House chest','House lamp'];
const names=fields.map(s=>s.toLowerCase().replace(' ','-'));
assert.deepEqual(Object.keys(icons).sort(),[...names].sort());
for (const id of ['bag-icons-2','step-2-ui','icons-painted']) {
  for (const {name} of read('art/first-world/'+id))
    assert(!names.includes(name),'Already in '+id+' as '+name);
}

const parts=names.map((name,i)=>{
  const large=drawn(icons[name],4*side,4*side,{scale:4});
  const q=new Picture(cell,cell);
  lay(q,large.smaller(0,0,side,side,.25),move(pad,pad));
  return {name,x:i%4*cell,y:Math.floor(i/4)*cell,hingeX:cell/2,hingeY:cell/2,q};
});

function checkShapes(samples) {
  const masks=[];
  let lowest=Infinity, pair;
  for (const [name,{small}] of samples) {
    const mask=Uint8Array.from({length:32*32},(_,i)=>small.p[i*4+3]>=.5);
    for (const [other,v] of masks) {
      let changed=0, union=0;
      for (let i=0;i<mask.length;i++) {
        changed+=mask[i]^v[i];
        union+=mask[i]|v[i];
      }
      const difference=changed/union;
      if (difference<lowest) { lowest=difference; pair=[name,other]; }
    }
    masks.push([name,mask]);
  }
  console.log('Closest at 32 px: '+pair.join(' and ')+', '+(100*lowest).toFixed(1)+'% of union differs');
  assert(lowest>=.25,'Too similar at 32 px');
}

function samplesOf(cuts) {
  const samples=new Map();
  for (const [name,{q}] of cuts) {
    const full=crop(q,{x:pad,y:pad,width:side,height:side});
    const small=full.smaller(0,0,32,32,32/side);
    const grey=new Picture(32,32);
    grey.p.set(small.p);
    for (let i=0;i<grey.p.length;i+=4) {
      const l=.2126*small.p[i]+.7152*small.p[i+1]+.0722*small.p[i+2];
      grey.p.fill(l,i,i+3);
    }
    samples.set(name,{full,small,grey});
  }
  return samples;
}

function compare(samples,redraw) {
  const ref='../sandbox/look/step-1/icons', plain=read(ref), original=Picture.open(path(ref+'.png'));
  const page=new Picture(904,366), boxes=[];
  function fill(x,y,w,h,hex) {
    const colour=[...real(hex),1];
    for (let row=y;row<y+h;row++) for (let col=x;col<x+w;col++)
      page.p.set(colour,(row*page.w+col)*4);
  }
  function put(q,cx,cy) {
    const x=cx-q.w/2, y=cy-q.h/2;
    lay(page,q,move(x,y));
    boxes.push({x,y,width:q.w,height:q.h});
  }

  const pale='#f1e9d4', quiet='#a8c0c5', rule='#324350';
  fill(0,0,page.w,page.h,deep);
  const labels=[[20,13,'Nobody Home    /    Bag icons',22,pale],
    [580,21,'Ordinary furniture in the last column of each set',14,quiet]];
  for (let col=0;col<2;col++) {
    const x=20+col*446;
    labels.push([x,60,'Gifts',16,'#b6d5d6']);
    const centres=[162,225,292,382].map(c=>c+x);
    ['44 px','32 px','32 px grey','Ordinary'].forEach((label,j)=>
      labels.push([centres[j],62,label,13,quiet,true]));
    fill(x+3,88,408,1,rule);
    fill(x+3,153,408,1,rule);
    fill(x+341,89,1,259,rule);
    for (let row=0;row<4;row++) {
      const i=2*row+col, y=121+65*row, name=names[i];
      labels.push([x,y-11,fields[i],16,pale]);
      const {full,small,grey}=samples.get(name);
      put(full,centres[0],y);
      put(small,centres[1],y);
      put(grey,centres[2],y);
      if (row===0) { fill(centres[3]-6,y,12,1,quiet); continue; }
      const old=crop(original,plain.find(p=>p.name===name.slice('house-'.length)));
      put(old.smaller(0,0,side,side,side/old.w),centres[3],y);
    }
  }
  if (redraw) save(page,'house-icons',labels);
  const saved=Picture.open(path('pictures/house-icons.png'));
  assert.deepEqual([saved.w,saved.h],[page.w,page.h]);
  let least=Infinity;
  for (const box of boxes) {
    const q=crop(saved,box);
    assert(q.bytes().data.equals(crop(page,box).bytes().data),'Stale sample at '+[box.x,box.y]);
    least=Math.min(least,nearestDanger(q,[[1,1,1]]).best);
  }
  console.log(boxes.length+' bag samples match the proof. Nearest warning '+least.toFixed(2));
  assert(least>=8,'Warning colour on the bag');
}

const action=process.argv[2]??'make';
assert(['make','picture','check'].includes(action),'Use make, picture or check');
const samples=samplesOf(pack('house-icons',4*cell,2*cell,cell,parts,pad,action==='make'));
checkShapes(samples);
compare(samples,action!=='check');
