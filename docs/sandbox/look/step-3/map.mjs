// node docs/sandbox/look/step-3/map.mjs
// Overview, two close-ups and live play at the Great Lamp.
import { LIGHT, box, dim, dot, draw, face, flame, focus, gold, group, hint, ink, label, line, p, paper, rule, thread } from './screen.mjs';
import { atlas, origin, destination } from './atlas.mjs';
import { glow, star } from '../city.mjs';
import { travelWait } from '../street-hud.mjs';

const lantern = p('M-14 6 L-10 16 H10 L14 6Z M-10 18H10V21H-10Z',paper)
  + line('M-11 3 Q-17 -6 -11 -13 M11 3 Q17 -6 11 -13',paper,3) + flame(0,-5,gold,.6);
const pin = (c=gold) => line('M-11 -20V21',paper,3) + p('M-10 -18 Q0 -23 19 -13 L12 -6 L18 3 Q3 -4 -10 3Z',c);
const icons = {
  Friends: face(1,0,0,.9),
  Lamps: lantern,
  Bosses: p('M-20 18V-4Q-20 -20 0 -21Q20 -20 20 -4V18H11V-3Q10 -16 0 -16Q-10 -16 -11 -3V18Z')
    + p('M0 -11Q-9 4 0 14Q9 4 0 -11',gold),
  Shrines: p('M0 -23 L16 -3 L0 17 L-16 -3Z M-16 19H16V22H-16Z')
    + p('M0 -14L7 -3L0 8L-7 -3Z',ink),
  Chests: p('M-18 -3V-10 Q0 -21 18 -10V-3Z M-18 1H18V15H-18Z') + box(-4,-5,8,13,ink) + dot(0,0,2,gold),
  Pins: pin(gold)
};
const great = lantern + line('M-21 8Q-32 -9 -18 -22 M21 8Q32 -9 18 -22 M-16 24H16',gold,3);
const terrain = atlas();
// The two centres are two Blocks apart. Only their map signs fan out.
const wick = { x:origin.x+2, y:origin.y };
const reedPin = { x:1453, y:192 }, ownPin = { x:1288, y:147 };
const distance = spot => Math.round(Math.hypot(spot.x-wick.x,spot.y-wick.y))+' Blocks';
// Feedback for a new Spot only. A full World can belong entirely to other players.
function pinLimit(have,world) {
  if (have===8) return 'You have 8 pins already. Take one out first.';
  if (world===32) return 'This World has all its 32 pins. One must go first.';
  return '';
}
const arrow = p('M-11 -10H11L0 3Z','#fff',ink);
const compass = dot(0,0,30,'none','#92876a',1.5)+dot(0,0,24,'none','#536562',1)
  +p('M0 -44L7 -8L42 0L7 8L0 44L-7 8L-42 0L-7 -8Z',gold)
  +dot(0,0,20,ink)+flame(0,1,gold,.75);

