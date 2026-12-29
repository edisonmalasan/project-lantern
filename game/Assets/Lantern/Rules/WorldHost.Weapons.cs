using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // What everybody does with weapons: docs/sandbox/first-weapons.md, "Who decides what". WeaponHost says whether a use
    // and a hit can be. Here it is asked, a hit reaches what it is on, and the others hear of it.
    public sealed partial class WorldHost
    {
        /// <summary>So many hits by friends free whoever is snared.</summary>
        private const int HitsToFree = 3;

        // An attacker sees a Mob where it was so long ago at most: the news of it, and that of the hit, were both on
        // their way. A hit counts wherever it has been since.
        private const double SeenBehind = 0.5;

        // Where something was a moment ago.
        private sealed class Trail
        {
            private readonly List<(double From, Body Body)> places = new List<(double, Body)>();

            public void Add(Body body, double now)
            {
                places.Add((now, body));
                while (places.Count > 1 && places[1].From < now - SeenBehind)
                    places.RemoveAt(0);
            }

            // Cover needs the actual bodies. The box for reach can have corners it never occupied.
            public IEnumerable<Body> Bodies
            {
                get
                {
                    // Try the latest first. A stationary target needs only one cover check.
                    for (int i = places.Count - 1; i >= 0; i--)
                    {
                        Body body = places[i].Body;
                        if (i + 1 < places.Count)
                        {
                            Body newer = places[i + 1].Body;
                            if (body.X == newer.X && body.Y == newer.Y && body.Width == newer.Width && body.Height == newer.Height)
                                continue;
                        }
                        yield return body;
                    }
                }
            }

            /// <summary>All the room it was in, as one box.</summary>
            public Body Room()
            {
                float left = places.Min(one => one.Body.X - one.Body.Width / 2), right = places.Max(one => one.Body.X + one.Body.Width / 2);
                float bottom = places.Min(one => one.Body.Y - one.Body.Height / 2), top = places.Max(one => one.Body.Y + one.Body.Height / 2);
                return new Body((left + right) / 2, (bottom + top) / 2, right - left, top - bottom);
            }
        }

        private readonly Dictionary<(HitOn, int, byte), Trail> trails = new Dictionary<(HitOn, int, byte), Trail>();
        // Where each boss and its Boss Part can be hit now.
        private readonly Dictionary<int, (Body? Body, Body? Part)> bossBodies = new Dictionary<int, (Body?, Body?)>();

        // What of all that stands was told last.
        private PlantedLamp[] lampsTold = Array.Empty<PlantedLamp>();
        private (int Owner, Spot Cell)[] boxesTold = Array.Empty<(int, Spot)>();
        private StuckFlame[] flamesTold = Array.Empty<StuckFlame>();

        /// <summary>
        /// The rules of the weapons, with all that stands: lamps, boxes, flames. Change those lists as you like, such as at
        /// a restart or a fall; everybody hears of it with the next Tick. That also takes away what has lost its Block or its
        /// owner's item, and plays the boxes.
        /// </summary>
        public WeaponHost Weapons { get; }

        /// <summary>Who gets drops. Say Helped here.</summary>
        public TakingPart TakingPart { get; } = new TakingPart();

        /// <summary>For what a beaten Mob drops, and each player's Luck.</summary>
        public Rolls Rolls { get; set; } = new Rolls(new Random().Next);
        public Func<int, int> Luck { get; set; } = player => 0;

        /// <summary>How many coins this Lucky Gulp has left behind (LuckyRun). It gives so many fewer when it is beaten.</summary>
        public Func<int, int> CoinsBehind { get; set; } = mob => 0;

        /// <summary>
        /// This player hurt that Mob so much. Its health is less already; if it is 0, it is beaten right after this.
        /// </summary>
        public event Action<int, int, int> MobStruck;

        /// <summary>
        /// This player struck a boss or a Boss Part (which one is in the target), with so much damage. The boss's own code decides what that does, says so
        /// with SetBoss, and gives back the damage it took, for the number on the screen. It also hears of what wakes it.
        /// DrivenIn says how much of it no weak spot raises.
        /// </summary>
        public Func<HitTarget, int, int, int> BossStruck { get; set; } = (target, player, damage) => 0;

        /// <summary>This player has earned so much Light: once for each use that hits.</summary>
        public event Action<int, int> LightWon;

        /// <summary>
        /// Where the Host has this boss and its Boss Part now. Null for what cannot be hit. Call it as often as it moves.
        /// </summary>
        public void SeeBoss(int boss, Body? body, Body? part)
        {
            if (!bosses.ContainsKey(boss))
                throw new InvalidOperationException("There is no such boss.");
            bossBodies[boss] = (body, part);
        }

        // ---- What they ask for

        /// <summary>Light taken off the normal price by this player's equipment, before the minimum.</summary>
        public Func<int, int> SparkDiscount { get; set; }

        // Only uninterrupted intervals earn a drop. Leaving the thread keeps whole drops.
        private void TendDrops(Guest guest, bool clear = false)
        {
            bool ready = guest.DropHand && guest.Stands && guest.Who.Bag.CountOf(ItemKind.TenDrops) != 0;
            int lit = clear || !ready ? 0 : guest.LitDrops;
            if (!ready || guest.Thread.IsNothing || guest.Thread.IsWake)
                guest.LightingFrom = null;
            else
            {
                if (clear || guest.LightingFrom == null)
                    guest.LightingFrom = clock;
                while (lit < TenDrops.Extra && clock + 1e-6 >= guest.LightingFrom.Value + TenDrops.Every)
                {
                    lit++;
                    guest.LightingFrom += TenDrops.Every;
                }
            }
            if (guest.LitDrops == lit)
                return;
            guest.LitDrops = lit;
            TellDrops(guest);
        }

        private static void TellDrops(Guest guest) => guest.Send(Messages.Write(MessageKind.LitDrops, writer =>
        {
            writer.Write(guest.LastRequest);
            writer.Write((byte)guest.LitDrops);
        }));

        private void Use(Asked asked, Blow said, bool cast)
        {
            int discount = said.IsBig ? Math.Max(0, SparkDiscount?.Invoke(asked.Player) ?? 0) : 0;
            StepBoots();
            Blow accepted = said;
            HitRefusal refusal = asked.IsTooFast ? HitRefusal.TooOften
                : said.IsBig && IsHeldFast(asked.Player) ? HitRefusal.HeldFast
                : TryWeapon(asked, said.On(AsItIsNamed(said.Thread), said.MovesX, said.MovesY), cast, discount, out accepted);
            if (IsRefused(asked, WeaponAsk.Use, said.Use, refusal))
                return;
            if (accepted.Held != ItemKind.TenDrops)
                asked.Guest.DropHand = false;
            TendDrops(asked.Guest, clear: true);
            if (accepted.Weapon == ItemKind.LongSting)
                StartLine(accepted);
            byte[] used = Messages.Write(MessageKind.Used, writer =>
            {
                writer.Write(asked.Player);
                Messages.Write(writer, accepted);
            });
            TellOthers(asked.Guest, used);
            // Theirs would go on following, and be judged as a straight one. Ten Drops that went out follow nobody.
            if (accepted.Aims.Count < said.Aims.Count && Weapon.Find(accepted.Weapon)?.Turns == true)
                asked.Guest.Send(used);
            if (accepted.IsBig)
                ThrowLight(asked, accepted, discount);
            if (accepted.Weapon == ItemKind.ThighBone)
                SendBone(accepted);
            if (accepted.Weapon == ItemKind.Conker)
                StartConker(accepted, cast);
            else if (conkers.TryGetValue(asked.Player, out Turning current) && current.Held)
                RemoveConker(asked.Player);
            if (accepted.Weapon == ItemKind.SnowRoller)
                SendsRoller(accepted);
            CastsShadow(accepted);
            if (accepted.Weapon == ItemKind.PondOnAStick)
                RollHead(accepted, asked.Seen);
            // A hook is kept with the use from now on.
            Weapons.EndOf(asked.Player, accepted.Use, WhereIs);
            if (accepted.Weapon == ItemKind.CamelSpit && ThreadSpark.Runs(accepted))
            {
                runningSpits.Add(accepted);
                StepSpits();
            }
        }

        // Weapons has seen that they have it, and gives one use number no second yes: so it is taken once.
        private void ThrowLight(Asked asked, Blow blow, int discount)
        {
            asked.Guest.Life.Throw(BigSpark.Price(discount));
            asked.Guest.PassesAt = null;
            asked.Guest.LastCast = blow.Use;
            TellLives();
            if (blow.Weapon == ItemKind.CamelSpit && !ThreadSpark.Runs(blow))
                FreezeSpit(blow);
            if (blow.Weapon == ItemKind.BellPull)
                Weapons.Pulls(blow, world, objects, clock);
            if (blow.Weapon == ItemKind.PorchLight)
                Weapons.ThrowMoths(blow, NextLight(asked, new HungLamp(blow.Player, blow.X, blow.Y, clock)), clock);
        }

        private void BreakOff(Asked asked, int use)
        {
            if (conkers.TryGetValue(asked.Player, out Turning nut) && nut.Now.Blow.Use == use)
            {
                if (!nut.Held)
                    return;
                RemoveConker(asked.Player);
            }
            RemoveLine((asked.Player, use));
            if (!Weapons.Stopped(asked.Player, use))
                return;
            TellOthers(asked.Guest, Messages.Write(MessageKind.BrokenOff, writer =>
            {
                writer.Write(asked.Player);
                writer.Write(use);
            }));
            RemoveBone((asked.Player, use));
            RemoveRollerOf(asked.Player, use);
            if (heads.TryGetValue(asked.Player, out RollingHead head) && head.Blow.Use == use)
                ReturnHead(asked.Player);
        }

        private void Hits(Asked asked, WeaponHit[] hits)
        {
            // One after the other, for the first may beat what the second is on.
            OrderBoneHits(asked, hits);
            var answers = new HitAnswer[hits.Length];
            for (int i = 0; i < hits.Length; i++)
                answers[i] = asked.IsTooFast ? new HitAnswer(HitRefusal.TooOften) : Strike(asked, hits[i]);
            asked.Guest.Send(Messages.Write(MessageKind.HitAnswers, writer =>
            {
                writer.Write((byte)hits.Length);
                for (int i = 0; i < hits.Length; i++)
                {
                    Messages.Write(writer, hits[i]);
                    Messages.Write(writer, answers[i]);
                }
            }));
        }

        private void Bat(Asked asked, int use, int thrower, int throwUse, int flight, StoneBat said)
        {
            StoneBat accepted = said;
            HitRefusal refusal = asked.IsTooFast ? HitRefusal.TooOften : Weapons.Bat(asked.Player, use, thrower, throwUse, flight,
                said.X, said.Y, said.DirX, said.DirY, said.FacesLeft, said.Leaves, said.Skips, world, clock, out accepted, objects);
            if (IsRefused(asked, WeaponAsk.Turn, use, refusal))
                return;
            byte[] Turned(bool correction) => Messages.Write(MessageKind.Turned, writer =>
            {
                writer.Write(thrower);
                writer.Write(throwUse);
                writer.Write(asked.Player);
                Messages.Write(writer, accepted);
                if (correction)
                    writer.Write(flight + 1);
            });
            TellOthers(asked.Guest, Turned(false));
            // Only the batter has already started this flight.
            if (said.X != accepted.X || said.Y != accepted.Y)
                asked.Guest.Send(Turned(true));
        }

        private void Leave(Asked asked, LeftThing what, int use, Spot spot, CellSide side)
        {
            // A flame sticks by itself, where it flew. All else is put there.
            if (what != LeftThing.Flame)
                StopHome(asked.Guest, HomeResult.Cancelled);
            HitRefusal refusal = asked.IsTooFast ? HitRefusal.TooOften
                : what != LeftThing.Flame && IsKept(spot) ? HitRefusal.NothingThere
                : what != LeftThing.Flame && RoomFor(what, spot).Any(falls.IsInTheWay) ? HitRefusal.NothingThere
                : what != LeftThing.Flame && MeetsABridge(asked.Player, what, spot) ? HitRefusal.NothingThere
                : what == LeftThing.Flame ? Weapons.Stick(asked.Player, use, world, spot, side, clock)
                : what == LeftThing.Lamp ? Weapons.Plant(asked.Player, use, world, spot, objects, asked.Seen, clock)
                : what == LeftThing.Uncle ? Weapons.Pour(asked.Player, use, world, spot, asked.Seen, clock)
                : Weapons.PlaceBox(asked.Player, use, world, spot, objects, asked.Seen, clock);
            if (!IsRefused(asked, WeaponAsk.Leave, use, refusal))
                TellWhatStands();
        }

        private void TakeShape(Asked asked, int use, Spot spot) => IsRefused(asked, WeaponAsk.Shape, use,
            asked.IsTooFast ? HitRefusal.TooOften : Weapons.TakeShape(asked.Player, use, world, objects, spot, clock));

        // The Spots it needs, one above the other: a box needs the one over its lid too.
        private static IEnumerable<Spot> RoomFor(LeftThing what, Spot foot) =>
            WorldObject.SpotsOf(foot, 1, what == LeftThing.Lamp ? StreetLamp.Spots : what == LeftThing.Box ? 2 : 1);

        private void PullOut(Asked asked, int use)
        {
            if (!IsRefused(asked, WeaponAsk.PullOut, use, asked.IsTooFast ? HitRefusal.TooOften : Weapons.Pull(asked.Player, use, clock)))
                TellWhatStands();
        }

        private void CallBack(Asked asked)
        {
            if (!IsRefused(asked, WeaponAsk.CallBack, 0, asked.IsTooFast ? HitRefusal.TooOften : Weapons.Recall(asked.Player, asked.Bag)))
                TellWhatStands();
        }

        private void StartTune(Asked asked, int owner, double at)
        {
            GrumpyBox box = Weapons.Boxes.Of(owner);
            double? before = box?.TuneFrom;
            IsRefused(asked, WeaponAsk.Tune, owner,
                asked.IsTooFast ? HitRefusal.TooOften : Weapons.StartBox(owner, at, asked.Seen, clock));
            if (box?.TuneFrom == null)
                return;
            if (box.TuneFrom != before)
                TellEverybody(AboutTune(box));
            else
                // Their PC fell silent at a no, or began at another time. It plays for somebody else all the same.
                asked.Guest.Send(AboutTune(box));
        }

        // Whether it was refused. Then they hear so: their PC has shown it already.
        private static bool IsRefused(Asked asked, WeaponAsk what, int number, HitRefusal refusal)
        {
            if (refusal == HitRefusal.None)
                return false;
            asked.Guest.Send(Messages.Write(MessageKind.WeaponRefused, writer =>
            {
                writer.Write((byte)what);
                writer.Write(number);
                writer.Write((byte)refusal);
            }));
            return true;
        }

        // ---- Hits

        private readonly List<Blow> runningSpits = new List<Blow>();

        // Follow moving ends up to arrival. Only the travel is cancelled by a cut.
        private void StepSpits()
        {
            for (int i = runningSpits.Count - 1; i >= 0; i--)
            {
                Blow cast = runningSpits[i];
                if (!guests.TryGetValue(cast.Player, out Guest guest) || !cast.Thread.Equals(guest.Thread)
                    || !(WhereIs(cast.Thread) is Body end))
                {
                    runningSpits.RemoveAt(i);
                    Weapons.Stopped(cast.Player, cast.Use);
                    continue;
                }
                Blow arrived = CamelSpit.AtEnd(cast, end.X, end.Y);
                if (clock < arrived.Time)
                    continue;
                runningSpits.RemoveAt(i);
                if (Weapons.ReleaseSpit(arrived) && arrived.IsBig)
                    FreezeSpit(arrived);
            }
        }

        private bool FirstInSpit(Blow blow, WeaponHit hit, Body room, Trail trail)
        {
            if (ThreadSpark.Runs(blow))
                return false;
            if (blow.IsBig)
                return hit.Time >= blow.Time && hit.Time < blow.Time + Weapon.CamelSpit.Big.Hit
                    && hit.Time <= clock + WeaponHost.Ahead
                    && WeaponHost.BodiesForCover(room, trail?.Bodies).Any(body => CamelSpit.InCone(world, objects, blow, body));
            if (!(hit.Time >= blow.Time && hit.Time < blow.Time + CamelSpit.Life && hit.Time <= clock + 0.1))
                return false;
            ThreadEnd tied = Weapons.SpitOn(blow);
            if (!tied.IsNothing)
                return ThreadSpark.IsTiedTo(tied, hit.Target);
            var targets = WhatHelpersSee(new Body(blow.X, blow.Y, 0, 0))
                .Where(one => !one.Target.Equals(hit.Target)).Select(one => (one.Target, one.Body)).ToList();
            foreach (Body body in WeaponHost.BodiesForCover(room, trail?.Bodies))
                targets.Add((hit.Target, body));
            return CamelSpit.First(world, objects, blow, targets, hit.Time + 1e-6) is WeaponHit first
                && first.Target.Equals(hit.Target);
        }

        private HitAnswer Strike(Asked asked, WeaponHit hit)
        {
            HitTarget target = hit.Target;
            if (target.On == HitOn.Roller)
                return SendsOn(asked, hit);
            if (target.On == HitOn.Mob && target.Part == Camel.Rope && MobsThere.Has(target.Number)
                && MobsThere[target.Number].Kind == MobKind.PantomimeCamel)
                return CutNoose(asked, hit);
            if (!(RoomOf(target, asked.Player, out Trail trail) is Body room))
                return new HitAnswer(HitRefusal.NothingThere);
            if (target.On == HitOn.LostThing)
                return Shoves(asked, hit, room, trail);
            // It counts where the blow came from: whoever shot may have run on since. An unknown use is refused as such
            // below. What leaps or rings at the end of a thread comes from there, but to whom is tied to it along the thread.
            Body? end = hit.Player == asked.Player ? Weapons.EndOf(asked.Player, hit.Use, WhereIs) : null;
            (float X, float Y)? from = target.On != HitOn.Mob ? ((float, float)?)null
                : end is Body there && !ThreadSpark.IsTiedTo(Weapons.BlowOf(asked.Player, hit.Use).Value.Thread, target) ? (there.X, there.Y)
                : Weapons.CameFrom(asked.Player, hit, world, objects);
            Body? origin = from is (float x, float y) ? new Body(x, y, asked.Seen.Width, asked.Seen.Height) : (Body?)null;
            if (origin is Body blowFrom && Stopped(target, blowFrom))
                return new HitAnswer(HitRefusal.Guarded);
            Blow? own = hit.Player == asked.Player ? Weapons.BlowOf(asked.Player, hit.Use) : null;
            if (own is Blow spit && spit.Weapon == ItemKind.CamelSpit && !FirstInSpit(spit, hit, room, trail))
                return new HitAnswer(HitRefusal.TooFar);
            if (own is Blow stab && stab.Weapon == ItemKind.Icicle && !Icicle.IsInView(world, stab, room, trail?.Bodies))
                return new HitAnswer(HitRefusal.NothingThere);
            bool boot = own?.Weapon == ItemKind.OtherBoot;
            if (boot && !OtherBoot.IsInView(world, objects, own.Value, room, trail?.Bodies))
                return new HitAnswer(HitRefusal.NothingThere);
            bool bone = own?.Weapon == ItemKind.ThighBone;
            bool small = bone && target.On == HitOn.Mob && target.Part == 0 && MobsThere[target.Number].Line.IsSmall;
            bool conker = own?.Weapon == ItemKind.Conker;
            HitAnswer answer = own?.Weapon == ItemKind.LongSting ? LineHit(asked, hit, EnemyOf(target))
                : bone ? BoneHit(asked, hit, room, EnemyOf(target), trail)
                : conker ? ConkerHit(asked, hit, room, EnemyOf(target))
                : Weapons.Hit(asked.Player, hit, room, world, clock, EnemyOf(target), objects, end,
                    own?.Weapon == ItemKind.LowNote && target.IsBoss ? trail?.Bodies : null);
            if (answer.Refusal != HitRefusal.None)
                return answer;
            if (target.On == HitOn.Mob && MobsThere[target.Number].Kind == MobKind.FourHump)
            {
                TellMobHit(target.Number, origin, blocked: false);
                IntoADune(target.Number);
                return new HitAnswer(HitRefusal.None);
            }
            if (answer.Opens)
                TellOpened(BodyWith(target));
            if (target.On != HitOn.Snare)
                asked.Guest.HitLast = (EnemyOf(target), clock);
            // Asked before the blow, for that may burst the bulge that says whose it is.
            HitTarget body = WhatBurns(target);
            if (target.On == HitOn.Mob && target.Part == Camel.Buttons && MobsThere[target.Number].Act == MobAct.Tight)
                StopCamel(target.Number);
            Splinter? splinter = target.On == HitOn.Snare ? null : Weapons.Marks.Oldest(body, clock);
            int before = own is Blow made ? Weapons.Marks.CountOf(body, asked.Player, made.Weapon) : 0;
            (int damage, bool ranApart, bool newBody) = Hurt(target, asked.Player, answer.Damage, from?.X, fromY: from?.Y, drivenIn: splinter is Splinter stuck
                ? stuck.Maker == asked.Player ? Icicle.DrivenIn : Icicle.DrivenInByAFriend : 0, origin: origin);
            // First what it drove in, then what it leaves.
            if (damage > 0 && splinter is Splinter driven)
                Weapons.Marks.Spend(body, driven);
            if (damage > 0 && own is Blow counts)
                CountHit(asked, counts, body, before, newBody, hit.Time);
            // A Boss Part that this blow broke has none.
            if (own?.Weapon == ItemKind.ReturnedPost && !newBody && CanBurn(body) && (!target.IsBoss || BodyOf(target, asked.Player) != null))
                Weapons.Marks.Write(TenDrops.CountAs(target), asked.Player, clock + Address.Stays);
            if (!newBody && !ranApart && target.On == HitOn.Mob && MobsThere.Has(target.Number) && Weapons.BlowOf(asked.Player, hit.Use) is Blow blow
                && blow.Weapon == ItemKind.StayThere)
                JellyHits(target.Number, blow);
            if (own is Blow roll && roll.Weapon == ItemKind.SnowRoller && target.On == HitOn.Mob)
                TakesAlong(asked.Player, hit.Use, target.Number, hit.Time);
            if (!newBody && Weapons.BlowOf(asked.Player, hit.Use) is Blow swing && swing.Weapon == ItemKind.PondOnAStick
                && swing.Strength == PondShape.StrengthOf(PondHead.Sticky))
                HoldFast(body);
            if (target.On == HitOn.Mob && damage > 0 && !ranApart && !newBody && MobsThere.Has(target.Number)
                && own is { Weapon: ItemKind.PondOnAStick } pond && pond.Strength == PondShape.StrengthOf(PondHead.Springy))
                Spring(target.Number);
            if (damage > 0 && !newBody && target.On == HitOn.Mob && own is { Weapon: ItemKind.CamelSpit, IsBig: false })
                Slow(target.Number, CamelSpit.Slows);
            if (!newBody && Weapons.BlowOf(asked.Player, hit.Use) is Blow glass && glass.Weapon == ItemKind.UnderGlass)
                LandsJar(body, asked.Player);
            if (!newBody && Weapons.BurnOf(asked.Player, hit.Use) is Burn burn)
                SetAlight(body, asked.Player, burn);
            if (bone && damage > 0 && asked.Guest.Stands)
                answer = AfterBoneHit(asked, hit, damage, small, newBody || ranApart);
            if (conker && damage > 0 && conkers.TryGetValue(asked.Player, out Turning nut) && !nut.Paid)
            {
                nut.Paid = true;
                answer = new HitAnswer(HitRefusal.None, damage, 1);
            }
            // A batted stone keeps its thrower's use number. It cannot confirm the batter's sweep.
            if (own?.Weapon == ItemKind.LongSting && lines.TryGetValue((asked.Player, hit.Use), out Sweep line))
            {
                if (damage > 0 && !line.Paid)
                {
                    line.Paid = true;
                    answer = new HitAnswer(HitRefusal.None, damage, 1);
                }
                // Asked before the blow, as above: a bulge that burst was on a body that is still there.
                if (!newBody && CanBeMarked(body))
                    line.Bodies[body.Enemy] = body;
                MarkTip(line);
            }
            if (boot)
                answer = new HitAnswer(HitRefusal.None, damage, Weapons.Pays(asked.Player, hit.Use, damage), answer.Opens);
            if (boot && damage > 0 && !(newBody || ranApart) && target.On == HitOn.Mob)
                KickPushes(target.Number, own.Value);
            if (answer.Light > 0)
            {
                GiveLight(asked.Player, answer.Light);
                LightWon?.Invoke(asked.Player, answer.Light);
            }
            return new HitAnswer(HitRefusal.None, damage, answer.Light, answer.Opens);
        }

        // Where a hit may be on it: wherever it was a moment ago. Null if there is nothing to hit.
        private Body? RoomOf(HitTarget target, int attacker, out Trail trail)
        {
            trail = null;
            if (!(BodyOf(target, attacker) is Body body))
                return null;
            // A head that went down must not leave a hittable trail through the skin.
            if (target.On == HitOn.Mob && MobsThere[target.Number].Kind == MobKind.KindShade)
                return body;
            if (!trails.TryGetValue((target.On, target.Number, target.Part), out trail))
                return body;
            trail.Add(body, clock);
            return trail.Room();
        }

        private Body? BodyOf(HitTarget target, int attacker)
        {
            switch (target.On)
            {
                case HitOn.Mob:
                    if (target.Part == Camel.Buttons && MobsThere.Has(target.Number) && MobsThere[target.Number].Kind == MobKind.PantomimeCamel)
                        return MobsThere[target.Number].Form == MobForm.Back ? (Body?)null : Camel.Stripe(MobsThere[target.Number]);
                    if (target.Part != 0)
                        return MobsThere.Has(target.Number) && MobsThere[target.Number].Kind == MobKind.KindShade
                            ? KindShade.Part(MobsThere[target.Number], target.Part) : null;
                    return MobsThere.Has(target.Number) ? BodyOf(MobsThere[target.Number]) : (Body?)null;
                case HitOn.Snare:
                    // Nobody frees themselves, and no blow gets anybody out of Great-Uncle Gulp.
                    return SnareOf(target.Number) is BossSnare snare && !Boss.IsLeftByJumping(target.Number) && snare.Player != attacker && guests.TryGetValue(snare.Player, out Guest friend)
                        ? friend.Seen
                        : null;
                case HitOn.BossPart when target.Part > 0:
                    return BodyOfPart(target);
                case HitOn.LostThing:
                    return night.BodyOf(target.Number);
                default:
                    if (!bossBodies.TryGetValue(target.Number, out (Body? Body, Body? Part) there) || !(BossNow(target.Number) is BossState boss)
                        || boss.Phase == BossPhase.Lost || boss.Phase == BossPhase.Beaten)
                        return null;
                    if (target.On == HitOn.BossPart)
                        return boss.PartHealth > 0 ? there.Part : null;
                    // While it waits only its part wakes it, if it has one: a blow on the rest is not used up.
                    return boss.Phase == BossPhase.Waiting && boss.PartHealth > 0 ? null : there.Body;
            }
        }

        // Null where nothing of it can be hit: hidden, a thing of the landscape, a flag, bowing, or in the ground it digs in.
        private Body? BodyOf(MobState mob) => mob.Act == MobAct.Flag || mob.Act == MobAct.Hidden || mob.Act == MobAct.Thing || mob.Act == MobAct.Bows
            || SiltDiver.IsBuried(world, mob)
            ? (Body?)null
            : mob.Kind == MobKind.KindShade ? KindShade.Part(mob, 0)
            : mob.Struck;

        // Only the blow that made it run apart loses its push, even if two arrive in the same tick.
        // Gives the damage that it did. from: the column it came from, for a Mob with a weak back,
        // and fromY how high, for one that is weak from above. byHelper: not a hit of
        // the player's own, which the drops care about. drivenIn: what a splinter adds if it does any damage.
        // origin: where the blow began, for those who see it; null: it came from above.
        private (int Damage, bool RanApart, bool NewBody) HurtAlone(HitTarget target, int player, int damage, float? from, bool byHelper, float? fromY,
            int drivenIn = 0, Body? origin = null)
        {
            switch (target.On)
            {
                case HitOn.Mob:
                    int mob = target.Number;
                    MobState it = MobsThere[mob];
                    if (it.Kind == MobKind.FourHump)
                        return (0, false, false);
                    damage = it.DamageFrom(damage, from, fromY);
                    if (it.Kind == MobKind.KindShade && target.Part == 0 && it.Act == MobAct.Rests && player != NoPlayer)
                        damage *= 2;
                    if (damage > 0)
                        damage += drivenIn;
                    // Before the blow is taken, for that may be the last of it.
                    TellMobHit(mob, origin, blocked: false);
                    MobState struck = it.Taking(damage, clock);
                    MobState? apart = RunsApart(mob, struck, damage, from);
                    MobsThere.Change(mob, apart ?? struck);
                    if (player != NoPlayer)
                        TakingPart.Hit(mob, player);
                    if (!byHelper)
                        ownHits[(mob, player)] = clock;
                    if (player != NoPlayer && !byHelper)
                        SnatchesLetter(mob);
                    MobStruck?.Invoke(mob, player, damage);
                    if (it.Kind == MobKind.SummerBeetle && MobsThere.Has(mob))
                        SummerGoesOut(mob);
                    else if (MobsThere.Has(mob) && MobsThere[mob].Health == 0)
                        MobBeaten(mob, TakingPart.Of(mob, clock), Rolls, Luck, CoinsBehind(mob), byHelper);
                    else if (MobsThere.Has(mob) && SplitCamel(mob))
                        return (damage, false, true);
                    else if (it.Kind == MobKind.KindShade && MobsThere.Has(mob) && WaitingShade(mob))
                        MobTakenAway(mob);
                    else if (apart != null && MobsThere.Has(mob))
                        TellItRunsApart(mob);
                    // A hit on the old body cannot push, stick to or ignite its replacement.
                    return (damage, apart != null, struck.Health == 0 && MobsThere.Has(mob));
                case HitOn.Snare:
                    if (++bosses[target.Number].SnareHits >= HitsToFree)
                        EndSnare(target.Number, SnareEnd.Freed, player);
                    return (0, false, false);
                default:
                    // Nobody Home is the Host's own: no code of the game has to hear it. What he loses with the last of it
                    // is gone, and nothing is left on it.
                    if (IsHome(target) && HitFetched(target.Part, player))
                        return (0, false, true);
                    if (IsHome(target))
                        return (HurtsHome(damage + drivenIn), false, !IsHomeFighting);
                    DrivenIn = drivenIn;
                    int took = BossStruck(target, player, damage + drivenIn);
                    DrivenIn = 0;
                    return (took, false, false);
            }
        }

        private void FollowTargets()
        {
            foreach (int mob in MobsThere.Ids)
                Follow(HitTarget.Mob(mob), BodyOf(MobsThere[mob]));
            IReadOnlyList<int> lost = night.TwinIds;
            foreach (int twin in lost)
                Follow(HitTarget.LostThing(twin), night.BodyOf(twin));
            // The next Night counts them from 1 again.
            foreach ((HitOn on, int twin, byte _) in trails.Keys.Where(key => key.Item1 == HitOn.LostThing && !lost.Contains(key.Item2)).ToList())
                trails.Remove((on, twin, 0));
            foreach (KeyValuePair<int, (Body? Body, Body? Part)> one in bossBodies)
            {
                Follow(HitTarget.Boss(one.Key), one.Value.Body);
                Follow(HitTarget.BossPart(one.Key), one.Value.Part);
            }
            FollowParts();
        }

        private void Follow(HitTarget target, Body? body)
        {
            var key = (target.On, target.Number, target.Part);
            if (!(body is Body there))
                trails.Remove(key);
            else if (trails.TryGetValue(key, out Trail trail))
                trail.Add(there, clock);
            else
            {
                trails.Add(key, trail = new Trail());
                trail.Add(there, clock);
            }
        }

        // The Mob is no longer there.
        private void ForgetTarget(int mob)
        {
            trails.Remove((HitOn.Mob, mob, 0));
            TakingPart.Gone(mob);
            foreach ((int Mob, int Player) hit in ownHits.Keys.Where(one => one.Mob == mob).ToList())
                ownHits.Remove(hit);
            jelly.Gone(mob);
            sprung.Remove(mob);
            sands.Remove(mob);
            jars.Gone(HitTarget.Mob(mob));
            taken.Remove(mob);
            MobStops.Gone(mob);
            mouseBites.Gone(mob);
            Weapons.Doors.Gone(HitTarget.Mob(mob).Enemy);
            Weapons.Marks.Gone(HitTarget.Mob(mob));
        }

        // ---- What stands

        // Takes away what cannot stand any longer.
        private void TendWhatStands()
        {
            Weapons.Lamps.Unheld(world);
            foreach (PlantedLamp lamp in Weapons.Lamps.All.ToArray())
                if (WhoIs(lamp.Player) is SavedCharacter owner)
                    Weapons.CheckLamp(lamp.Player, owner.Bag);
            Weapons.Boxes.Settle(world, objects, clock);
            foreach (GrumpyBox box in Weapons.Boxes.All.ToArray())
                if (WhoIs(box.Owner) is SavedCharacter owner)
                    Weapons.CheckBox(box.Owner, owner.Bag);
            Weapons.Flames.Prune(world, clock);
            foreach (int player in Weapons.Helpers.Owners.ToArray())
                if (WhoIs(player) is SavedCharacter owner)
                    Weapons.CheckHelper(player, owner.Bag);
            foreach (LittleUncle uncle in Weapons.Uncles.All.ToArray())
                if (WhoIs(uncle.Owner) is SavedCharacter owner)
                    Weapons.CheckUncle(uncle.Owner, owner.Bag);
            TendPorchLights();
        }

        // The whole list of a kind, if anything of it changed. They are short.
        private void TellWhatStands()
        {
            PlantedLamp[] lamps = Weapons.Lamps.All.ToArray();
            if (!lamps.SequenceEqual(lampsTold))
            {
                PlantedLamp[] gone = lampsTold.Except(lamps).ToArray();
                lampsTold = lamps;
                // First, so that no PC has a thread on a lamp that it does not know.
                foreach (PlantedLamp lamp in gone)
                {
                    EndThreadsOn(ThreadEnd.OnLamp(lamp.Player));
                    // It held up what lay on it.
                    falls.Emptied(lamp.Top, clock);
                }
                TellEverybody(AboutLamps());
            }
            (int, Spot)[] boxes = Weapons.Boxes.All.Select(box => (box.Owner, box.Cell)).ToArray();
            if (!boxes.SequenceEqual(boxesTold))
            {
                foreach ((int, Spot Cell) box in boxesTold.Except(boxes))
                    falls.Emptied(box.Cell, clock);
                boxesTold = boxes;
                TellEverybody(AboutBoxes());
            }
            StuckFlame[] flames = Weapons.Flames.All.ToArray();
            if (!flames.SequenceEqual(flamesTold))
            {
                flamesTold = flames;
                TellEverybody(AboutFlames());
            }
            TellUncles();
            TellJars();
            TellPorchLights();
        }

        // For whoever comes in. What of it is not told yet to the others comes with the next Tick for all.
        private void TellAllThatStands(Guest guest)
        {
            TellBells(guest);
            TellHelpers(guest);
            guest.Send(AboutLamps());
            guest.Send(AboutBoxes());
            guest.Send(AboutFlames());
            guest.Send(AboutUncles());
            guest.Send(AboutPorchLights());
            guest.Send(AboutBossFires());
            guest.Send(AboutJars());
            TellAllBones(guest);
            TellAllLines(guest);
            TellAllHeads(guest);
            if (Weapons.Stings.All.Count > 0)
                guest.Send(AboutLineMarks());
            TellAllBoots(guest);
            TellAllMarks(guest);
            foreach (GrumpyBox box in Weapons.Boxes.All)
                if (box.TuneFrom != null)
                    guest.Send(AboutTune(box));
        }

        private byte[] AboutLamps() => Messages.Write(MessageKind.Lamps, writer => writer.Write(Weapons.Lamps.Pack()));

        private byte[] AboutBoxes() => Messages.Write(MessageKind.Boxes, writer =>
        {
            writer.Write(clock);
            writer.Write(Weapons.Boxes.Pack());
        });

        private byte[] AboutFlames() => Messages.Write(MessageKind.Flames, writer =>
        {
            writer.Write(clock);
            writer.Write(Weapons.Flames.Pack(clock));
        });

        // ---- The boxes play

        private void PlayBoxes()
        {
            if (Weapons.Boxes.All.Count == 0)
                return;
            foreach (GrumpyBox box in Weapons.Boxes.All.ToArray())
            {
                // Anew for each: the fist before may have changed what is there.
                var from = new Body(box.Cell.X + 0.5f, box.Cell.Y + 0.5f, 1, 1);
                List<(HitTarget Target, int Enemy, Body Body)> near = WhatHelpersSee(from);
                // Whoever steps on a lid says so from their own PC.
                if (box.TuneFrom == null && near.Any(one => box.Wakes(world, one.Body, 0)) && box.Start(clock))
                    TellEverybody(AboutTune(box));
                if (!box.FiresBy(clock))
                    continue;
                Punch punch = box.Strikes(world, Everybody().Where(guest => guest.Stands && guest.Seen.HasValue).Select(guest => guest.Seen.Value),
                    near.Select(one => (one.Enemy, one.Body)).ToList(), Weapons.Stings.Enemy(box.Owner));
                TellEverybody(Messages.Write(MessageKind.Punch, writer =>
                {
                    writer.Write(box.Owner);
                    writer.Write(clock);
                    writer.Write(punch.Up);
                    writer.Write((sbyte)punch.Side);
                }));
                foreach (int enemy in punch.Mobs)
                {
                    HitTarget target = near.Find(one => one.Enemy == enemy).Target;
                    // An earlier fist may have beaten it.
                    if (BodyOf(target, box.Owner) != null && !Stopped(target, from))
                        Hurt(target, box.Owner, Weapons.BoxHit(box.Owner, enemy, clock).Damage, from.X, byHelper: true, origin: from);
                }
            }
        }

        private static byte[] AboutTune(GrumpyBox box) => Messages.Write(MessageKind.Tune, writer =>
        {
            writer.Write(box.Owner);
            writer.Write(box.TuneFrom.Value);
        });

        private void TellOpened(HitTarget target, double? duration = null) => TellEverybody(Messages.Write(MessageKind.Opened, writer =>
        {
            Messages.Write(writer, target);
            writer.Write(clock + (duration ?? (target.IsBoss ? OpenDoors.BossOpen : OpenDoors.Open)));
        }));

        private void TellOthers(Guest than, byte[] message)
        {
            foreach (Guest guest in Everybody())
                if (guest != than)
                    guest.Send(message);
        }
    }
}
