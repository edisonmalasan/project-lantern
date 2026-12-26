// Shared parts of the step 3 wireframes. See screens-three.md. No game assets.
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { done, edge, page } from '../wire.mjs';

const home = dirname(fileURLToPath(import.meta.url));
export const ink = '#0b111b', paper = '#efe8d8', dim = '#a8c2c4', thread = '#63e2ff', gold = '#ffdc86';
export const p = (d, fill = paper, stroke = 'none', width = 2) =>
  `<path d="${d}" fill="${fill}" stroke="${stroke}" stroke-width="${width}" stroke-linejoin="round" stroke-linecap="round"/>`;
export const line = (d, c = dim, w = 2) => p(d, 'none', c, w);
export const group = (x, y, parts, scale = 1) => `<g transform="translate(${x} ${y}) scale(${scale})">${parts}</g>`;
export const box = (x,y,w,h,c,r = 0) => `<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="${c}" rx="${r}"/>`;
export const dot = (x,y,r,c = paper,stroke = 'none',sw = 2) =>
  `<circle cx="${x}" cy="${y}" r="${r}" fill="${c}" stroke="${stroke}" stroke-width="${sw}"/>`;
export const label = (x,y,s,max,size = 30,c = paper,anchor = 'start',bold = false) =>
  `<text x="${x}" y="${y}" data-room="${max}" font-size="${size}" font-weight="${bold ? 600 : 400}" fill="${c}" text-anchor="${anchor}"${size >= 36 ? ' font-family="Georgia, serif"' : ''}>${s}</text>`;
export const rule = (x,y,w) => group(x,y,p(`M0 0 Q${w/2} -1.7 ${w} 0 Q${w/2} 1.7 0 0`,'#7fa9ae'));
export const focus = (x,y,w,h) => group(x,y,
  line(`M0 16V0H16 M${w-16} 0h16v16 M${w} ${h-16}v16h-16 M16 ${h}H0v-16`,thread,3));
export const flame = (x,y,c=gold,s=1) => group(x,y,p('M0 17Q-18 9 -9 -7Q-7 -2 -4 -3Q4 -10 1 -22Q17 -11 10 6L15 1Q15 13 0 17',c),s);
export function hint(x,y,key,title,room,pad=true) {
  const w = Math.max(42, key.length * 18 + 20);
  return group(x,y,box(0,-31,w,42,'#293f4b',pad?21:5)
    + label(w/2,0,key,w-6,27,thread,'middle',true) + label(w+13,0,title,room-w-13,27));
}

const colours = ['#ffcf5c','#53c88f','#f7f1d0','#4b78fc'];
const masks = [
  'M-16 4 Q-23 -6 -12 -14 L-10 -8 Q0 -18 -3 -26 Q9 -22 10 -8 L16 -13 L15 1 A16 16 0 1 1 -16 4',
  'M-11 0 Q-10 -10 2 -28 Q13 -9 11 0 L10 13 L0 23 L-10 13Z',
  'M-16 -6 L-27 -17 L-11 -13 L-15 -24 L5 -15 L14 -20 L12 -7 L21 -1 L17 6 L19 15 L10 17 L5 23 L-3 20 L-12 22 L-15 14 L-22 10 L-18 2Z',
  'M-19 0 Q-12 -16 25 -23 Q12 -16 11 -9 L21 -11 L16 0 Q24 21 1 21 Q-21 21 -19 0'];
export const face = (i,x,y,s=1) => group(x,y,p(masks[i],colours[i],ink)
  + line('M-6 4l1 5 M6 4l-1 5',ink,4),s);

// The renderer exits after every picture. Measure the actual SVG text, including key caps.
export function draw(pictures) {
  const svg = content => `<svg width="1920" height="1080" viewBox="0 0 1920 1080" style="display:block;font-family:'Segoe UI',sans-serif">
  <defs><radialGradient id="wash" cy=".36" r=".82"><stop stop-color="#1d3642"/><stop offset="1" stop-color="${ink}"/></radialGradient></defs>
  ${box(0,0,1920,1080,'url(#wash)')}${content}</svg>`;
  try {
    for (const [name,width,content] of pictures) {
      const body = svg(content);
      const test = page(body + `<pre id="result"></pre><script>
        const nodes = [...document.querySelectorAll('text')];
        const errors = nodes.filter(t=>t.getComputedTextLength() > Number(t.dataset.room) + 1 ||
          Number(t.getAttribute('font-size')) < 27);
        document.getElementById('result').textContent = errors.map(t=>t.textContent + ' ' +
          Math.ceil(t.getComputedTextLength()) + '/' + t.dataset.room).join(', ') || 'pass';
      </script>`);
      const result = edge(test,'--dump-dom').match(/<pre id="result">([^<]*)/)[1];
      if (result !== 'pass') throw Error(name + ' — ' + result);
      // LCD subpixels put an orange fringe on gold type in a screenshot.
      const file = name + '-' + width + '.png';
      edge(page(body,width/1920),'--disable-lcd-text','--window-size='+width+','+width*9/16,
        '--screenshot='+join(home,file));
      console.log(file);
    }
  } finally { done(); }
}
