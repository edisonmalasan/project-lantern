// A sample seen-picture, drawn once at both scales. The ink outside the
// clip always stays hatched, even where a friend's pennant is visible.
import { box, dot, group, line, p } from './screen.mjs';
import { fade, halo, repeat, wash } from '../city.mjs';
import { seeded, r } from '../../../design-system/tools/drawn.mjs';

const rim = 'M32 213L74 208L97 197L144 198L167 208H250L264 196H302L318 201H357L369 187H426L437 197H483L510 209H589L629 197H685L711 213H826L848 202H937L952 216H1060L1073 205H1151L1189 226H1316L1342 210H1383L1397 195H1457L1484 210H1588L1612 191H1673L1698 206H1756';
const tunnels = [
  'M355 194C321 228 387 261 352 305S403 347 469 364S529 349 581 374S638 419 707 373L764 333Q783 316 818 315T877 264L889 195',
  'M882 258C957 299 1018 229 1080 257S1080 315 1128 350Q1149 380 1207 352L1306 310Q1339 295 1380 318',
  'M1128 350C1098 403 1030 397 967 434L913 459',
  'M1504 372Q1544 345 1616 378L1682 354'
];

function pine(x,y,s) {
  return group(x,y,p('M-1 1V-12L-15 -9L-7 -21L-12 -19L-5 -32L-10 -30L0 -56L9 -31L5 -33L13 -19L7 -22L16 -11L2 -13V1Z','#244b53')
    +p('M0 -55L-9 -31L-4 -34L-11 -20L-6 -22L-14 -10L-3 -15L0 -22Z','#3d7068'),s);
}
function village(x,y,s) {
  return group(x,y,repeat(12,i=>{
    const h=r(18,46),w=r(17,28);
    return group(i*15,-h,box(0,0,w,h+4,'#335862')+box(4,-13,4,14,'#244856')
      +p(`M-4 0L${w*.5} -19L${w+3} 0Z`,'#193f4b')+box(4,6,4,6,'#e6d699')+box(12,6,4,6,'#81aaa1'));
  })+group(76,0,box(-17,-95,34,97,'#203c4a')+p('M-22 -94L-8 -117L0 -154L8 -117L22 -94Z','#163343')
    +dot(0,-74,11,'#f0de9c')+line('M-7 -78L0 -74L3 -82','#203c4a',2)
    +repeat(3,i=>box(i*9-11,-50,4,24,'#568078'))),s);
}
function mill(x,y) {
  return group(x,y,p('M-22 0L-14 -57H14L22 0Z','#a0b9a0','#345760',2)
    +p('M-20 -56L0 -76L20 -56Z M-5 0V-14Q0 -20 5 -14V0Z','#264a50')
    +repeat(4,i=>`<g transform="translate(0 -51) rotate(${i*90+36})">${p('M-2 0V-54H10V-23L1 -16V0Z','#294d52')+line('M6 -49V-27','#638978',2)}</g>`)
    +dot(0,-51,5,'#ffdc86','#294d52',2));
}

