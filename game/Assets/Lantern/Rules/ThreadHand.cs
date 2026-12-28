using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What the player does with the Tether button and Move in one step of movement.</summary>
    public struct ThreadInput
    {
        public bool Held;
        /// <summary>True for the one step after the button went down.</summary>
        public bool Pressed;
        /// <summary>Where the mouse or right stick points, if Pointed.</summary>
        public float AimX, AimY;
        public bool Pointed;
        /// <summary>Move as it is held: the rougher aim without mouse or right stick.</summary>
        public float MoveX, MoveY;
        /// <summary>-1 to the left, else to the right.</summary>
        public int Facing;
        public bool Jump, Dash;
        /// <summary>The controls are switched off, as by the pause menu. A thread ends and keeps the speed.</summary>
        public bool Off;
        /// <summary>Fallen, healing, or the screen is fading for a new start. A thread ends.</summary>
        public bool Unable;
        /// <summary>Other code moves the player, such as a pull. Nothing new takes hold.</summary>
        public bool Controlled;
    }

    /// <summary>A friend as this PC sees them.</summary>
    public readonly struct ThreadFriend
    {
        public readonly int Player;
        public readonly Body Body;
        public readonly bool IsGhost;

        public ThreadFriend(int player, Body body, bool isGhost)
        {
            Player = player;
            Body = body;
            IsGhost = isGhost;
        }
    }

    /// <summary>What became of the thread in a step.</summary>
    public enum ThreadEvent
    {
        None,
        /// <summary>It is tied to something new. If it Swings, movement is the thread's from now on.</summary>
        TookHold,
        /// <summary>The button was let go.</summary>
        LetGo,
        /// <summary>What it was tied to is gone or too far, or the Host said no.</summary>
        Lost,
        Jumped,
        Dashed,
        /// <summary>The controls went off, or the player is unable.</summary>
        Stopped,
        /// <summary>A tap on a friend: they are pulled, if the Host agrees.</summary>
        Tapped,
        /// <summary>A press that nothing takes: show and sound Refusal at RefusedAt.</summary>
        Refused,
        /// <summary>Other code took the player: see Drop.</summary>
        Dropped
    }

    public readonly struct ThreadStep
    {
        public readonly ThreadEvent Event;
        /// <summary>Whether the thread that ended drove the player, so that their speed may carry on.</summary>
        public readonly bool Swung;

        public ThreadStep(ThreadEvent what, bool swung = false)
        {
            Event = what;
            Swung = swung;
        }
    }

    /// <summary>
    /// The owner's side of the thread in a World: which hook, friend or Block it would take, when it takes hold, how long
    /// it stays and when it ends. It gives the point to swing from and tells the Host through WorldGuest; the swing
    /// itself is movement's. One for the local player, stepped before movement at 50 steps a second. The rules of what holds a
    /// thread are ThreadAim's and the Host's; those of friends and of the button are Step 0's
    /// (docs/tether-between-players.md).
    /// </summary>
    public sealed class ThreadHand
    {
        private readonly WorldGuest guest;
        private readonly ThreadTuning tuning;
        private readonly Dictionary<int, int> freeAt = new Dictionary<int, int>();
        private int step;
        private int? pressedAt;
        // Also set for a friend hanging from us. We can tap them, but cannot hang from each other.
        private ThreadEnd tap;
        private int tapAt;

        public ThreadHand(WorldGuest guest, ThreadTuning tuning)
        {
            this.guest = guest ?? throw new ArgumentNullException(nameof(guest));
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
        }

        /// <summary>What the thread is tied to, or nothing.</summary>
        public ThreadEnd End { get; private set; }
        public bool IsTied => !End.IsNothing;
        /// <summary>Tied, and not to a Ghost: movement swings from (X, Y).</summary>
        public bool Swings { get; private set; }
        public float X { get; private set; }
        public float Y { get; private set; }
        /// <summary>How long the thread is, from when it took hold.</summary>
        public float Length { get; private set; }
        /// <summary>What a press would take now, to make it glow, and where.</summary>
        public ThreadEnd Aimed { get; private set; }
        public float AimedX { get; private set; }
        public float AimedY { get; private set; }
        /// <summary>Why nothing is aimed at, and at which Block.</summary>
        public ThreadRefusal Refusal { get; private set; }
        public Spot RefusedAt { get; private set; }

        public ThreadStep Step(in ThreadInput input, Body player, IReadOnlyList<ThreadFriend> friends)
        {
            step++;
            if (!guest.IsIn || input.Off || input.Unable)
                return Finish(player, ThreadEvent.Stopped);
            if (input.Jump || input.Dash)
            {
                guest.ShakeOff(player);
                return Finish(player, input.Jump ? ThreadEvent.Jumped : ThreadEvent.Dashed);
            }
            if (input.Controlled)
                return Drop(player);

            if (IsTied)
            {
                // A new wall across the line does not undo a hold. Only the end has to stay.
                if (!guest.Held.Equals(End) || !StillThere(friends)
                    || !player.IsWithin(tuning.Reach * tuning.BreakStretch, X, Y))
                    return Finish(player, ThreadEvent.Lost);
                if (input.Held)
                    return default;
                return Finish(player, IsTap ? ThreadEvent.Tapped : ThreadEvent.LetGo);
            }

            if (input.Pressed)
            {
                pressedAt = step;
                tap = default;
            }
            if (!tap.IsNothing)
            {
                if (!IsTap || !Find(friends, tap.Id, out _))
                    tap = default;
                else if (!input.Held)
                    return Finish(player, ThreadEvent.Tapped);
                else
                    return default;
            }
            Choose(input, player, friends);
            if (!input.Held && !input.Pressed)
                pressedAt = null;
            if (!(pressedAt is int press) || step - press > Steps(tuning.PressEarly))
                return default;
            if (Aimed.IsNothing)
                return input.Pressed && Refusal != ThreadRefusal.None ? new ThreadStep(ThreadEvent.Refused) : default;

            pressedAt = null;
            bool swing = true;
            if (Aimed.To == ThreadTo.Player)
            {
                tap = Aimed;
                tapAt = press;
                if (guest.Threads.TryGetValue(Aimed.Id, out ThreadEnd theirs) && theirs.Equals(ThreadEnd.OnPlayer(guest.Player)))
                    return default;
                Find(friends, Aimed.Id, out ThreadFriend friend);
                swing = !friend.IsGhost;
            }
            if (!input.Held)
                return default;

            // The Host's own PC can have heard a refusal before Hold even returns.
            guest.Hold(Aimed, player);
            if (!guest.Held.Equals(Aimed))
            {
                tap = default;
                return new ThreadStep(ThreadEvent.Lost);
            }
            End = Aimed;
            Swings = swing;
            X = AimedX;
            Y = AimedY;
            Length = Math.Clamp(Distance(X - player.X, Y - player.Y), tuning.MinLength, tuning.Reach);
            Aimed = default;
            return new ThreadStep(ThreadEvent.TookHold);
        }

        /// <summary>A knockback, an instant move or other code took the player: the thread ends and is no tap.</summary>
        public ThreadStep Drop(Body player) => Finish(player, ThreadEvent.Dropped);

        private static int Steps(float seconds) => (int)Math.Round(seconds / 0.02f);
        private bool IsTap => !tap.IsNothing && step - tapAt <= Steps(tuning.TapTime);

        private ThreadStep Finish(Body player, ThreadEvent why)
        {
            pressedAt = null;
            Aimed = default;
            Refusal = ThreadRefusal.None;
            bool pulling = why == ThreadEvent.Tapped;
            ThreadEnd friend = pulling ? tap : End;
            tap = default;
            if (!IsTied && !pulling)
                return default;
            var result = new ThreadStep(why, Swings);
            if (friend.To == ThreadTo.Player)
                freeAt[friend.Id] = step + Steps(tuning.ReattachDelay + (pulling ? tuning.PullTime : 0));
            if (pulling)
                guest.Pull(friend, player);
            else if (guest.Held.Equals(End))
                guest.LetGo(player);
            End = default;
            Swings = false;
            return result;
        }

        private bool StillThere(IReadOnlyList<ThreadFriend> friends)
        {
            if (End.To == ThreadTo.Player)
            {
                if (!Find(friends, End.Id, out ThreadFriend friend) || friend.IsGhost == Swings)
                    return false;
                (X, Y) = (friend.Body.X, friend.Body.Y);
                return true;
            }
            if (guest.Ground != null && guest.Ground.IsUnknown(End.Spot))
                return false;
            if (End.To == ThreadTo.Block)
            {
                if (!(ThreadAim.Holds(guest.World, End.Spot, End.Side) is ThreadHold hold))
                    return false;
                (X, Y) = (hold.X, hold.Y);
                return true;
            }
            WorldObject hook = guest.Objects[End.Spot];
            if (hook == null || !hook.Type.HoldsThread || hook.Spot != End.Spot)
                return false;
            (X, Y) = (hook.ThreadX, hook.ThreadY);
            return true;
        }

        private static bool Find(IReadOnlyList<ThreadFriend> friends, int id, out ThreadFriend friend)
        {
            for (int i = 0; i < friends.Count; i++)
                if (friends[i].Player == id)
                {
                    friend = friends[i];
                    return true;
                }
            friend = default;
            return false;
        }

        private static float Distance(float x, float y) => (float)Math.Sqrt(x * x + y * y);

        private void Choose(in ThreadInput input, Body player, IReadOnlyList<ThreadFriend> friends)
        {
            bool pointed = input.Pointed && (input.AimX != 0 || input.AimY != 0);
            float dx = pointed ? input.AimX : input.MoveX, dy = pointed ? input.AimY : input.MoveY;
            ThreadEnd previous = Aimed;
            ThreadHold? old = previous.To == ThreadTo.Block ? ThreadAim.Holds(guest.World, previous.Spot, previous.Side) : null;
            ThreadChoice block = ThreadAim.Choose(guest.World, player.X, player.Y, dx, dy, pointed, input.Facing,
                tuning, old, guest.Ground);
            var look = new ThreadAim.Look(player.X, player.Y, dx, dy, pointed, input.Facing, tuning, forBlocks: false);
            Aimed = default;
            float best = float.MaxValue;
            bool direct = false;

            // Only look near the player, once per object at the cell containing its tie point.
            Area near = ThreadAim.Around(guest.World, player.X, player.Y, tuning.Reach);
            for (int x = near.X; x <= near.Right; x++)
                for (int y = near.Y; y <= near.Top; y++)
                {
                    WorldObject hook = guest.Objects[new Spot(x, y)];
                    if (hook != null && hook.Type.HoldsThread && (int)hook.ThreadX == x && (int)hook.ThreadY == y)
                        Consider(ThreadEnd.OnObject(hook.Spot), hook.ThreadX, hook.ThreadY);
                }
            for (int i = 0; i < friends.Count; i++)
            {
                ThreadFriend friend = friends[i];
                if (friend.Player == guest.Player || freeAt.TryGetValue(friend.Player, out int until) && step < until)
                    continue;
                Consider(ThreadEnd.OnPlayer(friend.Player), friend.Body.X, friend.Body.Y);
            }

            if (!direct && block.Hold is ThreadHold hold)
            {
                ThreadEnd end = ThreadEnd.OnBlock(hold.Spot, hold.Side);
                bool pointWins = Aimed.To == ThreadTo.Object
                    ? ThreadAim.HookWins(best, Aimed.Equals(previous), block.Score, end.Equals(previous), tuning)
                    : Rank(Aimed, best) < Rank(end, block.Score);
                if (!pointWins)
                    (Aimed, AimedX, AimedY) = (end, hold.X, hold.Y);
            }
            Refusal = Aimed.IsNothing ? block.Refusal : ThreadRefusal.None;
            RefusedAt = block.RefusedAt;

            float Rank(ThreadEnd end, float score) => end.Equals(previous) ? score - tuning.Stickiness : score;

            void Consider(ThreadEnd end, float x, float y)
            {
                float distance = Distance(x - player.X, y - player.Y);
                if (!(distance <= tuning.Reach))
                    return;
                float degrees = look.Degrees(x - player.X, y - player.Y, distance);
                if (!(degrees <= look.Widest))
                    return;
                bool pointedAt = end.To == ThreadTo.Player && pointed && degrees <= tuning.FriendPointDegrees;
                float score = look.Score(degrees, distance, tuning);
                if (direct && !pointedAt || direct == pointedAt && Rank(end, score) >= Rank(Aimed, best))
                    return;
                if (CellCast.First(guest.World, player.X, player.Y, x, y, 0, platformsStop: false, guest.Ground) != null)
                    return;
                (Aimed, AimedX, AimedY) = (end, x, y);
                best = score;
                direct = pointedAt;
            }
        }
    }
}
