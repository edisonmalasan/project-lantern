// The open half of a menu, with the same view and display behind it each time.
import { box, dim, dot, face, flame, focus, gold, group, hint, ink, label, line, p, paper, rule, thread } from './screen.mjs';

export function figure(x,y,s=1) {
  return group(x,y,p('M-11 -27L-14 0H-4L0 -18L6 0H15L10 -31',ink)
    +p('M-13 -49L-23 -12Q0 -5 23 -12L13 -49Q0 -60 -13 -49','#396576',ink,3)
    +p('M-13 -49L-23 -12L-8 -10L-2 -51','#1d3441')
    +line('M-13 -44L-21 -30M13 -44L22 -29',ink,6)
    +dot(-21,-28,4,gold)+dot(22,-28,4,gold)+face(0,0,-69,1.5),s);
}

export function play(players=4, lamp=true) {
  let hills = '', friends = '', health = '';
  for (const [x,y,w] of [[30,525,125],[163,589,80],[248,566,115],[397,480,95],[473,510,59],[564,598,90],[695,552,125],[866,424,95],[986,521,110],[1140,450,116],[1322,507,130],[1545,543,120],[1782,458,150]]) {
    hills+=group(x,y,p(`M0 300V0L${w*.54} -42L${w} 0V300`,'#4c757a')
      +box(w*.7,-44,10,40,'#4c757a')+box(w*.38,18,12,21,'#628787'));
  }
  const world = `<defs><linearGradient id="sky" x2="0" y2="1"><stop stop-color="#284557"/><stop offset=".6" stop-color="#a0bfba"/><stop offset="1" stop-color="#5b8f94"/></linearGradient>
    <radialGradient id="pool"><stop stop-color="#f7f1d0" stop-opacity=".56"/><stop offset="1" stop-color="#f7f1d0" stop-opacity="0"/></radialGradient></defs>`
    +box(0,0,1920,1080,'url(#sky)')+p('M0 421Q215 549 397 460T745 479T1202 421T1711 441L1920 375V899H0Z','#719698')
    +hills+p('M0 573Q180 643 280 613T664 631T1100 635T1610 601T1920 651V839H0Z','#395f6a')
    +(lamp ? group(348,773,dot(0,-57,206,'url(#pool)')+p('M-28 0L-24 -31Q-22 -46 0 -46T24 -31L28 0Z','#246170',ink,3)
      +box(-10,-56,20,22,ink)+flame(0,-71)+line('M-14 -20H14',gold,4)) : '')
    +p('M0 696H191V773H1415V850H1630V696H1920V1080H0Z','#112534',ink,4)
    +p('M0 699H188V776H1412V853H1633V699H1920V722L1730 711L1654 750L1640 875L1540 895L1410 866L1357 790L822 809L641 793L554 818L262 797L173 803L166 714L0 732Z','#264450')
    +figure(632,773,1.06)+p('M620 633H644L632 646Z','#fff',ink);
  for (let i=0;i<5;i++) health+=flame(164+i*40,107,gold,.8);
  for (let i=0;i<9;i++) health+=dot(164+i*22,148,7,paper);
  for (let i=1;i<players;i++) {
    let row=box(0,0,316,60,'#112533',4)+face(i,33,30,.88)+label(68,40,['','Reed','Tallow','Glim'][i],120,27);
    for (let j=0;j<5;j++) row+=flame(194+j*25,31,gold,.47);
    friends+=group(48,240+(i-1)*70,row);
  }
  return world+box(48,48,432,128,ink,5)+face(0,96,111,1.5)+label(150,82,'Wick',170,27)
    +health+label(450,118,'100/100',106,27,paper,'end')+friends;
}

export const pick = line('M-10 11L6 -7',paper,4)+p('M-12 -11Q10 -16 12 10L3 -4Z');
export function quick(count,wait=0) {
  const belt = Array.from({length:8},(_,i)=>group(48+i*54,1014,
    box(0,0,50,56,ink,3)+(i===0?group(25,29,pick,1.3):'')
    +(i===1 ? line('M1 2H49',thread,4)+p('M9 41L35 7L40 8L38 19L14 45Z',gold)
    +line('M8 28l16 13',dim,4) : ''))).join('');
  const bottle = p('M-7 -19H7V-14H5V-9C22 4 14 18 8 18H-8C-14 18 -22 4 -5 -9V-14H-7Z',count?paper:'none',paper)
    +line('M-1 -2V10 M-7 4H5',count?ink:paper,4);
  return belt+group(486,1014,box(0,0,112,56,ink,5)+group(24,27,bottle,.89)
    +(wait ? label(102,28,wait+' s',55,27,gold,'end')+line('M12 46H100',dim,3)+line('M12 46h'+88*wait/60,thread,4)
      : label(98,38,count,53,27,paper,'end')));
}

export const top = (title) => box(960,0,960,1080,ink)+box(960,0,2,1080,'#527583')
  + flame(1025,73,gold,1.15)+label(1068,89,title,759,48)+rule(995,121,887);

export function tabs(chosen,pad) {
  const keys = pad ? ['LT','RT'] : ['Z','X'];
  let t = label(1025,183,keys[0],60,27,thread)+label(1820,183,keys[1],60,27,thread);
  ['Worn','Looks','Strength'].forEach((s,i)=>{
    const x=1190+i*240;
    t+=label(x,183,s,210,30,i===chosen?paper:dim,'middle',i===chosen);
    if(i===chosen) t+=line(`M${x-73} 199h146`,gold,3);
  });
  return t;
}

export const row = (x,y,w,text,on=false) => group(x,y, (on ? box(0,0,w,64,'#193543')+focus(0,0,w,64)+flame(31,33,gold,.59) : '')
  +label(56,43,text,w-74,30,on?paper:dim));
export const footer = (pad,verb,back='Back') => rule(1000,941,880)+hint(1015,1009,pad?'A':'Enter',verb,500,pad)
  +hint(1644,1009,pad?'B':'Esc',back,225,pad);
