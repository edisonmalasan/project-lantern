// node docs/sandbox/look/step-3/potions.mjs
import { box, dim, dot, draw, focus, gold, group, hint, ink, label, line, p, paper, rule, thread } from './screen.mjs';
import { footer, play, row, tabs, top } from './play.mjs';

const pick = line('M-10 11L6 -7',paper,4)+p('M-12 -11Q10 -16 12 10L3 -4Z');
const glow = dot(0,0,6)+line('M0 -10v-4M0 10v4M-10 0h-4M10 0h4M7 -7l3 -3M7 7l3 3M-7 7l-3 3M-7 -7l-3 -3',paper,2);
const bottle = p('M-7 -19H7V-14H5V-9C22 4 14 18 8 18H-8C-14 18 -22 4 -5 -9V-14H-7Z',paper)
  +line('M-1 -2V10 M-7 4H5',ink,4);
const icon = (shape,remaining) => p('M-12 -18H12L18 -12V12L12 18H-12L-18 12V-12Z','#243c47')
  +`<path d="M0 -17H12L17 -12V12L12 17H-12L-17 12V-12L-12 -17H0" fill="none" stroke="${thread}" stroke-width="2" pathLength="100" stroke-dasharray="${remaining} 100"/>`+shape;
const strip = box(108,188,298,36,ink,5)
  +group(126,206,icon(pick,64))+label(157,216,'3:12',81,27)
  +group(277,206,icon(glow,94))+label(308,216,'4:41',81,27);
const bar = Array.from({length:8},(_,i)=>group(48+i*54,1014,
  box(0,0,50,56,ink,3)+(i===0?group(25,29,pick,1.3):'')
  +(i===1 ? focus(0,0,50,56)+p('M9 41L35 7L40 8L38 19L14 45Z',gold)
  +line('M8 28l16 13',dim,4) : ''))).join('')
  +group(486,1014,box(0,0,112,56,ink,5)+group(24,27,bottle,.89)
    +label(102,28,'23 s',55,27,gold,'end')+line('M12 46H100',dim,3)+line('M12 46H46',thread,4));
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
const warn = play()+strip+bar+effects(true)
  +label(1014,768,'Steady potion',845,34,gold,'start',true)
  +label(1014,823,'This ends Miner’s potion, 3:12 left. Drink it?',845)
  +row(1010,853,390,'Cancel',true)+row(1420,853,390,'Drink')
  +footer(false,'Choose');
draw([['effects',1920,inspect],['third',1280,warn]]);
