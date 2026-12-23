using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// How the Bell looks on this PC. It only reads BellBoss, and nothing in the game reads it. The drawings are in
    /// Resources/Drawn. Every warning changes the bell's shape as well as its colour, and nothing flashes fast.
    ///
    /// The Bell's own transform is what can hit and be hit, and it is left alone. All the drawn parts hang under one
    /// child called Look, which may squash, sway and jolt. BellLook.Attacks.cs draws what the attacks do in the room.
    /// </summary>
    [RequireComponent(typeof(BellBoss))]
    public sealed partial class BellLook : MonoBehaviour, IShowsHits
    {
        // The size the Bell is drawn at.
        private const float DrawnWidth = 2.4f, DrawnHeight = 3.2f;
        // How often the light in it wells up while the Clapper breaks, per second. No more than three.
        private const float BreakFlashes = 2f;
        // How white a hit turns it. It is big, so not all the way: its face still shows.
        private const float HitWhite = 0.7f;
        // How far the chain starts above the bell, in the ring of its crown, and the length of two of its links.
        private const float ChainAbove = 0.46f, ChainLink = 0.377f;
        // How fast the broken lip opens and shuts, in whole ways a second.
        private const float LipSpeed = 8f;
        // The Clapper lags behind the bell and swings on, but stays by the box that can be hit.
        private const float ClapperMost = 14f, ClapperLag = 1.1f, ClapperBeats = 1.5f, ClapperFades = 0.13f;
        private const float JoltSeconds = 0.3f, JoltSide = 0.07f, JoltTurn = 2.5f;

        // Dangers: none of these is the colour of a player, a hook or a thread.
        private static readonly Color SlamColour = new Color32(243, 68, 59, 255);
        private static readonly Color SweepColour = new Color32(233, 80, 177, 255);
        private static readonly Color TollColour = new Color32(195, 144, 255, 255);
        private static readonly Color SnareColour = new Color32(254, 125, 29, 255);
        private static readonly Color ThreadColour = new Color32(99, 226, 255, 255);
        private static readonly Color MetalLight = new Color32(255, 226, 150, 255);
        // The metal keeps its own colours at white. Broken it is a little duller, and beaten it is cold.
        private static readonly Color Cracked = new Color(0.9f, 0.9f, 0.93f);
        private static readonly Color Dead = new Color(0.45f, 0.58f, 0.8f);
        private static readonly Color Dark = new Color(0.12f, 0.14f, 0.18f);

        [SerializeField] private Transform bell;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer clapper;

        private BellBoss boss;
        private AudioSource speaker;
        private PictureSheet metal, dangers;
        private Material material;
        private HitFlash flash, clapperFlash;

        private Transform look;
        private SpriteRenderer halo, outline, paleLine, hours, wound, leftEye, rightEye, lip, leftLip, rightLip;
        private SpriteRenderer core, ready, fin, diamond, clapperPicture, clapperGlow, trolley;
        private SpriteRenderer[] teeth;
        private readonly List<SpriteRenderer> links = new();

        private BellPhase phase;
        private float phaseSince, joltedAt = -10f, joltWay = 1f, opened;
        private float clapperAngle, clapperSpeed, clapperWasAt;
        private int clapperHits;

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

        /// <summary>The boss bar and the hint, which the display shows, are hidden while the pause menu is open.</summary>
        public bool IsTextShown => !PauseMenu.IsCovering;

        private static BellSettings Settings => BellSettings.Current;

        private void Awake()
        {
            boss = GetComponent<BellBoss>();
            boss.Defeated += PlayWinSound;
            metal = PictureSheet.For("bell");
            dangers = PictureSheet.For("dangers");
            material = SpiritPictures.NewMaterial(clapper.sharedMaterial);

            look = new GameObject("Look").transform;
            look.SetParent(bell, false);
            // The saved square becomes the drawn body.
            body.transform.SetParent(look, false);
            body.transform.localPosition = Above(0f);
            body.transform.localScale = Vector3.one;
            body.sprite = metal["body"];
            body.sharedMaterial = material;

            halo = Part("Halo", dangers["glow"], -3);
            halo.transform.localScale = Vector3.one * 3.3f;
            fin = Part("Fin", metal["hand"], -1);
            outline = Part("Outline", metal["outline"], 1);
            paleLine = Part("PaleLine", metal["pale-line"], 1);
            hours = Part("Hours", metal["hours"], 1);
            leftEye = Part("LeftEye", metal["eye-closed"], 1);
            leftEye.transform.localScale = new Vector3(-1f, 1f, 1f);
            rightEye = Part("RightEye", metal["eye-closed"], 1);
            wound = Part("Wound", metal["wound"], 2);
            lip = Part("Lip", metal["lip"], 3, -1.3f);
            leftLip = Part("LeftLip", metal["lip-half"], 3);
            rightLip = Part("RightLip", metal["lip-half"], 3);
            diamond = Part("Diamond", metal["diamond"], 3, 1.18f);
            core = Part("Core", dangers["glow"], 4);
            ready = Part("Ready", metal["ready"], 3, -0.8f);
            teeth = new SpriteRenderer[5];
            for (int i = 0; i < teeth.Length; i++)
                teeth[i] = Part("Tooth", metal["tooth"], -1);

            // The saved square of the Clapper is what the code hits, holds and switches off. A child is what is seen.
            clapper.color = Faded(clapper.color, 0f);
            clapperPicture = Shape("ClapperPicture", clapper.transform, metal["clapper"], -1);
            Vector3 box = clapper.transform.localScale;
            clapperPicture.transform.localScale = new Vector3(1f / box.x, 1f / box.y, 1f);
            clapperGlow = Shape("ClapperGlow", clapper.transform, dangers["glow"], -2);
            trolley = Shape("Trolley", transform, metal["trolley"], -2);
            trolley.enabled = true;

            // The glow of the point the Tether can hold, which BellWeakPoint switches on.
            var hold = bell.Find("WeakPoint/glow").GetComponent<SpriteRenderer>();
            hold.sprite = dangers["glow"];
            hold.color = Faded(ThreadColour, 0.4f);
        }

        private void OnDestroy()
        {
            boss.Defeated -= PlayWinSound;
            Destroy(material);
            Destroy(snareMaterial);
        }

        /// <summary>The Bell was hit: it turns white for a moment and jolts, first one way and then the other.</summary>
        public void Flinch(HitFlash how)
        {
            flash = how;
            joltedAt = Time.time;
            joltWay = -joltWay;
        }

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
            float share = warning ? time / pattern.Warning : 1f;
            if (phase != boss.Phase)
            {
                phase = boss.Phase;
                phaseSince = Time.time;
            }

            float grown = Grown(pattern, time);
            Pose(pattern, warning, time, share);
            Colour(pattern, grown);
            ShowParts(pattern, warning, time, share, grown);
            SwingClapper(pattern, time);
            DrawChain();
            DrawAttack(pattern, warning, time, share);
            DrawEffects(pattern, time);
        }

        /// <summary>How far the bell shows its attack, from 0 to 1. It grows early in the warning and fades once the danger is over.</summary>
        private static float Grown(BellPattern pattern, float time) => pattern switch
        {
            SlamPattern slam when time < slam.Lands => Smooth(time / slam.Warning * 2.4f),
            SlamPattern slam => 1f - Smooth((time - slam.Lands - 0.1f) / 0.3f),
            SweepPattern sweep when time < sweep.Warning || sweep.IsSwinging(time) => Smooth(time / sweep.Warning * 2.4f),
            SweepPattern sweep => 1f - Smooth((time - SwingEnds(sweep)) / 0.18f),
            TollPattern toll when time < LastRing(toll) => Smooth(time / toll.Warning * 1.3f),
            TollPattern toll => 1f - Smooth((time - LastRing(toll) - 0.15f) / 0.5f),
            SnarePattern => Smooth(time / 0.4f) * (0.88f + 0.12f * Mathf.Sin(time * 4f)),
            _ => 0f
        };

        private static float SwingEnds(SweepPattern sweep) => sweep.Length - Settings.sweepRiseSeconds;

        private static float LastRing(TollPattern toll) => toll.Warning + (toll.Count - 1) * Settings.ringSpacingSeconds;

        /// <summary>
        /// Squash, sway and jolt. The bell is scaled from its lower edge and swings from its chain. While it hurts it is
        /// drawn upright, and never smaller than what hurts.
        /// </summary>
        private void Pose(BellPattern pattern, bool warning, float time, float share)
        {
            float wide = 1f, tall = 1f, turn = 0f, inPhase = Time.time - phaseSince;
            switch (pattern)
            {
                case SlamPattern when warning:
                    // Draws itself up before it drops.
                    wide = 1f - 0.04f * Smooth(share * 3f - 2f);
                    tall = 1f + 0.05f * Smooth(share * 3f - 2f);
                    break;
                case SlamPattern slam when time < slam.Lands:
                    (wide, tall) = (0.93f, 1.12f);
                    break;
                case SlamPattern slam:
                    float squash = Settle(time - slam.Lands, 5f, 13f);
                    (wide, tall) = (1f + 0.1f * squash, 1f - 0.13f * squash);
                    turn = Sway(time - slam.StuckUntil, 5f, 2.2f, 5f);
                    break;
                case SweepPattern sweep when sweep.IsSwinging(time):
                    (wide, tall) = (1.06f, 0.96f);
                    break;
                case SweepPattern sweep when !warning:
                    turn = sweep.Direction * Sway(time - SwingEnds(sweep), 16f, 1.6f, 4f);
                    break;
                case TollPattern toll:
                    for (int ring = 0; ring < toll.Count; ring++)
                    {
                        // It swells as each ring leaves, and hums on.
                        float hum = Settle(time - toll.Warning - ring * Settings.ringSpacingSeconds, 7f, 9f);
                        wide += 0.09f * hum;
                        tall -= 0.05f * hum;
                    }
                    break;
                case null when phase == BellPhase.Breaking:
                    turn = Sway(inPhase, 6f, 3f, 3.4f);
                    break;
                case null when phase == BellPhase.Defeated:
                    // Beaten, it hangs crooked.
                    turn = 9f * Smooth(inPhase / 0.9f) + Sway(inPhase, 6f, 1.4f, 2.4f);
                    break;
                case null:
                    turn = 0.9f * Mathf.Sin(Time.time * 1.3f);
                    break;
            }

            float jolted = Time.time - joltedAt;
            float jolt = jolted < JoltSeconds ? Settle(jolted, 7f, 11f) * joltWay : 0f;

            Quaternion lean = Quaternion.Euler(0f, 0f, turn + JoltTurn * jolt);
            Vector2 size = Settings.bellSize;
            look.localPosition = new Vector3(JoltSide * jolt, size.y / 2f) + lean * new Vector3(0f, -size.y);
            look.localRotation = lean;
            look.localScale = new Vector3(wide * size.x / DrawnWidth, tall * size.y / DrawnHeight, 1f);
        }

        private void Colour(BellPattern pattern, float grown)
        {
            Color hue = HueOf(pattern);
            Color rest = phase == BellPhase.Defeated ? Dead : boss.IsClapperBroken ? Cracked : Color.white;
            body.color = Color.Lerp(rest, hue, 0.3f * grown);
            lip.color = leftLip.color = rightLip.color = Color.Lerp(rest, hue, 0.6f * grown);

            Tint(halo, hue, 0.3f * grown);
            Tint(outline, hue, grown);
            Tint(paleLine, Color.Lerp(hue, Color.white, 0.82f), grown);
            Tint(hours, TollColour, pattern is TollPattern ? 0.3f + 0.7f * grown : 0f);

            material.SetFloat("_Flash", Mathf.Max(flash != null ? HitWhite * flash.Strength : 0f, 0.1f * Breaks()));
        }

        /// <summary>The light that wells up in it while the Clapper breaks, from 0 to 1.</summary>
        private float Breaks() => phase == BellPhase.Breaking
            ? 0.5f - 0.5f * Mathf.Cos((Time.time - phaseSince) * BreakFlashes * 2f * Mathf.PI)
            : 0f;

        private static Color HueOf(BellPattern pattern) => pattern switch
        {
            SlamPattern => SlamColour,
            SweepPattern => SweepColour,
            TollPattern => TollColour,
            SnarePattern => SnareColour,
            _ => Color.white
        };

        private void ShowParts(BellPattern pattern, bool warning, float time, float share, float grown)
        {
            bool broken = boss.IsClapperBroken, open = boss.IsWeakPointOpen, beaten = phase == BellPhase.Defeated;

            string eye = beaten || phase == BellPhase.Waiting ? "eye-closed" : pattern switch
            {
                SlamPattern when grown > 0f => "eye-slam",
                SweepPattern when grown > 0f => "eye-sweep",
                TollPattern when grown > 0f => "eye-toll",
                SnarePattern => "eye-snare",
                _ => "eye-open"
            };
            rightEye.sprite = metal[eye];
            leftEye.sprite = metal[broken && eye != "eye-closed" ? "eye-dim" : eye];
            leftEye.enabled = rightEye.enabled = true;

            // Slam: the lip flares wide and teeth come out under it.
            bool slamming = pattern is SlamPattern slam && time < slam.Lands;
            float flare = slamming ? 1f + 0.32f * grown : 1f;
            for (int i = 0; i < teeth.Length; i++)
            {
                teeth[i].enabled = slamming;
                teeth[i].transform.localPosition = Above(-1.56f) + new Vector3((i - 2) * 0.46f * flare, 0f);
                teeth[i].transform.localScale = new Vector3(1f, Mathf.Max(0.05f, grown), 1f);
            }

            // The whole lip, until the Clapper breaks: then it is two pieces, wider apart while open.
            lip.enabled = !broken;
            lip.transform.localScale = new Vector3(flare, 1f, 1f);
            leftLip.enabled = rightLip.enabled = wound.enabled = broken;
            opened = Mathf.MoveTowards(opened, open ? 1f : 0f, LipSpeed * Time.deltaTime);
            PlaceLip(rightLip, 1f, flare);
            PlaceLip(leftLip, -1f, flare);
            wound.sprite = metal[open && !beaten ? "wound-open" : "wound"];
            // Beaten, the light in it goes out.
            wound.color = beaten ? Color.Lerp(Color.white, Dark, (Time.time - phaseSince) / MoteSeconds) : Color.white;

            // Sweep: a clock hand sticks out of the side it is about to swing towards. It is gone before it swings.
            fin.enabled = warning && pattern is SweepPattern;
            if (fin.enabled)
            {
                float side = ((SweepPattern)pattern).Direction, length = grown * (1f - Smooth((share - 0.85f) / 0.15f));
                fin.transform.localPosition = Above(-0.58f) + new Vector3(side * 0.96f, 0f);
                fin.transform.localRotation = Quaternion.Euler(0f, 0f, -8f * side);
                fin.transform.localScale = new Vector3(side * length, 1f, 1f);
            }

            diamond.enabled = pattern is SnarePattern;
            diamond.transform.localScale = Vector3.one * (0.6f + 0.6f * grown);

            // Toll: a light grows inside. The light in the wound is another one, in the colour of the thread.
            float ringing = pattern is TollPattern ? grown : 0f, stolen = open ? 0.45f : 0.7f * Breaks();
            core.enabled = (stolen > 0f || ringing > 0f) && !beaten;
            core.transform.localPosition = Above(stolen > 0f ? -0.8f : -1.5f);
            core.transform.localScale = Vector3.one * (stolen > 0f ? 1.4f + 0.1f * Mathf.Sin(Time.time * 5f) : 0.6f + 0.9f * ringing);
            core.color = stolen > 0f ? Faded(ThreadColour, stolen) : Faded(TollColour, 0.75f * ringing);
            // A thread can take hold of it now.
            ready.enabled = boss.CanPullWeakPoint && !open;
            ready.transform.localScale = Vector3.one * (0.85f + 0.07f * Mathf.Sin(Time.time * 5f));

            clapper.enabled = clapperPicture.enabled = !broken;
            // Hitting the Clapper starts the fight, so it glows while the Bell waits.
            clapperGlow.enabled = phase == BellPhase.Waiting && !broken;
            clapperGlow.color = Faded(MetalLight, 0.32f + 0.1f * Mathf.Sin(Time.time * 2.6f));
        }

        private void PlaceLip(SpriteRenderer half, float side, float flare)
        {
            half.transform.localPosition = Above(-1.3f) + new Vector3(side * Mathf.Lerp(0.06f, 0.16f, opened) * flare, 0f);
            half.transform.localRotation = Quaternion.Euler(0f, 0f, side * Mathf.Lerp(7f, 15f, opened));
            half.transform.localScale = new Vector3(side * flare, 1f, 1f);
        }

        /// <summary>The Clapper hangs loose. Each ring of a Toll strikes it, and so does the blade.</summary>
        private void SwingClapper(BellPattern pattern, float time)
        {
            float x = bell.position.x, seconds = Mathf.Min(Time.deltaTime, 0.05f);
            float moving = seconds > 0f ? (x - clapperWasAt) / seconds : 0f;
            clapperWasAt = x;
            float target = Mathf.Clamp(moving * ClapperLag, -ClapperMost, ClapperMost);
            // While the Bell waits it swings a little, to be noticed: hitting it starts the fight.
            if (phase == BellPhase.Waiting)
                target += 4f * Mathf.Sin(Time.time * 1.7f);
            if (pattern is TollPattern toll)
            {
                float since = time - toll.Warning, ring = Mathf.Floor(since / Settings.ringSpacingSeconds);
                if (since >= 0f && ring < toll.Count && since - ring * Settings.ringSpacingSeconds < 0.14f)
                    target = ring % 2f == 0f ? ClapperMost : -ClapperMost;
            }
            if (clapperFlash == null)
                clapper.TryGetComponent(out clapperFlash);
            if (clapperFlash != null && clapperFlash.Shown != clapperHits)
            {
                clapperHits = clapperFlash.Shown;
                clapperSpeed += clapperHits % 2 == 0 ? 160f : -160f;
            }

            const float Beat = 2f * Mathf.PI * ClapperBeats;
            clapperSpeed += (Beat * Beat * (target - clapperAngle) - 2f * ClapperFades * Beat * clapperSpeed) * seconds;
            clapperAngle = Mathf.Clamp(clapperAngle + clapperSpeed * seconds, -ClapperMost, ClapperMost);
            clapperPicture.transform.SetPositionAndRotation(
                look.position, look.rotation * Quaternion.Euler(0f, 0f, clapperAngle));
        }

        private void DrawChain()
        {
            // Hung from the crown, so that the links move with the bell, up to the trolley on the rail.
            float rail = transform.position.y + BossArena.RailHeight;
            Vector3 top = look.TransformPoint(0f, DrawnHeight + ChainAbove, 0f);
            int used = 0;
            for (float y = top.y + ChainLink / 2f; y < rail; y += ChainLink)
            {
                SpriteRenderer link = Pooled(links, used++, "Chain", metal["chain"], -2);
                float up = (y - top.y) / (rail - top.y);
                link.transform.position = new Vector3(Mathf.Lerp(top.x, bell.position.x, up), y);
            }
            HideFrom(links, used);
            trolley.transform.position = new Vector3(bell.position.x, rail);
        }

        /// <summary>A place on the bell, measured up from its middle, for something under Look, which sits at the lower edge.</summary>
        private static Vector3 Above(float middle) => new Vector3(0f, DrawnHeight / 2f + middle, 0f);

        /// <summary>A hidden part of the bell itself, which moves and turns white with it.</summary>
        private SpriteRenderer Part(string what, Sprite sprite, int order, float above = 0f)
        {
            SpriteRenderer part = Shape(what, look, sprite, order);
            part.transform.localPosition = Above(above);
            part.sharedMaterial = material;
            return part;
        }

        private SpriteRenderer Shape(string what, Transform parent, Sprite sprite, int order)
        {
            var shape = new GameObject(what).AddComponent<SpriteRenderer>();
            shape.transform.SetParent(parent, false);
            shape.sprite = sprite;
            shape.sharedMaterial = clapper.sharedMaterial;
            shape.sortingOrder = body.sortingOrder + order;
            shape.enabled = false;
            return shape;
        }

        private SpriteRenderer Pooled(List<SpriteRenderer> pool, int index, string what, Sprite sprite, int order)
        {
            if (index == pool.Count)
                pool.Add(Shape(what, transform, sprite, order));
            SpriteRenderer shape = pool[index];
            shape.sprite = sprite;
            shape.sortingOrder = body.sortingOrder + order;
            shape.enabled = true;
            return shape;
        }

        private static void HideFrom(List<SpriteRenderer> pool, int used)
        {
            for (int i = used; i < pool.Count; i++)
                pool[i].enabled = false;
        }

        private static void Tint(SpriteRenderer part, Color colour, float strength)
        {
            part.enabled = strength > 0.01f;
            part.color = Faded(colour, strength);
        }

        private static float Smooth(float share) => Mathf.SmoothStep(0f, 1f, share);

        /// <summary>Rings like struck metal: 1 at first, then swinging so many times a second and dying away.</summary>
        private static float Settle(float since, float beats, float fades) =>
            since < 0f ? 0f : Mathf.Cos(since * beats * 2f * Mathf.PI) * Mathf.Exp(-since * fades);

        /// <summary>The same as an angle that starts from upright.</summary>
        private static float Sway(float since, float degrees, float beats, float fades) =>
            since < 0f ? 0f : degrees * Mathf.Sin(since * beats * 2f * Mathf.PI) * Mathf.Exp(-since * fades);
    }
}
