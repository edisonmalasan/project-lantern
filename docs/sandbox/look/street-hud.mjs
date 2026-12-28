// The street studies share one display and the same mask art.
import { badge, figure, hudPart } from './wire.mjs';
import { box, dot, flame, focus, gold, group, ink, label, line, p, paper, rule, thread } from './step-3/screen.mjs';
import { city, glow, halo, repeat, star } from './city.mjs';
import { pick } from './step-3/play.mjs';

const names=['Wick','Reed','Tallow','Glim'];
const arrow = p('M-12 -9H12L0 5Z','#fff',ink,2.5);
const mirror = shape => shape+`<g transform="scale(-1 1)">${shape}</g>`;
const gild = '#b2a379';

export function party(players, { hurt = false, type = 1, selfId = 0 } = {}) {
  const friendsById = names.map((_,i)=>i).filter(i=>i!==selfId);
  const extra = (type-1)*140;
  const self = dot(103,107,50,'#0a1722',gild,2)+dot(103,107,44,'none','#465659',1)
    +badge(selfId,103,105,86)+star(103,157,1,gold)
    +label(172,77,names[selfId],110,31*type,paper,'start',true)
    +label(411+extra,77,hurt?'60 / 100':'100 / 100',129+extra,27*type,paper,'end')
    +repeat(5,i=>group(188+i*(51+extra/4),111,hurt && i>=3 ? hudPart('flame-out-'+names[selfId].toLowerCase()) : glow(0,0,32,.18)+flame(0,0,gold,.93)))
    +repeat(9,i=>dot(185+i*(27+extra/8),151,7,hurt && i ? ink : paper,hurt && i ? '#94aeb6' : ink,hurt && i ? 2 : 1));
  const friends = repeat(players-1,i=>group(84,271+i*68,
    dot(0,0,29,'#0d1a26','#688684',1.5)+badge(friendsById[i],0,0,56)
    +label(44,10*type,names[friendsById[i]],102+extra/2,27*type,paper,'start',true)
    +repeat(5,j=>flame(163+extra/2+j*29,0,gold,.55))));
  return glow(75,112,525,.97,'shade') + glow(195,176,384,.81,'shade')
    +(extra?glow(382,49,300,.88,'shade')+glow(261,310,290,.91,'shade'):'')
    +(players===4?glow(119,374,342,.9,'shade')+glow(263,357,222,.8,'shade'):'')
    + self+friends;
}

const sword = p('M-9 6L9 -17L19 -21L17 -10L-5 10Z',paper)+p('M-6 8L18 -20L17 -10L-5 10Z',gold)
  +line('M-18 18L-7 7M-17 2L-3 16',gold,4);
const vial = p('M-7 -17H7V-8Q21 2 12 16Q0 22 -12 16Q-21 2 -7 -8Z',paper)+box(-10,-20,20,6,gold,1)
  +line('M0 -4V12M-8 4H8',ink,4);
export function belt(type=1) {
  return group(49,1015,repeat(8,i=>group(i*54,0,
    box(0,0,50,53,i===1?'#193544':'#132634',5)
    + (i===1?focus(0,0,50,53)+group(25,26,sword):i===0?group(25,26,pick,1.4):dot(25,27,2,'#51717b'))))
    + group(471,25,vial)+label(503,26+10*type,'2',38,31*type,paper,'start',true));
}

function lamp() {
  return group(773,752,
    glow(0,-105,265,.42)+glow(0,-90,143,.62)
    +p('M-66 -1L-62 -14H-48L-40 -44H40L48 -14H62L66 -1Z','#254154',ink,4)
    +line('M-42 -13H42M-32 -28H32',gild,3)
    +mirror(p('M-30 -40Q-115 -114 -37 -194Q-75 -116 -40 -91Q-72 -148 -24 -208Q-51 -133 -13 -70L-3 -43Z','#315461',ink,4)
      +line('M-34 -48Q-102 -119 -44 -183M-24 -63Q-67 -130 -29 -195',gold,3)
      +dot(-38,-191,5,gold))
    +p('M-45 -83Q-17 -74 0 -81Q24 -73 45 -83L30 -44H-30Z','#152836',ink,4)
    +line('M-44 -80Q0 -70 44 -80M-36 -49H36',gold,4)
    +star(0,-62,1.3,gold)+glow(0,-117,80,.9)+flame(-2,-124,gold,2.3)+flame(0,-112,'#fffce1',1.43)
    +repeat(7,i=>star(Math.sin(i*7)*24,-178-i*14,.24+.25*(i%2),gold)));
}

export function travelWait(great,place) {
  const cue = group(1326,882,
    group(0,0,great,.94)+label(48,11,'To: '+place,475,36,gold)
    + label(48,57,'Lighting the way',339,29,paper)
    + label(533,57,'7 s left',136,31,gold,'end',true)
    + line('M48 79H533','#3b535f',3)+line('M48 79H388',gold,4)+star(388,79,.95,gold)
    + label(48,132,'Stay within 3 Blocks',274,27,paper)
    + group(360,121,dot(0,0,23,'#193544',thread,2)
      +p('M-13 6H-6V13H6V6H13V-6H6V-13H-6V-6H-13Z','#537786')+p('M-9 -6L0 -16L9 -6H5V1H-5V-6Z',thread))
    +label(400,132,'Cancel',126,28,paper,'start',true));
  return scene(4,false)+lamp()+figure(0,948,752,1,{glow:.36,weapon:'blade',flip:true})
    +group(948,585,arrow)+glow(1590,1005,442,.92,'shade')+cue;
}

