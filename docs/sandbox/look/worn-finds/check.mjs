// node docs/sandbox/look/worn-finds/check.mjs [--write-proof]
// The four rows are crops at actual 720p play size, not scaled-down scenes.
import { readFileSync } from 'node:fs';
import assert from 'node:assert/strict';
import { readPng, writePng, fromLinear, toLinear } from '../../../design-system/tools/sheet.mjs';
import { lab } from '../../../design-system/tools/painted.mjs';
import { silver, backing } from './mobs.mjs';

const tokens=JSON.parse(readFileSync(new URL('../../../design-system/tokens.json',import.meta.url))).color.tokens;
const value=name=>tokens.find(t=>t.name===name).value.game.match(/[a-f0-9]{2}/gi).map(x=>parseInt(x,16));
const linear=Array.from({length:256},(_,i)=>toLinear(i/255));
const rgb=bytes=>bytes.map(x=>linear[x]);
const distance=(a,b)=>100*Math.hypot(a[0]-b[0],a[1]-b[1],a[2]-b[2]);
const view=name=>new URL(name+'-1280.png',import.meta.url);
function open(name) {
  const {data,width,height}=readPng(view(name));
  assert.equal(width,1280); assert.equal(height,720);
  return data;
}

// Same full-strength Machado matrices as design-system/tools/check-colours.mjs.
// Convert in linear light before clamping and encoding the displayed bytes.
const grey=[.2126,.7152,.0722];
const profiles={
  grey:[...grey,...grey,...grey],
  protan:[.152286,1.052583,-.204868,.114503,.786281,.099216,-.003882,-.048116,1.051998],
  deutan:[.367322,.860646,-.227968,.280085,.672501,.047413,-.01182,.04294,.968881],
  tritan:[1.255528,-.076749,-.178779,-.078411,.930809,.147602,.004733,.691367,.3039]
};
const through=(m,[r,g,b])=>[0,3,6].map(i=>Math.min(1,Math.max(0,r*m[i]+g*m[i+1]+b*m[i+2])));
const danger=['danger-slam','danger-sweep','danger-toll','danger-snare'];
const others=['wick','reed','tallow','glim','thread','thread-core'];
for (const [name,m] of Object.entries({normal:[1,0,0,0,1,0,0,0,1],...profiles})) {
  const asLab=bytes=>lab(...through(m,rgb(bytes)));
  const near=list=>Math.min(...list.map(t=>distance(asLab(silver),asLab(value(t)))));
  const y=bytes=>through(profiles.grey,through(m,rgb(bytes)))[0];
  const contrast=(y(silver)+.05)/(y(backing)+.05);
  console.log(name,'line / ink',contrast.toFixed(2),'danger',near(danger).toFixed(2),'others',near(others).toFixed(2));
  assert(contrast>=4.5);
  assert(near(danger)>=10, name+' outline too close to a warning');
  // In grey the thread's beads and the Mob's silhouette distinguish the two.
  if (name!=='grey') assert(near(others)>=8);
}

const owner=open('eyes-dim'), peer=open('eyes-friend');
const targets=danger.map(t=>lab(...rgb(value(t))));
function scan(name,data,warning=null) {
  const cache=new Set();
  let nearest=Infinity,signal=0;
  for (let i=0;i<data.length;i+=4) {
    const r=data[i],g=data[i+1],b=data[i+2],x=i/4%1280,y=Math.floor(i/5120);
    // Only the lit red teeth in the warning pose. The very same pixels must survive on both PCs.
    if (warning && x>=warning[0] && x<=warning[1] && y>=415 && y<=479 && r>140 && r-g>50 && r-b>75) {
      signal++;
      if (data===owner || data===peer)
        assert(owner[i]===peer[i] && owner[i+1]===peer[i+1] && owner[i+2]===peer[i+2]);
      continue;
    }
    const key=(r<<16)+(g<<8)+b;
    if (cache.has(key)) continue;
    cache.add(key);
    const colour=lab(linear[r],linear[g],linear[b]);
    for (const target of targets) nearest=Math.min(nearest,distance(colour,target));
  }
  console.log(name,'nearest danger',nearest.toFixed(2),'warning pixels',signal);
  assert(nearest>=8);
  if (warning) assert(signal>0);
}
for (const name of ['list-bright','list-friend','list-dim','cards','eyes-bright']) scan(name,open(name));
scan('list-warning',open('list-warning'),[136,190]);
scan('eyes-dim',owner,[935,986]);
scan('eyes-friend',peer,[935,986]);

function count(data,x,y,w,h) {
  let n=0;
  for (let j=y;j<y+h;j++) for (let k=x;k<x+w;k++) {
    const i=4*(j*1280+k);
    if (silver.every((v,c)=>data[i+c]===v)) n++;
  }
  return n;
}
assert.equal(count(peer,0,360,1280,170),0);
assert.equal(count(owner,780,394,74,110),0); // Snipper beside Wick
for (const [x,w] of [[90,48],[138,42],[180,90],[971,94],[1072,62],[1135,70]]) {
  assert(count(owner,x,400,w,106)>0,'Missing outline at '+x);
}
const pair=open('eyes-bright');
assert.equal(count(pair,912,191,113,84),0);
assert(count(pair,912,551,113,84)>0);

const proof=Buffer.alloc(1280*720*4);
Object.values(profiles).forEach((m,row)=>{
  for (let i=0;i<1280*180;i++) {
    const from=(1280*350+i)*4, to=(row*1280*180+i)*4;
    const c=through(m,[linear[owner[from]],linear[owner[from+1]],linear[owner[from+2]]]);
    for (let k=0;k<3;k++) proof[to+k]=Math.round(fromLinear(c[k])*255);
    proof[to+3]=255;
  }
});
if (process.argv.includes('--write-proof')) writePng(view('sight'),{data:proof,width:1280,height:720});
assert(proof.equals(open('sight')),'Proof out of date. Run with --write-proof.');
