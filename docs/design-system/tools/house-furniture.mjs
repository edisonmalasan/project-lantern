// node docs/design-system/tools/house-furniture.mjs make | check | picture
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { Picture, chain, lay, move, sized } from './painted.mjs';
import { real, drawn } from './drawn.mjs';
import { nearestDanger, worldLight } from './painted-light.mjs';
import { save, spirit } from './side-ground-view.mjs';
import { furniture } from './house-parts.mjs';
import { crop, extent, pack, path } from './house-sheet.mjs';

const stand=path('../sandbox/look/step-1/stands');
const old=JSON.parse(readFileSync(stand+'.json'));
const reference=Picture.open(stand+'.png'), B=77, per=160, pad=4;
assert.equal(old.pixelsPerUnit,per);
const positions={
  'door-shut':[8,0], 'door-open':[116,0], lamp:[20,328], 'lamp-light':[164,328],
  bed:[320,20], table:[680,52], chair:[312,244],
  'chest-1':[456,260], 'chest-2':[648,260], 'chest-3':[840,260]
};
const plain=new Map(), parts=[];
for (const [key,[x,y]] of Object.entries(positions)) {
  const original=old.parts.find(p=>p.name===key);
  plain.set(key,{...original,q:crop(reference,original)});
  // Match the plain sprite's source rectangle and registration, plus the clear margin.
  const hingeX=original.hingeX+pad, hingeY=original.hingeY+pad;
  const q=drawn(furniture[key],original.width+2*pad,original.height+2*pad,{x:hingeX,y:hingeY});
  parts.push({name:'house-'+key,x,y,hingeX,hingeY,ownLight:key==='lamp-light',q});
}

function bounds({q,hingeX,hingeY}) {
  return extent(q).map((v,i)=>v-(i%2?hingeY:hingeX));
}

function check(cuts) {
  assert.deepEqual(Object.keys(positions).sort(),Object.keys(furniture).sort());
  for (const [key,original] of plain) {
    const now=cuts.get('house-'+key);
    assert.equal(now.ownLight,key==='lamp-light');
    if (now.ownLight) continue;
    assert.deepEqual(bounds(now),bounds(original),'Changed visible extent of '+key);
    assert.equal(bounds(now)[3],0,'Foot off the floor on '+key);
  }
  const lamp=cuts.get('house-lamp'), light=cuts.get('house-lamp-light');
  assert.deepEqual([lamp.hingeX,lamp.hingeY],[light.hingeX,light.hingeY]);
  for (let i=3;i<light.q.p.length;i+=4)
    if (light.q.p[i]>.01) assert(lamp.q.p[i]>.99,'Glow outside the lamp');
  const full=cuts.get('house-chest-2').q, empty=cuts.get('house-chest-3').q;
  const front=(full.h-pad-60)*full.w*4;
  assert.deepEqual(full.p.subarray(front),empty.p.subarray(front),'Chest front moved');
  assert.notDeepEqual(full.p.subarray(0,front),empty.p.subarray(0,front),'Missing contents');
  console.log('Nine solid states match plain extents and feet. Lamp and chest register.');
}

// A level on the floor is one Block apart. Both pieces in a pair take the
// same incident light. The lamp on the right also supplies its own window.
const pairs=[
  ['door-shut','Shut',80], ['door-open','Open',84], ['table','Table',171],
  ['chair','Chair',78], ['bed','Bed',174], ['chest-1','Closed',97],
  ['chest-2','With goods',97], ['chest-3','Empty',97],
  ['lamp','Out',77], ['lamp','Lit',77,true]
];
const side=142, w=2*side+pairs.reduce((n,[,,stride])=>n+2*stride,0);
const head=63, floor=213, h=floor+54;
const ink=real('#0b111b'), pale='#f1e9d4';

