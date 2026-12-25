using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>These lamps flash once more, for this player, because two pulled together.</summary>
    internal readonly struct PullFlash
    {
        public readonly int Player;
        public readonly double At;
        public readonly IReadOnlyList<Spot> Lamps;

        public PullFlash(int player, double at, IReadOnlyList<Spot> lamps)
        {
            Player = player;
            At = at;
            Lamps = lamps;
        }
    }

    // The Bell Pull (#80): what the Host says to a hit of it, and who pulled together.
    public sealed partial class WeaponHost
    {
        // Big Sparks of a moment ago that no other has been joined to.
        private readonly List<BellPull> pulls = new List<BellPull>();
        private readonly List<PullFlash> flashes = new List<PullFlash>();

        /// <summary>A Big Spark of a Bell Pull was accepted.</summary>
        internal void Pulls(Blow blow, World world, WorldObjects objects, double now)
        {
            pulls.RemoveAll(one => one.Blow.Time <= now - Keep);
            var mine = new BellPull(world, objects, blow, Array.Empty<Body>());
            foreach (BellPull one in pulls)
            {
                IReadOnlyList<PullLamp> shared = mine.SharedWith(one);
                if (shared.Count == 0)
                    continue;
                // The later one by their own times: messages may overtake each other. A third adds nothing to these two.
                Blow second = blow.Time >= one.Blow.Time ? blow : one.Blow;
                flashes.Add(new PullFlash(second.Player, second.Time + BellPull.FlashAfter, shared.Select(lamp => lamp.Spot).ToArray()));
                pulls.Remove(one);
                return;
            }
            pulls.Add(mine);
        }

        /// <summary>Those whose time has come, each once.</summary>
        internal IReadOnlyList<PullFlash> FlashesDue(double now)
        {
            if (flashes.Count == 0)
                return Array.Empty<PullFlash>();
            PullFlash[] due = flashes.Where(flash => flash.At <= now).ToArray();
            flashes.RemoveAll(flash => flash.At <= now);
            return due;
        }

        private void ForgetPulls(int player)
        {
            pulls.RemoveAll(one => one.Blow.Player == player);
            flashes.RemoveAll(flash => flash.Player == player);
        }

        // Whether the target is in clear view is its player's PC to say, as for every blow.
        private HitAnswer HitPull(int player, WeaponHit hit, int enemy, Body target, World world, WorldObjects objects, double now)
        {
            Made made = Find(player, hit.Use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return new HitAnswer(HitRefusal.UnknownUse);
            if (made.Refusal != HitRefusal.None)
                return new HitAnswer(made.Refusal);
            // Only a Big Spark strikes by lamps.
            Blow blow = made.Blow;
            if (hit.Piece < 0 || hit.Piece > 0 && (!blow.IsBig || objects == null))
                return new HitAnswer(HitRefusal.UnknownUse);
            // By however many lamps.
            if (made.Struck.Contains((0, enemy)))
                return new HitAnswer(HitRefusal.AlreadyHit);

            if (hit.Piece == 0)
            {
                if (!(FromCord(blow, target) <= BellPull.RoundOf(blow) + Beyond))
                    return new HitAnswer(HitRefusal.TooFar);
            }
            else
            {
                Spot spot = BellPull.SpotOf(world, hit.Piece);
                PullLamp[] there = BellPull.Lit(objects).Where(one => one.Spot.Equals(spot)).ToArray();
                if (there.Length == 0)
                    return new HitAnswer(HitRefusal.NothingThere);
                if (!BellPull.IsInBox(there[0], blow.X, blow.Y, Beyond)
                    || !(Gap(target, there[0].X, there[0].Y) <= BellPull.StrikeRound + Beyond))
                    return new HitAnswer(HitRefusal.TooFar);
            }
            int light = made.Struck.Count == 0 && !blow.IsBig ? 1 : 0;
            made.Struck.Add((0, enemy));
            return new HitAnswer(HitRefusal.None, Doors.Raised(enemy, find(blow.Weapon).Of(blow).Damage, now), light);
        }

        // To the line on which the cord hangs somewhere: at what, only its player's PC has seen.
        private static float FromCord(Blow blow, Body target)
        {
            (float wayX, float wayY) = ShotPath.Way(blow.DirX, blow.DirY);
            float far = BellPull.ReachOf(blow);
            return FromPiece(target, (blow.X, blow.Y), (blow.X + wayX * far, blow.Y + wayY * far));
        }
    }
}
