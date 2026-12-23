// Makes the still pictures in pictures/ again from the drawings: moments of the fight at 1920 x 1080, and two cards.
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

const MOMENTS = { fight: 3.42, 'weak-point': 3.1, slam: 1.62, sweep: 5.95, toll: 10.05 }; // Seconds into the fight.
function moment(seconds) {
  const fight = new Stage.Fight(), room = Stage.room(), V = Stage.VIEW;
  fight.goTo(seconds);
  const at = 'style="position:absolute" width="1920" height="1080"';
  return `<svg ${at} viewBox="${V.l} ${V.t} ${V.w} ${V.h}">${room.back}<g>${fight.draw(V.l, V.l + V.w).art}</g>${room.front}</svg><svg ${at} viewBox="0 0 1920 1080">${fight.display()}</svg>`;
}
const card = name => `<script>${readFileSync(join(home, 'components/bundle.js'), 'utf8')}</script>` + readFileSync(join(home, `components/${name}/preview.html`), 'utf8').replace(/<!--[\s\S]*?-->/g, '').replace(/^[\s\S]*?<body[^>]*>/i, '');
const CARDS = { spirits: ['Spirits', 1200, 612], bell: ['Bell', 1400, 870] };

const work = mkdtempSync(join(tmpdir(), 'lantern-pictures-'));
const wanted = process.argv.slice(2);
try {
  for (const name of [...Object.keys(MOMENTS), ...Object.keys(CARDS)].filter(q => !wanted.length || wanted.includes(q))) {
    const [body, width, height] = name in MOMENTS ? [moment(MOMENTS[name]), 1920, 1080] : [card(CARDS[name][0]), CARDS[name][1], CARDS[name][2]];
    const page = join(work, name + '.html');
    writeFileSync(page, `<!doctype html><meta charset="utf-8">${fonts}<style>${colours}${css}</style><body class="ln" style="margin:0;${name in MOMENTS ? 'padding:0;' : ''}overflow:hidden">${body}`);
    execFileSync(EDGE, ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', `--user-data-dir=${join(work, 'edge')}`, '--force-device-scale-factor=1', `--window-size=${width},${height}`, '--virtual-time-budget=4000', `--screenshot=${join(home, 'pictures', name + '.png')}`, pathToFileURL(page).href], { stdio: 'ignore', timeout: 90000 });
    console.log(name, width + ' x ' + height);
  }
} finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