export function scene(players,night,state) {
  return `<defs>${halo('shade','#06121e')}</defs>`+city(night)+party(players,state)+belt(state?.type);
}

// The postman's peaked cap tilts with his head. His bag and letters trail his stride.
function postman() {
  const coat='#30516a', brass='#d8be7f';
  return group(655,751,
    line('M-20 -35L-37 -19L-49 -26 M0 -38L14 -16L9 -5',ink,13)
    +line('M-20 -35L-37 -19L-49 -26 M0 -38L14 -16L9 -5',brass,6)
    +p('M-52 -36Q-43 -30 -49 -9L-59 -16Z M2 -9Q22 -15 29 -1H0Z',ink)
    +p('M-40 -30Q-42 -108 0 -101L19 -87L12 -55L27 -30Q-5 -19 -40 -30Z',coat,ink,4)
    +p('M-37 -33L-10 -89L-4 -36L22 -32Q-4 -24 -37 -33','#142b40')
    +line('M-24 -94L20 -40',brass,6)
    +p('M-79 -76L-71 -106L-23 -90L-28 -66Z M-62 -66L-44 -112L-8 -91L-19 -57Z',paper,ink,3)
    +p('M-78 -84Q-96 -13 -37 -25Q-13 -29 -21 -83Z','#826447',ink,4)
    +p('M-81 -86Q-45 -75 -16 -86L-17 -65Q-44 -38 -82 -64Z','#b19965',ink,4)
    +box(-52,-64,14,18,brass,2)+box(-48,-60,6,6,ink)
    +line('M-14 -78Q12 -38 34 -70',ink,17)+line('M-14 -78Q12 -38 34 -70',coat,11)
    +dot(34,-70,9,brass,ink,3)
    +dot(12,-109,26,brass,ink,4)+dot(16,-107,20,'#203244')
    +line('M18 -111V-102M30 -111V-103',gold,4)
    +p('M-19 -118L-34 -141Q-24 -161 38 -149L45 -135L29 -124L55 -117Q27 -113 -19 -118Z',coat,ink,4)
    +line('M-17 -125L36 -130',brass,4)+dot(14,-137,6,brass,ink,2),.94);
}

const seal = p('M-11 11V-2Q0 -18 11 -2V11Z',ink)+dot(5,3,2.2,gold);
const envelope = p('M-24 -16H24V16H-24Z',paper,ink,3)
  +line('M-23 -14L0 1L23 -14','#836e50',2)+group(0,2,seal);

export function delivery(words,{type=1,refusal}={}) {
  const title = group(960,50*type,
    (type===1?mirror(p('M-219 0L-306 -1L-230 -3Z',gild)+star(-225,-1,.7,gold)):'')
    +label(0,9,words('night.lost_things'),428,36,paper,'middle')
    +group(-191,34,p('M-22 0Q-15 -17 0 -15Q14 -17 22 0Q14 -5 8 0Q0 -5 -8 0Q-14 -5 -22 0',gold)
      +line('M0 -19V10Q0 22 9 14',gold,3))
    +label(-151,44,words('night.pairs').replace('{number}',12).replace('{need}',30),193,27,paper)
    +star(52,35,.65,gild)+label(79,44,words('night.tickets').replace('{number}',14),160,27,gold),type);
  const direction=group(1869-64*type,666,
    glow(-56,0,156,.95,'shade')+glow(-42,0,112,.96,'shade')
    +label(-49,10,'16 Blocks',157,29,paper,'end',true)
    +p('M-27 29V-8Q-24 -28 0 -35Q24 -28 27 -8V29Z',gold,ink,3)+group(0,1,seal,1.84)
    +p('M39 -19L64 0L39 19L46 0Z',gold,ink,3),type);
  const timer=group(1872-140*type,958,dot(0,0,41,ink,'#344c57',5)
    +line('M0 -41A41 41 0 1 1 -11 -39.5',gold,5)+group(0,0,envelope,.95)
    +label(63,12,'43 s',108,34,gold,'start',true),type);
  const help = refusal ?? group(960,1040,mirror(rule(221,0,115)+star(219,0,.6,gold))
      +label(0,11,words('help.letter_door'),422,31,paper,'middle',true));
  return scene(2,true,{type})+glow(963,-45,548,.92,'shade')+glow(963,4,365,.8,'shade')+title
    + postman()+figure(0,932,752,1,{pose:refusal?'idle':'run',glow:.45})
    +group(932,refusal?581:594,arrow)+group(986,699,`<g transform="rotate(9)">${envelope}</g>`)
    +direction+timer+help;
}
