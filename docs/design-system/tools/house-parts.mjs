// Nobody Home's gifts. Original paths in source pixels at 160 px/Block.
// A crooked ridge, iron straps and broad, hand-forged nail heads tie the set together.
// The origin of each stand is the middle of its foot. Down is positive.
import { E, G, L, P, out } from './drawn.mjs';

const ink='#0b111b', iron='#2d353d', edge='#677780', pin='#a8babe';
const oak='#8f6b50', shade='#5e4633', end='#402f2b', cut='#ada480';
const brass='#bdab76', straw='#dfd3a5', glass='#536d70';
const sage='#698575', pine='#375651', flax='#d3cdb5', fold='#929d92';

const shape=(d,c,w=5)=>P(d,c,out(w));
const at=(x,y,art)=>G(art,'translate('+x+' '+y+')');
const pair=art=>art+G(art,'scale(-1 1)');
const nail=(x,y)=>at(x,y,
  shape('M-6-3L-3-6L5-5L6 3L2 6L-5 5Z',edge,3)+P('M-5-3L-3-5L4-4L-1 0L-5 1Z',pin));
const band=(x,y)=>at(x,y,
  shape('M-13-11L13-9L12 11L-12 9Z',iron,4)+L('M-9-8L8-7',edge,2)+nail(0,0));
const pull=(x,y)=>at(x,y,
  E(0,7,9,12,ink)+E(0,7,6,9,brass)+E(0,7,3,6,end)+E(0,-3,6,6,brass,out(3)));

// The little EMPTY sign in filling-gaps.md. Cut letters stay clear of the
// two tacks and read at 77 px/Block. No font rasterizer in the sprite path.
const letters=[
  'M-19-6H-25V6H-19M-25 0H-20',
  'M-15 6V-6L-11-1L-7-6V6',
  'M-2 6V-6H3Q7-6 5-1Q4 1-2 1',
  'M9-6H16M12-6V6',
  'M19-6L23 0L27-6M23 0V6'
].join('');
const sign=(x,y,angle=0,scale=1)=>at(x,y,G(
  shape('M-36-9L-33-12H32L36-8V9L32 12L-35 11Z',iron,3)+
  L(letters,'#e2dac1',2.7)+E(-31,0,1.8,1.8,brass)+E(32,0,1.8,1.8,brass),
  'rotate('+angle+') scale('+scale+')'));

// The walking view is edge on. Both handles show when shut. Open has a
// receding lintel, a single ring and the little arched window in the face.
function shut() {
  const strap=at(0,-246,shape('M-25-14L31-10V12L-26 15Z',iron)+
    L('M-20-10L27-7',edge,3)+nail(-12,1)+nail(15,0));
  return shape('M-22-305L29-303Q23-209 28-149L25-11H-21L-18-178Z',oak,6)+
    P('M9-300L26-299Q21-238 25-149L22-12H8L12-120Z',shade)+
    L('M8-285L10-203L8-117L9-20',end,3)+
    P('M-17-295L-10-282L-15-180Z M-13-129L-8-112L-14-84Z',cut)+
    shape('M-37-317H33L36-302L28-295L-33-298Z',shade,6)+
    L('M-32-311H18',cut,3)+
    shape('M-35-20L31-23L36-3H-37Z',shade,6)+
    strap+at(0,179,strap)+
    shape('M-21-178L12-165L14-130L-20-122Z',iron,4)+nail(-6,-153)+
    pair(L('M19-151H39',ink,10)+E(37,-151,9,10,brass,out(4))+
      P('M31-152Q33-160 40-157L35-152Z',straw))+
    L('M-13-240L-22-209M14-240L22-216',ink,3)+sign(0,-202,-5);
}