export function atlas() {
  seeded(681);
  const land = rim+'V580H30Z';
  const known = 'M42 169L87 121L159 99L246 113L310 76L396 100L486 60L580 119L639 89L680 104L732 38L812 66L901 111L976 73L1078 107L1168 64L1224 94L1325 61L1402 89L1501 91L1570 54L1663 82L1764 170L1741 243L1687 263L1578 256L1530 283L1426 250L1310 274L1210 303L1122 265L1004 282L922 306L847 260L798 283L688 260L617 284L540 244L412 275L300 251L251 278L120 251L60 233Z';
  const paths=(w,c)=>tunnels.map(d=>line(d,c,w)).join('');
  let lace='';
  // Expose irregular pockets on both sides of the explored cuts.
  for(const [x,y] of [[347,307],[409,342],[482,374],[655,389],[788,332],[835,316],[997,263],[1102,305],[1131,360],[979,430],[1298,311],[1376,319],[1611,376]]) {
    lace+=group(x,y,repeat(7,()=>dot(r(-36,36),r(-28,28),r(21,54),'white')));
  }
  const defs=`<defs>
    <pattern id="fog" width="17" height="17" patternUnits="userSpaceOnUse">
      ${line('M-1 1L1 -1M0 17L17 0M16 18L18 16','#223947',1.15)}
    </pattern>
    ${wash('caves','#8fc4b3','#579a9b','#386677')}${wash('dawn','#476e82','#bee0cc','#ffe3a5')}${wash('rock','#427272','#234452','#122937')}
    ${halo('lanternLight','#ffea9e')}${halo('marked','#64defa')}
    <mask id="known" maskUnits="userSpaceOnUse" x="0" y="0" width="1800" height="540">
      ${p(known,'white')+paths(98,'white')+lace}
    </mask>
    <clipPath id="stone">${p(land)}</clipPath>
  </defs>`;
  const hills=repeat(3,j=>{
    let d='M0 250';
    for(let x=0;x<=1816;x+=16) d+='L'+x+' '+(122+j*34+Math.sin(x*.029+j)*14+r(-10,10));
    return p(d+'V270H0Z',['#84aaa4','#688f90','#487876'][j]);
  });
  const trees = [[95,197,14],[384,187,18],[605,205,10],[993,216,12],[1168,210,8],[1424,196,8],[1647,194,17]]
    .map(([x,y,n])=>repeat(n,()=>pine(x+r(-66,66),y+6,r(.36,1.47)))).join('');
  // Widen the passage around finds and leave narrow shafts between chambers.
  const cavern = [
    'M334 190L342 231L337 254L351 274L344 286L320 292L316 316L327 343L363 340L384 354L427 360L444 380L473 388L502 382L513 369L563 368L599 387L619 415L651 420L679 401L699 389L727 371L771 344L815 340L841 330L851 309L875 304L889 274L923 274L949 283L985 270L1018 261L1052 265L1071 276L1080 309L1098 328L1091 349L1099 366L1063 384L1018 395L986 410L961 404L933 425L915 449L891 460L907 474L937 459L976 458L1001 434L1027 413L1068 409L1123 377L1158 372L1189 371L1230 355L1294 328L1325 318L1344 332L1370 345L1409 337L1408 310L1392 292L1359 299L1336 290L1309 297L1253 328L1199 340L1165 350L1151 320L1124 319L1108 310L1097 263L1067 242L1014 240L971 256L938 262L897 248L897 202H875L865 260L848 292L825 284L779 305L756 332L703 360L674 365L646 352L615 364L573 349L528 344L510 353L486 333L451 336L430 348L389 332L375 311L363 302L389 292L423 294L469 286L443 278L380 281L359 263L363 232L373 191Z',
    'M1481 368L1522 353L1548 348L1577 361L1604 351L1644 362L1684 347L1692 358L1650 379L1636 406L1600 400L1582 383L1541 369L1501 386Z',
    'M997 252L977 290L951 303L975 299L992 286L1008 258Z M685 380L743 401L769 418L754 399L705 368Z M1210 350L1247 387L1299 382L1250 377L1226 341Z'
  ].join(' ');
  // Fill across the outlines at junctions so no ink suggests a blocked exit.
  const cuts=p(cavern,'none','#132d39',4)+p(cavern,'url(#caves)')
    +repeat(12,i=>group([348,451,489,620,646,791,810,960,1024,1137,1360,1604][i],
      [291,336,337,363,355,302,294,260,241,321,298,354][i],
      p('M-10 -6L-4 9L-2 4L1 19L5 1L9 6L13 -6Z','#284959')))
    +line('M333 334H361L386 348L428 355M447 376L473 382L499 377M624 410L651 414L676 397M774 338L815 334L833 329M921 456L973 451L991 432M1117 371L1185 366M1347 329L1372 338L1398 333M1602 394L1630 400','#a9cdb9',2);
  return defs+`<g mask="url(#known)">`
    +box(0,0,1800,231,'url(#dawn)')+hills+trees+village(676,212,.98)+mill(1364,212)
    +village(246,201,.47)+village(1477,210,.38)
    +p(land,'url(#rock)')+line(rim,'#2a4e46',12)+line(rim,'#bcd692',5)
    +`<g clip-path="url(#stone)">`
    +fade(.36,repeat(330,()=>group(r(30,1770),r(215,522),p('M-22 8L-12 -7L9 -11L22 6L-10 12Z','#132b3d'),r(.18,1.4))))
    +cuts
    +'</g></g>';
}