function room(night) {
  const q=new Picture(w,h);
  const top=real(night?'#172539':'#68878a'), base=real(night?'#475261':'#d6d1b7');
  const lip=real(night?'#746554':'#aa9675');
  const glow=[1,.77,.43];
  for (let y=0;y<h;y++) for (let x=0;x<w;x++) {
    const i=(y*w+x)*4;
    const f=Math.min(1,y/floor), k=f*(2-f);
    const dx=Math.abs(x-(w-side-77));
    const pool=(night ? .37 : .04)*Math.exp(-(dx*dx+(y-floor+53)**2)/10900);
    for (let c=0;c<3;c++) {
      const wall=top[c]+(base[c]-top[c])*k+glow[c]*pool;
      q.p[i+c]=y<floor ? wall : y<floor+4 || y>=floor+14 ? ink[c] :
        lip[c]*(y<floor+7 && x%B>3 ? 1 : .4);
    }
    q.p[i+3]=1;
  }
  return q;
}

function place(page,p,x,dark) {
  const m=chain(move(x,floor),chain(sized(B/per),move(-p.hingeX,-p.hingeY)));
  lay(page,p.q,m,{dark});
}

function comparison(cuts,redraw) {
  const all=new Picture(w,head+3*h), labels=[
    [17,13,"Nobody Home    /    House furniture",24,pale],
    [w/2,19,'Timber on the left      /      House on the right',18,'#d2ddd5',true],
    [w-176,19,'77 px per Block',17,'#d2ddd5']
  ];
  for (let i=0;i<head*w;i++) all.p.set([...ink,1],4*i);
  for (let row=0;row<3;row++) {
    const y=head+row*h, night=row===1, page=room(night);
    let left=side;
    for (const [key,label,stride,lit] of pairs) {
      const middle=left+stride, x=middle-stride/2, right=middle+stride/2;
      const light=worldLight(night,1,lit ? 1 : night ? .70 : 0);
      place(page,plain.get(key),x,light);
      place(page,cuts.get('house-'+key),right,light);
      if (lit) {
        place(page,plain.get('lamp-light'),x,1);
        place(page,cuts.get('house-lamp-light'),right,1);
      }
      labels.push([middle,y+floor+22,label,16,pale,true]);
      left+=2*stride;
    }
    spirit(page,'wick',B,floor,'idle',night ? .3 : .075);
    spirit(page,'reed',w-B,floor,'idle',night ? .3 : .075);
    if (row===2) for (let i=0;i<page.p.length;i+=4) {
      const grey=(page.p[i]*.2126+page.p[i+1]*.7152+page.p[i+2]*.0722)/3;
      page.p.fill(grey,i,i+3);
    }
    all.p.set(page.p,y*w*4);
    labels.push([15,y+9,['Bright','Dim with lamps','Grey at 1/3 light'][row],16,'#ffffff']);
  }
  if (redraw) save(all,'house-furniture',labels);
  const proof=Picture.open(path('pictures/house-furniture.png'));
  assert.equal(proof.w,w);
  assert.equal(proof.h,head+3*h);
  // The labels are the only Windows-rendered pixels. Compare every unlabelled
  // row of the saved room, including the baseline, to this atlas.
  const expected=all.bytes().data, actual=proof.bytes().data;
  for (let r=0;r<3;r++) {
    const y=head+r*h, start=(y+34)*w*4, end=(y+floor+3)*w*4;
    assert(expected.subarray(start,end).equals(actual.subarray(start,end)),'Stale furniture proof');
  }
  const nearest=nearestDanger(proof,[[1,1,1]]);
  const wick=nearestDanger(crop(proof,{x:0,y:head,width:side,height:3*h}),[[1,1,1]]);
  console.log('Game-size proof: '+nearest.best.toFixed(2)+' from '+nearest.of+', Wick '+wick.best.toFixed(2));
  assert(nearest.best>=8 && wick.best>=12,'Warning colour in comparison');
}

const action=process.argv[2]??'make';
assert(['make','picture','check'].includes(action),'Use make, picture or check');
const cuts=pack('house-furniture',1024,512,per,parts,pad,action==='make');
check(cuts);
comparison(cuts,action!=='check');
