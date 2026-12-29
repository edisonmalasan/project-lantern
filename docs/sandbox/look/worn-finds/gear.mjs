// The Shopping List uses the selected place's card. One camera, one character's Met.
import { readFileSync } from 'node:fs';
import { figure, player } from '../wire.mjs';
import { fade, glow, halo, star } from '../city.mjs';
import { scene } from '../street-hud.mjs';
import { mob } from './mobs.mjs';
import { box, dim, dot, focus, gold, group, ink, label, line, p, paper, rule, thread } from '../step-3/screen.mjs';

const words = new Map();
for (const file of ['words-step-1','words-step-2','words-later']) {
  const sheet=readFileSync(new URL('../../'+file+'.md',import.meta.url),'utf8');
  for (const row of sheet.split(/\r?\n/)) {
    const [,key,...cells] = row.split('|').map(cell=>cell.trim());
    if (key?.startsWith('`')) words.set(key.slice(1,-1),cells);
  }
}
function say(key,column=0) {
  const copy=words.get(key)?.[column];
  if (!copy) throw Error('Missing words for '+key);
  return copy;
}

const cardIcon = p('M-16 -22H19Q26 -20 24 -12H16V15Q16 23 9 23H-19Q-26 22 -24 13H-18V-15Q-18 -20 -16 -22Z',gold,ink,3)
  +p('M-14 -18H15V13H-14Z',paper)+line('M-17 13H5Q4 20 9 21M16 -12V-17Q17 -21 20 -21','#715637',2)
  +line('M-9 -10H-8M-2 -10H9M-9 -3H-8M-2 -3H6M-9 4H-8M-2 4H10',ink,2.8);
const glasses = [-12,12].map(x=>dot(x,3,11,'#45626a',gold,3)+line(`M${x-6} 2q1 -5 6 -5`,paper,2)).join('')
  +line('M-23 1L-27 -16H-21M23 1L27 -16H21M-3 0Q0 -4 3 0',gold,3);
const cap = p('M-23 7Q-23 -18 -2 -18Q19 -19 22 5L9 8L0 17L-10 7Z',dim)
  +line('M-21 0Q0 -10 20 0M0 -16V8',ink,3);
const coat = p('M-25 -8L-12 -20L0 -12L12 -20L25 -8L18 5L12 0L16 20H-16L-12 0L-18 5Z',dim)+line('M0 -7V18',ink,3);
const boot = p('M-14 -18H5L8 -1L21 6V17H-15Z',paper)+line('M-10 -8H5 M-10 -1H5 M-13 12H18',ink,3);
const handle = line('M-14 19L10 -13','#c39c60',6)+line('M-11 17L10 -12',gold,2);
const pick = handle+p('M-16 -16Q13 -26 22 12L5 -6Z');
const axe = handle+p('M-2 -21L12 -16Q28 -9 21 8L12 4L3 -8L-8 -11Z');
const hammer = handle+p('M-10 -22L24 -2L16 10L-18 -9Z')+line('M-5 -17L16 -5',gold,3);
const slot = (x,y,icon,chosen=false) => group(x,y,
  box(-37,-36,74,72,chosen?'#1c424e':'#172a37',5)
  +line('M-34 27V-30H34V27','#334957',1.6)+icon+(chosen?focus(-40,-39,80,78):''));
const diamond = p('M0 -7L5 0L0 7L-5 0Z',gold);

function key(x,y,glyph,s,pad=false) {
  const r = Math.max(22,10+glyph.length*8)*s;
  return group(x,y,box(-r,-21*s,r*2,42*s,'#223c4a',pad?22*s:6)
    +label(0,9*s,glyph,2*r-7,27*s,thread,'middle',true));
}

