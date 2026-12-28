// Peg the carpenter, #99. Facing right, 160 units to a Block. No light on the wood.
import { E,G,L,P,out } from './drawn.mjs';

const ink='#0b111b', shirt='#4a606e', fold='#30414e', deep='#1d2c3a';
const oak='#ab8f69', oakDk='#6d573f', oakLt='#c0a67f', hide='#66503c', hideDk='#443529', hideLt='#8a6f53';
const cap='#5e574d', capDk='#39362f', capLt='#7d7565', pine='#a3845d', pineDk='#6e553a', pineLt='#bfa27a';
const trim='#c7bd9f', brass='#ad935e', hole='#211d1c', chalk='#d8d4c4';
const shape=(d,c,w=5)=>P(d,c,out(w));
// The heavier line lies on the side away from the light, as on the Postman.
const mass=(d,c)=>G(L(d,ink,6),'translate(.6 1.6)')+shape(d,c,4.6);
// A wooden pin through a joint: Peg is unpainted, and every joint shows.
const pin=(x,y,r=4)=>E(x,y,r,r,oakLt,out(3))+E(x+.6,y+.8,r*.4,r*.4,oakDk);

// Square shoulders, a bib and a short split apron. x 56 is the middle, the floor lies at y 140.
const body=mass('M17 27L27 14L83 12L95 24L94 52L88 80L92 97L22 98L25 80L17 53Z',shirt)+
  P('M19 28L28 16L44 15Q36 54 44 96H24L27 80L19 52Z',fold)+
  P('M20 40L31 58L27 78L20 54Z',deep)+
  shape('M43 15L70 14L66 25L56 31L46 25Z',deep,4)+E(57,16,8,6,brass,out(3.5))+
  L('M37 15L46 44M78 14L82 43',ink,11)+L('M37 15L46 44M78 14L82 43',hideLt,5)+
  mass('M43 41L85 39L85 74L91 105L65 104L62 92L56 105L27 104L31 77L43 74Z',hide)+
  P('M44 43L58 42Q52 62 56 77L52 103L29 102L33 79L45 75Z',hideDk)+
  P('M66 95L88 97L89 103L67 102ZM29 98L55 99L54 103L29 102Z',hideLt)+
  shape('M25 72L90 69L91 78L25 81Z',hideDk,4)+shape('M66 68L77 67L78 80L67 81Z',brass,3.5)+
  L('M48 45L81 43.4M34 99L53 100M67 99.6L86 100.6',trim,2.6)+L('M63 54L78 53M63 59L78 58',hideLt,3);

// Turned and planed: a long face on a hinge, glued from two halves, with one groove across the brow. The cap is a box.
// Two cords and a ring. They hold the mallet away from the hip, and are drawn only while it hangs there.
const loop=L('M44 8L15 8M44 16L15 13',ink,8)+L('M44 8L15 8M44 16L15 13',hideLt,3.4)+E(12,11,6.6,7.6,hideLt,out(3.5));
const head=mass('M25 36L80 32Q86 54 78 74Q71 91 57 92Q40 92 32 78Q23 60 25 36Z',oak)+
  P('M27 38L42 37Q39 66 60 90Q42 91 34 77Q26 60 27 38Z',oakDk)+P('M28 38L80 35L82 47Q55 45 29 53Z',oakDk)+
  L('M65 45Q71 62 63 88',oakDk,2.6)+L('M77 72Q72 82 65 86',oakLt,2.6)+
  E(37,68,7.4,8.4,oak,out(3.6))+E(37.6,68.6,2.4,2.7,hole)+
  E(58,60,3.6,5.4,hole)+E(75,58.6,3.1,5.2,hole)+
  mass('M13 10L85 4L87 36L16 42Z',cap)+P('M15 12L39 10L41 38L18 40Z',capDk)+P('M40 9.8L83 6L83.6 11.6L40.4 15.4Z',capLt)+
  shape('M15 30L87 24L87.6 36L16 42Z',capDk,4)+
  mass('M82 29L97 31.6L98 39L82 37.6Z',cap)+P('M83 34L97 35.8L97 38L83 36.6Z',capDk);

const upper=mass('M15 6L46 7L55 9L56 32L46 33L16 34Q3 32 3 20Q3 8 15 6Z',shirt)+
  P('M6 23Q30 25 53 23V30L17 32Q7 31 6 23Z',fold)+shape('M44 5L56 6L57 34L44 35Z',trim,4)+P('M46 24L55 24V32L46 33Z','#918a76');
const fore=mass('M17 13L48 11Q56 4 65 8L74 14Q79 24 71 32L58 35L47 31L17 31Q8 30 8 22Q8 14 17 13Z',oak)+
  P('M10 24L48 24L58 28L74 25L70 31L58 33L47 29L17 29Q11 28 10 24Z',oakDk)+
  L('M49 12L48 31',ink,3.4)+L('M64 17L72 18M63 23L73 24',oakDk,2.6)+pin(17,22,4.6);

