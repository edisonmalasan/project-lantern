// Proofs read back the packed PNG and its pivots, including for the sideways mounts.
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';
import Mask from '../art/mask-art.js';
import { Picture, chain, lay, move, sized, smooth, turned, lab } from './painted.mjs';
import { readPng, toLinear } from './sheet.mjs';
import { coolWarm, dangers } from './painted-light.mjs';
import { drawn, real } from './drawn.mjs';
import { stamp, spirit, save } from './side-ground-view.mjs';
import { spring, weight, steam, mine } from './trap-moves.mjs';

const B=77, scale=B/160;
const scenes={
  'popper-mine':{
    title:'06    Popper mine', note:'0.90 s of fuse    /    Hit radius 2.5 Blocks from the centre of the cell',
    blocks:35, floor:280, below:216, lamps:[3.05,8.65,14.35,20.05,25.7,29.5], players:[1.04,33.95],
    pits:[22.9,27.5,31.5],
    show({pose}) {
      for (const [x,t,label] of [[2.32,-1,'Ready'],[5.8,.1,'0.10   First spark'],[11.5,.4,'0.40   Short fuse'],
        [17.2,.79,'0.79   Last spark'],[22.9,.9,'0.90   Hit'],[27.5,55/60,'Next tick   Clear'],[31.5,1.12,'1.12   Spent']])
        pose(x,0,mine(t),label);
    }
  },
  'steam-valve':{
    title:'05    Steam valve', note:'0.70 s of whistle    /    1.50 s of steam    /    4.00 s to cool',
    blocks:21, floor:358, lamps:[3.65,10.35,17.32], players:[1.25,19.55],
    show({pose,wall,caption}) {
      pose(2.6,0,steam(-1),'Ready');
      pose(4.8,0,steam(3.1),'Cooling');
      wall(6.6,0,3.82);
      pose(6.6,-3.19,steam(.58),'',90);
      pose(6.6,-1.79,steam(.73),'',90);
      caption(10.1,'0.58   Whistle above     /     0.73   Live below');
      pose(14.55,0,steam(.03),'0.03   First turn');
      pose(16.25,0,steam(.27),'0.27   Second');
      pose(18.35,0,steam(.56),'0.56   Third');
    }
  },
  'hour-weight':{
    title:'04    Hour weight', note:'0.90 s of rattle    /    Drop at 20 Blocks per second    /    Roll at 8',
    blocks:36, floor:666, lamps:[5.4,13.59,17.69,21.79,25.89,29.99], players:[1,34.96],
    show({pose,page,floor}) {
      const ceiling=floor-8*B;
      lay(page,drawn('<path fill="#344452" stroke="#0b111b" stroke-width="4" d="M0 35H'+page.w+'V'+ceiling+'H0Z"/>',page.w,page.h),move(0,0));
      for (const [x,t,label] of [[3.37,-1,'Ready'],[7.44,.1,'0.10   First tick'],[11.54,.37,'0.37   Second tick'],
        [15.64,.72,'0.72   Last tick'],[19.74,.9,'0.90   Release'],[23.84,1,'1.00   Falling'],
        [27.94,1.25,'Rolling'],[32.04,2.725,'Stopped']]) {
        const y=t<=.9 ? 0 : t===1 ? 2 : 4;
        pose(x,-5,weight(t,{y,gap:4-y,rolling:t===1.25,spent:t>2,roll:t>2?13:t===1.25?1.2:0}),label);
      }
    }
  },
  'spring-plate':{
    title:'03    Spring plate', note:'Contact    /    0.50 s to launch    /    1.00 s to reset',
    blocks:17, floor:222, lamps:[5.16,12.31], players:[1.4,15.8],
    show({pose,wall}) {
      for (const [x,t,label] of [[2.9,-1,'Ready'],[4.3,0,'0.00   Click'],[6,.25,'0.25   Lock'],
        [7.8,.5,'0.50   Throw'],[9.7,.8,'0.80   Return'],[11.4,1.5,'1.50   Ready']])
        pose(x,0,spring(t),label);
      wall(13,0,2.33);
      pose(13,-1.77,spring(.3),'Across',90);
      pose(13,-.53,spring(.5),'',90);
    }
  }
};

