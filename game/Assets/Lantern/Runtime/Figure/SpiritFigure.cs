using UnityEngine;
using UnityEngine.Rendering;

namespace Lantern
{
    /// <summary>
    /// The drawn figure of a Lantern Spirit on this screen. It is only a picture: it reads what this PC already
    /// knows, and nothing in the game reads it.
    ///
    /// It follows the Lantern Spirit's own SpriteRenderer, which stays but is see-through: when that is switched off
    /// the figure hides, and when that is held still by a hit the figure holds still too. A Ghost is drawn as the same
    /// character with its flame out.
    /// </summary>
    // Before the thread of light is drawn, which starts at the flame.
    [DefaultExecutionOrder(-20)]
    public sealed class SpiritFigure : MonoBehaviour, IShowsHits
    {
        // From the middle of the body to its feet.
        private const float Feet = 0.4f;
        // Slower than this it stands still.
        private const float RunsFrom = 1.2f;
        // It keeps running this long after it slows down, so that turning round does not pass through standing.
        private const float RunsOnFor = 0.05f;
        private const float LandSeconds = 0.14f;
        private const float SlashSeconds = 0.16f, SlashFadesFrom = 0.06f;
        // How often a dash leaves lines of light behind.
        private const float RushEvery = 0.03f;
        // How fast it must come down to raise dust, and to raise the most.
        private const float DustFrom = 3f, DustMost = 16f;
        // How far the blade reaches in the drawing of a swing, and how wide it is.
        private const float DrawnReach = 1.6f, DrawnWidth = 1f;
        // How far into a swing the blade is stretched out: the pose a hit holds still.
        private const float StruckAt = 0.05f;
        // How quickly the speed read from a friend's place follows it. Their moves arrive a little unevenly.
        private const float SpeedSettles = 0.03f;
        // A Ghost's lamp tilts the way it floats: degrees for each unit a second, and the most.
        private const float GhostTilt = 1.4f, GhostTiltMost = 12f;
        // How much of a revive its ember can show or lose in a second. The Host tells of it in small steps.
        private const float EmberFollows = 4f;

        private readonly SpiritRig.Place[] places = new SpiritRig.Place[SpiritRig.Most];
        private readonly SpriteRenderer[] parts = new SpriteRenderer[SpiritRig.Most];
        private readonly string[] shown = new string[SpiritRig.Most];

        private SpriteRenderer anchor, slash;
        private LanternMovement movement;
        private LanternVitals vitals;
        private LanternTether tether;
        private LanternBlade blade;
        private HitFlash flash;
        private LanternGhost ghost;
        private GhostView ghostView;

        private SpiritPictures pictures;
        private SpiritPuppet puppet;
        private Material material;
        private Transform visual;
        private int solid, heart;

        private Vector2 speed, lastPlace;
        // The fastest it fell since it stood, rose or dashed. When it is seen to stand, its own speed is already zero,
        // and a friend whose last move was lost on the way glides slowly down the last bit.
        private float fell;
        private Vector3 heldAt;
        private float facing = 1f, swungTo, swungUntil, landedAt, ranAt, turnsUntil, hurtUntil, rushesAt, slashAge, slashSize, slashSide, ember;
        private bool wasGrounded, wasTethered, wasHeld, wasDashing;

        /// <summary>The name of the character it is drawn as.</summary>
        public string Character { get; private set; }

        /// <summary>The move it is showing now.</summary>
        public SpiritMove Move => puppet.Move;

        /// <summary>1 when it looks to the right, -1 to the left.</summary>
        public float Facing => facing;

        /// <summary>Whether it is drawn at all, alive or as a Ghost.</summary>
        public bool IsShown => visual != null && visual.gameObject.activeSelf;

        /// <summary>Whether it is drawn as a Ghost: the lamp with its flame out, without a body.</summary>
        public bool IsGhost { get; private set; }

        /// <summary>Whether this is one of the figure's own parts.</summary>
        public bool Draws(SpriteRenderer part) => visual != null && part.transform.IsChildOf(visual);

        /// <summary>Where a thread of light leaves it: its flame or its ember, or its middle while no figure shows.</summary>
        public Vector3 Heart => IsShown && parts[heart].enabled ? parts[heart].transform.position : transform.position;

