using System;
using System.Collections.Generic;
using Deed = Lantern.Rules.WorldHand.Deed;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        // Only the picture. These requests must never spend time saved for digging or presses.
        private void SwingHand(Asked asked, HandMotion swing)
        {
            Guest guest = asked.Guest;
            if (guest.HandChanges < 1 || !guest.Stands)
                return;
            guest.HandChanges--;
            if (swing == null)
            {
                guest.Swing = null;
                return;
            }
            if (!swing.Swings || asked.IsFarFromThere || !asked.There.Reaches(swing.Target)
                || swing.Start > clock + SavedUp || swing.Start + swing.Duration <= clock)
                return;

            double? takes;
            if (swing.Action == Deed.Cut)
            {
                int axe = asked.Bag.PowerOf(Tool.Axe);
                WorldObject tree = objects[swing.Target];
                if (tree == null || Rules.Gather.Of(tree.Kind)?.By != GatherBy.Axe
                    || Rules.Gather.May(world, objects, swing.Target, tree.Kind, asked.There, axe) != Refusal.None)
                    return;
                takes = Rules.Gather.SecondsToCut(axe);
            }
            else
            {
                int pick = asked.Bag.PowerOf(Tool.Pick);
                double? TimeAt(Spot spot) =>
                    Digging.MayDig(world, spot, pick, asked.There, objects.IsProtected) == Refusal.None
                        ? Digging.SecondsFor(world[spot], pick, Digging.Faster(asked.Bag, world[spot].Kind)) : null;
                takes = TimeAt(swing.Target);
                if (swing.Second is Spot second)
                {
                    if (!(TimeAt(second) is double other) || !takes.HasValue)
                        return;
                    takes = Math.Max(takes.Value, other);
                }
            }
            if (takes == swing.Duration)
                guest.Swing = swing;
        }

        private static bool SeesHand(Guest watcher, Guest owner) =>
            watcher != owner && watcher.Seen is Body here && owner.Seen is Body there && MobSpawning.IsNear(here, there);

        // Use the actual place, pick and take-back requests. Only successes earn a push.
        private void TellPush(Asked asked, Deed deed, Spot spot)
        {
            var motion = new HandMotion(deed, spot);
            foreach (Guest watcher in Everybody())
                if (SeesHand(watcher, asked.Guest))
                    TellHand(watcher, asked.Player, motion);
        }

        private void TellHand(Guest watcher, int player, HandMotion motion)
        {
            watcher.Send(Messages.Write(MessageKind.FriendHand, writer =>
            {
                writer.Write(player);
                HandMotion.Write(writer, motion);
            }));
        }

        // Once per change, including coming into view in the middle of a swing.
        private void TellHands()
        {
            foreach (var pair in guests)
            {
                Guest owner = pair.Value;
                if (owner.Swing == null && owner.WatchingHand.Count == 0)
                    continue;
                if (owner.Swing is HandMotion swing && (!owner.Stands || clock >= swing.Start + swing.Duration
                    || !StillThere(swing) || (swing.Second is Spot other && world[other].Kind == BlockKind.None)))
                    owner.Swing = null;
                foreach (Guest watcher in Everybody())
                {
                    HandMotion shown = SeesHand(watcher, owner) ? owner.Swing : null;
                    owner.WatchingHand.TryGetValue(watcher, out HandMotion before);
                    if (shown == before)
                        continue;
                    if (shown == null)
                        owner.WatchingHand.Remove(watcher);
                    else
                        owner.WatchingHand[watcher] = shown;
                    TellHand(watcher, pair.Key, shown);
                }
            }
        }

        private bool StillThere(HandMotion swing) => swing.Action == Deed.Dig
            ? world[swing.Target].Kind != BlockKind.None
            : objects[swing.Target] is WorldObject tree && Rules.Gather.Of(tree.Kind)?.By == GatherBy.Axe;
    }
}
