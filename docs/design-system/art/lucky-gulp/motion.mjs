// Sheet pixels right and down from the foot (Lucky) or BeeState.At (bee). Positive turns go clockwise.
// These poses move local pieces only. The World supplies both origins and decides when each disappears.
import { GULP, pose } from '../gulp-crumb/motion.mjs';

export const lucky = {
  width: .7, height: .6, air: .4, ground: .1, hopsFor: 12, sinksFor: 3, mostCoins: 24,
  well: [-25, -24], pin: [-25, -48], rope: 22, hang: 25, eyes: [[33, -45], [48, -36]]
};
export const bee = {
  count: 3, warning: .6, apart: .2, speed: 8, far: 8, across: .4,
  shoulder: [4, -9], beats: 11, fore: [3, 31], hind: [36, 28], tucked: .68, tickRadius: 59, tickStep: 21
};
const rad = Math.PI / 180, clamp = n => Math.min(1, Math.max(0, n));
const moves = Object.fromEntries(GULP.moves.map(m => [m.name, m]));

// airSeconds follows the actual hop even if a hit interrupts the jelly's pose.
export function wellPose(move, seconds, options = {}) {
  const { duration = lucky.air, airSeconds = move === 'air' ? seconds : 0, lost = 0, sinking = 0 } = options;
  const m = moves[move], flight = duration > 0 ? clamp(airSeconds / duration) : 0;
  const at = move === 'air' ? flight : move === 'ground' ? m.seconds * clamp(seconds / lucky.ground) : seconds;
  const body = pose(m, at), hurt = move.startsWith('hurt');
  const wide = body.wide * (1 + GULP.feel.flatter.wide * clamp(lost));
  const high = body.high * (1 - GULP.feel.flatter.low * clamp(lost));
  const angle = lucky.hang + 360 * flight + (hurt ? 68 * Math.sin(Math.PI * clamp(at / m.seconds)) : 0);
  // The well keeps its width when the jelly narrows. Give its right edge room for the nearer eye.
  const x = Math.min(lucky.well[0] * wide, lucky.eyes[0][0] * wide - 51), y = lucky.well[1] * high;
  return {
    wide, high, turn: body.turn, well: [x, y], angle,
    pin: [x + lucky.pin[0], y + lucky.pin[1]],
    eyes: lucky.eyes.map(([u, v]) => [u * wide, v * high]), eyelid: GULP.eyes[m.eyes].high,
    sink: 140 * clamp(sinking / lucky.sinksFor)
  };
}

// The proof uses the same straight flight as BeeState.At. To can change up to the launch.
export function flightPose({ from, to, leaves, flies }, when) {
  const angle = Math.atan2(to[1] - from[1], to[0] - from[0]);
  const d = flies ? Math.min(bee.far, Math.max(0, when - leaves) * bee.speed) : 0;
  const beat = 2 * Math.PI * bee.beats * (when - leaves);
  return {
    x: from[0] + d * Math.cos(angle), y: from[1] + d * Math.sin(angle), turn: -angle / rad,
    flip: Math.cos(angle) < 0 ? -1 : 1, fore: bee.fore[0] + bee.fore[1] * Math.sin(beat),
    hind: bee.hind[0] + bee.hind[1] * Math.sin(beat - .65)
  };
}