        /// <summary>Draws this Lantern Spirit as one of the characters in Resources/Figures. False if its pictures are missing.</summary>
        internal bool Show(string character)
        {
            if (character == Character)
                return true;

            SpiritPictures found = SpiritPictures.For(character);
            if (found == null)
                return false;
            if (visual == null)
                Build();
            Character = character;
            pictures = found;
            System.Array.Clear(shown, 0, shown.Length);
            slash.sprite = pictures["slash"];
            return true;
        }

        /// <summary>It was hurt, or hit: it flashes as this says, and flinches.</summary>
        public void Flinch(HitFlash how)
        {
            flash = how;
            if (puppet == null)
                return;
            hurtUntil = Time.time + SpiritPictures.Motion[SpiritMove.Hurt].seconds;
        }

        private void Build()
        {
            anchor = GetComponent<SpriteRenderer>();
            movement = GetComponent<LanternMovement>();
            vitals = GetComponent<LanternVitals>();
            tether = GetComponent<LanternTether>();
            blade = GetComponent<LanternBlade>();
            blade.Swung += OnSwung;
            movement.Teleported += ForgetFall;
            ghost = GetComponent<LanternGhost>();
            ghostView = GetComponent<GhostView>();
            solid = LayerMask.GetMask("Ground");
            lastPlace = transform.position;

            puppet = new SpiritPuppet(SpiritPictures.Motion);
            material = SpiritPictures.NewMaterial(anchor.sharedMaterial);

            visual = new GameObject("Visual").transform;
            visual.SetParent(transform, false);
            // The picture is drawn at the size of its parent, and stands on its feet.
            visual.localPosition = new Vector3(0f, -Feet / transform.lossyScale.y, 0f);
            // Keeps the parts of two figures from mixing.
            visual.gameObject.AddComponent<SortingGroup>().sortingOrder = anchor.sortingOrder;

            for (int i = 0; i < parts.Length; i++)
                parts[i] = Part("Part", i);
            slash = Part("Slash", parts.Length);
            slash.transform.localPosition = -visual.localPosition;
        }

        private SpriteRenderer Part(string called, int order)
        {
            var part = new GameObject(called).AddComponent<SpriteRenderer>();
            part.transform.SetParent(visual, false);
            part.sharedMaterial = material;
            part.sortingOrder = order;
            part.enabled = false;
            return part;
        }

        private void OnDestroy()
        {
            if (blade != null)
                blade.Swung -= OnSwung;
            if (movement != null)
                movement.Teleported -= ForgetFall;
            Destroy(material);
        }

        private void ForgetFall() => fell = 0f;

        private void OnSwung(SwingDirection direction)
        {
            puppet.Act(direction switch
            {
                SwingDirection.Up => SpiritMove.Upswing,
                SwingDirection.Down => SpiritMove.Downhit,
                _ => SpiritMove.Attack
            });
            if (direction == SwingDirection.Left || direction == SwingDirection.Right)
            {
                swungTo = direction == SwingDirection.Right ? 1f : -1f;
                swungUntil = Time.time + SpiritPictures.Motion[SpiritMove.Attack].seconds;
            }
            slash.transform.localRotation = Quaternion.Euler(0f, 0f, direction switch
            {
                SwingDirection.Up => 90f,
                SwingDirection.Down => -90f,
                _ => 0f
            });
            slashSide = direction == SwingDirection.Left ? -1f : direction == SwingDirection.Right ? 1f : 0f;
            // Undo the Lantern Spirit's own scale, so the drawing shows what the blade can touch.
            CombatSettings combat = CombatSettings.Current;
            slashSize = combat.bladeReach / DrawnReach / transform.lossyScale.y;
            slash.transform.localScale = new Vector3(slashSize, combat.bladeWidth / DrawnWidth / transform.lossyScale.y, 1f);
            slashAge = 0f;
            slash.enabled = true;
        }

