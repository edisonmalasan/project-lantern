// Checks that the C# version of the players with masks gives the same numbers as the drawings do: where every part goes,
// for every mask, move and the Ghost, how high the fire reaches and where a thread begins. It does not start Unity:
// it only borrows a C# compiler, Unity's or the one of an installed .NET kit. GitHub runs it (.github/workflows/figures.yml).
//   node docs/design-system/tools/check-csharp.mjs
// With --breaks it also puts one mistake at a time into the C# and fails unless each of them is noticed.
import { writeFileSync, readFileSync, mkdtempSync, rmSync, readdirSync, existsSync } from 'node:fs';
import { createRequire } from 'node:module';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { tmpdir } from 'node:os';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url);
const Rig = load(join(home, 'art/mask-rig.js')), Moves = load(join(home, 'art/mask-motion.js')), Mask = load(join(home, 'art/mask-art.js'));
const lantern = join(home, '../../game/Assets/Lantern'), code = join(lantern, 'Runtime/Figure'), figures = join(lantern, 'Resources/Figures');
const unity = join(process.env.UNITY_DATA || 'C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data', 'DotNetSdk');
const sdk = existsSync(unity) ? unity : process.env.DOTNET_ROOT || (process.platform === 'win32' ? 'C:/Program Files/dotnet' : '/usr/share/dotnet');
const newest = (...path) => join(sdk, ...path, readdirSync(join(sdk, ...path)).filter(n => /^\d/.test(n)).sort((a, b) => a.localeCompare(b, 'en', { numeric: true })).pop());

const round = v => Math.round(v * 1e4) / 1e4;
const list = places => places.map(p => ({ part: p.part, n: [p.x, p.y, p.turn, p.sx, p.sy, p.alpha].map(round) }));

// Each mask with its own fire, and four with another's, one of them the fire of three tongues.
const who = [...Rig.FOUR.map(m => [m, m]), ['wick', 'reed'], ['reed', 'glim'], ['tallow', 'wick'], ['glim', 'tallow']];
const names = Object.keys(Moves.clipsFor('wick')), runs = [];
who.forEach(([mask, flame], w) => names.forEach((move, i) => {
  const seed = (w + i) % 4, next = names[(i * 4 + 3 + w) % names.length], act = ['attack', 'throw', ''][(i + w) % 3];
  const run = { mask, flame, seed, move, next, act, hit: (i + w) % 2 === 0, flames: [5, 3, 1, 0, 4][(i + w) % 5], frames: [] };
  const puppet = new Moves.MaskPuppet(mask, { flame, seed }), roof = [150, 187, 100, 0, 250][(i + w * 2) % 5];
  for (let f = 0; f < 110; f++) {
    // Steps that both kinds of number hold exactly, so that the drawings of the fire change in the same frame.
    const dt = f % 7 === 3 ? 1 / 32 : 1 / 64, ahead = f >= 85 && f < 95 ? 0 : 9 * Math.sin(f / 9 + i), up = 16 * Math.cos(f / 13 + i);
    const waits = f >= 90 && f < 100, under = f >= 35 && f < 65 ? roof : 0;
    if (f === 10) puppet.play(move, true);
    if (f === 20) puppet.flames = run.flames;
    if (f === 30 && act) puppet.act(act);
    if (f === 45 && run.hit) puppet.hit();
    if (f === 55) puppet.play(next);
    if (f === 70) puppet.turn();
    if (f === 75) puppet.flames = 5;
    if (waits) puppet.time -= dt;
    const q = puppet.update(dt, ahead, up, under || undefined);
    const revive = f % 40 === 39 ? 1 : (f % 40) / 40, clock = f * 0.05;
    const ghost = { strips: q.strips.slice(1, 4), head: q.head, flow: q.flow, own: q.own };
    const points = Rig.points(mask, puppet.pose), k = Rig.rig(mask);
    // Where a thread begins: in the open, under rock that comes down to the hand, beside a wall, and with only its tip in rock.
    const hand = points.Hand, solid = f % 4, at = solid === 1 ? hand[1] + 10 : solid === 2 ? hand[0] - 2 : 0;
    const rock = solid === 0 ? () => false : solid === 1 ? (x, y) => y <= at : solid === 2 ? (x, y) => x >= at : (x, y) => Math.hypot(x - hand[0], y - hand[1]) < 3;
    // How high the fire reaches in this pose in calm air.
    const hipY = -(k.hip + (puppet.pose.lift || 0) - (puppet.pose.crouch || 0)), lean = puppet.pose.lean * Math.PI / 180;
    const full = Mask.topOf(flame, 1, undefined, puppet.pose.head, Math.sin(lean) * k.body, hipY - Math.cos(lean) * k.body, puppet.tongues);
    const turn = puppet.pose.head * Math.PI / 180, ember = [k.ember[0] * Math.cos(turn) - k.ember[1] * Math.sin(turn), -k.ghostHeight + k.ember[0] * Math.sin(turn) + k.ember[1] * Math.cos(turn)];
    run.frames.push({ dt, ahead, up, roof: under, waits, revive, clock, solid, at: round(at),
      places: list(Rig.place(mask, q, { shape: flame })), ghost: list(Rig.placeGhost(mask, ghost, revive, clock, { shape: flame })),
      hand: hand.map(round), heart: points.Heart.map(round), ember: ember.map(round), thread: Rig.threadFrom(hand, rock).map(round), full: round(full) });
  }
  runs.push(run);
}));

