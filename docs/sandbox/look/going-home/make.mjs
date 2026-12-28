// node docs/sandbox/look/going-home/make.mjs [--check | --only=full,low]
import { dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
import { scene } from '../street-hud.mjs';
import { city, glow, halo } from '../city.mjs';
import { box, draw, ink } from '../step-3/screen.mjs';
import { pointer, prompt, ring, sign, traveller } from './parts.mjs';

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

const examples = [
  ['full',1920,hold,{key:'F',time:.81}],
  ['low',1280,hold,{key:'Y',time:2.22,hurt:true,night:true,type:1.5}],
  ['friends-day',1280,watching,{}],
  ['friends-night',1280,watching,{night:true,type:1.5}],
  ['grey',1280,grey,{type:1.5}]
];

const pictures = [];
for (const [name,width,paint,options] of examples) {
  for (const type of process.argv.includes('--check')?[1,1.25,1.5]:[options.type??1]) {
    pictures.push([name,width,'<style>text{font-family:"Segoe UI",sans-serif}</style>'+paint({...options,type})]);
  }
}
draw(pictures,dirname(fileURLToPath(import.meta.url)));