        // After everything has moved for this frame.
        private void LateUpdate()
        {
            if (puppet == null)
                return;

            MeasureSpeed();
            bool shows = anchor.enabled || ghostView.ShowsGhost;
            if (visual.gameObject.activeSelf != shows || IsGhost != ghostView.ShowsGhost)
            {
                IsGhost = ghostView.ShowsGhost;
                visual.gameObject.SetActive(shows);
                puppet.Play(SpiritMove.Idle, restart: true);
                slash.enabled = false;
                ember = 0f;
            }
            if (!shows)
                return;

            // A hit holds the picture still, while the Lantern Spirit itself moves on under it.
            bool held = !IsGhost && anchor.forceRenderingOff, holdStarts = held && !wasHeld;
            wasHeld = held;
            if (held && !holdStarts)
            {
                visual.position = heldAt;
                return;
            }

            visual.localPosition = new Vector3(0f, -Feet / transform.lossyScale.y, 0f);
            heldAt = visual.position;

            if (IsGhost)
            {
                Float();
                return;
            }

            bool grounded = IsGrounded(), tethered = tether.Shown != null;
            if (grounded && !wasGrounded)
            {
                landedAt = Time.time;
                if (fell < -DustFrom)
                    Dust(Mathf.Clamp01(-fell / DustMost));
            }
            bool dashes = IsDashing();
            if (dashes && !wasDashing)
                Dust(1f);
            if (dashes && Time.time >= rushesAt)
            {
                rushesAt = Time.time + RushEvery;
                // Against a wall it dashes without getting anywhere.
                Sparks.Of(gameObject).Rush(transform.position, speed.x != 0f ? Mathf.Sign(speed.x) : facing);
            }
            wasDashing = dashes;
            // On a thread only the speed of now counts, because the thread may have slowed the fall.
            if (grounded || dashes || speed.y > 0f)
                fell = 0f;
            else if (!tethered || speed.y < 0f)
                fell = tethered ? speed.y : Mathf.Min(fell, speed.y);
            if (tethered && !wasTethered)
                puppet.Act(SpiritMove.Throw);
            wasGrounded = grounded;
            wasTethered = tethered;

            Face(bySpeed: tethered && !grounded);
            puppet.Health = (float)vitals.Health / CombatSettings.Current.maxHealth;
            puppet.Play(Choose(grounded, tethered));
            float seconds = holdStarts ? Mathf.Max(Time.deltaTime, StruckAt - slashAge) : Time.deltaTime;
            puppet.Update(seconds, speed.x * facing, speed.y);
            Draw();
        }

        private void Dust(float strength) =>
            Sparks.Of(gameObject).Puff((Vector2)transform.position + Vector2.down * Feet, strength);

        /// <summary>A Ghost has one move: its lamp leans the way it floats and its smoke trails behind.</summary>
        private void Float()
        {
            wasGrounded = wasTethered = wasDashing = false;
            fell = 0f;
            Face(bySpeed: true);
            float ahead = speed.x * facing;
            puppet.Update(Time.deltaTime, ahead, speed.y);
            puppet.Pose.head += Mathf.Clamp(ahead * GhostTilt, -GhostTiltMost, GhostTiltMost);
            ember = Mathf.MoveTowards(ember, ghost.ReviveProgress, EmberFollows * Time.deltaTime);
            Draw();
        }

        /// <summary>The owner's PC knows the speed. The others work it out from where the Lantern Spirit is shown.</summary>
        private void MeasureSpeed()
        {
            Vector2 place = transform.position, moved = place - lastPlace;
            lastPlace = place;
            if (movement.enabled)
                speed = movement.Velocity;
            else if (moved.magnitude > movement.Settings.cameraCutDistance)
            {
                speed = Vector2.zero;
                fell = 0f;
            }
            else if (Time.deltaTime > 0f)
                speed = Vector2.Lerp(speed, moved / Time.deltaTime, 1f - Mathf.Exp(-Time.deltaTime / SpeedSettles));
        }

        private bool IsGrounded()
        {
            if (movement.enabled)
                return movement.IsGrounded;

            Vector2 feet = (Vector2)transform.position + Vector2.down * Feet;
            return speed.y < RunsFrom
                && gameObject.scene.GetPhysicsScene2D().OverlapBox(feet, new Vector2(0.7f, 0.12f), 0f, solid) != null;
        }

