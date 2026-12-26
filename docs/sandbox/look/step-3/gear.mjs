// node docs/sandbox/look/step-3/gear.mjs
import { box, dim, dot, draw, focus, gold, group, ink, label, line, p, paper, rule, thread } from './screen.mjs';
import { figure, footer, play, row, tabs, top } from './play.mjs';

const boot = p('M-14 -18H5L7 0L19 5V13H-15Z') + line('M-10 -10H4 M-10 -3H0',ink,3);
const coat = p('M-20 -10L-7 -21L0 -13L7 -21L20 -10L15 0L10 -4L15 17Q0 23 -15 17L-10 -4L-15 0Z',gold)+line('M0 -10V14',ink);
const armour = [p('M-21 7Q-19 -21 0 -12Q22 -22 21 7L10 4L0 12L-11 4Z',gold)+dot(0,-1,4,ink),coat,boot];
const tools = [line('M-13 18L11 -11',gold,5)+p('M-14 -15Q13 -24 19 12L4 -7Z'),
  line('M-7 19L3 -16',gold,5)+p('M0 -14Q13 -17 19 -6L12 5L-3 -6Z'),
  line('M-11 18L5 -12',gold,5)+p('M-9 -21L18 -7L12 5L-15 -9Z')];
const soles = p('M-16 -5C-23 -22 -1 -28 -4 -7L-8 7H-15Z M-15 10H-7V17H-15Z M3 -2C-2 -16 23 -24 17 -1L13 11H5Z M5 14H13V20H5Z');
const skate = boot+line('M-18 18H12Q18 18 20 14',thread,3);
const knot = line('M-20 11C12 16 25 -16 8 -16S-20 16 -3 16S16 -9 -19 -4',gold,5);
const lead = boot+box(-17,12,37,8,dim)+line('M-14 -12L3 4 M3 -12L-13 4',ink,3);
const movement = line('M-8 -5L0 2L8 -5M-8 3L0 10L8 3',dim,3);
const slots = (x,y,items,pitch=90) => items.map((v,i)=>group(x+pitch*i,y,box(-34,-33,68,66,'#1c2a38')+v)).join('');
const section = (y,title) => label(1012,y,title,836,30,dim);
const worn = play()+top('Gear')+tabs(0,true)
  +section(270,'Armour')+label(1323,270,'Tools',296,30,dim)
  +slots(1049,335,armour)+slots(1360,335,tools)+figure(1754,487,1.82)
  +section(439,'Accessories: 3 of 4')+slots(1049,502,[soles,skate,knot],115)
  +line('M1373 505H1413',dim,4)+group(1049,560,movement)+group(1164,560,movement)+group(1279,560,knot,.48)
  +rule(1000,591,880)+group(1049,648,lead,1.25)+label(1110,658,'Lead Soles',680,36)
  +label(1012,727,'You wear two of this kind already. Swap which one?',864,30)
  +row(1010,765,840,'Felt Soles',true)+row(1010,839,840,'Thumb Skates')
  +footer(true,'Swap');

const hidden = line('M-20 0Q0 -22 20 0Q0 22 -20 0Z M-17 17L17 -17',dim,3);
const looks = play(2)+top('Gear')+tabs(1,false)+section(270,'Armour')
  +slots(1049,335,[armour[0],p('M-20 -10L-6 -19L1 -10L9 -19L20 -10L12 2L17 16H-16L-12 2Z','#7fa9ae'),boot])
  +label(1049,401,'=',71,27,dim,'middle')+label(1229,401,'=',71,27,dim,'middle')
  +figure(1754,487,1.82)+section(439,'Accessories: 4 of 4')
  +slots(1049,502,[lead,hidden,knot,''],115)
  +rule(1000,591,880)+section(654,'Thumb Skates')
  +label(1012,708,'On ice you turn as easily as on grass.',838)
  +row(1010,765,840,'What you wear')+row(1010,839,840,'Nothing',true)
  +footer(false,'Change');

draw([['swap',1920,worn],['looks',1280,looks]]);
