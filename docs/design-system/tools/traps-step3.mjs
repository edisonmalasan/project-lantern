// The four mechanisms share a single page. No rotation or scaling in the packer.
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { readPng, writePng } from './sheet.mjs';
import { minDanger66, nearestDanger } from './painted-light.mjs';
import { cuts } from './trap-parts.mjs';
import { checkMoves } from './trap-moves.mjs';
import { checkProofs, proofs } from './trap-views.mjs';

const file = ext => fileURLToPath(new URL('../art/first-world/traps-step3.'+ext, import.meta.url));
const width=1024, height=512;
function pack(parts) {
  // Keep maximal empty rectangles. A placement can split several at once.
  let free=[[0,0,width,height]];
  for (const p of [...parts].sort((a,b)=>(b.width+b.height)-(a.width+a.height))) {
    const w=p.width, h=p.height;
    const score=([l,t,r,b])=>(r-l)*(b-t);
    const fits=free.filter(([l,t,r,b])=>r-l>=w && b-t>=h).sort((a,b)=>score(a)-score(b));
    assert(fits.length,'No room for '+p.name);
    const [x,y]=fits[0];
    Object.assign(p,{x,y});
    const space=[];
    for (const [l,t,r,b] of free) {
      if (l>=x+w || r<=x || t>=y+h || b<=y) { space.push([l,t,r,b]); continue; }
      if (l<x) space.push([l,t,x,b]);
      if (t<y) space.push([l,t,r,y]);
      if (r>x+w) space.push([x+w,t,r,b]);
      if (b>y+h) space.push([l,y+h,r,b]);
    }
    free=space.filter(([l,t,r,b],i)=>!space.some(([L,T,R,B],j)=>
      i!==j && L<=l && T<=t && R>=r && B>=b && (i>j || L<l || T<t || R>r || B>b)));
  }
}

function build() {
  const parts=cuts(), data=Buffer.alloc(width*height*4);
  pack(parts);
  const list={name:'traps-step3', pixelsPerUnit:160, width, height, parts:[]};
  const used=new Set();
  for (const p of parts) {
    const {name,x,y,width:w,height:h,hingeX,hingeY,ownLight}=p;
    assert([x,y,w,h].every(v=>v%4===0) && x>=0 && y>=0 && x+w<=width && y+h<=height,name);
    for (let j=0;j<h;j+=4) for (let i=0;i<w;i+=4) {
      const k=(y+j)*width+x+i;
      assert(!used.has(k),'Overlapping '+name);
      used.add(k);
    }
    list.parts.push({name,x,y,width:w,height:h,hingeX,hingeY,ownLight});
    for (let j=0;j<h;j++) p.data.copy(data,4*((y+j)*width+x),4*j*w,4*(j+1)*w);
  }
  return {png:{width,height,data},list,parts};
}

const lamp=[1.21,.97,.73];
export function worldLight(dim,d,l) {
  const none=[.096,.102,.102], sky=dim ? [.30,.37,.46] : [.79,.86,.92];
  const at=(colour,v)=>colour.map((c,i)=>none[i]+(1.25*c-none[i])*v*v);
  const day=at(sky,d), bulb=at(lamp,l);
  const k=bulb[1]**4/(day[1]**4+bulb[1]**4);
  return day.map((c,i)=>c+(bulb[i]-c)*k);
}

// The spring arrows, lane guides and spent flash keep their own light but
// must clear the same colour checks as the unlit metal.
function warning(name) {
  if (/^hour-weight-(warn-rim|side)$/.test(name)) return 0xf3443b;
  if (/^steam-(jet-[123]|valve-warn-[123]-light)$/.test(name)) return 0xe950b1;
  if (/^popper-mine-(burst-1|warn-[123]-light)$/.test(name)) return 0xf3443b;
}

export function checkStep3({savedPictures=true}={}) {
  const {png,list,parts}=build(), exported=readPng(file('png'));
  assert.deepEqual(JSON.parse(readFileSync(file('json'))),list);
  assert(exported.width===width && exported.height===height && exported.data.equals(png.data),
    'Sheet differs from drawn cuts, including their warning masks');
  const world=[], low=[Infinity,Infinity,Infinity,Infinity,Infinity];
  for (const dim of [false,true]) for (let d=0;d<=10;d++) for (let l=0;l<=5;l++)
    world.push(worldLight(dim,d/10,l/5));
  const colours=new Set([0xfe7d1d,0xf3443b,0xe950b1]);
  for (const {name,width:w,height:h,data,hingeX,hingeY,ownLight} of parts) {
    const wanted=warning(name);
    let signal=0, wax=0, steel=0, painted=0;
    for (let i=0;i<w*h;i++) if (data[4*i+3]) {
      const x=i%w, y=Math.floor(i/w);
      assert(x>=4 && y>=4 && x<w-4 && y<h-4,'Missing gutter on '+name);
      const rgb=data.readUIntBE(i*4,3);
      if (colours.has(rgb)) {
        assert.equal(rgb,wanted,'Warning spill on '+name);
        signal++;
      }
      if (rgb===0x6e2829) wax++;
      if (rgb===0x94abb3) steel++;
      if (name.startsWith('steam-jet-')) {
        assert(x-hingeX>=-80 && x-hingeX<80 && y-hingeY>=-80 && y-hingeY<0,'Jet outside lane');
        assert.equal(data[4*i+3],255,'Crack in the jet');
      }
      painted++;
    }
    assert(painted>0,'Empty cut '+name);
    if (name==='popper-mine-burst-2' || /^spring-plate-warn-[12]-light$/.test(name))
      assert(ownLight && steel>40,'Missing pale steel on '+name);
    if (name.startsWith('steam-jet-')) assert.equal(painted,160*80);
    if (['spring-plate-ready','hour-weight-shackle-ready','steam-valve-wheel','popper-mine-dome'].includes(name))
      assert(wax>40,'Missing seal on '+name);
    if (wanted) { assert(ownLight && signal>40,'No warning in '+name); continue; }
    const q={bytes:()=>({data})}, test=rgb=>nearestDanger(q,[rgb]);
    const results=[test([1,1,1]),test([1/3,1/3,1/3]),test(lamp),minDanger66(q),nearestDanger(q,world)];
    results.forEach(({best,of},i)=>{
      low[i]=Math.min(best,low[i]);
      assert(best>=(i<3?11:8),name+' too near '+of+' at light test '+i+' ('+best+')');
    });
  }
  checkMoves(parts);
  if (savedPictures) checkProofs();
  console.log(parts.length+' cuts, '+Math.round(100*parts.reduce((n,p)=>n+p.width*p.height,0)/(width*height))+
    '% packed. Nearest danger (full, third, lamp, 66, 132): '+low.map(v=>v.toFixed(2)).join(', '));
}

if (process.argv[1] && fileURLToPath(import.meta.url)===resolve(process.argv[1])) {
  const [, , action='make', family]=process.argv;
  if (action==='make') {
    const {png,list}=build();
    writePng(file('png'),png);
    writeFileSync(file('json'),JSON.stringify(list,null,2)+'\n');
  }
  assert(['picture','make','check'].includes(action),'Use make, picture or check');
  if (action!=='picture') checkStep3({savedPictures:action==='check'});
  if (action==='picture' || action==='make') {
    proofs(file('png'),JSON.parse(readFileSync(file('json'))).parts,family,worldLight);
  }
}
