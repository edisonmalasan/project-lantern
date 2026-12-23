// Runs the game's own drawing code step by step in made-up scenes, and writes down every picture it shows.
// look.mjs compiles this together with the drawing code and paints the result.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using FishNet.Object;
using Lantern;
using UnityEngine;
using UnityEngine.Rendering;

sealed class Spirit
{
    public GameObject thing;
    public LanternMovement movement;
    public LanternVitals vitals;
    public LanternTether tether;
    public LanternBlade blade;
    public LanternGhost ghost;
    public GhostView ghostView;
    public NetworkObject network;
    public SpriteRenderer body;
    public LineRenderer line;
    /// <summary>Where its thread holds on, or none.</summary>
    public Func<Vector3> holds;

    /// <summary>Goes there at that speed, as its owner's PC would show it.</summary>
    public void At(float x, float y, float speedX = 0, float speedY = 0, bool grounded = true, bool dashing = false)
    {
        thing.transform.position = new Vector3(x, y);
        movement.Velocity = new Vector2(speedX, speedY);
        movement.IsGrounded = grounded;
        movement.IsDashing = dashing;
        if (speedX != 0) movement.Facing = Mathf.Sign(speedX);
    }
}

/// <summary>A scene: what is in it, what happens at each step, and the moments to look at.</summary>
sealed class Stage
{
    public readonly BellBoss Boss;
    public readonly Transform Bell;
    public readonly SpriteRenderer Clapper, HoldGlow;
    public readonly BellLook Look;
    private readonly List<Spirit> spirits = new();
    public readonly TetherTarget[] Hooks = new TetherTarget[3];
    private readonly BellSettings settings = BellSettings.Current;
    private readonly RoomLook room;
    private float startsAt;

    public Stage(bool withBell = true)
    {
        GameObject.Everything.Clear();
        Time.time = 10;
        Camera.main = new GameObject("Camera").AddComponent<Camera>();

        // As in Resources/BossArena.prefab.
        Transform arena = new GameObject("BossArena").transform;
        arena.gameObject.AddComponent<RoomBounds>();
        foreach ((string name, float x, float y, float wide, float high) in new[] { ("Floor", 0f, -0.5f, 30f, 1f), ("LeftWall", -14.5f, 6f, 1f, 13f), ("RightWall", 14.5f, 6f, 1f, 13f), ("LeftLedge", -8f, 2.6f, 4f, 0.4f), ("RightLedge", 8f, 2.6f, 4f, 0.4f), ("Rail", 0f, 12f, 28f, 0.2f) })
            Sprite(Child(name, arena, x, y, wide, high), 0);
        foreach ((int i, float x, float y) in new[] { (0, -8f, 6f), (1, 0f, 5.5f), (2, 8f, 6f) })
        {
            GameObject hook = Child("Hook", arena, x, y, 0.45f, 0.45f);
            Sprite(hook, -10);
            Hooks[i] = hook.AddComponent<TetherTarget>();
            Hooks[i].glow = Sprite(Child("glow", hook.transform, 0, 0, 2.4f, 2.4f), -11);
        }
        room = arena.gameObject.AddComponent<RoomLook>();
        if (!withBell) return;

        // As in Resources/BellBoss.prefab.
        var root = new GameObject("BellBoss");
        Boss = root.AddComponent<BellBoss>();
        Bell = Child("Bell", root.transform, 0, 6.6f, 1, 1).transform;
        SpriteRenderer body = Sprite(Child("Body", Bell, 0, 0, 2.4f, 3.2f), 0);
        Clapper = Sprite(Child("Clapper", Bell, 0, -2.05f, 0.8f, 0.9f), -1);
        HoldGlow = Sprite(Child("glow", Child("WeakPoint", Bell, 0, -0.8f, 1, 1).transform, 0, 0, 1.2f, 1.2f), 3);
        HoldGlow.enabled = false;
        GameObject snare = Child("Snare", root.transform, 0, 0, 1, 1);
        snare.AddComponent<BoxCollider2D>().size = new Vector2(1.2f, 1.2f);
        Boss.Snare = snare.AddComponent<Damageable>();
        Look = new BellLook { gameObject = root };
        Set(Look, "bell", Bell); Set(Look, "body", body); Set(Look, "clapper", Clapper);
        root.Parts.Add(Look);
        GameObject.Call(Look, "Awake");
    }

