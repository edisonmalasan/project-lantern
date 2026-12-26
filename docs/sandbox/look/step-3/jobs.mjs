// node docs/sandbox/look/step-3/jobs.mjs
import { box, dim, dot, draw, flame, gold, group, ink, label, line, p, paper, rule } from './screen.mjs';
import { footer, play, quick, row, top } from './play.mjs';

const board = group(800,773,box(-9,-107,18,107,ink)
  +p('M-62 -137H62V-51H-62Z','#866944',ink,4)
  +p('M-46 -119L-8 -122L-5 -73L-43 -70Z',paper)
  +p('M6 -118L45 -113L41 -65L1 -70Z','#b6ceca')
  +dot(-28,-114,4,ink)+dot(26,-109,4,ink)+line('M-37 -99l21 -2M-36 -91l12 -1 M11 -95l23 3 M10 -86l17 2',ink,3));

const lamp = (x,lit) => group(x,465,
  line('M-17 18H17 M-12 25H12 M0 26V48 M-11 48H11',lit?gold:dim,4)
  +p('M-16 15L-20 -27H20L16 15Z',lit?'#33535c':'none',lit?paper:dim,3)
  +p('M-26 -30Q0 -63 26 -30Z',lit?gold:dim)
  +(lit?flame(0,-3,gold,.65):line('M-7 3H7',dim,3)));
const job = active => play(active?4:2)+board+top('Notice board')
  +label(1012,231,'Light the street',836,46)
  +label(1012,322,'Light 5 dead street lamps in the Lamp Streets.',846)
  +Array.from({length:5},(_,i)=>lamp(1092+i*114,active && i<3)).join('')
  +label(1820,484,active?'3 of 5':'0 of 5',203,36,gold,'end')
  +rule(1000,579,880)+label(1012,655,'For each of us',428,30,dim)
  +label(1828,655,'180 coins',347,30,paper,'end')
  +label(1012,743,active?'We have a job already.':'Anyone here can finish it. Take your time.',846,30,active?gold:paper)
  +row(1010,821,840,active?'Close':'Take the job',true)
  +footer(active,'Choose',active?'Close':'Back');

const notice = (texts) => group(1500,1006-39*texts.length,
  box(0,0,372,texts.length*39,ink,4)
  +texts.map((s,i)=>label(18,i*39+29,s,336,27,i===0?gold:paper)).join(''));
const lampPost = (x,on) => group(x,773,
  line('M0 -8V-155M-16 -3H16',ink,10)
  +line('M-25 -159H25M-30 -213H30',ink,8)
  +p('M-17 -160L-24 -213H24L17 -160Z',on?'#487173':'#264450',ink,4)
  +p('M-32 -216Q0 -248 32 -216Z',ink)
  +(on?dot(0,-185,98,'url(#pool)')+flame(0,-184,gold,.94):line('M-5 -170H5',dim,4)));
const reminder = play()+quick(0)+lampPost(831,true)+lampPost(1222,false)+lampPost(1376,false)
  +notice(['Light the street','3 of 5']);
const reward = play()+quick(3)+notice(['From Dot','+ 1 Notice board','+ 90 coins','Bag full. It waits.']);
draw([['offer',1280,job(false)],['active',1920,job(true)],['reminder',1280,reminder],['reward',1280,reward]]);
