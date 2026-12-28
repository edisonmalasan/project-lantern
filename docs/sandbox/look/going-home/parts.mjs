// Returning to the last lamp. All dimensions here are on the 1920 x 1080 drawing.
import { figure } from '../wire.mjs';
import { glow, repeat, star } from '../city.mjs';
import { box, dot, flame, gold, group, ink, label, line, p, paper, thread } from '../step-3/screen.mjs';

export const mirror = part => part+'<g transform="scale(-1 1)">'+part+'</g>';
const brass = '#c4af7a', bright = '#fffadf';
const turn = (angle,part) => '<g transform="rotate('+angle+')">'+part+'</g>';

// The three ticks stay fixed. Only the leading point and the length of the stroke change.
export function ring(seconds) {
  const f = Math.min(1,Math.max(0,seconds/3)), radius = 99, a = 2*Math.PI*f;
  const x = radius*Math.sin(a), y = -radius*Math.cos(a);
  const arc = 'M0 -99A99 99 0 '+(f>.5?1:0)+' 1 '+x+' '+y;
  const track = dot(0,0,radius,'none',ink,11)+dot(0,0,radius,'none','#758990',2);
  const fill = f===0?'':f===1?dot(0,0,radius,'none',bright,7):line(arc,gold,7)+line(arc,bright,3);
  const ticks = repeat(3,i=>turn(i*120,p('M0 -115L7 -106L0 -97L-7 -106Z',i/3<=f?gold:paper,ink,3)));
  const tip = glow(x,y,40,.84)+dot(x,y,7,ink)+star(x,y,1.7,bright);
  return group(960,679,track+fill+ticks+tip);
}

export const traveller = (i,x,flip=false) => figure(i,x,752,1,{glow:.38,flip});
export const pointer = (y=581) => group(960,y,p('M-12 -9H12L0 5Z','#fff',ink,2.5));

// Compact positive silhouettes with the same outer rim on both grounds.
const lamp = flame(0,-3,bright,.77)
  +mirror(line('M-15 -12Q-23 -2 -13 8',gold,3.5))
  +p('M-13 8H13L9 15H-9Z',paper)+line('M-10 19H10',paper,3);
const bed = p('M-20 -14H-15V3H15V-6H20V15H15V9H-15V15H-20Z',paper)
  +box(-12,-8,9,8,bright,3)+p('M0 0V-8Q13 -9 13 0Z',gold);
export function sign(x,top,kind) {
  return group(x,top-58,dot(0,0,30,ink,ink,5)+dot(0,0,28,'none',bright,3)
    +(kind==='bed'?bed:lamp)+p('M-8 28H8L0 38Z',bright,ink,2));
}

// One ornament carries the binding, or the reason for stopping. No red cross.
const branch = p('M37 -1Q64 1 82 -9Q75 -1 65 1Q116 -1 177 0Q84 5 67 4Q79 6 83 12Q61 2 37 2Z',brass)
  +star(97,1,.66,gold)+p('M45 -5Q53 -14 68 -14Q57 -12 45 -5',gold);
const dpad = p('M-17 7H-7V17H7V7H17V-7H7V-17H-7V-7H-17Z','#608493')
  +p('M-10 -7L0 -18L10 -7H5V0H-5V-7Z',thread);
const seal = {
  fight: line('M-15 15L12 -12M-15 3L-3 15M15 15L-12 -12M15 3L3 15',paper,4)
    +p('M-16 -16L-14 -5L-5 -14Z M16 -16L14 -5L5 -14Z',gold),
  hit: dot(0,0,16,'none',paper,3)+line('M0 -10V0L8 5',gold,4),
  ghost: p('M-16 14Q-13 6 -14 -1C-16 -22 16 -22 14 -1Q13 6 16 14L7 10L0 16L-7 10Z',paper)
    +line('M-5 -4L-4 2M5 -4L4 2',ink,4),
  letter: box(-19,-13,38,26,paper,2)+line('M-19 -11L0 2L19 -11',ink,3)+dot(0,3,5,gold,ink,2),
  heal: p('M-5 -16H5V-5H16V5H5V16H-5V5H-16V-5H-5Z',paper),
  changed: p('M-20 -1L0 -17L20 -1H14V15H-14V-1Z',paper)
    +line('M4 -14L-4 0H4L-4 16',ink,4),
  rest: bed, lamp, bed
};

function clasp(key,type,icon) {
  const s = type===1?1:type===1.25?1.1:1.24;
  const square = key==='F'||key==='E';
  const cap = square
    ? p('M-16 -23H16Q23 -23 23 -16V17Q23 24 16 24H-16Q-23 24 -23 17V-16Q-23 -23 -16 -23Z','#132936',thread,2.5)
      +line('M-17 17H17','#629fac',2)
    : dot(0,0,25,'#132936',thread,2.5);
  const glyph = key==='up'?dpad:label(0,(square?9:11)*type,key,46,30*type,thread,'middle',true);
  if (!key) return mirror(branch)+seal[icon];
  const keycap = group(0,0,cap,s)+glyph;
  if (!icon) return group(0,0,mirror(branch),s)+keycap;
  return mirror(group(32,0,branch,s))
    +group(-34,0,keycap)+group(35,0,seal[icon],1.12);
}

// These are explicit wrap points for the samples, never extra messages.
const instruction = 'Hold 3 seconds to return to your last lamp.';
const short = 'Too little Light to heal.';
export function rows(id,type) {
  const lampHold = type===1?[instruction]:['Hold 3 seconds to return','to your last lamp.'];
  const copy = {
    full:lampHold, low:[short,...lampHold], rest:['Rest here to set your bed.'],
    mine:['This is your bed now.'], keyFull:['Hold 3 seconds to go home.'],
    keyLow:[short,'Hold 3 seconds to go home.'],
    bed:['Going to your bed...'], fallback:['You cannot use your bed.','Going to your last lamp...'],
    fight:['Get clear of the fight first.'], hit:['Something hit you. Wait 4 s.'],
    ghost:["Help your friend's Ghost first."], letter:['Deliver the letter first.'],
    heal:['Release and press again to heal.'],
    changed:type===1.5?['Your way home changed.','Try again.']:['Your way home changed. Try again.']
  };
  return copy[id];
}

export function prompt(id,type,key='',icon='') {
  const message = rows(id,type), step = 38*type, last = 1042+10*type;
  const top = last-(message.length-1)*step;
  const cy = top-28*type-43;
  const words = message.map((s,i)=>label(960,top+i*step,s,676,30*type,
    i===0 && (id==='low'||id==='keyLow'||id==='fallback')?gold:paper,'middle',true)).join('');
  return group(960,cy,clasp(key,type,icon||(!key?id:'')))+words;
}
