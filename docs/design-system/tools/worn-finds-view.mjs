// Use the same moving pieces as dig-and-place. The hip cut belongs between coat and arms.
import { createRequire } from 'node:module';
import { drawn, G, L } from './drawn.mjs';
import { Picture, chain, lay, move, sized, turned } from './painted.mjs';
import { SCALE } from './worn-costume-parts.mjs';
import { finds, visible } from './worn-finds.mjs';

const load = createRequire(import.meta.url), Mask = load('../art/mask-art.js'), Rig = load('../art/mask-rig.js');
const { MaskPuppet } = load('../art/mask-motion.js'), Dig = load('../art/dig-motion.js');
const arts = new Map();
export function body(who, pose) {
  const puppet = new MaskPuppet(who);
  puppet.play(pose === 'dig' ? 'idle' : pose);
  let b;
  for (let j = 0; j < 18; j++) b = puppet.update(1 / 60, pose === 'run' ? 8 : 0, pose === 'fall' ? -6 : 0);
  if (pose === 'dig') return Dig.onTop(b, Dig.sample('digLevel', 1, 1), { free: 'both', stands: true });
  return { ...b, weapon: null, hands: [b.hands[0], 'open'] };
}

export function stamp(page, p, matrix, light) {
  lay(page, p.q, chain(matrix, move(-p.hingeX, -p.hingeY)), light);
}
export const brow = (who, head) => chain(head, chain(move(...finds.brow[who]), sized(1 / SCALE)));
export function handle(who, hipY, angle, ghost = false) {
  const [x, y] = finds.hip[who], hip = ghost ? Rig.rig(who).body : hipY;
  return chain(move(ghost ? finds.ghostX : x, hip + y), chain(turned(angle), sized(1 / SCALE)));
}

const both = ['ParasolHat', 'BucketAndSpade'];
export function wearing(who, state, { cuts, pick, hook, glow, light, unit }) {
  const { pose = 'idle', left = false, ghost, zoom = 1, health = 1, places = both } = state;
  const k = unit * zoom, x = 100 * zoom, y = (ghost ? 124 : 184) * zoom, page = new Picture(200 * zoom, 230 * zoom);
  const at = chain(move(x, y), sized(left ? -k : k, k));
  const { parasol, wooden, bucket, angle } = visible(places, { ...state, fall: pose === 'fall', run: pose === 'run', tether: pose === 'swing' });
  const b = body(who, pose), joints = Rig.joints(who, b);
  const head = ghost ? at : chain(at, chain(move(...joints.collar), turned(b.head)));
  const pin = brow(who, head), spread = parasol && parasol !== finds.opening[0].name;
  const put = svg => lay(page, drawn(svg, page.w, page.h), move(0, 0));
  const local = svg => put(G(svg, `translate(${x} ${y}) scale(${left ? -k : k} ${k})`));
  if (spread) stamp(page, cuts.get(finds.back), pin, light);
  if (ghost) put(Mask.floating({ who, x, y, scale: k, flip: left }));
  else put(Mask.spirit({ who, x, y, scale: k, flip: left, pose: b, h: health, glow, only: 'flame' }));

  if (!arts.has(who)) arts.set(who, new Map([...Rig.body(who), ...Rig.face(who)].map(q => [q.name, q.art])));
  const parts = Rig.place(who, b, { shine: 0 }), index = name => parts.findIndex(q => q.part === name);
  const draw = (start, end) => local(parts.slice(start, end).map(q =>
    G(arts.get(who).get(q.part), `translate(${q.x} ${q.y}) rotate(${q.turn}) scale(${q.sx} ${q.sy})`)).join(''));
  const arm = index('upperarm');
  if (!ghost) draw(index('strip0'), arm);
  if (bucket) stamp(page, cuts.get(finds.bucket), chain(at, handle(who, joints.hipY, angle, ghost)), light);
  if (!ghost) {
    if (pose === 'swing') {
      const [hx, hy] = joints.back.end, [tx, ty] = [hx + 64, hy - 89], cord = `M${hx} ${hy}L${tx} ${ty}`;
      stamp(page, hook, chain(at, chain(move(tx, ty), sized(125 / hook.ppu))));
      local(L(cord, '#123442', 4) + L(cord, '#8ce7ed', 2));
    }
    if (pose === 'dig') {
      const i = index('weapon'), tool = parts[i];
      draw(arm, i);
      stamp(page, pick, chain(at, chain(move(tool.x, tool.y), chain(turned(tool.turn), sized(125 / pick.ppu)))), light);
      draw(i + 1);
    } else draw(arm);
  }
  if (wooden) stamp(page, cuts.get('wooden-head-' + who), chain(head, sized(1 / SCALE)), light);
  if (parasol) stamp(page, cuts.get(parasol), pin, light);
  return page;
}

const falling = { pose: 'fall', up: true, slow: true, seconds: .1 };
export function findScenes(four) {
  return [
    { name: 'worn-finds', title: 'Parasol Hat and Bucket and Spade', wide: 32, floor: 246, lamps: [3.6, 10, 16, 22, 28], paint(s) {
      four.forEach((who, i) => {
        const left = i >= 2;
        s.find(who, 1.35 + i * 1.5, { left });
        s.find(who, 7.55 + i * 1.5, { pose: 'run', left, step: .5 });
        s.find(who, 13.75 + i * 1.5, { ...falling, left }, .72);
        s.find(who, 19.95 + i * 1.5, { ...falling, health: .45, left: !left }, .72);
        s.find(who, 26.15 + i * 1.5, { ghost: true, left });
      });
      ['Standing', 'Running', 'Slow fall', 'Slow fall, low health', 'Ghosts'].forEach((t, i) => s.say(3.6 + i * 6.2, t));
    } },
    { name: 'worn-finds-close', title: 'Parasol Hat and Bucket and Spade  /  three times as large', wide: 31, floor: 552, lamps: [5, 15, 24], rows: ['Bright', 'Dim, by lamplight'], paint(s) {
      finds.opening.forEach(({ seconds }, i) => {
        const x = 1.85 + i * 3;
        s.find('wick', x, { ...falling, seconds, zoom: 3 }, .66);
        s.say(x, Math.round(1000 * seconds) + ' ms');
      });
      s.find('reed', 17.05, { ...falling, up: false, zoom: 3 }, .66);
      s.find('tallow', 20.85, { pose: 'dig', zoom: 3 });
      s.find('glim', 27.15, { pose: 'swing', left: true, zoom: 3 }, .85);
      s.say(17.05, 'Let go of Up'); s.say(21.6, 'Digging'); s.say(26.5, 'On the Tether');
    } }
  ];
}
