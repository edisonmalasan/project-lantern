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

        // For each Hill Ram that has run into something.
        private readonly Dictionary<int, OwnOak> oaks = new Dictionary<int, OwnOak>();

        /// <summary>All Mobs. Keep it true, and take one out with MobBeaten or MobTakenAway.</summary>
        public MobsThere MobsThere { get; }

        /// <summary>What the Button Thieves hold.</summary>
        public Thefts Thefts { get; } = new Thefts();

        /// <summary>
        /// This Mob has no health left. Everybody who takes part (TakingPart.Of) gets their own drops straight into
        /// their bag, or is owed them if it is full. What it had stolen goes back. luck is each player's Luck,
        /// and trail how many coins a Lucky Gulp has left behind (LuckyRun). byHelper: a Helper or a trap struck the last
        /// blow, and then it may leave coins only (MobDrops).
        /// </summary>
        public void MobBeaten(int mob, IEnumerable<int> takingPart, Rolls rolls, Func<int, int> luck, int trail = 0,
            bool byHelper = false)
        {
            if (takingPart == null)
                throw new ArgumentNullException(nameof(takingPart));
            if (luck == null)
                throw new ArgumentNullException(nameof(luck));
            MobState it = MobsThere[mob];
            if (it.Kind == MobKind.FourHump || Calms(mob, takingPart, rolls, luck, byHelper))
                return;
            if (it.Kind == MobKind.LooseEnd && it.Act != MobAct.WoundPot && WindUp(mob, it))
                return;
            bool coinsOnly = LeavesCoinsOnly(it, byHelper);
            var participants = takingPart.Distinct().ToList();
            if (!LastHalf(mob, participants))
                participants.Clear();
            bool last = LastTrack(mob, participants, out var earlier);
            GiveBack(mob);
            foreach (int player in participants.Concat(earlier))
            {
                if (!guests.TryGetValue(player, out Guest guest) || guest.Who == null)
                    continue;
                BadLuck misses = guest.Who.Finds.BadLuck;
                Loot loot = earlier.Contains(player) ? new Loot()
                    : MobDrops.Roll(it.Kind, it.Inside, trail, misses, rolls, luck(player), coinsOnly,
                        rareNight: it.Kind == MobKind.LostPostman && IsNightRunning);
                if (last && !coinsOnly)
                    MobDrops.AddPackReward(loot, misses, rolls, luck(player));
                guest.Who.Met.Add(it.Kind);
                Takes(guest, loot);
                guest.Send(Messages.Write(MessageKind.Got, writer =>
                {
                    writer.Write(mob);
                    Messages.Write(writer, loot);
                }));
            }
            Remove(mob, MobEnd.Beaten);
        }

        private bool LeavesCoinsOnly(MobState it, bool byHelper) => MobDrops.LeavesCoinsOnly(byHelper, it.Room, Everybody()
            .Where(guest => guest.Seen.HasValue).Select(guest => new PlayerThere(guest.Seen.Value, default, guest.Still.HasStoodStill)));

        // All of it is theirs in this step: in their bag, or owed if there is no room.
        private static void Takes(Guest guest, Loot loot)
        {
            guest.Who.Coins += loot.Coins;
            foreach (Stack stack in loot.Things)
            {
                Stack rest = guest.Who.Bag.Add(stack);
                if (!rest.IsNothing)
                    guest.Who.Owed.Add(rest);
            }
            TellCharacter(guest);
        }

        /// <summary>
        /// It was off every screen for too long. What it had stolen goes back. A cross lost thing stays until the morning,
        /// also with nobody there.
        /// </summary>
        public void MobTakenAway(int mob)
        {
            if (IsCrossTwin(mob))
                return;
            GiveBack(mob);
            Remove(mob, MobEnd.TakenAway);
        }

        /// <summary>
        /// This Hill Ram has run into something solid. The acorns of its oak lie at its feet for whoever comes, the first
        /// two times.
        /// </summary>
        public void ShakeOak(int mob, Rolls rolls)
        {
            MobState ram = MobsThere[mob];
            if (ram.Kind != MobKind.HillRam)
                throw new ArgumentException("It has no oak.", nameof(mob));
            if (!oaks.TryGetValue(mob, out OwnOak oak))
                oaks.Add(mob, oak = new OwnOak());
            int acorns = oak.Shake(rolls);
            if (acorns == 0)
                return;
            loose.Add(new Stack(ItemKind.Acorn, acorns), FeetOf(ram));
        }

        /// <summary>This Button Thief grabs at this player. True if it got something: say so to its ThiefMind.</summary>
        public bool MobGrabs(int mob, int player, Rolls rolls)
        {
            MobState thief = MobsThere[mob];
            if (!guests.TryGetValue(player, out Guest guest) || guest.Who == null || !Thefts.Grab(mob, guest.Who, rolls))
                return false;
            TellCharacter(guest);
            MobsThere.Change(mob, thief.Holding(true));
            return true;
        }

        /// <summary>This Button Thief has run long enough, and lets go of what it has.</summary>
        public void MobGivesUp(int mob)
        {
            MobState thief = MobsThere[mob];
            if (!(OwnerOf(mob) is Guest owner))
                return;
            Spot feet = FeetOf(owner), its = FeetOf(thief);
            bool isNear = owner.Seen is Body seen && MobSpawning.IsNear(seen, new Body(thief.X, thief.Y, 0, 0));
            Thefts.GiveUp(mob, isNear, loose, its, feet);
            IsGivenBack(mob, owner);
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

        private Spot FeetOf(MobState mob) => InTheWorld(mob.X, mob.Y - mob.Line.Height / 2 + Body.Touch);

        private Spot InTheWorld(float x, float y) => new Spot(
            (int)Math.Max(0, Math.Min(world.Width - 1, Math.Floor(x))), (int)Math.Max(0, Math.Min(world.Height - 1, Math.Floor(y))));

        // Whoever leaves has everything back already: see Visits.Leave.
        private void EmptyHanded(int? thief)
        {
            if (thief is int mob && MobsThere.Has(mob))
                MobsThere.Change(mob, MobsThere[mob].Holding(false));
        }

        private void Remove(int mob, MobEnd how)
        {
            EndLineMarks(HitTarget.Mob(mob), how == MobEnd.Beaten ? MobsThere[mob].Room : (Body?)null);
            caravans.Remove(mob);
            ReleaseCamel(mob);
            camels.Remove(mob);
            halves.Remove(mob);
            MobsThere.Remove(mob);
            if (tracks.Remove(mob, out TrackPack pack))
                pack.Gone(mob, clock);
            ShadeGone(mob);
            PostmanGone(mob, how);
            NightPostmanGone(mob);
            CrossGone(mob);
            mobPulledAt.Remove(mob);
            spunAt.Remove(mob);
            oaks.Remove(mob);
            gates.Remove(mob);
            rolled.Remove(mob);
            EndThreadsOn(ThreadEnd.OnMob(mob));
            ForgetTarget(mob);
            foreach (Guest guest in Everybody())
                if (guest.Mobs.Remove(mob))
                    guest.Send(Gone(mob, how));
        }

        private static byte[] Gone(int mob, MobEnd how) => Messages.Write(MessageKind.MobGone, writer =>
        {
            writer.Write(mob);
            writer.Write((byte)how);
        });

        /// <summary>Publish after each UmbrellaBat.Passes. Only the natural opening leaves a Second Knot.</summary>
        public void ShowBat(int mob, UmbrellaBat bat)
        {
            MobState before = MobsThere[mob];
            if (before.Kind != MobKind.UmbrellaBat)
                throw new ArgumentException("That is not an Umbrella Bat.", nameof(mob));
            MobsThere.Set(mob, bat.Shown(before, clock), before.Act == MobAct.Rests && bat.OpenedNaturally
                ? UmbrellaBat.HookOf(before) : null);
        }

        // What it does has changed. Whoever knows it hears so at once.
        private void MobActs(int mob, (float X, float Y)? oldTop)
        {
            MobStrikes(mob);
            if (!CanBeHeld(mob) || !MobsThere[mob].HoldsThread)
                EndThreadsOn(ThreadEnd.OnMob(mob), oldTop);
            foreach (Guest guest in Everybody())
                if (guest.Mobs.ContainsKey(mob))
                    TellMob(guest, mob);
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
            if (it.Act == MobAct.Tight && camels.TryGetValue(mob, out CamelTurn turn) && turn.Caught is double since)
                TellNoose(guest, mob, turn.Player, since, true);
        }

        private void TellMobs(Guest guest)
        {
            if (!(guest.Seen is Body seen))
                return;
            foreach (int mob in guest.Mobs.Keys.Where(mob => !IsNear(seen, MobsThere[mob].X, MobsThere[mob].Y, FurtherOff)).ToList())
            {
                guest.Mobs.Remove(mob);
                guest.Send(Gone(mob, MobEnd.OutOfReach));
            }
            // The Host's own player has no line that could be too full.
            bool isTime = guest.IsOfTheHost || clock >= guest.MobsNext;
            var moved = new List<int>();
            foreach (int mob in MobsThere.Ids)
                if (!guest.Mobs.TryGetValue(mob, out MobState told))
                {
                    if (IsNear(seen, MobsThere[mob].X, MobsThere[mob].Y, 0))
                    {
                        TellMob(guest, mob);
                        TellRolled(guest, mob);
                        TellLetters(guest, mob);
                    }
                }
                else if (isTime && !MobsThere[mob].IsWhere(told))
                    moved.Add(mob);
            if (moved.Count == 0)
                return;
            guest.MobsNext = clock + MobsEvery;
            guest.Send(Messages.Write(MessageKind.MobsMoved, writer =>
            {
                writer.Write((ushort)moved.Count);
                foreach (int mob in moved)
                {
                    MobState it = guest.Mobs[mob] = MobsThere[mob];
                    writer.Write(mob);
                    writer.Write(it.X);
                    writer.Write(it.Y);
                    writer.Write(it.FacesRight);
                    writer.Write((ushort)it.Health);
                }
            }));
        }

        private static bool IsNear(Body player, float x, float y, float further) =>
            Math.Abs(x - player.X) <= MobSpawning.NearAcross + further && Math.Abs(y - player.Y) <= MobSpawning.NearUp + further;
    }
}
