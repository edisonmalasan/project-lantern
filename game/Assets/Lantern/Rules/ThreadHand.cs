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
    /// itself is movement's. One for each player on this PC, stepped with movement, before it. The rules of what holds a
    /// thread are ThreadAim's and the Host's; those of friends and of the button are Step 0's
    /// (docs/tether-between-players.md).
    /// </summary>
    public sealed class ThreadHand
    {
        public ThreadHand(WorldGuest guest, ThreadTuning tuning)
        {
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

        public ThreadStep Step(in ThreadInput input, Body player, IReadOnlyList<ThreadFriend> friends) => default;

        /// <summary>A knockback, an instant move or other code took the player: the thread ends and is no tap.</summary>
        public ThreadStep Drop(Body player) => default;
    }
}
