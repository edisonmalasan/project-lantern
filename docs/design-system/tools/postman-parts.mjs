// Lost Postman, #96. Facing right, 160 units to a Block. No light on the wood.
import { E,G,L,P,out } from './drawn.mjs';

const ink='#0b111b', coat='#415870', fold='#2b3b4d', deep='#1b2b3b', trim='#c7c4b4';
const oak='#998166', shade='#66503c', hide='#785c42', dark='#49372f', brass='#ad935e';
const sheet='#e4dec9', crease='#aaa590', thread='#63e2ff', sweep='#e950b1';
const shape=(d,c,w=5)=>P(d,c,out(w));
const mass=(d,c)=>G(L(d,ink,6),'translate(.6 1.6)')+shape(d,c,4.6);
const cord=(d,c,w)=>L(d,ink,w+7)+L(d,c,w);
const dot=(x,y,r,c)=>E(x,y,r,r,c,out(3));

// Long split coat. The hip hinge stays put when he folds over his knees.
const uniform=mass('M65 102Q35 111 39 167L17 241Q36 255 68 254L83 231L86 253Q114 256 132 244Q117 209 122 165Q122 118 99 105Z',coat)+
  P('M62 112Q57 182 87 198L68 248Q51 255 22 240L43 169Q38 123 62 112Z',fold)+
  P('M25 237L48 179L46 233Z',deep)+
  L('M23 235Q45 245 65 245M91 245L124 238',trim,4)+
  L('M86 239L106 196L98 145',ink,4)+
  [159,182,204].map(y=>dot(y===204?103:107,y,4.5,brass)).join('')+
  cord('M41 119Q89 149 114 195',hide,13)+
  shape('M49 95Q79 113 114 100L119 124L106 141L97 126L83 148L52 124Z',trim,4)+
  P('M55 113L95 124L84 140Z','#8e918a')+
  shape('M91 122L106 115L111 127L104 137Z',brass,3);

// Turned head and wire spectacles. A small brass ear is the winding pin.
const wood=mass('M50 50Q45 20 80 19C114 14 131 41 128 68L131 88Q123 112 95 115Q60 114 51 92Z',oak)+
  P('M53 48L73 43Q60 102 105 111Q66 114 53 91Z',shade)+
  P('M53 61L125 53L126 69Q94 60 58 79Z',shade)+
  L('M80 30Q66 34 65 49M92 27Q80 29 78 39',shade,3)+
  E(54,84,11,13,brass,out(4))+L('M50 87L57 81',dark,3)+
  L('M58 77L78 81M100 79L116 78',ink,4)+
  E(90,81,15,16,'#b3a389',out(4))+E(124,78,12,14,'#b3a389',out(4))+
  E(95,81,3.7,7,ink)+E(128,78,3.3,6,ink)+
  shape('M108 83Q116 83 122 91Q118 98 109 94',oak,3)+
  L('M95 102Q103 105 109 101',ink,3);
const cap=mass('M17 44Q-4 29 17 20C46 12 90 2 115 12L101 41L96 57L23 63Z',coat)+
  P('M14 29Q43 40 86 25L110 15L99 41L25 48Z',fold)+
  shape('M19 42Q52 44 101 35L98 54L24 63Z',deep,4)+
  L('M25 46Q51 50 88 41',trim,4)+
  mass('M62 55Q112 42 136 55Q134 68 102 66L72 65Z',dark)+
  L('M84 54Q110 50 132 56',brass,3.5)+
  shape('M71 24L85 20L94 30L87 45L73 46L65 36Z',brass,3.5)+
  L('M72 30L81 36L87 28',ink,3.5);

const bag=mass('M17 44Q2 70 11 109Q45 132 101 121Q122 103 111 48Q72 26 17 44Z',hide)+
  P('M12 92Q31 112 81 102L90 120Q39 126 14 107Z',dark)+
  shape('M86 44Q76 96 94 122Q120 115 114 54Z',dark,4)+
  shape('M25 51L19 12L76 22L80 49Z',crease,4)+
  shape('M33 52L40 21L95 7L104 52Z',sheet,4)+
  L('M43 22L77 36L94 10',ink,3)+
  mass('M17 39Q57 30 110 46L91 63L82 84Q46 98 10 76Z','#8e7152')+
  P('M14 65Q35 85 85 67L80 82Q46 95 14 75Z',hide)+
  shape('M34 37L53 37L57 99L48 108L39 101Z',dark,4)+
  shape('M32 69H59V88H33Z',brass,3.5)+P('M39 75H53V82H39Z',dark)+
  L('M94 65L98 109',hide,4);
