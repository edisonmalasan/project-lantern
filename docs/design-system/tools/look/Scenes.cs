// The scenes that look.mjs can paint. Each gives one or more moments: the middle of the view, its width and its height.
using System.Collections.Generic;
using Lantern;
using UnityEngine;

static class Scenes
{
    // As much as the camera shows.
    private const float Wide = 24.9f, High = 14f;

    private static void Run(Stage s, float seconds) { for (int i = 0; i < Mathf.RoundToInt(seconds * 60); i++) s.Step(); }

    /// <summary>What a Lantern Spirit does, one move to a row and seven moments of each.</summary>
    public static IEnumerable<object> Moves()
    {
        const float Fast = 8.5f, Floor = 0.4f;
        foreach ((string row, bool wick, float wait, float apart, System.Action<Stage, Spirit, float> does) in new (string, bool, float, float, System.Action<Stage, Spirit, float>)[]
        {
            ("Stand", true, 0.5f, 0.3f, (_, p, _) => p.At(0, Floor)),
            ("Run", true, 0.6f, 0.07f, (_, p, t) => p.At(-9 + t * Fast, Floor, Fast)),
            ("Turn", false, 0.5f, 0.05f, (_, p, t) => p.At(t < 0.5f ? -4 + t * Fast : 0.25f - (t - 0.5f) * Fast, Floor, t < 0.5f ? Fast : -Fast)),
            ("Jump, fall and land", true, 0.05f, 0.11f, (_, p, t) => { float up = 13.4f - 44 * t, y = Floor + 13.4f * t - 22 * t * t; p.At(-3 + t * 5, Mathf.Max(Floor, y), y > Floor ? 5 : 0, y > Floor ? up : 0, y <= Floor); }),
            ("Swing the blade", true, 0.42f, 0.04f, (_, p, t) => { p.At(0, Floor); if (At(t, 0.42f)) p.blade.Swing(SwingDirection.Right); }),
            ("Swing up", false, 0.42f, 0.04f, (_, p, t) => { p.At(0, Floor); if (At(t, 0.42f)) p.blade.Swing(SwingDirection.Up); }),
            ("Dash", false, 0.42f, 0.04f, (_, p, t) => { bool dash = t > 0.42f && t < 0.6f; p.At(-4 + Mathf.Clamp(t - 0.42f, 0, 0.18f) * 22, 1.6f, dash ? 22 : 0.1f, 0, false, dash); }),
            ("Get hurt", false, 0.42f, 0.06f, (_, p, t) => { p.At(0 - Mathf.Clamp(t - 0.42f, 0, 0.2f) * 6, Floor); if (At(t, 0.42f)) HitFlash.Show(p.thing); }),
            ("Heal", true, 0.6f, 0.15f, (_, p, _) => { p.At(0, Floor); p.vitals.ShowsHealing = true; }),
        })
        {
            var s = new Stage(withBell: false);
            Spirit player = s.Add(0, Floor, wick, wick);
            float time = 0, next = wait;
            for (int shown = 0; shown < 7;)
            {
                does(s, player, time); s.Step(); time += 1 / 60f;
                if (time < next) continue;
                next += apart; shown++;
                yield return s.Frame(player.thing.transform.position.x, player.thing.transform.position.y + 0.55f, 3.2f, 2.9f, row);
            }
        }
    }

    private static bool At(float time, float moment) => time <= moment && time + 1 / 60f > moment;

    /// <summary>Wick, the Host, strikes the Clapper while Reed swings on a thread: what each of the two sees at that moment.</summary>
    public static IEnumerable<object> SwingOwn() => Strikes(true);
    public static IEnumerable<object> SwingFriend() => Strikes(false);

    private static IEnumerable<object> Strikes(bool hostsScreen)
    {
        var s = new Stage();
        Spirit wick = s.Add(0.9f, 0.4f, true, hostsScreen, -1), reed = s.Add(-6, 3, false, !hostsScreen);
        TetherTarget held = s.Hooks[0];
        s.Thread(reed, held, () => held.transform.position);
        s.Boss.Phase = BellPhase.Waiting;
        for (int i = 0; i <= 40; i++)
        {
            float t = i / 60f, turn = -0.5f + t * 2.2f;
            wick.At(0.9f - t * 0.6f, 0.4f + 13.4f * t - 22 * t * t * 0.62f, -0.6f, 13.4f - 27 * t, false);
            reed.At(-8 + Mathf.Sin(turn) * 3.6f, 6 - Mathf.Cos(turn) * 3.6f, Mathf.Cos(turn) * 8, Mathf.Sin(turn) * 8, false);
            if (i == 34) wick.blade.Swing(SwingDirection.Up);
            if (i == 37) { s.Boss.Phase = BellPhase.Fighting; HitFlash.Show(s.Clapper.gameObject); if (hostsScreen) Sparks.Of(wick.thing).Hit(new Vector2(0.2f, 4.35f), Vector2.up); }
            s.Step();
        }
        yield return s.Frame(-1.5f, 6, Wide, High);
    }

