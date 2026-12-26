// Builds everything that is made from the drawings. Run after any change: node docs/design-system/tools/build.mjs
//   tokens.json, components/bundle.js   what the design system pages load
//   index.html                          the whole design system on one page; open it in a browser
import { readFileSync, writeFileSync, readdirSync, existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import './make-tokens.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..');
const read = file => readFileSync(join(home, file), 'utf8');
const write = (file, text) => writeFileSync(join(home, file), text);

const PARTS = ['lantern-art', 'bell-art', 'lantern-motion', 'mask-art', 'mask-motion', 'world-art', 'bell-motion', 'stage', 'ui'];
const NAMES = ['Spirit', 'Ghost', 'Bell', 'Fight', 'PlayerDisplay', 'BossBar', 'Picture', 'prompt', 'menuItem'];
const bundle = `/* @ds-bundle: ${JSON.stringify({ format: 4, namespace: 'Lantern', components: NAMES.map(name => ({ name })) })} */\n` +
  '/* Made by tools/build.mjs from art/*.js. Change those, not this. */\n' + PARTS.map(p => read(`art/${p}.js`)).join('\n');
if (/<\/script|<!--/i.test(bundle)) throw new Error('bundle.js may not hold a script end tag or an HTML comment');
write('components/bundle.js', bundle);

// The same variables the design system page makes from tokens.json.
const tokens = JSON.parse(read('tokens.json'));
const alias = v => (v.startsWith('{') ? `var(--${v.slice(1, -1)})` : v);
const css = ':root{' + [...tokens.color.tokens.map(t => `--${t.name}:${alias(t.value.game)}`), ...['spacing', 'radius'].flatMap(k => tokens[k].tokens.map(t => `--${t.name}:${t.value}`))].join(';') + '}';
const fonts = 'https://fonts.googleapis.com/css2?family=Texturina:opsz,wght@12..72,400;12..72,500&family=Alegreya+Sans:wght@400;500;700&display=swap';

const ORDER = ['Fight', 'Spirits', 'Moves', 'Ghost', 'Weapons', 'Bell', 'BellAttacks', 'Tether', 'PlayerDisplay', 'BossBar', 'Prompt', 'Menu'];
const cards = readdirSync(join(home, 'components')).filter(d => existsSync(join(home, 'components', d, 'preview.html')) && d !== 'Cover');
for (const c of cards) if (!ORDER.includes(c)) throw new Error('add ' + c + ' to ORDER in build.mjs');
const own = text => text.replace(/<!--[\s\S]*?-->/g, '').replace(/^[\s\S]*?<body[^>]*>/i, '').replace(/<\/body>[\s\S]*$/i, '');
const about = d => { const file = `components/${d}/README.md`; return existsSync(join(home, file)) ? read(file).replace(/^#.*\n+/, '').split('\n\n')[0] : ''; };
// A card alone, as the design system page shows it.
const page = c => (c === 'Cover' ? read('components/Cover/preview.html').replace('<style>', `<link rel="stylesheet" href="${fonts}"><style>${css}`) : `<!doctype html><html lang="en"><head><meta charset="utf-8"><link rel="stylesheet" href="${fonts}"><style>${css}\n${read('components/bundle.css')}</style></head><body class="ln">${own(read(`components/${c}/preview.html`))}</body></html>`);

// Each card's ids belong to it alone, so every card gets its own small scope on the one page.
const title = { BellAttacks: 'The Bell\'s attacks', PlayerDisplay: 'Health and Light', BossBar: 'Boss bar', Spirits: 'Lantern Spirits', Fight: 'A fight', Bell: 'The Bell' };
const sections = ORDER.map(c => {
  const body = own(read(`components/${c}/preview.html`));
  const markup = body.replace(/<script>[\s\S]*<\/script>/, '').replace(/id="(\w+)"/g, `id="${c}-$1"`);
  const script = (body.match(/<script>([\s\S]*)<\/script>/) || ['', ''])[1].replace(/getElementById\('(\w+)'\)/g, `getElementById('${c}-$1')`);
  return `<section id="${c}"><h2>${title[c] || c}</h2><p class="lead">${about(c)}</p>${markup}<script>{${script}}</script></section>`;
}).join('\n');
write('index.html', `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Project Lantern design system</title>
<link rel="stylesheet" href="${fonts}">
<style>${css}
${read('components/bundle.css')}
main{max-width:1320px;margin:0 auto}
section{padding:40px 0}
h1{font:500 56px/64px "Texturina",Georgia,serif;margin:24px 0 8px}
h2{font:500 36px/44px "Texturina",Georgia,serif;margin:0 0 8px}
.lead{max-width:70ch;margin:0 0 20px;color:var(--mist);font-size:20px;line-height:30px}
.swatches{display:grid;grid-template-columns:repeat(auto-fill,minmax(280px,1fr));gap:16px 24px}
.swatches div{display:grid;grid-template-columns:64px 1fr;gap:12px;font-size:17px;line-height:23px;color:var(--mist)}
.swatches i{height:64px;border:1px solid var(--edge)}
.swatches b{display:block;color:var(--paper);font-size:19px}
</style></head>
<body class="ln"><main><h1>Project Lantern</h1><p class="lead">How the game looks and moves. Everything here is drawn and animated by code in <code>art/</code>. The rules are in <code>README.md</code>.</p>
<script src="components/bundle.js"></script>
${sections}
<section id="Colours"><h2>Colours</h2><p class="lead">Checked with <code>tools/check-colours.mjs</code>, also for the three kinds of colour blindness.</p><div class="swatches">${tokens.color.tokens.map(t => `<div><i style="background:var(--${t.name})"></i><span><b>${t.name}</b>${t.usage}</span></div>`).join('')}</div></section>
</main></body></html>
`);
if (process.argv.includes('--cards')) for (const c of [...cards, 'Cover']) if (existsSync(join(home, 'components', c, 'preview.html'))) write(`cards-${c}.tmp.html`, page(c).replace('</head>', '<script src="components/bundle.js"></script></head>'));
console.log('Built the bundle and index.html with', ORDER.length, 'cards.');
