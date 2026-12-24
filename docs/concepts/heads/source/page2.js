const A=LanternArt,W=['wick','reed','tallow','glim'];let k=0;
const bg=(w,h)=>{k++;return `<defs><linearGradient id="bg${k}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1b323d"/><stop offset=".72" stop-color="#376169"/><stop offset="1" stop-color="#25444d"/></linearGradient></defs><rect width="${w}" height="${h}" fill="url(#bg${k})"/>`};
const shade=(x,y,r=54)=>`<ellipse cx="${x}" cy="${y}" rx="${r}" ry="${r*.13}" fill="#0b141b" opacity=".45"/>`;
const M=[['wick','idle'],['reed','idle'],['tallow','idle'],['glim','idle'],['reed','attack'],['wick','run']];
const row=kind=>()=>{window.KIND=kind;return M.map(([w,q],i)=>drawFire({who:w,pose:q,x:[72,218,366,522,668,826][i],y:266,scale:.98,glow:.28})).join('');};
const small=()=>['mask','fire','coal','yarn'].map((kd,c)=>{window.KIND=kd;return W.map((w,i)=>drawFire({who:w,pose:'idle',x:34+c*226+i*51,y:c%1?0:112,scale:.36,glow:.2})).join('');}).join('');
const S=[['1. Mask and flame','A dark metal mask with bright edges, made from parts of a clock. The fire burns out from behind it.',900,290,row('mask'),null,1],
 ['2. The flame as it was','No mask: a dark face inside the fire.',900,290,row('fire'),null,1],
 ['3. Dark hair, burning ends','Like coal. The glow creeps down the hair when you are strong and back to the tips when you are hurt.',900,290,row('coal'),null,1],
 ['4. Hair of glowing thread','The same thread as the Tether.',900,290,row('yarn'),null,1],
 ['All four, small','',900,132,small,['1','2','3','4'],0]];
const o=document.getElementById('o');
o.innerHTML=S.map((s,i)=>`<section><h3>${s[0]}</h3>${s[1]?`<p>${s[1]}</p>`:''}<svg viewBox="0 0 ${s[2]} ${s[3]}">${bg(s[2],s[3])}<g id="s${i}">${s[4]()}</g></svg>${s[5]?`<div class="names">${s[5].map(x=>`<span>${x}</span>`).join('')}</div>`:''}</section>`).join('');
if(!matchMedia('(prefers-reduced-motion: reduce)').matches){const seen=new Set(),io=new IntersectionObserver(es=>es.forEach(e=>seen[e.isIntersecting?'add':'delete'](+e.target.dataset.i)));
 S.forEach((s,i)=>{if(s[6]){const v=document.getElementById('s'+i).ownerSVGElement;v.dataset.i=i;io.observe(v);}});
 let last=0;const tick=t=>{if(t-last>45){last=t;window.TIME=t/1000;seen.forEach(i=>{document.getElementById('s'+i).innerHTML=S[i][4]();});}requestAnimationFrame(tick);};requestAnimationFrame(tick);}