const leg=mass('M12 4H39L37 38L53 42L58 50L57 57H11L10 45Z',deep)+
  P('M26 6H37L35 37L27 38Z',fold)+shape('M10 39L38 38L53 42L58 50L57 57H11Z',hide,4)+P('M12 51H56V55H12Z',hideDk)+L('M17 43H34',hideLt,3);
const sitting=mass('M7 6L45 5Q54 6 53 17L52 40L66 44L70 51L69 57H28L29 25L10 26Q2 17 7 6Z',deep)+
  P('M9 9L44 8Q48 10 47 15L10 17Z',fold)+shape('M28 41L52 40L66 44L70 51L69 57H28Z',hide,4)+P('M30 51H68V55H30Z',hideDk);

// Turned from one block of wood. The struck faces are paler.
const mallet=mass('M27 30L36 30L35 70Q31 74 27 70Z',pine)+P('M28 34H31V69L28 68Z',pineDk)+
  mass('M11 8L52 6L50 36L14 37Z',pine)+P('M13 25L51 23L49 34L15 35Z',pineDk)+
  P('M12 10L18 9.6L19 34L15 35ZM45 8L51 7.6L49 34L45 34Z',pineLt)+L('M25 13L39 12',pineLt,3)+shape('M28 3L36 3L36 9L28 9Z',oakLt,3);
// A stile of the door that Peg was hanging, with its tenon on top.
const board=mass('M11 4H21V15H26L25 112H7L6 15H11Z',pine)+P('M8 17H13L12 110H9Z',pineDk)+
  L('M18 24Q16 44 19 62M20 74Q17 88 19 102',pineDk,2.4)+pin(16,28,3.6)+shape('M12 84H21V96H12Z',hole,3);
const stool=[[14,7,-1],[50,57,1],[32,32,0]].map(([a,b])=>mass(`M${a-4} 24H${a+4}L${b+3.4} 52H${b-3.4}Z`,pine)).join('')+
  mass('M4 11Q4 7 9 7H55Q60 7 60 11L58 24H6Z',pine)+P('M7 17H58L57 22H7Z',pineDk)+L('M11 11H50',pineLt,3)+pin(32,16,3);

const bun=[17,29,41].map((x,i)=>{const y=i===1?23:27,d=`M${x} ${y}Q${x-6} ${y-5} ${x} ${y-10}Q${x+6} ${y-14} ${x} ${y-(i===1?20:17)}`;return L(d,ink,6.4)+L(d,trim,2.6);}).join('')+
  mass('M5 48Q3 32 28 31Q54 32 53 48Q51 58 28 58Q7 58 5 48Z','#c7ab6f')+P('M7 49Q28 54 51 47Q49 56 28 56Q9 56 7 49Z','#8d7348')+
  L('M18 37L23 43M28 35.6L33 42M38 37L42 43','#8d7348',3.4);

// Chalk on wood and stone: broken strokes, two corners and the triangle carpenters put on a face side.
const strokes='M19 66V20H66M102 20H150V66M19 92V150M18 178V232M20 258V310M150 90V142M149 172V230M150 254V308M80 19H90';
const mark=L(strokes,ink,13)+L(strokes,chalk,6)+L('M36 104L47 84L58 104L35 103',ink,11)+L('M36 104L47 84L58 104L35 103',chalk,5)+
  L('M22 74L16 80M146 74L152 80M23 240L17 246M146 238L152 246',ink,8)+L('M22 74L16 80M146 74L152 80M23 240L17 246M146 238L152 246',chalk,3.4);

const cut=(name,x,y,width,height,hingeX,hingeY,svg,data={})=>({name,x,y,width,height,hingeX,hingeY,...data,svg});
export const parts=[
  cut('peg-body',4,4,112,112,56,96,body,{neck:[58,12],near:[33,28],far:[82,27],loop:[27,79]}),
  cut('peg-head',120,4,108,104,55,92,G(head,'translate(1 3)')),
  cut('peg-mallet',232,4,64,84,33,60,G(mallet,'translate(1 3)'),{face:[33,24]}),
  cut('peg-upper',300,4,68,44,18,22,G(upper,'translate(2 2)'),{elbow:[56,22]}),
  cut('peg-fore',372,4,88,44,19,24,G(fore,'translate(2 2)'),{hand:[63,24]}),
  cut('peg-leg',304,52,68,68,26,63,G(leg,'translate(0 1)')),
  cut('peg-leg-sit',376,52,80,68,8,63,G(sitting,'translate(1 1)')),
  cut('peg-stool',232,92,68,68,34,59,G(stool,'translate(2 2)'),{seat:[34,18]}),
  cut('peg-board',464,4,36,124,18,120,G(board,'translate(2 2)'),{top:[18,6]}),
  cut('peg-loop',376,124,52,24,46,12,loop,{ring:[12,11]}),
  cut('peg-bun',304,124,64,68,31,48,G(bun,'translate(2 2)')),
  cut('door-chalk-mark',4,120,168,320,84,316,mark)
];