function open() {
  const hinge=shape('M-58-7L-30-9L13-7L24 0L11 7L-56 11Z',iron,4)+
    L('M-51-4L11-4',edge,3)+nail(-42,1)+nail(-10,0);
  return shape('M-60-297L-47-301L-46-13L-58-10Z',iron,6)+
    shape('M-50-284L-6-298L31-315L43-309L41-5L30-3L-51-21Z',shade,6)+
    P('M-46-281L-21-288L-24-22L-47-25Z M-16-291L9-300L8-13L-19-20Z',oak)+
    P('M30-311L40-306L38-8L31-7Z',oak)+
    L('M-20-291L-23-20M10-303L9-12M29-308L29-6',end,4)+
    P('M-48-281Q-17-292 27-310L14-298L-43-277Z M-44-216L-38-198L-43-133Z',cut)+
    shape('M-49-53L20-125L25-105L-43-34Z',shade,4)+L('M-38-55L16-111',oak,4)+
    at(0,-245,G(hinge,'rotate(-10)'))+at(0,-63,G(hinge,'rotate(6)'))+
    shape('M-32-160L-33-196Q-30-215-12-223Q7-214 8-194L8-164Z',iron,4)+
    P('M-27-167L-27-195Q-26-208-12-215Q2-207 2-195V-170Z',glass)+
    P('M-26-188L-24-201L-13-213L-2-204L-25-178Z',pin)+
    L('M-12-214V-166M-29-190L3-193',iron,5)+
    shape('M2-147L17-158L29-145L25-115L14-106L3-119Z',iron,4)+pull(15,-138)+
    sign(-10,-97,3);
}

function table() {
  const leg=shape('M103-111L140-114L130-64L136-19L142-3H110L113-17L104-69Z',oak,6)+
    P('M120-99L136-105L127-65L133-19L117-17L114-57Z',shade)+
    shape('M107-20L135-25L141-3H110Z',iron,5)+nail(123,-12)+
    shape('M58-102L132-111L130-66L111-50L96-76Z',shade,5)+
    L('M70-99Q100-88 114-65',cut,4);
  return pair(leg)+
    shape('M-138-115L139-111L134-78L54-85Q0-76-57-86L-135-80Z',shade)+
    shape('M-54-113L55-110L51-79L-55-76Z',oak)+
    L('M-46-84L-25-85M21-87L44-87',cut,3)+pull(0,-97)+
    shape('M-155-124L-143-133L-19-131L54-133L151-131L154-112L140-104L-147-108Z',oak,6)+
    P('M-150-123L-141-130L-19-128L54-130L147-128L132-122L-31-121Z',cut)+
    L('M-64-130L-59-125L-56-113M70-129L66-125',shade,3)+
    pair(shape('M92-131H119L116-103L108-92L94-101Z',iron,4)+
      L('M96-127H115',edge,3)+nail(105,-113))+
    L('M-76-94L-78-67M-32-81L-33-63',ink,3)+sign(-56,-55,5);
}

function chair() {
  return pair(shape('M23-76L40-75L49-3H34L32-23Z',oak,6)+
      P('M30-66H37L44-9L38-14Z',shade))+
    sign(0,-29,-2)+
    shape('M-33-81L-40-150L-8-179L33-149L29-84Z',shade,6)+
    P('M-36-145L-9-169L27-146L25-95L-26-94Z',oak)+
    shape('M-18-109L-19-140L-7-153L11-139L10-110Z',iron,4)+
    P('M-14-130L-14-139L-6-147L6-137L5-130Z',brass)+L('M-5-148V-127',iron,3)+
    nail(-4,-117)+
    shape('M-46-148L-10-183L43-151L36-137L-8-166L-40-135Z',iron,6)+
    L('M-39-149L-9-177L14-164',edge,3)+
    shape('M-39-84Q-21-108 37-91L46-78Z',sage,5)+
    P('M-32-87Q-14-99 24-91L-13-89Z',fold)+
    shape('M-49-81L50-84L46-64L-47-63Z',oak,6)+
    pair(at(33,-72,band(0,0)));
}

function bed() {
  const post=shape('M-12-126L8-127L12-3H-8Z',shade,6)+
    L('M-6-122L-4-84M-3-27V-9',oak,5)+
    shape('M-18-121L-15-131L-1-148L15-131L17-120Z',iron,5)+nail(0,-130);
  return shape('M-143-61H140V-26L71-30L-78-25L-142-30Z',shade)+
    shape('M-143-69Q-138-82-108-80L135-69V-47L-143-43Z',flax)+
    shape('M-140-77Q-141-104-121-106Q-86-110-64-94L-51-77Z',flax,5)+
    P('M-136-81Q-105-84-89-96L-65-89L-60-80Z',fold)+
    shape('M-78-83Q-23-92 46-79Q94-73 138-81L138-32Q88-13 45-23Q-29-31-70-19Z',pine,6)+
    P('M-68-79Q-19-89 44-76Q92-69 135-77L135-46Q81-36 33-50Q-11-57-69-42Z',sage)+
    L('M-38-38Q-7-46 38-37Q93-24 128-35',fold,4)+
    shape('M-86-86Q-67-94-39-88L-54-13L-94-18Z',flax,5)+
    P('M-88-22L-67-34L-45-84L-57-17Z',fold)+
    // A pair of leaves opening across the quilt, like the cottage wallpaper.
    P('M34-54Q12-53 8-72Q27-72 34-54Z M35-51Q48-70 65-61Q55-45 35-51Z',pine)+
    L('M34-56L30-44',pine,4)+
    at(-140,0,G(post,'scale(1 1.09)'))+at(144,-.5,G(post,'scale(.87 .72)'))+
    band(-138,-48)+band(145,-49)+sign(85,-36,-4);
}

