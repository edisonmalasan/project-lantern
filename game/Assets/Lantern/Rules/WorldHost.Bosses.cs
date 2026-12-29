using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What everybody must know of bosses. The boss's own code decides, such as BossFight and HushChooser, and says it here
    // once. Every PC plays it by itself, and sees whether its own player is hit.
    public sealed partial class WorldHost
    {
        // So often is the health alone told, in seconds.
        private const double BossHealthEvery = 0.1;

        // So often does ground that is still waiting look whether it can go back.
        private const double GroundEvery = 0.25;

        private sealed class BossThere
        {
            // Told is all zeros until something was told, which no boss ever is.
            public BossState Now, Told;
            public double ToldNext;
            public BossAttack? Attack;
            // The waves or rings of that attack that were shoved away.
            public readonly HashSet<int> GoneParts = new HashSet<int>();
            public BossSnare? Snare;
            public Body[] Fills = { };
            public Area[] Keeps = { };
            public BossPart[] Parts = { }, PartsTold = { };
            public double PartsToldNext;
            // By their numbers, those that can be hit.
            public readonly Dictionary<int, PartThere> PartBodies = new Dictionary<int, PartThere>();
            // How often friends have hit it.
            public int SnareHits;
        }

        private readonly Dictionary<int, BossThere> bosses = new Dictionary<int, BossThere>();
        // SavedWorld.Bosses.
        private readonly WorldBosses lasting;
        private int lastAttack;
        private double groundNext;

        /// <summary>
        /// Who is no longer snared by which boss, why, and who freed them, if somebody did.
        /// </summary>
        public event Action<int, int, SnareEnd, int?> SnareOver;

        /// <summary>This boss as it was set last. Null if there is none with that number.</summary>
        public BossState? BossNow(int boss) => bosses.TryGetValue(boss, out BossThere there) ? there.Now : (BossState?)null;

        /// <summary>Who is snared by this boss, if anybody.</summary>
        public BossSnare? SnareOf(int boss) => bosses.TryGetValue(boss, out BossThere there) ? there.Snare : null;

        /// <summary>
        /// How it stands with a boss now. Say so at every change, and once for every boss when the World is opened. When
        /// it does not fight any longer, its attack and its Snare are over.
        /// </summary>
        public void SetBoss(BossState now) => SetBoss(now, null);

        private void SetBoss(BossState now, ISet<int> newlyOwed)
        {
            if (!bosses.TryGetValue(now.Boss, out BossThere there))
                bosses.Add(now.Boss, there = new BossThere());
            bool wakes = now.Phase == BossPhase.Fighting && there.Now.Phase != BossPhase.Fighting;
            there.Now = now;
            if (now.Phase != BossPhase.Fighting)
            {
                ReleaseResidents(now.Boss);
                there.Fills = new Body[0];
                EndAttack(there);
                EndSnare(now.Boss, SnareEnd.Over);
                Weapons.Doors.Gone(HitTarget.Boss(now.Boss).Enemy);
                EndLineMarks(HitTarget.Boss(now.Boss), now.Phase == BossPhase.Beaten && bossBodies.TryGetValue(now.Boss, out var lastBody)
                    ? lastBody.Body : null);
                Weapons.Marks.Gone(HitTarget.Boss(now.Boss));
                ForgetStop(HitTarget.Boss(now.Boss));
                fires.Out(HitTarget.Boss(now.Boss));
                ForgetParts(there);
            }
            // The part that belongs to him: an address stands on it alone.
            if (now.Phase != BossPhase.Fighting || now.PartHealth == 0)
                Weapons.Marks.Gone(HitTarget.BossPart(now.Boss));
            if (!now.IsOnlyHurtSince(there.Told))
                TellBoss(there, newlyOwed);
            if (wakes)
                SendResidentsHome(now.Boss, now.Place);
        }

        /// <summary>
        /// This boss attacks. begins is when the warning begins on the Host's clock, and fromX where the boss is. The one
        /// before is over with it. Play what comes back here too, as the Guests do.
        /// </summary>
        public BossAttack BossAttacks(int boss, int move, int target, double begins, float fromX, params float[] details)
        {
            BossThere there = Fighting(boss);
            var attack = new BossAttack(lastAttack + 1, move, target, begins, fromX, details);
            lastAttack++;
            there.Attack = attack;
            there.GoneParts.Clear();
            KeepDangers();
            TellEverybody(Messages.Write(MessageKind.BossAttack, writer =>
            {
                writer.Write((ushort)boss);
                Messages.Write(writer, attack);
            }));
            return attack;
        }

        /// <summary>
        /// Nobody can put a solid Block or a door into these places while it fights, until this is said anew. Platforms, which
        /// everybody passes through, and digging go on.
        /// </summary>
        public void BossFills(int boss, params Area[] places) => Fighting(boss).Fills =
            places.Select(place => new Body(place.X + place.Width / 2f, place.Y + place.Height / 2f, place.Width, place.Height)).ToArray();

        /// <summary>
        /// While this boss does not fight, nobody can dig in these places, nor put a Block or an object there. For a boss that
        /// was set already.
        /// </summary>
        public void BossKeeps(int boss, params Area[] places)
        {
            There(boss).Keeps = places;
            // No room is in the house of a boss.
            rooms.AllChanged();
            checkWay = true;
        }

        /// <summary>
        /// It wakes in open land: say so just before SetBoss says that it fights. When it does not fight any longer, all the
        /// ground of this place goes back to how it is now; until then natural ground gives nothing there.
        /// swallows: what of these players have put there is gone during the fight, such as Uncle.Swallows.
        /// </summary>
        public void BossFightsOn(int boss, Area ground, params ItemKind[] swallows)
        {
            BossGround its = GroundOf(boss);
            its.Remember(ground);
            foreach (Chunk chunk in its.Swallows(ground, swallows))
                TellObjects(chunk);
        }

        /// <summary>
        /// A boss is beaten and leaves this in the World: it stands there, or near by, when the ground under it is back. Say it
        /// in the same step as WorldBosses.IsBeaten, or a save in between loses it.
        /// </summary>
        public void BossLeaves(int boss, ItemKind kind, Spot spot)
        {
            BossGround its = GroundOf(boss);
            if (ObjectType.Of(kind) == null)
                throw new ArgumentException($"{kind} does not stand in the World.", nameof(kind));
            its.Leaves(kind, spot);
        }

        private BossGround GroundOf(int boss)
        {
            There(boss);
            return lasting.GroundOf(boss, world, objects, loose);
        }

        /// <summary>
        /// The World is being closed: all the ground of bosses goes back now, whoever stands there and
        /// whatever lies there. Before the last save.
        /// </summary>
        public void GroundGoesBackNow()
        {
            foreach (BossGround ground in lasting.Grounds.Values)
                GoesBack(ground, new Body[0], isClosing: true);
        }

        /// <summary>
        /// A Ghost shoved one wave or ring of the attack away. False if it is gone already, or that attack is over.
        /// </summary>
        public bool BossPartGone(int boss, int attack, int part)
        {
            if (part < 0 || part > byte.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(part));
            if (!bosses.TryGetValue(boss, out BossThere there) || there.Attack?.Number != attack || !there.GoneParts.Add(part))
                return false;
            TellEverybody(Messages.Write(MessageKind.BossPartGone, writer =>
            {
                writer.Write((ushort)boss);
                writer.Write(attack);
                writer.Write((byte)part);
            }));
            return true;
        }

        /// <summary>
        /// This player is held fast from now on, until a friend taps the thread on them, they fall, or EndSnare. False if they
        /// do not stand here, or this boss holds somebody already.
        /// </summary>
        public bool Snare(int boss, int player)
        {
            BossThere there = Fighting(boss);
            if (there.Snare != null || !guests.TryGetValue(player, out Guest guest) || !guest.Stands)
                return false;
            StopHome(guest, HomeResult.Cancelled);
            there.Snare = new BossSnare(player, clock);
            there.SnareHits = 0;
            TellEverybody(AboutSnare(boss, there.Snare.Value));
            return true;
        }

        /// <summary>Nobody is snared by this boss any longer. by is who freed them. Nothing if nobody was.</summary>
        public void EndSnare(int boss, SnareEnd how, int? by = null)
        {
            if (!bosses.TryGetValue(boss, out BossThere there) || !(there.Snare is BossSnare was))
                return;
            there.Snare = null;
            TellEverybody(Messages.Write(MessageKind.SnareOver, writer =>
            {
                writer.Write((ushort)boss);
                writer.Write(was.Player);
                writer.Write((byte)how);
                writer.Write(by.HasValue);
                writer.Write(by ?? 0);
            }));
            SnareOver?.Invoke(boss, was.Player, how, by);
        }

        /// <summary>For the line after a lost fight. Once.</summary>
        public void BossLost(int boss, BossLoss loss)
        {
            There(boss);
            TellEverybody(Messages.Write(MessageKind.BossLost, writer =>
            {
                writer.Write((ushort)boss);
                Messages.Write(writer, loss);
            }));
        }

        // What the bosses who do not fight have to say to the ground. Nobody has to be asked twice in a moment.
        private void GroundGoesBack()
        {
            if (clock < groundNext)
                return;
            groundNext = clock + GroundEvery;
            foreach (KeyValuePair<int, BossGround> one in lasting.Grounds.Where(one => BossNow(one.Key)?.Phase != BossPhase.Fighting))
                GoesBack(one.Value, Everybody().Where(guest => guest.Stands && guest.Seen != null).Select(guest => guest.Seen.Value).Concat(Mobs));
        }

        private void GoesBack(BossGround ground, IEnumerable<Body> bodies, bool isClosing = false)
        {
            if (ground.IsWhole)
                return;
            (IReadOnlyList<Spot> changed, IReadOnlyCollection<Chunk> letGo) = ground.GoesBack(bodies, isClosing);
            foreach (Spot spot in changed)
                TellChanged(spot, null);
            foreach (Chunk chunk in letGo)
                TellObjects(chunk);
        }

        private bool IsKept(Spot spot) => IsKeptByHome(spot)
            || bosses.Values.Any(there => there.Now.Phase != BossPhase.Fighting && there.Keeps.Any(place => place.Contains(spot)));

        private bool IsLent(Spot spot) => lasting.Grounds.Values.Any(ground => ground.IsLent(spot));

        /// <summary>
        /// A boss is beaten: each of these players gets what it gives, whether they stand or are a Ghost, and everybody's PC
        /// hears of its own. players: who took part. Whoever is not in this World any longer gets nothing. Call it once for
        /// each win.
        /// </summary>
        public void GivePrize(BossPrize prize, IEnumerable<int> players, Rolls rolls) => GivePrize(prize, players, rolls, null);

        private void GivePrize(BossPrize prize, IEnumerable<int> players, Rolls rolls, ISet<int> newlyOwed)
        {
            foreach (int player in players.Distinct())
                if (guests.TryGetValue(player, out Guest guest) && guest.Who != null)
                {
                    guest.Who.Met.AddBoss(prize.Boss);
                    if (prize.GiveTo(guest.Who, rolls))
                        newlyOwed?.Add(player);
                    TellCharacter(guest);
                }
        }

        /// <summary>
        /// Old Hush is beaten: at his first win in this World his memory lamp comes into his hall, and whoever touches it has
        /// the Reel. Say it in the same step as WorldBosses.IsBeaten, at each win. A World in which he was beaten before gets
        /// it by itself when it is opened.
        /// </summary>
        public void HushLeavesHisLamp(HushHall hall)
        {
            if (!lasting.IsStillToLeave(Hush.Number))
                return;
            MakeRoom(hall.Memory);
            objects.Put(new WorldObject(ObjectKind.MemoryLamp, hall.Memory));
            lasting.HasLeft(Hush.Number);
            TellObjects(Chunk.Of(hall.Memory));
        }

        // What players put there lies there as things, and all that was in a chest too. A planted Street Lamp and a Grumpy Box
        // may stay: they are in nobody's way, and go back to their player.
        private void MakeRoom(Spot spot)
        {
            Block block = world[spot];
            if (block.Kind != BlockKind.None)
            {
                loose.Add(Item.Dug(block), spot);
                world[spot] = block.Dug();
                TellChanged(spot, null);
                // The lamp itself sends this Chunk once it stands. Other Chunks need the fall only once.
                foreach (Chunk chunk in objects.LetGo(spot, loose).Select(drop => Chunk.Of(drop.Spot)).Distinct())
                    if (chunk != Chunk.Of(spot))
                        TellObjects(chunk);
            }
            if (!(objects[spot] is WorldObject it))
                return;
            for (int place = 0; it.Chest != null && place < Chest.Places; place++)
                if (!it.Chest[place].IsNothing)
                {
                    loose.Add(it.Chest[place], spot);
                    it.Chest.Put(place, default);
                }
            it.Chest?.TakeAway();
            objects.Fall(it, loose);
            // A neighbour may know only the Chunk of the left foot, where the lamp will not appear.
            if (Chunk.Of(it.Spot) != Chunk.Of(spot))
                TellObjects(Chunk.Of(it.Spot));
        }

        private BossThere There(int boss) =>
            bosses.TryGetValue(boss, out BossThere there) ? there : throw new InvalidOperationException("There is no such boss.");

        private BossThere Fighting(int boss) =>
            bosses.TryGetValue(boss, out BossThere there) && there.Now.Phase == BossPhase.Fighting
                ? there
                : throw new InvalidOperationException("It does not fight.");

        private void EndAttack(BossThere there)
        {
            if (!(there.Attack is BossAttack attack))
                return;
            there.Attack = null;
            TellEverybody(Messages.Write(MessageKind.BossAttackOver, writer =>
            {
                writer.Write((ushort)there.Now.Boss);
                writer.Write(attack.Number);
            }));
        }

        // They jumped. Whether there was anything to jump out of.
        private bool JumpsOut(int player)
        {
            List<int> left = bosses.Where(one => one.Value.Snare?.Player == player && Boss.IsLeftByJumping(one.Key)).Select(one => one.Key).ToList();
            foreach (int boss in left)
                EndSnare(boss, SnareEnd.Freed, player);
            return left.Count > 0;
        }

        // Inside Great-Uncle Gulp nothing else reaches them.
        private bool IsInside(int player, double when) =>
            bosses.Any(one => one.Value.Snare is BossSnare snare && snare.Player == player && when >= snare.Since && Boss.IsLeftByJumping(one.Key));

        private bool IsSnared(int player) => bosses.Values.Any(there => there.Snare?.Player == player);

        // Snared, and not just inside Great-Uncle Gulp: there they may do what they like.
        private bool IsHeldFast(int player) =>
            bosses.Any(one => one.Value.Snare?.Player == player && !Boss.IsLeftByJumping(one.Key));

        private void EndSnaresOn(int player, SnareEnd how, int? by = null)
        {
            foreach (int boss in bosses.Where(one => one.Value.Snare?.Player == player).Select(one => one.Key).ToList())
                EndSnare(boss, how, by);
        }

        // One of the cards that lie open before them. The weapon is theirs in the same step as the card is gone.
        private void ChooseCard(Asked asked, ItemKind card)
        {
            ItemKind weapon = asked.Guest.Who.Gifts.Choose(card);
            if (weapon != ItemKind.None)
            {
                asked.Guest.Who.Receives(new Stack(weapon, 1));
                TellCharacter(asked.Guest);
            }
            Finish(asked, weapon == ItemKind.None ? Refusal.NothingThere : Refusal.None);
        }

        private void TellBoss(BossThere there, ISet<int> newlyOwed = null)
        {
            there.Told = there.Now;
            there.ToldNext = clock + BossHealthEvery;
            if (newlyOwed == null)
                TellEverybody(AboutBoss(there.Now));
            else
                foreach ((int player, Guest guest) in Players())
                    guest.Send(AboutBoss(there.Now, newlyOwed.Contains(player)));
        }

        private void TellBossesHealth()
        {
            foreach (BossThere there in bosses.Values.ToList())
                if (clock >= there.ToldNext && !there.Now.Equals(there.Told))
                    TellBoss(there);
            TellPartsHealth();
        }

        // For whoever comes in. An attack that has begun already is not theirs: they have not all of the place yet.
        private void TellAllBosses(Guest guest)
        {
            foreach (KeyValuePair<int, BossThere> one in bosses.ToList())
            {
                guest.Send(AboutBoss(one.Value.Now));
                if (one.Value.Parts.Length > 0)
                    guest.Send(AboutParts(one.Value));
                if (one.Value.Snare is BossSnare snare)
                    guest.Send(AboutSnare(one.Key, snare));
            }
        }

        private void TellEverybody(byte[] message)
        {
            foreach (Guest guest in Everybody())
                guest.Send(message);
        }

        private static byte[] AboutBoss(BossState boss, bool owed = false) => Messages.Write(MessageKind.Boss, writer =>
        {
            Messages.Write(writer, boss);
            if (NobodyHouse.Outline(boss).HasValue)
                writer.Write(owed);
        });

        private static byte[] AboutSnare(int boss, BossSnare snare) => Messages.Write(MessageKind.Snared, writer =>
        {
            writer.Write((ushort)boss);
            writer.Write(snare.Player);
            writer.Write(snare.Since);
        });
    }
}
