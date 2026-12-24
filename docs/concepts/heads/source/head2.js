// ---------------------------------------------------------------- living flame heads
// A lock of fire: a spine that bends, wide low down and sharp at the tip. The wave runs along it with the time.
const DEEP={wick:'#a66a1c',reed:'#1f7f68',tallow:'#a8946a',glim:'#2f54c8'};
const T=()=>window.TIME||0;
function lock(f,[x,y,a,L,W,curl,ph],k=1,m=1){const N=11,h=f.lit?f.h:.2,len=L*(.3+.7*h)*m,wind=f.tilt*2.7,P=[];let px=x,py=y;
 for(let i=0;i<=N;i++){const u=i/N,down=Math.abs(a)>115?.25:1,q=(a+curl*u+(wind*u+ (9+5*u)*Math.sin(u*4.6-T()*6+ph)*u)*down)*Math.PI/180;P.push([px,py,q,W*k*Math.pow(1-u,.8)*(1+.62*Math.sin(Math.PI*Math.min(1,u*1.25)))*(.75+.25*h)]);px+=Math.sin(q)*len/N;py-=Math.cos(q)*len/N;}
 const side=s=>P.map(([X,Y,q,w])=>[X+Math.cos(q)*w*s,Y+Math.sin(q)*w*s]),l=side(-1),r=side(1).reverse(),e=v=>`${n(v[0])} ${n(v[1])}`,mid=(A,B)=>[(A[0]+B[0])/2,(A[1]+B[1])/2];
 const run=S=>S.slice(1,-1).map((v,i)=>`Q${e(v)} ${e(i===S.length-3?S[S.length-1]:mid(v,S[i+2]))}`).join('');
 return {d:`M${e(l[0])}${run(l)}L${e(r[0])}${run(r)}Z`,from:P[0],to:P[N],P};}
function along(q,stops){const id=A.uid('f');return [id,`<linearGradient id="${id}" gradientUnits="userSpaceOnUse" x1="${n(q.from[0])}" y1="${n(q.from[1])}" x2="${n(q.to[0])}" y2="${n(q.to[1])}">${stops.map(s=>`<stop offset="${s[0]}" stop-color="${s[1]}" stop-opacity="${s[2]??1}"/>`).join('')}</linearGradient>`];}
function fire(w,f,list){const Q=list.map(a=>lock(f,a)),deep=DEEP[w.key];
 return Q.map(q=>p(q.d,ink,`stroke="${ink}" stroke-width="3.4" stroke-linejoin="round"`)).join('')+Q.map((q,i)=>{const a=list[i],[id,def]=along(q,[[0,w.flame[1]],[.3,w.colour],[.68,w.key==='tallow'?'#d8c69a':w.flame[2]],[1,deep]]),inn=lock(f,a,.42,.66),[id2,def2]=along(inn,[[0,'#ffffff'],[.5,w.flame[0],.95],[1,w.flame[1],.5]]);
  return def+def2+p(q.d,`url(#${id})`,`stroke="${deep}" stroke-width=".9" stroke-linejoin="round"`)+p(inn.d,`url(#${id2})`);}).join('');}
// Dark hair whose ends burn.
function coal(w,f,list){const Q=list.map(a=>lock(f,a)),h=f.lit?f.h:0,m=Math.max(.3,.78-.36*h);
 return Q.map(q=>p(q.d,ink,`stroke="${ink}" stroke-width="3.4" stroke-linejoin="round"`)).join('')+Q.map(q=>{const [id,def]=along(q,[[0,'#0c1018'],[m*.55,w.cloak[0]],[m*.85,DEEP[w.key]],[Math.min(.97,m+.14),w.colour],[1,'#ffffff']]);
  const mid=q.P.slice(1,8).map((v,i)=>`${i?'L':'M'}${n(v[0]-Math.cos(v[2])*v[3]*.45)} ${n(v[1]-Math.sin(v[2])*v[3]*.45)}`).join('');
  return def+p(q.d,`url(#${id})`,`stroke="${w.line}" stroke-width=".9" stroke-linejoin="round" stroke-opacity=".75"`)+line(mid,w.line,.9,'opacity=".45"')+glow(q.to[0],q.to[1],13,w.colour,.6);}).join('');}