// Exact breaks for these stills. In the game measure translated names as whole rows.
function card(names,s) {
  const large=s>1;
  const lines=(text,cut)=>large?text.replace(cut,'\n'+cut.trimStart()).split('\n'):[text];
  const description=lines(say('item.shopping_list',1),' you have');
  let out = group(45,50,cardIcon,1.2)+label(99,65,say('item.shopping_list'),744,38*s,gold);
  const row=(y,str,c=paper,bold=false)=>label(17,y,str,840,29*s,c,'start',bold);
  description.forEach((str,i)=>out+=row(124+i*34*s,str,dim));
  if (names===null) return out;
  const start=124+description.length*34*s+(large?17:31);
  if (!names.length) {
    lines(say('shopping.none'),' They').forEach((str,i)=>out+=row(start+i*36*s,str,paper,true));
    return out;
  }
  out+=row(start,say('shopping.here'),paper,true);
  names.forEach((id,i)=>{
    const y=start+(i+1)*Math.max(43,34*s);
    out+=group(29,y-10*s,diamond)+label(56,y,say('mob.'+id),802,29*s,paper);
  });
  return out;
}

function header(s,pad) {
  const tabs=['gear.worn','gear.looks','gear.strength'];
  return group(1020,69,star(0,0,1.5,gold)+p('M0 -31L12 -11L0 -18L-12 -11Z M0 31L12 11L0 18L-12 11Z',gold))
    +label(1065,88,say('gear.title'),727,48*s,paper)+rule(995,119,887)
    +key(1044,168,pad?'LT':'Z',s,pad)+key(1835,168,pad?'RT':'X',s,pad)
    +tabs.map((id,i)=>label(1194+232*i,179,say(id),216,30*s,i===0?paper:dim,'middle',i===0)).join('')
    +line('M1128 203H1260',gold,3)+group(1194,203,diamond);
}

const arrow = p('M-12 -9H12L0 5Z','#fff',ink,2.5);
export function friend({s}) {
  return scene(2,false,{type:s,selfId:1})+player(733,752,0,true)
    +figure(1,960,752,1,{flip:true,glow:.4})+group(960,540,arrow);
}

function threat() {
  return '<defs>'+halo('slam','#f3443b')+'</defs>'+glow(243,671,97,.39,'slam')
    +mob('trundler',185,752,{pose:'warning',eyes:false,lighting:'lit'})
    +line('M960 4V1076',gold,3)+fade(.2,line('M956 4V1076',gold,9));
}

export function list({s,night,pad,met,danger}) {
  const face = scene(2,night,{type:s})
    +figure(0,560,752,1,{glow:.4})+group(560,581,arrow)
    +figure(1,787,752,1,{flip:true,glow:.4});
  const places = label(1016,264,say('gear.armour'),273,28*s,dim)
    +label(1331,264,say('gear.tools'),247,28*s,dim)
    +[cap,coat,boot].map((symbol,i)=>slot(1053+i*95,326,fade(.48,symbol))).join('')
    +[pick,axe,hammer].map((symbol,i)=>slot(1367+i*95,326,symbol)).join('')
    +label(1016,420,say('gear.accessories').replace('{open}',3).replace('{number}',4),590,28*s,dim)
    +slot(1053,484,cardIcon,true)+slot(1148,484,glasses)+slot(1243,484,boot)
    +line('M1318 484H1358',dim,4)+glow(1750,386,196,.14)+figure(0,1752,508,1.78,{glow:.48});
  const keys = rule(1000,966,880)+key(1079,1018,pad?'A':'Enter',s,pad)
    +label(1174,1029,say('help.choose'),242,28*s)
    +key(1624,1018,pad?'B':'Esc',s,pad)+label(1693,1029,say('menu.back'),181,28*s);
  const names=danger?['button_thief','silt_diver']:met?['wick_snipper','downpipe','moth_lamp']:['trundler','wick_snipper','downpipe'];
  return face+box(960,0,960,1080,'url(#wash)')+box(960,0,2,1080,'#51717b')+header(s,pad)
    +places+rule(1000,542,880)+group(1000,542,card(names,s))+keys+(danger?threat():'');
}

// Four independent crops, including the longest pair that can occur together in the Dunes.
export function samples({s}) {
  return [null,['nobodys_tracks','pantomime_camel','loose_end'],['silt_diver'],[]]
    .map((names,i)=>group(40+960*(i%2),40+540*Math.floor(i/2),rule(0,0,880)+card(names,s))).join('')
    +line('M960 48V1032','#37505c',1);
}
