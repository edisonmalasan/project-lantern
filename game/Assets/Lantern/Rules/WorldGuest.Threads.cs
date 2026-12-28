using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // What the player does with their thread, and what the Host says of everybody's.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, ThreadEnd> threads = new Dictionary<int, ThreadEnd>();
        // The number of the request by which Held was asked for.
        private int heldNumber;
        // Retain the number after an ending. An old announcement cannot bring back the thread.
        private readonly Dictionary<int, int> confirmedHolds = new Dictionary<int, int>();
        // Until refusal or the Host's ending, even after letting go. An accepted hold can still run out of Light.
        private readonly HashSet<int> wakeAnswers = new HashSet<int>();
        private bool isPulled;
        // An earlier thread was cut while Held was on its way to the Host, which refuses it for that.
        private bool wasCut;

        /// <summary>The number by which the Host and everybody else name this player.</summary>
        public int Player { get; private set; }

        /// <summary>Whose thread is tied to what, as the Host last said. Draw all but this player's own, which is Held.</summary>
        public IReadOnlyDictionary<int, ThreadEnd> Threads => threads;

        /// <summary>What this player's own thread is tied to. It is so at once, before the Host has said yes.</summary>
        public ThreadEnd Held { get; private set; }

        // What Held was before.
        private ThreadEnd heldBefore;

        internal const double KnotSeconds = 0.5;
        private (float X, float Y, double Until)? knot;
        private double? batOpenedAt;

        /// <summary>
        /// For the owner's movement step at Host time. Continue the swing with its existing length and speed
        /// about this point while it lasts. It is no hold, step or refill. Keep the release speed when it ends.
        /// </summary>
        public (float X, float Y)? KnotSwing(double now, Body player, in ThreadInput input)
        {
            if (knot is not { } point)
                return null;
            // Add the duration as the Host did. Subtracting it from 0.8 would discard a swing at 0.3.
            if (now + KnotSeconds >= point.Until && now < point.Until && input.Held && !input.Pressed
                && !input.Jump && !input.Dash && !input.Off && !input.Unable && !input.Controlled
                && character.Bag.IsWearing(ItemKind.SecondKnot)
                && CellCast.First(World, player.X, player.Y, point.X, point.Y, 0, false, Ground, Objects) == null)
                return (point.X, point.Y);
            knot = null;
            return null;
        }

        /// <summary>
        /// This blow with what the player's thread adds to it (ThreadMoves), as the Host will most likely have it. Show that
        /// one, and give it to Use. The speed is in Blocks a second; sinceLetGo: how long ago they let go, 0 while they hang.
        /// </summary>
        public Blow OnThread(Blow blow, float movesX, float movesY, double sinceLetGo = 0)
        {
            ThreadEnd end = Held.IsNothing ? heldBefore : Held;
            if (end.IsWake)
                return blow;
            bool isLive = !Held.IsNothing;
            // A late ending must not extend the Shot allowance. Blow.Time is on the Host's clock.
            bool recent = batOpenedAt is double opened
                ? blow.Time <= opened + ThreadMoves.Lately + 1e-6 : sinceLetGo <= ThreadMoves.Lately;
            return Weapon.Find(blow.Weapon) is Weapon weapon && weapon.Class != WeaponClass.Spark
                ? ThreadMoves.Allowed(blow.On(end, movesX, movesY), weapon.Class, isLive,
                    isLive || !end.IsNothing && recent)
                : blow;
        }

        /// <summary>
        /// The same for a Spark, whose light runs along the thread. The end: where this PC draws it. aim: where the mouse or the
        /// right stick points, 0 and 0 for neither. If ThreadSpark.Runs then says yes, let it run by ThreadSpark.Part.
        /// </summary>
        public Blow AlongThread(Blow blow, float endX, float endY, float aimX = 0, float aimY = 0) =>
            Held.IsNothing || Held.IsWake || !ThreadSpark.MayRun(blow) || !ThreadSpark.IsAlong(blow.X, blow.Y, endX, endY, aimX, aimY) ? blow
            : blow.Towards(endX - blow.X, endY - blow.Y).On(Held, 0, 0);

        /// <summary>Held is nothing now, though the player did not let go.</summary>
        public event Action<ThreadLoss> ThreadLost;

        /// <summary>
        /// This friend or Mob is pulled by that player. If the friend is this player, move them, and ShakeOff when it is
        /// over, however it ends. Everybody draws the thread meanwhile.
        /// </summary>
        public event Action<ThreadEnd, int> Pulled;

        /// <summary>This friend is no longer pulled.</summary>
        public event Action<int> PullOver;

        /// <summary>
        /// The thread took hold of this, after ThreadAim or a hook's rules chose it. An older one ends. A Helper is never held:
        /// wait for the end of the tap and say Pull.
        /// </summary>
        public Refusal Hold(ThreadEnd end, Body player)
        {
            if (!IsIn || end.IsNothing || end.To == ThreadTo.LooseEnd || end.To == ThreadTo.CamelHead)
                return Refusal.NothingThere;
            if (end.To == ThreadTo.Helper)
                return Refusal.HoldsNoThread;
            end = WakeEnd(end);
            if (end.IsWake && WakeThread.Aim(World, player, end.Spot, Ground == null ? null : Ground.Has) == null)
                return Refusal.HoldsNoThread;
            // First, for the Host's own player has the answer before Ask is over.
            knot = null;
            batOpenedAt = null;
            Held = end;
            heldNumber = NextNumber();
            if (end.IsWake)
                wakeAnswers.Add(heldNumber);
            Ask(MessageKind.Hold, heldNumber, player, writer => Messages.Write(writer, end), null);
            return Refusal.None;
        }

        /// <summary>Lets go, whatever the reason: the button, a jump, a knockback. Nothing is sent if nothing is held.</summary>
        public void LetGo(Body player)
        {
            knot = null;
            if (Held.IsNothing)
                return;
            HoldNothing();
            Ask(MessageKind.LetGo, player, writer => { });
        }

        /// <summary>
        /// In place of LetGo after a tap on a friend, a Mob or a lost thing: they are pulled, if the Host agrees. A tap on this player's own
        /// Helper calls it.
        /// </summary>
        public Refusal Pull(ThreadEnd end, Body player)
        {
            if (!IsIn || end.To != ThreadTo.Player && end.To != ThreadTo.Mob && end.To != ThreadTo.LooseEnd && end.To != ThreadTo.CamelHead && end.To != ThreadTo.Helper
                && end.To != ThreadTo.LostThing)
                return Refusal.NothingThere;
            if (end.To == ThreadTo.Helper && MayCall(end, player) is Refusal why && why != Refusal.None)
                return why;
            HoldNothing();
            Ask(MessageKind.Pull, player, writer => Messages.Write(writer, end));
            return Refusal.None;
        }

        // As this PC sees it. The Host does not ask again whether something is between: it has the Helper elsewhere by then.
        private Refusal MayCall(ThreadEnd end, Body player)
        {
            if (end.Id != Player || !helpersOut.Any(one => one.Owner == end.Id && one.Number == end.Part))
                return Refusal.NothingThere;
            HelperState helper = helpersOut.First(one => one.Owner == end.Id && one.Number == end.Part);
            return helper.Mood != HelperMood.Walks && helper.Mood != HelperMood.Butts && helper.Mood != HelperMood.Hides
                && helper.Mood != HelperMood.Hauls && helper.Mood != HelperMood.Holds && helper.Mood != HelperMood.Climbs ? Refusal.NotYet
                : !player.IsWithin(ThreadMoves.CallsFrom, helper.X, helper.Y) ? Refusal.TooFar
                : CellCast.First(World, player.X, player.Y, helper.X, helper.Y, 0, platformsStop: false) != null ? Refusal.HoldsNoThread
                : Refusal.None;
        }

        /// <summary>
        /// Whoever holds or pulls this player must stop. Call it at every jump, dash and instant move, and when a pull is
        /// over: it is sent only if somebody does.
        /// </summary>
        public void ShakeOff(Body player)
        {
            if (!IsIn || !isPulled && !threads.Values.Contains(ThreadEnd.OnPlayer(Player)))
                return;
            isPulled = false;
            Ask(MessageKind.ShakeOff, player, writer => { });
        }

        // What the Host says may be about one they let go of long ago.
        private bool IsHeld(int number) => !Held.IsNothing && number == heldNumber;

        private void HoldNothing()
        {
            knot = null;
            if (!Held.IsNothing)
                heldBefore = Held;
            Held = default;
            heldNumber = 0;
            wasCut = false;
        }

        private void Lose(ThreadLoss why)
        {
            HoldNothing();
            ThreadLost?.Invoke(why);
        }

        private void HearAnswer(int number, Refusal refusal)
        {
            moving.Remove(number);
            bool wakeRefused = refusal != Refusal.None && wakeAnswers.Remove(number);
            if (IsHeld(number))
            {
                if (refusal != Refusal.None)
                    Lose(wasCut ? ThreadLoss.Cut : ThreadLoss.Refused);
                else
                    wasCut = false;
            }
            if (wakeRefused && refusal == Refusal.NoLight)
                WakeNeedsLight?.Invoke();
        }

        // The Host ends the thread before telling us the bat has opened. Its old pose is still here.
        private bool IsStuckBatTop(float x, float y) =>
            Held.To == ThreadTo.Mob && mobs.TryGetValue(Held.Id, out MobState bat)
            && bat.Kind == MobKind.UmbrellaBat && bat.Act == MobAct.Rests
            && UmbrellaBat.HookOf(bat) == (x, y);

        // Whether it was about threads.
        private bool HearOfThreads(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Thread:
                {
                    (float X, float Y, double Until)? grant = null;
                    (int player, int number, ThreadEnd end, bool isCut) = Messages.ReadAll(reader, r =>
                    {
                        int who = r.ReadInt32(), hold = r.ReadInt32();
                        ThreadEnd tied = Messages.ReadThreadEnd(r);
                        bool cut = PackedRecord.ReadYesOrNo(r);
                        if (tied.IsNothing && PackedRecord.ReadYesOrNo(r))
                        {
                            float x = Messages.ReadNumber(r), y = Messages.ReadNumber(r);
                            double until = Messages.ReadTime(r);
                            if (cut || who != Player || x < 0 || x >= World.Width || y < 0 || y > World.Height || until < KnotSeconds)
                                throw new InvalidDataException("Bad Second Knot.");
                            grant = (x, y, until);
                        }
                        return (who, hold, tied, cut);
                    });
                    if (confirmedHolds.TryGetValue(player, out int last)
                        && (number < last || number == last && !threads.ContainsKey(player)))
                        return true;
                    bool isHeld = player == Player && IsHeld(number);
                    if (isHeld && grant is { } offered && !IsStuckBatTop(offered.X, offered.Y))
                        return true;
                    if (!end.IsNothing)
                    {
                        confirmedHolds[player] = number;
                        end = WakeEnd(end);
                        threads[player] = end;
                        // The Host names an object by its lowest Spot, whichever they named.
                        if (isHeld)
                            Held = end;
                    }
                    else
                    {
                        threads.Remove(player);
                        if (player == Player)
                            wakeAnswers.Remove(number);
                        if (isHeld)
                        {
                            HoldNothing();
                            if (grant is { } point && lives.TryGetValue(Player, out LifeNow life)
                                && life.State == LifeState.Stands && character.Bag.IsWearing(ItemKind.SecondKnot))
                            {
                                batOpenedAt = point.Until - KnotSeconds;
                                knot = point;
                            }
                            ThreadLost?.Invoke(isCut ? ThreadLoss.Cut : ThreadLoss.Ended);
                        }
                        else if (player == Player && isCut)
                            wasCut = !Held.IsNothing;
                    }
                    return true;
                }
                case MessageKind.Pulled:
                {
                    (ThreadEnd end, int by) = Messages.ReadAll(reader, r => (Messages.ReadPulled(r), r.ReadInt32()));
                    if (end.Equals(ThreadEnd.OnPlayer(Player)))
                        isPulled = true;
                    Pulled?.Invoke(end, by);
                    return true;
                }
                case MessageKind.PullOver:
                    PullOver?.Invoke(Messages.ReadAll(reader, r => r.ReadInt32()));
                    return true;
                default:
                    return false;
            }
        }
    }
}
