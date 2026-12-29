using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Whose thread is tied to what: docs/tether-between-players.md, and "The thread on a Mob" in mob-numbers.md. Each PC
    // moves only its own player. The Host says which threads there are, and everybody hears of all of them.
    public sealed partial class WorldHost
    {
        // Both PCs see the other player late, so this only keeps out what no honest Guest could ask.
        private const float FriendFar = 20;

        // A Mob or a boss is seen a little late too. It runs 12 Blocks a second at most.
        private const float MobBehind = 4;

        // Room for the rounding of the two PCs' numbers.
        private const float Hair = 0.01f;

        /// <summary>So long is a friend pulled at most, and so long is nobody tied to them after any ending.</summary>
        private const double PullSeconds = 0.5, FreeSeconds = 0.5;

        // Whoever pulls, so that nobody keeps a Mob helpless.
        private const double MobPullEvery = 2;

        private const double CutSeconds = 1;

        private readonly ThreadHost threadsOnBlocks;
        private readonly ThreadTuning threadTuning;
        private readonly Dictionary<int, double> mobPulledAt = new Dictionary<int, double>();

        /// <summary>What this player's thread is tied to now, if anything.</summary>
        public ThreadEnd ThreadOf(int player) => guests.TryGetValue(player, out Guest guest) ? guest.Thread : default;

        /// <summary>All players whose thread is tied to this.</summary>
        public IReadOnlyList<int> HoldersOf(ThreadEnd end) =>
            guests.Where(pair => !end.IsNothing && pair.Value.Thread.Equals(end)).Select(pair => pair.Key).ToList();

        /// <summary>
        /// This friend or Mob is pulled by that player, from now on. A friend's own PC moves them; the Host moves a Mob.
        /// </summary>
        public event Action<ThreadEnd, int> Pulled;

        /// <summary>
        /// This player fell, was sent somewhere, or everything starts again: their thread ends, and every one tied to them.
        /// </summary>
        public void EndThreads(int player)
        {
            if (!guests.TryGetValue(player, out Guest guest))
                return;
            EndThread(player, guest);
            EndThreadsOn(ThreadEnd.OnPlayer(player));
        }

        /// <summary>
        /// A Wick Snipper cut this player's thread. Nothing if they hold none; else it also takes hold of nothing for a
        /// second.
        /// </summary>
        public void CutThread(int player)
        {
            if (!guests.TryGetValue(player, out Guest guest) || guest.Thread.IsNothing)
                return;
            guest.HoldsAgainFrom = clock + CutSeconds;
            EndThread(player, guest, isCut: true);
        }

        private void Hold(Asked asked, ThreadEnd end)
        {
            // One thread each. On their PC the old one has ended already, whatever is said to the new one.
            EndThread(asked.Player, asked.Guest);
            StopHome(asked.Guest, HomeResult.Thread);
            Refusal refusal = asked.IsTooFast ? Refusal.TooFast : MayHold(asked, end);
            if (refusal == Refusal.None)
            {
                asked.Guest.Thread = AsItIsNamed(end);
                asked.Guest.ThreadNumber = asked.Number;
                if (end.To == ThreadTo.Player)
                    StopHome(guests[end.Id], HomeResult.Thread);
                if (end.To == ThreadTo.LostThing)
                {
                    night.Hold(end.Id, asked.Player);
                    isNightTouched = true;
                }
                if (end.To == ThreadTo.Object && objects[end.Spot].Kind is ObjectKind.Crumb or ObjectKind.Peg)
                {
                    asked.Guest.Thread = ThreadEnd.Waking(objects[end.Spot].Spot);
                    waking.Add((asked.Player, asked.Number, clock + 0.5));
                }
                TendDrops(asked.Guest);
                TellThread(asked.Player, asked.Guest);
            }
            Finish(asked, refusal);
        }

        // Of a wide or high object they may have named any Spot.
        private ThreadEnd AsItIsNamed(ThreadEnd end) =>
            end.To == ThreadTo.Object && objects[end.Spot] is WorldObject it ? ThreadEnd.OnObject(it.Spot) : end;

        private Refusal MayHold(Asked asked, ThreadEnd end)
        {
            if (clock < asked.Guest.HoldsAgainFrom)
                return Refusal.NotYet;
            if (asked.IsFarFromThere)
                return Refusal.TooFar;
            switch (end.To)
            {
                case ThreadTo.Block:
                    var request = new ThreadRequest(asked.Number, end.Spot, end.Side, asked.There.X, asked.There.Y);
                    ThreadRefusal refusal = threadsOnBlocks.Decide(asked.Player, request, asked.Seen).Refusal;
                    return refusal switch
                    {
                        ThreadRefusal.None => Refusal.None,
                        ThreadRefusal.TooFar => Refusal.TooFar,
                        ThreadRefusal.NothingThere => Refusal.NothingThere,
                        _ => Refusal.HoldsNoThread
                    };
                case ThreadTo.Object:
                    WorldObject it = objects[end.Spot];
                    return it == null ? Refusal.NothingThere
                        : it.Kind is ObjectKind.Crumb or ObjectKind.Peg ? MayWake(asked.Guest, asked.There, it.Spot)
                        : !it.Type.HoldsThread ? Refusal.HoldsNoThread
                        : MayReachHook(asked, it.ThreadX, it.ThreadY);
                case ThreadTo.Lamp:
                    return objects.Lamps.Of(end.Id) is PlantedLamp lamp ? MayReachHook(asked, lamp.Hook.X, lamp.Hook.Y) : Refusal.NothingThere;
                case ThreadTo.CamelHead:
                case ThreadTo.LooseEnd:
                    return Refusal.HoldsNoThread;
                case ThreadTo.Mob:
                    return MayReachMob(asked, end.Id);
                case ThreadTo.BossPart:
                    return MayReachPart(asked, end);
                case ThreadTo.Helper:
                    return Refusal.HoldsNoThread;
                case ThreadTo.LostThing:
                    return MayReachLost(asked, end.Id);
                default:
                    Refusal friend = MayReachFriend(asked, end.Id);
                    return friend == Refusal.None && WouldCloseARing(asked.Player, end.Id) ? Refusal.HoldsNoThread : friend;
            }
        }

        private Refusal MayReachHook(Asked asked, float x, float y) =>
            !asked.There.IsWithin(threadTuning.Reach + Hair, x, y) ? Refusal.TooFar
            : CellCast.First(world, asked.There.X, asked.There.Y, x, y, 0, platformsStop: false) == null ? Refusal.None
            : Refusal.HoldsNoThread;

        private Refusal MayReachFriend(Asked asked, int player)
        {
            if (player == asked.Player || !guests.TryGetValue(player, out Guest friend) || !(friend.Seen is Body seen) || friend.Who == null
                // Whoever waits for their lamp is as good as gone.
                || friend.Life?.State == LifeState.Waits)
                return Refusal.NothingThere;
            // Nothing keeps a friend from the rescue: a tap on a snared one begins with a hold.
            if (clock < friend.HeldAgainFrom && !IsSnared(player))
                return Refusal.NotYet;
            return asked.There.IsWithin(FriendFar, seen.X, seen.Y) ? Refusal.None : Refusal.TooFar;
        }

        private Refusal MayReachMob(Asked asked, int mob)
        {
            if (!CanBeHeld(mob))
                return Refusal.NothingThere;
            MobState it = MobsThere[mob];
            if (!it.HoldsThread)
                return Refusal.HoldsNoThread;
            return asked.There.IsWithin(threadTuning.Reach + MobBehind, it.X, it.Y) ? Refusal.None : Refusal.TooFar;
        }

        private Refusal MayReachPart(Asked asked, ThreadEnd end) =>
            !(PartAt(end.Id, end.Part) is PartThere part) ? Refusal.NothingThere
            : !part.HoldsThread ? Refusal.HoldsNoThread
            : asked.There.IsWithin(threadTuning.Reach + MobBehind, part.Body.X, part.Body.Y) ? Refusal.None
            : Refusal.TooFar;

        // In the ground or in a pipe nothing holds it, and a thing of the landscape is no Mob. A chimney sinks away as
        // its digger warns.
        private bool CanBeHeld(int mob)
        {
            if (!MobsThere.Has(mob))
                return false;
            MobState it = MobsThere[mob];
            return it.Act != MobAct.Hidden && it.Act != MobAct.Thing && it.Act != MobAct.Flag && it.Act != MobAct.Bows
                && (it.Act != MobAct.Warns || Mob.Of(it.Kind).ChimneyUnder == 0);
        }

        // Two who hang from each other could neither of them move away.
        private bool WouldCloseARing(int player, int friend)
        {
            // There is no ring yet, so this comes to an end.
            for (ThreadEnd next = ThreadOf(friend); next.To == ThreadTo.Player; next = ThreadOf(next.Id))
                if (next.Id == player)
                    return true;
            return false;
        }

        // A tap: the thread flies out, ends, and what it touched comes to them.
        private void Pull(Asked asked, ThreadEnd end)
        {
            if (end.Equals(ThreadEnd.OnPlayer(asked.Player)))
            {
                // On their PC it is over already, so nothing is asked but whether they were held.
                EndThread(asked.Player, asked.Guest);
                Finish(asked, JumpsOut(asked.Player) ? Refusal.None : Refusal.NothingThere);
                return;
            }
            StopHome(asked.Guest, HomeResult.Thread);
            Refusal refusal = asked.IsTooFast ? Refusal.TooFast : MayPull(asked, end);
            if (refusal == Refusal.None && end.To == ThreadTo.Helper)
            {
                Helper helper = HelperAt(end);
                if (!helper.Call(clock))
                    refusal = Refusal.NotYet;
                else if (helper.Nose != null)
                    DropNose(helper);
            }
            Guest friend = end.To == ThreadTo.Player && refusal == Refusal.None ? guests[end.Id] : null;
            // It also is their letting go, whatever is said to the pull.
            EndThread(asked.Player, asked.Guest);
            if (refusal == Refusal.None && end.To == ThreadTo.LooseEnd)
                Spin(end.Id, asked.Player);
            else if (refusal == Refusal.None && end.To == ThreadTo.CamelHead)
                StopCamel(end.Id, MobAct.Blind);
            else if (refusal == Refusal.None)
            {
                if (friend != null)
                {
                    if (friend.Thread.Equals(ThreadEnd.OnPlayer(asked.Player)))
                        EndThread(end.Id, friend);
                    StopHome(friend, HomeResult.Thread);
                    friend.PulledUntil = friend.HeldAgainFrom = clock + PullSeconds + FreeSeconds;
                }
                else if (end.To == ThreadTo.Mob)
                {
                    mobPulledAt[end.Id] = clock;
                    LetGoOfSpring(end.Id);
                    LetGoOfWall(end.Id);
                    LetGoOfTaken(end.Id);
                    ComeLoose(end.Id);
                    Trips(end.Id);
                }
                else if (end.To == ThreadTo.LostThing)
                {
                    night.Pull(end.Id, asked.Player, clock);
                    isNightTouched = true;
                }
                // First, so that nothing holds them fast any longer when the pull begins.
                if (friend != null)
                    EndSnaresOn(end.Id, SnareEnd.Freed, asked.Player);
                byte[] message = Messages.Write(MessageKind.Pulled, writer =>
                {
                    Messages.Write(writer, end);
                    writer.Write(asked.Player);
                });
                foreach (Guest guest in Everybody())
                    guest.Send(message);
                Pulled?.Invoke(end, asked.Player);
            }
            Finish(asked, refusal);
        }

        // Where a thread that is tied to this ends now, a hook as a body without a size. Null if it is gone.
        private Body? WhereIs(ThreadEnd end)
        {
            Body Hook(float x, float y) => new Body(x, y, 0, 0);
            switch (end.To)
            {
                case ThreadTo.Block:
                    return ThreadAim.Holds(world, end.Spot, end.Side) is ThreadHold hold ? Hook(hold.X, hold.Y) : (Body?)null;
                case ThreadTo.Object:
                    return objects[end.Spot] is WorldObject it && it.Type.HoldsThread ? Hook(it.ThreadX, it.ThreadY) : (Body?)null;
                case ThreadTo.Lamp:
                    return objects.Lamps.Of(end.Id) is PlantedLamp lamp ? Hook(lamp.Hook.X, lamp.Hook.Y) : (Body?)null;
                case ThreadTo.Mob:
                    return MobsThere.Has(end.Id) ? BodyOf(MobsThere[end.Id]) : null;
                case ThreadTo.BossPart:
                    return PartAt(end.Id, end.Part)?.Body;
                case ThreadTo.LostThing:
                    return night.BodyOf(end.Id);
                case ThreadTo.Player:
                    return guests.TryGetValue(end.Id, out Guest friend) && friend.Who != null ? friend.Seen : null;
                default:
                    return null;
            }
        }

        private Helper HelperAt(ThreadEnd end) => Weapons.Helpers.AllOf(end.Id).FirstOrDefault(one => one.Number == end.Part);

        private Refusal MayPull(Asked asked, ThreadEnd end)
        {
            // Of two who pull each other at once only the first does.
            if (clock < asked.Guest.HoldsAgainFrom || clock < asked.Guest.PulledUntil)
                return Refusal.NotYet;
            if (asked.IsFarFromThere)
                return Refusal.TooFar;
            if (end.To == ThreadTo.Player)
                return MayReachFriend(asked, end.Id);
            if (end.To == ThreadTo.CamelHead)
            {
                if (!camels.TryGetValue(end.Id, out CamelTurn turn) || turn.Caught == null)
                    return Refusal.NothingThere;
                Body head = Camel.Head(MobsThere[end.Id]);
                return MayReachHook(asked, head.X, head.Y);
            }
            if (end.To == ThreadTo.LooseEnd)
                return MaySpin(asked, end.Id);
            if (end.To == ThreadTo.LostThing)
                return MayReachLost(asked, end.Id);
            if (end.To == ThreadTo.Helper)
                return end.Id != asked.Player || HelperAt(end)?.IsOut != true ? Refusal.NothingThere
                    : asked.There.IsWithin(ThreadMoves.CallsFrom + MobBehind + Hair, HelperAt(end).X, HelperAt(end).Y) ? Refusal.None
                    : Refusal.TooFar;
            Refusal refusal = MayReachMob(asked, end.Id);
            // It is a hook, and stays where it is.
            if (refusal == Refusal.None && Mob.Of(MobsThere[end.Id].Kind).IsHook)
                return Refusal.HoldsNoThread;
            // In its attack a pull does nothing to it, and does not count.
            return refusal == Refusal.None && (MobsThere[end.Id].Act == MobAct.Strikes || MobsThere[end.Id].Act == MobAct.Slides
                || MobsThere[end.Id].Act == MobAct.Spins || IsCaught(end.Id)
                || MobsThere[end.Id].Act == MobAct.Noose || MobsThere[end.Id].Act == MobAct.Tight
                || mobPulledAt.TryGetValue(end.Id, out double last) && clock < last + MobPullEvery) ? Refusal.NotYet : refusal;
        }

        // They jumped, dashed or were moved at once, or a pull of theirs is over. Their own PC has the last word on it.
        private void ShakeOff(Asked asked)
        {
            bool isHeld = EndThreadsOn(ThreadEnd.OnPlayer(asked.Player)), isPulled = clock < asked.Guest.PulledUntil;
            if (isPulled)
            {
                asked.Guest.PulledUntil = 0;
                byte[] message = Messages.Write(MessageKind.PullOver, writer => writer.Write(asked.Player));
                foreach (Guest guest in Everybody())
                    guest.Send(message);
            }
            if (isHeld || isPulled)
                asked.Guest.HeldAgainFrom = clock + FreeSeconds;
            Finish(asked, Refusal.None);
        }

        private void LetGo(Asked asked)
        {
            EndThread(asked.Player, asked.Guest);
            Finish(asked, Refusal.None);
        }

        // Whether there was one.
        private bool EndThreadsOn(ThreadEnd end, (float X, float Y)? oldTop = null)
        {
            IReadOnlyList<int> holders = HoldersOf(end);
            foreach (int holder in holders)
                // Somebody may be lost while the others hear of it.
                if (guests.TryGetValue(holder, out Guest guest))
                    EndThread(holder, guest, oldTop: oldTop.HasValue && guest.Stands
                        && guest.Who.Bag.IsWearing(ItemKind.SecondKnot) ? oldTop : null);
            return holders.Count > 0;
        }

        // Nothing if they hold none.
        private void EndThread(int player, Guest guest, bool isCut = false, (float X, float Y)? oldTop = null)
        {
            ThreadEnd was = guest.Thread;
            if (was.IsNothing)
                return;
            guest.Thread = default;
            TendDrops(guest);
            StepSpits();
            if (was.IsWake)
                waking.RemoveAll(hold => hold.Player == player);
            if (was.To == ThreadTo.LostThing && night.LetGo(was.Id, player, clock))
                isNightTouched = true;
            guest.ThreadBefore = was;
            guest.ThreadEnded = clock;
            Weapons.ThreadEnded(player, was, WhereIs(was));
            guest.PassesAt = null;
            if (was.To == ThreadTo.Player && guests.TryGetValue(was.Id, out Guest friend))
                friend.HeldAgainFrom = Math.Max(friend.HeldAgainFrom, clock + FreeSeconds);
            TellThread(player, guest, isCut, oldTop);
        }

        // A thread is only as good as what it is tied to. Those on players, Mobs, lamps and bosses end at once:
        // see Disconnect, Remove, MobActs, TellWhatStands and SeeBossPart.
        private void EndThreadsOnWhatIsGone()
        {
            foreach (KeyValuePair<int, Guest> one in guests.ToList())
            {
                ThreadEnd end = one.Value.Thread;
                bool holds = end.To switch
                {
                    ThreadTo.Block => ThreadAim.Holds(world, end.Spot, end.Side) != null,
                    ThreadTo.Object => end.IsWake || objects[end.Spot] is WorldObject it && it.Type.HoldsThread,
                    _ => true
                };
                if (!holds)
                    EndThread(one.Key, one.Value);
            }
        }

        private void TellThread(int player, Guest whose, bool isCut = false, (float X, float Y)? oldTop = null)
        {
            byte[] message = AboutThread(player, whose, isCut);
            byte[] owner = oldTop.HasValue ? AboutThread(player, whose, isCut, oldTop) : message;
            foreach (Guest guest in Everybody())
                guest.Send(guest == whose ? owner : message);
        }

        // For whoever comes in while others swing.
        private void TellAllThreads(Guest guest)
        {
            // Identify wake threads before their object Chunks arrive.
            TellResidents(guest);
            foreach (KeyValuePair<int, Guest> one in guests.ToList())
                if (!one.Value.Thread.IsNothing)
                    guest.Send(AboutThread(one.Key, one.Value, false));
        }

        // The number tells its owner which of their threads this is about.
        private static byte[] AboutThread(int player, Guest whose, bool isCut, (float X, float Y)? oldTop = null) => Messages.Write(MessageKind.Thread, writer =>
        {
            writer.Write(player);
            writer.Write(whose.ThreadNumber);
            Messages.Write(writer, whose.Thread);
            writer.Write(isCut);
            if (whose.Thread.IsNothing)
            {
                writer.Write(oldTop.HasValue);
                if (oldTop is { } point)
                {
                    writer.Write(point.X);
                    writer.Write(point.Y);
                    writer.Write(whose.ThreadEnded + WorldGuest.KnotSeconds);
                }
            }
        });
    }
}
