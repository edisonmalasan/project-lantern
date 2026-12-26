// Sunk City screen studies. Same street kit, different blocks and time of day.
// Keep the playable edge at y=752. Nothing here is collision or level data.
import { box, dot, gold, group, ink, line, p, paper } from './step-3/screen.mjs';
import { seeded, r } from '../../design-system/tools/drawn.mjs';

export const repeat = (n, fn) => Array.from({ length:n }, (_,i)=>fn(i)).join('');
export const fade = (a, shapes) => `<g opacity="${a}">${shapes}</g>`;
const rotate = (a, shapes) => `<g transform="rotate(${a})">${shapes}</g>`;
export const wash = (id, ...colours) => `<linearGradient id="${id}" x2="0" y2="1">${colours.map((c,i)=>`<stop offset="${i/(colours.length-1)}" stop-color="${c}"/>`).join('')}</linearGradient>`;
export const halo = (id,c) => `<radialGradient id="${id}"><stop stop-color="${c}"/><stop offset=".36" stop-color="${c}" stop-opacity=".44"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient>`;
export const glow = (x,y,r,a=1,id='firelight') => fade(a,dot(x,y,r,'url(#'+id+')'));
export const star = (x,y,k=1,c=paper) => group(x,y,p('M0 -10Q1 0 8 0Q1 1 0 10Q-1 1 -8 0Q-1 0 0 -10',c),k);

function tower(x,y,night) {
  const stone = night?'#19334d':'#446674', shadow = night?'#10273e':'#2f5162';
  const face = night?'#eaddab':'#ced5bb';
  const dial = dot(0,0,88,shadow)+dot(0,0,80,face,stone,5)+dot(0,0,69,'none',stone,2)
    + repeat(60,i=>rotate(i*6,box(-1.5,-68,3,i%5?5:15,stone)))
    + line('M-38 -17L0 0L29 -46',shadow,6)+dot(0,0,8,shadow);
  return group(x,y,p('M-99 600V-94H99V600',stone)+box(52,-94,47,504,shadow)
    + p('M-120 -92Q-64 -157 -51 -232H51Q66 -154 120 -92Z',shadow)
    + p('M-51 -230V-294H51V-230M-65 -293Q-10 -359 0 -442Q10 -359 65 -293Z',stone)
    + dot(0,-397,8,stone)+line('M0 -383V-473',stone,3)
    + repeat(5,i=>box(-42+18*i,-280,10,41,face,5))
    + repeat(2,i=>group(i?96:-96,-95,p('M-14 222V-32L0 -128L14 -32V222',shadow)+box(-20,-30,40,6,stone)))
    + box(-111,-98,222,9,stone)+box(-112,95,224,13,shadow)+box(-108,114,216,5,shadow)
    + dial + repeat(3,i=>box(-70+i*56,146,28,226,shadow,14)+box(-62+i*56,157,10,107,stone,5)));
}

// Group windows into lit and sleeping houses. The furthest roofs lose all their detail.
function roofs(y,depth,night) {
  const wall = (night ? ['#426782','#284962','#132f44'] : ['#7a9fa4','#517988','#26495a'])[depth];
  let s='';
  for(let x=-60;x<1980;) {
    const w=Math.round(r(39,99)*(1+depth*.3)), h=r(30,152)+Math.cos(x*.006)*47, a=r(.25,.75)*w;
    const top=y-h, peaked=r(0,1)<.48;
    s+=group(x,top,box(0,0,w,450,wall)+box(w*.69,-a*.76,9,a,wall)
      +p(peaked?`M-6 3L${w*.49} ${-a}L${w+7} 3Z`:`M-8 1L10 ${-a*.64}H${w-7}L${w+7} 1Z`,wall)
      +(depth?fade(.25,box(0,2,w,6,ink)+box(w*.76,2,w*.24,300,ink)):'')
      +(depth?repeat(4,j=>repeat(Math.floor(w/23),i=>{
        const on=r(0,1)<(night?.30:.12);
        return fade(on?r(.34,.85):.22,box(10+i*22,18+j*39,8,18,on?'#ffe6a4':ink,4)
          +(on?glow(14+i*22,27+j*39,27,.32):''));
      })):''));
    x+=w-2;
  }
  return s;
}

function bridge(c) {
  return box(-10,495,1950,22,c)+box(-10,488,1950,3,c)
    +repeat(76,i=>box(i*26,472,4,23,c))+box(-5,471,1950,4,c)
    +repeat(9,i=>group(-94+i*260,516,p('M0 0H261V386H243V133C243 -17 18 -17 18 133V386H0Z',c)
      +line('M25 165V134C25 -8 236 -8 236 134V165',c,4)+box(-25,116,50,13,c)));
}

