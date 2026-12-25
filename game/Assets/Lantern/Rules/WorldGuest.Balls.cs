using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What the Host says of the balls of Still Coming.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, BallSize> rolled = new Dictionary<int, BallSize>();
        private readonly Dictionary<int, SnowBall> balls = new Dictionary<int, SnowBall>();

        /// <summary>How large the balls are that a Mob pushes, by its number. Only those of Mobs near this player.</summary>
        public IReadOnlyDictionary<int, BallSize> Rolled => rolled;

        /// <summary>
        /// The thrown balls, by their numbers. Ask each with network time where it is (MiddleAt), whether it hurts this player
        /// (Hurts, then BeHit with HurtBy.Ball), and whether it carries them (Carries).
        /// </summary>
        public IReadOnlyDictionary<int, SnowBall> Balls => balls;

        // Whether it was about these.
        private bool HearOfBalls(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Rolled:
                {
                    (int mob, byte size) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadUpTo(r, (int)BallSize.Large)));
                    if (mobs.ContainsKey(mob))
                        rolled[mob] = (BallSize)size;
                    return true;
                }
                case MessageKind.Ball:
                {
                    (int number, SnowBall? ball) = Messages.ReadAll(reader, r =>
                        (r.ReadInt32(), PackedRecord.ReadYesOrNo(r) ? Messages.ReadBall(r) : (SnowBall?)null));
                    if (ball is SnowBall there)
                        balls[number] = there;
                    else
                        balls.Remove(number);
                    return true;
                }
                default:
                    return false;
            }
        }
    }
}
