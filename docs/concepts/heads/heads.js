(function(){
const A=LanternArt,{C,line,path:p,dot,group:g,n,eyes,glow,linear,radial}=A;
const base=JSON.parse(JSON.stringify(A.WHO));
const mk=(k,v)=>{const o={};for(const who in base){const w=A.WHO[who];o[who]={...w,...v[who],kind:k};}return o;};
const ink=C.ink;
// ---------- 1 flame hair
function tongue(bx,by,w,tx,ty,bend,fill){return p(`M${n(bx-w)} ${n(by)}C${n(bx-w*1.25+bend)} ${n(by+(ty-by)*.45)} ${n(tx-w*.35-bend*.4)} ${n(by+(ty-by)*.72)} ${n(tx)} ${n(ty)}C${n(tx+w*.25)} ${n(by+(ty-by)*.66)} ${n(bx+w*1.35+bend)} ${n(by+(ty-by)*.42)} ${n(bx+w)} ${n(by)}Z`,fill);}
const HAIR={
 wick:[[-12,-26,9,-25,-56,-3],[13,-27,8,24,-52,4],[-3,-30,11,-6,-74,-5],[7,-30,9,12,-64,3]],
 reed:[[-10,-29,7,-12,-50,-2],[10,-29,7,13,-48,2],[0,-32,10,3,-104,-9]],
 tallow:[[-13,-22,10,-41,-31,-4],[13,-22,10,41,-31,4],[-8,-28,10,-23,-50,-4],[9,-28,10,24,-49,4],[0,-30,9,1,-49,0]],
 glim:[[9,-28,8,18,-50,4],[-2,-31,11,-24,-62,-2],[-8,-28,11,-46,-48,-5],[-12,-21,9,-52,-25,-7]]};
function flameHair(who){return (w,f)=>{
 const h=f.lit?f.h:.25,t=f.tilt*1.3;
 const [id,def]=linear([[0,w.flame[2]],[.55,w.colour],[1,w.flame[1]]],0,0,0,1),[id2,def2]=linear([[0,w.flame[1],.9],[1,w.flame[0]]],0,0,0,1);
 const T=HAIR[who].map(a=>[a[0],a[1],a[2],a[3]*(.6+.4*h)+t,a[1]+(a[4]-a[1])*h,a[5]]);
 const face='M-17 -20C-18 -34 -9 -41 0 -41C9 -41 18 -34 17 -20C16.4 -9 9 -4 0 -4C-9 -4 -16.4 -9 -17 -20Z';
 return def+def2+p('M-7 -8H7L9 2H-9Z',ink)+g(T.map(a=>tongue(...a,ink)).join(''),'translate(0 -.5)',`stroke="${ink}" stroke-width="4" stroke-linejoin="round"`)+
  p('M-18 -21C-19 -36 -10 -43 0 -43C10 -43 19 -36 18 -21C9 -27 -9 -27 -18 -21Z',`url(#${id})`)+T.map(a=>tongue(...a,`url(#${id})`)).join('')+
  T.map(a=>tongue(a[0],a[1]-3,a[2]*.45,a[0]+(a[3]-a[0])*.72,a[1]+(a[4]-a[1])*.62,a[5]*.7,`url(#${id2})`)).join('')+
  p(face.replace('-41C9 -41','-33C9 -33').replace('-34 -9 -41 0','-30 -9 -33 0').replace('18 -34 17','18 -30 17'),'#141a22',`stroke="${ink}" stroke-width="1.4"`)+
  line('M-15.6 -24C-13 -29.6 -7 -31.8 0 -31.8C7 -31.8 13 -29.6 15.6 -24',w.line,1.1,'opacity=".9"')+
  eyes(f.eyes,2,-18,.92,w.flame[0])+line('M-14 -1C-6 2 6 2 14 -1',w.line,1,'opacity=".6"');};}
// ---------- shared: a light worn at the collar
const brooch=(w,f)=>glow(0,9,26,w.colour,.85*(f.lit?1:.2))+dot(0,9,6.4,ink)+dot(0,9,5,w.flame[2])+dot(0,8.6,3*Math.min(1.25,.4+.6*f.h),w.flame[0]);
// ---------- 2 night animals
const fur=w=>linear([[0,w.cloak[2]],[.6,w.cloak[1]],[1,w.cloak[0]]],0,0,0,1);
const st=`stroke="${ink}" stroke-width="1.7" stroke-linejoin="round"`;
const oval=(k,x,y,s,c)=>k==='soft'||k==='hurt'||k==='fierce'?eyes(k,x,y,s,c):[-6.4,6.4].map(d=>`<ellipse cx="${x+d*s}" cy="${y}" rx="${2.9*s*(k==='wide'?1.25:1)}" ry="${5.2*s*(k==='wide'?1.2:1)}" fill="${c}"/>`).join('');
const ear=(d,inn,w,id)=>p(d,`url(#${id})`,st)+p(inn,w.colour,'opacity=".55"');
const lean=f=>n(-f.tilt*-.9);
const ANIMAL={
 wick(w,f){const [id,def]=fur(w),L=f.tilt; // fox
  return def+g(ear('M-16 -30C-22 -44 -23 -58 -19 -68C-10 -60 -3 -50 -1 -38Z','M-15 -38C-18 -47 -18 -55 -17 -60C-11 -54 -7 -48 -6 -41Z',w,id),`rotate(${n(L)} -9 -34)`)+g(ear('M16 -30C22 -44 23 -58 19 -68C10 -60 3 -50 1 -38Z','M15 -38C18 -47 18 -55 17 -60C11 -54 7 -48 6 -41Z',w,id),`rotate(${n(L)} 9 -34)`)+
  p('M-19 -34C-10 -43 10 -43 19 -34C22 -28 24 -20 31 -12C22 -11 13 -6 4 1C2 2 -2 2 -4 1C-13 -6 -22 -11 -31 -12C-24 -20 -22 -28 -19 -34Z',`url(#${id})`,st)+p('M-31 -12C-22 -14 -13 -13 -7 -9C-3 -7 3 -7 7 -9C13 -13 22 -14 31 -12C22 -11 13 -6 4 1C2 2 -2 2 -4 1C-13 -6 -22 -11 -31 -12Z',w.line,'opacity=".9"')+dot(0,-1,2.7,ink)+oval(f.eyes,0,-21,1.12,w.flame[0])+line('M-16 -35C-9 -40 9 -40 16 -35',w.line,1,'opacity=".7"');},
 reed(w,f){const [id,def]=fur(w),L=f.tilt*1.5; // hare
  return def+g(ear('M-13 -34C-21 -56 -20 -86 -12 -102C-3 -88 -1 -58 -3 -38Z','M-11 -44C-15 -62 -15 -80 -12 -90C-7 -78 -6 -60 -7 -45Z',w,id),`rotate(${n(L-4)} -7 -36)`)+g(ear('M13 -34C21 -54 24 -78 17 -92C7 -82 2 -58 3 -38Z','M11 -44C16 -60 18 -72 16 -80C10 -72 6 -58 7 -45Z',w,id),`rotate(${n(L+8)} 7 -36)`)+
  p('M-15 -34C-8 -41 8 -41 15 -34C20 -26 19 -12 12 -5C6 0 -6 0 -12 -5C-19 -12 -20 -26 -15 -34Z',`url(#${id})`,st)+p('M-9 -9C-5 -13 5 -13 9 -9C8 -3 -8 -3 -9 -9Z',w.line,'opacity=".85"')+p('M-2.4 -11H2.4L0 -8Z',ink)+oval(f.eyes,0,-21,1.08,w.flame[0])+line('M-12 -35C-6 -39 6 -39 12 -35',w.line,1,'opacity=".7"');},
 tallow(w,f){const [id,def]=fur(w); // hedgehog
  let sp='';const N=13;for(let i=0;i<N;i++){const a=(-172+i*(164/(N-1)))*Math.PI/180,x=Math.cos(a),y=Math.sin(a);sp+=`${i?'L':'M'}${n(x*46+f.tilt*.8)} ${n(-14+y*40)}`;if(i<N-1){const b=a+.12;sp+=`L${n(Math.cos(b)*33)} ${n(-14+Math.sin(b)*29)}`;}}
  return def+p(sp+'L26 -4C10 2 -10 2 -26 -4Z',w.cloak[1],st)+p('M-24 -24C-14 -35 14 -35 24 -24C29 -16 26 -7 18 -3C8 1 -8 1 -18 -3C-26 -7 -29 -16 -24 -24Z',`url(#${id})`,st)+[-22,-11,0,11,22].map(x=>line(`M${x} -31L${n(x*1.3)} -42`,w.line,1.1,'opacity=".6"')).join('')+dot(0,-7,3.2,ink)+oval(f.eyes,0,-17,1.18,w.flame[0]);},
 glim(w,f){const [id,def]=fur(w),L=f.tilt; // cat
  return def+g(ear('M-17 -28C-20 -40 -19 -50 -16 -57C-9 -52 -3 -45 -1 -38Z','M-15 -36C-16 -43 -15.6 -48 -14.4 -51C-10 -47 -7 -44 -6 -40Z',w,id),`rotate(${n(L)} -9 -34)`)+g(ear('M17 -28C20 -40 19 -50 16 -57C9 -52 3 -45 1 -38Z','M15 -36C16 -43 15.6 -48 14.4 -51C10 -47 7 -44 6 -40Z',w,id),`rotate(${n(L)} 9 -34)`)+
  p('M-17 -34C-9 -40 9 -40 17 -34C22 -27 22 -13 15 -6C7 0 -7 0 -15 -6C-22 -13 -22 -27 -17 -34Z',`url(#${id})`,st)+p('M-7 -8C-4 -11 4 -11 7 -8C5 -4 -5 -4 -7 -8Z',w.line,'opacity=".8"')+p('M-2.2 -10H2.2L0 -7.6Z',ink)+oval(f.eyes,0,-20,1.12,w.flame[0])+[-1,1].map(s=>line(`M${s*11} -9L${s*25} -11M${s*11} -7L${s*24} -5`,w.line,.8,'opacity=".7"')).join('');}
};
const tails={wick:'M-3 -4C-22 2 -42 -2 -52 -20C-56 -32 -50 -42 -46 -46C-44 -34 -34 -28 -24 -26C-12 -24 -4 -18 0 -10Z',glim:'M-3 -6C-24 4 -46 -4 -50 -30C-53 -52 -40 -66 -28 -62C-20 -58 -22 -48 -30 -50C-38 -50 -40 -34 -34 -24C-28 -14 -14 -14 0 -14Z',reed:'M-4 -6C-14 -4 -22 -8 -21 -15C-19 -22 -8 -20 -2 -14Z'};
const tail=who=>(w,f)=>{if(!tails[who])return '';const [id,def]=linear([[0,w.flame[1]],[.3,w.colour],[.62,w.cloak[2]],[1,w.cloak[1]]],0,0,1,1);const tip={wick:[-47,-38],glim:[-28,-56],reed:[-17,-13]}[who];return def+glow(tip[0],tip[1],who==='reed'?20:34,w.colour,.6)+p(tails[who],`url(#${id})`,st);};
// ---------- 3 wind-up toys
const brass=w=>linear([[0,'#f3d79a'],[.45,'#b98a45'],[1,'#5b3b1c']],.2,0,.8,1);
const key=(x,y,turn,w)=>g(line('M0 0L-15 0',ink,5.4)+line('M0 0L-15 0','#c79a55',2.4)+g(p('M-15 0C-19 -13 -33 -14 -34 -5C-34 0 -34 0 -34 5C-33 14 -19 13 -15 0Z','#c79a55',st)+dot(-26,-6.4,3,ink)+dot(-26,6.4,3,ink),`translate(-15 0) scale(1 ${n(turn)}) translate(15 0)`),`translate(${x} ${y})`);
const TOY={
 cap:{wick:w=>p('M-19 -33C-18 -46 -8 -52 0 -52C8 -52 18 -46 19 -33C8 -37 -8 -37 -19 -33Z',w.cloak[2],st)+dot(0,-54,4.6,w.colour,st)+line('M-15 -38C-6 -41 6 -41 15 -38',w.line,1.4),
  reed:w=>p('M-14 -34L-17 -80C-8 -85 8 -85 17 -80L14 -34C5 -37 -5 -37 -14 -34Z',w.cloak[2],st)+p('M-19 -33C-8 -39 8 -39 19 -33L24 -28C9 -34 -9 -34 -19 -30Z',ink)+line('M-14.6 -42C-5 -45 5 -45 14.6 -42M-16.4 -75C-6 -79 6 -79 16.4 -75',w.line,1.6)+p('M0 -56L4 -62L0 -68L-4 -62Z',w.line)+p('M-3 -83C-8 -94 0 -104 5 -108C9 -98 8 -90 3 -83Z',w.colour,st),
  tallow:w=>p('M-44 -26C-32 -33 -26 -47 0 -48C26 -47 32 -33 44 -26C24 -32 -24 -32 -44 -26Z',w.cloak[2],st)+dot(0,-50,3.6,w.line,st)+line('M-33 -31C-20 -37 20 -37 33 -31',w.line,1.4),
  glim:w=>p('M-19 -31C-20 -48 -8 -60 10 -62C26 -63 38 -54 41 -40C32 -48 24 -48 19 -42C18 -39 19 -36 19 -32C8 -37 -8 -37 -19 -31Z',w.cloak[2],st)+dot(41,-37,5,w.colour,st)+line('M-15 -37C-6 -40 6 -40 15 -37M-12 -46C-4 -54 6 -57 16 -57',w.line,1.3)},
 shape:{wick:'M-20 -21C-20 -33 -11 -40 0 -40C11 -40 20 -33 20 -21C20 -9 11 -2 0 -2C-11 -2 -20 -9 -20 -21Z',reed:'M-15 -36H15L13 -8C8 -1 -8 -1 -13 -8Z',tallow:'M-27 -18C-27 -29 -14 -33 0 -33C14 -33 27 -29 27 -18C27 -7 14 -2 0 -2C-14 -2 -27 -7 -27 -18Z',glim:'M-18 -22C-18 -34 -9 -39 0 -39C9 -39 18 -34 18 -22C18 -10 8 -2 0 -1C-8 -2 -18 -10 -18 -22Z'},
 at:{wick:-19,reed:-20,tallow:-17,glim:-20}};
const toy=who=>(w,f)=>{const [id,def]=brass(w),y=TOY.at[who],sx=who==='tallow'?1.25:1,k=x=>x*sx;
 const slot=(kind)=>{const s={open:[3.4,6,0],wide:[4.2,7,0],fierce:[3.4,5,24],hurt:[4.4,1.6,-18],soft:[4.4,1.6,0]}[kind]||[3.4,6,0];return [-1,1].map(d=>`<g transform="translate(${k(d*8)} ${y}) rotate(${-d*s[2]})"><rect x="${-s[0]-1.8}" y="${-s[1]-1.8}" width="${2*s[0]+3.6}" height="${2*s[1]+3.6}" rx="${s[0]+1.6}" fill="${ink}"/><rect x="${-s[0]}" y="${-s[1]}" width="${2*s[0]}" height="${2*s[1]}" rx="${Math.min(s[0],s[1])}" fill="${w.flame[1]}"/></g>`).join('');};
 return def+p('M-7 -6H7L9 2H-9Z',ink)+p(TOY.shape[who],`url(#${id})`,st)+line(`M${k(-4)} -7.4C${k(-2)} -6 ${k(2)} -6 ${k(4)} -7.4`,ink,1.4)+dot(k(-12.5),y+8.4,2.6,w.colour,'opacity=".55"')+dot(k(12.5),y+8.4,2.6,w.colour,'opacity=".55"')+line(`M0 ${y-9}V-4`,ink,.8,'opacity=".3"')+slot(f.eyes)+TOY.cap[who](w)+brooch(w,f);};
const toyKey=(w,f)=>key(-9,-26,Math.max(.25,Math.min(1,f.h)),w);
// ---------- 4 hooded
const HOOD={
 wick:{out:'M-21 0C-27 -14 -25 -34 -13 -46C-10 -56 -4 -60 2 -58C0 -53 4 -49 11 -46C24 -35 27 -14 21 0C10 6 -10 6 -21 0Z',in:'M-13 -4C-17 -16 -14 -33 2 -35C17 -33 20 -16 15 -4C8 0 -6 0 -13 -4Z',e:[2,-17,1]},
 reed:{out:'M-17 0C-22 -20 -16 -42 -5 -66C-2 -78 2 -92 8 -104C9 -90 11 -74 13 -62C20 -42 22 -18 17 0C8 5 -8 5 -17 0Z',in:'M-10 -4C-14 -18 -10 -36 3 -40C15 -36 17 -18 13 -4C7 0 -5 0 -10 -4Z',e:[2,-19,.86]},
 tallow:{out:'M-50 -18C-34 -30 -20 -46 0 -48C20 -46 34 -30 50 -18C36 -20 28 -18 25 -4C12 4 -12 4 -25 -4C-28 -18 -36 -20 -50 -18Z',in:'M-19 -4C-23 -14 -18 -23 0 -24C18 -23 23 -14 19 -4C8 0 -8 0 -19 -4Z',e:[0,-11,.98]},
 glim:{out:'M-18 0C-24 -14 -24 -34 -12 -46C-18 -52 -30 -52 -40 -44C-50 -36 -52 -22 -48 -10C-58 -22 -60 -44 -46 -56C-32 -68 -8 -66 6 -54C20 -46 26 -18 19 0C8 5 -8 5 -18 0Z',in:'M-11 -4C-15 -17 -12 -33 3 -36C17 -33 19 -17 14 -4C7 0 -5 0 -11 -4Z',e:[2,-18,.94]}};
const hood=who=>(w,f)=>{const q=HOOD[who],[id,def]=linear([[0,w.cloak[2]],[.5,w.cloak[1]],[1,w.cloak[0]]],.3,0,.7,1);
 return def+p(q.out,`url(#${id})`,st)+p(q.in,'#0a0d13',`stroke="${w.line}" stroke-width="1.5"`)+eyes(f.eyes,...q.e,w.flame[0])+(who==='glim'?glow(-48,-12,20,w.colour,.7)+dot(-48,-11,3.6,w.flame[1],st):'')+brooch(w,f);};
const each=fn=>Object.fromEntries(Object.keys(base).map(w=>[w,fn(w)]));
window.IDEAS={
 hair:each(w=>({draw:flameHair(w),heart:[0,-42]})),
 animal:each(w=>({draw:(a,f)=>ANIMAL[w](a,f)+brooch(a,f),behind:tail(w),heart:[0,9]})),
 toy:each(w=>({draw:toy(w),behind:toyKey,heart:[0,9]})),
 hood:each(w=>({draw:hood(w),heart:[0,9]}))};
window.drawAs=(idea,o)=>{const w=A.WHO[o.who],k=['draw','behind','heart'];k.forEach(x=>delete w[x]);if(idea)Object.assign(w,IDEAS[idea][o.who]);const r=A.spirit(o);k.forEach(x=>delete w[x]);return r;};
})();