// Sample the same hand at different rates of work, including the first and last blow.
const Dig = load(join(home, 'art/dig-motion.js')), strokes = [];
for (const [x, y] of [[1, 2], [-1, 1], [1, -1], [-1, -2]]) {
  for (const seconds of [0, 0.08, 0.66, 1.5]) for (const progress of [0, 0.17, 0.5, 0.92, 1]) {
    const name = (seconds ? 'dig' : 'place') + Dig.way(x, y), many = Dig.blows(seconds);
    const t = seconds ? Dig.phase(progress, many) : progress * Dig.CLIPS[name].length;
    const pose = Dig.sample(name, t, seconds ? Dig.reach(seconds, many) : 1);
    // As in build-parts, keep the upper arm and forearm. The third entry is not a joint.
    const arms = pose.arms.flatMap(([upper, lower]) => [upper, lower]);
    strokes.push({ x, y, name, seconds, progress, angles: [pose.lean, pose.head, ...arms, pose.weapon ?? 0] });
  }
}

// One mistake each: the file, what is right and what takes its place.
const BREAKS = [
  ['motion', 'seconds / 0.33', 'seconds / 0.75'],
  ['motion', 'seconds / blows / 0.2', 'seconds / blows / 0.04'],
  ['motion', 'oneArm = tethered ||', 'oneArm ='],
  ['motion', 'Pose.strips[i] * rig.Body.stripSpread', 'Pose.strips[i]'],
  ['motion', 'CrawlSeconds = 0.09f', 'CrawlSeconds = 0.11f'],
  ['motion', 'fire.breath * 0.6f', 'fire.breath * 0.5f'],
  ['motion', 'fire.hit * (1f - struck / fire.hitFor)', 'fire.hit'],
  ['motion', '+ 3f <= roof', '+ 30f <= roof'],
  ['motion', 'low <= 0.3f', 'low <= 0.6f'],
  ['motion', 'Soft = 2', 'Soft = 1'],
  ['motion', 'bits[i].Across = -bits[i].Across;', ''],
  ['rig', 'pose.lean * 0.92f', 'pose.lean * 0.9f'],
  ['rig', 'BoxHalf = 50f', 'BoxHalf = 40f'],
  ['rig', '-24f + 24f * size', '-20f + 20f * size'],
  ['rig', 'bool cut = solid(hand.x, hand.y);', 'bool cut = false;'],
];

