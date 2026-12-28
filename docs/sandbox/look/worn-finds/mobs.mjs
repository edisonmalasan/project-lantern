// Assemble the step-1 parts at twice the 1080p size. One mask for a whole pose.
// The Boolean choices in the examples stand in for WorldGuest.Outlines.
import { mkdtempSync, readFileSync, rmdirSync, unlinkSync } from 'node:fs';
import { join } from 'node:path';
import { tmpdir } from 'node:os';
import { pathToFileURL } from 'node:url';
import { readPng, writePng, fromLinear } from '../../../design-system/tools/sheet.mjs';
import { clamp, place, smooth } from '../brush.mjs';

const resource = file=>new URL('../step-1/'+file,import.meta.url);
const sheet = JSON.parse(readFileSync(resource('mobs.json')));
const poses = JSON.parse(readFileSync(resource('poses.json')));
const parts = Object.fromEntries(sheet.parts.map(part=>[part.name,part]));
const B=153.6, W=608, H=512, feet=462, N=W*H;
export const silver=[195,216,192], backing=[11,17,27];
let image, dir;
const files=new Map();
export function clean() {
  if (!dir) return;
  for (const file of files.values()) unlinkSync(file);
  rmdirSync(dir);
}

// Only the outside edge. Do not stroke a wheel hub, a handle hole or the seams between limbs.
function edging(body,danger) {
  const outside=new Uint8Array(N), queue=new Int32Array(N);
  let n=0;
  function visit(i) {
    if (!outside[i] && body[i]<.5) { outside[i]=1; queue[n++]=i; }
  }
  visit(0);
  for (let k=0;k<n;k++) {
    const i=queue[k];
    if (i%W) visit(i-1);
    if (i%W<W-1) visit(i+1);
    if (i>=W) visit(i-W);
    if (i<N-W) visit(i+W);
  }
  // Distances from silhouette and warning in supersampled pixels.
  const edge=new Uint8Array(N).fill(255);
  for (let i=0;i<N;i++) {
    const warn=danger[i]>.1;
    if (!warn && (outside[i] || !(outside[i-1] || outside[i+1] || outside[i-W] || outside[i+W]))) continue;
    const r=warn?12:10;
    for (let y=-r;y<=r;y++) for (let x=-r;x<=r;x++) {
      const j=i+y*W+x, d=x*x+y*y;
      if (d>r*r || !outside[j]) continue;
      if (warn) edge[j]=0;
      else if (d<edge[j]) edge[j]=d;
    }
  }
  return edge;
}

function assemble(who,pose,eyes,lighting) {
  image??=readPng(resource('mobs.png'));
  const rgba=new Float32Array(4*N), body=new Float32Array(N), danger=new Float32Array(N);
  for (const part of poses[who][pose]) {
    const signal=part.name.includes('danger'), lit=signal || /-lamp-|eye|rivet/.test(part.name);
    place(image,parts[part.name],{
      ...part,x:W/2/B+part.x,y:feet/B+part.y,scale:1/sheet.pixelsPerUnit
    },(i,c,a)=>{
      const mask=signal?danger:body;
      mask[i]+=a*(1-mask[i]);
      const light=lit?1:lighting==='edge'?.16+.94*smooth(-30,30,i%W-W/2):lighting==='lit'?.87:.22;
      for (let k=0;k<3;k++) rgba[4*i+k]=rgba[4*i+k]*(1-a)+c[k]*light*a;
      rgba[4*i+3]+=a*(1-rgba[4*i+3]);
    },{B,W,H});
  }
  const edge=eyes?edging(body,danger):null, data=Buffer.alloc(4*N);
  for (let i=0;i<feet*W;i++) {
    const a=rgba[4*i+3];
    if (edge && edge[i]>0 && edge[i]<=100 && i<(feet-6)*W) {
      const rim=edge[i]<=36?silver:backing;
      data.set([...rim,255],4*i);
    } else if (a>0) {
      for (let k=0;k<3;k++) data[4*i+k]=Math.round(255*fromLinear(clamp(rgba[4*i+k]/a)));
      data[4*i+3]=Math.round(a*255);
    }
  }
  return {width:W,height:H,data};
}

export function mob(who,x,y,{pose='usual',eyes=true,lighting='dark',left=false}={}) {
  const key=[who,pose,eyes,lighting].join('-');
  if (!files.has(key)) {
    dir??=mkdtempSync(join(tmpdir(),'lantern-mobs-'));
    const file=join(dir,key+'.png');
    writePng(file,assemble(who,pose,eyes,lighting));
    files.set(key,file);
  }
  return `<image transform="translate(${x} ${y}) scale(${left?-1:1} 1)" x="${-W/4}" y="${-feet/2}" width="${W/2}" height="${H/2}" href="${pathToFileURL(files.get(key)).href}"/>`;
}
