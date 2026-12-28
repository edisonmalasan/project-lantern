// node docs/design-system/tools/night-twins.mjs [make | check | picture]
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { drawn } from './drawn.mjs';
import { readPng, writePng } from './sheet.mjs';
import { Picture, lay, move, sized, chain } from './painted.mjs';
import { minDanger66, nearestDanger } from './painted-light.mjs';
import { parts } from './night-twin-parts.mjs';
import { light, proof } from './night-twin-view.mjs';

const path=name=>fileURLToPath(new URL('../'+name,import.meta.url));
const file=path('art/first-world/night-twins');
const width=1024, height=512, pixelsPerUnit=160;
const bodies=['glove-walk-1','glove-walk-2','glove-wait','hat-walk','hat-hop','odd-key','boot-calm','umbrella-open'];
const stitches=Array.from({length:5},(_,i)=>'stitch-'+i);
const names=[...bodies,'odd-key-tag','odd-key-glint',...stitches];

function build() {
  const png={width,height,data:Buffer.alloc(width*height*4)}, list=[];
  for (const {svg,...p} of parts) {
    const {x,y,width:w,height:h,name,hingeX,hingeY}=p;
    assert([x,y,w,h].every(v=>Number.isInteger(v) && v%4===0),name+' BC7 grid');
    assert(x>=4 && y>=4 && x+w<=width-4 && y+h<=height-4,name+' out of bounds');
    assert(hingeX>=0 && hingeX<=w && hingeY>=0 && hingeY<=h,name+' pivot');
    for (const o of list) assert(x+w+4<=o.x || y+h+4<=o.y || o.x+o.width+4<=x || o.y+o.height+4<=y,
      name+' too close to '+o.name);
    const q=drawn(svg,3*w,3*h,{scale:3}).smaller(0,0,w,h,1/3).bytes();
    for (let j=0;j<h;j++) q.data.copy(png.data,4*((y+j)*width+x),4*j*w,4*(j+1)*w);
    list.push(p);
  }
  assert.deepEqual(list.map(p=>p.name).sort(),[...names].sort());
  return {png,json:{name:'night-twins',pixelsPerUnit,width,height,parts:list}};
}

const sweeps=['city','meadow'].map(land=>{
  const levels=[];
  for (const dim of [false,true]) for (let d=0;d<=10;d++) for (let l=0;l<=5;l++)
    levels.push(light(land,dim,d/10,l/5));
  return levels;
});

function checkMarks(cuts) {
  const wearers=[...bodies.filter(name=>name!=='odd-key'),'odd-key-tag'];
  const s=77/160;
  for (const name of wearers) {
    const part=cuts.get(name);
    assert(part.stitch,'Missing anchor on '+name);
    const [x,y]=part.stitch;
    // Lay every combination in Dim, looking both ways. In each case the
    // loop, dots or bars must still read against the dark backing.
    for (const id of stitches) for (const face of [-1,1]) {
      const dark=light('meadow',true,1,0), page=new Picture(16,16);
      const centre=chain(move(8,8),sized(s));
      lay(page,part.q,chain(centre,chain(sized(face,1),move(-x,-y))),{dark});
      lay(page,cuts.get(id).q,chain(centre,move(-12,-12)),{dark});
      let pale=0, ink=0;
      for (let j=3;j<13;j++) for (let i=3;i<13;i++) {
        const k=(j*16+i)*4;
        assert(page.p[k+3]>.98,'Hole under '+id+' on '+name);
        if (page.p[k+1]>.15) pale++;
        if (page.p[k+1]<.04) ink++;
      }
      assert(pale>=9 && ink>=30,'Low contrast on '+name+' / '+id);
    }
  }
  let closest=1;
  // Compare ivory silhouettes on the smallest patch, including subpixel drift.
  for (const dx of [0,.25,.5,.75]) for (const dy of [0,.25,.5,.75]) {
    const masks=[];
    for (const name of stitches) {
      const {width,height,hingeX,hingeY,q}=cuts.get(name);
      assert.deepEqual([width,height,hingeX,hingeY],[24,24,12,12]);
      const icon=new Picture(14,14);
      lay(icon,q,[s,0,0,s,7+dx-12*s,7+dy-12*s]);
      const mask=Uint8Array.from({length:196},(_,i)=>icon.p[i*4+1]>.35);
      assert(mask.reduce((a,b)=>a+b)>=9,name+' lost its stitches');
      for (const other of masks) {
        let different=0, union=0;
        for (let i=0;i<196;i++) {
          different+=mask[i]^other[i];
          union+=mask[i]|other[i];
        }
        closest=Math.min(closest,different/union);
      }
      masks.push(mask);
    }
  }
  assert(closest>=.25,'Stitches merge at game size');
  console.log(wearers.length+' anchors. Closest two stitches differ over '+(100*closest).toFixed(1)+'% of the marked area.');
}