const leg=mass('M18 9L53 10L46 50Q69 50 74 64L71 73L16 75L9 69L17 44Z',deep)+
  shape('M14 37L50 38L47 52Q71 51 73 67L11 68Z',dark,4)+
  P('M47 54Q62 53 69 64H45Z',hide)+L('M16 42H47',brass,4);
const arm=mass('M23 10Q44 7 65 21L93 18L98 50L61 57Q43 52 19 48Q-4 29 23 10Z',coat)+
  P('M13 31Q28 44 53 41L88 37L90 49L62 54L19 46Z',fold)+
  shape('M78 17L94 14L100 51L84 54Z',trim,4)+
  E(108,31,16,17,oak,out(5))+L('M113 20Q106 25 108 35',shade,3);
const grip=mass('M7 26Q5 10 14 9L29 10Q41 15 36 29Q33 39 15 35Z',oak)+
  L('M14 20L15 14M23 20V14',shade,3);
const hands=mass('M15 15Q32 3 44 22L56 52L81 43L93 68Q57 97 34 79Q6 50 15 15Z',coat)+
  P('M16 34Q33 69 48 71L80 60L84 70Q57 92 36 76Q22 58 16 34Z',fold)+
  shape('M65 44L80 37L94 71L80 80Z',trim,4)+
  E(101,49,13,19,shade,out(4))+E(92,57,15,15,oak,out(4))+
  L('M91 46L96 54M85 50L90 58',shade,3);
// The free palm and a postmark stamp stay separate from the sheaf.
const palm=mass('M9 25Q9 5 29 8Q46 9 41 40L37 76H52V102L12 98Z',fold)+
  shape('M37 72H51V104H35Z',trim,4)+
  mass('M50 78H98Q100 97 50 99Z',oak);
const stamp=mass('M18 30Q-2 9 24 7Q44 9 32 28L29 46H42V61H7V46H19Z',hide)+
  shape('M7 44H42V57H7Z',brass,4)+L('M10 59H39',ink,5);
const card=shape('M-19 -70H19V-8H-19Z',sheet,4.5)+
  P('M-16 -64L1 -36L16 -62V-12H-16Z',crease)+L('M-17 -65L0 -37L17 -65',ink,3);
const cards=[-39,39,0].map(a=>G(card,'translate(64 82) rotate('+a+')')).join('');

const seal=(x,y,s)=>G(P('M-9 11V-3Q0 -15 9 -3V11Z',deep)+E(4,3,2.1,2.1,sheet),
  'translate('+x+' '+y+') scale('+s+')');
const letter=mass('M7 9H89V63H7Z',sheet)+
  P('M10 11L48 34L86 11Z',crease)+L('M10 11L48 36L86 11M10 60L37 31M86 60L59 31',shade,3.5)+
  E(48,36,21,21,sheet)+seal(48,34,1.76);
const ground=shape('M8 37L36 11L60 37Z',crease,4)+
  G(letter,'translate(4 23) rotate(-6 48 36)')+
  shape('M83 5L87 16L98 20L87 24L83 35L79 24L68 20L79 16Z','#dfd49c',3);

const flying=c=>shape('M6 13H66V59H6Z',c,4)+
  shape('M12 19H60V53H12Z',sheet,3)+
  L('M14 21L36 39L58 21M13 50L28 34M59 50L44 34',ink,3);
const trail=cord('M12 10L68 14M32 29L68 25',thread,4)+L('M13 10L58 13',sheet,1.5);
// One needle rotated about the throw origin for each shot. There is air between them.
const needle=mass('M8 23L115 15L111 6L164 23L111 40L115 31Z',sweep)+
  P('M25 23L125 20L120 15L146 23L120 31L125 26Z','#fff4d8');
const address=mine=>cord('M9 53Q3 15 23 22',brass,3)+
  shape('M15 24L30 9H78V56H30L15 41Z',mine?sheet:fold,4)+dot(26,32,3,brass)+
  L('M36 30Q42 24 49 29Q56 34 63 29'+(mine?'M36 41Q42 35 49 40Q56 45 63 40':''),mine?deep:sheet,4)+
  cord('M60 9H78V26',thread,4);

