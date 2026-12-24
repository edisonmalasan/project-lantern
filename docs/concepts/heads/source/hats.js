(function(){
const A=LanternArt,{C,line,path:p,dot,group:g,n,linear}=A,glow=(...a)=>window.FLAT?'':A.glow(...a),ink='#0b0e14';
const st=(w=1.6)=>`stroke="${ink}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"`;
const LOOK={
 wick:{skin:'#eab98d',shade:'#b87a52',hair:'#8d4a22',hairLit:'#d98a45'},
 reed:{skin:'#99633f',shade:'#643a23',hair:'#16251f',hairLit:'#3f7a64'},
 tallow:{skin:'#f4dcc2',shade:'#c49c7e',hair:'#d9cfb8',hairLit:'#fffaf0'},
 glim:{skin:'#cf966c',shade:'#8f5b3c',hair:'#1b2244',hairLit:'#5c79cf'}};
// ---------------------------------------------------------------- hands
const HAND={
 // Four fingers side by side round a handle that runs along x, and the thumb across them.
 grip(l){return [-6.3,-2.1,2.1,6.3].map((x,i)=>`<rect x="${x-2.35}" y="${[-5.4,-6.3,-6.3,-5.2][i]}" width="4.7" height="${[11,12.6,12.6,10.6][i]}" rx="2.3" fill="${l.skin}" ${st(1.25)}/>`).join('')+p('M-8.6 3.4C-6 6.4 -1 6.6 3.4 4.4C5.4 3.2 4.6 .4 2.4 1C-1 2 -5 1.4 -7.6 -.4C-9.4 -1 -9.8 2 -8.6 3.4Z',l.skin,st(1.25))+[-6.3,-2.1,2.1].map(x=>line(`M${x-1} -4.2L${x+.8} -4.2`,'#fff',.8,'opacity=".45"')).join('');},
 // An open hand that points along +x.
 open(l){const F=[[-34,9.4],[-11,11.6],[11,11.2],[33,9]],q=(a,r)=>`${n(Math.cos(a*Math.PI/180)*r)} ${n(Math.sin(a*Math.PI/180)*r)}`;
  const fin=(c,w)=>F.map(([a,r])=>line(`M${q(a,3)}L${q(a,r)}`,c,w)).join('')+line(`M${q(100,2)}L${q(68,7.6)}`,c,w);
  return fin(ink,5.6)+dot(0,0,6.5,ink)+fin(l.skin,3.2)+dot(0,0,5.2,l.skin)+line('M-1.6 -2.6C.8 -1.4 1.6 .6 1.4 3',l.shade,.9);},
 // Thumb and first finger hold a thread at (12,0). The other three are lifted.
 pinch(l){const a=c=>w=>line('M2 -2.4C5 -6.4 9.4 -5.4 12 -.6',c,w)+line('M2 3.4C6 5.6 9.8 4 12 .8',c,w)+line('M0 -4C1.4 -8 4.4 -10.4 7.6 -11',c,w)+line('M-2.4 -4.4C-2.4 -9 -.4 -12.4 2.6 -14',c,w)+line('M-4.6 -3.4C-6 -7.4 -5.4 -10.8 -3.6 -13',c,w);
  return a(ink)(5.4)+dot(-1,0,6.4,ink)+a(l.skin)(3)+dot(-1,0,5.1,l.skin)+line('M-3 2.6C-1 3.4 1 3 2.4 1.8',l.shade,.9);}};
const threadC='#e8fbff';
function threadBit(w,d){return (window.FLAT?'':line(d,w.colour,4.4,'opacity=".28"'))+line(d,threadC,1.5);}
// An arm: a wide sleeve, a turned cuff, the wrist and a hand in the same skin as the face.
function arm(w,s,e,h,ang,which,b,f){const l=LOOK[w.key],kind=b.hands?b.hands[which]:'open';
 const a=Math.atan2(h[1]-e[1],h[0]-e[0]),c=Math.cos(a),q=Math.sin(a),deg=a*180/Math.PI;
 const cuff=[e[0]+c*8,e[1]+q*8],[id,def]=linear([[0,w.cloak[2]],[1,w.cloak[1]]]);
 const wide=(x1,y1,x2,y2,w1,w2,extra)=>{const t=Math.atan2(y2-y1,x2-x1)+Math.PI/2,k=Math.cos(t),m=Math.sin(t);return `M${n(x1+k*w1)} ${n(y1+m*w1)}L${n(x2+k*w2)} ${n(y2+m*w2)}L${n(x2-k*w2)} ${n(y2-m*w2)}L${n(x1-k*w1)} ${n(y1-m*w1)}Z`;};
 const sleeve=def+p(wide(...s,...e,4,5.4),`url(#${id})`,st(1.4))+p(wide(...e,...cuff,5.2,8),`url(#${id})`,st(1.4))+dot(e[0],e[1],4.7,`url(#${id})`)+
  line(`M${n(cuff[0]-q*7.4)} ${n(cuff[1]+c*7.4)}L${n(cuff[0]+q*7.4)} ${n(cuff[1]-c*7.4)}`,w.line,1.7);
 const wrist=line(`M${n(cuff[0])} ${n(cuff[1])}L${n(h[0]-c*2)} ${n(h[1]-q*2)}`,ink,7)+line(`M${n(cuff[0])} ${n(cuff[1])}L${n(h[0])} ${n(h[1])}`,l.skin,4.4);
 let turn=deg,flip=1,extra='';
 if(kind==='grip')turn=which===1&&b.weapon!=null?90-b.weapon:deg+90;
 if(b.turn&&b.turn[which]!=null)turn=b.turn[which];
 if(kind==='pinch'){extra=threadBit(w,'M12 0C22 -9 26 5 18 9C9 13 6 24 15 29C21 32 25 27 23 23')+dot(12,0,1.7,'#fff');}
 if(b.up&&which===0)extra=g(threadBit(w,'M0 0L0 -74'),`rotate(${n(-turn+b.up)})`);
 const hand=g((b.up&&which===0?extra:'')+HAND[kind](l)+(kind==='pinch'?extra:''),`translate(${n(h[0])} ${n(h[1])}) rotate(${n(turn)}) scale(${b.handSize||1})`);
 const cup=b.cup&&which===1?glow(h[0]-1,h[1]-7,26,w.colour,.95)+dot(h[0]-1,h[1]-7,4.4,'#fff'):'';
 return wrist+sleeve+cup+hand;}
// ---------------------------------------------------------------- faces
function face(l,w,k){
 const E=(x,s)=>{ // a big eye, dark, with the player's own colour low in it
  if(k==='soft')return line(`M${x-3.4} -13.4C${x-1.6} -11.4 ${x+1.6} -11.4 ${x+3.4} -13.4`,ink,1.7);
  if(k==='hurt')return line(`M${x-3*s} -16L${x+2.4*s} -13.4L${x-3*s} -11`,ink,1.7);
  const r=k==='wide'?1.18:1,h=k==='fierce'?.86:1;
  return `<ellipse cx="${x}" cy="-13.6" rx="${3.3*r}" ry="${4.9*r*h}" fill="#fff"/><ellipse cx="${x+.5}" cy="-13.4" rx="${2.7*r}" ry="${4.4*r*h}" fill="${ink}"/><ellipse cx="${x+.6}" cy="${-11.4}" rx="1.7" ry="1.7" fill="${w.colour}"/>`+dot(x-.4,-15.4,1.1,'#fff')+(k==='fierce'?line(`M${x-4.4} ${-18.6-(s<0?-0:2)*s}L${x+4.4} ${-18.6+(s>0?-2.4:2.4)}`,ink,1.9):line(`M${x-3.4} -17.2C${x-1.6} -19.2 ${x+2} -19.2 ${x+3.6} -17`,ink,1.4)+line(`M${x-2.6} -21.8C${x-1} -23 ${x+1.4} -23 ${x+3} -21.8`,w.key==='tallow'?'#a8987c':ink,1));};
 return p('M-13.6 -27C-15.4 -13 -8.4 -3 2.6 -1.6C13 -3 18 -13 16.4 -27Z',l.skin,st(1.4))+p('M-13.8 -25C-9 -20 11 -20 16.4 -25L16.6 -30H-14Z',l.shade,'opacity=".55"')+
  E(-3.4,1)+E(9.4,-1)+line('M4 -9.2L5 -8.4',l.shade,1)+(k==='hurt'||k==='wide'?`<ellipse cx="3.6" cy="-5.6" rx="1.7" ry="1.5" fill="#5b2b20"/>`:k==='fierce'?line('M1.4 -5.4L6 -5.8',ink,1.2):line('M1.2 -6C2.6 -4.7 4.8 -4.7 6 -6',ink,1.2))+
  dot(-7.6,-8,2.2,l.shade,'opacity=".45"')+dot(13,-8,1.8,l.shade,'opacity=".45"');}
// ---------------------------------------------------------------- hats: soft cloth, hour marks round the band, a tassel of glowing thread
const cloth=w=>linear([[0,w.cloak[2]],[.55,w.cloak[1]],[1,w.cloak[0]]],.7,0,.2,1);
const tassel=(w,x,y,f,s=1)=>{const h=f.lit?f.h:.3,L=17*s*Math.min(1.35,.35+.65*h),t=f.tilt*.9;return glow(x+t*.5,y+L*.6,24*s,w.colour,.75)+[-4,-1.4,1.4,4].map(d=>line(`M${x} ${y}C${n(x+d*.4)} ${n(y+L*.4)} ${n(x+d+t*.6)} ${n(y+L*.6)} ${n(x+d*1.1+t)} ${n(y+L)}`,w.colour,2.6)+line(`M${x} ${y}C${n(x+d*.4)} ${n(y+L*.4)} ${n(x+d+t*.6)} ${n(y+L*.6)} ${n(x+d*1.1+t)} ${n(y+L)}`,'#fff',.9,'opacity=".85"')).join('')+dot(x,y,3.1,C.bronzeLight||'#e0b060',st(1.2));};
const marks=(w,x0,x1,y,dip,c)=>{let o='';for(let i=0;i<=8;i++){const u=i/8,x=x0+(x1-x0)*u,yy=y+dip*4*u*(1-u);o+=line(`M${n(x)} ${n(yy-(i%4?1.5:2.7))}V${n(yy+(i%4?1.5:2.7))}`,w.line,i%4?1:1.7);}return o;};
const hatch=(pts,w)=>pts.map(d=>line(d,ink,.8,'opacity=".5"')).join('');
const HAT={
 wick(w,l,f){const [id,def]=cloth(w);return {back:def+p('M-15 -30C-22 -22 -23 -10 -18 -2C-14 -5 -12 -4 -10 0C-7 -6 -10 -18 -10 -28Z',l.hair,st(1.3))+p('M17 -28C22 -20 22 -10 18 -4C15 -7 13 -16 13 -26Z',l.hair,st(1.3)),
  bangs:p('M-15 -30C-15 -22 -14 -19 -12 -17C-9 -19 -7 -21 -6 -24C-4 -21 -1 -19 2 -18.6C3 -21 5 -23 6 -25C9 -22 13 -20 16 -19C18 -23 18 -28 17 -31Z',l.hair,st(1.1))+line('M-11 -26L-12 -20M0 -26L1 -21M11 -26L14 -22',l.hairLit,1.2),
  hat:p('M-17 -29C-16 -46 -13 -60 -3 -71C1 -78 -6 -84 -15 -81C-23 -78 -28 -71 -32 -63C-34 -78 -24 -95 -5 -94C13 -92 18 -72 18.6 -56C19 -46 20 -36 21 -28C8 -34 -6 -34 -17 -29Z',`url(#${id})`,st())+hatch(['M12 -80C6 -70 4 -60 4 -50','M15 -72C10 -62 9 -54 9 -46','M-20 -88C-14 -90 -8 -88 -4 -84'],w)+line('M-10 -90C4 -92 13 -78 15.6 -60',w.line,1.2,'opacity=".8"')+
   p('M-18 -37C-6 -42 8 -42 20.4 -36L21 -28C8 -34 -6 -34 -17 -29Z',w.cloak[0],st(1.1))+marks(w,-14,18,-34,-1.2)+p('M-41 -20C-30 -33 -14 -36 2 -36C18 -36 34 -33 44 -22C32 -26 18 -28 2 -28C-14 -28 -28 -26 -41 -20Z',`url(#${id})`,st())+line('M-35 -24C-24 -31 -12 -33.6 2 -33.6C16 -33.6 28 -31 38 -25.6',w.line,1.1,'opacity=".85"'),tip:[-32,-63,1]};},
 reed(w,l,f){const [id,def]=cloth(w);return {back:def+p('M-13 -30C-20 -14 -20 6 -17 24C-14 22 -13 24 -12 28C-7 14 -9 -10 -8 -28Z',l.hair,st(1.3))+line('M-14 -14C-15 0 -15 10 -14 20',l.hairLit,1.2)+p('M15 -28C20 -14 20 2 17 16C13 8 12 -12 12 -26Z',l.hair,st(1.3)),
  bangs:p('M-15 -31C-15 -22 -14 -18 -12 -15C-8 -19 -1 -22 6 -23C10 -21 14 -18 16 -16C18 -22 18 -28 17 -32Z',l.hair,st(1.1))+line('M-10 -24C-5 -26 0 -27 5 -27',l.hairLit,1.2),
  hat:p('M-13 -30C-11 -56 -9 -84 -1 -104C2 -113 9 -118 17 -117C11 -112 11 -102 12 -92C14 -68 16 -48 18 -30C8 -35 -4 -35 -13 -30Z',`url(#${id})`,st())+hatch(['M8 -100C6 -84 6 -70 7 -56','M11 -84C10 -72 11 -62 12 -52','M-8 -70C-4 -72 0 -72 3 -70','M-9 -58C-5 -60 1 -60 5 -58'],w)+line('M-9 -50C-7 -76 -4 -96 3 -110',w.line,1.2,'opacity=".8"')+
   p('M-13.6 -38C-4 -43 9 -43 17.4 -38L18 -30C8 -35 -4 -35 -13 -30Z',w.cloak[0],st(1.1))+marks(w,-10,15,-35,-1.2)+p('M-29 -24C-20 -34 -8 -36 2.5 -36C14 -36 26 -34 34 -25C24 -28 14 -29 2.5 -29C-9 -29 -20 -28 -29 -24Z',`url(#${id})`,st())+line('M-23 -27.6C-15 -32.6 -6 -33.8 2.5 -33.8C12 -33.8 20 -32.6 28 -28',w.line,1.1,'opacity=".85"'),tip:[17,-117,1]};},
 tallow(w,l,f){const [id,def]=cloth(w);return {back:def+[[-17,-14,9],[-20,-5,8],[19,-14,9],[22,-5,7.6]].map(a=>dot(...a,l.hair,st(1.3))).join('')+line('M-21 -17C-19 -20 -16 -20 -14 -18M18 -18C21 -20 24 -18 25 -15',l.hairLit,1.4),
  bangs:[[-11,-23,5.4],[-3,-24.4,5.6],[6,-24.4,5.6],[14,-23,5.2]].map(a=>dot(...a,l.hair,st(1.1))).join('')+p('M-17 -30H20L17 -25H-14Z',l.hair),
  hat:p('M-20 -28C-22 -44 -14 -56 0 -58C5 -59 10 -63 16 -62C14 -58 18 -54 21 -48C24 -42 24 -34 24 -28C10 -33 -6 -33 -20 -28Z',`url(#${id})`,st())+hatch(['M12 -54C10 -48 10 -44 11 -40','M17 -50C16 -46 16 -42 17 -38'],w)+line('M-16 -44C-13 -52 -6 -55 2 -55.6',w.line,1.2,'opacity=".9"')+
   p('M-20.6 -36C-8 -41 12 -41 24 -36V-28C10 -33 -6 -33 -20 -28Z',w.cloak[0],st(1.1))+marks(w,-16,20,-33.4,-1.2)+p('M-60 -10C-46 -28 -22 -35 2 -35C26 -35 50 -28 63 -12C46 -22 24 -27 2 -27C-20 -27 -44 -21 -60 -10Z',`url(#${id})`,st())+line('M-50 -18C-36 -29 -16 -32.6 2 -32.6C22 -32.6 40 -29 54 -19.6',w.line,1.1,'opacity=".9"'),tip:[16,-62,.8]};},
 glim(w,l,f){const [id,def]=cloth(w);return {back:def+p('M-14 -28C-21 -16 -19 -2 -13 4C-9 -4 -8 -14 -9 -26Z',l.hair,st(1.3)),
  bangs:p('M-15 -31C-16 -20 -13 -10 -9 -5C-7 -12 -2 -19 7 -24C11 -22 14 -20 16 -18C18 -24 18 -28 17 -32Z',l.hair,st(1.1))+line('M-10 -24C-11 -18 -10 -13 -9 -10M-3 -26C-5 -22 -7 -18 -7 -14',l.hairLit,1.2),
  hat:p('M-18 -28C-22 -46 -10 -58 6 -58C19 -57 23 -42 22 -29C9 -35 -6 -34 -18 -28Z',`url(#${id})`,st())+p('M-6 -56C-24 -64 -46 -56 -54 -38C-60 -24 -56 -10 -50 -2C-50 -16 -46 -30 -34 -38C-28 -42 -20 -42 -17 -38C-18 -46 -14 -52 -6 -56Z',`url(#${id})`,st())+hatch(['M-46 -40C-40 -48 -32 -50 -24 -49','M-49 -32C-44 -39 -38 -43 -31 -44','M14 -52C12 -46 12 -42 13 -38'],w)+line('M-52 -28C-46 -50 -26 -58 -8 -53M-4 -54C8 -58 18 -50 19.6 -38',w.line,1.2,'opacity=".85"')+
   p('M-18.6 -37C-6 -44 10 -43 22 -37L22 -29C9 -35 -6 -34 -18 -28Z',w.cloak[0],st(1.1))+marks(w,-14,18,-34.6,-1.4)+p('M4 -36C18 -37 32 -31 38 -19C28 -26 16 -29 2 -29Z',`url(#${id})`,st())+line('M10 -34C20 -34 28 -30 33 -24.6',w.line,1.1,'opacity=".9"'),tip:[-50,-2,1]};}};
const draw=(w,f)=>{const l=LOOK[w.key],h=HAT[w.key](w,l,f);return p('M-6 -6H8L10 3H-9Z',l.shade)+h.back+face(l,w,f.eyes)+h.bangs+h.hat+tassel(w,h.tip[0],h.tip[1],f,h.tip[2]);};
const P=A.POSES,ov=(k,o)=>({...P[k],...o});
window.HATPOSE={idle:ov('idle',{arms:[[-58,-104],[36,66]],hands:['pinch','grip'],turn:[-158,null]}),run:ov('run',{arms:[[-70,-20],[-20,60]],weapon:-70,hands:['open','grip']}),jump:ov('jump',{hands:['open','grip']}),fall:ov('fall',{hands:['open','grip']}),attack:ov('attack',{hands:['open','grip']}),
 swing:ov('swing',{arms:[[118,150],[-26,4]],hands:['grip','grip'],turn:[104,null],up:14}),heal:ov('heal',{arms:[[24,88],[30,112]],hands:['open','open'],turn:[-24,-150],cup:true}),hurt:ov('hurt',{hands:['open','grip']}),reach:ov('idle',{arms:[[-40,-20],[80,84]],hands:['open','open'],weapon:null,lean:12})};
const who=Object.keys(A.WHO),keep=['draw','heart','arm','key'];
window.drawHat=o=>{const w=A.WHO[o.who];Object.assign(w,{draw,arm,key:o.who,heart:[0,-20]});const r=A.spirit({...o,pose:HATPOSE[o.pose]});keep.forEach(k=>delete w[k]);return r;};
window.HANDS=HAND;window.LOOKS=LOOK;window.threadBit=threadBit;
})();
