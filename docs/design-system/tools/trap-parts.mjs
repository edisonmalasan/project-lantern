// One drawing unit is a source pixel. Mount at (0,0), positive y down.
import { Canvas } from '../../sandbox/look/step-1/canvas.mjs';
import { arc, both, box, oval, soft, turned } from '../../sandbox/look/step-1/things.mjs';
import { light } from '../../sandbox/look/brush.mjs';

const ink = '#0b111b', dark = '#222b33', iron = '#3a4650', steel = '#94abb3', mist = '#d2dde0';
const brass = '#ad9b69', bronze = '#786238', edge = '#d6c799', wax = '#6e2829';
const snare = '#fe7d1d', slam = '#f3443b', sweep = '#e950b1', white = '#f6f4e4';

class Pen extends Canvas {
  fill(colour, ...loops) { this.lay(this.area(...loops), light(colour)); }
  lineOf(colour, width, points) { this.lay(this.line(points, width), light(colour)); }
  rim(points, colour, width = 5) {
    this.fill(colour, points);
    this.lineOf(ink, width, [...points, points[0]]);
  }
  bolt(x, y, r, colour = steel) {
    this.fill(ink, oval(x,y,r+3));
    this.fill(colour, oval(x,y,r));
    this.lineOf(colour === wax ? '#b67c73' : mist, 2, arc(x,y,r-2,r-2,.54,.77));
  }
  arrow(x, y, w, h, colour) {
    const v = [[x-w,y+h],[x,y],[x+w,y+h]];
    this.lineOf(ink, 23, v);
    this.lineOf(white, 15, v);
    this.lineOf(colour, 9, v);
  }
}

function spring(add) {
  function plate(p, height, click = 0) {
    // A single steel helix. The dark return stroke always passes behind the bright winding.
    const top = -height, step = (height-23)/4;
    if (!click) {
      p.rim(box(-10,top+12,10,-6),dark);
      p.fill(steel,box(-7,top+14,-3,-8));
      for (let i = 0; i < 4; i++) {
        const y = top+13+i*step;
        p.lineOf(ink,14,[[-37,y],[37,y+step/2],[-37,y+step]]);
        p.lineOf(iron,7,[[-37,y],[37,y+step/2]]);
        p.lineOf(steel,7,[[37,y+step/2],[-37,y+step]]);
        p.lineOf(mist,3,[[-8,y+.8*step],[-26,y+.925*step]]);
      }
    }
    p.rim(soft(-75,-13,75,-3,8),iron);
    p.lineOf(steel,2,[[-67,-9],[-43,-9]]);
    if (click) {
      p.fill(ink,soft(-64,top+6,64,-4,5));
      for (let i = -2; i <= 2; i++)
        p.lineOf(mist,5,[[i*21-6,-8],[i*21+5,top+11]]);
    }
    const tread = both([[78,top+9],[69,top+17],[45,top+17],[39,top+21]]);
    p.rim([[-68,top+3],[68,top+3],...tread],bronze);
    p.fill(brass, [[-68,top+5],[67,top+5],[74,top+9],[54,top+12],[-68,top+12],[-74,top+9]]);
    p.lineOf(edge,3,[[-71,top+8],[-65,top+5],[19,top+5]]);
    for (const s of [-1,1]) {
      for (let i=0;i<3;i++) p.lineOf(ink,3,[[s*(30+10*i),top+14],[s*(36+10*i),top+7]]);
      const a = s*(click === 2 ? 1.55 : click ? .55 : .12);
      const hinge = s*60;
      p.rim(turned(soft(hinge-6,-35,hinge+6,-6,5),a,hinge,-12),brass,4);
      p.bolt(hinge,-12,7,s<0 ? wax : steel);
    }
  }
  add('spring-plate-ready',p=>plate(p,56));
  for (const i of [1,2]) {
    const name = 'spring-plate-warn-'+i;
    add(name,p=>plate(p,53-11*i,i));
    add(name+'-light', p=>p.arrow(0,-64+11*i,32,20,snare),snare);
  }
  add('spring-plate-fires',p=>plate(p,224));
  add('spring-plate-rest',p=>plate(p,109));
}

export function cuts() {
  const parts = [];
  function add(name, draw, danger) {
    // Trim the cut around both the painting and its pivot. Leave a full BC7 block on all sides.
    const pen = new Pen(560,560,1,{x:280,y:280});
    draw(pen);
    let l=280, r=280, t=280, b=280;
    for (let i=0;i<pen.a.length;i++) if (pen.a[i]>0) {
      const x=i%560, y=Math.floor(i/560);
      l=Math.min(l,x); r=Math.max(r,x); t=Math.min(t,y); b=Math.max(b,y);
    }
    if (l<4 || t<4 || r>=556 || b>=556) throw Error('Clipped '+name);
    const width=8+4*Math.ceil((r-l+1)/4), height=8+4*Math.ceil((b-t+1)/4);
    const crop=new Canvas(width,height,1);
    for (let y=t;y<=b;y++) {
      const i=y*560+l, j=(y-t+4)*width+4;
      crop.a.set(pen.a.subarray(i,i+r-l+1),j);
      crop.rgb.set(pen.rgb.subarray(3*i,3*(i+r-l+1)),3*j);
    }
    parts.push({name,width,height,hingeX:284-l,hingeY:284-t,ownLight:!!danger,
      danger, data:crop.picture(1).data});
  }
  spring(add);
  return parts;
}
