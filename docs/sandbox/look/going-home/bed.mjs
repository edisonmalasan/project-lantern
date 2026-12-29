// A placed 2 x 1 bed. Match the iron rings and patched blanket in step-1/stands.
import { fade, glow, repeat, star } from '../city.mjs';
import { box, dot, flame, gold, group, ink, line, p, paper } from '../step-3/screen.mjs';
import { mirror } from './parts.mjs';

const iron = '#526a74', wood = '#533f37', trim = '#9e8559', quilt = '#417c84';

function bed() {
  const post = (x,h) => group(x,0,
    line('M0 -3V-'+h,ink,9)+line('M-1 -4V-'+h,iron,3)
    +dot(0,-h,7,ink,ink,5)+dot(0,-h,6,'none',gold,2.5));
  return group(925,752,
    post(-73,66)+post(73,45)+line('M-72 -21H73',ink,10)
    +line('M-72 -22H73',iron,3)
    +p('M-68 -34Q-74 -50 -51 -49Q-31 -50 -31 -34Z',paper,ink,3)
    +p('M-69 -23V-34Q-40 -39 68 -34V-23Z','#d3c5a3',ink,3)
    +p('M-42 -37Q0 -48 68 -37V-11H-42Z',quilt,ink,3)
    +repeat(5,i=>group(-40+21*i,-35,
      box(0,0,20,12,['#40737a','#a58a57','#33606c','#528486','#b59b6e'][i])
      +box(0,13,20,10,['#b59b6e','#528486','#477d75','#33606c','#40737a'][i])))
    +line('M-40 -22H67','#1c3644',1.5)+line('M-37 -39V-13','#efdfaf',6));
}

// A cutaway timber alcove sits behind play. The furniture and window carry no advice.
const upright = group(383,0,
  box(-22,-451,44,452,ink)+box(-15,-442,29,439,wood)+box(-15,-442,5,417,trim)
  +p('M-15 -283L-165 -424H-128L-15 -323Z',wood,ink,6)
  +line('M-19 -283L-161 -418',trim,3)
  +repeat(3,i=>group(0,-35-170*i,box(-23,-11,46,22,ink,2)+box(-22,-7,44,11,iron,1)+dot(-9,-2,3,ink))));
const windowFrame = p('M-112 -98V-266Q-112 -339 0 -396Q112 -339 112 -266V-98Z','none',ink,18)
  +line('M-105 -98V-266Q-105 -334 0 -387Q105 -334 105 -266V-98M-122 -102H122',trim,4)
  +line('M0 -390V-98M-108 -223H108M-108 -270Q0 -279 0 -381Q0 -279 108 -270',ink,8)
  +box(-127,-98,254,12,ink);
const books = repeat(5,i=>group(i*12,0,
  box(0,-39+i*3,11,39-i*3,[iron,trim,quilt,wood,'#847659'][i])
  +box(2,-33+i*3,7,2,paper)+box(2,-8,7,2,ink)));
const candle = glow(0,-35,177,.49)+glow(0,-23,67,.84)
  +p('M-16 -8H16L9 0H-9Z',trim,ink,3)+box(-6,-30,12,21,paper,2)
  +flame(0,-41,gold,.53)+flame(0,-38,paper,.32);
const table = group(-209,0,
  mirror(box(36,-63,11,63,ink)+box(38,-60,4,55,wood))
  +p('M-61 -71H61L56 -59H-56Z',wood,ink,4)+line('M-58 -70H58',trim,2)
  +group(13,-71,candle)+group(-54,-71,books,.72));
const shelf = group(163,-158,
  box(-6,0,164,10,ink)+box(-2,1,155,3,trim)+books+group(62,0,books,.8)
  +p('M123 0Q101 -9 121 -23V-32H138V-23Q157 -7 138 0Z',quilt,ink,3)+line('M122 -26H138',gold,2));
export function alcove() {
  const wall = '<g fill-rule="evenodd">'
    +p('M-378 0V-427H378V0Z M-112 -98V-266Q-112 -339 0 -396Q112 -339 112 -266V-98Z','#24343e')+'</g>'
    +fade(.52,mirror(repeat(8,i=>group(132+i*30,0,
      line('M0 -402V0','#0f222f',3)+line('M2 -390V0','#35505c',1)))))
    +box(-363,-23,726,23,'#111f28')+line('M-363 -24H363',iron,2)
    +mirror(glow(275,-387,203,.7,'shade'))+glow(-182,-143,224,.21);
  const beam = box(-425,-460,850,54,ink)+box(-418,-452,836,34,wood)+line('M-415 -419H415',trim,4)
    +mirror(repeat(4,i=>dot(61+i*93,-433,4,ink)))+star(0,-434,1.4,gold);
  return group(960,752,wall+windowFrame+mirror(upright)+beam+table+shelf+glow(-38,-54,163,.22))+bed();
}