// Hair of glowing thread, the same thread as the Tether.
function yarn(w,f,list){const L=[];list.forEach(a=>{const c=a[4];(c>7?[-1.5,-.5,.5,1.5]:[-.9,0,.9]).forEach((o,i)=>L.push([a[0]+o*c*.42,a[1],a[2]+o*7,a[3]*(1.12-.09*Math.abs(o)-.05*i),c,a[5]*(1.25+.18*o),a[6]+o*.5]));});
 const D=L.map(a=>{const P=lock(f,a).P;return P.map((v,i)=>i===0?`M${n(v[0])} ${n(v[1])}`:i===P.length-1?`L${n(v[0])} ${n(v[1])}`:`Q${n(v[0])} ${n(v[1])} ${n((v[0]+P[i+1][0])/2)} ${n((v[1]+P[i+1][1])/2)}`).join('');});
 const E=L.map(a=>lock(f,a).to);
 return D.map(d=>line(d,ink,6)).join('')+D.map((d,i)=>line(d,i%3?w.colour:DEEP[w.key],3.3)+line(d,i%3===1?'#ffffff':w.flame[1],1.1,'opacity=".9"')).join('')+E.map((e,i)=>i%3===1?dot(e[0],e[1],2.5,w.flame[0],st(1)):'').join('');}
// Masks from the parts of a clock: metal in the player's own colour, never pale and never horned.
const METAL={wick:['#ffd98a','#8a5a22','#3a2412','#1a100a'],reed:['#a8f0d4','#2c7565','#12382f','#081a17'],tallow:['#f6ead0','#7d7260','#38332c','#191715'],glim:['#b9ccff','#3f5cb8','#1a2a60','#0b1230']};
const MASK={
 wick:{d:'M-16 -24C-16 -35 -6 -40 3 -40C12 -40 19 -34 18.6 -24C18 -13 11 -5 3 3C-5 -5 -15 -13 -16 -24Z',in:c=>[-60,-36,-12,12,36,60].map(a=>{const t=a*Math.PI/180;return line(`M${n(2+Math.sin(t)*13)} ${n(-23-Math.cos(t)*12)}L${n(2+Math.sin(t)*16)} ${n(-23-Math.cos(t)*15.4)}`,c,a%60?1.1:1.8);}).join('')+line('M3 -8V0',c,1.2)},
 reed:{d:'M-13 -27C-12 -38 -4 -46 3 -58C9 -46 16 -38 16.6 -27C17 -14 10 0 3 14C-4 0 -13 -14 -13 -27Z',in:c=>line('M3 -52V-26M3 -6V8',c,1.3)+line('M-4 -38L3 -32L10 -38',c,1.3)},
 tallow:{d:'M-21 -26L-15 -29L-14 -36L-6 -35L2 -41L10 -35L18 -36L19 -29L26 -26L22 -17C20 -7 11 -1 2 3C-7 -1 -15 -7 -17 -17Z',in:c=>line('M-12 -28C-6 -32 10 -32 17 -28',c,1.4)+line('M2 -32V-25M-13 -10L-9 -7M17 -10L13 -7',c,1.4)},
 glim:{d:'M-16 -12C-26 -16 -34 -26 -37 -39C-28 -33 -20 -35 -12 -37C2 -42 18 -36 19 -23C19 -16 17 -10 13 -5C11 -10 7 -11 3 -7C-1 -11 -8 -14 -16 -12Z',in:c=>line('M-31 -33C-22 -28 -12 -32 -4 -34C6 -36 13 -32 15 -26',c,1.3)}};
