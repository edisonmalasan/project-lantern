// node docs/sandbox/look/step-3/dot.mjs
import { box, dim, dot, draw, gold, group, ink, label, line, p, paper, rule, thread } from './screen.mjs';
import { footer, play, row, top } from './play.mjs';

const envelope = p('M-28 -17H28V17H-28Z',paper,ink)+line('M-28 -17L0 4L28 -17',ink,3)+dot(0,3,6,gold,ink);
const stamp = group(830,773,
  line('M-14 -18L-16 0M12 -18L16 0',ink,9)
  + p('M-34 -12L-35 -63Q-34 -70 0 -72T32 -58L35 -13Q7 -4 -34 -12','#357076',ink,3)
  + p('M-31 -60L26 -16L33 -25L-23 -65Z',gold,ink)
  + p('M-24 -99Q0 -114 23 -99V-75Q5 -56 -24 -74Z','#e4d2a3',ink,3)
  + p('M-31 -96L-21 -116H17L27 -94L-36 -89Z','#284451',ink,3)
  + dot(-5,-102,6,gold)+line('M-16 -84v4M-4 -84v4',ink,4)
  +group(-20,-29,envelope,.72));

const letter = play(2)+stamp+top('Dot')+group(1042,225,envelope)
  +label(1106,239,'Deliver the last letter',742,43)
  +label(1015,331,'Take it to the marked door in another land.',840)
  +label(1015,398,'The Long Meadow',550,30,gold)
  +label(1830,398,'173 Blocks',292,30,paper,'end')
  +rule(1004,473,868)+label(1015,553,'For each of us',766,30,dim)
  +label(1015,620,'Notice board',514,34)
  +label(1830,620,'90 coins',286,34,paper,'end')
  +label(1015,712,'Anyone here can finish it. Take your time.',848)
  +row(1010,812,840,'Take the job',true)+footer(true,'Choose');

const check = (x,y,yes) => group(x,y,
  dot(0,0,14,yes?gold:'none',yes?gold:dim)+line(yes?'M-7 0L-2 6L8 -6':'M-6 0H6',yes?ink:dim,3));
const wishes = [['The Sunk City',true],['Crumb lives near',true],['3 more furnishings',false],['Lamp outside',true]]
  .map(([name,yes],i)=>group(1042+(i%2)*425,535+Math.floor(i/2)*73,check(0,-10,yes)+label(34,0,name,370,27,yes?paper:dim))).join('');
const shop = play()+stamp+top('Dot')+label(1830,84,'You have 215 coins',532,30,paper,'end')
  +row(1010,172,840,'Notice board')+label(1820,215,'77',133,30,dim,'end')
  +row(1010,250,840,'Map letter',true)+label(1820,293,'77',133,30,paper,'end')
  +label(1012,372,'Read it. It marks the nearest chest you have not opened.',855,27)
  +rule(1004,406,868)+label(1015,466,'Happy',320,34,gold,'start',true)+label(1828,466,'3 of 4 wishes',380,30,paper,'end')
  +wishes+rule(1004,656,868)+label(1012,724,'Great Lamp lit',838,30)
  +label(1012,816,'15% off',262,34,gold,'start',true)
  +label(1828,816,'90 → 77',310,34,paper,'end')
  +label(1012,900,'Dot only sells. Crumb takes everything.',840,27,dim)
  +footer(false,'Buy','Close');
draw([['letter',1920,letter],['shop',1280,shop]]);
