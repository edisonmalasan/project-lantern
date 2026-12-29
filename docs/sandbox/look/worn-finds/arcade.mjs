// A closed walk in the Sunk City. Both lights fall on the same painted clouds.
import { city, fade, glow, halo, repeat, star, wash } from '../city.mjs';
import { box, dot, flame, gold, group, ink, line, p, thread } from '../step-3/screen.mjs';
import { mirror } from '../going-home/parts.mjs';

const stone='#263c49', deep='#0a1523', steel='#698585', brass='#bfa86e', sill='#3a5461';

// Stagger the joints on the bare stone. The opaque paint covers them completely.
function masonry() {
  return box(-218,179,436,410,'#182c39')+repeat(7,row=>repeat(5,col=>{
    const x=-278+col*118-(row%2)*59;
    const face=[sill,'#304956','#354e5c'][(col+row*2)%3];
    return group(x,176+row*59,
      p('M1 7L8 2H111L116 6V49L109 56H5L1 51Z',face)
      +p('M1 7L8 2H111L79 5H11L1 17Z','#4c6770')
      +p('M5 56L16 52L92 50L116 39V49L109 56Z',stone));
  }));
}

// The three panels have lost different patches of paint. Cluster flakes along a break.
const wear=[
  {
    edge:'V416L130 425L117 426L121 431L107 445L86 442L94 448L71 464L76 470L57 477L49 493H-54L-68 486L-84 491L-86 477L-122 471L-138 453',
    chips:'M81 416l12 -22 8 2 13 -9 -5 20 -16 5 -3 6Z M72 432l-8 -7 8 -8 5 4Z M117 373l5 -4 -1 9Z M-71 302l8 -13 8 4 -4 9Z',
    flecks:'M103 467l6 -13 10 -1 -4 8Z M86 479l-4 -5 8 -5Z M121 440l9 -4 -3 7Z'
  },{
    edge:'V464L131 460L117 481L86 485L72 493H17L-7 481L-21 485L-30 469L-51 473L-57 456L-76 451L-68 444L-84 432L-105 441L-106 431L-124 426L-127 415L-138 417',
    chips:'M-128 387l10 -16 12 -3 3 -12 16 4 -8 14 8 5 -10 3 -11 16 -7 -8Z M-101 407l5 -10 9 -3 1 9Z M-80 391l6 -4 -3 8Z M71 320l8 -14 12 6 -3 6 -12 -2Z M92 324l4 -1 5 8Z',
    flecks:'M-112 451l8 -8 10 2 -5 6Z M-80 459l9 1 4 11 -8 -2Z M-52 484l9 -6 -2 7Z'
  },{
    edge:'V442L126 450L129 461L107 459L92 485L50 490L24 481L26 465L15 462L20 449L5 452L-4 437L-11 445L-34 449L-27 458L-38 472L-55 473L-67 488L-96 486L-104 469L-133 471L-138 455',
    chips:'M-26 414l14 -10 7 4 8 -5 -3 12 -11 3 -5 12 -8 -2Z M7 425l4 -8 6 9Z M-35 431l8 -3 -5 10Z M-96 340l11 -17 7 9 -7 7Z',
    flecks:'M-9 476l-9 -18 8 4 12 -3 4 9 -10 -1Z M13 478l4 -7 3 10Z M-44 480l11 -7 -4 9Z'
  }
];
function mural(i) {
  const {edge,chips,flecks}=wear[i];
  const sky='M-138 387A138 138 0 0 1 138 387'+edge+'Z'+chips;
  const cloud=p('M-108 0Q-91 -7 -69 -8Q-62 -32 -35 -24C-22 -69 38 -70 37 -24Q65 -34 72 -10L115 -5Q66 2 4 1Z','#a4b7ad')
    +p('M-102 0Q-37 -8 -4 -10C30 -13 19 -44 5 -31Q9 -44 24 -33Q36 -20 17 -12L79 -5L34 0Z M-56 11L55 7L8 14Z','#77999b');
  return `<clipPath id="paint${i}"><path clip-rule="evenodd" d="${sky}"/></clipPath>`
    +`<g clip-path="url(#paint${i})">`
    +box(-140,246,280,250,'#547f8a')
    +line('M-126 480V387A126 126 0 0 1 126 387V480Z','#96a897',3)
    +group([53,-56,38][i],351,cloud,.63)
    +group([-59,35,-43][i],424,cloud,1.04)
    +line('M138 387'+edge+chips,'#b6b59e',4)+'</g>'+p(flecks,'#75969a');
}

function bay(cx,i,night) {
  const arch='M-218 655V397A218 218 0 0 1 218 397V655';
  const wall='<g clip-path="url(#recess)">'+masonry()+mural(i)
    +fade(night?.48:.13,box(-218,179,436,410,deep))+'</g>';
  const voussoir=i=>`<g transform="rotate(${i*12-84})">`
    +p('M-22 -221L-26 -264Q0 -269 26 -264L22 -221Q0 -224 -22 -221Z',i%3===1?'#324857':stone,ink,3)
    +p('M-22 -221L-24 -244L-18 -234L21 -227L22 -221Z','#48636b')+'</g>';
  return group(cx,0,wall+line(arch,ink,94)+line(arch,stone,79)+line(arch,deep,57)
    +line(arch,'#4e686f',4)+group(0,397,repeat(15,voussoir))
    +mirror(line('M235 395V631','#344e58',9)+line('M241 394V631','#162435',2)
      +box(190,379,76,34,deep,3)+box(185,375,86,8,'#475b62',2)+box(195,398,71,4,stone))
    +p('M-39 122H39L23 187L0 219L-23 187Z',deep,ink,5)
    +p('M-25 128H25L0 192Z',stone)+star(0,154,1.2,brass));
}

