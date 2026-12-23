// Checks that the C# version of the motion gives the same numbers as the drawings do, for both characters, every move and the Ghost.
// It does not start Unity: it only borrows the C# compiler that comes with it.
//   node docs/design-system/tools/check-csharp.mjs
import { writeFileSync, mkdtempSync, rmSync, readdirSync } from 'node:fs';
import { createRequire } from 'node:module';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { tmpdir } from 'node:os';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url);
const Art = load(join(home, 'art/lantern-art.js')), Motion = load(join(home, 'art/lantern-motion.js')), Rig = load(join(home, 'art/lantern-rig.js'));
const lantern = join(home, '../../game/Assets/Lantern'), code = join(lantern, 'Runtime/Figure'), figures = join(lantern, 'Resources/Figures');
const sdk = join(process.env.UNITY_DATA || 'C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data', 'DotNetSdk');
const newest = (...path) => join(sdk, ...path, readdirSync(join(sdk, ...path)).filter(n => /^\d/.test(n)).sort((a, b) => a.localeCompare(b, 'en', { numeric: true })).pop());

// The same short performance for both: a move, a change of speed, then another move, with a swing laid over a run.
const names = Object.keys(Motion.CLIPS), runs = [];
for (const who of ['wick', 'reed']) names.forEach((move, i) => {
  const next = names[(i * 5 + 3) % names.length], act = i % 3 === 0 ? 'attack' : i % 3 === 1 ? 'throw' : null;
  const run = { who, move, next, act: act || '', health: 1 - (i % 5) / 5, frames: [] }, puppet = new Motion.Puppet();
  puppet.health = run.health;
  for (let f = 0; f < 90; f++) {
    const dt = f % 7 === 3 ? 0.034 : 1 / 60, ahead = 9 * Math.sin(f / 9 + i), up = 16 * Math.cos(f / 13 + i);
    if (f === 10) puppet.play(move, true);
    if (f === 30 && act) puppet.act(act);
    if (f === 55) puppet.play(next);
    if (f === 70) puppet.turn();
    puppet.update(dt, ahead, up);
    const revive = f / 90, clock = f * 0.05, list = places => places.map(p => ({ part: p.part, n: [p.x, p.y, p.turn, p.sx, p.sy, p.alpha] }));
    run.frames.push({ dt, ahead, up, revive, clock, places: list(Rig.place(who, puppet.pose)), ghost: list(Rig.placeGhost(who, puppet.pose, revive, clock)) });
  }
  runs.push(run);
});

const work = mkdtempSync(join(tmpdir(), 'lantern-check-'));
try {
  writeFileSync(join(work, 'runs.json'), JSON.stringify(runs));
  writeFileSync(join(work, 'Check.cs'), `
using System; using System.IO; using System.Collections.Generic; using System.Text.Json; using Lantern;
public class P { public string part; public float[] n; } public class F { public float dt, ahead, up, revive, clock; public P[] places, ghost; } public class R { public string who, move, next, act; public float health; public F[] frames; }
static class Check {
  static readonly JsonSerializerOptions O = new() { IncludeFields = true };
  static T Read<T>(string f) => JsonSerializer.Deserialize<T>(File.ReadAllText(f), O);
  static SpiritMove M(string s) => Enum.Parse<SpiritMove>(s, true);
  static int Main(string[] a) {
    var motion = Read<SpiritMotion>(Path.Combine(a[0], "motion.json")); var rigs = new Dictionary<string, SpiritRig>(); var places = new SpiritRig.Place[SpiritRig.Most];
    for (int i = 0; i < motion.moves.Length; i++) if (M(motion.moves[i].name) != (SpiritMove)i) { Console.WriteLine("The moves are in another order: " + motion.moves[i].name); return 1; }
    float worst = 0; string where = ""; int compared = 0, wrong = 0;
    foreach (R run in Read<R[]>(a[1])) {
      if (!rigs.TryGetValue(run.who, out SpiritRig rig)) rigs[run.who] = rig = Read<SpiritRig>(Path.Combine(a[0], run.who + ".json"));
      var puppet = new SpiritPuppet(motion) { Health = run.health };
      for (int f = 0; f < run.frames.Length; f++) {
        F frame = run.frames[f];
        if (f == 10) puppet.Play(M(run.move), true); if (f == 30 && run.act != "") puppet.Act(M(run.act)); if (f == 55) puppet.Play(M(run.next)); if (f == 70) puppet.Turn();
        puppet.Update(frame.dt, frame.ahead, frame.up);
        foreach (P[] wanted in new[] { frame.places, frame.ghost }) {
        int count = wanted == frame.ghost ? rig.ArrangeGhost(puppet.Pose, frame.revive, frame.clock, places) : rig.Arrange(puppet.Pose, places);
        if (count != wanted.Length) { Console.WriteLine($"{run.who} {run.move} frame {f}: {count} parts, not {wanted.Length}"); return 1; }
        for (int i = 0; i < count; i++) {
          var p = places[i]; var q = wanted[i]; if (p.Part != q.part) { Console.WriteLine($"{run.who} {run.move} frame {f}: {p.Part}, not {q.part}"); return 1; }
          float[] mine = { p.X, p.Y, p.Turn, p.ScaleX, p.ScaleY, p.Alpha };
          for (int k = 0; k < 6; k++) { float off = Math.Abs(mine[k] - q.n[k]); if (k == 2) off = Math.Abs(((off + 180) % 360) - 180); if (k > 2) off *= 50; compared++; if (off > 0.1f) wrong++; if (off > worst) { worst = off; where = $"{run.who} {run.move} frame {f} {q.part} number {k}"; } }
        } }
      }
    }
    Console.WriteLine($"Compared {compared} numbers. Largest difference {worst:0.0000} ({where}). {wrong} over 0.1.");
    return wrong == 0 ? 0 : 1;
  }
}`);
  const dotnet = join(sdk, 'dotnet.exe'), refs = join(newest('packs', 'Microsoft.NETCore.App.Ref'), 'ref');
  const lib = join(refs, readdirSync(refs)[0]), dll = join(work, 'check.dll'), runtime = readdirSync(join(sdk, 'shared/Microsoft.NETCore.App')).pop();
  try {
    // Unity compiles C# 9.
    execFileSync(dotnet, [join(newest('sdk'), 'Roslyn/bincore/csc.dll'), '-nologo', '-langversion:9', '-optimize', `-out:${dll}`, ...readdirSync(lib).filter(f => f.endsWith('.dll')).map(f => '-r:' + join(lib, f)), join(code, 'SpiritMotion.cs'), join(code, 'SpiritRig.cs'), join(work, 'Check.cs')], { stdio: 'pipe' });
  } catch (e) { console.log(String(e.stdout)); process.exit(1); }
  writeFileSync(join(work, 'check.runtimeconfig.json'), JSON.stringify({ runtimeOptions: { framework: { name: 'Microsoft.NETCore.App', version: runtime } } }));
  try { console.log(String(execFileSync(dotnet, [dll, figures, join(work, 'runs.json')])).trim()); } catch (e) { console.log(String(e.stdout)); process.exitCode = 1; }
} finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
