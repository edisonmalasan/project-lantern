// A covered walk in the Sunk City. The clock changes the view through the arches.
// The dark sides and the lamplit floor are the same width in both examples.
import { city, fade, glow, halo, repeat, star, wash } from '../city.mjs';
import { box, dot, flame, gold, group, ink, line, p, thread } from '../step-3/screen.mjs';
import { mirror } from '../going-home/parts.mjs';

const stone='#263c49', deep='#0a1523', steel='#698585', brass='#bfa86e';
function bay(cx) {
  const arch='M-218 655V397A218 218 0 0 1 218 397V655';
  const bars=mirror(line('M88 201V622M163 254V622M-1 184V622',deep,8)
    +line('M0 448Q50 357 88 355Q145 300 163 353Q193 365 218 402',deep,6));
  const voussoir=i=>`<g transform="rotate(${i*12-84})">`
    +p('M-22 -221L-26 -264Q0 -269 26 -264L22 -221Q0 -224 -22 -221Z',i%3===1?'#324857':stone,ink,3)
    +p('M-22 -221L-24 -244L-18 -234L21 -227L22 -221Z','#48636b')+'</g>';
  return group(cx,0,line(arch,ink,94)+line(arch,stone,79)+line(arch,deep,57)
    +line(arch,'#4e686f',4)+group(0,397,repeat(15,voussoir))
    +fade(.64,bars)+line('M-215 415H215M-211 423H211','#173040',6)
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
  const apertures=repeat(3,i=>`M${390+570*i-218} 628V397a218 218 0 0 1 436 0V628Z`);
  const defs='<defs>'+halo('shade',deep)+halo('lampAir','#ffe29a')+halo('hookAir',thread)
    +wash('arch',deep,'#274353','#0e202d')+wash('under','#07101c00','#060e1ad7','#060d18')
    +wash('bars','#0c172400','#101e2ec0','#111b2a')+'</defs>';
  return city(night)+defs+fade(night?.34:.21,box(0,0,1920,752,deep))
    +'<g fill-rule="evenodd">'+p('M0 0H1920V752H0Z '+apertures,'url(#arch)')+'</g>'
    +[390,960,1530].map(bay).join('')
    +repeat(3,i=>group(390+i*570,0,box(-226,589,452,44,'#152733')
      +line('M-226 589H226','#3a5461',5)+repeat(10,j=>group(-205+j*45,575,
        line('M0 24V-17',deep,5)+p('M-6 -14L0 -26L6 -14Z',deep)))))
    +box(0,401,1920,351,'url(#bars)')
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