function check({png,json}) {
  const list=JSON.parse(readFileSync(file+'.json')), saved=readPng(file+'.png');
  assert.deepEqual(list,json,'Stale list');
  assert(saved.width===width && saved.height===height && saved.data.equals(png.data),'Stale sheet');
  const sheet=Picture.open(file+'.png'), cuts=new Map(), lows=Array(6).fill(Infinity);
  for (const p of list.parts) {
    const {name,width:w,height:h,hingeX,hingeY}=p;
    const q=new Picture(w,h);
    lay(q,sheet,move(-p.x,-p.y));
    cuts.set(name,{...p,q});
    let left=w,top=h,right=-1,bottom=-1;
    for (let y=0;y<h;y++) for (let x=0;x<w;x++) {
      const a=q.p[4*(y*w+x)+3];
      if (!a) continue;
      assert(x && y && x<w-1 && y<h-1,name+' clipped');
      if (a<.5) continue;
      left=Math.min(left,x); top=Math.min(top,y); right=Math.max(right,x); bottom=Math.max(bottom,y);
    }
    assert(right>left && bottom>top,name+' empty');
    if (bodies.includes(name)) {
      assert(w===160 && h===160 && left>=8 && top>=8 && right<152 && bottom<=151,name+' outside 0.9 Block body');
      if (!name.startsWith('umbrella-')) assert.deepEqual([hingeX,hingeY],[80,152],name+' foot pivot');
      assert.equal(bottom,151,name+' contact');
    }
    if (p.stitch) {
      const [cx,cy]=p.stitch;
      for (let y=cy-11;y<cy+11;y++) for (let x=cx-11;x<cx+11;x++)
        assert(q.p[(y*w+x)*4+3]>.99,name+' stitch crosses the edge');
    }
    const tests=[...[[1,1,1],[1/3,1/3,1/3],[1.21,.97,.73]].map(rgb=>nearestDanger(q,[rgb])),
      minDanger66(q),...sweeps.map(levels=>nearestDanger(q,levels))];
    assert.equal(tests[0].brightEdge,0,name+' bright fringe');
    tests.forEach(({best,of},i)=>{
      assert(best>=8,name+' within '+best.toFixed(2)+' of '+of+' under light test '+i);
      lows[i]=Math.min(lows[i],best);
    });
  }
  console.log(cuts.size+' cuts, 160 px/Block. Nearest danger (raw, third, lamp, 66, City 132, Meadow 132): '+
    lows.map(n=>n.toFixed(2)).join(' / '));
  checkMarks(cuts);
  return cuts;
}

const action=process.argv[2]??'make';
assert(['make','picture','check'].includes(action),'Use make, picture or check');
const made=build();
if (action==='make') {
  writePng(file+'.png',made.png);
  writeFileSync(file+'.json',JSON.stringify(made.json,null,2)+'\n');
}
proof(check(made),action!=='check');
