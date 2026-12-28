// Packing and read-back checks for the two House reward sheets.
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, lay, move } from './painted.mjs';
import { readPng, writePng } from './sheet.mjs';
import { minDanger66, nearestDanger, lamp, worldLevels } from './painted-light.mjs';

export const path=name=>fileURLToPath(new URL('../'+name,import.meta.url));
const sheet=name=>path('art/first-world/'+name);

export function crop(sheet,{x,y,width,height}) {
  const q=new Picture(width,height);
  lay(q,sheet,move(-x,-y));
  return q;
}

export function extent(q,threshold=.5) {
  let l=q.w,r=0,t=q.h,b=0;
  for (let y=0;y<q.h;y++) for (let x=0;x<q.w;x++) {
    if (q.p[(y*q.w+x)*4+3]<threshold) continue;
    l=Math.min(l,x); r=Math.max(r,x+1); t=Math.min(t,y); b=Math.max(b,y+1);
  }
  return [l,t,r,b];
}

function checkLight(cuts) {
  const low=Array(5).fill(Infinity);
  for (const [name,{q}] of cuts) {
    const test=rgb=>nearestDanger(q,[rgb]);
    const checks=[test([1,1,1]),test([1/3,1/3,1/3]),test(lamp),minDanger66(q),nearestDanger(q,worldLevels)];
    assert.equal(checks[0].brightEdge,0,'Bright fringe on '+name);
    checks.forEach(({best,of},i)=>{
      low[i]=Math.min(low[i],best);
      assert(best>=8,name+' near '+of+' at light test '+i+' ('+best+')');
    });
  }
  console.log('Nearest danger, full / third / lamp / 66 / 132: '+low.map(v=>v.toFixed(2)).join(' / '));
}

// Each drawing arrives in its own padded cell. Keep these gutters inside
// the cut, even after a later importer has separated the sprites.
export function pack(name,width,height,pixelsPerUnit,parts,pad,make) {
  const base=sheet(name), sheetPixels=new Picture(width,height), list=[];
  assert(width%4===0 && height%4===0);
  for (const {q,...p} of parts) {
    const {x,y}=p;
    assert([x,y,q.w,q.h].every(v=>Number.isInteger(v) && v%4===0),'BC7 grid on '+p.name);
    assert(x>=0 && y>=0 && x+q.w<=width && y+q.h<=height,'Off sheet '+p.name);
    for (const v of list) {
      assert(v.name!==p.name,'Repeated '+p.name);
      assert(x>=v.x+v.width || y>=v.y+v.height || v.x>=x+q.w || v.y>=y+q.h,'Overlap '+p.name+' / '+v.name);
    }
    const [l,t,r,b]=extent(q,1/255);
    assert(l<r && t<b && Math.min(l,t,q.w-r,q.h-b)>=pad,'Missing margin on '+p.name+' '+[l,t,r,b]);
    list.push({...p,width:q.w,height:q.h});
    lay(sheetPixels,q,move(x,y));
  }
  const png=sheetPixels.bytes(), json={name,pixelsPerUnit,width,height,parts:list};
  if (make) {
    writePng(base+'.png',png);
    writeFileSync(base+'.json',JSON.stringify(json,null,2)+'\n');
  }
  const saved=JSON.parse(readFileSync(base+'.json'));
  assert.deepEqual(saved,json);
  const file=readPng(base+'.png');
  assert(file.width===width && file.height===height && file.data.equals(png.data),'Stale pixels in '+name);
  const atlas=Picture.open(base+'.png');
  const cuts=new Map(saved.parts.map(p=>[p.name,{...p,q:crop(atlas,p)}]));
  console.log(name+'  '+width+' x '+height+', '+cuts.size+' cuts, '+pad+' px clear');
  checkLight(cuts);
  return cuts;
}