function chest(state) {
  // The same shell and hasp sit on the floor through all three states.
  const shell=shape('M-74-70L76-70L69-3H-69Z',oak,6)+
    P('M-68-34L66-37L65-7L-65-6Z',shade)+
    L('M-66-33L67-36',end,4)+L('M-63-54L-33-55M22-27L47-29',cut,3)+
    pair(shape('M43-69H66L61-22L69-16V-4H32L43-18Z',iron,4)+
      L('M48-62L47-28',edge,3)+nail(54,-49)+nail(51,-15));
  const lid=shape('M-78-70L-67-96Q-11-105 6-120Q24-104 66-101L80-70Z',oak,6)+
    P('M-70-78Q-20-82 56-99L65-97L74-75Z',shade)+
    L('M-62-92Q-14-100 5-114',cut,4)+
    pair(shape('M35-104L55-105L67-72L44-71Z',iron,4)+nail(49,-89));
  const raised=shape('M-74-67L-71-138Q-24-142-6-156Q15-142 70-139L75-67Z',oak,6)+
    shape('M-63-75L-60-127Q-25-128-5-141Q20-129 59-128L63-72Z',end,4)+
    pair(shape('M40-102L39-145L58-142L59-103Z',iron,4)+nail(49,-130))+
    shape('M-72-89Q-5-99 72-89L72-66H-73Z',ink);
  const contents=shape('M-50-66Q-59-77-39-98L-45-116L-16-110L-20-97Q4-85-3-67Z',flax,4)+
    L('M-42-99L-18-96',iron,6)+
    at(25,-83,G(shape('M-12-32H11L15 17H-15Z',sage,4)+
      E(0,-31,12,8,flax,out(4))+E(0,-31,5,3,pine),'rotate(24)'))+
    E(3,-71,16,15,brass,out(4));
  const hasp=shape('M-19-68L-2-83L19-69L16-46L0-36L-16-47Z',brass,5)+
    E(0,-62,6,6,ink)+P('M0-64L-6-48H6Z',ink);
  return (state===1 ? lid : raised+(state===2 ? contents : ''))+shell+
    shape('M-75-74L78-75L78-62L-75-61Z',iron,4)+
    L('M-69-71L-29-71M20-71H59',edge,3)+hasp+sign(0,-20,-2);
}

// A hearth lamp with one bent flue. The window is a separate cut, sharing
// exactly the same arch and mullions whether its light is on or off.
const window='M-19-64L-20-102Q-17-119-3-124Q14-119 18-105L17-64Z';
const grille=L('M-3-121V-63M-21-97L18-99',iron,5);
function lamp() {
  return L('M-19-99C-53-113-49-51-28-47',ink,12)+
    L('M-19-99C-53-113-49-51-28-47',edge,4)+
    shape('M-19-127L-24-166L-3-164L4-134Z',iron,6)+
    L('M-19-160H-6',pin,3)+
    shape('M-31-120L-6-144L23-120L28-48L11-37L8-22L26-15L31-3H-36L-29-15L-15-22L-19-41L-31-50Z',oak,6)+
    P('M-24-54L22-67L22-51L7-39L3-21L21-13L-6-12L-12-41Z',shade)+
    shape('M-38-117L-6-151L33-119L29-111L-4-133L-31-109Z',iron,6)+
    L('M-32-118L-6-145L14-129',edge,3)+
    shape(window,glass)+P('M-16-95L-16-104L-5-118L5-112Z',pin)+grille+
    sign(-2,-50,0,.88)+
    L('M-26-10L22-10',cut,3);
}

export const furniture={
  'door-shut':shut(), 'door-open':open(), table:table(), chair:chair(), bed:bed(),
  'chest-1':chest(1), 'chest-2':chest(2), 'chest-3':chest(3),
  lamp:lamp(),
  'lamp-light':shape(window,'#cfc47a')+
    P('M-17-69Q-9-77-9-103Q9-91 13-68Z','#fff5c5')+grille
};
