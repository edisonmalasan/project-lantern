// The test chambers of warnings.png, as maps for cave.mjs: five kinds of ground beside each other, one row of chambers for each danger.
export const KINDS = [['stone', '#'], ['timber', 'h'], ['silt', 's'], ['rubble', 'd'], ['built wall', 'B']];
export const DANGERS = ['slam', 'sweep', 'toll', 'snare'];
/** Each chamber is WIDE Blocks across, begins at LEFT + WIDE * its number, and its floor lies at the height FLOOR. */
export const WIDE = 6, LEFT = 1, FLOOR = 4;
export const chamberAt = x => Math.max(0, Math.min(4, Math.floor((x - LEFT) / WIDE)));
export function chambers(danger) {
  return Array.from({ length: 18 }, (_, y) => Array.from({ length: 32 }, (_, x) => {
    const n = chamberAt(x), u = x - LEFT - n * WIDE, c = KINDS[n][1];
    if (y >= FLOOR) return c;
    // Slam: one plain step in the floor, in stone one slope. Sweep: a block of ground 2 high.
    if (danger === 'slam' && y === FLOOR - 1 && u >= 4 && x < 31) return u === 4 && n === 0 ? 'q' : c;
    if (danger === 'sweep' && y >= FLOOR - 2 && (u === 2 || u === 3)) return c;
    return '.';
  }).join(''));
}