function streetLight(x,y,scale) {
  return group(x,y,
    p('M-22 0L-19 -14H-12L-8 -54L-5 -60V-300H5V-60L8 -54L12 -14H19L22 0Z',ink)
    + line('M-2 -285V-70 M-7 -14L-4 -47','#456068',3)
    + box(-11,-265,22,9,ink)+box(-12,-63,24,12,ink)
    + line('M-55 -302Q0 -277 55 -302M0 -240Q18 -287 46 -295M0 -240Q-18 -287 -46 -295',ink,6)
    + p('M-37 -363Q-3 -375 0 -405Q3 -375 37 -363L24 -305H-24Z',ink)
    + glow(0,-336,160,.32)+glow(0,-336,80,.48)
    + p('M-29 -359H29L20 -309H-20Z','#ffe9af',ink,4)
    + line('M-10 -360L-7 -308M10 -360L7 -308',ink,3)
    + glow(0,-334,45,.66)+dot(0,-403,5,ink),scale);
}

function street() {
  let stones='';
  for(let y=752;y<1080;y+=56) {
    for(let x=y%112?-70:-8;x<1920;) {
      const w=Math.round(r(85,178)),h=r(4,16);
      stones+=group(x,y,p(`M3 8L11 1H${w-9}L${w-1} 8V43L${w-h} 55H9L2 48Z`,r(0,1)>.5?'#203748':'#1c3141')
        +p(`M4 9L12 2H${w-9}L${w-20} ${h}L27 10L16 25L4 29Z`,'#355060')
        +p(`M18 55L50 42L${w-15} 35L${w-2} 17V46L${w-13} 55Z`,'#132435'));
      x+=w;
    }
  }
  return box(0,752,1920,340,ink)+stones
    +repeat(6,i=>group(340*i-50,824,p('M0 280V143A143 143 0 0 1 286 143V280',ink,'#345062',10)
      +line('M9 280V143A134 134 0 0 1 277 143V280','#172a39',13)
      +p('M125 -8H161L153 26H133Z','#405768',ink,3)))
    +box(0,756,1920,324,'url(#below)')
    +line('M0 752H1920',ink,6)+line('M0 755H1920','#a8c9c3',3);
}

function rail(x,n) {
  return group(x,752,box(0,-92,n*50,7,ink)+box(0,-20,n*50,5,ink)
    +repeat(n,i=>group(i*50,0,box(-3,-98,6,98,ink)+p('M-6 -98L0 -115L6 -98Z',ink)
      +line('M0 -46Q25 -54 25 -88Q25 -54 50 -46M25 -88V-18',ink,3)))
    +repeat(2,i=>group(i*n*50,0,box(-10,-118,20,118,ink)+box(-16,-110,32,8,ink)+dot(0,-124,10,ink))));
}

export function city(night) {
  seeded(night?1809:521);
  const far = night?'#284c6d':'#588191', clockX=night?1335:518;
  const light=night?'#9edddc':'#fff4bf';
  const sky=night?['#071326','#173762','#5094ad','#99dacd']:['#193549','#56879e','#bdd7cc','#fff0b9'];
  const defs=`<defs>${wash('citySky',...sky)}${halo('firelight','#ffdf87')}${halo('air',light)}
    ${wash('below','#0b162100','#09131edb','#07101b')}
    <filter id="haze"><feGaussianBlur stdDeviation="2.2"/></filter></defs>`;
  const windows = roofs(531,0,night)+tower(clockX,night?327:364,night)+roofs(679,1,night);
  const near = roofs(862,2,night);
  const leftLight = night ? 1 : .67;
  return defs+box(0,0,1920,810,'url(#citySky)')+glow(974,495,599,.51,'air')
    + (night?repeat(160,()=>fade(r(.16,.8),dot(r(5,1915),r(8,370),r(.6,1.8),paper)))
      +glow(676,256,201,.35,'air')+dot(676,256,52,'#d5eee3')
      +fade(.55,p('M531 276Q573 272 603 273Q628 262 666 268Q711 264 732 273L812 277L622 278Z M612 283L736 282L704 285Z','#92c1ca')):'')
    + `<g filter="url(#haze)">${windows}</g>`
    + bridge(far)+glow(929,672,475,.72,'air')+near
    + glow(892,642,302,.46,'air')
    + fade(.09,p(night?'M465 0H652L1238 752H848Z':'M1434 0H1653L962 752H504Z',light))
    + fade(.06,p(night?'M683 0H725L1442 752H1277Z':'M1321 0H1362L442 752H274Z',light))
    + line(`M-90 115Q168 543 361 ${752-299*leftLight}M-28 66Q185 501 361 ${752-299*leftLight}M1560 452Q1764 497 1988 87M1559 450Q1690 522 1968 192`,ink,4)
    + rail(-33,10)+rail(1412,11)+streetLight(360,752,leftLight)+streetLight(1560,752,1)
    + repeat(66,()=>fade(r(.17,.74),dot(r(30,1880),r(448,740),r(.7,2.4),gold)))
    + street()+repeat(2,i=>glow(i?1560:360,754,124,.16))
    + (night?'':repeat(12,()=>group(r(852,1417),r(153,297),p('M-16 -5Q-4 -4 0 1Q8 -4 17 -3Q4 -1 0 5Z',far),r(.4,.93))));
}
