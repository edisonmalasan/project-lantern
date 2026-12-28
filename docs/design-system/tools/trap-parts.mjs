// One drawing unit is a source pixel. Mount at (0,0), positive y down.
import { Canvas } from '../../sandbox/look/step-1/canvas.mjs';
import { arc, both, box, oval, soft, turned } from '../../sandbox/look/step-1/things.mjs';
import { light } from '../../sandbox/look/brush.mjs';

const ink = '#0b111b', dark = '#222b33', iron = '#3a4650', steel = '#94abb3', mist = '#d2dde0';
const brass = '#ab9b6c', bronze = '#76643d', edge = '#d5cba9', wax = '#6e2829', waxEdge = '#9f6869';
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
    this.lineOf(colour === wax ? waxEdge : mist, 2, arc(x,y,r-2,r-2,.54,.77));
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

function weight(add) {
  add('hour-weight-lug',p=>{
    p.rim([[-34,6],[-29,-7],[-13,-9],[-9,-25],[9,-25],[13,-9],[29,-7],[34,6]],iron);
    p.bolt(0,-10,7,brass);
  });
  add('hour-weight-chain',p=>{
    for (let y=0;y<160;y+=80) {
      for (const [width,c] of [[17,ink],[8,brass]]) {
        const loop=oval(0,y+39,15,29);
        p.lineOf(c,width,[...loop,loop[0]]);
      }
      p.lineOf(edge,3,arc(0,y+39,16,29,.44,.72));
      p.lineOf(ink,17,[[0,y-18],[0,y+19]]);
      p.lineOf(steel,8,[[0,y-18],[0,y+19]]);
    }
  });
  for (let i=0;i<=3;i++) add('hour-weight-shackle-'+(i?'warn-'+i:'ready'),p=>{
    const x=i*18;
    p.rim(soft(-34,-33,34,28,16),iron);
    p.rim(soft(-14,-41,14,35,10),bronze);
    p.rim(soft(x-46,-8,x+41,9,5),steel,4);
    p.lineOf(mist,3,[[x-39,-4],[x+38,-4]]);
    p.rim(soft(x+32,-16,x+47,15,4),brass,4);
    p.bolt(x+1,1,14,wax);
  });
  // A quarter of the casting. Two source pixels of overlap at the centre seams.
  add('hour-weight-body',p=>{
    p.fill(ink,box(-2,-2,240,160));
    // Square corner shoe behind the bevel. The bright tooth fits inside its face.
    p.fill(iron,[[193,153],[231,111],[233,153]]);
    p.fill(dark,[[208,152],[232,129],[232,152]]);
    p.lineOf(steel,3,[[201,149],[229,119]]);
    p.fill(iron,[[-2,-2],[232,-2],[232,91],[218,121],[180,152],[-2,152]]);
    p.fill(dark,[[-2,29],[232,29],[232,91],[218,121],[180,152],[-2,152]]);
    for (const x of [114,137,205]) {
      p.fill(ink,box(x,-2,x+8,101));
      p.fill(steel,box(x+8,-2,x+10,76));
    }
    p.fill(ink,box(156,-2,194,109));
    p.fill(bronze,box(162,-2,188,105));
    p.fill(brass,box(162,-2,188,66));
    p.lineOf(edge,3,[[167,4],[167,47]]);
    p.bolt(175,32,7,iron);
    p.fill(ink,[[-2,98],[224,98],[223,111],[206,128],[-2,128]]);
    p.fill(iron,[[-2,104],[219,104],[205,121],[-2,121]]);
    p.lineOf(steel,3,[[111,106],[207,106]]);
    for (let x=32;x<180;x+=62) {
      p.rim([[x-26,118],[x+26,118],[x+20,150],[x+13,157],[x-16,157],[x-23,150]],iron);
      p.lineOf(steel,3,[[x-19,123],[x+19,123]]);
    }
    // Clock face, inset into the drum.
    for (const [r,c] of [[111,ink],[104,bronze],[96,brass],[90,ink],[82,dark]])
      p.fill(c,[[-2,-2],[r,-2],...arc(0,0,r,r,0,.25,30),[-2,r]]);
    for (let i=0;i<=6;i++) p.lineOf(i%2?steel:brass,i%2?3:6,
      turned([[0,i%2?69:62],[0,77]],-i*Math.PI/12));
    p.fill(ink,[[0,42],[14,14],[42,0],[0,0]]);
  });
  add('hour-weight-hand',p=>{
    p.rim([[0,-65],[12,-44],[5,-38],[5,30],[-5,30],[-5,-38],[-12,-44]],edge,4);
    p.bolt(0,27,9,bronze);
    p.bolt(0,0,13,brass);
    p.bolt(0,0,5,dark);
  });
  // Half the bottom band. The same band, reflected, closes the top while rolling.
  add('hour-weight-warn-rim',p=>{
    const path=[[-2,-40],[198,-40],[232,-72]];
    p.lineOf(ink,16,path);
    p.lineOf(white,8,path);
    p.rim([[193,-6],[233,-48],[233,-6]],slam,5);
    p.lineOf(white,3,[[207,-12],[227,-12],[227,-32]]);
    for (let x=32;x<180;x+=62) {
      const tooth=[[x-23,-37],[x+23,-37],[x+16,-8],[x-15,-8]];
      p.rim(tooth,slam);
      p.lineOf(white,3,[[x-17,-31],[x-12,-13],[x+10,-13]]);
    }
  },slam);
  add('hour-weight-side',p=>{
    for (const [width,c] of [[17,ink],[10,white],[5,slam]])
      p.lineOf(c,width,[[0,-89],[0,89]]);
  },slam);
  add('hour-weight-lane',p=>{
    p.fill(ink,box(-6,0,6,160));
    p.fill(white,box(-2,0,2,160));
  },white);
}

