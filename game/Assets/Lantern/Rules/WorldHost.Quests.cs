using System;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private readonly WorldQuests quests = new WorldQuests();
        private double? bunUntil;
        private int? bunCarrier;

        // The bun itself belongs to the next slice. Only a change of hands or state needs a message.
        internal void BunOut(int? carrier, double warmUntil)
        {
            if (bunCarrier == carrier && bunUntil == warmUntil)
                return;
            bunCarrier = carrier;
            bunUntil = warmUntil;
            TellQuests();
        }

        private QuestState QuestsNow()
        {
            bool hasPeg = residents.All.TryGetValue(ResidentKind.Peg, out ResidentState peg);
            bool? right = null;
            int depth = 0;
            if (hasPeg && peg.Act == ResidentAct.Stopped)
            {
                ResidentWays.ByLamp(plan, objects, _ => true, true, out Spot lamp);
                right = peg.Feet.X > lamp.X;
                depth = Math.Max(0, lamp.Y - peg.Feet.Y + 5) / 10 * 10;
            }
            float seconds = (float)Math.Max(0, (bunUntil ?? clock) - clock);
            BunStage bun = quests.BunDone ? BunStage.Done
                : bunUntil.HasValue ? seconds > 0 ? BunStage.Warm : BunStage.Cold
                : hasPeg && Crumb is ResidentState baker && IsAwake(baker) ? BunStage.Ready : BunStage.NotYet;
            return new QuestState(bun, bunCarrier, seconds, right, depth, quests.Mark, quests.DoorDone);
        }

        private void TellQuests(Guest guest) => guest.Send(QuestsNow().Pack());
        private void TellQuests() => TellEverybody(QuestsNow().Pack());

        private void MarkPegsDoor(Spot door)
        {
            if (quests.DoorDone || quests.Mark == door)
                return;
            quests.Mark = door;
            TellQuests();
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
                else
                {
                    // The request numbers are settled now. No bun or door can be given out yet.
                    TellQuests(asked.Guest);
                    Finish(asked, Refusal.Changed);
                }
            };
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