const work = mkdtempSync(join(tmpdir(), 'lantern-check-'));
try {
  writeFileSync(join(work, 'runs.json'), JSON.stringify(runs));
  writeFileSync(join(work, 'strokes.json'), JSON.stringify(strokes));
  writeFileSync(join(work, 'Check.cs'), `
using System; using System.IO; using System.Collections.Generic; using System.Text.Json; using Lantern;
public class P { public string part; public float[] n; }
public class Stroke { public string name; public float x, y; public double seconds, progress; public float[] angles; }
public class F { public float dt, ahead, up, roof, revive, clock, at, full; public bool waits; public int solid; public P[] places, ghost; public float[] hand, heart, ember, thread; }
public class R { public string mask, flame, move, next, act; public int seed; public bool hit; public float flames; public F[] frames; }
static class Check {
  static readonly JsonSerializerOptions O = new() { IncludeFields = true };
  static T Read<T>(string f) => JsonSerializer.Deserialize<T>(File.ReadAllText(f), O);
  static SpiritMove M(string s) => Enum.Parse<SpiritMove>(s, true);
  static float worst; static string where = ""; static int compared, wrong;
  static void Near(float mine, float wanted, float scale, bool angle, string what) {
    float off = Math.Abs(mine - wanted); if (angle) off = Math.Abs(((off + 180f) % 360f) - 180f); off *= scale; compared++;
    if (!(off <= 0.1f)) wrong++; if (!(off <= worst)) { worst = off; where = what; }
  }
  static bool IsFire(string part) => part == "spark" || part == "core" || part.StartsWith("line") || part.StartsWith("fire");
  static int Main(string[] a) {
    var motion = Read<SpiritMotion>(Path.Combine(a[0], "mask-motion.json")); var rigs = new Dictionary<string, SpiritRig>(); var places = new SpiritRig.Place[SpiritRig.Most];
    for (int i = 0; i < motion.moves.Length; i++) if (M(motion.moves[i].name) != (SpiritMove)i) { Console.WriteLine("The moves are in another order: " + motion.moves[i].name); return 1; }
    if (motion.moves.Length != (int)SpiritMove.Gap) { Console.WriteLine("Another number of moves: " + motion.moves.Length); return 1; }
    foreach (var s in Read<Stroke[]>(Path.Combine(Path.GetDirectoryName(a[1]), "strokes.json"))) {
      var move = SpiritMotion.HandMove(s.x, s.y, s.seconds > 0);
      if (move != M(s.name)) { Console.WriteLine($"Wrong direction for {s.name}"); return 1; }
      var p = new SpiritPose();
      motion.SampleHand(move, s.seconds, s.progress, p);
      float[] got = { p.lean, p.head, p.arms[0], p.arms[1], p.arms[2], p.arms[3], p.weapon };
      for (int k = 0; k < got.Length; k++) Near(got[k], s.angles[k], 1f, true, $"{s.name} angle {k} at {s.progress}");
    }
    foreach (R run in Read<R[]>(a[1])) {
      string key = run.mask + " " + run.flame;
      if (!rigs.TryGetValue(key, out SpiritRig rig)) {
        var body = Read<SpiritRig.Sheet>(Path.Combine(a[0], $"body-{run.mask}-{run.mask}.json"));
        var fire = Read<SpiritRig.Sheet>(Path.Combine(a[0], $"fire-{run.flame}-{run.flame}.json"));
        rigs[key] = rig = new SpiritRig(body.rig, fire.tongues);
        var worker = new SpiritPuppet(motion, rig, run.mask, 0);
        var runner = new SpiritPuppet(motion, rig, run.mask, 0);
        worker.Play(SpiritMove.Run);
        runner.Play(SpiritMove.Run);
        worker.UseHand(SpiritMove.DigUp, "hand-bell-pick", 0.33, 1);
        worker.Update(0.07f, 4, 0, tethered: true);
        runner.Update(0.07f, 4, 0);
        if (!worker.TurnsToolOver || !worker.Pose.armed || worker.Tool != "hand-bell-pick") return 1;
        Near(worker.Pose.arms[2], 112, 1, true, "front arm digging");
        Near(worker.Pose.arms[0], runner.Pose.arms[0], 1, true, "back arm on thread");
        Near(worker.Pose.legs[0], runner.Pose.legs[0], 1, true, "running while digging");
        worker.Update(0.09f, 4, 0);
        if (worker.Tool != null || worker.TurnsToolOver) return 1;
        worker.UseHand(SpiritMove.PlaceUp, null, 0, 0);
        worker.Update(0.04f, 4, 0);
        worker.Update(0.04f, 4, 0);
        Near(worker.Pose.arms[2], 124, 1, true, "one push lasts beyond its first frame");
        if (worker.Pose.armed) return 1;
      }
      var puppet = new SpiritPuppet(motion, rig, run.mask, run.seed);
      int mostFlame = 0;
      for (int f = 0; f < run.frames.Length; f++) {
        F frame = run.frames[f]; string at = $"{key} {run.move} frame {f}";
        if (f == 10) puppet.Play(M(run.move), true); if (f == 20) puppet.Flames = run.flames; if (f == 30 && run.act != "") puppet.Act(M(run.act));
        if (f == 45 && run.hit) puppet.Hit(); if (f == 55) puppet.Play(M(run.next)); if (f == 70) puppet.Turn(); if (f == 75) puppet.Flames = 5;
        puppet.Waits = frame.waits;
        puppet.Update(frame.dt, frame.ahead, frame.up, frame.roof);
        foreach (P[] wanted in new[] { frame.places, frame.ghost }) {
          bool ghost = wanted == frame.ghost;
          int count = ghost ? rig.ArrangeGhost(puppet.Pose, frame.revive, frame.clock, places) : rig.Arrange(puppet.Pose, places);
          if (count != wanted.Length) { Console.WriteLine($"{at}{(ghost ? " ghost" : "")}: {count} parts, not {wanted.Length}"); return 1; }
          int core = -1, flames = 0; for (int i = 0; i < count; i++) if (places[i].Part == "core") core = i;
          for (int i = 0; i < count; i++) {
            var p = places[i]; var q = wanted[i]; if (p.Part != q.part) { Console.WriteLine($"{at}{(ghost ? " ghost" : "")}: {p.Part}, not {q.part}"); return 1; }
            // The fire is drawn apart from the body: the light round the head and all from there to the core, and of a Ghost only the fire itself.
            bool burns = ghost ? IsFire(p.Part) : i <= core;
            if (p.Flame != burns) { Console.WriteLine($"{at}: {p.Part} is on the wrong side of the body"); return 1; }
            if (p.Flame) flames++;
            float[] mine = { p.X, p.Y, p.Turn, p.ScaleX, p.ScaleY, p.Alpha };
            for (int k = 0; k < 6; k++) Near(mine[k], q.n[k], k > 2 ? 50f : 1f, k == 2, $"{at} {q.part} number {k}{(ghost ? " ghost" : "")}");
          }
          mostFlame = Math.Max(mostFlame, flames);
          if (count - flames > SpiritRig.Most - SpiritRig.MostFlame) { Console.WriteLine($"{at}: {count - flames} parts of the body"); return 1; }
        }
        (float x, float y) hand = rig.HandAt(puppet.Pose), heart = rig.HeartAt(puppet.Pose), ember = rig.EmberAt(puppet.Pose);
        Near(hand.x, frame.hand[0], 1f, false, at + " hand"); Near(hand.y, frame.hand[1], 1f, false, at + " hand");
        Near(heart.x, frame.heart[0], 1f, false, at + " heart"); Near(heart.y, frame.heart[1], 1f, false, at + " heart");
        Near(ember.x, frame.ember[0], 1f, false, at + " ember"); Near(ember.y, frame.ember[1], 1f, false, at + " ember");
        float edge = frame.at; var tip = (x: frame.hand[0], y: frame.hand[1]);
        Func<float, float, bool> solid = frame.solid == 0 ? (x, y) => false : frame.solid == 1 ? (x, y) => y <= edge : frame.solid == 2 ? (x, y) => x >= edge
          : (x, y) => (x - tip.x) * (x - tip.x) + (y - tip.y) * (y - tip.y) < 9f;
        (float x, float y) thread = SpiritRig.ThreadFrom((frame.hand[0], frame.hand[1]), solid);
        Near(thread.x, frame.thread[0], 1f, false, at + " thread"); Near(thread.y, frame.thread[1], 1f, false, at + " thread");
        Near(rig.FullHeight(puppet.Pose), frame.full, 1f, false, at + " full height");
      }
      if (mostFlame > SpiritRig.MostFlame) { Console.WriteLine($"{key}: {mostFlame} parts of fire"); return 1; }
    }
    Console.WriteLine($"Compared {compared} numbers. Largest difference {worst:0.0000} ({where}). {wrong} over 0.1.");
    return compared > 0 && wrong == 0 ? 0 : 1;
  }
}`);
  const dotnet = join(sdk, process.platform === 'win32' ? 'dotnet.exe' : 'dotnet'), refs = join(newest('packs', 'Microsoft.NETCore.App.Ref'), 'ref');
  const lib = join(refs, readdirSync(refs)[0]), dll = join(work, 'check.dll'), runtime = newest('shared', 'Microsoft.NETCore.App').split(/[\\/]/).pop();
  writeFileSync(join(work, 'check.runtimeconfig.json'), JSON.stringify({ runtimeOptions: { framework: { name: 'Microsoft.NETCore.App', version: runtime } } }));
  /** Compiles these two files and compares. */
  const compare = (motion, rig) => {
    try {
      // Unity compiles C# 9.
      execFileSync(dotnet, [join(newest('sdk'), 'Roslyn/bincore/csc.dll'), '-nologo', '-langversion:9', '-optimize', `-out:${dll}`, ...readdirSync(lib).filter(f => f.endsWith('.dll')).map(f => '-r:' + join(lib, f)), motion, rig, join(work, 'Check.cs')], { stdio: 'pipe' });
    } catch (e) { return { built: false, same: false, said: String(e.stdout) }; }
    try { return { built: true, same: true, said: String(execFileSync(dotnet, [dll, figures, join(work, 'runs.json')], { stdio: 'pipe' })).trim() }; } catch (e) { return { built: true, same: false, said: String(e.stdout).trim() || String(e.stderr).slice(0, 2000) }; }
  };
  const files = { motion: join(code, 'SpiritMotion.cs'), rig: join(code, 'SpiritRig.cs') };
  const whole = compare(files.motion, files.rig);
  console.log(whole.said);
  if (!whole.same) process.exitCode = 1;
  else if (process.argv.includes('--breaks')) {
    let noticed = 0;
    for (const [file, right, broken] of BREAKS) {
      const source = readFileSync(files[file], 'utf8');
      if (source.split(right).length !== 2) { console.log(`Not once in the code: ${right}`); process.exitCode = 1; continue; }
      const copy = join(work, 'Broken.cs');
      writeFileSync(copy, source.replace(right, broken));
      const result = compare(file === 'motion' ? copy : files.motion, file === 'rig' ? copy : files.rig);
      if (result.built && !result.same) noticed++;
      else process.exitCode = 1;
      console.log(`${!result.built ? 'DOES NOT COMPILE' : result.same ? 'NOT NOTICED' : 'noticed'}: ${right} -> ${broken}`);
    }
    console.log(`${noticed} of ${BREAKS.length} mistakes noticed.`);
  }
} finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