function steam(add) {
  add('steam-valve-body',p=>{
    p.rim(soft(-76,-26,76,-3,11),iron);
    p.rim([[-59,-17],[-65,-58],[-51,-87],[-32,-101],[-32,-134],
      [32,-134],[32,-101],[53,-95],[66,-61],[57,-17]],iron,7);
    p.fill(dark,[[-54,-22],[-59,-46],[9,-39],[61,-66],[52,-20]]);
    p.lineOf(steel,4,[[-58,-56],[-48,-80],[-32,-90]]);
    p.rim(soft(-47,-107,46,-90,7),bronze);
    p.fill(brass,box(-37,-104,11,-99));
    for (const x of [-64,64]) p.bolt(x,-14,6,brass);
    // Bell mouth and the little side vent. At rest both are shut.
    p.rim([[-52,-149],[52,-149],[31,-117],[-31,-117]],bronze);
    p.rim(soft(-59,-157,59,-138,10),brass);
    p.lineOf(edge,4,[[-47,-152],[19,-152]]);
    p.rim(soft(44,-88,76,-65,4),brass);
    p.rim(soft(40,-91,77,-81,4),steel,4);
  });
  add('steam-valve-wheel',p=>{
    for (let i=0;i<5;i++) {
      const spoke=turned([[0,-36],[0,0]],i*2*Math.PI/5);
      p.lineOf(ink,14,spoke);
      p.lineOf(brass,6,spoke);
    }
    for (const [w,c] of [[19,ink],[10,bronze]])
      p.lineOf(c,w,arc(0,0,37,37,0,1,48));
    p.lineOf(edge,4,arc(0,0,38,38,.49,.8));
    p.bolt(0,-37,8,edge);
    p.bolt(0,0,12,wax);
  });
  add('steam-wisp',p=>{
    p.fill(mist,[[-6,0],[-5,-14],[5,-31],[4,-43],[-8,-65],[-6,-80],
      [8,-94],[2,-78],[5,-63],[17,-47],[17,-30],[3,-12],[4,0]]);
    p.fill(steel,[[-19,-13],[-26,-20],[-23,-38],[-17,-43],[-20,-29]]);
  });
  add('steam-cone',p=>{
    // Mirror a plume down the nozzle axis. The lobes grow outwards as the cap rises.
    p.fill(mist,[[-2,0],[18,0],[25,-40],...arc(31,-60,15,21,.25,-.19),
      ...arc(45,-96,19,22,.24,-.22),...arc(29,-132,31,28,.08,-.47),[-2,-124]]);
    p.fill(steel,[[4,-7],[11,-66],[35,-121],[18,-71]]);
  });
  add('steam-lane',p=>{
    p.fill(ink,box(-6,-160,6,0));
    p.fill(white,box(-2,-160,2,0));
  },white);
  add('steam-direction',p=>p.arrow(0,-36,36,26,steel),steel);
  for (let i=1;i<=3;i++) {
    const name='steam-valve-warn-'+i, r=53+i*7, h=9*i;
    add(name,p=>{
      p.rim([[49,70],[49,64-h],[68,64-h],[68,70]],bronze);
      p.rim(soft(41,59-h,77,72-h,5),steel,4);
      p.rim([[-r,5],[r,5],[39,42],[-39,42]],brass);
      p.rim(soft(-r,3,r,22,7),bronze);
      for (const s of [-1,1]) p.lineOf(edge,4,[[s*(r-5),10],[s*45,10]]);
    });
    add(name+'-light',p=>{
      p.rim(soft(-28-5*i,4,28+5*i,22,9),sweep);
      p.lineOf(white,3,[[-19-5*i,9],[14,9]]);
    },sweep);
    // One continuous half-Block repeat. Move the ribs through it in thirds.
    add('steam-jet-'+i,p=>{
      p.fill(ink,box(-80,-80,80,0));
      p.fill(white,box(-75,-80,75,0));
      p.fill('#efa1cc',box(-71,-80,71,0));
      p.fill(sweep,box(-38,-80,38,0));
      for (let j=-1;j<=1;j++) {
        const y=-12-(i-1)*80/3+j*80;
        for (const s of [-1,1]) {
          const u=y+(s===1?26:4);
          p.fill(mist,oval(s*61,u,10,20),oval(s*57,u+30,7,7));
          p.fill(sweep,oval(s*36,u-6,17,23),oval(s*39,u+31,10,12));
          p.lineOf('#f8cbe6',5,[[s*24,u+21],[s*29,u+16]]);
        }
        const v=[[-39,y+27],[0,y],[39,y+27]];
        p.lineOf(ink,14,v);
        p.lineOf(white,8,v);
      }
      p.cut(p.area(box(-100,-200,100,-80)));
      p.cut(p.area(box(-100,0,100,200)));
    },sweep);
  }
}

