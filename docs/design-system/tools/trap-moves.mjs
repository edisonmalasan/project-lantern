// Local source pixels, y down. Rotate the complete assembly about its mount.
// t is seconds since trigger, negative when armed. Movement and hits belong to Rules.
import assert from 'node:assert/strict';
import { Picture, lay, move, sized, chain } from './painted.mjs';

const cut=(name,x=0,y=0,options={})=>({name,x,y,...options});
const glint=(x,y)=>cut('trap-glint',x,y);
const ease=v=>v*v*(3-2*v);

export function spring(t) {
  if (t<0 || t>=1.5) return [cut('spring-plate-ready'),glint(-19,-53)];
  if (t<.5) {
    const name='spring-plate-warn-'+(t<.25?1:2);
    return [cut(name),cut(name+'-light')];
  }
  if (t<.75) return [cut('spring-plate-fires',0,0,{sy:1-.51*ease((t-.5)*4)})];
  return [cut('spring-plate-rest',0,0,{sy:1-.49*ease((t-.75)/.75)})];
}

// x,y are Block offsets right and down from the hanging centre. gap measures
// from the lower face to the floor. roll is signed Block travel since landing.
export function weight(t,{x=0,y=0,gap=0,roll=0,rolling=false,spent=false,links=1}={}) {
  const ready=t<0, held=t<.9, rattling=held && !ready;
  // The last tick draws the links taut. From release on use the supplied centre exactly.
  const rattle=rattling ? 1-ease(Math.max(0,Math.min(1,(t-.72)/.16))) : 0;
  const shift=Math.sin(60*t)*7*rattle;
  const slack=Math.min(24,Math.max(0,t)*40)*rattle;
  const X=x*160, Y=y*160+slack;
  const frame=[];
  for (let j=0;j<links;j++) frame.push(cut('hour-weight-chain',shift*(j%2?-1:1),-480-160*j));
  if (held) {
    frame.push(cut('hour-weight-chain',-shift,-320,{sy:1+Y/160}));
    frame.push(cut('hour-weight-lug',-shift,Y-160));
  }
  const tick=ready?'ready':'warn-'+Math.min(3,1+Math.floor(t/.3));
  frame.push(cut('hour-weight-shackle-'+tick,shift,held?-251+Y/2:-322));
  if (ready) frame.push(glint(-21,-268));
  const hot=!ready && !spent;
  for (const sx of [-1,1]) {
    const length=gap*160-slack;
    if (hot && !rolling && length>0)
      frame.push(cut('hour-weight-lane',X+sx*240,Y+160,{sy:length/160}));
    for (const sy of [-1,1]) frame.push(cut('hour-weight-body',X+shift/2,Y,{sx,sy}));
  }
  frame.push(cut('hour-weight-hand',X+shift/2,Y,{turn:-32+roll*180/Math.PI+shift}));
  if (hot) for (const sx of [-1,1]) {
    frame.push(cut('hour-weight-warn-rim',X+shift/2,Y+160,{sx}));
    if (rolling) {
      frame.push(cut('hour-weight-warn-rim',X,Y-160,{sx,sy:-1}));
      frame.push(cut('hour-weight-side',X+sx*232,Y));
    }
  }
  return frame;
}

export function steam(t) {
  const ready=t<0 || t>=6.2, hot=!ready && t<2.2;
  const stage=t<.7/3 ? 1 : t<1.4/3 ? 2 : 3;
  const frame=[cut('steam-valve-body')];
  if (hot) {
    if (t<.7) {
      for (const x of [-74,74]) frame.push(cut('steam-lane',x,-160,{sy:6}));
      for (const sx of [-1,1]) frame.push(cut('steam-cone',0,-160,{sx,sy:stage/3,much:.86}));
      for (let i=1;i<=5;i+=2) frame.push(cut('steam-direction',0,-160-i*160+20));
    } else {
      const phase=1+Math.floor((t-.7)*12+1e-7)%3;
      for (let i=0;i<12;i++) frame.push(cut('steam-jet-'+phase,0,-160-80*i));
    }
    const name='steam-valve-warn-'+stage;
    frame.push(cut(name,0,-160),cut(name+'-light',0,-186));
  } else {
    const much=ready ? .44 : .68*(6.2-t)/4;
    frame.push(cut('steam-wisp',-4,-158,{much,sy:ready ? .78 : 1.35}));
    if (ready) frame.push(glint(-24,-157));
  }
  frame.push(cut('steam-valve-wheel',-4,-57,{turn:ready?0:stage*90}));
  return frame;
}

