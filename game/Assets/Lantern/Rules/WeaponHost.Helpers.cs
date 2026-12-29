using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        /// <summary>
        /// The Helpers that walk, as the Host has them. It takes away: Forget for who has left, CheckHelper when a bag
        /// changes, Clear at a restart and when the World closes. The Host steps each one, and HelperHit says what a
        /// hit of its does.
        /// </summary>
        public Helpers Helpers { get; } = new Helpers();

        /// <summary>What the Lines have marked. The Host says when a target is gone; Forget takes a player's away.</summary>
        public LineMarks Stings { get; } = new LineMarks();

        // Every Helper of this player goes for that enemy, or for nobody in particular. The box asks when it strikes.
        private void FollowLine(int player, int? enemy)
        {
            if (enemy is int mob)
            {
                Helpers.Mark(player, mob);
                Uncles.Mark(player, mob);
            }
            else
            {
                foreach (Helper helper in Helpers.AllOf(player))
                    helper.Unmark();
                Helpers.Bells.Of(player)?.Unmark();
                Uncles.Of(player)?.Unmark();
            }
        }

        /// <summary>The same with what the marks of its owner's Lines add, before an open target takes more.</summary>
        public HitAnswer HelperHit(int owner, int enemy, int damage, double now) =>
            HelperHit(enemy, Stings.Raised(owner, enemy, damage, now), now);

        /// <summary>The same for the fist of a box.</summary>
        public HitAnswer BoxHit(int owner, int enemy, double now) => HelperHit(owner, enemy, GrumpyBox.Damage, now);

        // A player has one helper key: the Kettle brings the box back, the box the Kettle, and the bells either.
        private void CallHelper(Blow blow)
        {
            HelperKind walks = HelperKind.Find(blow.Weapon);
            if (blow.Held != blow.Weapon || walks == null && blow.Weapon != ItemKind.SleepyBells)
                return;
            Boxes.Remove(blow.Player);
            Uncles.Remove(blow.Player);
            if (walks == null)
                Helpers.CallBells(blow.Player);
            else
                Helpers.Call(blow.Player, walks);
            if (Stings.Enemy(blow.Player) is int enemy)
                FollowLine(blow.Player, enemy);
        }

        /// <summary>A player's PC says that the baton of this use was held: their Helper is sent to this Spot.</summary>
        public HitRefusal Order(int player, int use, World world, Spot spot, Body seen, double now, WorldObjects objects = null)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            // Only the baton that called it sends it, and each swing once.
            Helper helper = Helpers.Of(player);
            if (helper == null || made.Blow.Weapon != helper.Kind.Weapon || made.Blow.Held != helper.Kind.Weapon
                || made.Planted)
                return HitRefusal.UnknownUse;
            float x = spot.X + 0.5f, y = spot.Y + 0.5f;
            if (!seen.IsWithin(helper.Kind.OrderFar + OrderSlack, x, y))
                return HitRefusal.TooFar;
            if (!world.Contains(spot) || CellCast.First(world, seen.X, seen.Y, x, y, 0f, false, objects: objects) != null)
                return HitRefusal.NothingThere;
            Stings.Order(player, now);
            foreach (Helper one in Helpers.AllOf(player))
                one.Order(spot, now);
            made.Planted = true;
            return HitRefusal.None;
        }

        /// <summary>
        /// A player's PC says that a use hit the Helper of `owner`, their own or a friend's: it flies where they aimed.
        /// The first kick counts. room is all the room it was in a moment ago, for the kicker sees it late; without one,
        /// where it is now. places are its actual bodies in that room, for cover.
        /// </summary>
        public HitRefusal Kick(int player, int use, int owner, World world, double now, Body? room = null,
            WorldObjects objects = null, IEnumerable<Body> places = null)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            Helper helper = Helpers.Of(owner);
            if (helper == null)
                return HitRefusal.NothingThere;

            Weapon weapon = Weapon.Find(made.Blow.Weapon);
            // A big flame flies on.
            bool shot = weapon.Shoots && !made.Blow.IsBig;
            if (shot && (made.Struck.Count > 0 || made.Stuck))
                return HitRefusal.AlreadyHit;
            if (!CanReach(player, made, room ?? helper.Body, world, now, objects, places))
                return HitRefusal.TooFar;
            if (helper.Mood != HelperMood.Whistles)
                return helper.Mood == HelperMood.Flies || helper.HasJustWhistled(now) ? HitRefusal.TooLate : HitRefusal.NothingThere;
            // A hit of a pull-out is its blow.
            if (made.Blow.Weapon == ItemKind.StreetLamp && made.Blow.Strength >= 2 && !TakeUp(made))
                return HitRefusal.NothingThere;
            helper.Kick(made.Blow.DirX, made.Blow.DirY, now);
            made.Stuck |= shot;
            return HitRefusal.None;
        }

        // Whether this use can have hit something there, by the way its weapon reaches.
        private bool CanReach(int player, Made made, Body target, World world, double now, WorldObjects objects,
            IEnumerable<Body> places = null)
        {
            if (made.Blow.Weapon == ItemKind.OtherBoot)
                return OtherBoot.IsInView(world, objects, made.Blow, target, places);
            Weapon weapon = Weapon.Find(made.Blow.Weapon);
            // Moths that seek a target kick nobody, nor does what runs along a thread.
            if (made.Blow.IsBig && weapon.Style == HandStyle.Hang || ThreadSpark.Runs(made.Blow))
                return false;
            Power power = weapon.Of(made.Blow);
            switch (weapon.Style)
            {
                case HandStyle.Wound:
                case HandStyle.Candle:
                case HandStyle.Hang:
                case HandStyle.Shoot:
                    return FromFlight(made.Blow, power, target, now) <= power.Round + Beyond;
                case HandStyle.Once:
                    Blow[] ways = made.Blow.IsBig ? LowNote.Ways(made.Blow) : new[] { made.Blow };
                    return Array.Exists(ways, way => FromLine(way, LowNote.Strike(world, way), target) <= Beyond);
                case HandStyle.Pull:
                    return FromCord(made.Blow, target) <= BellPull.RoundOf(made.Blow) + Beyond;
                case HandStyle.Throw:
                    SkipStone stone = StoneOf(player, made.Blow.Use);
                    return stone != null && StoneNear(player, stone, target, world, now);
                case HandStyle.Roll:
                    return RollOf(player, made.Blow.Use) is RollerBall ball && RollGap(ball, target, now - Late, now) <= Beyond;
                default:
                    return Gap(target, made.Blow.X, made.Blow.Y) <= power.Reach * made.Blow.Size + Beyond;
            }
        }

        // Whether the stone, while it was this player's, has just now passed near enough.
        private static bool StoneNear(int player, SkipStone stone, Body target, World world, double now)
        {
            // Flown as far as now, so that it is known whether it still is.
            stone.FlyTo(world, now);
            double last = Math.Min(now, stone.EndsAt);
            for (int flight = stone.Flight; flight > 0; flight--)
                if (stone.OwnerOf(flight) != player)
                    last = Math.Min(last, stone.TouchedAt(flight));

            double from = Math.Max(stone.LeftAt(0), now - Late);
            if (from > last)
                return false;
            for (double at = from; ; at = Math.Min(last, at + FlightStep))
            {
                StoneState state = stone.At(world, at);
                if (Gap(target, state.X, state.Y) <= TargetRadius + Beyond)
                    return true;
                if (at >= last)
                    return false;
            }
        }

        /// <summary>What a hit of a Helper does to one Mob that its step names. It gives no Light.</summary>
        public HitAnswer HelperHit(int enemy, int damage, double now) =>
            new HitAnswer(HitRefusal.None, Doors.Raised(enemy, damage, now));

        /// <summary>After a bag changed: takes the Helper away if its owner carries no weapon that calls it.</summary>
        public bool CheckHelper(int player, Bag bag)
        {
            ItemKind? weapon = Helpers.Of(player)?.Kind.Weapon ?? (Bells.Of(player) != null ? ItemKind.SleepyBells : (ItemKind?)null);
            return weapon is ItemKind calls && !Carries(bag, calls, calls) && Helpers.Remove(player);
        }
    }
}
