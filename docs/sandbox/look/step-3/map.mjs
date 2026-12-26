// node docs/sandbox/look/step-3/map.mjs
// One illustrative Small World, first fitted, then at twice the scale after a hit, plus live waiting at a Great Lamp.
import { LIGHT, box, dim, dot, draw, face, flame, focus, gold, group, hint, ink, label, line, p, paper, rule, thread } from './screen.mjs';
import { play, quick } from './play.mjs';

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
const terrain = `<defs>
  <pattern id="fog" width="22" height="22" patternUnits="userSpaceOnUse">
    <rect width="22" height="22" fill="#0f1d2a"/><path d="M-1 1L1 -1M0 22L22 0M21 23L23 21" stroke="#203442" stroke-width="2"/>
  </pattern>
  <clipPath id="known">
    <path d="M65 166L109 130 220 147 260 100 386 92 426 137 499 124 566 90 665 123 753 70 915 103 955 145 1060 115 1144 129 1182 181 1308 140 1409 166 1494 123 1657 176 1692 225 1578 248 1416 222 1358 260 1245 232 1194 289 1102 256 988 279 925 252 846 302 762 247 679 272 540 222 477 250 342 205 291 248 150 218Z"/>
    <path d="M345 177L385 290 467 303 554 343 608 312 712 348 821 290 861 223 900 236 877 354 729 398 661 442 552 409 459 435 315 368 274 301Z"/>
    <path d="M1123 210L1024 352 890 398 823 480 984 494 1089 413 1259 431 1283 341 1393 347 1406 281 1273 292 1182 356 1178 204Z"/>
    <path d="M1505 322L1578 296 1704 334 1726 426 1608 456 1482 408Z"/>
  </clipPath></defs>
  ${box(0,0,1800,540,'url(#fog)')}
  <g clip-path="url(#known)">
    ${box(0,0,1800,540,'#91bbb5')}
    ${p('M0 170L179 152 226 184 383 101 450 175 591 122 690 162 811 113 880 125 941 181 1081 130 1165 198 1274 157 1406 182 1493 150 1800 231V540H0Z','#638e90')}
    ${p('M0 210L190 184H245V165L329 153H391L445 193H578L636 155H695V190H759L794 167H881V179H936V202H1026L1099 154H1145L1200 211H1275L1335 185H1456L1490 167L1563 205H1800V540H0Z','#305660')}
    ${p('M0 270L342 201 521 266 784 222 883 255 959 301 1203 243 1490 276 1837 184V540H0Z','#213d4b')}
    ${line('M350 167L331 311 423 339 485 366 585 353 649 392 816 325 860 225 M859 253L1084 204 1110 343 963 434 918 452 M1072 376L1180 392 1300 319H1379 M1518 372L1616 378 1684 362','#759d9d',28)}
    ${line('M375 315L475 312M620 390L569 420 M714 339L814 321 M1119 355L1159 284M990 425L962 476','#759d9d',10)}
    ${p('M682 188V149H701V127H714V157H728V120L739 96L751 120V169H768V199Z M1160 203V163H1185V190H1211V177H1229V222Z','#305660')}
  </g>`;