    private static void Set(object thing, string field, object value) =>
        thing.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(thing, value);

    private static GameObject Child(string name, Transform parent, float x, float y, float sx, float sy)
    {
        var made = new GameObject(name);
        made.transform.SetParent(parent, false);
        made.transform.localPosition = new Vector3(x, y);
        made.transform.localScale = new Vector3(sx, sy, 1);
        return made;
    }

    private static SpriteRenderer Sprite(GameObject thing, int order)
    {
        var made = thing.AddComponent<SpriteRenderer>();
        made.sortingOrder = order;
        return made;
    }

    /// <summary>As in Resources/LanternSpirit.prefab.</summary>
    public Spirit Add(float x, float y, bool isHosts, bool isOwn, float facing = 1)
    {
        var s = new Spirit { thing = Child("LanternSpirit", null, x, y, 0.8f, 0.8f) };
        s.body = Sprite(s.thing, 5);
        s.body.color = new Color(1, 0.85f, 0.4f);
        s.network = s.thing.AddComponent<NetworkObject>(); s.network.IsOwner = isOwn;
        s.movement = s.thing.AddComponent<LanternMovement>(); s.movement.Facing = facing;
        s.vitals = s.thing.AddComponent<LanternVitals>();
        s.tether = s.thing.AddComponent<LanternTether>();
        s.blade = s.thing.AddComponent<LanternBlade>();
        s.ghost = s.thing.AddComponent<LanternGhost>();
        s.ghostView = s.thing.AddComponent<GhostView>();
        s.line = new GameObject("Tether line").AddComponent<LineRenderer>(); s.line.enabled = false;
        s.line.gameObject.AddComponent<ThreadLook>();
        spirits.Add(s);
        typeof(SpiritLook).GetMethod("Show", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(s.thing.AddComponent<SpiritLook>(), new object[] { isOwn, isHosts });
        return s;
    }

    public void Attack(BellMove move, float from, float to, float speed = 1, params float[] gaps)
    {
        Boss.Pattern = BellPattern.For(new BellOrder { Move = move, FromX = from, ToX = to, Speed = speed, Gaps = gaps }, settings);
        startsAt = Time.time;
    }

    public void Rest() => Boss.Pattern = null;

    /// <summary>The hook that pressing the Tether button would take, as TetherTarget.Highlight shows it.</summary>
    public void Choose(TetherTarget hook)
    {
        hook.IsHighlighted = true;
        hook.glow.transform.localScale *= 1.5f;
        hook.glow.color = new Color(hook.glow.color.r, hook.glow.color.g, hook.glow.color.b, hook.glow.color.a * 2.5f);
    }

    /// <summary>A thread from this player to a target, as LanternTether has it. gold: while it passes Light.</summary>
    public void Thread(Spirit from, TetherTarget to, Func<Vector3> place, bool gold = false)
    {
        from.tether.Shown = to;
        from.holds = place;
        from.line.widthMultiplier = gold ? 0.22f : 0.1f;
        from.line.startColor = gold ? new Color(1f, 0.8f, 0.2f, 0.95f) : new Color(0.65f, 0.95f, 1f, 0.95f);
    }

    public void Step(float seconds = 1 / 60f)
    {
        Time.deltaTime = Time.unscaledDeltaTime = seconds;
        Time.time += seconds;
        if (Boss != null)
        {
            Boss.PatternTime = Time.time - startsAt;
            Vector2 rim = Boss.Pattern != null ? Boss.Pattern.Rim(Boss.PatternTime) : new Vector2(Bell.localPosition.x, settings.hangHeight);
            float tilt = Boss.Pattern != null ? Boss.Pattern.Tilt(Boss.PatternTime) : 0;
            Bell.localPosition = new Vector3(rim.x, rim.y + settings.bellSize.y / 2);
            Bell.localRotation = Quaternion.Euler(0, 0, tilt);
            HoldGlow.enabled = Boss.CanPullWeakPoint;
        }
        var parts = GameObject.Everything.ToArray().SelectMany(g => g.Parts.ToArray()).OfType<MonoBehaviour>().ToList();
        foreach (MonoBehaviour part in parts) GameObject.Call(part, "Update");
        foreach (MonoBehaviour part in parts.OrderBy(p => p.GetType().GetCustomAttribute<DefaultExecutionOrderAttribute>()?.Order ?? 0))
        {
            // LanternTether places the lines after the figures.
            if (part is ThreadLook thread)
                foreach (Spirit s in spirits)
                    if (s.line.gameObject == thread.gameObject)
                    {
                        s.line.enabled = s.holds != null;
                        if (s.holds == null) continue;
                        s.line.SetPosition(0, s.thing.GetComponent<SpiritFigure>().Heart); s.line.SetPosition(1, s.holds());
                    }
            if (part.enabled) GameObject.Call(part, "LateUpdate");
        }
    }

    /// <summary>The boxes that hurt now, as BellPattern has them: the middle, then half the size.</summary>
    private IEnumerable<float[]> Hurts()
    {
        if (Boss?.Pattern == null) yield break;
        float time = Boss.PatternTime;
        bool bell = Boss.Pattern is SweepPattern sweep && sweep.IsSwinging(time) || Boss.Pattern is SlamPattern slam && time >= slam.Warning && time < slam.Lands + SlamPattern.ImpactSeconds;
        Vector2 rim = Boss.Pattern.Rim(time);
        if (bell) yield return new[] { rim.x, rim.y + settings.bellSize.y / 2, settings.bellSize.x / 2 - 0.15f, settings.bellSize.y / 2 - 0.15f };
        if (Boss.Pattern is SlamPattern waves)
            foreach (Bounds wave in waves.Waves(time)) yield return new[] { wave.center.x, wave.center.y, wave.extents.x, wave.extents.y };
    }

    private static float Depth(Transform at) => at == null ? 0 : at.localPosition.z + Depth(at.parent);

    /// <summary>Every picture on the screen now, from back to front.</summary>
    public object Frame(float x, float y, float width, float height, string row = null)
    {
        // A closer look is still taken from where the camera would be.
        Camera.main.transform.position = new Vector3(Mathf.Clamp(x, -2.55f, 2.55f), 6);
        GameObject.Call(room, "LateUpdate");
        var shown = new List<(int, int, int, float, object)>();
        int turn = 0;
        foreach (GameObject thing in GameObject.Everything)
            foreach (SpriteRenderer s in thing.Parts.OfType<SpriteRenderer>())
            {
                turn++;
                if (!s.enabled || s.forceRenderingOff || !thing.IsSeen || s.sprite == null || s.color.a <= 0) continue;
                SortingGroup group = s.GetComponentInParent<SortingGroup>();
                Rect r = s.sprite.rect;
                shown.Add((group?.sortingOrder ?? s.sortingOrder, group == null ? 0 : GameObject.Everything.IndexOf(group.gameObject), s.sortingOrder, turn - Depth(thing.transform) * 1e6f, new
                {
                    o = group?.sortingOrder ?? s.sortingOrder, n = thing.name + "/" + s.sprite.name, t = s.sprite.texture.name, r = new[] { r.x, r.y, r.width, r.height }, p = new[] { s.sprite.pivot.x, s.sprite.pivot.y }, u = s.sprite.ppu,
                    m = thing.transform.Matrix(), c = new[] { s.color.r, s.color.g, s.color.b, s.color.a }, f = s.sharedMaterial?.Flash ?? 0
                }));
            }
        return new { row, view = new[] { x, y, width, height }, hurts = Hurts().ToArray(), shapes = shown.OrderBy(q => q.Item1).ThenBy(q => q.Item2).ThenBy(q => q.Item3).ThenBy(q => q.Item4).Select(q => q.Item5).ToArray() };
    }
}

static class Program
{
    static int Main(string[] a)
    {
        Resources.Folder = a[0];
        var made = new Dictionary<string, object>();
        foreach (MethodInfo scene in typeof(Scenes).GetMethods(BindingFlags.Static | BindingFlags.Public))
            if (a.Length < 3 || a.Skip(2).Contains(scene.Name))
                made[scene.Name] = ((IEnumerable<object>)scene.Invoke(null, null)).ToArray();
        File.WriteAllText(a[1], JsonSerializer.Serialize(made, new JsonSerializerOptions { IncludeFields = true }));
        return 0;
    }
}