    /// <summary>The warning, just before it falls, just landed, and the waves.</summary>
    public static IEnumerable<object> Slam()
    {
        var s = new Stage();
        s.Add(4.5f, 0.4f, true, true, -1); s.Add(-5f, 0.4f, false, false);
        Run(s, 0.5f); s.Attack(BellMove.Slam, 0, 2);
        Run(s, 0.35f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.33f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.2f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.25f); yield return s.Frame(0, 6, Wide, High);
    }

    public static IEnumerable<object> Sweep()
    {
        var s = new Stage();
        s.Add(4.5f, 0.4f, true, true, -1); s.Add(-5f, 0.4f, false, false);
        Run(s, 0.5f); s.Attack(BellMove.Sweep, 0, 11);
        Run(s, 0.3f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.25f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.35f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.9f); yield return s.Frame(0, 6, Wide, High);
    }

    public static IEnumerable<object> Toll()
    {
        var s = new Stage();
        s.Add(4.5f, 0.4f, true, true, -1); s.Add(-5f, 0.4f, false, false);
        Run(s, 0.5f); s.Attack(BellMove.Toll, 3, 0, 1, -90, -50, -130);
        Run(s, 0.45f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.4f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.45f); yield return s.Frame(0, 6, Wide, High);
        Run(s, 0.6f); yield return s.Frame(0, 6, Wide, High);
    }

    /// <summary>The diamond closes round a player who is marked, under the arrow head that marks their own; then the Snare holds.</summary>
    public static IEnumerable<object> Snare()
    {
        var s = new Stage();
        Spirit wick = s.Add(3, 0.4f, true, true, -1), reed = s.Add(-2, 0.4f, false, false);
        Run(s, 0.5f); s.Attack(BellMove.Snare, 0, 0);
        s.Boss.MarkedForSnare = wick.thing.transform;
        Run(s, 0.15f); yield return s.Frame(1, 5, Wide * 0.7f, High * 0.78f);
        Run(s, 0.8f); yield return s.Frame(1, 5, Wide * 0.7f, High * 0.78f);
        s.Boss.MarkedForSnare = null; s.Boss.Snared = wick.network; s.Boss.Snare.transform.position = wick.thing.transform.position;
        Run(s, 0.4f); yield return s.Frame(1, 5, Wide * 0.7f, High * 0.78f);
        s.Boss.Snare.Health = 1; reed.At(1.6f, 0.4f); reed.blade.Swing(SwingDirection.Right);
        HitFlash.Show(s.Boss.Snare.gameObject);
        Run(s, 0.04f); yield return s.Frame(1, 5, Wide * 0.7f, High * 0.78f);
    }

    /// <summary>The same four moments, close by.</summary>
    public static IEnumerable<object> SnareNear()
    {
        var s = new Stage();
        Spirit wick = s.Add(3, 0.4f, true, true, -1), reed = s.Add(1, 0.4f, false, true);
        Run(s, 0.5f); s.Attack(BellMove.Snare, 0, 0);
        s.Boss.MarkedForSnare = wick.thing.transform;
        Run(s, 0.15f); yield return s.Frame(2, 1.1f, 5, 3.4f);
        Run(s, 0.8f); yield return s.Frame(2, 1.1f, 5, 3.4f);
        s.Boss.MarkedForSnare = reed.thing.transform;
        Run(s, 0.02f); yield return s.Frame(2, 1.1f, 5, 3.4f);
        s.Boss.MarkedForSnare = null; s.Boss.Snared = wick.network; s.Boss.Snare.transform.position = wick.thing.transform.position;
        Run(s, 0.4f); yield return s.Frame(2, 1.1f, 5, 3.4f);
    }

