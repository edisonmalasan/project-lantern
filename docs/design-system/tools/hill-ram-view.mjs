// Reference player for the packed sheet and keys. Reads no master paintings or rig.
import { readFileSync } from 'node:fs';
import { Picture, lay, move } from './painted.mjs';
import { draw } from './hill-ram.mjs';
import { dangers, signal } from './painted-light.mjs';
import { DAY, FULL, NONE, shown } from '../../sandbox/look/step-1/scene.mjs';

export const mobLight = (day, d, l) => [0, 1, 2].map(i => shown(i, FULL.thing, NONE.brown, day, d, l));
export const daylight = mobLight(DAY.bright, 1, 0), lamp = mobLight(DAY.dim, 0, 1);

export function readMob(id) {
  const file = ext => new URL('../art/' + id + '/' + id + ext, import.meta.url);
  const list = JSON.parse(readFileSync(file('.json'))), sheet = Picture.open(file('.png'));
  const motion = JSON.parse(readFileSync(file('-motion.json')));
  const cuts = Object.fromEntries(list.parts.map(p => {
    const picture = new Picture(p.width, p.height);
    lay(picture, sheet, move(-p.x, -p.y));
    return [p.name, { picture, joint: [p.hingeX, p.hingeY] }];
  }));

  function at(name, seconds, health = Infinity) {
    const m = motion.moves.find(m => m.name === name);
    const time = m.loop ? seconds % m.seconds : Math.min(seconds, m.seconds);
    const end = m.keys.findIndex(k => k.time > time);
    const a = end < 0 ? m.keys.at(-1) : m.keys[end - 1], b = m.keys[end] ?? a;
    const u = a === b ? 0 : (time - a.time) / (b.time - a.time);
    const v = i => a.pose[i] + u * (b.pose[i] - a.pose[i]);
    let bird = 0;
    return m.layers.map((l, i) => {
      let part = l.name;
      if (part === 'bird-sits' && a.wings) part = motion.wings[bird++ ? 3 - a.wings : a.wings];
      const scale = l.grows ? a.growth + u * (b.growth - a.growth) : 1;
      return { ...l, name: part, sx: l.sx * scale, sy: l.sy * scale,
        x: v(3 * i), y: v(3 * i + 1), turn: v(3 * i + 2),
        hot: !!a.warning && (part === motion.warningPart || part === motion.alsoWarns) };
    }).filter(q => health >= (q.minHealth ?? 0));
  }

  function show(page, parts, { x, y, per = 77, flip = false, light = [1, 1, 1] }) {
    for (const q of parts) {
      const view = { x, y, per, flip, light };
      if (!q.hot) draw(page, cuts, [q], view);
      else {
        const cut = cuts[q.name], picture = signal(cut.picture, light.map(v => v * q.light), dangers[motion.danger]);
        draw(page, { [q.name]: { ...cut, picture } }, [{ ...q, light: 1 }], { ...view, light: 1 });
      }
    }
  }
  return { motion, cuts, at, show };
}
