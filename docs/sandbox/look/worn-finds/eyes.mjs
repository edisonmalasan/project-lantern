// Stand-ins for the decisions the local WorldGuest has already made this frame.
import { figure } from '../wire.mjs';
import { belt, party } from '../street-hud.mjs';
import { glow, halo, repeat } from '../city.mjs';
import { box, dot, group, ink, line, p, thread } from '../step-3/screen.mjs';
import { arcade, hook, lamp } from './arcade.mjs';
import { mob } from './mobs.mjs';

const arrow=(x,y)=>group(x,y,p('M-12 -9H12L0 5Z','#fff',ink,2.5));
const shine=glow(960,670,499,.24,'lampAir')+glow(960,674,188,.28,'lampAir');
const wick=figure(0,960,752,1,{glow:.55,weapon:'blade'});
const reed=figure(1,861,752,1,{glow:.46,flip:true});
function tether() {
  const path='M934 705L575 343';
  return line(path,ink,9)+line(path,thread,4)+line(path,'#e9fcff',1.5)
    +repeat(4,i=>dot(897-88*i,668-88.74*i,5,'#e9fcff',ink,1))
    +hook(575,343);
}

export function crowd({s,friend=false,night=true}) {
  const eyes=!friend;
  return arcade(night)+shine+tether()+glow(861,674,186,.14,'lampAir')+wick+reed
    +(friend?arrow(861,539):arrow(960,580))
    // A tight group at the left. A close, lit Mob and three more on the right.
    +mob('button-thief',183,752,{eyes})
    +mob('wick-snipper',246,752,{eyes})
    +mob('trundler',320,752,{eyes})
    +mob('wick-snipper',1219,752,{eyes:false,left:true,lighting:'lit'})
    +mob('button-thief',1658,752,{eyes,left:true})
    +mob('wick-snipper',1752,752,{eyes,left:true})
    +'<defs>'+halo('slam','#f3443b')+'</defs>'+glow(1441,671,97,.39,'slam')
    +mob('trundler',1499,752,{eyes,left:true,pose:'warning'})
    +party(2,{type:s,selfId:friend?1:0})+belt(s);
}

// Two crops from the same camera. The centre crosses the cell boundary at x=19 Blocks.
// The sprites face left, so their local light comes from the right before mirroring.
export function crossing() {
  const slice=(y,x,eyes)=>`<svg x="0" y="${y}" width="1920" height="540" viewBox="0 350 1920 540">`
    +'<use href="#walk"/>'+mob('trundler',x*76.8,752,{eyes,lighting:'edge',left:true})+'</svg>';
  return '<defs><g id="walk">'+arcade(false)+lamp+shine+wick+arrow(960,580)+'</g></defs>'
    +slice(0,18.96,false)+slice(540,19.04,true)+box(0,536,1920,8,ink);
}
