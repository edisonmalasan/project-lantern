using System;

namespace Lantern.Rules
{
    /// <summary>One action for the owner to take this frame. Spark stays with the Hand.</summary>
    public enum HealUse { None, Heal, StopHeal, Give, StopGiving, Spark, Begin, Cancel, Held, ToLamp }

    /// <summary>Collect these events between reads, even when a tap starts and ends in one frame.</summary>
    [Flags]
    public enum HomeStop
    {
        None = 0, Move = 1, Jump = 2, Dash = 4, Attack = 8, Use = 16, Menu = 32,
        LostControl = 64, Thread = 128, Pull = 256, Snare = 512, Hurt = 1024
    }

    /// <summary>The owner's one choice on the down edge of Heal. Read before the Hand or the thread consumes it.</summary>
    public sealed class HealPress
    {
        private bool down, ghost;
        private HealUse active;
        private double began;
        private Body start;

        public bool Filling => active == HealUse.Begin;
        public bool LowLight { get; private set; }
        public double Progress(double now) => Filling ? Math.Clamp((now - began) / HomeHold.Seconds, 0, 1) : 0;

        /// <summary>A refusal spends the press. Only release arms it again.</summary>
        public void Refused()
        {
            active = HealUse.None;
            ghost = false;
        }

        public HealUse Read(bool held, double now, Body body, LifeNow life, int lightLeft, int healCosts,
            bool holdsFriend = false, bool spark = false, HomeStop stop = HomeStop.None)
        {
            bool fresh = held && !down;
            down = held;
            if (!held)
            {
                HealUse was = active;
                Refused();
                return was switch
                {
                    HealUse.Begin => HealUse.Cancel,
                    HealUse.Give => HealUse.StopGiving,
                    HealUse.Heal => HealUse.StopHeal,
                    _ => HealUse.None
                };
            }
            if (fresh)
            {
                began = now;
                start = body;
                if (life.State != LifeState.Stands)
                {
                    ghost = life.State == LifeState.Ghost;
                    return HealUse.None;
                }
                if (holdsFriend)
                    return active = HealUse.Give;
                if (spark)
                    return active = HealUse.Spark;
                if (life.Health < life.Most && lightLeft >= healCosts)
                    return active = HealUse.Heal;
                if (stop != HomeStop.None)
                    return HealUse.None;
                LowLight = life.Health < life.Most;
                return active = HealUse.Begin;
            }
            if (ghost)
            {
                if (life.State != LifeState.Ghost)
                    ghost = false;
                else if (now >= began + 1)
                {
                    ghost = false;
                    return HealUse.ToLamp;
                }
            }
            if (!Filling)
                return HealUse.None;
            if (life.State != LifeState.Stands || stop != HomeStop.None || spark || holdsFriend || !HomeHold.Still(start, body))
            {
                Refused();
                return HealUse.Cancel;
            }
            if (now < began + HomeHold.Seconds)
                return HealUse.None;
            Refused();
            return HealUse.Held;
        }
    }
}
