// Night of Lost Things, #98. Draw facing right in a 160 px square.
// The 144 px body occupies [8,152] on both axes. Ground is y=152.
import { E, G, L, P, out } from './drawn.mjs';

const ink='#0b111b', wool='#7c8a96', fold='#475463', oat='#c7c1ad', hem='#898779';
const leather='#5c4738', dark='#342b29', seam='#937961', sole='#c9c2ad';
const blue='#416278', deep='#263d53', trim='#b8c7cc', brass='#b3985b', tarnish='#786238';
const shape=(d,c,w=5)=>P(d,c,out(w));
// Extra weight underneath. Keep the line light across the top turn.
const mass=(d,c)=>G(L(d,ink,6),'translate(.6 1.6)')+shape(d,c,4.6);
const cord=(d,c,w)=>L(d,ink,w+7)+L(d,c,w);
const cuff=mass('M35 20Q68 12 107 20L104 54Q73 60 39 54Z',oat)+
  P('M93 19L105 21L102 52L86 54Q94 39 93 19Z',hem)+
  L('M45 24L48 49M53 23L55 47M89 24L87 49M98 25L96 47',hem,2.8);

// A thumb out for balance. The two longest fingers trade the stride.
function glove(step) {
  const legs=step===1 ?
    'C52 113 40 122 35 134C31 146 44 151 52 144L73 117L82 139Q84 149 100 147C112 145 108 134 99 130L93 107' :
    'C54 114 68 122 62 133C57 144 68 150 82 146C94 141 84 134 82 131L77 114Q92 116 100 126C113 139 126 127 117 116L96 99';
  return mass('M43 46Q42 62 32 70C20 80 20 99 14 106C6 117 21 127 30 117L37 107L33 115C26 127 39 135 48 124L57 109'+legs+
    'Q103 94 106 86L123 96C138 105 149 86 136 77L112 59Q102 54 98 42Z',wool)+
    P(step===1?'M50 140L72 101Q88 96 97 79L95 98L90 106L96 132Q111 141 98 144L87 141L73 113Z':
      'M64 105Q84 96 99 78L92 100L114 119Q119 128 106 126L90 114L73 111L80 132Q90 144 70 144L70 129Z',fold)+
    P('M40 50L101 51Q97 66 68 65L39 59Z',fold)+
    P('M112 64Q98 71 100 87Q95 73 112 64ZM50 97Q54 85 59 83Q56 94 50 97Z',ink)+cuff;
}
const wait=mass('M42 120Q39 102 30 92Q18 80 15 62C13 48 28 45 34 57L41 69L34 38C30 21 50 18 54 33L62 59L61 24C61 7 82 7 83 23L85 58L96 33C102 19 119 27 115 40L107 78Q119 71 128 60C138 48 151 64 142 76L119 100Q100 112 99 126Z',wool)+
  P('M42 99Q65 105 95 78Q91 97 116 91L96 114L49 119Z',fold)+
  P('M53 72Q71 64 86 76Q74 71 53 72ZM106 78Q91 85 91 99Q87 85 106 78Z',ink)+
  G(cuff,'translate(0 90)');

function hat(hop) {
  const top=mass('M33 106C32 70 30 32 55 26Q70 21 83 30Q92 34 105 29C130 18 128 81 125 105Z','#6d655e')+
    P('M104 32C130 24 125 80 123 92L96 91Q117 57 104 32Z','#413c3a')+
    P('M48 42Q55 22 83 34Q72 33 66 41Q57 47 48 42Z','#453f3b')+
    shape('M33 68Q81 81 126 69L127 104Q87 117 31 104Z','#9c8f7a',4)+
    P('M110 74L124 72L125 103L101 108Z','#685b50')+
    shape('M38 69Q52 79 61 77L56 103Q44 100 37 106Z','#a79b87',3)+
    P('M41 82L59 87L42 90Z','#5b5049');
  const brim=mass('M32 100Q91 113 125 98C155 88 157 113 130 123Q116 128 104 128Q95 152 72 146Q59 143 53 129Q17 128 12 110C7 97 21 96 32 100Z','#6d655e')+
    P('M15 109Q38 124 81 118Q134 114 145 103Q141 120 102 125Q84 153 61 131L55 125Q23 124 15 109Z','#3a3636')+
    P('M45 121Q80 126 111 117Q83 133 45 121Z',ink);
  if (!hop) return top+brim;
  return G(top,'translate(3 27) rotate(-9 80 102) scale(1 .85)')+
    mass('M35 109C76 122 111 111 129 92C141 78 154 92 144 106Q121 137 82 140Q71 150 42 147C19 144 3 119 16 110Q22 106 35 109Z','#6d655e')+
    P('M14 122C37 143 117 131 145 99Q132 127 81 137Q44 156 14 122Z','#3a3636')+
    P('M33 123Q81 136 123 110Q89 139 33 123Z',ink);
}

// The bow is pierced all the way through. The tag has its own vertical.
const ring='M32 63C11 58 12 36 33 34C35 11 60 11 63 32C87 30 86 55 65 63Q47 83 32 63Z';
const key=mass('M51 70L68 54L142 129L126 147L116 137L109 144L96 132L103 125L96 118L87 127L74 114L90 97Z',brass)+
  P('M66 70L133 135L126 143L116 133L109 140L100 132L107 125L96 114L87 123L78 114L94 97Z',tarnish)+
  L('M83 78L113 108','#e0cf93',3)+
  cord(ring,brass,11)+L('M22 50Q20 39 33 35M38 28Q46 17 55 25','#e0cf93',3.4)+
  cord('M56 78L78 56',tarnish,8)+L('M60 75L74 61',brass,4);
