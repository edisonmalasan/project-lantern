using Lantern.Rules;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lantern
{
    /// <summary>
    /// The drawn figure of a Lantern Spirit on this screen: a player with a mask and a fire behind it. It is only a
    /// picture: it reads what this PC already knows, and nothing in the game reads it.
    ///
    /// It follows the Lantern Spirit's own SpriteRenderer, which stays but is see-through: when that is switched off
    /// the figure hides, and when that is held still by a hit the figure holds still too. A Ghost is drawn as the same
    /// mask with its fire out.
    ///
    /// The fire is sorted apart from the body: behind Blocks, Mobs, bosses, their warnings, hooks, signs and every
    /// player's mask, hands and weapon, so that it hides none of them.
    /// </summary>
    // Before the thread of light is drawn, which starts at its hand.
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
        // In front of the back walls of a room and behind everything else in it.
        private const int FireOrder = -20;
        // Under a roof lower than this, in the units of the drawing, it goes bent: 1 Block is 125 of them.
        private const float GapUnder = 150f;
        // Slower than this it waits in a gap without scurrying.
        private const float WaitsUnder = 0.5f;
        // How far up to look for a roof, in Blocks from the middle of the body: the highest fire and a little more.
        private const float RoofSight = 1.6f;
        // Where to look for it: behind, in the middle, in front and ahead, in Blocks towards where it faces.
        private static readonly float[] RoofAt = { -0.35f, 0f, 0.35f, 0.7f };
        // A Ghost's mask tilts the way it floats: degrees for each unit a second, and the most.
        private const float GhostTilt = 1.4f, GhostTiltMost = 12f;
        // How much of a revive its ember can show or lose in a second. The Host tells of it in small steps.
        private const float EmberFollows = 4f;

        private static int figures;

        private readonly SpiritRig.Place[] places = new SpiritRig.Place[SpiritRig.Most];
        private readonly SpriteRenderer[] body = new SpriteRenderer[SpiritRig.Most - SpiritRig.MostFlame];
        private readonly SpriteRenderer[] flame = new SpriteRenderer[SpiritRig.MostFlame];
        private readonly string[] bodyShows = new string[SpiritRig.Most - SpiritRig.MostFlame];
        private readonly string[] flameShows = new string[SpiritRig.MostFlame];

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
        private Transform visual, bodyGroup, flameGroup;
        private System.Func<float, float, bool> inRock;
        private int solid;
        private float crown;

        private Vector2 speed, lastPlace;
        private Vector2? handTarget;
        private double handDuration, handProgress;
        private string handTool;
        // The fastest it fell since it stood, rose or dashed. When it is seen to stand, its own speed is already zero,
        // and a friend whose last move was lost on the way glides slowly down the last bit.
        private float fell;
        private Vector3 heldAt;
        private float facing = 1f, swungTo, swungUntil, landedAt, ranAt, turnsUntil, hurtUntil, rushesAt, slashAge, slashSize, slashSide, ember;
        private bool wasGrounded, wasTethered, wasHeld, wasDashing;

        /// <summary>The mask and the fire it is drawn with. Says nothing before the first Show.</summary>
        public Face Face { get; private set; }

        /// <summary>The move it is showing now.</summary>
        public SpiritMove Move => puppet.Move;

        /// <summary>1 when it looks to the right, -1 to the left.</summary>
        public float Facing => facing;

        /// <summary>Whether it is drawn at all, alive or as a Ghost.</summary>
        public bool IsShown => visual != null && visual.gameObject.activeSelf;

        /// <summary>Whether it is drawn as a Ghost: the mask with its fire out, without a body.</summary>
        public bool IsGhost { get; private set; }

        /// <summary>Whether this is one of the figure's own parts.</summary>
        public bool Draws(SpriteRenderer part) => visual != null && part.transform.IsChildOf(visual);

        /// <summary>
        /// Where its own thread of light begins: the free hand, unless that is in rock, or a Ghost's ember. Its middle
        /// while no figure shows.
        /// </summary>
        public Vector3 Hand
        {
            get
            {
                if (!IsShown)
                    return transform.position;
                if (IsGhost)
                    return At(pictures.Rig.EmberAt(puppet.Pose));
                return At(SpiritRig.ThreadFrom(pictures.Rig.HandAt(puppet.Pose), inRock));
            }
        }

        /// <summary>Where a friend's thread takes hold of it: the chest, or a Ghost's ember. Its middle while no figure shows.</summary>
        public Vector3 Heart => !IsShown ? transform.position
            : At(IsGhost ? pictures.Rig.EmberAt(puppet.Pose) : pictures.Rig.HeartAt(puppet.Pose));

        /// <summary>How high the fire stands above the middle of the Lantern Spirit at full health in calm air.</summary>
        public float Crown => crown;

        /// <summary>Draws this Lantern Spirit with this mask and fire. False if the pictures are missing.</summary>
        internal bool Show(Face look)
        {
            if (puppet != null && look.Equals(Face))
                return true;

            SpiritPictures found = SpiritPictures.For(look);
            if (found == null)
                return false;
            if (visual == null)
                Build();
            Face = look;
            pictures = found;
            SpiritMotion motion = SpiritPictures.Motion;
            puppet = new SpiritPuppet(motion, pictures.Rig, pictures.Mask, figures++ % 16);
            System.Array.Clear(bodyShows, 0, bodyShows.Length);
            System.Array.Clear(flameShows, 0, flameShows.Length);
            slash.sprite = pictures["slash"];

            var standing = new SpiritPose();
            motion.Clip(SpiritMove.Idle, pictures.Mask).Sample(0f, standing);
            crown = pictures.Rig.FullHeight(standing) / 100f * transform.lossyScale.y - Feet;
            return true;
        }

        private Vector3 At((float x, float y) place) => visual.TransformPoint(place.x / 100f, -place.y / 100f, 0f);

        private bool InRock(float x, float y)
        {
            Vector2 point = At((x, y));
            return movement.Grid is GridMover grid
                ? grid.RockAbove(point.x, point.y, 0f).HasValue
                : Physics2D.OverlapPoint(point, solid) != null;
        }

        /// <summary>It was hurt, or hit: it flashes as this says, and flinches.</summary>
        public void Flinch(HitFlash how)
        {
            flash = how;
            if (puppet == null || IsGhost)
                return;
            hurtUntil = Time.time + Seconds(SpiritMove.Hurt);
            puppet.Hit();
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
            inRock = InRock;
            lastPlace = transform.position;

            material = SpiritPictures.NewMaterial(anchor.sharedMaterial);

            visual = new GameObject("Visual").transform;
            visual.SetParent(transform, false);
            // The picture is drawn at the size of its parent, and stands on its feet.
            visual.localPosition = new Vector3(0f, -Feet / transform.lossyScale.y, 0f);
            bodyGroup = Group("Body", anchor.sortingOrder);
            flameGroup = Group("Fire", FireOrder);

            for (int i = 0; i < body.Length; i++)
                body[i] = Part("Part", i, bodyGroup);
            for (int i = 0; i < flame.Length; i++)
                flame[i] = Part("Part", i, flameGroup);
            slash = Part("Slash", body.Length, bodyGroup);
            slash.transform.localPosition = -visual.localPosition;
        }

        // Keeps the parts of two figures from mixing.
        private Transform Group(string called, int order)
        {
            var group = new GameObject(called);
            group.transform.SetParent(visual, false);
            group.AddComponent<SortingGroup>().sortingOrder = order;
            return group.transform;
        }

        private SpriteRenderer Part(string called, int order, Transform group)
        {
            var part = new GameObject(called).AddComponent<SpriteRenderer>();
            part.transform.SetParent(group, false);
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
                swungUntil = Time.time + Seconds(SpiritMove.Attack);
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

        /// <summary>Set in Update, once for a push or every frame for a swing of a tool.</summary>
        public void UseHand(Vector2 target, string tool, double duration, double progress)
        {
            handTarget = target;
            handTool = tool;
            handDuration = duration;
            handProgress = progress;
        }

        // After everything has moved for this frame.
        private void LateUpdate()
        {
            Vector2? work = handTarget;
            handTarget = null;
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

            bool grounded = IsGrounded(), tethered = tether.ShowsThread;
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

            LookWhere(bySpeed: tethered && !grounded, work: work);
            puppet.Flames = 5f * vitals.Health / CombatSettings.Current.maxHealth;
            float roof = Roof(), ahead = speed.x * facing;
            puppet.Play(Choose(grounded, tethered, roof));
            puppet.Waits = puppet.Move == SpiritMove.Gap && Mathf.Abs(ahead) < WaitsUnder;
            float seconds = holdStarts ? Mathf.Max(Time.deltaTime, StruckAt - slashAge) : Time.deltaTime;
            if (work is Vector2 target)
            {
                Vector2 shoulder = At(pictures.Rig.FrontShoulderAt(puppet.Pose));
                var move = SpiritMotion.HandMove(target.x - shoulder.x, target.y - shoulder.y, handDuration > 0);
                puppet.UseHand(move, handTool, handDuration, handProgress);
            }
            puppet.Update(seconds, ahead, speed.y, roof, tethered);
            Draw();
        }

        private void Dust(float strength) =>
            Sparks.Of(gameObject).Puff((Vector2)transform.position + Vector2.down * Feet, strength);

        /// <summary>
        /// How high above the feet solid rock begins over it or just ahead, in the units of the drawing, or 0 for open
        /// air. What a ray starts inside does not count: that is the wall it stands against.
        /// </summary>
        private float Roof()
        {
            Vector2 middle = transform.position;
            float lowest = float.MaxValue;
            foreach (float ahead in RoofAt)
            {
                Vector2 at = middle + new Vector2(ahead * facing, 0f);
                if (movement.Grid is GridMover grid)
                {
                    if (grid.RockAbove(at.x, at.y, RoofSight) is float distance && distance > 0f)
                        lowest = Mathf.Min(lowest, distance);
                    continue;
                }
                RaycastHit2D hit = Physics2D.Raycast(at, Vector2.up, RoofSight, solid);
                if (hit.collider != null && hit.distance > 0f)
                    lowest = Mathf.Min(lowest, hit.distance);
            }
            return lowest < float.MaxValue ? (lowest + Feet) * 100f / transform.lossyScale.y : 0f;
        }

        private float Seconds(SpiritMove move) => SpiritPictures.Motion.Clip(move, pictures.Mask).seconds;

        /// <summary>A Ghost has one move: its mask leans the way it floats and its smoke trails behind.</summary>
        private void Float()
        {
            wasGrounded = wasTethered = wasDashing = false;
            fell = 0f;
            LookWhere(bySpeed: true);
            float ahead = speed.x * facing;
            puppet.Waits = false;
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
            if (movement.Grid is GridMover grid)
                return speed.y < RunsFrom && grid.StandsOn(movement.WorldBody, 0.06f, false);

            Vector2 feet = (Vector2)transform.position + Vector2.down * Feet;
            return speed.y < RunsFrom && Physics2D.OverlapBox(feet, new Vector2(0.7f, 0.12f), 0f, solid) != null;
        }

        private void LookWhere(bool bySpeed, Vector2? work = null)
        {
            float wanted = facing;
            // It looks where it swung, but a dash, or a run the other way once the blade has passed, comes first.
            if (IsDashing() || slashAge > SlashSeconds && speed.x * swungTo < -RunsFrom)
                swungUntil = 0f;
            if (Time.time < swungUntil)
                wanted = swungTo;
            else if (Time.time < hurtUntil)
                wanted = facing;
            else if (work is Vector2 target)
                wanted = target.x == transform.position.x ? facing : Mathf.Sign(target.x - transform.position.x);
            else if (puppet.Pushing && !IsGhost)
                wanted = facing;
            else if (movement.enabled && !bySpeed)
                wanted = movement.Facing;
            else if (Mathf.Abs(speed.x) > RunsFrom)
                wanted = Mathf.Sign(speed.x);

            if (wanted != facing)
            {
                puppet.Turn();
                if (puppet.Move == SpiritMove.Run)
                    turnsUntil = Time.time + Seconds(SpiritMove.Turn);
            }
            facing = wanted;
            visual.localScale = new Vector3(facing, 1f, 1f);
        }

        private SpiritMove Choose(bool grounded, bool tethered, float roof)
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
            if (roof > 0f && roof < GapUnder)
                return SpiritMove.Gap;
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
            return !tether.ShowsThread && Mathf.Abs(speed.x) > dash * 0.7f && Mathf.Abs(speed.y) < dash * 0.1f;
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
            int bodies = 0, flames = 0;
            for (int i = 0; i < count; i++)
            {
                SpiritRig.Place place = places[i];
                if (place.Flame)
                    Put(flame[flames], ref flameShows[flames++], place);
                else
                    Put(body[bodies], ref bodyShows[bodies++], place);
            }
            for (; bodies < body.Length; bodies++)
                body[bodies].enabled = false;
            for (; flames < flame.Length; flames++)
                flame[flames].enabled = false;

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

        private void Put(SpriteRenderer part, ref string shows, in SpiritRig.Place place)
        {
            string tool = place.Part == "weapon" ? puppet.Tool : null;
            string picture = tool ?? place.Part;
            if (shows != picture)
            {
                shows = picture;
                part.sprite = tool == null ? pictures[place.Part] : PictureSheet.For("hand")[tool];
            }
            part.enabled = true;
            // Only the soft lights are mixed differently: the rest of the drawing comes out as it is.
            bool light = place.Part == "glow" || place.Part == "haze";
            part.color = new Color(1f, 1f, 1f, light ? InUnity(place.Alpha) : place.Alpha);
            part.transform.SetLocalPositionAndRotation(
                new Vector3(place.X / 100f, -place.Y / 100f, 0f), Quaternion.Euler(0f, 0f, -place.Turn));
            bool flip = tool != null && puppet.TurnsToolOver;
            part.transform.localScale = new Vector3(place.ScaleX, flip ? -place.ScaleY : place.ScaleY, 1f);
        }
    }
}
