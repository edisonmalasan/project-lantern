// Makes the still pictures in pictures/ again from the drawings: moments of the fight at 1920 x 1080, all four close by, and two cards.
//   node docs/design-system/tools/build-pictures.mjs [name ...]
import { writeFileSync, mkdtempSync, rmSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { execFileSync } from 'node:child_process';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { dirname, join } from 'node:path';
import { tmpdir } from 'node:os';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url);
const Stage = load(join(home, 'art/stage.js'));
const EDGE = process.env.EDGE || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const css = readFileSync(join(home, 'components/bundle.css'), 'utf8');
const tokens = JSON.parse(readFileSync(join(home, 'tokens.json'), 'utf8'));
const colours = ':root{' + tokens.color.tokens.map(t => `--${t.name}:${t.value.game.startsWith('{') ? `var(--${t.value.game.slice(1, -1)})` : t.value.game}`).join(';') + '}';
const fonts = '<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Texturina:opsz,wght@12..72,500&family=Alegreya+Sans:wght@500&display=block">';

const MOMENTS = { fight: 3.42, 'weak-point': 3.1, slam: 1.62, 'sweep-warning': 5.7, sweep: 5.95, toll: 10.05 }; // Seconds into the fight.
function moment(seconds) {
  const fight = new Stage.Fight(), room = Stage.room(), V = Stage.VIEW;
  fight.goTo(seconds);
  const at = 'style="position:absolute" width="1920" height="1080"';
  return `<svg ${at} viewBox="${V.l} ${V.t} ${V.w} ${V.h}">${room.back}<g>${fight.draw(V.l, V.l + V.w).art}</g>${room.front}</svg><svg ${at} viewBox="0 0 1920 1080">${fight.display()}</svg>`;
}
// Moments the fight does not have: one friend caught in a Snare and the mark before it, and a Ghost being brought back.
const [A, B, W, P] = ['lantern-art', 'bell-art', 'world-art', 'mask-art'].map(q => load(join(home, `art/${q}.js`)));
function scene(name) {
  const room = Stage.room(), V = Stage.VIEW, at = 'style="position:absolute" width="1920" height="1080"', who = (w, x, pose, flip) => P.spirit({ who: w, pose, x, y: 0, scale: 0.8, flip, time: 1.3 });
  const hung = (x, y, o) => W.chain(x, -1165, y - 246, 13, A.C.ink) + W.trolley(x, -1200) + B.bell({ x, y, awake: true, broken: true, ...o }), mine = x => W.marker(x, -160);
  const art = {
    'snare-mark': () => hung(0, -640, { attack: 'snare', grown: 1 }) + who('wick', -260, 'run') + who('reed', 420, 'idle', true) + B.mark(420, -56, 0.45) + mine(-260),
    snare: () => hung(0, -640, {}) + who('reed', 420, 'hurt', true) + B.snare(420, -56, 3) + who('wick', 180, 'attack') + B.slash(194, -62, 0, A.WHO.wick.colour, 1, 0.9) + mine(180),
    ghost: () => hung(-520, -560, {}) + who('wick', 60, 'idle') + P.floating({ who: 'reed', x: 190, y: -56, scale: 0.8, revive: 0.5 }) + mine(60)
  }[name]();
  return `<svg ${at} viewBox="${V.l} ${V.t} ${V.w} ${V.h}">${room.back}${art}${room.front}</svg><svg ${at} viewBox="0 0 1920 1080">${W.playerHud(34, 26, 'wick', 4, 5, 1)}${W.playerHud(34, 170, 'reed', name === 'ghost' ? 0 : 3, 4, 0.74)}${W.bossBar(960, 96, 720, 0.55, 'The Bell')}</svg>`;
}
const SCENES = ['snare-mark', 'snare', 'ghost'];
/** All four beside one another, close by. */
function four() {
  const room = Stage.room(), at = 'style="position:absolute" width="1920" height="1080"', box = 'viewBox="-480 -490 960 540"', all = [['reed', -352, true], ['wick', -160, true], ['glim', 92, false], ['tallow', 322, false]];
  return `<svg ${at} ${box}>${room.back}${all.map(([who, x, flip], i) => P.spirit({ who, x, y: 0, flip, scale: 1.3, time: 0.4 + i * 0.7 })).join('')}</svg>`;
}
const card = name => `<script>${readFileSync(join(home, 'components/bundle.js'), 'utf8')}</script>` + readFileSync(join(home, `components/${name}/preview.html`), 'utf8').replace(/<!--[\s\S]*?-->/g, '').replace(/^[\s\S]*?<body[^>]*>/i, '');
const CARDS = { spirits: ['Spirits', 1200, 700], bell: ['Bell', 1400, 870] };

const work = mkdtempSync(join(tmpdir(), 'lantern-pictures-'));
const wanted = process.argv.slice(2);
try {
  for (const name of [...Object.keys(MOMENTS), ...SCENES, 'four', ...Object.keys(CARDS)].filter(q => !wanted.length || wanted.includes(q))) {
    const [body, width, height] = name in MOMENTS || name === 'four' || SCENES.includes(name) ? [name === 'four' ? four() : name in MOMENTS ? moment(MOMENTS[name]) : scene(name), 1920, 1080] : [card(CARDS[name][0]), CARDS[name][1], CARDS[name][2]];
    const page = join(work, name + '.html');
    writeFileSync(page, `<!doctype html><meta charset="utf-8">${fonts}<style>${colours}${css}</style><body class="ln" style="margin:0;${name in CARDS ? '' : 'padding:0;'}overflow:hidden">${body}`);
    execFileSync(EDGE, ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', `--user-data-dir=${join(work, 'edge')}`, '--force-device-scale-factor=1', `--window-size=${width},${height}`, '--virtual-time-budget=4000', `--screenshot=${join(home, 'pictures', name + '.png')}`, pathToFileURL(page).href], { stdio: 'ignore', timeout: 90000 });
    console.log(name, width + ' x ' + height);
  }
} finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