const garland = (width,drop) => line(`M0 0Q${width*.43} ${drop*2} ${width} 0`,ink,6)
  +repeat(31,i=>{
    const t=i/31, x=width*t*(.86+.14*t), y=drop*4*t*(1-t);
    const r=Math.sin(i*2.1);
    return group(x,y,p(`M0 -4Q-18 9 -4 ${r*17+29}Q0 13 6 -2L28 ${r*9+9}Q18 -7 0 -4`,i%2?'#122633':'#203943'),.7+r*.38);
  });

function ledge() {
  const block = p('M0 8L10 0H107L120 7V48L111 64H8L0 58Z','#213342',ink,3)
    +p('M3 12L12 4H104L95 12L16 16L5 28Z','#425660')
    +p('M12 60L86 44L113 23L114 47L105 61Z','#12202e');
  const pipe=box(0,874,1920,78,'#12202d')+line('M0 884H1920','#243644',12)
    +line('M0 879H1920','#35434b',3)+line('M0 946H1920',ink,15)
    +repeat(8,i=>group(90+i*246,909,box(-25,-47,50,94,ink,6)
      +box(-18,-45,36,88,'#1f2d36',3)+box(-13,-36,26,16,'#394854',3)+dot(0,-10,6,ink)));
  return box(0,752,1920,328,deep)
    +repeat(16,i=>group(i*120,752,block))+repeat(17,i=>group(i*120-65,816,block))
    +pipe+repeat(9,i=>group(i*244-40,949,p('M0 0H115L159 131H-46Z','#101b28',ink,5)
      +p('M0 0H114L82 16H5L-7 53Z',stone)))
    +box(0,752,1920,328,'url(#under)')+line('M0 752H1920',ink,7)+line('M0 755H1920','#98b3b5',3);
}

export function arcade(night) {
  // Keep the original street and cutouts under the solid infill. Replacing that
  // whole layer with a rectangle changes how Edge rasterises the fight as well.
  const apertures=repeat(3,i=>`M${390+570*i-218} 628V397a218 218 0 0 1 436 0V628Z`);
  const defs='<defs><clipPath id="recess"><path d="M-218 589V397a218 218 0 0 1 436 0V589Z"/></clipPath>'
    +halo('shade',deep)+halo('lampAir','#ffe29a')+halo('hookAir',thread)
    +wash('arch',deep,'#274353','#0e202d')+wash('under','#07101c00','#060e1ad7','#060d18')
    +wash('shadow','#0c172400','#101e2ec0','#111b2a')+'</defs>';
  return city(night)+defs+fade(night?.34:.21,box(0,0,1920,752,deep))
    +'<g fill-rule="evenodd">'+p('M0 0H1920V752H0Z '+apertures,'url(#arch)')+'</g>'
    +[390,960,1530].map((x,i)=>bay(x,i,night)).join('')
    +repeat(3,i=>group(390+i*570,0,box(-226,589,452,44,'#152733')
      +line('M-226 589H226',sill,5)))
    +box(0,401,1920,351,'url(#shadow)')
    +group(960,0,mirror(group(15,48,garland(561,140))+group(578,33,garland(520,193))))
    +box(0,0,1920,60,ink)+line('M0 63H1920','#223441',4)
    +group(960,0,mirror(glow(811,568,634,.78,'shade')+glow(762,773,525,.91,'shade')))
    +ledge()+repeat(82,i=>fade(.2+.42*Math.sin(7*i)**2,dot(960+902*Math.sin(i*23.1),330+i*5,1+(i%3)*.55,'#d6ddcb')));
}

export function hook(x,y) {
  return group(x,y,line('M0 -421V-16',ink,10)+line('M-2 -421V-16',steel,2)
    +glow(0,0,74,.64,'hookAir')+dot(0,0,17,ink,ink,7)
    +dot(0,0,15,deep,thread,5)+dot(0,0,5,'#e9fcff'));
}

export const lamp = group(653,752,
  glow(0,-82,360,.5,'lampAir')+glow(0,-87,149,.81,'lampAir')
  +p('M-53 -3L-46 -17H-34L-28 -46H28L34 -17H46L53 -3Z',stone,ink,5)
  +line('M-34 -16H34 M-24 -32H24',brass,4)
  +p('M-37 -60Q-65 -91 -44 -127Q-56 -76 0 -65Q56 -76 44 -127Q65 -91 37 -60L27 -44H-27Z',deep,ink,4)
  +line('M-37 -60Q0 -55 37 -60',gold,3)+star(0,-52,.87,gold)
  +flame(0,-89,gold,1.77)+flame(0,-83,'#ffffde',1.2));
