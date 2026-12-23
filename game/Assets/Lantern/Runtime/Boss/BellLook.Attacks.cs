using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// What the Bell's attacks look like in the room: the warnings, the waves and rings, the Snare, and dust and shards.
    /// What hurts is drawn as large as the box or ring that hurts. Every danger has a dark edge and a pale line, so that
    /// it can also be seen without its colour.
    /// </summary>
    public sealed partial class BellLook
    {
        // Behind the bell and the players, in front of the bell, and over the players' heads.
        private const int Under = -3, Over = 4, OverPlayers = 10;
        private const int PiecesPerRing = 72;
        // The sizes in the drawings.
        private const float ToothWide = 0.5f, WaveWide = 0.6f, WaveHigh = 0.5f, RingThick = 0.5f, RingPiece = 0.32f;
        private const float EdgeWide = 0.4f, FlatWide = 0.16f, SnareWide = 1.2f;
        // The clock hands along the path of a Sweep: how far apart, and how fast they slide.
        private const float HandSpacing = 2.6f, HandSpeed = 4.2f;
        private const float DustSeconds = 0.7f, ShardSeconds = 0.8f, MoteSeconds = 2.3f;

        private static readonly Color DustColour = new Color32(143, 182, 181, 255);

        // The floor's edge breaks up round a bell that is stuck in it: where, how high, how far it leans and how wide.
        private static readonly Vector4[] Slabs =
        {
            new(-1.5f, 0.34f, 24f, 0.56f), new(-1.04f, 0.46f, -13f, 0.6f), new(-0.52f, 0.4f, 8f, 0.58f),
            new(0.04f, 0.45f, -9f, 0.62f), new(0.58f, 0.38f, 11f, 0.56f), new(1.08f, 0.47f, -16f, 0.58f),
            new(1.54f, 0.32f, -26f, 0.52f)
        };

        private SpriteRenderer shadow, strike, mark, cage;
        private Material snareMaterial;
        private readonly List<SpriteRenderer> path = new(), arrows = new(), origins = new(), bindings = new();
        private readonly List<SpriteRenderer> waves = new(), rings = new(), ends = new(), effects = new();

        /// <summary>How many shapes of the current attack are on screen, apart from the bell itself.</summary>
        public int AttackShapes
        {
            get
            {
                int showing = shadow != null && shadow.enabled ? 1 : 0;
                foreach (List<SpriteRenderer> pool in new[] { path, arrows, origins, waves, rings, ends })
                    foreach (SpriteRenderer shape in pool)
                        showing += shape.enabled ? 1 : 0;
                return showing;
            }
        }

        private void DrawAttack(BellPattern pattern, bool warning, float time, float share)
        {
            DrawLanding(pattern, time, share);
            DrawStrike(pattern, time);
            DrawPath(pattern, warning, time, share);
            DrawOrigin(pattern, warning, share);
            DrawWaves(pattern, time);
            DrawRings(pattern, time);
            DrawSnare(share);
        }

        /// <summary>Where a Slam will land: a column as wide as the bell.</summary>
        private void DrawLanding(BellPattern pattern, float time, float share)
        {
            if (shadow == null)
                shadow = Shape("Shadow", transform, dangers["slam-column"], Under);
            shadow.enabled = pattern is SlamPattern slam && time < slam.Lands;
            if (!shadow.enabled)
                return;

            shadow.transform.localPosition = new Vector2(pattern.Order.ToX, 0f);
            shadow.transform.localScale = new Vector3(Settings.bellSize.x / DrawnWidth, 1f, 1f);
            shadow.color = new Color(1f, 1f, 1f, 0.75f + 0.25f * share);
        }

        /// <summary>
        /// The sound a moving bell pushes along, for as long as the bell itself hurts. The bell is narrower at its top
        /// than the box that hurts, and this is as large as that box, so nobody is hurt by what looks like empty air.
        /// </summary>
        private void DrawStrike(BellPattern pattern, float time)
        {
            const float Rises = 0.1f, Fades = 0.12f;
            if (strike == null)
                strike = Shape("Strike", bell, dangers["strike-sweep"], Under + 1);
            float from = 0f, until = 0f;
            if (pattern is SlamPattern slam)
                (from, until) = (slam.Warning, slam.Lands + SlamPattern.ImpactSeconds);
            else if (pattern is SweepPattern sweep)
                (from, until) = (sweep.Warning, SwingEnds(sweep));

            // It gathers just before, is whole while it hurts, and fades after.
            float strength = until <= 0f ? 0f
                : time < from ? 1f - (from - time) / Rises
                : time < until ? 1f
                : 1f - (time - until) / Fades;
            Tint(strike, Color.white, Mathf.Clamp01(strength));
            if (!strike.enabled)
                return;

            Vector2 size = Settings.bellSize;
            strike.sprite = dangers[pattern is SlamPattern ? "strike-fall" : "strike-sweep"];
            strike.transform.localScale = new Vector3(
                size.x / DrawnWidth * (pattern is SweepPattern swung ? swung.Direction : 1f), size.y / DrawnHeight, 1f);
        }

        /// <summary>
        /// Everything a Sweep will hurt, or the floor a Slam's waves will run along, as tall as what will hurt. Both
        /// show the way it goes and cross the whole room, so they are seen wherever the player stands.
        /// </summary>
        private void DrawPath(BellPattern pattern, bool warning, float time, float share)
        {
            int used = 0, hands = 0;
            if (warning && pattern is SweepPattern sweep)
            {
                Bounds area = sweep.Path;
                SpriteRenderer band = Pooled(path, used++, "Path", dangers["flat"], Under);
                Place(band, area.center, new Vector2(area.size.x, area.size.y) / FlatWide);
                band.color = new Color(SweepColour.r, SweepColour.g, SweepColour.b, 0.22f + 0.08f * share);
                for (int side = -1; side <= 1; side += 2)
                {
                    SpriteRenderer edge = Pooled(path, used++, "Path", dangers["sweep-edge"], Under);
                    Place(edge, new Vector2(area.center.x, area.center.y + side * area.extents.y),
                        new Vector2(area.size.x / EdgeWide, side));
                    edge.color = new Color(1f, 1f, 1f, 0.8f + 0.2f * share);
                }

                float slide = Mathf.Repeat(sweep.Direction * time * HandSpeed, HandSpacing);
                for (float x = area.min.x - HandSpacing + slide; x < area.max.x; x += HandSpacing)
                {
                    // They come and go at the ends of the path, not at once.
                    float inside = Mathf.Min(x - area.min.x, area.max.x - x) - 0.5f;
                    if (inside <= 0f)
                        continue;
                    SpriteRenderer hand = Pooled(arrows, hands++, "Arrow", dangers["sweep-hand"], Under + 1);
                    Place(hand, new Vector2(x, area.center.y), new Vector2(sweep.Direction, 1f));
                    hand.color = new Color(1f, 1f, 1f, (0.8f + 0.2f * share) * Mathf.Clamp01(inside));
                }
            }
            else if (pattern is SlamPattern slam && time < slam.Lands)
            {
                Bounds area = slam.WavePath;
                for (float x = area.min.x + ToothWide / 2f; x < area.max.x; x += ToothWide)
                {
                    // As tall as the wave from the first moment, and leaning the way it will run.
                    SpriteRenderer tooth = Pooled(path, used++, "Path", dangers["slam-tooth"], Under + 1);
                    Place(tooth, new Vector2(x, 0f),
                        new Vector2(x < slam.Order.ToX ? -1f : 1f, area.size.y / WaveHigh));
                    tooth.color = new Color(1f, 1f, 1f, 0.6f + 0.4f * share);
                }
            }
            HideFrom(path, used);
            HideFrom(arrows, hands);
        }

        /// <summary>
        /// Where a Toll's rings will come from: the hours of a clock, growing in the middle of the room, which
        /// every player can see while the bell may still be on its way there.
        /// </summary>
        private void DrawOrigin(BellPattern pattern, bool warning, float share)
        {
            int used = 0;
            if (warning && pattern is TollPattern toll)
            {
                const int Count = 12;
                float radius = Mathf.Lerp(1f, 2.6f, share);
                for (; used < Count; used++)
                {
                    SpriteRenderer hour = Pooled(origins, used, "Origin", dangers["origin"], Over);
                    PlaceOnRing(hour, toll.Centre, radius, used * 360f / Count);
                    hour.transform.localScale = Vector3.one * Mathf.Lerp(0.9f, 1.4f, share);
                    hour.color = new Color(1f, 1f, 1f, 0.85f + 0.15f * share);
                }
            }
            HideFrom(origins, used);
        }

        private void DrawWaves(BellPattern pattern, float time)
        {
            int used = 0;
            if (pattern is SlamPattern slam)
                foreach (Bounds wave in slam.Waves(time))
                {
                    SpriteRenderer shape = Pooled(waves, used++, "Wave", dangers["wave"], Over);
                    Place(shape, new Vector2(wave.center.x, wave.min.y), new Vector2(
                        Mathf.Sign(wave.center.x - slam.Order.ToX) * wave.size.x / WaveWide, wave.size.y / WaveHigh));
                }
            HideFrom(waves, used);
        }

        /// <summary>Each ring is the minute track of a clock, as thick as what hurts, shut at both sides of its gap.</summary>
        private void DrawRings(BellPattern pattern, float time)
        {
            int used = 0, shut = 0;
            if (pattern is TollPattern toll)
                for (int ring = 0; ring < toll.Count; ring++)
                {
                    float radius = toll.Radius(ring, time);
                    if (radius < 0f)
                        continue;

                    // The pieces share out what is left of the circle beside the gap.
                    float solid = 360f - Settings.ringGapDegrees;
                    float start = toll.Order.Gaps[ring] + Settings.ringGapDegrees / 2f;
                    float thick = Settings.ringThickness;
                    float along = (radius + thick / 2f) * solid * Mathf.Deg2Rad / PiecesPerRing;
                    for (int piece = 0; piece < PiecesPerRing; piece++)
                    {
                        float degrees = start + (piece + 0.5f) * solid / PiecesPerRing;
                        // Also when only an end or an edge of it is in the room, because that hurts too.
                        if (!IsInRoom(toll.Centre, radius, degrees, (along + thick) / 2f))
                            continue;
                        // Each piece has one minute mark, and every sixth an hour mark.
                        SpriteRenderer shape = Pooled(
                            rings, used++, "Ring", dangers[piece % 6 == 3 ? "ring-hour" : "ring"], Over - 1);
                        PlaceOnRing(shape, toll.Centre, radius, degrees);
                        shape.transform.localScale = new Vector3(thick / RingThick, along / RingPiece * 1.02f, 1f);
                    }

                    for (int side = 0; side < 2; side++)
                    {
                        float degrees = start + side * solid;
                        if (!IsInRoom(toll.Centre, radius, degrees, thick / 2f))
                            continue;
                        // With the rings, so that the floor and walls hide it too, and a little nearer to the camera than they are.
                        SpriteRenderer end = Pooled(ends, shut++, "RingEnd", dangers["ring-end"], Over - 1);
                        PlaceOnRing(end, toll.Centre, radius, degrees);
                        end.transform.localPosition += Vector3.back * 0.01f;
                        end.transform.localScale = new Vector3(thick / RingThick, 1f, 1f);
                    }
                }
            HideFrom(rings, used);
            HideFrom(ends, shut);
        }

        /// <summary>A diamond that closes round the marked player, then one band across the held one for each hit left.</summary>
        private void DrawSnare(float share)
        {
            if (mark == null)
            {
                mark = Shape("SnareMark", transform, dangers["snare-mark"], OverPlayers);
                snareMaterial = SpiritPictures.NewMaterial(clapper.sharedMaterial);
                // On the Snare itself, so that a hit on it flashes. The faint box is what the blade can hit.
                cage = Shape("Cage", boss.Snare.transform, dangers["snare-cage"], OverPlayers - 3);
                cage.sharedMaterial = snareMaterial;
            }

            // Round the marked player, and at the edge of the screen while they or a held friend are off it.
            Camera view = Camera.main;
            Transform marked = boss.MarkedForSnare;
            if (marked == null && boss.Snared != null && !boss.Snared.IsOwner && view != null
                && Mathf.Abs(boss.Snared.transform.position.x - view.transform.position.x)
                    > view.orthographicSize * view.aspect)
                marked = boss.Snared.transform;
            mark.enabled = marked != null;
            if (mark.enabled)
            {
                Vector3 at = marked.position + Vector3.up * 0.16f;
                if (view != null)
                {
                    float reach = view.orthographicSize * view.aspect - 0.7f;
                    at.x = Mathf.Clamp(at.x, view.transform.position.x - reach, view.transform.position.x + reach);
                }
                mark.transform.position = at;
                // It stays under the arrow head that marks a player's own.
                mark.transform.localScale = Vector3.one * Mathf.Lerp(1.45f, 1f, Smooth(share));
            }

            cage.enabled = boss.Snared != null;
            Vector2 area = boss.Snare.GetComponent<BoxCollider2D>().size;
            cage.transform.localScale = new Vector3(area.x / SnareWide, area.y / SnareWide, 1f);

            int left = 0;
            if (boss.Snared != null)
            {
                left = Mathf.CeilToInt((float)boss.Snare.Health / CombatSettings.Current.bladeDamage);
                snareMaterial.SetFloat("_Flash", boss.Snare.TryGetComponent(out HitFlash hit) ? HitWhite * hit.Strength : 0f);
            }
            for (int i = 0; i < left; i++)
            {
                SpriteRenderer band = Pooled(bindings, i, "Binding", dangers["snare-band"], OverPlayers - 2);
                band.sharedMaterial = snareMaterial;
                band.transform.SetParent(boss.Snare.transform, false);
                band.transform.localPosition = new Vector2(0f, area.y * 0.25f * (1 - i));
                band.transform.localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? -13f : 13f);
                band.transform.localScale = new Vector3(area.x / SnareWide, 1f, 1f);
            }
            HideFrom(bindings, left);
        }

        /// <summary>Broken floor and dust round a Slam, shards when the Clapper breaks, and the light that leaves a beaten Bell.</summary>
        private void DrawEffects(BellPattern pattern, float time)
        {
            int used = 0;
            if (pattern is SlamPattern slam && time >= slam.Lands)
                BreakFloor(slam, time, ref used);

            float since = Time.time - phaseSince;
            if (phase == BellPhase.Breaking && since < ShardSeconds)
                ThrowShards(since / ShardSeconds, ref used);
            else if (phase == BellPhase.Defeated && since < MoteSeconds)
                LetLightGo(since / MoteSeconds, ref used);
            HideFrom(effects, used);
        }

        private void BreakFloor(SlamPattern slam, float time, ref int used)
        {
            float after = time - slam.Lands, x = slam.Order.ToX;
            float sunk = slam.IsStuck(time)
                ? Mathf.Clamp01(after / 0.05f)
                : Mathf.Clamp01(1f - (slam.Rim(time).y - Settings.slamStuckHeight) / 0.9f);
            for (int i = 0; sunk > 0f && i < Slabs.Length; i++)
            {
                Vector4 slab = Slabs[i];
                SpriteRenderer shape = Effect(ref used, metal["slab"], new Vector2(x + slab.x, 0f), Color.white);
                shape.transform.localRotation = Quaternion.Euler(0f, 0f, slab.z);
                shape.transform.localScale = new Vector3(slab.w / 0.52f, sunk * slab.y / 0.4f, 1f);
            }

            float gone = after / DustSeconds, spread = Mathf.Sqrt(Mathf.Clamp01(gone));
            // It rolls out along the floor to both sides, thick near the bell and thin at its ends.
            for (int i = 0; gone < 1f && i < 14; i++)
            {
                float way = i % 2 == 0 ? 1f : -1f, far = i / 14f, uneven = i * 5 % 7 / 7f;
                float reach = 0.9f + (0.2f + 2.6f * far) * spread;
                SpriteRenderer puff = Effect(ref used, dangers["puff"],
                    new Vector2(x + way * reach, 0.1f + (0.15f + 0.6f * uneven * (1f - far)) * spread),
                    Faded(DustColour, (0.6f - 0.3f * far) * (1f - gone) * (1f - gone)));
                float size = (1.3f - 0.6f * far + 0.5f * uneven) * (0.45f + 0.75f * spread);
                puff.transform.localScale = new Vector3(size * 1.25f, size * 0.85f, 1f);
            }
        }

        private void ThrowShards(float gone, ref int used)
        {
            Vector2 from = transform.InverseTransformPoint(clapper.transform.position);
            SpriteRenderer burst = Effect(ref used, dangers["glow"], from, Faded(ThreadColour, 0.8f * (1f - gone)));
            burst.transform.localScale = Vector3.one * (2.4f * (0.5f + gone));
            for (int i = 0; i < 9; i++)
            {
                // Each goes its own way and turns at its own speed.
                float uneven = i * 5 % 9 / 9f, angle = i * 40f * Mathf.Deg2Rad + uneven, far = 0.4f + (2.2f + 2.6f * uneven) * gone;
                var at = new Vector2(Mathf.Sin(angle) * far, -Mathf.Cos(angle) * far * 0.7f - 4.2f * gone * gone);
                SpriteRenderer shard = Effect(ref used, metal["shard"], from + at, Color.white);
                shard.transform.localRotation = Quaternion.Euler(0f, 0f, i * 77f + gone * (300f + 400f * uneven) * (i % 2 == 0 ? 1f : -1f));
                shard.transform.localScale = new Vector3(1.9f - 0.9f * uneven, 1.2f - 0.4f * uneven, 1f) * (1f - 0.6f * gone);
            }
        }

        private void LetLightGo(float gone, ref int used)
        {
            Vector2 from = transform.InverseTransformPoint(bell.position);
            for (int i = 0; i < 11; i++)
            {
                float risen = gone * 1.5f - i * 0.045f;
                if (risen <= 0f || risen >= 1f)
                    continue;
                var at = new Vector2(Mathf.Sin(i * 2.4f + risen * 5f) * 0.6f * (1f - risen * 0.4f), -0.8f + risen * 6.4f);
                SpriteRenderer mote = Effect(ref used, dangers["mote"], from + at, Faded(Color.white, 1f - risen * risen));
                mote.transform.localScale = Vector3.one * (1.5f - 0.7f * risen - i % 3 * 0.25f);
            }
        }

        private SpriteRenderer Effect(ref int used, Sprite sprite, Vector2 at, Color colour)
        {
            SpriteRenderer shape = Pooled(effects, used++, "Effect", sprite, Over);
            Place(shape, at, Vector2.one);
            // A little further from the camera, so that dust never covers a wave.
            shape.transform.localPosition = new Vector3(at.x, at.y, 0.01f);
            shape.color = colour;
            return shape;
        }

        /// <summary>Not further under the floor or beyond the walls than the margin.</summary>
        private static bool IsInRoom(Vector2 centre, float radius, float degrees, float margin)
        {
            Vector2 at = centre + Around(degrees) * radius;
            return at.y >= -margin && Mathf.Abs(at.x) <= Settings.arenaHalfWidth + margin;
        }

        private static Vector2 Around(float degrees) =>
            new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

        private static Color Faded(Color colour, float strength) => new Color(colour.r, colour.g, colour.b, strength);

        private static void Place(SpriteRenderer shape, Vector2 at, Vector2 scale)
        {
            shape.transform.localPosition = at;
            shape.transform.localRotation = Quaternion.identity;
            shape.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        }

        private static void PlaceOnRing(SpriteRenderer shape, Vector2 centre, float radius, float degrees)
        {
            shape.transform.localPosition = centre + Around(degrees) * radius;
            shape.transform.localRotation = Quaternion.Euler(0f, 0f, degrees);
        }
    }
}