function mask(w,f){const m=MASK[w.key],M=METAL[w.key],[id,def]=linear([[0,M[1]],[.4,M[2]],[1,M[3]]],.2,0,.75,1),hole=(x,s)=>g(p(EYE,'#05070c',`stroke="${M[0]}" stroke-width=".6" stroke-opacity=".55"`),`translate(${x} -15) scale(${s*1.7} 1.5)`);
 return def+p('M-10 -16C-8 -6 -2 -1 3 0C9 -1 13 -6 15 -16Z','#0c1018',st(1.2))+p(m.d,`url(#${id})`,st(2))+g(p(m.d,'none',`stroke="${M[0]}" stroke-width="1.5" stroke-linejoin="round"`),'translate(.2 -1.3) scale(.93)')+m.in(M[0])+hole(-3.6,-1)+hole(9.6,1)+gaze(w,f.eyes);}
function sparks(w,f,a,count){if(!f.lit||f.h<.35)return '';const q=lock(f,a),[x,y,d]=q.to;let o='';for(let i=0;i<count;i++){const u=((T()*.55+i/count)%1),r=(3.6-i*.35)*(1-u*.75),X=x+Math.sin(d+.3*Math.sin(i*2+T()*2))*(5+u*26)+Math.sin(i*2.4)*5,Y=y-Math.abs(Math.cos(d))*(4+u*26)-u*5;
  o+=g(p(`M0 ${n(r*1.2)}C${n(-r*1.3)} ${n(r)} ${n(-r)} ${n(-r*.6)} ${n(r*.3)} ${n(-r*2.2)}C${n(r*.5)} ${n(-r*.7)} ${n(r*1.4)} ${n(r*.9)} 0 ${n(r*1.2)}Z`,i%2?w.flame[1]:w.colour,`stroke="${ink}" stroke-width="1"`),`translate(${n(X)} ${n(Y)}) rotate(${n(f.tilt*1.6)})`);}return o;}
// x, y, direction (0 is up, + is right), length, width, bend, phase
const MANE={
 wick:{back:[[-10,-15,-112,27,6,62,0],[13,-26,40,30,6.5,-52,1],[-11,-21,-84,43,8,62,2],[7,-31,14,47,9,-34,3],[-9,-28,-58,57,9.5,58,4],[-1,-32,-26,66,11,38,5]],front:[[12,-34,-104,33,5.6,-62,1.5],[11,-34,112,17,4.4,48,0]],spark:4},
 reed:{back:[[-12,-24,-158,46,4.6,-12,0],[14,-24,158,40,4.4,14,1],[-10,-24,-34,50,7,44,2],[11,-24,30,46,6.6,-46,3],[-5,-30,-16,82,8.5,28,4],[4,-31,5,98,11.5,-16,5]],front:[[3,-36,-112,24,4.6,-58,2],[3,-36,112,21,4.4,58,1]],spark:5},
 tallow:{back:[[-14,-7,-128,29,6.6,34,0],[17,-7,112,29,6.6,34,1],[-16,-14,-100,35,8,36,2],[19,-14,82,34,8,34,3],[-14,-22,-72,37,8.6,36,4],[17,-22,54,35,8.4,32,5],[-8,-28,-42,35,9,36,6],[10,-28,26,34,9,30,1],[1,-30,-12,36,9.4,34,2]],front:[[4,-34,-100,20,5,-60,0],[4,-34,96,17,4.8,62,2]],spark:4},
 glim:{back:[[11,-27,34,25,6,-60,1],[5,-31,0,36,8.6,-62,2],[-10,-18,-104,46,7,18,3],[-10,-24,-84,70,9,-16,4],[-5,-31,-40,98,11.5,-86,5]],front:[[12,-35,-108,40,7.4,-58,1]],spark:5}};