function map(mode) {
  const close=mode==='lamp', mine=mode==='full';
  const k=mode==='reed'?1:2, dx=close?-906:mine?-1430:0, dy=close?-112:mine?-430:0;
  // Separate character portraits, pennants and landmarks by silhouette.
  // The light under a selected sign never changes the terrain mask.
  function mark(x,y,icon,kind='',chosen=false,fanX=0,fanY=0) {
    x=x*k+dx; y=y*k+dy;
    if(x<34 || x>1766 || y<38 || y>502) return '';
    const leader = fanX || fanY ? group(x,y,
      line(`M0 0L${fanX} ${fanY}`,ink,4)+line(`M0 0L${fanX} ${fanY}`,paper,1.5)+dot(0,0,2,paper)) : '';
    const player=kind==='you'||kind==='friend';
    const ground = player
      ? dot(0,0,34,ink,kind==='you'?gold:'#ccdfd8',2.5)
      : kind==='pin' ? p('M-18 -26L0 -29L25 -19V9H-5L-11 30L-18 17Z',ink,ink,5)
      : p('M-26 13V-10Q-26 -23 0 -32Q26 -23 26 -10V13Q26 25 0 32Q-26 25 -26 13Z',ink,kind==='great'?gold:'#58787e',2);
    return leader+group(x+fanX,y+fanY,(chosen?glow(0,0,88,.64,'marked'):kind==='great'?glow(0,0,62,.8,'lanternLight'):'')
      +ground+icon+(kind==='you'?group(0,-44,arrow):'')
      +(chosen?focus(-42,-42,84,84):''));
  }
  const at = (spot,...args) => mark(spot.x+.5,599.5-spot.y,...args);
  const names = ['Wick','Reed','Tallow','Glim'];
  const people = names.map((name,i)=>group(1104+i*194,74,face(i,0,0,1.28)
    +label(41,10,name,132,29,i===0?gold:paper,'start',true)
    +(i===0?group(0,-32,arrow,.73):''))).join('');
  const legend = Object.entries(icons).map(([name,icon],i)=>group(106+i*250,744,
    group(0,0,icon,.86)+label(35,9,name,169,27))).join('')
    + box(1614,727,42,34,'#091520')+box(1614,727,42,34,'url(#fog)')
    + label(1672,753,'Not seen yet',174,27,dim);
  const marks = mark(181,173,icons.Bosses)+mark(352,306,face(2,0,0,1.35),'friend')
    +mark(470,364,icons.Chests)+mark(564,144,icons.Lamps)+mark(646,388,icons.Shrines)
    +mark(788,331,face(3,0,0,1.38),'friend')
    +at(origin,great,'great',false,-46)+at(wick,face(0,0,0,1.32),'you',false,46)
    +mark(967,434,icons.Chests)+mark(1128,350,face(1,0,0,1.42),'friend')
    +at(destination,great,'great',close,0,-46)+mark(1379,318,icons.Shrines)
    +mark(1564,172,icons.Lamps)+mark(1616,378,icons.Chests)
    +mark(180,395,pin(LIGHT.tallow),'pin')+mark(520,285,pin(LIGHT.wick),'pin')
    +at(reedPin,pin(LIGHT.reed),'pin',mode==='reed')+at(ownPin,pin(LIGHT.wick),'pin',mine);
  const details = close
    ? group(103,861,great+label(63,10,'Great Lamp',282,36,paper)
      +label(322,10,destination.name,415,30,dim)+label(1735,9,'Something hit you. Wait 3 s.',430,30,gold,'end')
      +line('M1324 -9v-8a8 8 0 0 1 16 0v8',gold,3)+box(1320,-10,24,18,gold,2))
    : group(104,mine?839:861,face(mine?0:1,0,0,1.43)
      +label(63,10,mine?'Pinned by you':'Pinned by Reed',329,38,paper)
      +star(383,0,.62,gold)+label(416,10,distance(mine?ownPin:reedPin),253,30,dim)
      +(mine?label(1734,10,'Your pins 8 of 8  ·  World 32 of 32',790,29,gold,'end')
        +label(63,57,pinLimit(8,32),1490,27,dim)
        :label(1734,10,'Only Reed can take this pin out.',855,29,dim,'end')));
  // Keep the binding visible while a hit prevents travel. Pressing it queues nothing.
  const locked = group(1358,989,box(0,-31,110,42,'#1c303d',5)
    +label(55,0,'Enter',98,27,dim,'middle',true)+label(123,0,'Travel',130,27,dim));
  const controls = close
    ? hint(80,989,'Drag','Move',282,false)+hint(366,989,'Wheel','Zoom',289,false)+hint(659,989,'1–6','Marks',271,false)
      +hint(935,989,'PgUp / PgDn','Next friend',418,false)+locked+hint(1654,989,'Esc','Close',210,false)
    : hint(80,989,'LS','Move',245)+hint(330,989,'LT / RT','Zoom',301)+hint(635,989,'D-pad','Marks',296)
      +hint(936,989,'LB / RB','Next friend',342)+hint(1283,989,'A',mine?'Take out pin':'Pin here',332)+hint(1620,989,'B','Close',225);
  return group(109,75,compass)+label(174,94,'World map',510,56)+people
    +rule(60,139,1800)+star(960,139,.82,gold)
    +`<svg x="60" y="152" width="1800" height="540" overflow="hidden">`
    +box(0,0,1800,540,'#0b1924')+box(0,0,1800,540,'url(#fog)')
    +group(dx,dy,terrain,k)+marks+'</svg>'
    +legend+rule(60,792,1800)+details+rule(60,927,1800)+controls;
}

draw([['map',1920,map('reed')],['pins',1280,map('full')],['lamp',1280,map('lamp')],['travel',1280,travelWait(great,destination.name)]]);
