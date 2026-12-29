using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // What the Host says of bosses, and choosing a card of a beaten one.
    public sealed partial class WorldGuest
    {
        /// <summary>Once when the pending house finishes on this PC. A first snapshot is silent.</summary>
        public event Action HomeIsYours;

        /// <summary>quest.reward_owed for this PC, once when the house is won.</summary>
        public event Action HomePrizeOwed;

        public bool IsSitting { get; private set; }
        public void StandUp() => IsSitting = false;

        public bool CanSit(Spot seat, byte bench, Body player) =>
            IsIn && bosses.TryGetValue(NobodyHome.Number, out BossState boss) && boss.Phase == BossPhase.Fighting
            && lives.TryGetValue(Player, out LifeNow life) && Ground?.IsUnknown(seat) != true
            && NobodySeats.Check(new NobodyHouse(boss.Place), Objects, PartsOf(boss.Boss), Player, life.State,
                player, seat, bench) == Refusal.None;

        /// <summary>Use 0 for a real chair, otherwise the bench's part number. The Host decides.</summary>
        public Refusal Sit(Spot seat, byte bench, Body player)
        {
            if (!IsIn || !bosses.TryGetValue(NobodyHome.Number, out BossState boss) || boss.Phase != BossPhase.Fighting)
                return Refusal.NotYet;
            Ask(MessageKind.Sit, player, writer =>
            {
                writer.Write(boss.Since);
                Messages.Write(writer, seat);
                writer.Write(bench);
            });
            return Refusal.None;
        }

        private static (int, BossPart[]) ReadParts(BinaryReader reader)
        {
            int boss = reader.ReadUInt16();
            BossPart[] parts = Messages.ReadBossParts(reader);
            if (boss == NobodyHome.Number)
                for (int i = 0; i < parts.Length; i++)
                {
                    BossPart part = parts[i];
                    if (NobodySeats.Marker(part.Kind))
                        parts[i] = new BossPart(part.Kind, part.Number, part.Health, part.X, part.Y, reader.ReadInt32());
                }
            return (boss, parts);
        }

        private readonly Dictionary<int, BossState> bosses = new Dictionary<int, BossState>();
        private readonly Dictionary<int, BossAttack> attacks = new Dictionary<int, BossAttack>();
        private readonly Dictionary<int, BossSnare> snares = new Dictionary<int, BossSnare>();
        private readonly Dictionary<int, IReadOnlyList<BossPart>> bossParts = new Dictionary<int, IReadOnlyList<BossPart>>();

        /// <summary>At Old Hush's door, show hush.rings below hush.retry.</summary>
        public bool ShowsRings { get; private set; }

        // One WorldGuest lasts one visit. Keep attack numbers until the try ends, since a hit can be
        // answered after the next attack has begun. HurtBy.Which is the attack number for a boss.
        private readonly HashSet<double> tolls = new HashSet<double>();
        private bool aloneWithHush, hurtByHush, hurtByRing, showedRings;
        private int soloLosses;

        private void HushTries(BossState state)
        {
            if (state.Boss != Hush.Number || state.Phase != BossPhase.Fighting)
                return;
            if (!bosses.TryGetValue(Hush.Number, out BossState last) || last.Phase != BossPhase.Fighting)
            {
                ShowsRings = false;
                aloneWithHush = true;
                hurtByHush = hurtByRing = false;
                tolls.Clear();
            }
            if (state.Players > 1)
                aloneWithHush = false;
        }

        private void HushAttacks(int boss, BossAttack attack)
        {
            if (boss == Hush.Number && attack.Move == (int)HushMove.Toll)
                tolls.Add(attack.Number);
        }

        private void HushHurts(HurtBy by, int damage)
        {
            if (by.Of != HurtOf.Boss || by.Number != Hush.Number || damage <= 0)
                return;
            hurtByHush = true;
            hurtByRing |= tolls.Contains(by.Which);
        }

        private void HushWon(int boss, BossLoss loss)
        {
            // Lost may already have arrived. Only the loss notice counts, never a retreat.
            if (boss != Hush.Number || !aloneWithHush || !hurtByHush)
                return;
            aloneWithHush = false;
            soloLosses++;
            if (!showedRings && soloLosses >= 2 && hurtByRing)
                ShowsRings = showedRings = true;
        }

        /// <summary>All bosses by their numbers.</summary>
        public IReadOnlyDictionary<int, BossState> Bosses => bosses;

        /// <summary>The last attack of each boss, until the next one or until it is broken off. It may have run out.</summary>
        public IReadOnlyDictionary<int, BossAttack> Attacks => attacks;

        /// <summary>Who is held fast by which boss.</summary>
        public IReadOnlyDictionary<int, BossSnare> Snares => snares;

        /// <summary>
        /// All the parts of a boss that has several, while it fights. Look for what is new or gone by their numbers.
        /// </summary>
        public IReadOnlyList<BossPart> PartsOf(int boss) =>
            bossParts.TryGetValue(boss, out IReadOnlyList<BossPart> parts) ? parts : Array.Empty<BossPart>();

        /// <summary>
        /// This boss attacks. Make the attack now, before any Block changes. An older one is over. Not said while the ground
        /// of its place has not all arrived.
        /// </summary>
        public event Action<int, BossAttack> BossAttacks;

        /// <summary>This attack is broken off: nothing of it warns or hurts any longer.</summary>
        public event Action<int, BossAttack> BossAttackOver;

        /// <summary>One wave or ring of the attack that runs is shoved away.</summary>
        public event Action<int, int> BossPartGone;

        public event Action<int, BossSnare> Snared;

        /// <summary>This player is no longer snared by this boss, why, and who freed them, if somebody did.</summary>
        public event Action<int, int, SnareEnd, int?> SnareOver;

        /// <summary>For the line after a lost fight.</summary>
        public event Action<int, BossLoss> BossLost;

        /// <summary>Chooses one of the cards that lie open in Gifts. The weapon comes when the Host has said so.</summary>
        public Refusal ChooseCard(ItemKind card, Body player)
        {
            if (!IsIn || !character.Gifts.Cards.Contains(card))
                return Refusal.NothingThere;
            Ask(MessageKind.ChooseCard, player, writer => writer.Write((ushort)card));
            return Refusal.None;
        }

        /// <summary>
        /// This player jumps while a boss holds them. False if that does not free them. True: they are free at once, and
        /// SnareOver is not said for them any more, nor do they hold a thread. The Host hears that they have pulled
        /// themselves out.
        /// </summary>
        public bool JumpsOut(Body player)
        {
            List<int> left = snares.Where(one => one.Value.Player == Player && Boss.IsLeftByJumping(one.Key)).Select(one => one.Key).ToList();
            if (!IsIn || left.Count == 0)
                return false;
            foreach (int boss in left)
                snares.Remove(boss);
            HoldNothing();
            Ask(MessageKind.Pull, player, writer => Messages.Write(writer, ThreadEnd.OnPlayer(Player)));
            return true;
        }

        // Whether it was about bosses.
        private bool HearOfBosses(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Boss:
                {
                    (BossState state, bool owed) = Messages.ReadAll(reader, r =>
                    {
                        BossState boss = Messages.ReadBoss(r);
                        return (boss, NobodyHouse.Outline(boss).HasValue && PackedRecord.ReadYesOrNo(r));
                    });
                    // The wake is told before any sent-home marks, even if the baker stays on the same Spot.
                    if (state.Phase == BossPhase.Fighting
                        && (!bosses.TryGetValue(state.Boss, out BossState previous) || previous.Phase != BossPhase.Fighting))
                        sentHome.Clear();
                    bool yours = state.Boss == NobodyHome.Number && state.Phase == BossPhase.Beaten && state.PartHealth == 0
                        && bosses.TryGetValue(state.Boss, out BossState was) && NobodyHouse.Outline(was).HasValue;
                    bool reward = owed && bosses.TryGetValue(state.Boss, out BossState last) && last.Phase == BossPhase.Fighting;
                    HushTries(state);
                    bosses[state.Boss] = state;
                    if (reward)
                        HomePrizeOwed?.Invoke();
                    if (yours)
                        HomeIsYours?.Invoke();
                    if (state.Phase != BossPhase.Fighting)
                    {
                        bossParts.Remove(state.Boss);
                        if (state.Boss == NobodyHome.Number)
                            EndHouseOrder();
                    }
                    return true;
                }
                case MessageKind.BossParts:
                {
                    (int boss, BossPart[] parts) = Messages.ReadAll(reader, ReadParts);
                    if (bosses.TryGetValue(boss, out BossState fights) && fights.Phase == BossPhase.Fighting)
                        bossParts[boss] = parts;
                    return true;
                }
                case MessageKind.BossAttack:
                {
                    (int boss, BossAttack attack) = Messages.ReadAll(reader, r => (r.ReadUInt16(), Messages.ReadBossAttack(r)));
                    if (boss == NobodyHome.Number && attack.Move > (int)NobodyMove.Tilt)
                        throw new InvalidDataException("Unknown house order.");
                    attacks.Remove(boss);
                    if (boss == NobodyHome.Number)
                        EndHouseOrder();
                    // The Host's own player has no Ground to wait for.
                    if (!bosses.TryGetValue(boss, out BossState there) || Ground?.Has(there.Place) == false)
                        return true;
                    attacks[boss] = attack;
                    if (boss == NobodyHome.Number)
                        BeginHouseOrder(there, attack);
                    BossAttacks?.Invoke(boss, attack);
                    return true;
                }
                case MessageKind.BossAttackOver:
                {
                    (int boss, int number) = Messages.ReadAll(reader, r => (r.ReadUInt16(), r.ReadInt32()));
                    if (attacks.TryGetValue(boss, out BossAttack attack) && attack.Number == number)
                    {
                        attacks.Remove(boss);
                        if (boss == NobodyHome.Number)
                            EndHouseOrder();
                        BossAttackOver?.Invoke(boss, attack);
                    }
                    return true;
                }
                case MessageKind.BossPartGone:
                {
                    (int boss, int number, int part) = Messages.ReadAll(reader, r => (r.ReadUInt16(), r.ReadInt32(), r.ReadByte()));
                    if (attacks.TryGetValue(boss, out BossAttack attack) && attack.Number == number)
                        BossPartGone?.Invoke(boss, part);
                    return true;
                }
                case MessageKind.Snared:
                {
                    (int boss, BossSnare snare) = Messages.ReadAll(reader, r =>
                        (r.ReadUInt16(), new BossSnare(r.ReadInt32(), Messages.ReadTime(r))));
                    snares[boss] = snare;
                    Snared?.Invoke(boss, snare);
                    return true;
                }
                case MessageKind.SnareOver:
                {
                    (int boss, int player, SnareEnd how, int? by) = Messages.ReadAll(reader, ReadSnareOver);
                    if (snares.Remove(boss))
                        SnareOver?.Invoke(boss, player, how, by);
                    return true;
                }
                case MessageKind.BossLost:
                {
                    (int boss, BossLoss loss) = Messages.ReadAll(reader, r => (r.ReadUInt16(), Messages.ReadBossLoss(r)));
                    BossLost?.Invoke(boss, loss);
                    return true;
                }
                default:
                    return false;
            }
        }

        private static (int, int, SnareEnd, int?) ReadSnareOver(BinaryReader reader)
        {
            int boss = reader.ReadUInt16(), player = reader.ReadInt32();
            var how = (SnareEnd)Messages.ReadUpTo(reader, (int)SnareEnd.Over);
            if (how == 0)
                throw new InvalidDataException("It is over, and not why.");
            bool isFreed = PackedRecord.ReadYesOrNo(reader);
            int by = reader.ReadInt32();
            return (boss, player, how, isFreed ? by : (int?)null);
        }
    }
}
