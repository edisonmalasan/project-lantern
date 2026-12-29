using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        // Only the unfinished dig needs to hear a gear change between hand steps.
        internal WorldHand DiggingHand { private get; set; }

        internal void ShowSwing(HandMotion motion, Body player)
        {
            if (IsIn)
                Ask(MessageKind.SwingHand, player, writer => HandMotion.Write(writer, motion));
        }

        // Two pushes may arrive in the same step after a wait on the line. Show each once, in order.
        private sealed class FriendHand
        {
            public HandMotion Swing;
            public readonly Queue<HandMotion> Pushes = new Queue<HandMotion>();
            public HandPicture Picture;
        }

        private readonly Dictionary<int, FriendHand> hands = new Dictionary<int, FriendHand>();

        /// <summary>Call once per step with the current network time, before reading HandOf.</summary>
        public void StepHands(double now)
        {
            foreach (FriendHand hand in hands.Values)
            {
                if (hand.Swing != null && now > hand.Swing.Start + hand.Swing.Duration)
                    hand.Swing = null;
                hand.Picture = hand.Pushes.Count > 0 ? hand.Pushes.Dequeue().At(now)
                    : hand.Swing?.At(now) ?? default;
            }
        }

        /// <summary>A friend's hand for this step. For one's own hand use WorldHand.Picture.</summary>
        public HandPicture HandOf(int player) => hands.TryGetValue(player, out FriendHand hand) ? hand.Picture : default;

        private void HearHand(BinaryReader reader)
        {
            (int player, HandMotion motion) = Messages.ReadAll(reader, r => (r.ReadInt32(), HandMotion.Read(r)));
            if (player == Player || !lives.TryGetValue(player, out LifeNow life) || life.State != LifeState.Stands)
                return;
            if (!hands.TryGetValue(player, out FriendHand hand))
                hands.Add(player, hand = new FriendHand());
            if (motion == null || motion.Swings)
                hand.Swing = motion;
            else
                hand.Pushes.Enqueue(motion);
        }
    }
}
