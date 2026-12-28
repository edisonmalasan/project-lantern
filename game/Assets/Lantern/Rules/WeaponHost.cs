using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Why a use or a hit does not count. The numbers are sent: never change one.</summary>
    public enum HitRefusal : byte
    {
        None = 0,
        /// <summary>No use of that number is known, or what it says cannot be.</summary>
        UnknownUse = 1,
        /// <summary>That use has hit this target, or a shot has hit its one target.</summary>
        AlreadyHit = 2,
        NotCarried = 3,
        TooOften = 4,
        TooFar = 5,
        /// <summary>A flame cannot stick there, or no box stood there yet, as the Host has it.</summary>
        NothingThere = 6,
        /// <summary>A bat that came too long after its time, or after another had the stone.</summary>
        TooLate = 7,
        /// <summary>Your own stone, which no wall or ceiling has turned since.</summary>
        NotTurned = 8,
        /// <summary>Something that it carries is in the way, such as a gate.</summary>
        Guarded = 9,
        /// <summary>Too little Light for a Big Spark. None is taken.</summary>
        NoLight = 10,
        /// <summary>Whoever is held fast by a boss throws no Big Spark.</summary>
        HeldFast = 11
    }

    public readonly struct HitAnswer
    {
        public readonly HitRefusal Refusal;
        public readonly int Damage, Light;
        /// <summary>This hit was the third knock: the target is open now.</summary>
        public readonly bool Opens;

        public HitAnswer(HitRefusal refusal, int damage = 0, int light = 0, bool opens = false)
        {
            Refusal = refusal;
            Damage = damage;
            Light = light;
            Opens = opens;
        }
    }

    /// <summary>
    /// Only on the Host: what it says to a use and to a hit (docs/sandbox/first-weapons.md, section 2, "Who decides
    /// what"). The attacker's PC decides that it hit; the Host asks whether that can be, and takes the damage from its
    /// own numbers.
    /// </summary>
    public sealed partial class WeaponHost
    {
        /// <summary>A hit may be this much further than the weapon reaches: the Host sees a late picture.</summary>
        public const float Beyond = 2.5f;
        /// <summary>A use may be said to come from this far from where the Host sees the player.</summary>
        public const float PlaceSlack = 4f;
        /// <summary>A shot counts as this wide for targets, so that a near miss counts.</summary>
        public const float TargetRadius = 0.25f;

        // More uses in this time than the weapon allows, and these besides, are too many: late messages come in bunches.
        private const double PaceWindow = 2;
        private const int LateUses = 2;
        // How long a use is remembered, how far ahead its time may be said to be, and how unsure that time is.
        private const double Keep = 5, Unsure = 0.03;
        internal const double Ahead = 0.1;
        // The oldest a use may say it is. Late messages of an honest player arrive within it, with their hits, and the
        // longest flight is shorter; further back, many strong uses would fit into one moment.
        internal const double Late = 1;
        private const double FlightStep = 0.01;

        private sealed class Made
        {
            public Blow Blow;
            public double Arrived;
            public HitRefusal Refusal;
            public bool Stopped, Stuck, Planted, Pulled, Paid;
            // Where the thread ends that it runs along, once that is settled, and whether they let go of it meanwhile.
            public Body? End;
            public bool HasLetGo;
            public ThreadEnd SpitOn;
            // Its shot follows an address, and passes everybody else.
            public bool Follows => Blow.Aims.Count > 0 && Weapon.Find(Blow.Weapon)?.Turns == true;
            // Which piece of it has hit whom.
            // A rolling head and its swing share hits and Light. Only a swing prevents taking a shape.
            public HashSet<int> Rolled;
            public readonly HashSet<(int Piece, int Enemy)> Struck = new HashSet<(int, int)>();
            // The stuck flames it has asked to leap.
            public readonly HashSet<(Spot, CellSide)> Flames = new HashSet<(Spot, CellSide)>();
            // The balls that it has sent on.
            public readonly HashSet<int> SentOn = new HashSet<int>();
            // Of a note, one for each direction it runs in.
            public NoteLine[] Lines;
            // How many of its pieces that follow somebody have hit this one.
            public readonly Dictionary<HitTarget, int> Landed = new Dictionary<HitTarget, int>();
        }

        private sealed class Attacker
        {
            public int LastUse = int.MinValue;
            public double Time = double.NegativeInfinity;
            public readonly PondShape Pond = new PondShape();
            public readonly List<Made> Uses = new List<Made>();
        }

        private readonly Dictionary<int, Attacker> attackers = new Dictionary<int, Attacker>();

        /// <summary>
        /// A player's PC says that it used a weapon. bag is what that player carries, seen where the Host sees them.
        /// accepted is the blow as far as it can be, to hand on to the others: only if the answer is None. light: how much
        /// that player has. If a Big Spark is accepted, the caller takes BigSpark.Price of it. thread: what they hang and hung from.
        /// </summary>
        public HitRefusal Use(Blow said, Bag bag, Body seen, double now, out Blow accepted, int light = 0,
            ThreadHistory thread = default, int discount = 0) =>
            UseWithDrops(said, bag, seen, now, out accepted, light, thread, discount, 0);

        internal HitRefusal UseWithDrops(Blow said, Bag bag, Body seen, double now, out Blow accepted, int light,
            ThreadHistory thread, int discount, int lit)
        {
            if (bag == null)
                throw new ArgumentNullException(nameof(bag));
            ClearStones(now);
            ClearRolls(now);
            if (!attackers.TryGetValue(said.Player, out Attacker attacker))
                attackers.Add(said.Player, attacker = new Attacker());
            attacker.Uses.RemoveAll(one => one.Arrived <= now - Keep);

            accepted = said;
            // Messages of one player stay in order, and every use has a new number.
            if (said.Use <= attacker.LastUse)
                return HitRefusal.UnknownUse;
            attacker.LastUse = said.Use;

            // Lights that went out before the Host heard of the throw are missing from it. The rest fly.
            if (said.Weapon == ItemKind.TenDrops && said.Aims.Count > TenDrops.Count + lit)
                accepted = said = said.Aiming(said.Aims.Take(TenDrops.Count + lit).ToArray());
            HitRefusal refusal = Judge(attacker, said, bag, seen, now, light, discount: discount);
            if (refusal == HitRefusal.None && said.Weapon == ItemKind.StreetLamp)
                refusal = JudgeLamp(said);
            if (refusal == HitRefusal.None)
            {
                accepted = AsFarAsPossible(attacker, said, now, thread);
                attacker.Time = accepted.Time;
                if (accepted.Weapon == ItemKind.NineSkips)
                    Throw(accepted);
                CallHelper(accepted);
            }
            attacker.Uses.Add(new Made { Blow = accepted, Arrived = now, Refusal = refusal });
            return refusal;
        }

        /// <summary>
        /// A dash or a knockback broke the start off: nothing of this use hits. False if there is no such use that counted,
        /// or it is broken off already, or it is a stone that somebody has batted: that one has long left the hand.
        /// </summary>
        public bool Stopped(int player, int use)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Refusal != HitRefusal.None)
                return false;
            if (StoneOf(player, use) is SkipStone stone)
            {
                if (stone.Flight > 0)
                    return false;
                stones.Remove((player, use));
            }
            made.Stopped = true;
            rolls.Remove((player, use));
            return true;
        }

        /// <summary>
        /// A player's PC tells of a hit, of whatever kind. target is where the Host has what it is on. The answer is that
        /// of the rule for this kind of attack. known: the number it goes by here, if that is not the target's own: a bulge has
        /// that of the body it is in. objects: for the lamps of a Bell Pull. end: EndOf this use.
        /// places: the real bodies within the target box for Low Note's check of cover.
        /// </summary>
        public HitAnswer Hit(int player, WeaponHit hit, Body target, World world, double now, int? known = null, WorldObjects objects = null,
            Body? end = null, IEnumerable<Body> places = null)
        {
            int enemy = known ?? hit.Target.Enemy;
            if (hit.Piece == 0 && StoneOf(hit.Player, hit.Use) != null)
                return HitStone(player, hit.Player, hit.Use, hit.Flight, enemy, target, hit.Time, world, now);
            // Only a stone can be turned, or be somebody else's.
            if (hit.Player != player || hit.Flight != 0)
                return new HitAnswer(HitRefusal.UnknownUse);
            if (hit.Piece == 0 && RollOf(player, hit.Use) != null)
                return HitRoll(player, hit.Use, enemy, target, hit.Time, now);
            Made made = Find(player, hit.Use);
            if (made != null && ThreadSpark.Runs(made.Blow))
                return HitAlong(made, hit, enemy, target, end, now);
            HandStyle? style = made == null ? null : find(made.Blow.Weapon)?.Style;
            if (style == HandStyle.Pull)
                return HitPull(player, hit, enemy, target, world, objects, now);
            HitTarget allowance = TenDrops.CountAs(hit.Target);
            if (made != null && made.Follows && hit.Piece == 0 && !allowance.Equals(made.Blow.Aims[0]))
                return new HitAnswer(HitRefusal.UnknownUse);
            int landed = 0;
            if (style == HandStyle.Scatter && made.Landed.TryGetValue(allowance, out landed) && landed >= TenDrops.MostOnOne)
                return new HitAnswer(HitRefusal.AlreadyHit);
            HitAnswer answer = style == HandStyle.Once && (hit.Piece == 0 || made.Blow.IsBig)
                ? HitNote(player, hit.Use, enemy, target, hit.Target.IsBoss, world, now, hit.Piece, places)
                : Hit(player, hit.Use, enemy, target, now, hit.Target.IsBoss, hit.Piece, hit.Target.On != HitOn.Snare && hit.Target.On != HitOn.LostThing);
            if (style == HandStyle.Scatter && answer.Refusal == HitRefusal.None)
                made.Landed[allowance] = landed + 1;
            return answer;
        }

        /// <summary>
        /// Where the attack of this hit began: the use, for a stone the throw or the bat of that flight, or the lamp that struck. The player may
        /// be elsewhere when it hits. Null if there is no such use or lamp.
        /// </summary>
        internal (float X, float Y)? CameFrom(int player, WeaponHit hit, World world, WorldObjects objects)
        {
            if (hit.Piece == 0 && StoneOf(hit.Player, hit.Use) is SkipStone stone)
            {
                if (hit.Flight < 0 || hit.Flight > stone.Flight)
                    return null;
                StoneState there = stone.At(world, stone.LeftAt(hit.Flight));
                return (there.X, there.Y);
            }
            if (!(Find(player, hit.Use) is Made made))
                return null;
            if (made.Blow.Weapon != ItemKind.BellPull || hit.Piece <= 0)
                return (made.Blow.X, made.Blow.Y);
            // From its light, which of a tall one is high up.
            Spot spot = BellPull.SpotOf(world, hit.Piece);
            foreach (PullLamp lamp in BellPull.Lit(objects))
                if (lamp.Spot.Equals(spot))
                    return (lamp.X, lamp.Y);
            return null;
        }

        /// <summary>
        /// A player's PC says that a use hit. enemy is a number of the caller's choice, the same for a boss and its Boss
        /// Part; target is where the Host has it. boss: whether it is one, for how long a Doorknocker opens it.
        /// piece: which of the things the use brought forth. hasDoor: whether a Doorknocker can open it.
        /// </summary>
        public HitAnswer Hit(int player, int use, int enemy, Body target, double now, bool boss = false, int piece = 0,
            bool hasDoor = true)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return new HitAnswer(HitRefusal.UnknownUse);
            if (made.Refusal != HitRefusal.None)
                return new HitAnswer(made.Refusal);

            Weapon weapon = find(made.Blow.Weapon);
            // A stone's hits are told with their flight, HitStone; a note's strength depends on the Blocks, HitNote; a pull
            // may strike far away, HitPull.
            // The moths of a Big Spark hit by the Host's word alone.
            bool big = made.Blow.IsBig;
            bool scatter = weapon.Style == HandStyle.Scatter;
            int pieces = scatter ? TenDrops.Many(made.Blow) : big ? 1 : weapon.Pieces;
            if (piece < 0 || piece >= pieces || big && weapon.Style == HandStyle.Hang
                || piece == 0 && (weapon.Style is HandStyle.Throw or HandStyle.Once or HandStyle.Pull or HandStyle.Roll or HandStyle.Orbit or HandStyle.Line))
                return new HitAnswer(HitRefusal.UnknownUse);
            // What flies or follows has one target. A swing, a light or a heavy one, hits everything it touches, and so does a big flame.
            AttackPiece attack = scatter ? weapon.Piece(0, made.Blow.Strength) : weapon.Piece(piece, made.Blow.Strength);
            bool shot = attack.Kind == AttackKind.Flies && !(big && made.Blow.Weapon == ItemKind.CamelSpit);
            bool follows = attack.Kind == AttackKind.Follows;
            if (made.Rolled?.Contains(enemy) == true)
                return new HitAnswer(HitRefusal.AlreadyHit);
            if (made.Struck.Contains((piece, enemy)) || follows && made.Struck.Any(one => one.Piece == piece)
                || shot && !big && (made.Struck.Any(one => one.Piece == piece) || made.Stuck))
                return new HitAnswer(HitRefusal.AlreadyHit);

            Power power = big ? weapon.Big.Power : attack.Power;
            bool turns = made.Follows && piece == 0;
            float distance = shot && !turns ? FromFlight(made.Blow, power, target, now) : Gap(target, made.Blow.X, made.Blow.Y);
            float most = (shot ? power.Round : power.Reach * made.Blow.Size) + Beyond;
            // Whom it follows may have run on meanwhile.
            if (follows)
                most = Math.Min(power.Reach, power.Speed * (float)(Math.Max(0, now - made.Blow.Time) + Ahead)) + 2 * Beyond;
            if (turns)
            {
                // By the speed it left with, whatever the thread gave.
                var start = new ShotPath(made.Blow, power);
                double speed = Math.Sqrt((double)start.SpeedX * start.SpeedX + (double)start.SpeedY * start.SpeedY);
                most = 2 * Beyond + (float)Math.Min(ShotWays.Farthest, speed * (Math.Max(0, now - made.Blow.Time) + Ahead));
            }
            if (!(distance <= most))
                return new HitAnswer(HitRefusal.TooFar);
            // A hit of a pull-out is its blow.
            if (made.Blow.Weapon == ItemKind.StreetLamp && made.Blow.Strength >= 2 && !TakeUp(made))
                return new HitAnswer(HitRefusal.NothingThere);

            int light = NoEnemyIn(made.Struck) && !big ? 1 : 0;
            if (made.Rolled != null)
                light = 0;
            made.Struck.Add((piece, enemy));
            // The baton of any Flock weapon points all your Helpers at a Mob.
            if (weapon.Style == HandStyle.Baton)
            {
                Stings.Order(player, now);
                Helpers.Mark(player, enemy);
                Uncles.Mark(player, enemy);
            }
            int own = weapon.Class == WeaponClass.Steel ? ThreadMoves.Steel(power.Damage, made.Blow) : power.Damage;
            // Raised first: the knock that opens is not raised itself.
            int damage = Doors.Raised(enemy, own, now);
            bool opens = hasDoor && made.Blow.Weapon == ItemKind.Doorknocker && Doors.Knock(enemy, boss, made.Blow.Time, now);
            return new HitAnswer(HitRefusal.None, damage, light, opens);
        }

        internal HitAnswer RoundHit(Blow blow, int enemy, double now)
        {
            Made made = Find(blow.Player, blow.Use);
            if (made == null || made.Stopped || made.Struck.Contains((0, enemy)))
                return new HitAnswer(HitRefusal.AlreadyHit);
            bool first = made.Rolled == null && NoEnemyIn(made.Struck);
            made.Rolled ??= new HashSet<int>();
            if (!made.Rolled.Add(enemy))
                return new HitAnswer(HitRefusal.AlreadyHit);
            int damage = Weapon.PondOnAStick.Of(blow.Strength).Damage;
            return new HitAnswer(HitRefusal.None, Doors.Raised(enemy, damage, now), first ? 1 : 0);
        }

        // The first enemy that a use hits gives its Light. A lost thing that it shoved before is none.
        private static bool NoEnemyIn(HashSet<(int Piece, int Enemy)> struck) => struck.All(one => HitTarget.IsNoEnemy(one.Enemy));

        /// <summary>What hits have left for later ones: counts, splinters and what grows back. Call Gone when a body is.</summary>
        public HitMarks Marks { get; } = new HitMarks();

        /// <summary>The candle's stuck flames. Only Stick puts one there.</summary>
        public StuckFlames Flames { get; } = new StuckFlames();

        /// <summary>A player's PC says that the second flame of a use stuck to this side of this Block.</summary>
        public HitRefusal Stick(int player, int use, World world, Spot spot, CellSide side, double now)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            // Only the second flame sticks, and none that runs along a thread.
            if (made.Blow.Weapon != ItemKind.PocketCandle || made.Blow.Strength != 2 || ThreadSpark.Runs(made.Blow))
                return HitRefusal.UnknownUse;
            if (made.Stuck || made.Struck.Count > 0)
                return HitRefusal.AlreadyHit;

            var cell = new Body(spot.X + 0.5f, spot.Y + 0.5f, 1f, 1f);
            if (!(FromFlight(made.Blow, Weapon.PocketCandle.Of(2), cell, now) <= Shot.Radius + Beyond))
                return HitRefusal.TooFar;
            if (!Flames.Stick(world, player, spot, side, now))
                return HitRefusal.NothingThere;
            made.Stuck = true;
            return HitRefusal.None;
        }

        /// <summary>
        /// The player has left. If they come back, their uses are counted from the start again. A box's sulk goes on.
        /// </summary>
        public void Forget(int player)
        {
            attackers.Remove(player);
            ForgetStones(player);
            ForgetRolls(player);
            Lamps.Remove(player);
            Boxes.Remove(player);
            Helpers.Remove(player);
            Uncles.Forget(player);
            ForgetPorchLight(player);
            ForgetPulls(player);
            Marks.Forget(player);
            Stings.Forget(player);
        }

        /// <summary>After a lost fight: what stands of this player's is back in their hands, and nothing of theirs sulks.</summary>
        public void StartAgain(int player)
        {
            Forget(player);
            Boxes.StopsSulking(player);
        }

        /// <summary>
        /// A player's PC says that this swing of a Pond on a Stick hit nobody, and that this is the first thing in its way.
        /// The head becomes what the Host finds there.
        /// </summary>
        public HitRefusal TakeShape(int player, int use, World world, WorldObjects objects, Spot spot, double now)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep || made.Blow.Weapon != ItemKind.PondOnAStick)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            if (made.Struck.Count > 0)
                return HitRefusal.AlreadyHit;
            var cell = new Body(spot.X + 0.5f, spot.Y + 0.5f, 1f, 1f);
            if (Gap(cell, made.Blow.X, made.Blow.Y) > Weapon.PondOnAStick.Of(made.Blow.Strength).Reach + Beyond)
                return HitRefusal.TooFar;
            // Their PC may have seen a Block there that is gone.
            attackers[player].Pond.Take(PondShape.HeadOf(world, objects, spot) ?? PondHead.Pond, made.Blow.Time);
            return HitRefusal.None;
        }

        /// <summary>For a weapon that pays only for health taken: the Light of this hit, which took so much. Once for each use.</summary>
        internal int Pays(int player, int use, int damage)
        {
            Made made = Find(player, use);
            if (damage <= 0 || made.Paid)
                return 0;
            made.Paid = true;
            return 1;
        }

        /// <summary>The use as it was accepted; null if there is no such use.</summary>
        internal Blow? BlowOf(int player, int use) => Find(player, use)?.Blow;

        // A letter has no health, hit allowance or Light. Check the accepted blow without spending a hit on it.
        internal LetterAction MeetsLetter(int player, int use, Body letter, double touched, double now, World world, WorldObjects objects)
        {
            Made made = Find(player, use);
            if (made == null || made.Refusal != HitRefusal.None || made.Stopped || made.Arrived <= now - Keep || made.Follows)
                return LetterAction.Refused;
            Blow blow = made.Blow;
            double age = touched - blow.Time;
            if (age < 0 || touched > now + Ahead)
                return LetterAction.Refused;
            Weapon weapon = find(blow.Weapon);
            Power power = blow.IsBig ? weapon.Big.Power : weapon.Of(blow.Strength);
            if (weapon.Shoots && !made.Stuck && !(blow.IsBig && weapon.Style == HandStyle.Hang))
            {
                if (age > power.Life || made.Struck.Any(one => one.Piece == 0) && !blow.IsBig)
                    return LetterAction.Refused;
                var (x, y) = new ShotPath(blow, power).At(age);
                if (blow.IsBig)
                    letter = new Body(letter.X, letter.Y, letter.Width + BigSpark.FlameWide, letter.Height + BigSpark.FlameHigh);
                return Gap(letter, x, y) <= power.Round + Beyond ? LetterAction.Down : LetterAction.Refused;
            }
            bool bats = LostPostman.Bats(weapon);
            if (!bats && weapon.Style != HandStyle.Once)
                return LetterAction.Refused;
            double hits = blow.IsBig ? weapon.Big.Hit : weapon.Hit;
            if (age > hits || !(Gap(letter, blow.X, blow.Y) <= power.Reach * blow.Size + Beyond))
                return LetterAction.Refused;
            if (blow.Weapon == ItemKind.OtherBoot && !OtherBoot.IsInView(world, objects, blow, letter))
                return LetterAction.Refused;
            return bats ? LetterAction.Turned : LetterAction.Down;
        }

        private Made Find(int player, int use) =>
            attackers.TryGetValue(player, out Attacker attacker) ? attacker.Uses.Find(one => one.Blow.Use == use) : null;

        private HitRefusal Judge(Attacker attacker, Blow said, Bag bag, Body seen, double now, int light, bool continuing = false, int discount = 0)
        {
            Weapon held = find(said.Held);
            if (held == null || find(said.Weapon) == null || ShotPath.Way(said.DirX, said.DirY) == (0f, 0f))
                return HitRefusal.UnknownUse;
            // Only of the weapon in the hand.
            if (said.IsBig && (held.Big == null || said.Weapon != said.Held))
                return HitRefusal.UnknownUse;
            if (!Carries(bag, said.Held, said.Weapon))
                return HitRefusal.NotCarried;

            // The pace goes by the weapon in the hand, whoever's blow it is.
            int most = (int)Math.Ceiling(PaceWindow / held.Shortest - 1e-6) + LateUses;
            if (!continuing && attacker.Uses.Count(one => one.Refusal == HitRefusal.None && one.Blow.Held == said.Held
                && one.Arrived > now - PaceWindow) >= most)
                return HitRefusal.TooOften;
            if (!seen.IsWithin(PlaceSlack, said.X, said.Y))
                return HitRefusal.TooFar;
            return said.IsBig && light < BigSpark.Price(discount) ? HitRefusal.NoLight : HitRefusal.None;
        }

        // Same numbered use, but a fresh position and thread sample. Recheck the bag even on release.
        internal HitRefusal ContinueConker(Blow said, Bag bag, Body seen, double now, ThreadHistory thread, out Blow accepted)
        {
            accepted = said;
            Made made = Find(said.Player, said.Use);
            if (made == null || made.Stopped || made.Refusal != HitRefusal.None || made.Blow.Held != said.Held
                || said.IsBig)
                return HitRefusal.UnknownUse;
            Attacker attacker = attackers[said.Player];
            HitRefusal reason = Judge(attacker, said, bag, seen, now, 0, continuing: true);
            if (reason != HitRefusal.None)
                return reason;
            accepted = AsFarAsPossible(attacker, said, now, thread);
            attacker.Time = accepted.Time;
            made.Blow = accepted;
            made.Arrived = now;
            return HitRefusal.None;
        }

        // The weapon itself, or one that has the other among its parts.
        private static bool Carries(Bag bag, ItemKind held, ItemKind weapon) => Enumerable.Range(0, Bag.Places)
            .Select(place => bag[place].Thing)
            .Any(thing => thing != null && thing.Kind == held && (weapon == held || thing.Parts.Any(part => part.Kind == weapon)));

        // The strength, the time and the size, limited to what can be.
        private Blow AsFarAsPossible(Attacker attacker, Blow said, double now, ThreadHistory thread)
        {
            Weapon weapon = find(said.Weapon);
            double told = double.IsNaN(said.Time) ? now : said.Time;
            double time = Math.Max(Math.Max(attacker.Time, now - Late), Math.Min(now + Ahead, told));
            // A Big Spark has but one.
            int strength = said.IsBig ? 1 : Math.Max(1, Math.Min(weapon.Strengths, said.Strength));
            // Another weapon's blow asks for its strength outright: there was no hand whose doing could be checked.
            if (said.Held == said.Weapon)
                strength = Possible(attacker, said.Player, weapon, strength, time);
            // Nothing makes a blow larger than it is yet.
            float size = said.Size >= 0f && said.Size <= 1f ? said.Size : 1f;
            (float wayX, float wayY) = weapon.Kind == ItemKind.OtherBoot ? OtherBoot.Way(said.DirX, said.DirY) : ShotPath.Way(said.DirX, said.DirY);
            var blow = new Blow(said.Player, said.Use, said.Held, said.Weapon, said.X, said.Y, wayX, wayY, time, strength, size,
                said.FacesLeft, said.IsBig, weapon.Turns ? AddressOf(said, time) : weapon.Style == HandStyle.Scatter ? said.Aims : null, said.Thread, said.MovesX, said.MovesY);
            return ThreadMoves.Allowed(blow, weapon.Class, thread.IsLive(said.Thread, time), thread.IsLately(said.Thread, time));
        }

        // Whom its shot follows, if that one had an address then, anybody's. Null: it flies straight.
        private IReadOnlyList<HitTarget> AddressOf(Blow said, double time) =>
            said.Aims.Count == 1 && Marks.IsAddressed(said.Aims[0], time) ? said.Aims : null;

        private int Possible(Attacker attacker, int player, Weapon weapon, int strength, double time)
        {
            // The last two uses of this weapon that counted, the newest first.
            Blow[] before = attacker.Uses
                .Where(one => one.Refusal == HitRefusal.None && one.Blow.Weapon == weapon.Kind && one.Blow.Held == weapon.Kind)
                .Select(one => one.Blow).Reverse().Take(2).ToArray();

            switch (weapon.Style)
            {
                case HandStyle.Wound:
                    // No tighter than the winding since the rest after the last shot allows.
                    if (before.Length == 0)
                        return strength;
                    double clicks = Math.Floor((time - before[0].Time - weapon.Rest + Unsure) / (weapon.Start / weapon.Strengths));
                    return Math.Max(1, (int)Math.Min(strength, clicks));
                case HandStyle.Candle:
                    // A second flame only after a first one and the hold.
                    bool ready = before.Length > 0 && before[0].Strength == 1 && !before[0].IsBig && time - before[0].Time >= Hand.StickHold - Unsure;
                    return strength == 2 && !ready ? 1 : strength;
                case HandStyle.Chop:
                    // Whatever they say: the Host has seen what it hit.
                    return weapon.Kind == ItemKind.Icicle ? Icicle.StrengthAt(Marks, player, time) : attacker.Pond.StrengthAt(time);
                default:
                    bool OnBeat(double gap) => gap >= weapon.Shortest - Unsure && gap <= weapon.Shortest + Hand.BeatLate + Unsure;
                    bool third = before.Length == 2 && before[0].Strength < 3 && before[1].Strength < 3
                        && OnBeat(time - before[0].Time) && OnBeat(before[0].Time - before[1].Time);
                    return strength == 3 && !third ? 1 : strength;
            }
        }

        // Reach uses the whole room. Cover can only be tested where the target actually was.
        // Without a trail the room is the current body.
        internal static IEnumerable<Body> BodiesForCover(Body room, IEnumerable<Body> places) => places ?? new[] { room };

        // From the target to the nearest side of its box.
        internal static float Gap(Body box, float x, float y)
        {
            float across = Math.Max(Math.Abs(x - box.X) - box.Width / 2f, 0f);
            float up = Math.Max(Math.Abs(y - box.Y) - box.Height / 2f, 0f);
            return (float)Math.Sqrt(across * across + up * up);
        }

        // To the line of flight, as far along as the shot can have come by now.
        private static float FromFlight(Blow blow, Power power, Body target, double now)
        {
            // As large as a big flame is, so much nearer it is to everything.
            if (blow.IsBig)
                target = new Body(target.X, target.Y, target.Width + BigSpark.FlameWide, target.Height + BigSpark.FlameHigh);
            var path = new ShotPath(blow, power);
            double end = Math.Min(power.Life, Math.Max(0, now - blow.Time) + Ahead);
            float nearest = float.PositiveInfinity;
            for (double time = 0; ; time = Math.Min(end, time + FlightStep))
            {
                (float x, float y) = path.At(time);
                float gap = Gap(target, x, y);
                if (float.IsNaN(gap))
                    return gap;
                nearest = Math.Min(nearest, gap);
                if (time >= end)
                    return nearest;
            }
        }
    }
}
