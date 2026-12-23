using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// How the Bell and its attacks look on this PC, from plain squares. It only reads BellBoss. What hurts or
    /// can be hit is a box, and is drawn as one; only the light inside is round.
    /// Every warning changes the bell's shape as well as its colour, and nothing flashes fast.
    /// </summary>
    [RequireComponent(typeof(BellBoss))]
    public sealed class BellLook : MonoBehaviour
    {
        private const int PiecesPerRing = 72;
        // The Clapper's flashes while breaking, per second. No more than three.
        private const float BreakFlashes = 2f;
        // Drawn this far above the bell to be in front of the players, who are above the rest of it.
        private const int OverPlayers = 10;
        // Arrows along a path are this far apart, so that several are on any screen.
        private const float ArrowSpacing = 4f;

        private static readonly Color Bronze = new Color(0.62f, 0.5f, 0.3f);
        private static readonly Color Steel = new Color(0.36f, 0.42f, 0.52f);
        // Dangers: none of these is the colour of a player, a hook or a thread.
        private static readonly Color SlamColour = new Color(0.92f, 0.2f, 0.18f);
        private static readonly Color SweepColour = new Color(1f, 0.35f, 0.68f);
        private static readonly Color TollColour = new Color(0.62f, 0.4f, 0.95f);
        private static readonly Color WeakColour = new Color(0.45f, 1f, 0.95f);
        private static readonly Color SnareColour = new Color(1f, 0.47f, 0.05f);
        private static readonly Color Dead = new Color(0.25f, 0.25f, 0.27f);

        [SerializeField] private Transform bell;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer clapper;
        [SerializeField] private Sprite round;

        private BellBoss boss;
        private AudioSource speaker;
        private SpriteRenderer lip, leftLip, rightLip, crown, core, chain, shadow, fin;
        private SpriteRenderer[] teeth, cracks;
        private SpriteRenderer mark, cage, path;
        private readonly List<SpriteRenderer> arrows = new();
        private readonly List<SpriteRenderer> dashes = new();
        private readonly List<SpriteRenderer> bindings = new();
        private readonly List<SpriteRenderer> waves = new();
        private readonly List<SpriteRenderer> dots = new();

        /// <summary>How many shapes of the current attack are on screen, apart from the bell itself.</summary>
        public int AttackShapes
        {
            get
            {
                int showing = (shadow.enabled ? 1 : 0) + (path.enabled ? 1 : 0);
                foreach (SpriteRenderer shape in arrows)
                    showing += shape.enabled ? 1 : 0;
                foreach (SpriteRenderer shape in dashes)
                    showing += shape.enabled ? 1 : 0;
                foreach (SpriteRenderer shape in waves)
                    showing += shape.enabled ? 1 : 0;
                foreach (SpriteRenderer shape in dots)
                    showing += shape.enabled ? 1 : 0;
                return showing;
            }
        }

        /// <summary>What the screen says while the Bell waits or once it is beaten, or nothing.</summary>
        public string Hint => !boss.IsSpawned ? ""
            : boss.Phase == BellPhase.Waiting ? UiText.HitTheClapper
            : boss.Phase == BellPhase.Defeated ? UiText.BellSilenced
            : "";

        /// <summary>How full the boss's health bar is, from 0 to 1, or less than 0 while there is no bar.</summary>
        public float HealthShare =>
            boss.IsSpawned && boss.Phase is BellPhase.Fighting or BellPhase.Breaking && boss.FullHealth > 0
                ? (float)boss.Health / boss.FullHealth
                : -1f;

        public int WinSoundsPlayed { get; private set; }

        /// <summary>The bar and the words are hidden while the pause menu is open.</summary>
        public bool IsTextShown => !PauseMenu.IsCovering;

        private static BellSettings Settings => BellSettings.Current;

        private void Awake()
        {
            boss = GetComponent<BellBoss>();
            boss.Defeated += PlayWinSound;
            Vector2 size = Settings.bellSize;
            body.transform.localScale = new Vector3(size.x, size.y, 1f);

            chain = Shape("Chain", transform, -2);
            shadow = Shape("Shadow", transform, -1);
            crown = Shape("Crown", bell, 1);
            crown.transform.localPosition = new Vector2(0f, size.y / 2f + 0.15f);
            crown.transform.localScale = new Vector3(size.x * 0.4f, 0.4f, 1f);
            lip = Shape("Lip", bell, 1);
            leftLip = Shape("LeftLip", bell, 1);
            rightLip = Shape("RightLip", bell, 1);
            core = Shape("Core", bell, 2);
            core.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            fin = Shape("Fin", bell, -1);
            mark = Shape("SnareMark", transform, OverPlayers);
            path = Shape("Path", transform, 1);
            teeth = new[] { Tooth(-0.3f), Tooth(0f), Tooth(0.3f) };
            cracks = new[] { Crack(0.1f, 0.9f, 25f), Crack(-0.15f, 0.2f, -30f), Crack(0.15f, -0.5f, 20f) };
        }

        private void OnDestroy() => boss.Defeated -= PlayWinSound;

        private void PlayWinSound()
        {
            if (speaker == null)
                speaker = gameObject.AddComponent<AudioSource>();
            speaker.PlayOneShot(WinSound.Clip, CombatSettings.Current.hitSoundVolume);
            WinSoundsPlayed++;
        }

        private void LateUpdate()
        {
            BellPattern pattern = boss.Pattern != null && boss.PatternTime >= 0f ? boss.Pattern : null;
            float time = pattern != null ? boss.PatternTime : 0f;
            bool warning = pattern != null && time < pattern.Warning;
            float grown = warning ? time / pattern.Warning : 1f;

            Colour(pattern);
            ShapeBell(pattern, warning, grown);
            DrawChain();
            DrawShadow(pattern, warning, grown);
            DrawPath(pattern, warning, time);
            DrawOrigin(pattern, warning, grown);
            DrawWaves(pattern, time);
            DrawRings(pattern, time);
            DrawSnare(grown);
        }

        /// <summary>A diamond over the marked player, then one band across the held one for each hit left.</summary>
        private void DrawSnare(float grown)
        {
            // Over the marked player, and at the edge of the screen while they or a held friend are off it.
            Camera view = Camera.main;
            Transform marked = boss.MarkedForSnare;
            if (marked == null && boss.Snared != null && !boss.Snared.IsOwner && view != null
                && Mathf.Abs(boss.Snared.transform.position.x - view.transform.position.x)
                    > view.orthographicSize * view.aspect)
                marked = boss.Snared.transform;
            mark.enabled = marked != null;
            if (mark.enabled)
            {
                Vector3 at = marked.position + Vector3.up * 1.5f;
                if (view != null)
                {
                    float reach = view.orthographicSize * view.aspect - 0.7f;
                    at.x = Mathf.Clamp(at.x, view.transform.position.x - reach, view.transform.position.x + reach);
                }
                mark.transform.position = at;
                mark.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
                mark.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 0.6f, grown);
                mark.color = SnareColour;
            }

            // On the Snare itself, so that a hit on it flashes. Its faint square is what the blade can hit.
            Vector2 area = boss.Snare.GetComponent<BoxCollider2D>().size;
            if (cage == null)
                cage = Shape("Cage", boss.Snare.transform, OverPlayers - 3);
            cage.enabled = boss.Snared != null;
            cage.transform.localScale = new Vector3(area.x, area.y, 1f);
            cage.color = new Color(SnareColour.r, SnareColour.g, SnareColour.b, 0.3f);

            int left = 0;
            if (boss.Snared != null)
                left = Mathf.CeilToInt((float)boss.Snare.Health / CombatSettings.Current.bladeDamage);
            for (int i = 0; i < left; i++)
            {
                SpriteRenderer band = Pooled(bindings, i, "Binding");
                band.transform.SetParent(boss.Snare.transform, false);
                band.sortingOrder = body.sortingOrder + OverPlayers - 2;
                band.transform.localPosition = new Vector2(0f, -0.25f + 0.25f * i);
                band.transform.localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? 20f : -20f);
                band.transform.localScale = new Vector3(area.x, 0.14f, 1f);
                band.color = SnareColour;
            }
            HideFrom(bindings, left);
        }

        /// <summary>The boss's health bar, or how to begin, at the top of the screen.</summary>
        private void OnGUI()
        {
            if (!IsTextShown)
                return;

            // Sized for a 720-line screen and scaled with the window, like the players' own display.
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float middle = Screen.width / scale / 2f;

            float share = HealthShare;
            if (share >= 0f)
            {
                GUI.color = new Color(0f, 0f, 0f, 0.6f);
                GUI.DrawTexture(new Rect(middle - 182f, 16f, 364f, 18f), Texture2D.whiteTexture);
                GUI.color = SlamColour;
                GUI.DrawTexture(new Rect(middle - 180f, 18f, 360f * share, 14f), Texture2D.whiteTexture);
            }
            GUI.color = Color.white;
            if (Hint.Length > 0)
                GUI.Box(new Rect(middle - 180f, 14f, 360f, 26f), Hint);
        }

        private void Colour(BellPattern pattern)
        {
            Color colour = boss.IsClapperBroken ? Steel : Bronze;
            colour = pattern switch
            {
                SlamPattern slam when boss.PatternTime < slam.Lands => SlamColour,
                SweepPattern => SweepColour,
                TollPattern => TollColour,
                SnarePattern => SnareColour,
                _ => colour
            };
            if (boss.Phase == BellPhase.Breaking)
                colour = Color.Lerp(colour, Color.white, 0.5f + 0.5f * Mathf.Sin(Time.time * BreakFlashes * 2f * Mathf.PI));
            if (boss.Phase == BellPhase.Defeated)
                colour = Dead;

            body.color = colour;
            crown.color = lip.color = leftLip.color = rightLip.color = Color.Lerp(colour, Color.black, 0.3f);
        }

        private void ShapeBell(BellPattern pattern, bool warning, float grown)
        {
            Vector2 size = Settings.bellSize;
            float bottom = -size.y / 2f;
            bool broken = boss.IsClapperBroken;
            bool open = boss.IsWeakPointOpen;

            // Slam: the lip flares wide and teeth come out under it.
            bool slamming = warning && pattern is SlamPattern;
            float flare = slamming ? 1f + 0.6f * grown : 1f;

            // The whole lip, until the Clapper breaks: then it is two pieces, wider apart while open.
            lip.enabled = !broken;
            leftLip.enabled = rightLip.enabled = broken;
            lip.transform.localPosition = new Vector2(0f, bottom + 0.2f);
            lip.transform.localScale = new Vector3(size.x * flare, 0.4f, 1f);
            float apart = size.x * (open ? 0.36f : 0.27f) * flare;
            float piece = size.x * (open ? 0.28f : 0.45f) * flare;
            Piece(leftLip, new Vector2(-apart, bottom + 0.2f), -14f, piece);
            Piece(rightLip, new Vector2(apart, bottom + 0.2f), 14f, piece);

            foreach (SpriteRenderer tooth in teeth)
            {
                tooth.enabled = slamming;
                tooth.color = SlamColour;
            }
            foreach (SpriteRenderer crack in cracks)
                crack.enabled = broken;

            // Sweep: a blade sticks out of the side it is about to swing towards.
            fin.enabled = pattern is SweepPattern && warning;
            if (fin.enabled)
            {
                float side = ((SweepPattern)pattern).Direction;
                fin.transform.localPosition = new Vector2(side * size.x * 0.55f, -size.y * 0.2f);
                fin.transform.localScale = new Vector3(1.6f * grown, 0.35f, 1f);
                fin.color = Color.white;
            }

            // Toll: a light grows inside. The open weak point is a bigger one, lower down, in its own colour.
            float glow = warning && pattern is TollPattern ? grown : pattern is TollPattern ? 1f : 0f;
            core.enabled = (open || glow > 0f) && boss.Phase != BellPhase.Defeated;
            core.transform.localPosition = new Vector2(0f, open ? -size.y / 4f : 0f);
            float width = open ? size.x * 0.55f : size.x * 0.6f * glow;
            core.transform.localScale = new Vector3(width, width, 1f);
            core.color = open ? WeakColour : Color.white;
            // A round light for the Toll, a diamond for the weak point.
            core.sprite = open ? body.sprite : round;

            clapper.enabled = !broken;
        }

        private void DrawChain()
        {
            // From the rail to the top of the bell.
            float rail = transform.position.y + BossArena.RailHeight;
            float top = bell.position.y + Settings.bellSize.y / 2f;
            float length = Mathf.Max(0f, rail - top);
            chain.enabled = boss.Phase != BellPhase.Defeated;
            chain.transform.position = new Vector3(bell.position.x, top + length / 2f);
            chain.transform.localScale = new Vector3(0.15f, length, 1f);
            chain.color = Steel;
        }

        /// <summary>Where a Slam will land.</summary>
        private void DrawShadow(BellPattern pattern, bool warning, float grown)
        {
            shadow.enabled = pattern is SlamPattern && (warning || boss.PatternTime < ((SlamPattern)pattern).Lands);
            if (!shadow.enabled)
                return;

            shadow.transform.localPosition = new Vector2(pattern.Order.ToX, 0.1f);
            shadow.transform.localScale = new Vector3(Settings.bellSize.x * Mathf.Lerp(0.4f, 1f, grown), 0.2f, 1f);
            shadow.color = new Color(SlamColour.r, SlamColour.g, SlamColour.b, 0.8f);
        }

        /// <summary>
        /// Everything a Sweep will hurt, or the floor a Slam's waves will run along, as tall as what will hurt,
        /// with arrows the way it goes. It crosses the whole room, so it is seen wherever the player stands.
        /// </summary>
        private void DrawPath(BellPattern pattern, bool warning, float time)
        {
            var sweep = warning ? pattern as SweepPattern : null;
            var slam = pattern is SlamPattern falling && time < falling.Lands ? falling : null;
            path.enabled = sweep != null || slam != null;
            int used = 0;
            if (path.enabled)
            {
                Bounds area = sweep != null ? sweep.Path : slam.WavePath;
                Color colour = sweep != null ? SweepColour : SlamColour;
                path.transform.localPosition = area.center;
                path.transform.localScale = new Vector3(area.size.x, Mathf.Max(0f, area.size.y), 1f);
                path.color = new Color(colour.r, colour.g, colour.b, 0.22f);

                if (sweep != null)
                {
                    for (float x = area.min.x + 2f; x < area.max.x - 1f; x += ArrowSpacing)
                        Arrow(ref used, new Vector2(x, area.center.y), sweep.Direction, 0.9f, colour);
                }
                else
                {
                    // A wave runs each way from where the bell lands.
                    for (int side = -1; side <= 1; side += 2)
                        for (float x = slam.Order.ToX + side * 3f; Mathf.Abs(x) < Settings.arenaHalfWidth - 0.5f;
                             x += side * ArrowSpacing)
                            Arrow(ref used, new Vector2(x, area.center.y), side, 0.35f, colour);
                }
            }
            HideFrom(arrows, used);
        }

        /// <summary>An arrow head of two bars, pointing left or right.</summary>
        private void Arrow(ref int used, Vector2 at, float way, float length, Color colour)
        {
            for (int half = -1; half <= 1; half += 2)
            {
                SpriteRenderer bar = Pooled(arrows, used++, "Arrow");
                bar.transform.localPosition = at + new Vector2(-way, half) * (length * 0.35f);
                bar.transform.localRotation = Quaternion.Euler(0f, 0f, -45f * half * way);
                bar.transform.localScale = new Vector3(length, length * 0.22f, 1f);
                bar.color = colour;
            }
        }

        /// <summary>
        /// Where a Toll's rings will come from: a broken circle that grows in the middle of the room, which
        /// every player can see while the bell may still be on its way there.
        /// </summary>
        private void DrawOrigin(BellPattern pattern, bool warning, float grown)
        {
            int used = 0;
            if (warning && pattern is TollPattern toll)
            {
                const int Count = 12;
                float radius = Mathf.Lerp(1f, 2.6f, grown);
                for (int i = 0; i < Count; i++)
                {
                    float degrees = i * 360f / Count;
                    float radians = degrees * Mathf.Deg2Rad;
                    SpriteRenderer dash = Pooled(dashes, used++, "Origin");
                    dash.transform.localPosition =
                        toll.Centre + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
                    dash.transform.localRotation = Quaternion.Euler(0f, 0f, degrees);
                    dash.transform.localScale = new Vector3(0.18f, Mathf.PI * radius / Count, 1f);
                    dash.color = TollColour;
                }
            }
            HideFrom(dashes, used);
        }

        private void DrawWaves(BellPattern pattern, float time)
        {
            int used = 0;
            if (pattern is SlamPattern slam)
            {
                foreach (Bounds wave in slam.Waves(time))
                {
                    SpriteRenderer shape = Pooled(waves, used++, "Wave");
                    shape.transform.localPosition = wave.center;
                    shape.transform.localScale = wave.size;
                    shape.color = SlamColour;
                }
            }
            HideFrom(waves, used);
        }

        private void DrawRings(BellPattern pattern, float time)
        {
            int used = 0;
            if (pattern is TollPattern toll)
            {
                for (int ring = 0; ring < toll.Count; ring++)
                {
                    float radius = toll.Radius(ring, time);
                    if (radius < 0f)
                        continue;

                    // The pieces share out what is left of the circle beside the gap.
                    float solid = 360f - Settings.ringGapDegrees;
                    float start = toll.Order.Gaps[ring] + Settings.ringGapDegrees / 2f;
                    for (int piece = 0; piece < PiecesPerRing; piece++)
                    {
                        float degrees = start + (piece + 0.5f) * solid / PiecesPerRing;
                        float radians = degrees * Mathf.Deg2Rad;
                        Vector2 at = toll.Centre + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
                        // Nothing under the floor or beyond the walls.
                        if (at.y < 0f || Mathf.Abs(at.x) > Settings.arenaHalfWidth)
                            continue;

                        SpriteRenderer shape = Pooled(dots, used++, "Ring");
                        shape.transform.localPosition = at;
                        shape.transform.localRotation = Quaternion.Euler(0f, 0f, degrees);
                        float along = radius * solid * Mathf.Deg2Rad / PiecesPerRing;
                        shape.transform.localScale = new Vector3(Settings.ringThickness, along * 1.1f, 1f);
                        shape.color = TollColour;
                    }
                }
            }
            HideFrom(dots, used);
        }

        private static void Piece(SpriteRenderer piece, Vector2 at, float degrees, float width)
        {
            piece.transform.localPosition = at;
            piece.transform.localRotation = Quaternion.Euler(0f, 0f, degrees);
            piece.transform.localScale = new Vector3(width, 0.4f, 1f);
        }

        private SpriteRenderer Tooth(float share)
        {
            SpriteRenderer tooth = Shape("Tooth", bell, 0);
            tooth.transform.localPosition = new Vector2(share * Settings.bellSize.x, -Settings.bellSize.y / 2f);
            tooth.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            tooth.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
            return tooth;
        }

        private SpriteRenderer Crack(float x, float y, float degrees)
        {
            SpriteRenderer crack = Shape("Crack", bell, 1);
            crack.transform.localPosition = new Vector2(x, y);
            crack.transform.localRotation = Quaternion.Euler(0f, 0f, degrees);
            crack.transform.localScale = new Vector3(0.18f, 1.1f, 1f);
            crack.color = new Color(0.08f, 0.06f, 0.08f);
            return crack;
        }

        private SpriteRenderer Pooled(List<SpriteRenderer> pool, int index, string what)
        {
            if (index == pool.Count)
                pool.Add(Shape(what, transform, 2));
            pool[index].enabled = true;
            return pool[index];
        }

        private static void HideFrom(List<SpriteRenderer> pool, int used)
        {
            for (int i = used; i < pool.Count; i++)
                pool[i].enabled = false;
        }

        /// <summary>A hidden square, drawn like the body.</summary>
        private SpriteRenderer Shape(string what, Transform parent, int order)
        {
            var shape = new GameObject(what).AddComponent<SpriteRenderer>();
            shape.transform.SetParent(parent, false);
            shape.sprite = body.sprite;
            shape.sharedMaterial = body.sharedMaterial;
            shape.sortingOrder = body.sortingOrder + order;
            // The crown and chain are always shown; the rest are switched on when needed.
            shape.enabled = what is "Crown" or "Chain";
            return shape;
        }
    }
}