function background(w,h,floor,night,lamps,pits=[]) {
  const page=new Picture(w,h);
  const top=real(night?'#111d34':'#588099'), bottom=real(night?'#364255':'#c4d3cc');
  const rock=real(night?'#192434':'#303e48'), lip=real(night?'#596170':'#8b9b9b');
  const ink=real('#0b111b');
  for (let y=0;y<h;y++) for (let x=0;x<w;x++) {
    const i=(y*w+x)*4, weight=Math.min(1,y/floor)**2;
    const hole=pits.some(c=>Math.abs(x+.5-c*B)<1.5*B);
    const ground=floor+(hole?B:0);
    const d=Math.min(...lamps.map(l=>Math.hypot(x-l*B,y-floor+63)));
    const glow=(night ? .34 : .055)*(Math.exp(-d*d/1700)+.28*Math.exp(-d*d/19500));
    for (let k=0;k<3;k++) {
      const sky=top[k]+(bottom[k]-top[k])*weight+glow*[1,.76,.43][k];
      page.p[i+k]= y<floor ? sky : y<ground ? rock[k]*(1-.5*(y-floor)/B) :
        y<ground+3 || y>ground+12 ? ink[k] : y<ground+6 && x%B>3 ? lip[k] : rock[k];
    }
    page.p[i+3]=1;
  }
  return page;
}

// Code circle at the exact fuse-cell radius. All the ink, ticks and red sit inside it.
function ring(page,x,y,radius) {
  const ink=real('#0b111b'), pale=real('#f6f4e4'), red=real('#f3443b');
  for (let j=Math.floor(y-radius);j<y+radius;j++) for (let i=Math.floor(x-radius);i<x+radius;i++) {
    const u=i+.5-x,v=j+.5-y, r=Math.hypot(u,v);
    const depth=(radius-r)/scale;
    if (depth < -1 || depth > 45) continue;
    const angle=Math.atan2(v,u)*12/Math.PI, tick=Math.round(angle);
    const side=Math.abs(angle-tick)*r*Math.PI/(12*scale), tip=tick%3?28:42;
    const bands=[[0,20,ink],[4,16,pale],[8,16,red]];
    if (side<6) bands.push([14,tip,ink]);
    if (side<2.5) bands.push([18,tip-3,pale]);
    for (const [a,b,c] of bands) {
      const k=Math.min(1,.5+Math.min(depth-a,b-depth)*scale);
      if (k<=0) continue;
      const n=(j*page.w+i)*4;
      for (let z=0;z<3;z++) page.p[n+z]+=(c[z]-page.p[n+z])*k;
    }
  }
}

// Local proof adjustment only. Keep the shared player's flame, mask and bright highlights.
function wick(page,x,y,glow) {
  const opts={who:'wick',pose:'idle',x:130,y:212,scale:.8*B/100,time:.3,glow};
  for (const only of ['flame','body','mask']) {
    const q=drawn(Mask.spirit({...opts,only}),260,260);
    if (only==='body') {
      const original=q.p.slice();
      coolWarm(q,.4);
      for (let i=0;i<q.p.length;i+=4) if (q.p[i+3]) {
        const red=original[i]/original[i+3];
        const mid=smooth(.18,.42,red)*(1-smooth(.7,.96,red));
        for (let c=i;c<i+3;c++) q.p[c]=original[c]+mid*(q.p[c]-original[c]);
      }
    }
    lay(page,q,move(x-130,y-212));
  }
}

