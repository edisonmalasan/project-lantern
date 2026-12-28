// Nobody Home. Draw at the bag's 44 px rather than shrinking a World cut.
// The little plaques reduce to iron straps. Keep the holes in the key and lock.
import { E, G, L, P, out } from './drawn.mjs';

const ink='#0b111b', iron='#3c4b57', steel='#93abb4', edge='#c4d4d2',
      oak='#997c59', end='#6c4f35', top='#b6a77d', brass='#c2aa68', light='#e5d7a6',
      moss='#799b87', dark='#375651', sheet='#dbd5bb';
const shape=(d,c,w=2.8)=>P(d,c,out(w));
const stud=(x,y)=>G(P('M-1.5 -1.5H1.5V1L-1 1.6Z',steel),'translate('+x+' '+y+')');

// A broad, square-cut head, a bevel down one edge and a single smith's nick.
const nail=
  shape('M9 15L16 8L26 19L25 22L29 22L36 31L40 40L30 35Z',iron,3.4)+
  P('M15 11L24 19L22 23L27 23L37 37L12 15Z',steel)+
  L('M15 13L21 19',edge,1.8)+
  shape('M3 14L14 3L22 7L23 12L12 23L6 22Z',iron,3)+
  P('M5 14L15 5L20 8L10 18Z',steel)+
  P('M5 14L15 5L18 6L8 15Z',edge);

// The key is simply a worn brass key. Leave its bow open to the bag.
const bow='M23 17Q19 12 24 8Q29 4 34 7Q40 10 38 17Q35 25 29 22Z';
const key=
  shape('M26 12L32 18L10 40L5 39L4 34L7 31L2 26L6 22L11 27L14 24L9 19L13 15L18 20Z',brass,2.6)+
  L('M8 36L25 19',light,2.1)+
  L(bow,ink,8.5)+L(bow,brass,3.8)+L('M24 11Q27 6 32 7',light,2)+
  L('M20 17L27 24',ink,6)+L('M20 17L27 24',brass,3);

const door=G(
  shape('M8 8L31 3L36 6V39L31 41L8 37Z',end,3)+
  P('M10 9L30 5V39L10 36Z',oak)+
  L('M11 10L29 6',top,2)+L('M16 11V35',end,1.5)+
  shape('M14 23V18Q14 14 20 11Q26 14 26 18V22Z',dark,2.3)+
  P('M16 20V17L19 14V20ZM21 14L24 17V20H21Z',edge)+
  shape('M6 9L17 7L20 9L17 12L6 14Z',iron,2)+
  shape('M6 29H18L20 32L17 34L6 33Z',iron,2)+stud(11,10.5)+stud(11,31)+
  E(28,27,4,4,brass,out(2.5))+E(27,26,1.3,1.3,light),
  'translate(4 0) scale(.85 1)');

const table=
  shape('M7 14H37L39 36H33L31 24L27 21H16L12 25L10 36H4Z',oak,3)+
  P('M9 19L16 20L9 27ZM29 20L35 18V26Z',end)+
  shape('M14 13H30L29 23H14Z',end,2)+E(22,19.5,2,2,brass)+
  shape('M2 11L5 7H40L42 13L39 16H4Z',oak,3)+
  P('M4 11L6 8H39L40 11Z',top)+
  shape('M7 8H13L12 17L8 16Z',iron,1.8)+stud(10,12)+
  shape('M31 8H37L36 16L32 17Z',iron,1.8)+stud(34,12)+
  L('M5 34H10M33 34H38',iron,3);

const chair=
  shape('M11 13L21 5L33 13L31 25H27L28 17L21 12L16 17L17 25H13Z',oak,3)+
  shape('M7 13L21 2L37 12L34 17L21 8L10 18Z',iron,2.6)+
  L('M10 13L21 5L31 11',steel,1.7)+
  shape('M18 19V15L21 12L25 15V19Z',light,2)+
  shape('M9 26H35L39 41H33L30 31H14L11 41H5Z',oak)+
  shape('M7 26Q10 22 22 22Q34 22 37 26V30H7Z',moss,2.5)+
  shape('M5 26H39L37 31H7Z',iron,2)+stud(10,28.5)+stud(34,28.5);

const bed=
  shape('M6 21H39V32H6Z',end)+
  E(13,20,9,5,sheet,out(2.5))+
  shape('M16 18C23 16 29 22 39 19V31Q30 33 15 30Z',moss)+
  P('M20 27Q28 30 37 27V30L20 29Z',dark)+
  P('M30 26Q26 26 25 21Q29 21 30 25Q31 21 35 22Q34 26 30 26Z',dark)+
  shape('M13 18L20 17L18 33L11 31Z',sheet,2)+
  shape('M3 11H8V35H3Z',oak,2.5)+shape('M36 18H41V35H36Z',oak,2.5)+
  shape('M2 13L5 7L10 13Z',iron,2)+shape('M34 19L38 13L42 19Z',iron,2)+
  stud(6,12)+stud(38,18);

const chest=
  shape('M3 20L7 11Q16 10 23 5Q28 9 38 10L41 20L39 37H5Z',oak,3)+
  P('M6 24H38L37 35H7Z',end)+
  P('M10 14Q19 11 23 8L33 12Q26 12 23 11Z',top)+
  shape('M9 11L14 10L13 36H8Z',iron,2)+
  shape('M30 10L35 11L36 36H31Z',iron,2)+
  shape('M3 18H41V24H3Z',iron,2)+
  stud(11,15)+stud(33,15)+stud(10.5,31)+stud(33.5,31)+
  shape('M15 20L22 15L29 20L28 29L22 32L16 29Z',brass,2.5)+
  E(22,22,2.6,2.6,ink)+P('M22 22L24.5 28H19.5Z',ink);

const lamp=
  L('M15 16C2 17 3 34 16 31',ink,6)+L('M15 16C2 17 3 34 16 31',steel,2.3)+
  shape('M19 13L17 3H26L27 14Z',iron)+L('M20 6H24',steel,2)+
  shape('M13 16L24 10L34 17V31L27 33L28 36L34 38L35 41H11L13 38L19 36V32L13 31Z',oak)+
  shape('M16 29V22Q16 17 23 14Q31 17 31 22V29Z',light,2)+
  P('M17 28Q19 21 26 20L29 28Z','#fff3c2')+
  L('M23 15V29M16 21H30',iron,2.4)+
  shape('M8 16L22 7L38 17L35 20L23 13L11 20Z',iron,2.4)+
  L('M12 16L22 10L31 15',steel,1.7)+L('M13 31H34',iron,3);

export const icons={
  'house-nail':nail, 'latchkey':key, 'house-door':door, 'house-table':table,
  'house-chair':chair, 'house-bed':bed, 'house-chest':chest, 'house-lamp':lamp
};