const EYE='M-3 .6C-3 -3 -1.2 -5.6 1.4 -8.4C2.8 -5 3.5 -2.4 3.3 .8C3.1 4 1.8 5.6 0 5.6C-1.9 5.6 -3 3.8 -3 .6Z';
function gaze(w,k){const c=w.flame[0],y=-15,ey=(x,s,rot,sx,sy)=>g(p(EYE,c),`translate(${x} ${y}) rotate(${rot}) scale(${s*sx} ${sy})`);
 const halo=glow(-3.6,y,11,w.colour,.75)+glow(9.6,y,10,w.colour,.75);
 if(k==='soft')return halo+[-3.6,9.4].map(x=>line(`M${x-4} -14.6C${x-2} -11.6 ${x+2} -11.6 ${x+4} -14.6`,c,2.3)).join('');
 if(k==='hurt')return halo+line('M-7.4 -19L-1.4 -15L-7.4 -11.4M13.4 -19L7.6 -15L13.4 -11.4',c,2.3);
 if(k==='wide')return halo+ey(-3.8,-1,0,1.12,1.2)+ey(9.8,1,0,1.05,1.2);
 if(k==='fierce')return halo+ey(-3.8,-1,-34,1.2,.84)+ey(9.8,1,34,1.12,.84)+line('M14 -20C18 -24 21 -25 25 -25.4',w.colour,1.7,'opacity=".9"');
 return halo+ey(-3.6,-1,0,1,1)+ey(9.6,1,0,.94,1);}
const MARK={wick:c=>line('M-8.4 -8.4L-5.2 -5.6',c,1.5)+line('M12.8 -8.4L10.4 -5.8',c,1.5),reed:c=>line('M-4.4 -7.4V-4.4M9.4 -7.4V-4.6M2.8 -26V-22',c,1.4),tallow:c=>[-7.4,-3.6,9.4,12.8].map((x,i)=>dot(x,i%3?-6.4:-8,1.1,c)).join(''),glim:c=>line('M10.6 -5.4C13 -6 14 -8 13.6 -10',c,1.5)};
const draw=(w,f)=>{const K=window.KIND||'fire',M=MANE[w.key],hair=K==='coal'?coal:K==='yarn'?yarn:fire,[id,def]=linear([[0,'#05070c'],[.6,'#10151f'],[1,DEEP[w.key]]],0,0,0,1.25),big=M.back[M.back.length-1];
 return p('M-7 -8H9L10 3H-9Z',ink)+(K==='yarn'?'':sparks(w,f,w.key==='tallow'?M.back[8]:big,M.spark))+hair(w,f,M.back)+(K==='mask'?mask(w,f):''+
  p('M-15 -20C-17 -33 -8 -39 2 -39C13 -39 20 -32 18 -20C16 -10 10 -3 2.6 -2C-6 -3 -13 -10 -15 -20Z',K==='coal'?'#0c1018':w.flame[1],`stroke="${w.colour}" stroke-width="1"`)+
  def+p('M-13.4 -24C-14.8 -13 -8.4 -4.6 2.8 .4C13.2 -4.6 18 -13 16.4 -24C12 -33 -8 -33 -13.4 -24Z',`url(#${id})`,st(1.3))+line('M-12 -13C-9.6 -7.6 -4 -3.2 2.8 -.8C9.6 -3.2 13.8 -7.6 15.4 -13',w.colour,1.1,'opacity=".9"')+
  gaze(w,f.eyes)+MARK[w.key](w.colour)+hair(w,f,M.front));};
const P=A.POSES,ov=(k,o)=>({...P[k],...o});
window.FIREPOSE={idle:ov('idle',{arms:[[-52,-100],[36,66]],hands:['pinch','grip'],turn:[-166,null]}),run:ov('run',{arms:[[-70,-20],[-20,60]],weapon:-70,hands:['open','grip']}),attack:ov('attack',{hands:['open','grip']}),
 swing:ov('swing',{arms:[[104,140],[-26,4]],hands:['grip','grip'],turn:[104,null],up:14}),heal:ov('heal',{arms:[[24,88],[30,112]],hands:['open','open'],turn:[-30,-140],cup:true}),hurt:ov('hurt',{hands:['open','grip']}),reach:ov('idle',{arms:[[-40,-20],[80,84]],hands:['open','open'],weapon:null,lean:12})};
const keep=['draw','heart','arm','key'];
window.drawFire=o=>{const w=A.WHO[o.who];Object.assign(w,{draw,arm,key:o.who,heart:[0,-34]});const r=A.spirit({...o,time:T(),pose:FIREPOSE[o.pose]});keep.forEach(k=>delete w[k]);return r;};
window.HANDS=HAND;window.LOOKS=LOOK;window.threadBit=threadBit;
})();
