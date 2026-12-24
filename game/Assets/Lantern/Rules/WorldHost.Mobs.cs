using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // What everybody must know of Mobs. Nobody asks for anything here: hits come with the weapons.
    public sealed partial class WorldHost
    {
        /// <summary>
        /// A Guest hears of the Mobs that are near them (MobSpawning), and no more of one that is so much further off.
        /// The gap keeps one at the edge from coming and going.
        /// </summary>
        private const float FurtherOff = 4;

        // So often do they hear where the Mobs are, in seconds. What a Mob does is said at once.
        private const double MobsEvery = 0.1;

        /// <summary>All Mobs. Keep it true, and take one out with MobBeaten or MobTakenAway.</summary>
        public MobsThere MobsThere { get; }

        /// <summary>What the Button Thieves hold.</summary>
        public Thefts Thefts { get; } = new Thefts();

        /// <summary>
        /// This Mob has no health left. Everybody who takes part (TakingPart.Of) gets their own drops straight into
        /// their bag, or is owed them if it is full. What it had stolen goes back. luck is each player's Luck.
        /// </summary>
        public void MobBeaten(int mob, IEnumerable<int> takingPart, Rolls rolls, Func<int, int> luck)
        {
        }

        /// <summary>It was off every screen for too long. What it had stolen goes back.</summary>
        public void MobTakenAway(int mob)
        {
        }

        /// <summary>This Button Thief grabs at this player. True if it got something: say so to its ThiefMind.</summary>
        public bool MobGrabs(int mob, int player, Rolls rolls)
        {
            return false;
        }

        /// <summary>This Button Thief has run long enough, and lets go of what it has.</summary>
        public void MobGivesUp(int mob)
        {
        }

        // Nothing if it holds nothing.
        private void GiveBack(int mob)
        {
            Guest owner = OwnerOf(mob);
            Thefts.GiveBack(mob, loose, owner == null ? default : FeetOf(owner));
            if (owner != null)
                IsGivenBack(mob, owner);
        }

        private void IsGivenBack(int mob, Guest owner)
        {
            TellCharacter(owner);
            TellLoose();
            MobsThere.Change(mob, MobsThere[mob].Holding(false));
        }

        private Guest OwnerOf(int mob)
        {
            if (!Thefts.Holds(mob))
                return null;
            Guid owner = Thefts.OwnerOf(mob);
            return Everybody().Find(guest => guest.Who.Id == owner);
        }

        // Where they stand. Somebody the Host has not seen has not been robbed.
        private Spot FeetOf(Guest guest) => guest.Seen is Body seen ? InTheWorld(seen.X, seen.Y - seen.Height / 2 + Body.Touch) : default;

        private Spot InTheWorld(float x, float y) => new Spot(
            (int)Math.Max(0, Math.Min(world.Width - 1, Math.Floor(x))), (int)Math.Max(0, Math.Min(world.Height - 1, Math.Floor(y))));

        // Whoever leaves has everything back already: see Visits.Leave.
        private void EmptyHanded(int? thief)
        {
        }

        private void Remove(int mob, MobEnd how)
        {
            MobsThere.Remove(mob);
            foreach (Guest guest in Everybody())
                if (guest.Mobs.Remove(mob))
                    guest.Send(Gone(mob, how));
        }

        private static byte[] Gone(int mob, MobEnd how) => Messages.Write(MessageKind.MobGone, writer =>
        {
            writer.Write(mob);
            writer.Write((byte)how);
        });

        // What it does has changed. Whoever knows it hears so at once.
        private void MobActs(int mob)
        {
        }

        // All of it.
        private void TellMob(Guest guest, int mob)
        {
            MobState it = MobsThere[mob];
            guest.Mobs[mob] = it;
            guest.Send(Messages.Write(MessageKind.Mob, writer =>
            {
                writer.Write(mob);
                Messages.Write(writer, it);
            }));
        }

        private void TellMobs(Guest guest)
        {
            guest.MobsNext = clock;
        }

        private static bool IsNear(Body player, MobState mob, float further) =>
            Math.Abs(mob.X - player.X) <= MobSpawning.NearAcross + further && Math.Abs(mob.Y - player.Y) <= MobSpawning.NearUp + further;
    }
}
