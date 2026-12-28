// Local source pixels, y down. Rotate the complete assembly about its mount.
// t is seconds since trigger, negative when armed. Movement and hits belong to Rules.
import assert from 'node:assert/strict';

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

// The suspended centre is the origin. Pass the live centre and distance to
// the landing surface in Blocks. roll is signed horizontal travel since landing.
export function weight(t,{x=0,y=0,gap=0,roll=0,rolling=false,spent=false,links=1}={}) {
  const ready=t<0, held=t<.9, rattling=held && !ready;
  const shift=rattling ? Math.sin(60*t)*7 : 0;
  // Ease out the last bit of slack as the simulated fall catches up.
  const slack=rattling ? Math.min(24,t*32) : held || rolling || spent ? 0 :
    Math.min(gap*160,24*Math.max(0,1-(t-.9)*20));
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

export function checkMoves(parts) {
  const names=new Map(parts.map(p=>[p.name,p]));
  assert.equal(names.size,parts.length);
  const used=new Set();
  function expect(frame,warning,ready=false) {
    let lit=false;
    for (const v of frame) {
      if (v.name==='trap-glint') continue;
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
  assert.equal(used.size,parts.length,'Unreachable cuts');
}
