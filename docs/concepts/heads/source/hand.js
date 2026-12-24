// ---------------------------------------------------------------- simple hands: one small pointed shape, no fingers
const PALM='M-4.4 -3C-1.6 -6 5.4 -5.6 11.4 .8C6.4 4.8 -1 6 -4.4 3Z',THUMB='M-1.6 2C2.6 3 5.4 5.4 6.6 9.6C2 9.2 -2.4 6.4 -4 2.6Z';
const HAND={
 open:l=>p(THUMB,l.skin,st(1.5))+p(PALM,l.skin,st(1.5))+line('M-1 -2C3 -3 5.6 -2.4 8 -.4',l.hot,1.3),
 pinch:l=>p('M-2.6 2.4C-.6 7.6 6.6 8 11 1.4C7 3 2.4 2 -1 -.4Z',l.skin,st(1.5))+p(PALM,l.skin,st(1.5))+line('M-1 -2C3 -3 5.6 -2.4 8 -.4',l.hot,1.3),
 grip:l=>p('M-6 -3.4C-3.6 -7 3.8 -7 6 -3.4C7.4 -.4 6.6 4.4 3.4 6C.6 7 -3.4 6.6 -5.4 4.4C-7.2 2 -7.2 -1.2 -6 -3.4Z',l.skin,st(1.5))+line('M-3.4 -3.4C-1 -5 1.8 -5 3.6 -3.2',l.hot,1.3)+line('M-4.6 2.8C-1.6 4 1.6 3.6 4 1.6',l.shade,1.2)};
const threadC='#e8fbff';
function threadBit(w,d){return (window.FLAT?'':line(d,w.colour,4.4,'opacity=".28"'))+line(d,threadC,1.5);}
// A slim dark arm that turns to fire towards the hand.
function arm(w,s,e,h,ang,which,b){const l=LOOK[w.key],kind=b.hands?b.hands[which]:'open',deg=Math.atan2(h[1]-e[1],h[0]-e[0])*180/Math.PI,id=A.uid('a');
 const def=`<linearGradient id="${id}" gradientUnits="userSpaceOnUse" x1="${n(e[0])}" y1="${n(e[1])}" x2="${n(h[0])}" y2="${n(h[1])}"><stop offset=".1" stop-color="#10151f"/><stop offset=".62" stop-color="${l.shade}"/><stop offset="1" stop-color="${l.skin}"/></linearGradient>`;
 const seg=(a,c,k,q)=>line(`M${n(a[0])} ${n(a[1])}L${n(c[0])} ${n(c[1])}`,k,q);
 const limbs=def+seg(s,e,ink,7)+seg(e,h,ink,6.8)+seg(s,e,'#10151f',4.6)+seg(e,h,`url(#${id})`,4)+line(`M${n(s[0]+1)} ${n(s[1]-1.4)}L${n(e[0]+.6)} ${n(e[1]-1.4)}`,w.line,.9,'opacity=".5"');
 let turn=deg,extra='';
 if(kind==='grip')turn=which===1&&b.weapon!=null?90-b.weapon:deg+90;
 if(b.turn&&b.turn[which]!=null)turn=b.turn[which];
 if(kind==='pinch')extra=threadBit(w,'M11 1C21 -9 27 5 19 9C10 13 7 24 16 29C22 32 26 27 24 23')+dot(11.4,1,1.8,'#fff');
 if(b.up&&which===0)extra=g(threadBit(w,'M0 0L0 -74'),`rotate(${n(-turn+b.up)})`);
 const cup=b.cup&&which===1?glow(h[0]+2,h[1]-8,26,w.colour,.95)+dot(h[0]+2,h[1]-8,4.6,'#fff'):'';
 return limbs+glow(h[0],h[1],19,w.colour,.75)+cup+g((b.up&&which===0?extra:'')+HAND[kind](l)+(kind==='pinch'?extra:''),`translate(${n(h[0])} ${n(h[1])}) rotate(${n(turn)})`);}