// A freestanding, empty-backed objective. The mail slot and arched seal
// distinguish this from a usable timber door, even with the halo removed.
const door=mass('M13 479L20 121Q60 38 178 16Q279 45 319 131L310 479Z',dark)+
  shape('M47 475L56 140Q95 81 174 62Q254 99 277 155L269 475Z','#6b533e',7)+
  P('M61 144Q104 93 172 66L171 113L114 139L106 471H51Z',hide)+
  P('M230 132L272 158L265 470H217Z',shade)+
  L('M108 119L101 469M169 92L161 469M222 125L216 468',dark,6)+
  P('M53 147Q104 73 172 61Q249 85 276 158L275 195Q239 126 171 102Q91 126 54 193Z',dark)+
  mass('M15 464L19 122Q69 39 178 16L172 65Q99 80 57 148L48 464Z','#917453')+
  mass('M178 16Q265 34 321 127L309 471L270 470L277 155Q246 95 172 65Z','#806549')+
  L('M27 344L31 128Q69 62 149 38M208 41Q265 67 306 132L303 247','#b59e6d',6)+
  shape('M147 28L179 9L207 32L188 81L157 80Z',brass,6)+
  shape('M20 157L53 162L52 189L18 183ZM281 162L319 158L319 187L278 190Z',deep,5)+
  shape('M9 430L51 426L55 480H7ZM266 428L318 431L324 480H263Z',fold,5)+
  L('M23 448H39M280 448H304',brass,5)+
  shape('M118 150L137 129H201L216 151L210 217L119 213Z',dark,6)+
  shape('M127 155L142 139H196L207 155L203 206L130 204Z','#cfc47a',4)+
  seal(167,171,2.65)+
  shape('M90 251L237 255L233 296L85 291Z',brass,6)+
  P('M102 266L222 270L220 282L100 278Z',ink)+L('M96 260L230 264','#d5c89c',4)+
  shape('M215 320L229 308L245 320L243 364L225 373L213 356Z',dark,4)+
  dot(229,332,10,'#cfc47a')+P('M225 339H232L235 357L220 355Z','#cfc47a')+
  [232,369].map(y=>G(shape('M52 0L87 4L98 12L87 19L51 22Z',deep,4)+dot(67,11,4,brass),
    'translate(0 '+y+')')).join('');
const halo='<defs><radialGradient id="door" gradientUnits="userSpaceOnUse" cx="160" cy="160" r="154">'+
  '<stop offset="0" stop-color="#cfc47a" stop-opacity=".62"/>'+
  '<stop offset="1" stop-color="#cfc47a" stop-opacity="0"/></radialGradient></defs>'+
  E(160,160,154,154,'url(#door)');

function cut(name,x,y,width,height,hingeX,hingeY,svg,data={}) {
  return {name,x,y,width,height,hingeX,hingeY,...data,svg};
}
export const parts=[
  cut('delivery-door',4,4,336,488,168,484,door,{halo:[168,210]}),
  cut('postman-body',344,4,160,296,80,292,uniform+wood,
    {hip:[80,226],cap:[89,52],shoulder:[62,136],far:[104,135],strap:[50,123]}),
  cut('postman-bag',508,4,124,132,94,46,bag),
  cut('postman-cap',636,4,144,72,66,50,G(cap,'translate(0 -3)')),
  cut('postman-arm-throw',784,4,132,72,24,30,arm,{hand:[108,31]}),
  cut('postman-grip',920,4,44,44,21,22,grip),
  cut('postman-stamp',968,4,48,72,25,25,stamp,{base:[25,64]}),
  cut('postman-hands-follow',640,80,120,92,26,24,hands),
  cut('postman-leg',764,80,84,84,30,79,leg),
  cut('postman-palm',724,304,108,112,25,25,palm,{pad:[66,78]}),
  cut('postman-fan-cards',508,140,128,96,64,82,cards,{signal:'sweep'}),
  cut('letter-ground',640,176,104,100,52,94,ground),
  cut('letter-hand',748,176,96,72,12,43,letter,{centre:[48,36]}),
  cut('letter-fly',852,176,72,72,36,36,flying(sweep),{ownLight:true,signal:'sweep'}),
  cut('letter-back',928,176,72,72,36,36,flying(thread),{ownLight:true}),
  cut('letter-trail',848,252,76,40,68,20,trail,{ownLight:true}),
  cut('postman-needle',344,304,172,48,4,23,needle,{ownLight:true,signal:'sweep'}),
  cut('address-mark',344,356,88,64,44,32,address(true)),
  cut('address-friend',436,356,88,64,44,32,address(false)),
  cut('door-halo',528,304,160,160,80,80,G(halo,'scale(.5)'),{ownLight:true}),
  cut('postman-strap',692,304,28,100,14,10,cord('M14 10V90',hide,10))
];