const tag=cord('M10 10Q9 19 24 23',oat,2.5)+
  shape('M18 18L52 14L56 51L17 54L10 33Z',oat,4)+
  P('M14 34L19 44L52 41L54 49L18 52Z',hem)+E(18,26,3,3,ink);

const lacing=L('M65 49L86 44M69 61L90 55M74 72L96 66',ink,10)+
  L('M65 49L86 44M69 61L90 55M74 72L96 66',oat,4.6);
const boot=mass('M25 33L72 30L79 17L94 19Q85 56 105 78C131 78 147 89 146 115L135 132H23Q13 113 23 89Q31 69 25 33Z',leather)+
  P('M23 97Q48 93 62 67Q72 100 102 79L96 119H23Z',dark)+
  P('M21 104Q44 99 54 119H22Z',seam)+
  shape('M91 116Q88 91 109 79Q145 82 146 112L134 121Z','#80634d',4)+
  P('M95 108Q126 114 142 99L144 113L92 117Z',leather)+
  mass('M20 112Q82 121 146 109L145 130Q120 148 70 145L62 136H55L52 147H20Z',sole)+
  P('M23 140L50 138L49 145H22ZM72 137Q116 137 143 122L142 129Q119 146 72 143Z',hem)+
  L('M86 144L85 137M103 142L102 135M120 139L117 132',ink,3)+
  lacing+mass('M19 14Q45 22 73 13L75 44Q46 53 20 46Z','#947c62')+
  cord('M81 37Q110 46 118 31C127 15 99 16 85 38Q115 43 125 65',oat,4);

const handle=cord('M80 54V124C80 150 119 148 119 123',seam,11)+
  L('M84 84V128Q86 140 95 141',leather,3);
const umbrella=handle+cord('M80 29V16',brass,6)+
  mass('M12 86Q77 46 148 86Q130 101 76 98Q35 98 12 86Z',deep)+
  L('M16 86L80 73L141 87M58 92L80 73L103 92',ink,3.5)+
  mass('M12 86C16 49 43 26 80 23C120 26 142 48 148 86Q130 67 111 88Q77 72 48 88Q30 68 12 86Z',blue)+
  P('M80 26Q110 44 109 83L99 80Q103 54 80 26ZM83 26Q132 33 144 80Q128 65 112 83Q110 41 83 26Z',deep)+
  P('M77 26Q49 38 40 76L21 74Q34 38 77 26Z','#627f91')+
  L('M48 84Q54 41 80 24Q108 46 111 84',ink,3)+
  L('M16 79Q29 65 48 81Q78 65 111 81Q126 65 144 79',trim,5)+
  E(80,25,8,5,brass,out(3));

// 22 px of dark backing inside a 24 px cell. The running dots need a
// whole pixel of air between stitches at play size.
const thread='#e3dec8';
const marks=[
  L('M6 6L18 18M6 18L18 6',thread,3.8),
  E(12,12,6.5,6.5,'none',`stroke="${thread}" stroke-width="3.8"`),
  [5,12,19].map(x=>E(x,12,2.3,3.2,thread)).join(''),
  L('M5 17L12 6L19 17',thread,4),
  L('M5.5 8H18.5M5.5 16H18.5',thread,3.8)
].map((glyph,i)=>({
  name:'stitch-'+i,x:848+32*i,y:424,width:24,height:24,hingeX:12,hingeY:12,
  svg:P('M4 1.34H20L22.66 4V20L20 22.66H4L1.34 20V4Z',ink)+glyph
}));

// Hinge and stitch coordinates are local pixels measured from the top left.
function cut(name,slot,svg,stitch,hinge=[80,152],extra={}) {
  return {name,x:8+168*(slot%6),y:8+168*Math.floor(slot/6),width:160,height:160,
    hingeX:hinge[0],hingeY:hinge[1],...stitch && {stitch},...extra,svg};
}
export const parts=[
  cut('glove-walk-1',0,glove(1),[71,36]),
  cut('glove-walk-2',1,glove(2),[71,36]),
  cut('glove-wait',2,wait,[71,128]),
  cut('hat-walk',3,hat(false),[81,92]),
  cut('hat-hop',4,hat(true),[82,103]),
  cut('odd-key',5,key,null,undefined,{bow:[57,65],roll:[80,80],glint:[25,35]}),
  cut('boot-calm',6,boot,[46,32]),
  cut('umbrella-open',7,umbrella,[80,57],[80,57]),
  {name:'odd-key-tag',x:848,y:344,width:64,height:64,hingeX:54,hingeY:10,stitch:[29,34],
    svg:G(tag,'translate(64 0) scale(-1 1)')},
  {name:'odd-key-glint',x:920,y:344,width:32,height:32,hingeX:16,hingeY:16,ownLight:true,
    svg:P('M16 4L19 13L28 16L19 19L16 28L13 19L4 16L13 13Z','#bfd1dc',out(2))},
  ...marks
];
