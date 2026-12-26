// Lays parts of the game's painted sheets on a finished picture: those who live here, and what threatens them.
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { lift, halo, place } from './brush.mjs';
import { readPng } from '../../design-system/tools/sheet.mjs';
import { resources, root } from './cave.mjs';

const load = createRequire(import.meta.url), sheets = new Map();
const sheet = name => { if (!sheets.has(name)) { const list = JSON.parse(readFileSync(join(resources, name + '.json'), 'utf8')); sheets.set(name, { picture: readPng(join(resources, name + '.png')), parts: Object.fromEntries(list.parts.map(p => [p.name, p])), per: list.pixelsPerUnit }); } return sheets.get(name); };
export const partOf = (name, part) => sheet(name).parts[part];
const Rig = load(join(root, 'docs/design-system/art/mask-rig.js')), { MaskPuppet } = load(join(root, 'docs/design-system/art/mask-motion.js'));
/** A player's parts are in three sheets: the body, the face and the fire. */
const sheetOf = (who, part) => ['body', 'face', 'fire'].map(kind => `Figures/${kind}-${who}-${who}`).find(name => partOf(name, part));
/** paper: { B, W, H } if it is not the paper of brush.mjs. */
export function layOn(out, paper) {
  /** at: x, y in Blocks, turn in degrees, sx, sy, size. clear: how strong it is, or a function that says it for each strength in the drawing. tint: a colour to multiply with. only: which pixels may change. trace: gathers where it lies. */
  const lay = (name, part, at, clear = 1, tint, only, trace) => { const s = sheet(name); place(s.picture, s.parts[part], { ...at, scale: (at.size ?? 1) / s.per }, (i, c, a) => { if (only && !only(i)) return; const much = typeof clear === 'function' ? clear(a) : a * clear; if (trace) trace[i] = Math.max(trace[i], much); out.put(i, tint ? c.map((v, k) => v * tint[k]) : c, much); }, paper); };
  /** held: draws what is in the hand instead of the blade: (x, y, turn or null) => ..., turn as the blade would lie. pose: numbers of the pose to change. */
  function figure(who, x, foot, face, act, time, trace, { held, pose } = {}) {
    const puppet = new MaskPuppet(who); let now; for (let k = 0; k < 90; k++) now = puppet.update(1 / 60, 0, 0);
    if (act) { puppet.act(act); for (let k = 0; k < Math.round(time * 60); k++) now = puppet.update(1 / 60, 0, 0); }
    for (const p of Rig.place(who, { ...now, ...pose })) if (held && p.part === 'weapon') held(x + face * p.x * 0.008, foot + p.y * 0.008, p.turn); else if (p.part !== 'glow') lay(sheetOf(who, p.part), p.part, { x: x + face * p.x * 0.008, y: foot + p.y * 0.008, turn: face * p.turn, sx: face * p.sx, sy: p.sy, size: 0.8 }, p.alpha, undefined, undefined, trace);
  }
  const soft = (x, y, r, c, a) => { halo(x, y, r); lift((i, q) => out.add(i, c, q * a)); };
  return { lay, figure, soft };
}
