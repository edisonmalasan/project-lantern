using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private const double BunWarmSeconds = 300, PegThankSeconds = 4;

        private readonly WorldQuests quests = new WorldQuests();
        private double? bunUntil, pegThankUntil;
        private int? bunCarrier;
        private bool bunConvertedCold;

        private bool IsThankingPeg(ResidentKind kind) =>
            kind == ResidentKind.Peg && pegThankUntil is double until && clock < until;

        internal void BunOut(int? carrier, double warmUntil)
        {
            if (bunCarrier == carrier && bunUntil == warmUntil)
                return;
            bunCarrier = carrier;
            bunUntil = warmUntil;
            bunConvertedCold = false;
            TellQuests();
        }

        private void SetBunCarrier(int? carrier)
        {
            if (bunCarrier == carrier)
                return;
            bunCarrier = carrier;
            TellQuests();
        }

        private void DropBunOnDisconnect()
        {
            if (quests.BunDone || !bunUntil.HasValue)
                return;
            bunUntil = null;
            bunCarrier = null;
            bunConvertedCold = false;
            TellQuests();
        }

        private QuestState QuestsNow()
        {
            bool hasPeg = residents.All.TryGetValue(ResidentKind.Peg, out ResidentState peg);
            bool? right = null;
            int depth = 0;
            if (hasPeg && peg.Act == ResidentAct.Stopped)
            {
                Spot lamp = ResidentWays.FirstLamp(plan, objects);
                right = peg.Feet.X > lamp.X;
                depth = Math.Max(0, lamp.Y - peg.Feet.Y + 5) / 10 * 10;
            }
            bool warmNow = bunUntil.HasValue && clock <= bunUntil.Value;
            float seconds = (float)Math.Max(0, (bunUntil ?? clock) - clock);
            if (warmNow && seconds == 0)
                seconds = 1e-4f;
            BunStage bun = quests.BunDone ? BunStage.Done
                : bunUntil.HasValue ? warmNow ? BunStage.Warm : BunStage.Cold
                : hasPeg && Crumb is ResidentState baker && IsAwake(baker) ? BunStage.Ready : BunStage.NotYet;
            return new QuestState(bun, bunCarrier, seconds, right, depth, quests.Mark, quests.DoorDone);
        }

        private void TellQuests(Guest guest) => guest.Send(QuestsNow().Pack());
        private void TellQuests() => TellEverybody(QuestsNow().Pack());

        private void StepQuests()
        {
            if (quests.BunDone || bunConvertedCold || !(bunUntil is double until) || clock <= until)
                return;
            TurnBunCold();
        }

        private void TurnBunCold()
        {
            bunConvertedCold = true;
            foreach ((int _, Guest guest) in Players())
            {
                Bag bag = guest.Who.Bag;
                for (int place = 1; place < Bag.Places; place++)
                    if (bag[place].Kind == ItemKind.Bun)
                        bag.Put(place, new Stack(ItemKind.ColdBun, 1), bag.IsFavourite(place));
            }
            foreach (int id in loose.Ids.ToArray())
                if (loose[id].Kind == ItemKind.Bun)
                    loose.ReplaceKind(id, ItemKind.ColdBun);
            foreach (Helper mouse in loads.Keys)
                if (mouse.Carries == ItemKind.Bun)
                    mouse.Carries = ItemKind.ColdBun;
            TellLoose();
            TellQuests();
        }

        private void ClearAllBuns(Guest exceptForTell = null)
        {
            foreach ((int _, Guest guest) in Players())
            {
                bool changed = false;
                Bag bag = guest.Who.Bag;
                for (int place = 1; place < Bag.Places; place++)
                    if (Item.IsBun(bag[place].Kind))
                    {
                        bag.Put(place, default);
                        changed = true;
                    }
                if (changed && guest != exceptForTell)
                    TellBag(guest);
            }
            foreach (Helper mouse in loads.Keys.ToArray())
                if (Item.IsBun(loose[loads[mouse].Id].Kind))
                    LayDown(mouse, SpotOf(mouse), null);
            foreach (int id in loose.Ids.ToArray())
                if (Item.IsBun(loose[id].Kind))
                    loose.UseUpOne(id);
            TellLoose();
        }

        private static int FindBunPlace(Bag bag, ItemKind? onlyKind = null)
        {
            for (int place = 1; place < Bag.Places; place++)
            {
                ItemKind kind = bag[place].Kind;
                if (onlyKind.HasValue ? kind == onlyKind.Value : Item.IsBun(kind))
                    return place;
            }
            return 0;
        }

        private void MarkPegsDoor(Spot door)
        {
            if (quests.DoorDone || quests.Mark == door)
                return;
            quests.Mark = door;
            TellQuests();
        }

        private Refusal ChangedQuest(Asked asked)
        {
            TellQuests(asked.Guest);
            return Refusal.Changed;
        }

        private Action<Asked> ReadQuest(BinaryReader reader)
        {
            var wish = (QuestWish)reader.ReadByte();
            if (wish < QuestWish.TakeBun || wish > QuestWish.Door)
                throw new InvalidDataException("Unknown Quest request.");
            return asked =>
            {
                ResidentKind who = wish == QuestWish.TakeBun ? ResidentKind.Crumb : ResidentKind.Peg;
                if (asked.Guest.Life.HealsAt.HasValue)
                    Finish(asked, Refusal.NotYet);
                else if (!residents.All.TryGetValue(who, out ResidentState it) || !IsAwake(it)
                    || asked.IsFarFromThere || !CanAsk(it, asked.There))
                    Finish(asked, Refusal.TooFar);
                else if (wish == QuestWish.TakeBun)
                    Finish(asked, TakeBun(asked));
                else if (wish == QuestWish.GiveBun)
                    Finish(asked, GiveBun(asked));
                else
                    Finish(asked, AskDoor(asked));
            };
        }

        private Refusal TakeBun(Asked asked)
        {
            if (!residents.All.ContainsKey(ResidentKind.Peg) || quests.BunDone)
                return ChangedQuest(asked);
            if (bunUntil is double until)
            {
                bool warm = clock <= until;
                if (!warm && !bunConvertedCold)
                    TurnBunCold();
                if (warm && bunCarrier.HasValue)
                    return ChangedQuest(asked);
                bool replacesOwn = !warm && FindBunPlace(asked.Bag) > 0;
                if (!replacesOwn && !asked.Bag.HasRoomFor(new Stack(ItemKind.Bun, 1)))
                    return Refusal.NoRoom;
                ClearAllBuns(asked.Guest);
            }
            else if (!asked.Bag.HasRoomFor(new Stack(ItemKind.Bun, 1)))
                return Refusal.NoRoom;

            asked.Bag.Add(new Stack(ItemKind.Bun, 1));
            bunUntil = clock + BunWarmSeconds;
            bunCarrier = asked.Player;
            bunConvertedCold = false;
            TellQuests();
            return Refusal.None;
        }

        private Refusal GiveBun(Asked asked)
        {
            if (quests.BunDone || !(bunUntil is double until))
                return ChangedQuest(asked);
            if (clock > until)
            {
                if (!bunConvertedCold)
                    TurnBunCold();
                return ChangedQuest(asked);
            }
            int place = FindBunPlace(asked.Bag, ItemKind.Bun);
            if (place == 0)
                return ChangedQuest(asked);

            asked.Bag.Put(place, default);
            bunUntil = null;
            bunCarrier = null;
            bunConvertedCold = false;
            quests.BunDone = true;

            ResidentState peg = residents.All[ResidentKind.Peg];
            double stepEnds = peg.Next.HasValue ? Math.Max(clock, peg.Since + ResidentState.StepSeconds) : clock;
            pegThankUntil = stepEnds + PegThankSeconds;
            Walk pegWalk = WalkOf(ResidentKind.Peg);
            ForgetPromise(pegWalk);
            pegWalk.ReadingSince = null;
            pegWalk.Check = true;

            PayBunReward(asked.Player);
            SaveResidents();
            return Refusal.None;
        }

        private Refusal AskDoor(Asked asked)
        {
            if (quests.DoorDone || !(quests.Mark is Spot mark)
                || !residents.All.TryGetValue(ResidentKind.Peg, out ResidentState peg)
                || peg.Act != ResidentAct.Housed)
                return ChangedQuest(asked);
            if (objects[mark] is WorldObject door && door.Kind == ObjectKind.Door)
            {
                objects.Fall(door, loose);
                TellObjects(Chunk.Of(mark));
            }
            return Refusal.None;
        }

        private void DoorHung(int by, Spot spot)
        {
            if (quests.DoorDone || quests.Mark != spot)
                return;
            quests.DoorDone = true;
            quests.Mark = null;
            PayDoorReward(by);
            SaveResidents();
        }

        private void PayDoorReward(int by)
        {
            QuestState state = QuestsNow();
            foreach ((int _, Guest guest) in Players())
            {
                (byte first, byte second, byte third) = DrawPlainColours();
                bool anyOwed = false;
                foreach (byte colour in new[] { first, second, third })
                {
                    Stack left = guest.Who.Bag.Add(new Stack(new Thing(ItemKind.PaintPot, colour: colour), 1));
                    if (!left.IsNothing)
                    {
                        guest.Who.Owed.Add(left);
                        anyOwed = true;
                    }
                }
                PayCoinsAndTell(guest, state, new QuestReward(by, door: true, owed: anyOwed, first, second, third));
            }
        }

        private (byte First, byte Second, byte Third) DrawPlainColours()
        {
            const int plainCount = 12;
            byte[] pool = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            for (int i = 0; i < 3; i++)
            {
                int pick = i + Rolls.Pick(plainCount - i);
                (pool[i], pool[pick]) = (pool[pick], pool[i]);
            }
            return (pool[0], pool[1], pool[2]);
        }

        private void PayBunReward(int by)
        {
            QuestState state = QuestsNow();
            foreach ((int _, Guest guest) in Players())
            {
                Stack rest = guest.Who.Bag.Add(new Stack(ItemKind.RestPotion, 2));
                if (!rest.IsNothing)
                    guest.Who.Owed.Add(rest);
                PayCoinsAndTell(guest, state, new QuestReward(by, door: false, owed: !rest.IsNothing));
            }
        }

        private void PayCoinsAndTell(Guest guest, QuestState state, QuestReward reward)
        {
            guest.Who.Coins = Owed.Sum(guest.Who.Coins, 60);
            TellCharacter(guest);
            guest.Send(state.Pack(reward));
        }

        private bool CanAsk(ResidentState it, Body here)
        {
            (float x, float y) = it.FeetAt(clock);
            return here.IsWithin(CounterReach, x, y + 1);
        }
    }

    public sealed partial class WorldGuest
    {
        public QuestState Quests { get; private set; }
        public event Action<QuestReward> QuestDone;

        public void AskQuest(QuestWish wish, Body player)
        {
            if (IsIn)
                Ask(MessageKind.Quest, player, writer => writer.Write((byte)wish));
        }

        private void HearQuests(BinaryReader reader)
        {
            (QuestState state, QuestReward? reward) = Messages.ReadAll(reader, r => QuestState.Read(r, World, lives.ContainsKey));
            Quests = state;
            if (reward.HasValue)
                QuestDone?.Invoke(reward.Value);
        }
    }
}
