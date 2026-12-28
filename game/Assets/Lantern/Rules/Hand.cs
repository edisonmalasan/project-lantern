using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum HandEventKind : byte
    {
        /// <summary>A use begins.</summary>
        Started,
        /// <summary>It strikes, or the shot leaves.</summary>
        Blow,
        /// <summary>It can hurt no longer.</summary>
        Over,
        /// <summary>The rest has ended.</summary>
        Ready,
        /// <summary>A dash or a knockback broke off the start: there is no blow.</summary>
        BrokenOff,
        /// <summary>A wound weapon is tighter.</summary>
        Click,
        /// <summary>The candle is ready for a second flame.</summary>
        Glow,
        /// <summary>The Street Lamp was held over to the end of its swing: it would stay in the ground.</summary>
        Plant,
        /// <summary>A far Street Lamp has been called for long enough: it comes back.</summary>
        Recall,
        /// <summary>
        /// The baton was held long enough: the Helper is sent where its player points. Or attack was, after the moth of the
        /// Porch Light: the lamp is hung, or clicked off.
        /// </summary>
        Order,
        /// <summary>
        /// Attack was pressed with Heal held, for a Big Spark: a heal under way, or Light on its way to a friend, ends and
        /// costs nothing. Tell the HealKey, so that no new one begins. It belongs to no use.
        /// </summary>
        EndsHeal,
        /// <summary>Too little Light for a Big Spark: a dry puff. At a press it belongs to no use, and a heal goes on.</summary>
        Puff,
        /// <summary>Release the Conker in the direction now aimed.</summary>
        Cast
    }

    /// <summary>Where the Street Lamp is, as its hand is told.</summary>
    public enum LampAt : byte
    {
        InHand,
        /// <summary>Planted, and near enough to pull out.</summary>
        Near,
        /// <summary>Planted, and further off: it can be called.</summary>
        Far
    }

    public readonly struct HandEvent
    {
        public readonly HandEventKind Kind;
        /// <summary>When it was due, which may be a little before now.</summary>
        public readonly double At;
        public readonly int Use, Strength;
        /// <summary>It is about a Big Spark.</summary>
        public readonly bool IsBig;

        public HandEvent(HandEventKind kind, double at, int use, int strength, bool isBig = false)
        {
            IsBig = isBig;
            Kind = kind;
            At = at;
            Use = use;
            Strength = strength;
        }

        public override string ToString() => $"{Kind} {Use}/{Strength}{(IsBig ? " big" : "")} at {At}";
    }

    /// <summary>
    /// The hand of a weapon: the button, the beat and the rest. It reads no aim and knows no place, and it does nothing
    /// itself: it says when to strike. Time is in seconds, and every event carries the moment it was due, so that how
    /// often it is asked changes nothing. A press, a release, a dash or a break first brings it up to that moment.
    /// </summary>
    public sealed class Hand
    {
        /// <summary>A press this long before the end of the rest is remembered.</summary>
        public const double Remember = 0.15;
        /// <summary>
        /// How long the candle is held after its first flame before a second is ready, and the Porch Light after its moth.
        /// </summary>
        public const double StickHold = 0.40;
        /// <summary>How long attack is held after the press for the baton's order.</summary>
        public const double OrderHold = 0.30;
        /// <summary>The rest after a start that was broken off.</summary>
        public const double BrokenRest = 0.20;
        /// <summary>A press this long before to this long after the end of the rest is on the beat.</summary>
        public const double BeatEarly = 0.10, BeatLate = 0.12;

        // Times are sums of broken numbers: this near is the same moment.
        private const double Same = 1e-6;

        private readonly Weapon weapon;
        private readonly Func<int> nextUse;
        private readonly Func<bool> canPay;
        private int ownUses;

        // What has happened in the call that is running; null while nothing has, so that most steps make no list.
        private List<HandEvent> said;

        private double now = double.NegativeInfinity;
        private bool held, remembered, rememberedBig;

        // The use in hand, from its start to the end of its rest.
        private bool busy, struck, over, big;
        private int use, strength;
        private double blowAt, overAt, readyAt;

        // A wound weapon between its start and its shot: when the winding began, the clicks heard, and whether the finger
        // has left, so that the shot goes by itself at the first click.
        private bool winding, released;
        private double windFrom;
        private int clicks;

        // The candle: whether the finger has stayed since the press, when it will glow, and whether it does.
        private bool sticky, glowing;
        private double glowAt = double.PositiveInfinity;

        // The Street Lamp: the use in hand pulls it out, and when a call of the far one is long enough.
        private bool pulling, waits;
        private double callAt = double.PositiveInfinity;

        // The baton and the Porch Light: when the finger will have stayed long enough for the order.
        private double orderAt = double.PositiveInfinity;

        // The beat: the swings on it so far, the end of the last swing's rest, and the first press since it began.
        private int count;
        private double beatEnd = double.NegativeInfinity;
        private double? judged;

        /// <summary>
        /// For the Street Lamp: where it is. The caller sets it after a Plant or a Recall event, and as the player
        /// walks. The hand does nothing further in the call that says Plant or Recall.
        /// </summary>
        public LampAt Lamp { get; set; }

        /// <summary>
        /// nextUse numbers the uses of one player, over all their weapons. They only grow. canPay: whether the player has
        /// the Light for a Big Spark now (WorldGuest.LightLeft); without it there is none.
        /// </summary>
        public Hand(Weapon weapon, Func<int> nextUse = null, Func<bool> canPay = null)
        {
            this.canPay = canPay ?? (() => false);
            this.weapon = weapon ?? throw new ArgumentNullException(nameof(weapon));
            this.nextUse = nextUse ?? (() => ++ownUses);
        }

        /// <summary>
        /// withHeal: Heal is held at this moment, so a Spark weapon throws its Big Spark. Of what is pressed in the same
        /// picture, read Heal first.
        /// </summary>
        public IReadOnlyList<HandEvent> Press(double at, bool withHeal = false)
        {
            Run(at);
            bool asBig = withHeal && weapon.Big != null;
            // Too early in a rest, a press is nothing at all.
            bool begins = !busy, counts = begins || now >= readyAt - Remember - Same;
            if (asBig && counts && !canPay())
            {
                Say(new HandEvent(HandEventKind.Puff, now, 0, 1, true));
                return Heard();
            }
            held = true;
            judged ??= now;
            if (counts)
            {
                if (asBig)
                    Say(new HandEvent(HandEventKind.EndsHeal, now, 0, 1, true));
                remembered = true;
                rememberedBig = asBig;
            }
            if (begins)
            {
                Begin(now);
                Run();
            }
            return Heard();
        }

        public IReadOnlyList<HandEvent> Release(double at)
        {
            Run(at);
            if (weapon.Style == HandStyle.Orbit && busy && !over)
                Cast(now);
            held = sticky = false;
            glowAt = callAt = orderAt = double.PositiveInfinity;
            if (winding)
            {
                if (clicks > 0)
                    Shoot(now);
                else
                {
                    // A tap: the shot is settled, and leaves at the first click.
                    released = true;
                    readyAt = windFrom + ClickStep + weapon.Hit + weapon.Rest;
                }
                Run();
            }
            else if (glowing)
            {
                glowing = false;
                Throw();
                Run();
            }
            return Heard();
        }

        /// <summary>A dash breaks a start off. During hit and rest it changes nothing but that no order follows.</summary>
        public IReadOnlyList<HandEvent> Dash(double at)
        {
            Run(at);
            BreakOff();
            orderAt = double.PositiveInfinity;
            return Heard();
        }

        /// <summary>A knockback breaks a start off as a dash does, and puts out the candle's glow.</summary>
        public IReadOnlyList<HandEvent> Knockback(double at)
        {
            Run(at);
            BreakOff();
            PutOut();
            return Heard();
        }

        /// <summary>A fall, a heal, a snare or the pause menu: it forgets the button and the beat as well.</summary>
        public IReadOnlyList<HandEvent> Break(double at)
        {
            Run(at);
            if (weapon.Style == HandStyle.Orbit && !over)
                struck = false;
            BreakOff();
            PutOut();
            held = false;
            ForgetTheBeat();
            return Heard();
        }

        public IReadOnlyList<HandEvent> Advance(double now)
        {
            Run(now);
            return Heard();
        }

        private double ClickStep => weapon.Start / weapon.Strengths;

        private IReadOnlyList<HandEvent> Heard()
        {
            IReadOnlyList<HandEvent> heard = (IReadOnlyList<HandEvent>)said ?? Array.Empty<HandEvent>();
            said = null;
            return heard;
        }

        private void Run(double at)
        {
            now = Math.Max(now, at);
            Run();
        }

        private void Run()
        {
            // After a Plant or a Recall the caller says what became of the lamp, before anything further.
            waits = false;
            while (!waits)
                if (winding)
                {
                    double due = windFrom + (clicks + 1) * ClickStep;
                    if (clicks == weapon.Strengths || due > now + Same)
                        break;
                    strength = ++clicks;
                    Say(HandEventKind.Click, due);
                    if (released)
                        Shoot(due);
                }
                else if (busy && !struck && big && blowAt <= now + Same && !canPay())
                {
                    // The Light went since the press.
                    struck = over = true;
                    readyAt = blowAt + BrokenRest;
                    Say(HandEventKind.Puff, blowAt);
                }
                else if (busy && (!struck || weapon.Style == HandStyle.Orbit && !over) && blowAt <= now + Same)
                {
                    struck = true;
                    Say(HandEventKind.Blow, blowAt);
                    if (weapon.Style == HandStyle.Orbit)
                    {
                        blowAt += Conker.Turn;
                    }
                    if (weapon.Style == HandStyle.Candle && sticky)
                        glowAt = blowAt + StickHold;
                    if (weapon.Style == HandStyle.Hang && sticky)
                        orderAt = blowAt + StickHold;
                }
                else if (busy && struck && !over && overAt <= now + Same)
                {
                    over = true;
                    Say(HandEventKind.Over, overAt);
                    // Still holding when the swing is over: it stays in the ground.
                    if (weapon.Style == HandStyle.Lamp && !pulling && sticky)
                    {
                        sticky = false;
                        Say(HandEventKind.Plant, overAt);
                        waits = true;
                    }
                }
                // What is due first is said first: the rest of the Porch Light ends before its hold.
                else if (orderAt <= now + Same && !(busy && over && readyAt < orderAt))
                {
                    Say(HandEventKind.Order, orderAt);
                    orderAt = double.PositiveInfinity;
                }
                else if (busy && over && readyAt <= now + Same)
                {
                    busy = false;
                    Say(HandEventKind.Ready, readyAt);
                    // A remembered press, or a held button: holding repeats a swing and winds a bow. The candle's
                    // holding is its trick, and a Big Spark takes a press each time.
                    if (remembered || held && !big && weapon.Style != HandStyle.Candle && weapon.Style != HandStyle.Hang
                        && weapon.Style != HandStyle.Once
                        && weapon.Style != HandStyle.Lamp && weapon.Style != HandStyle.Baton)
                        Begin(readyAt);
                }
                else if (!busy && callAt <= now + Same)
                {
                    // Not if the lamp has meanwhile come near or back.
                    if (Lamp == LampAt.Far)
                    {
                        use = 0;
                        Say(HandEventKind.Recall, callAt);
                        waits = true;
                    }
                    callAt = double.PositiveInfinity;
                }
                else if (glowAt <= now + Same)
                {
                    glowing = true;
                    Say(HandEventKind.Glow, glowAt);
                    glowAt = double.PositiveInfinity;
                }
                else
                    break;
        }

        // The wound weapon lets fly, as tight as it was heard to be.
        private void Shoot(double at)
        {
            winding = false;
            blowAt = at;
            overAt = blowAt + weapon.Hit;
            readyAt = overAt + weapon.Rest;
        }

        // The candle's second flame: a use of its own that flies at once.
        private void Throw()
        {
            strength = 2;
            use = nextUse();
            busy = true;
            struck = over = remembered = false;
            blowAt = now;
            overAt = blowAt + weapon.Hit;
            readyAt = overAt + weapon.Rest;
            Say(HandEventKind.Started, now);
        }

        private void PutOut()
        {
            sticky = glowing = false;
            glowAt = callAt = orderAt = double.PositiveInfinity;
        }

        private void Begin(double at)
        {
            big = remembered && rememberedBig;
            // A far lamp is called, not swung: that takes a finger that stays.
            if (!big && weapon.Style == HandStyle.Lamp && Lamp == LampAt.Far)
            {
                remembered = false;
                if (held)
                    callAt = at + StreetLamp.CallHold;
                return;
            }
            pulling = !big && weapon.Style == HandStyle.Lamp && Lamp == LampAt.Near;
            strength = pulling ? 2 : 1;
            if (!big && weapon.Style == HandStyle.Swing && weapon.Strengths > 1)
            {
                // A swing that only comes because the button is held is swing one: a press on the beat would have been
                // remembered, so there is none here.
                bool onBeat = judged >= beatEnd - BeatEarly - Same && judged <= beatEnd + BeatLate + Same;
                count = onBeat ? count + 1 : 1;
                strength = count;
                if (count == weapon.Strengths)
                    count = 0;
            }
            use = nextUse();
            busy = true;
            struck = over = remembered = false;
            judged = null;
            sticky = held && !big;
            if (weapon.Style == HandStyle.Baton && held && !big)
                orderAt = at + OrderHold;
            glowing = false;
            glowAt = double.PositiveInfinity;
            if (big)
            {
                blowAt = at + weapon.Big.Start;
                overAt = blowAt + weapon.Big.Hit;
                readyAt = overAt + weapon.Big.Rest;
            }
            else if (weapon.Style == HandStyle.Orbit)
            {
                blowAt = at + weapon.Start;
                overAt = readyAt = double.PositiveInfinity;
            }
            else if (weapon.Style == HandStyle.Wound)
            {
                // When it shoots is not known before the finger leaves, unless it has left already.
                winding = true;
                windFrom = at;
                clicks = 0;
                released = !held;
                blowAt = overAt = double.PositiveInfinity;
                readyAt = released ? at + ClickStep + weapon.Hit + weapon.Rest : double.PositiveInfinity;
            }
            else
            {
                blowAt = at + (pulling ? StreetLamp.PullStart : weapon.Start);
                overAt = blowAt + (pulling ? StreetLamp.PullSwing : weapon.Hit);
                readyAt = overAt + (pulling ? StreetLamp.PullRest : weapon.Rest);
            }
            beatEnd = readyAt;
            Say(HandEventKind.Started, at);
            if (weapon.Style == HandStyle.Orbit && !held)
                Cast(at);
        }

        private void Cast(double at)
        {
            struck = over = true;
            readyAt = at + Conker.Lock;
            Say(HandEventKind.Cast, at);
        }

        /// <summary>The Host confirmed the winding. A late answer cannot free another use.</summary>
        public IReadOnlyList<HandEvent> Wound(int which, double at)
        {
            if (weapon.Style == HandStyle.Orbit && busy && over && use == which)
                readyAt = Math.Min(readyAt, at);
            return Advance(at);
        }

        private void BreakOff()
        {
            if (!busy || struck)
                return;
            winding = false;
            struck = over = true;
            readyAt = now + BrokenRest;
            ForgetTheBeat();
            Say(HandEventKind.BrokenOff, now);
        }

        private void ForgetTheBeat()
        {
            remembered = false;
            judged = null;
            count = 0;
            beatEnd = double.NegativeInfinity;
        }

        private void Say(HandEventKind kind, double at) => Say(new HandEvent(kind, at, use, strength, big));

        private void Say(HandEvent one) => (said ?? (said = new List<HandEvent>())).Add(one);
    }
}
