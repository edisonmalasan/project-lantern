// The scenes that look.mjs can paint. Each gives one or more moments: the middle of the view, its width and its height.
using System.Collections.Generic;
using Lantern;
using UnityEngine;

static class Scenes
{
    // As much as the camera shows.
    private const float Wide = 24.9f, High = 14f;

    private static void Run(Stage s, float seconds) { for (int i = 0; i < Mathf.RoundToInt(seconds * 60); i++) s.Step(); }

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
        wick.tether.Shown = s.Boss.gameObject.AddComponent<TetherTarget>();
        Run(s, 0.3f); s.Thread(wick, s.Bell.TransformPoint(0, -0.8f, 0)); yield return s.Frame(0.6f, 2.6f, 10, 6.4f);
        reed.blade.Swing(SwingDirection.Right); HitFlash.Show(s.Boss.gameObject);
        Run(s, 0.05f); s.Thread(wick, s.Bell.TransformPoint(0, -0.8f, 0)); yield return s.Frame(0.6f, 2.6f, 10, 6.4f);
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

    /// <summary>Six moments of a Slam as its bell lands, a few hundredths of a second apart.</summary>
    public static IEnumerable<object> Landing()
    {
        var s = new Stage();
        Run(s, 0.4f); s.Attack(BellMove.Slam, 0, 0);
        Run(s, 0.8f); yield return s.Frame(0, 3, 8, 7);
        for (int i = 0; i < 5; i++) { Run(s, 0.05f); yield return s.Frame(0, 3, 8, 7); }
    }
}
