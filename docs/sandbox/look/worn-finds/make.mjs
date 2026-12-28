// node docs/sandbox/look/worn-finds/make.mjs [--only=list-bright,list-dim,cards] [--check]
import { dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
import { draw } from '../step-3/screen.mjs';
import { friend, list, samples } from './gear.mjs';
import { crowd, crossing } from './eyes.mjs';
import { clean } from './mobs.mjs';

const frames = [
  ['list-bright',list,{}],
  ['list-friend',friend,{}],
  ['list-dim',list,{night:true,pad:true,met:true,s:1.5}],
  ['list-warning',list,{s:1.25,danger:true,pad:true}],
  ['cards',samples,{s:1.5}],
  ['eyes-dim',crowd,{}],
  ['eyes-friend',crowd,{friend:true}],
  ['eyes-bright',crossing,{}]
];
const pictures=[];
const type='<style>text{font-family:"Segoe UI",sans-serif}text[font-size="38"],text[font-size="47.5"],text[font-size="57"],text[font-size="48"],text[font-size="60"],text[font-size="72"]{font-family:Georgia,serif}</style>';
const only=process.argv.find(arg=>arg.startsWith('--only='))?.slice(7).split(',');
try {
  for (const [name,paint,options] of frames) {
    if (only && !only.includes(name)) continue;
    const sizes=process.argv.includes('--check') && paint!==crossing?[1,1.25,1.5]:[options.s??1];
    for (const s of sizes) pictures.push([name,1280,type+paint({...options,s})]);
  }
  draw(pictures,dirname(fileURLToPath(import.meta.url)));
} finally { clean(); }