export function mine(t) {
  const centre=-80;
  if (t<0) return [cut('popper-mine-dome'),cut('popper-mine-ready',0,-101),glint(0,-166)];
  const ring={name:'circle',x:0,y:centre,radius:400};
  if (t<.9) {
    const name='popper-mine-warn-'+(1+Math.floor(t/.3));
    const swell=1+.10*Math.sin(2*Math.PI*t/.9)**2;
    return [
      ring,
      cut('popper-mine-dome',0,0,{sx:swell,sy:swell}),
      cut(name,0,-101*swell),cut(name+'-light',0,-101*swell,{sx:swell})
    ];
  }
  // At 60 Hz tick 54 is the hit. Compare absolute times so 55/60 is already safe.
  const age=t-.9, hit=t<55/60, frame=hit ? [ring] : [];
  if (age>=.6) return frame;
  for (let i=0;i<5;i++) {
    const d=age*(i-2)*95;
    frame.push(cut('popper-mine-smoke',d,centre-age*(i%2?265:124),
      {sx:1+age*1.4,sy:1+age,turn:i*55,much:1-age/.6}));
  }
  for (let i=-2;i<=2;i++) {
    const x=(18+age*251)*i, y=centre+age*(1800*age-1010+Math.abs(i)*214);
    if (y<0) frame.push(cut('popper-mine-chip',x,y,{turn:i*83+age*750}));
  }
  if (t<56/60) for (let i=0;i<7;i++) {
    frame.push(cut('popper-mine-burst-'+(hit?1:2),0,centre,
      {turn:i*360/7,sy:i%2?1:.78,much:hit?1:.86}));
  }
  return frame;
}

function checkWeight(body) {
  const {width,height,hingeX,hingeY,data}=body;
  const quarter=new Picture(width,height), drum=new Picture(231,154);
  for (let i=3;i<data.length;i+=4) quarter.p[i]=data[i]/255;
  const casting=weight(.9,{gap:4}).filter(v=>v.name==='hour-weight-body');
  assert.equal(casting.length,4);
  for (const {sx,sy} of casting) {
    lay(drum,quarter,chain(move(drum.w/2,drum.h/2),
      chain(sized(sx*77/160,sy*77/160),move(-hingeX,-hingeY))));
  }
  for (let y=0;y<drum.h;y++) {
    let covered=0;
    for (let x=0;x<drum.w;x++) if (drum.p[(y*drum.w+x)*4+3]>=.5) covered++;
    assert.equal(covered,drum.w,'Hour weight row '+y+' has '+covered+' of 231 pixels');
  }
  for (const [t,x,y] of [[.89,0,0],[.9,0,0],[1,-.5,2]]) {
    const frame=weight(t,{x,y,gap:4-y});
    for (const p of frame.filter(v=>v.name==='hour-weight-body')) {
      assert.equal(p.x,x*160);
      assert.equal(p.y,y*160,'Hour weight offset at '+t+' s');
    }
  }
}

export function checkMoves(parts) {
  const names=new Map(parts.map(p=>[p.name,p]));
  assert.equal(names.size,parts.length);
  checkWeight(names.get('hour-weight-body'));
  const used=new Set();
  function expect(frame,warning,ready=false) {
    let lit=false;
    for (const v of frame) {
      if (v.name==='trap-glint') continue;
      if (v.name==='circle') continue;
      const part=names.get(v.name);
      assert(part,'Missing '+v.name);
      used.add(v.name);
      lit ||= part.ownLight;
    }
    assert.equal(lit,warning);
    assert.equal(frame.some(v=>v.name==='trap-glint'),ready);
  }
  for (const t of [-1,0,.249,.25,.499,.5,.749,.75,1.499,1.5])
    expect(spring(t),t>=0 && t<.5,t<0 || t>=1.5);
  assert.equal(spring(.5)[0].name,'spring-plate-fires');
  for (const t of [-1,0,.3,.6,.899,.9,1]) expect(weight(t,{gap:4}),t>=0,t<0);
  expect(weight(1.1,{rolling:true}),true);
  expect(weight(2.725,{spent:true,roll:13}),false);
  assert.deepEqual(weight(.6,{gap:4}).filter(v=>v.name.endsWith('lane')).map(v=>v.x),[-240,240]);
  for (const t of [-1,0,.24,.48,.699,.7,.8,.9,2.199,2.2,6.199,6.2])
    expect(steam(t),t>=0 && t<2.2,t<0 || t>=6.2);
  for (const t of [0,.24,.48,.7,2.199]) {
    const frame=steam(t), light=frame.find(v=>v.name.endsWith('-light'));
    const metal=frame.find(v=>v.name+'-light'===light.name);
    assert.equal(metal.y,-160);
    const {data,width,hingeY}=names.get(light.name);
    for (let i=0;i<data.length;i+=4) if (data[i+3]) {
      const y=light.y+Math.floor(i/(4*width))-hingeY;
      assert(y<metal.y,'Steam warning on the safe nozzle at y = '+y);
    }
  }
  for (const t of [.7,.8,.9]) {
    const jet=steam(t).filter(p=>p.name.startsWith('steam-jet'));
    assert.equal(jet.length,12);
    assert.equal(jet[0].y,-160);
    assert.equal(jet.at(-1).y-80,-7*160);
  }
  for (const t of [-1,0,.299,.3,.599,.6,.899,.9,.916,55/60,.92,56/60,.94,1.5]) {
    const frame=mine(t);
    expect(frame,t>=0 && t<56/60,t<0);
    const rings=frame.filter(v=>v.name==='circle');
    assert.deepEqual(rings,t>=0 && t<55/60 ? [{name:'circle',x:0,y:-80,radius:400}] : [],
      'Mine hit radius at '+t+' s');
  }
  assert(mine(.9).some(v=>v.name==='popper-mine-burst-1'));
  assert(mine(55/60).some(v=>v.name==='popper-mine-burst-2'));
  assert.equal(mine(.9).filter(v=>v.name.endsWith('chip')).length,5);
  assert.deepEqual(mine(1.5),[]);
  assert.equal(used.size,parts.length,'Unreachable cuts');
}