function map(close) {
  // Keep marks at reading size. Only the terrain is magnified.
  const k = close ? 2 : 1, dx = close ? -1190 : 0, dy = close ? -110 : 0;
  const mark = (x,y,icon,chosen=false,me=false) => {
    x=x*k+dx; y=y*k+dy;
    if (x<35 || x>1765 || y<45 || y>497) return '';
    return group(x,y, dot(0,0,31,ink,chosen?thread:dim) + icon
      + (me ? p('M-11 -48H11L0 -36Z','#fff',ink) : '')
      + (chosen ? focus(-40,-40,80,80) : ''));
  };
  const names = ['Wick','Reed','Tallow','Glim'];
  const people = names.map((name,i)=>group(1100+i*194,80,face(i,0,-12)+label(37,0,name,144,27)
    +(i===0 ? p('M-9 -51H9L0 -40Z','#fff') : ''))).join('');
  const legend = Object.entries(icons).map(([name,icon],i)=>group(106+i*253,171,
    icon+label(35,0,name,173,27))).join('') + box(1635,145,37,32,'url(#fog)') + label(1686,171,'Unseen',158,27,dim);
  const marks = mark(190,171,icons.Bosses) + mark(352,306,face(2,0,0)) + mark(470,364,icons.Chests)
    + mark(564,167,icons.Lamps) + mark(646,388,icons.Shrines) + mark(818,315,face(3,0,0))
    + mark(776,174,great) + (close
      ? line('M390 231L415 225',paper,3) + mark(817,164,face(0,0,0),false,true)
      : mark(862,164,face(0,0,0),false,true))
    + mark(967,434,icons.Chests) + mark(1128,350,face(1,0,0)) + mark(1265,190,great,close)
    + mark(1379,318,icons.Shrines) + mark(1547,170,icons.Lamps) + mark(1616,378,icons.Chests)
    + mark(180,395,pin(LIGHT.tallow)) + mark(520,285,pin(LIGHT.wick))
    + mark(1453,388,pin(LIGHT.reed)) + mark(1288,452,pin(LIGHT.wick),!close);
  const details = close
    ? group(88,872,great+label(58,0,'Great Lamp',240,34,paper,'start',true)
      + label(310,0,'The Long Meadow',380,30,dim) + label(1750,0,'Travel in 3 s.',650,30,gold,'end')
      + line('M1550 -15v-8a8 8 0 0 1 16 0v8',gold,3) + box(1546,-17,24,18,gold,2))
    : group(88,836,face(0,0,-9)+label(54,0,'Pinned by you',380,34,paper,'start',true)
      + label(460,0,'514 Blocks',240,30,dim)
      + label(1750,0,'Your pins 8 of 8 · World 32 of 32',760,30,gold,'end'))
      + label(88,892,'Places full: new spot refused. Re-pin here updates in place.',1750,27,dim);
  const controls = close
    ? hint(80,989,'Drag','Move',282,false)+hint(366,989,'Wheel','Zoom',289,false)+hint(659,989,'1–6','Marks',271,false)
      +hint(935,989,'PgUp / PgDn','Friend',418,false)+hint(1358,989,'Enter','Travel',292,false)+hint(1654,989,'Esc','Close',210,false)
    : hint(80,989,'LS','Move',245)+hint(330,989,'LT / RT','Zoom',301)+hint(635,989,'D-pad','Marks',296)
      +hint(936,989,'LB / RB','Friend',342)+hint(1283,989,'A','Take out pin',332)+hint(1620,989,'B','Close',225);
  return flame(90,73,gold,1.35)+label(139,90,'World map',635,53)+people+rule(62,117,1796)+legend
    + `<svg x="60" y="230" width="1800" height="540" overflow="hidden">${group(dx,dy,terrain,k)}${marks}</svg>`
    + rule(60,216,1800)+rule(60,784,1800)+details+rule(60,920,1800)+controls;
}

function travelWait() {
  const originGreat = group(450,773,
    dot(0,-57,206,'url(#pool)')
    + line('M-22 -24Q-42 -58 -24 -84 M22 -24Q42 -58 24 -84 M-26 0H26',gold,4)
    + p('M-26 0L-22 -31Q-20 -46 0 -46T22 -31L26 0Z','#246170',ink,3)
    + box(-10,-56,20,22,ink)+flame(0,-71)+line('M-14 -20H14',gold,4));
  const cue = group(1372,838,
    box(0,0,500,168,ink,5)
    + group(32,32,great,.72) + label(64,42,'To The Long Meadow',416,27,gold,'start',true)
    + label(20,86,'Waiting for ground · 7 s',460,27,paper)
    + line('M20 104H480',dim,3) + line('M20 104H356',thread,4)
    + hint(20,148,'DP up','Cancel · stay in 3 Blocks',460));
  return play(4,false) + originGreat + quick(2,0) + cue;
}

draw([['map',1920,map(false)],['lamp',1280,map(true)],['travel',1280,travelWait()]]);