    /// <summary>Hanging, awake, hit, broken, the four attacks and beaten.</summary>
    public static IEnumerable<object> Bell()
    {
        var s = new Stage();
        s.Boss.Phase = BellPhase.Waiting; Run(s, 0.4f); yield return Close(s);
        s.Boss.Phase = BellPhase.Fighting; Run(s, 0.4f); yield return Close(s);
        HitFlash.Show(s.Boss.gameObject); Run(s, 0.03f); yield return Close(s);
        s.Boss.Phase = BellPhase.Breaking; s.Boss.IsClapperBroken = true; Run(s, 0.2f); yield return Close(s);
        s.Boss.Phase = BellPhase.Fighting; Run(s, 0.5f); yield return Close(s);
        s.Attack(BellMove.Sweep, 0, 11); Run(s, 0.02f);
        s = new Stage(); s.Attack(BellMove.Toll, 0, 0, 1, -90, -50, -130); Run(s, 0.75f); yield return Close(s);
        s.Attack(BellMove.Snare, 0, 0); Run(s, 0.6f); yield return Close(s);
        s.Rest(); s.Boss.IsClapperBroken = true; s.Boss.Phase = BellPhase.Defeated; Run(s, 1f); yield return Close(s);
    }

    private static object Close(Stage s) => s.Frame(s.Bell.position.x, s.Bell.position.y - 0.4f, 6.4f, 6.4f);

    /// <summary>Stuck in the floor: closed, with the point that can be held, held by a thread, and getting up.</summary>
    public static IEnumerable<object> WeakPoint()
    {
        var s = new Stage();
        Spirit wick = s.Add(3.6f, 0.4f, true, true, -1), reed = s.Add(-2.2f, 0.4f, false, false);
        s.Boss.IsClapperBroken = true;
        Run(s, 0.4f); s.Attack(BellMove.Slam, 0, 0);
        Run(s, 0.95f); yield return s.Frame(0.6f, 2.6f, 10, 6.4f);
        s.Boss.CanPullWeakPoint = true; Run(s, 0.6f); yield return s.Frame(0.6f, 2.6f, 10, 6.4f);
        s.Boss.CanPullWeakPoint = false; s.Boss.IsWeakPointOpen = true;
        s.Thread(wick, s.Boss.gameObject.AddComponent<TetherTarget>(), () => s.Bell.TransformPoint(0, -0.8f, 0));
        Run(s, 0.3f); yield return s.Frame(0.6f, 2.6f, 10, 6.4f);
        reed.blade.Swing(SwingDirection.Right); HitFlash.Show(s.Boss.gameObject);
        Sparks.Of(reed.thing).Hit(new Vector2(-1.15f, 0.7f), Vector2.right);
        Run(s, 0.05f); yield return s.Frame(0.6f, 2.6f, 10, 6.4f);
    }

    /// <summary>The Clapper breaks, and the end: the light goes out of it.</summary>
    public static IEnumerable<object> Ends()
    {
        var s = new Stage();
        s.Add(2.4f, 0.4f, true, true, -1); s.Add(-2.4f, 0.4f, false, false);
        Run(s, 0.4f);
        s.Boss.Phase = BellPhase.Breaking; s.Boss.IsClapperBroken = true;
        Run(s, 0.12f); yield return s.Frame(0, 5, 14, 11);
        Run(s, 0.3f); yield return s.Frame(0, 5, 14, 11);
        s.Boss.Phase = BellPhase.Defeated;
        Run(s, 0.7f); yield return s.Frame(0, 5, 14, 11);
        Run(s, 0.8f); yield return s.Frame(0, 5, 14, 11);
    }

    /// <summary>A Ghost has to be found by its friend: Reed's in the open, in front of the middle pillar and at a ledge, and Wick's own in a Slam's warning.</summary>
    public static IEnumerable<object> Ghost()
    {
        foreach ((float x, float y, float friend) in new[] { (-3.6f, 1.6f, -1f), (0.1f, 1.9f, 3f), (-9.6f, 3.6f, -6.5f) })
        {
            var s = new Stage();
            s.Add(friend, 0.4f, true, true, -1);
            Spirit reed = s.Add(x, y, false, false);
            Fall(reed); Run(s, 0.8f);
            yield return s.Frame(Mathf.Max(x, -8.8f), 3, Wide / 2, High / 2);
        }
        var slam = new Stage();
        Spirit wick = slam.Add(3.6f, 1.1f, true, true, -1); slam.Add(6.5f, 0.4f, false, false, -1);
        Fall(wick); Run(slam, 0.5f); slam.Attack(BellMove.Slam, 0, 0);
        Run(slam, 0.68f); yield return slam.Frame(3, 3, Wide / 2, High / 2);
    }