        private void Face(bool bySpeed)
        {
            float wanted = facing;
            // It looks where it swung, but a dash, or a run the other way once the blade has passed, comes first.
            if (IsDashing() || slashAge > SlashSeconds && speed.x * swungTo < -RunsFrom)
                swungUntil = 0f;
            if (Time.time < swungUntil)
                wanted = swungTo;
            else if (Time.time < hurtUntil)
                wanted = facing;
            else if (movement.enabled && !bySpeed)
                wanted = movement.Facing;
            else if (Mathf.Abs(speed.x) > RunsFrom)
                wanted = Mathf.Sign(speed.x);

            if (wanted != facing)
            {
                puppet.Turn();
                if (puppet.Move == SpiritMove.Run)
                    turnsUntil = Time.time + SpiritPictures.Motion[SpiritMove.Turn].seconds;
            }
            facing = wanted;
            visual.localScale = new Vector3(facing, 1f, 1f);
        }

        private SpiritMove Choose(bool grounded, bool tethered)
        {
            if (Time.time < hurtUntil)
                return SpiritMove.Hurt;
            if (tethered && !grounded)
                return SpiritMove.Swing;
            if (IsDashing())
                return SpiritMove.Dash;
            if (vitals.ShowsHealing)
                return SpiritMove.Heal;
            if (!grounded)
                return speed.y > 0f ? SpiritMove.Jump : SpiritMove.Fall;
            if (Mathf.Abs(speed.x) > RunsFrom)
                ranAt = Time.time;
            // Its feet still slide the old way for a moment after it has turned.
            if (Time.time < turnsUntil || speed.x * facing < -RunsFrom)
                return SpiritMove.Turn;
            if (Time.time - ranAt < RunsOnFor)
                return SpiritMove.Run;
            return Time.time - landedAt < LandSeconds ? SpiritMove.Land : SpiritMove.Idle;
        }

        private bool IsDashing()
        {
            if (movement.enabled)
                return movement.IsDashing;

            // Nothing else moves a player this fast and this level, except a swing on a thread.
            float dash = movement.Settings.dashSpeed;
            return tether.Shown == null && Mathf.Abs(speed.x) > dash * 0.7f && Mathf.Abs(speed.y) < dash * 0.1f;
        }

        /// <summary>
        /// Unity mixes light the way it really adds up, and the drawing does not: a faint glow would come out far too
        /// bright. This is the strength that looks the same over the dark of the city.
        /// </summary>
        private static float InUnity(float strength)
        {
            const float Night = 0.12f;
            float dark = Mathf.GammaToLinearSpace(Night);
            return (Mathf.GammaToLinearSpace(Mathf.Lerp(Night, 1f, strength)) - dark) / (1f - dark);
        }

        private void Draw()
        {
            int count = IsGhost
                ? pictures.Rig.ArrangeGhost(puppet.Pose, ember, Time.time, places)
                : pictures.Rig.Arrange(puppet.Pose, places);
            // The glow round the flame is the first part, and the ember is the last.
            heart = IsGhost ? count - 1 : 0;
            for (int i = 0; i < parts.Length; i++)
            {
                SpriteRenderer part = parts[i];
                part.enabled = i < count;
                if (i >= count)
                    continue;

                SpiritRig.Place place = places[i];
                if (shown[i] != place.Part)
                {
                    shown[i] = place.Part;
                    part.sprite = pictures[place.Part];
                    part.color = new Color(1f, 1f, 1f, InUnity(place.Alpha));
                }
                part.transform.SetLocalPositionAndRotation(
                    new Vector3(place.X / 100f, -place.Y / 100f, 0f), Quaternion.Euler(0f, 0f, -place.Turn));
                part.transform.localScale = new Vector3(place.ScaleX, place.ScaleY, 1f);
            }

            material.SetFloat("_Flash", flash != null ? flash.Strength : 0f);
            if (slash.enabled)
            {
                slashAge += Time.deltaTime;
                float left = 1f - (slashAge - SlashFadesFrom) / (SlashSeconds - SlashFadesFrom);
                slash.color = new Color(1f, 1f, 1f, Mathf.Clamp01(left));
                slash.enabled = left > 0f;
                // It stays on the side that was swung at, also when a dash turns the figure round.
                Vector3 size = slash.transform.localScale;
                slash.transform.localScale = new Vector3(slashSide == 0f ? slashSize : slashSize * slashSide * facing, size.y, 1f);
            }
        }
    }
}
