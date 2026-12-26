using System.Collections.Generic;

namespace Lantern.Rules
{
    public readonly struct HandPicture
    {
        public readonly WorldHand.Deed Action;
        public readonly Spot? Target, Second;
        public readonly double Duration, Progress;
        public Spot? Push => Action is WorldHand.Deed.Place or WorldHand.Deed.Pick or WorldHand.Deed.TakeBack ? Target : null;

        internal HandPicture(WorldHand.Deed action, Spot? target, Spot? second, double duration, double progress)
        {
            Action = action;
            Target = target;
            Second = second;
            Duration = duration;
            Progress = progress;
        }
    }

    public sealed partial class WorldGuest
    {
        public void StepHands(double now) { }
        public HandPicture HandOf(int player) => default;
    }
}