    private static void Fall(Spirit player) { player.body.enabled = false; player.ghostView.ShowsGhost = true; }

    /// <summary>Everything that hurts, close by: a falling bell, one that swings each way, and the waves.</summary>
    public static IEnumerable<object> Hurts()
    {
        var s = new Stage();
        Run(s, 0.4f); s.Attack(BellMove.Slam, 0, 0);
        Run(s, 0.78f); yield return s.Frame(0, 3.4f, 8, 8);
        Run(s, 0.12f); yield return s.Frame(0, 3.4f, 8, 8);
        Run(s, 0.06f); yield return s.Frame(0, 3.4f, 8, 8);
        foreach (float to in new[] { 11f, -11f })
        {
            s = new Stage(); s.Add(1.5f, 0.4f, true, true);
            Run(s, 0.4f); s.Attack(BellMove.Sweep, 0, to);
            Run(s, 1.12f); yield return s.Frame(0, 3.4f, 8, 8);
        }
        Run(s, 0.55f); yield return s.Frame(-9, 3.4f, 8, 8);
    }

    /// <summary>The whole room at both ends of the camera's way, with the hook that would be taken.</summary>
    public static IEnumerable<object> Room()
    {
        var s = new Stage();
        s.Boss.Phase = BellPhase.Waiting;
        Spirit wick = s.Add(-11, 0.4f, true, true), reed = s.Add(-8.4f, 3.2f, false, false);
        s.Choose(s.Hooks[0]);
        Run(s, 0.5f); yield return s.Frame(-2.55f, 6, Wide, High);
        wick.At(11.5f, 0.4f); reed.At(8.4f, 3.2f);
        Run(s, 0.3f); yield return s.Frame(2.55f, 6, Wide, High);
    }

    /// <summary>What lasts a blink: a hit, a clink, dust, and a thread that snaps tight and passes Light. Seven moments of each.</summary>
    public static IEnumerable<object> Blinks()
    {
        foreach ((string row, float apart, System.Action<Stage, Spirit, Spirit> starts) in new (string, float, System.Action<Stage, Spirit, Spirit>)[]
        {
            ("Hit", 1 / 30f, (s, wick, _) => { wick.blade.Swing(SwingDirection.Right); Sparks.Of(wick.thing).Hit(new Vector2(1.1f, 0.6f), Vector2.right); }),
            ("Clink", 1 / 30f, (s, wick, _) => { wick.blade.Swing(SwingDirection.Right); Sparks.Of(wick.thing).Clink(new Vector2(1.1f, 0.6f), Vector2.left); }),
            ("Landing", 1 / 20f, (s, wick, _) => Sparks.Of(wick.thing).Puff(new Vector2(0, 0), 1)),
            ("A friend you aim at", 1 / 30f, (s, wick, reed) => { var friend = reed.thing.AddComponent<FriendTarget>(); friend.Belongs(reed.tether); s.Choose(friend); }),
            ("Thread to a friend", 1 / 30f, (s, wick, reed) => s.Thread(wick, reed.thing.AddComponent<TetherTarget>(), () => reed.thing.GetComponent<SpiritFigure>().Heart)),
            ("Passing Light", 1 / 30f, (s, wick, reed) => s.Thread(wick, reed.thing.AddComponent<TetherTarget>(), () => reed.thing.GetComponent<SpiritFigure>().Heart, true)),
        })
        {
            var s = new Stage(withBell: false);
            Spirit wick = s.Add(0, 0.4f, true, true), reed = s.Add(row.Contains("riend") || row.Contains("Light") ? 2.2f : 20, 0.4f, false, false, -1);
            Run(s, 0.4f); starts(s, wick, reed);
            for (int i = 0; i < 7; i++) { s.Step(); yield return s.Frame(1, 0.95f, 3.4f, 2.6f, row); Run(s, apart - 1 / 60f); }
        }
    }

    /// <summary>Six moments of a Slam as its bell lands, a few hundredths of a second apart.</summary>
    public static IEnumerable<object> Landing()
    {
        var s = new Stage();
        Run(s, 0.4f); s.Attack(BellMove.Slam, 0, 0);
        Run(s, 0.8f); yield return s.Frame(0, 3, 8, 7);
        for (int i = 0; i < 5; i++) { Run(s, 0.05f); yield return s.Frame(0, 3, 8, 7); }
    }
}
