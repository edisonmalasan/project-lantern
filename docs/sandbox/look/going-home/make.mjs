// node docs/sandbox/look/going-home/make.mjs [--check | --only=full,low]
import { dirname } from 'node:path';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { delivery, scene } from '../street-hud.mjs';
import { city, glow, halo, star } from '../city.mjs';
import { box, dot, draw, gold, group, ink, label, line, p, paper, rule } from '../step-3/screen.mjs';
import { mirror, pointer, prompt, ring, sign, traveller } from './parts.mjs';
import { alcove } from './bed.mjs';

function hold({type,night,hurt,key,time},base=scene(2,night,{type,hurt})) {
  return base+traveller(0,960)+pointer(535)
    +ring(time)+prompt(hurt?'low':'full',type,key);
}

function watching({type,night},base=scene(3,night,{type})) {
  // Same positions, the sky behind the marks changes. Both travellers are on the same PC's view.
  const air = night ? glow(744,535,411,.92,'shade')+glow(1176,535,411,.92,'shade')
    : glow(795,533,305,.79,'air')+glow(1133,533,305,.79,'air');
  return base+air+traveller(0,960,true)+pointer()
    +traveller(1,718)+sign(718,565,'lamp')+traveller(2,1202,true)+sign(1202,636,'bed');
}

// On a comparison sheet each pane is a crop at play size. No shrinking to fit.
const cut = (x,y,top,height,body) =>
  `<svg x="${x}" y="${y}" width="960" height="${height}" viewBox="480 ${top} 960 ${height}">${body}</svg>`;
const backdrop = night => '<defs>'+halo('shade','#06121e')+'<g id="backdrop">'+city(night)+'</g></defs>';
const street = '<use href="#backdrop"/>';
function grey({type}) {
  return backdrop(true)+'<g style="filter:grayscale(1)">'
    +cut(0,0,433,376,watching({type,night:false},street))
    +cut(960,0,433,376,watching({type,night:true},street))
    +cut(0,376,376,704,hold({type,time:.06,key:'Y'},street))
    +cut(960,376,376,704,hold({type,time:3,key:'F',hurt:true},street))
    +box(0,372,1920,8,ink)+box(956,0,8,1080,ink)+'</g>';
}

// Six individual help lines on one sheet. Put each crop on the same quiet ground.
function refusals({type}) {
  const samples = ['fight','hit','letter','ghost','heal','changed'];
  return samples.map((id,i)=>group(i%2*960-480,Math.floor(i/2)*360-818,prompt(id,type))).join('')
    +rule(116,360,1688)+rule(116,720,1688)
    +p('M960 54Q958 540 960 1026Q962 540 960 54','#709499');
}

function rest({type}) {
  return scene(2,true,{type})+alcove()+traveller(0,960,true)+pointer()+prompt('rest',type,'up');
}

function letter({type}) {
  const sheet = readFileSync(new URL('../../words-step-2.md',import.meta.url),'utf8');
  const words = key=>sheet.split('| `'+key+'` | ')[1].split(' |')[0];
  return delivery(words,{type,refusal:prompt('letter',type)});
}

function latchkey(type) {
  const key = dot(0,-29,20,'none',gold,7)+dot(0,-29,10,'none',paper,2)
    +line('M0 -9V46M0 23H17V33M0 43H16',gold,8)+star(0,-29,.82,paper)
    +line('M-8 3H8',paper,4);
  const copy = ['Going home takes you to your bed.', 'If you cannot use it, you return to your last lamp.'];
  if (type>1) copy.splice(1,1,'If you cannot use it, you return','to your last lamp.');
  return group(960,149,
    mirror(rule(203,-9,208)+star(200,-9,.7,gold))
    +label(0,7,'Latchkey',360,38*type,gold,'middle',true)
    +group(0,-89,'<g transform="rotate(-38)">'+key+'</g>',.88)
    +copy.map((s,i)=>label(0,77+i*40*type,s,820,30*type,paper,'middle')).join(''));
}

function destinations({type}) {
  const preview = (id,key,time)=>street+traveller(0,960)+pointer(535)+ring(time)
    +prompt(id,type,key,id==='bed'?'bed':'lamp');
  return backdrop(false)+latchkey(type)
    +cut(0,400,400,680,preview('bed','F',1.65))
    +cut(960,400,400,680,preview('fallback','Y',1.65))
    +box(956,400,8,680,ink);
}

function actions({type}) {
  const bed = street+alcove()+traveller(0,960,true)+pointer();
  const pending = street+traveller(0,960)+pointer(535)+ring(.15);
  return backdrop(true)+cut(0,0,540,540,bed+prompt('rest',type,'E'))
    +cut(960,0,540,540,bed+prompt('mine',type))
    +cut(0,540,540,540,pending+prompt('keyFull',type,'F'))
    +cut(960,540,540,540,pending+prompt('keyLow',type,'Y'))
    +box(956,0,8,1080,ink)+box(0,536,1920,8,ink);
}

const examples = [
  ['full',1920,hold,{key:'F',time:.81}],
  ['low',1280,hold,{key:'Y',time:2.22,hurt:true,night:true,type:1.5}],
  ['friends-day',1280,watching,{}],
  ['friends-night',1280,watching,{night:true,type:1.5}],
  ['grey',1280,grey,{type:1.5}],
  ['refusals',1280,refusals,{type:1.5}],
  ['letter',1280,letter,{type:1.5}],
  ['rest',1280,rest,{type:1.5}],
  ['choice',1920,destinations,{type:1.5}],
  ['actions',1280,actions,{type:1.5}]
];

const pictures = [];
for (const [name,width,paint,options] of examples) {
  for (const type of process.argv.includes('--check')?[1,1.25,1.5]:[options.type??1]) {
    pictures.push([name,width,'<style>text{font-family:"Segoe UI",sans-serif}</style>'+paint({...options,type})]);
  }
}
draw(pictures,dirname(fileURLToPath(import.meta.url)));