// Check both players on the saved page, including the blended, rounded pixels.
function checkPlayers(name,{floor,players}) {
  const {width,height,data}=readPng(fileURLToPath(new URL('../pictures/'+name+'.png',import.meta.url)));
  const targets=Object.entries(dangers).map(([key,rgb])=>[key,lab(...rgb)]);
  let snare=Infinity, nearest=Infinity;
  for (let row=0;row<3;row++) for (const [i,x] of players.entries()) {
    const feet=56+(height-56)*row/3+floor, left=Math.round(x*B);
    for (let v=feet-180;v<feet;v++) for (let u=left-51;u<left+72;u++) {
      const j=(v*width+u)*4;
      const [l,a,b]=lab(toLinear(data[j]/255),toLinear(data[j+1]/255),toLinear(data[j+2]/255));
      for (const [key,c] of targets) {
        const d=100*Math.hypot(l-c[0],a-c[1],b-c[2]);
        nearest=Math.min(nearest,d);
        if (!i && key==='snare') snare=Math.min(snare,d);
      }
    }
  }
  console.log(name+' players: nearest '+nearest.toFixed(2)+', Wick to Snare '+snare.toFixed(2));
  assert(nearest>=8 && snare>=12,'Player too near a danger in '+name);
}

export function checkProofs() {
  for (const [name,scene] of Object.entries(scenes)) checkPlayers(name,scene);
}

function proof(name,scene,parts,worldLight) {
  const {title,note,blocks,floor,players,lamps}=scene;
  const w=B*blocks,h=floor+(scene.below??52),head=56;
  const all=new Picture(w,h*3+head), labels=[];
  for (let i=0;i<all.p.length;i+=4) all.p.set([.0035,.006,.011,1],i);
  labels.push([19,11,title,24,'#f3ead2'],[w/2,18,note,16,'#c8d4d6',true],
    [w-163,18,'77 px per Block',16,'#c8d4d6']);
  for (let row=0;row<3;row++) {
    const night=row===1, y0=head+row*h;
    const page=background(w,h,floor,night,lamps,scene.pits);
    const light=(x,y)=>worldLight(night,1,Math.max(0,1-Math.min(...lamps.map(l=>Math.hypot(x-l*B,y-floor+63)))/(8*B)));
    if (night) for (const x of lamps) {
      stamp(page,'painted-lamp',x*B,floor,light(x*B,floor));
      stamp(page,'painted-lamp-light',x*B,floor);
    }
    function wall(x,base,height) {
      const a=x*B,b=floor-base*B;
      lay(page,drawn('<path fill="#344452" stroke="#0b111b" stroke-width="3" d="M'+(a-21)+' '+b+
        'h20v-'+height*B+'h-20Z"/>',w,h),move(0,0));
    }
    function caption(left,label) { labels.push([left*B,y0+h-34,label,15,'#dedccf',true]); }
    function pose(left,offset,frame,label,angle=0) {
      const x=left*B,y=floor+offset*B;
      const parent=chain(move(x,y),chain(turned(angle),sized(scale)));
      for (const {name,x:u,y:v,sx=1,sy=1,turn=0,much=1,radius} of frame) {
        const m=chain(parent,chain(move(u,v),chain(turned(turn),sized(sx,sy))));
        if (name==='trap-glint') { stamp(page,name,m[4],m[5]); continue; }
        if (name==='circle') { ring(page,m[4],m[5],radius*scale); continue; }
        const p=parts.get(name);
        lay(page,p.q,chain(m,move(-p.hingeX,-p.hingeY)),{dark:p.ownLight?1:light(m[4],m[5]),much});
      }
      if (label) caption(left,label);
    }
    scene.show({pose,wall,page,floor,caption});
    wick(page,players[0]*B,floor,night ? .3 : .075);
    spirit(page,'reed',players[1]*B,floor,'idle',night ? .3 : .075);
    if (row===2) for (let i=0;i<page.p.length;i+=4) {
      const l=(page.p[i]*.2126+page.p[i+1]*.7152+page.p[i+2]*.0722)/3;
      page.p.fill(l,i,i+3);
    }
    all.p.set(page.p,y0*w*4);
    labels.push([15,y0+9,['Bright','Dim with lamps','Grey at 1/3 light'][row],15,'#ffffff']);
  }
  save(all,name,labels);
  checkPlayers(name,scene);
}

export function proofs(file,list,family,worldLight) {
  const sheet=Picture.open(file), parts=new Map();
  for (const p of list) {
    const q=new Picture(p.width,p.height);
    lay(q,sheet,move(-p.x,-p.y));
    parts.set(p.name,{...p,q});
  }
  for (const name of family?[family]:Object.keys(scenes)) proof(name,scenes[name],parts,worldLight);
}
