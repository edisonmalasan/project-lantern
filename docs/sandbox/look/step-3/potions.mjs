// node docs/sandbox/look/step-3/potions.mjs
import { box, dim, dot, draw, focus, gold, group, ink, label, line, p, paper, rule, thread } from './screen.mjs';
import { footer, pick, play, quick, row, tabs, top } from './play.mjs';

const glow = dot(0,0,6)+line('M0 -10v-4M0 10v4M-10 0h-4M10 0h4M7 -7l3 -3M7 7l3 3M-7 7l-3 3M-7 -7l-3 -3',paper,2);
const steady = p('M-11 -12H11V4Q0 16 -11 4Z',paper)+line('M0 -7V6 M-6 0H6',ink,3);
const restBottle = p('M-6 -14H6V-10H4V-6C15 3 10 14 5 14H-5C-10 14 -15 3 -4 -6V-10H-6Z',paper)
  +line('M0 -1V9 M-5 4H5',ink,3);
const icon = (shape,remaining) => p('M-12 -18H12L18 -12V12L12 18H-12L-18 12V-12Z','#243c47')
  +`<path d="M0 -17H12L17 -12V12L12 17H-12L-17 12V-12L-12 -17H0" fill="none" stroke="${thread}" stroke-width="2" pathLength="100" stroke-dasharray="${remaining} 100"/>`+shape;
const strip = box(108,188,298,36,ink,5)
  +group(126,206,icon(pick,64))+label(157,216,'3:12',81,27)
  +group(277,206,icon(glow,94))+label(308,216,'4:41',81,27);
const bar = quick(2,23);
const effects = (replacing) => top('Gear') + tabs(2,!replacing)
  +label(1014,278,'Armour 4: a hit of 34 costs you 33',848)
  +label(1014,336,'Lamplighter 3 of 3',848,30,dim)
  +label(1014,385,'All three: near a lamp you placed, a heal costs 2 Light.',860,27,dim)
  +rule(1000,423,880)
  +label(1014,489,'Potions',720,36)
  +row(1010,527,840,'Miner’s potion',!replacing)+group(1643,559,icon(pick,64))+label(1808,570,'3:12',124,30,paper,'end')
  +row(1010,603,840,'Glow potion')+group(1643,635,icon(glow,94))+label(1808,646,'4:41',124,30,paper,'end')
  +rule(1000,701,880);
const inspect = play(3)+strip+bar+effects(false)
  +label(1014,785,'Dig a quarter faster.',850,34)
  +label(1014,861,'Healing potion in 23 s.',845,30,dim)
  +footer(true,'End effect','Close');

function bagThird() {
  const bagTabs = label(1025,183,'LT',60,27,thread)
    + ['All','Weapons','Potions','Other'].map((s,i)=>{
      const x = 1150 + i*195;
      return label(x,183,s,180,30,i===2?paper:dim,'middle',i===2)
        + (i===2 ? line(`M${x-62} 199h124`,gold,3) : '');
    }).join('')
    + label(1820,183,'RT',60,27,thread);
  const slotItems = [
    [restBottle,'2',false],[pick,'1',true],[glow,'1',true],[steady,'2',false],
    [null,'',false],[null,'',false],[null,'',false],[null,'',false]
  ];
  const grid = slotItems.map(([shape,cnt,marked],i)=>group(1010+i*108,242,
    box(0,0,92,86,'#1c2a38',4)
    + (i===3 ? focus(0,0,92,86) : '')
    + (shape ? group(46,42,shape,1.25) : '')
    + (cnt ? label(82,78,cnt,36,27,paper,'end') : '')
    + (marked ? line('M12 20L17 26L28 13',gold,3) : ''))).join('');
  const list = label(1014,504,'Steady potion',370,34,paper,'start',true)
    + row(1010,532,370,'Drink',true)
    + row(1010,606,370,'Mark (2 of 2)')
    + row(1010,680,370,'What is this for?')
    + row(1010,754,370,'Favourite')
    + row(1010,828,370,'Throw away');
  const card = box(1410,478,462,424,'#132430',6)
    + label(1436,528,'Preview before Drink',410,27,dim)
    + label(1436,580,'Half pushback · 5:00',410,30,paper)
    + rule(1436,612,410)
    + label(1436,664,'This ends Miner’s potion,',410,27,gold,'start',true)
    + label(1436,704,'3:12 left. Glow stays.',410,27,gold,'start',true)
    + label(1436,770,'Hold DP down keeps both',410,27,dim)
    + label(1436,808,'and sends you here.',410,27,dim)
    + label(1436,872,'A drinks now. B backs out.',410,27,paper);
  return play(4)+strip+bar+top('Bag')+bagTabs+grid
    + label(1012,386,'Marked for hold: Miner’s, Glow (2 of 2)',840,27,dim)
    + rule(1000,430,880)+list+card+footer(true,'Drink');
}

draw([['effects',1920,inspect],['third',1280,bagThird()]]);
