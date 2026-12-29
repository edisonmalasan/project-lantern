// Attach either miniature to the Meadow Gulp's spring. Distances are in Blocks
// from the feet. The caller advances the same GulpPuppet('flowers') as before.
const place = (part, x, y, wide = 1, high = 1, turn = 0) => ({ part, x, y, wide, high, turn, much: 1 });
const sat = u => Math.min(1, Math.max(0, u));
const turn = (deg, x, y) => {
  const a = deg * Math.PI / 180;
  return [x * Math.cos(a) + y * Math.sin(a), y * Math.cos(a) - x * Math.sin(a)];
};

function pond(g, lean) {
  const hurt = g.now.name.startsWith('hurt');
  if (g.gone) {
    const bow = Math.sin(Math.PI * sat((g.since - .22) / .76));
    return [place('puddle', 0, 0), place('skater', -.01, .13, 1, 1, 46 * bow)];
  }
  const skating = g.now.name === 'calm', t = 2 * Math.PI * g.time / 2.4;
  const x = skating ? .18 + .14 * Math.sin(t) : .17;
  const y = .13 + (skating ? .041 * Math.cos(t) : hurt ? .23 * Math.sin(Math.PI * sat(g.since / g.seconds)) : 0);
  const side = skating ? Math.sign(Math.cos(t)) : lean * g.faces;
  // Cancel the spring's tilt during the tell. A soft skater stays upright even on a vertical leap.
  const angle = skating ? side * 12 : side * 30 - g.g.turn.at - g.body().turn;
  return [
    place('pond', 0, 0),
    place('tree', -.22, .17, -.88, 1.25),
    ...(hurt ? [place('crack-1', -.08, .02), place('crack-2', .24, .04)] : []),
    place('skater', x, y, (side || 1) * 1.06, 1.06, angle),
  ];
}

// Back pair, near pair and a central keep. Losing a tower changes the drawing only.
const towers = [
  ['tower-2', -.194, .37, 1.11], ['tower-2', .194, .38, 1.23],
  ['tower-1', -.33, .05, 1.25], ['tower-1', .33, .05, 1.11],
];
function castle(g, returns, progress) {
  const count = g.gone ? 4 : Math.max(0, 4 - returns);
  const step = progress * (count + 1), base = sat(step);
  const parts = [];
  for (let i = 0; i < count; i++) {
    const [name, x, y, h] = towers[i], rise = sat(step - i - 1);
    if (rise) parts.push(place(name, x, y * rise, .82, h * rise));
  }
  if (base) parts.push(place('castle-base', 0, 0, .97, 1.69 * base));
  parts.push(place('flag', .016, .70 * base, 1, 1 + .12 * base));
  if (g.gone) parts.push(place('spade-bucket', .64, 0));
  return parts;
}

// lean is FrostGulp.LeansTo(warns) held for the attack. falling follows the
// actual leap, including a fall against a wall. slide is distance
// travelled since landing, only while sliding. build is seconds in BuildsUp.
export function sidePose(kind, g, { lean = 0, falling = false, slide, sand, build, returns = 0 } = {}) {
  const pose = g.parts();
  if (kind === 'green') return pose;
  if (kind === 'sand' && sand) {
    const part = sand === 'flag' ? 'flag' : 'sand-heap';
    return { ...pose, turn: 0, list: [place(part, 0, 0)] };
  }
  const frost = kind === 'frost';
  const progress = build === undefined ? 1 : sat(build / .8);
  const load = pose.list.find(p => p.part === 'flowers');
  if (!load) return pose;
  const contents = frost ? pond(g, lean) : castle(g, returns, progress);
  const base = pose.list.filter(p => p.part !== 'flowers' && !p.part.startsWith('under'));
  if (build !== undefined) {
    // A hit can interrupt a warning. Never carry its rim through the rebuild.
    for (const p of base) {
      p.y *= progress;
      p.high *= progress;
    }
    load.y *= progress;
  }
  pose.list = base.filter(p => p.high && (build === undefined || ['jelly', 'eyeA', 'eyeB'].includes(p.part)));
  for (const p of contents) {
    const [dx, dy] = turn(load.turn, p.x, p.y);
    pose.list.push({ ...p, x: load.x + dx, y: load.y + dy, turn: p.turn + load.turn, much: load.much });
  }
  const hurts = slide === undefined ? g.now.name === 'leap' && falling : frost && lean !== 0 && slide < 2;
  if (hurts && build === undefined) {
    const body = base.find(p => p.part === 'jelly');
    for (const part of ['underInk', 'under', 'underPale']) {
      pose.list.push({ ...body, part, danger: part === 'under' });
    }
  }
  return pose;
}
