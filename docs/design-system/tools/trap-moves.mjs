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
  assert.equal(used.size,parts.length,'Unreachable cuts');
}