function mine(add) {
  add('popper-mine-dome',p=>{
    p.rim([...arc(0,-18,60,70,.5,1,44),[60,-8],[-60,-8]],iron,7);
    p.fill(dark,[[27,-77],...arc(0,-18,56,65,.91,1),[48,-15],[-52,-15],[-55,-26],[12,-41]]);
    p.lineOf(steel,4,arc(0,-18,52,62,.56,.68));
    p.lineOf(ink,5,arc(0,-89,32,74,.24,.45));
    p.lineOf(ink,5,arc(0,-89,32,74,.05,.26));
    p.rim(soft(-69,-28,69,-3,12),iron,6);
    p.lineOf(steel,3,[[-59,-23],[27,-23]]);
    for (const x of [-49,-17,17,49]) p.bolt(x,-14,5,brass);
    p.rim(soft(-25,-101,25,-78,8),wax,5);
    p.lineOf(waxEdge,3,[[-18,-96],[7,-96]]);
  });
  for (let i=0;i<=3;i++) {
    const name='popper-mine-'+(i?'warn-'+i:'ready'), h=59-16*i;
    add(name,p=>{
      const rope=[[0,1],[0,-h]];
      p.lineOf(ink,19,rope);
      p.lineOf(brass,11,rope);
      for (let y=1;y<h;y+=11) p.lineOf(edge,4,[[-5,-y],[4,-y-5]]);
      if (!i) p.rim(soft(-13,-h-6,13,6-h,5),steel,4);
    });
    if (!i) continue;
    add(name+'-light',p=>{
      p.rim(soft(-24,-1,24,20,6),slam,4);
      p.lineOf(white,3,[[-15,4],[14,4]]);
      const spark=Array.from({length:12},(_,k)=>{
        const a=Math.PI*(k/6+i*.24), r=k%2?10:k%4?18:25;
        return [r*Math.cos(a),-h+r*Math.sin(a)];
      });
      p.rim(spark,white,4);
      p.fill(slam,oval(0,-h,8));
    },slam);
  }
  // Seven splayed tongues share one cut per phase. No second pulse of light.
  for (const i of [1,2]) add('popper-mine-burst-'+i,p=>{
    const r=i===1?99:132;
    p.fill(i===1 ? slam : steel,[[0,-r],[16,-51],[28,-41],[19,-4],[0,9],[-25,-4],[-29,-47],[-13,-57]]);
    p.fill(white,[[0,6],[-21,-11],[-16,-38],[-6,-34],[1,21-r],[8,-34],[18,-40],[18,-7]]);
  },i===1 ? slam : steel);
  add('popper-mine-chip',p=>{
    p.rim([[0,-13],[13,-8],[10,11],[-9,8],[-11,-7]],iron,4);
    p.lineOf(steel,4,[[-7,-7],[0,-10],[9,-7]]);
  });
  add('popper-mine-smoke',p=>{
    for (const [x,y,r] of [[-17,0,20],[-8,-16,19],[14,-8,21],[8,12,21]])
      p.fill(iron,oval(x,y,r));
    p.fill('#66727b',[...arc(-8,-16,18,17,.49,.95),[6,-22],[-12,-20],[-22,-7]]);
  });
}

export function cuts() {
  const parts = [];
  function add(name, draw, litColour) {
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
    parts.push({name,width,height,hingeX:284-l,hingeY:284-t,ownLight:!!litColour,
      data:crop.picture(1).data});
  }
  spring(add);
  weight(add);
  steam(add);
  mine(add);
  return parts;
}
