using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private readonly WorldResidents residents;
        private bool checkPocket;
        private bool checkWay = true;
        // Acceptance order decides ties, even when two holds begin on the same tick.
        private readonly List<(int Player, int Number, double Due)> waking = new List<(int, int, double)>();

        public ResidentState? Crumb => residents.Crumb;

        /// <summary>Ask the World's Saver for a save. Never save a thread or a half-finished step.</summary>
        public event System.Action ResidentChanged;

        // Only the change itself names a rescuer or marks a trip home. A join carries the state alone.
        private static byte[] AboutResident(ResidentState it, int? rescuer = null, bool sentHome = false, bool unseen = false) =>
            Messages.Write(MessageKind.Resident, writer =>
            {
                it.Write(writer, step: true);
                if (rescuer.HasValue)
                    writer.Write(rescuer.Value);
                if (sentHome)
                    writer.Write((byte)1);
                if (unseen)
                    writer.Write((byte)2);
            });

        private void TellResidents(Guest guest)
        {
            foreach (ResidentState it in residents.All.Values)
                guest.Send(AboutResident(it));
        }

        private void RetryPocket()
        {
            if (!checkPocket)
                return;
            checkPocket = false;
            if (!residents.Restore(world, objects))
                return;
            TellObjects(Chunk.Of(Crumb.Value.Feet));
            TellEverybody(AboutResident(Crumb.Value));
            SaveResidents();
        }

        private void SaveResidents()
        {
            saveOwed = false;
            ResidentChanged?.Invoke();
        }

        // What one of them is about. None of it is saved or sent.
        private sealed class Walk
        {
            public Stack<Spot> Way;
            public bool Check = true;
            public int? HeldBy;
            public bool ToStop;
            public Spot? Arrival;
            public double? AloneSince;
            // This choice is visible on the door card. The Resident is still Waiting until the first step.
            public (Spot Door, bool Right)? Promised;
            public double? ReadingSince;

            public void StopWaiting()
            {
                ToStop = false;
                Arrival = null;
                AloneSince = null;
            }
        }

        private readonly Dictionary<ResidentKind, Walk> walks = new Dictionary<ResidentKind, Walk>();

        // Somebody has arrived at the lamp and set out again in the same step, and the file does not know yet.
        private bool saveOwed;

        /// <summary>How often the ground was searched for the ways of a Resident.</summary>
        public int Searches { get; private set; }

        private static Spot JustInside(Spot door, bool right) => new Spot(door.X + (right ? 1 : -1), door.Y);

        // Where a player would stand to mean this side: half a Block inside it.
        private static float Toward(Spot door, bool right) => door.X + (right ? 1.5f : -0.5f);

        // Nothing is promised in what is no room, or by a door that is gone, also while they are still in the air.
        private bool IsComing(ResidentState it, FoundRoom found)
        {
            if (it.Act == ResidentAct.Waiting && walks.TryGetValue(it.Kind, out Walk walk)
                && walk.Promised is (Spot door, bool right))
                it = new ResidentState(it.Kind, ResidentAct.ToRoom, it.Feet, door, right);
            return it.Act == ResidentAct.ToRoom && found.Report.IsRoom && objects[it.Door.Value]?.Kind == ObjectKind.Door
                && found.Has(JustInside(it.Door.Value, it.Right));
        }

        private ResidentKind WhoIsComing(FoundRoom found) =>
            residents.All.Values.FirstOrDefault(it => IsComing(it, found)).Kind;

        // The room behind this side of the door, if it is one, nobody lives there and there is a place to stand inside.
        private FoundRoom FreeRoom(Spot door, bool right)
        {
            Spot inside = JustInside(door, right);
            // Both are needed for any room, and cost next to nothing.
            return ResidentWays.Stands(world, inside) && WallType.Of(world[inside].Wall).IsBuilt ? rooms.Fit(door, right) : null;
        }

        // The fewest steps, then the lower column, then row, then the left side. A room is promised to one, by every door.
        private (Spot Door, bool Right)? ChooseRoom(ResidentKind who, ResidentWays ways)
        {
            (Spot Door, bool Right)? best = null;
            int fewest = int.MaxValue;
            foreach (WorldObject door in objects.All.Where(it => it.Kind == ObjectKind.Door)
                .OrderBy(it => it.Spot.X).ThenBy(it => it.Spot.Y))
                foreach (bool right in new[] { false, true })
                {
                    if (ways.Distance(JustInside(door.Spot, right)) is not int steps || steps >= fewest)
                        continue;
                    FoundRoom found = FreeRoom(door.Spot, right);
                    if (found == null || residents.All.Values.Any(other => other.Kind != who && IsComing(other, found)))
                        continue;
                    fewest = steps;
                    best = (door.Spot, right);
                }
            return best;
        }

        private bool LampFree(ResidentKind who, Spot at)
        {
            // If two were set down together, the lower number keeps the place. A new arrival
            // always yields to whoever is already waiting, regardless of their number.
            ResidentState it = residents.All[who];
            bool alreadyHere = it.Act == ResidentAct.Waiting && it.Feet == at;
            return !residents.All.Values.Any(other => other.Kind != who && other.Act == ResidentAct.Waiting
                && other.Feet == at && (!alreadyHere || other.Kind < who));
        }

        private Stack<Spot> WayToLamp(ResidentKind who, ResidentWays ways)
        {
            Spot? goal = ResidentWays.ByLamp(plan, objects,
                spot => ResidentWays.Stands(world, spot) && ways.Distance(spot).HasValue && LampFree(who, spot));
            return goal is Spot to ? ways.To(to) : null;
        }

        private void WalkHome()
        {
            // Nothing is looked at again until something has changed.
            bool changed = checkWay;
            checkWay = false;
            foreach (ResidentState it in residents.All.Values.ToArray())
            {
                Walk walk = WalkOf(it.Kind);
                walk.Check |= changed;
                // In the order of their numbers: whoever comes first has chosen when the next one looks.
                if (it.Act == ResidentAct.Fallen && rooms.Day > it.FellOn
                    || it.Act == ResidentAct.ReturnPending && walk.Check)
                    BringBack(it, walk);
                else if (IsAwake(it) && !walk.HeldBy.HasValue)
                {
                    Go(it, walk);
                    if (walk.ToStop)
                        WaitForPeg(residents.All[it.Kind], walk);
                }
                if (saveOwed)
                    SaveResidents();
            }
        }

        // No search here. The route and the two lamp places are reconsidered when the ground
        // or another Resident's choice changes. Ghosts see Peg as well as standing players do.
        private void WaitForPeg(ResidentState it, Walk walk)
        {
            if (it.Act != ResidentAct.ToLamp || it.Next.HasValue || walk.Way?.Count != 0
                || ResidentBusy?.Invoke(it.Kind) == true)
            {
                walk.AloneSince = null;
                return;
            }
            bool anybody = false;
            foreach (Guest guest in guests.Values)
            {
                if (guest.Who == null)
                    continue;
                if (guest.Seen is not Body here || here.IsWithin(ResidentListener.Range, it.Feet.X + 0.5f, it.Feet.Y + 1))
                {
                    walk.AloneSince = null;
                    return;
                }
                anybody = true;
            }
            if (!anybody)
            {
                walk.AloneSince = null;
                return;
            }
            walk.AloneSince ??= clock;
            if (clock < walk.AloneSince.Value + 10 || walk.Arrival is not Spot at || !LampFree(it.Kind, at))
                return;
            walk.StopWaiting();
            walk.Check = true;
            TellBaker(new ResidentState(it.Kind, ResidentAct.Waiting, at), unseen: true);
        }

        private bool HasReader(Spot at) => guests.Values.Any(guest => guest.Stands && guest.Seen is Body body
            && body.IsWithin(CounterReach, at.X + 0.5f, at.Y + 1));

        private void ForgetPromise(Walk walk)
        {
            if (walk.Promised == null)
                return;
            walk.Promised = null;
            walk.ReadingSince = null;
            rooms.OutdateWatches();
            checkWay = true;
        }

        private void Go(ResidentState it, Walk walk)
        {
            // Waiting never needs a search per tick. A departure, even without a reported
            // ground change, gets one fresh look at the promised side and the way to it.
            if (walk.Promised is (Spot promised, bool side))
            {
                if (!walk.Check && clock < walk.ReadingSince + 10 && HasReader(it.Feet))
                    return;
                rooms.LookAgain(promised, side);
                walk.Check = true;
            }
            if (!walk.Check && !it.Next.HasValue)
                return;

            Spot at = it.Feet;
            if (ResidentWays.Stands(world, at))
            {
                // A lamp fallback keeps its old room. Never bid for a second one.
                if (it.Act == ResidentAct.Housed || it.Act == ResidentAct.Waiting && rooms.HomeOf(it.Kind).HasValue)
                {
                    ForgetPromise(walk);
                    walk.Check = false;
                    return;
                }
                if (IsBusy(it.Kind) || ResidentBusy?.Invoke(it.Kind) == true)
                {
                    walk.ReadingSince = null;
                    walk.Check = true;
                    if (it.Next.HasValue)
                        TellBaker(new ResidentState(it.Kind, it.Act, at, it.Door, it.Right));
                    return;
                }
            }
            var previous = walk.Promised;
            walk.Promised = null;
            FollowWay(it, walk, previous);
            if (previous != walk.Promised)
            {
                rooms.OutdateWatches();
                if (previous.HasValue && residents.All[it.Kind].Act != ResidentAct.ToRoom)
                    checkWay = true;
            }
        }

        private void FollowWay(ResidentState it, Walk walk, (Spot Door, bool Right)? previous)
        {
            Spot at = it.Feet;
            bool dropping = it.Dropping;
            ResidentAct act = it.Act;
            Spot? door = it.Door;
            bool right = it.Right;
            double since = clock;
            bool first = true;
            bool refused = false;

            void GiveUpTheRoom()
            {
                act = ResidentAct.ToLamp;
                door = null;
                right = false;
            }

            // Kept while they stand on one Spot: nothing changes the ground during a step.
            ResidentWays searched = null;
            Spot searchedFrom = default;

            ResidentWays Ways()
            {
                if (searched == null || searchedFrom != at)
                {
                    searched = new ResidentWays(world, at);
                    searchedFrom = at;
                    Searches++;
                }
                return searched;
            }

            bool SetsOut(ResidentWays ways)
            {
                if (ChooseRoom(it.Kind, ways) is not (Spot chosen, bool side))
                    return false;
                act = ResidentAct.ToRoom;
                door = chosen;
                right = side;
                walk.Way = ways.To(JustInside(chosen, side));
                return true;
            }

            void Decide()
            {
                walk.ToStop = false;
                if (act == ResidentAct.Waiting || act == ResidentAct.Housed)
                    act = ResidentAct.ToLamp;
                dropping = ResidentWays.Drops(world, at, dropping);
                walk.Way = null;
                if (dropping || !ResidentWays.Clear(world, at))
                    return;
                if (rooms.HomeOf(it.Kind).HasValue)
                {
                    // Forced out by the ground. Stop as soon as they have footing.
                    if (ResidentWays.Stands(world, at))
                        act = ResidentAct.Housed;
                    return;
                }
                // In mid-air they keep where they were going, so that the file has it, and choose again where they land.
                if (door is Spot to)
                {
                    // Where two rooms have become one, whoever has the lower number keeps it.
                    if (FreeRoom(to, right) is FoundRoom kept
                        && !residents.All.Values.Any(other => other.Kind < it.Kind && IsComing(other, kept))
                        && Ways().Distance(JustInside(to, right)).HasValue)
                    {
                        walk.Way = Ways().To(JustInside(to, right));
                        return;
                    }
                    GiveUpTheRoom();
                    if (SetsOut(Ways()))
                        return;
                }
                if (it.Kind == ResidentKind.Peg && it.Act == ResidentAct.ToLamp && !it.Returning)
                {
                    var route = Ways().PegRoute(world, plan, objects, spot => LampFree(it.Kind, spot));
                    walk.ToStop = route.Wait;
                    walk.Arrival = route.Arrival;
                    walk.Way = route.Walk is Spot goal ? Ways().To(goal) : null;
                }
                else
                    walk.Way = WayToLamp(it.Kind, Ways());
            }

            while (true)
            {
                if (IsThankingPeg(it.Kind) && (!it.Next.HasValue || !first) && ResidentWays.Stands(world, at))
                {
                    walk.ReadingSince = null;
                    walk.Check = true;
                    if (at != it.Feet || it.Next.HasValue || dropping != it.Dropping
                        || act != it.Act || door != it.Door || right != it.Right)
                        TellBaker(new ResidentState(it.Kind, act, at, door, right, dropping: dropping));
                    return;
                }
                if (walk.Check || walk.Way != null && walk.Way.Count > 0 && !ResidentWays.CanStep(world, at, walk.Way.Peek()))
                {
                    walk.Check = false;
                    Decide();
                    if (!walk.ToStop)
                        walk.AloneSince = null;
                    if (act == ResidentAct.Housed)
                    {
                        TellBaker(new ResidentState(it.Kind, act, at));
                        return;
                    }
                }
                if (walk.Way != null && walk.Way.Count == 0)
                {
                    if (walk.ToStop)
                    {
                        if (at != it.Feet || it.Next.HasValue)
                            TellBaker(new ResidentState(it.Kind, ResidentAct.ToLamp, at));
                        return;
                    }
                    if (act == ResidentAct.ToRoom)
                    {
                        // Only success moves them in. A room that is refused is given up, and they decide again from here:
                        // it is looked at anew, and what FreeRoom then finds free is never refused.
                        if (rooms.Assign(it.Kind, door.Value, Toward(door.Value, right)) == Refusal.None)
                        {
                            if (it.Kind == ResidentKind.Peg)
                                MarkPegsDoor(door.Value);
                            TellBaker(new ResidentState(it.Kind, ResidentAct.Housed, at));
                            return;
                        }
                        rooms.LookAgain(door.Value, right);
                        walk.Check = true;
                        if (!refused)
                        {
                            refused = true;
                            continue;
                        }
                        // Refused twice on one Spot: never go round for ever, look again in the next tick.
                        GiveUpTheRoom();
                        TellBaker(new ResidentState(it.Kind, act, at));
                        return;
                    }
                    // At the lamp: the doors are looked at, whether or not anybody has read their cards.
                    if (SetsOut(Ways()))
                    {
                        // No delay for a zero-step move-in, a new route midway or the walk to the lamp.
                        if (walk.Way.Count > 0 && HasReader(at))
                        {
                            var choice = (door.Value, right);
                            if (previous != choice || !walk.ReadingSince.HasValue)
                                walk.ReadingSince = clock;
                            if (clock < walk.ReadingSince + 10)
                            {
                                walk.Promised = choice;
                                if (it.Act != ResidentAct.Waiting || at != it.Feet)
                                    TellBaker(new ResidentState(it.Kind, ResidentAct.Waiting, at));
                                return;
                            }
                        }
                        saveOwed |= it.Act != ResidentAct.Waiting;
                        continue;
                    }
                    if (it.Act != ResidentAct.Waiting || at != it.Feet)
                        TellBaker(new ResidentState(it.Kind, ResidentAct.Waiting, at));
                    return;
                }

                Spot? step;
                if (walk.Way != null)
                    step = walk.Way.Peek();
                else if (ResidentWays.Clear(world, at))
                    step = ResidentWays.DownOrOff(world, at, dropping);
                else
                    step = ResidentWays.Escape(world, at);
                if (step?.Y < 0 || step == null && !ResidentWays.Clear(world, at))
                {
                    Fall(it, at);
                    return;
                }

                // A changed route may still start with the same step. Keep the time already spent on it.
                if (first && step == it.Next)
                    since = it.Since;
                if (step == null || clock < since + ResidentState.StepSeconds)
                {
                    if (at != it.Feet || step != it.Next || dropping != it.Dropping
                        || act != it.Act || door != it.Door || right != it.Right)
                        TellBaker(new ResidentState(it.Kind, act, at, door, right, next: step,
                            since: step.HasValue ? since : 0, dropping: dropping));
                    return;
                }
                first = refused = false;
                at = step.Value;
                since += ResidentState.StepSeconds;
                if (walk.Way == null)
                    walk.Check = true;
                else
                    walk.Way.Pop();
            }
        }

        private void TellBaker(ResidentState now, bool sentHome = false, bool unseen = false)
        {
            ResidentState was = residents.All[now.Kind];
            if (now.Kind == ResidentKind.Peg && now.Act == ResidentAct.ToLamp && (was.Returning || was.Act != ResidentAct.ToLamp))
                now = now.OnReturn();
            residents.Set(now);
            if ((was.Act == ResidentAct.Waiting || now.Act == ResidentAct.Waiting) && (was.Act != now.Act || was.Feet != now.Feet))
                foreach (var other in walks)
                    if (other.Key != now.Kind)
                        other.Value.Check = true;
            if (sentHome || now.Act == ResidentAct.Fallen)
            {
                CloseShops(now.Kind, sentHome ? ShopClosed.SentHome : ShopClosed.ResidentHit);
                ResidentUnavailable?.Invoke(now.Kind);
            }
            TellEverybody(AboutResident(now, sentHome: sentHome, unseen: unseen));
            // Whether Crumb is awake and has a room says whether the bun is there.
            if (now.Kind == ResidentKind.Crumb && residents.All.ContainsKey(ResidentKind.Peg)
                && (IsAwake(now) != IsAwake(was) || was.Act == ResidentAct.ToRoom && now.Act == ResidentAct.Housed))
                TellQuests();
            // The cards say who is on the way, also where nothing about the room has changed.
            if (was.Door != now.Door || was.Right != now.Right)
            {
                rooms.OutdateWatches();
                // A promise given up: whoever has already looked in this step looks again in the next.
                if (was.Act == ResidentAct.ToRoom && now.Act != ResidentAct.Housed)
                    checkWay = true;
            }
            if (now.Act != ResidentAct.ToLamp && now.Act != ResidentAct.ToRoom)
                SaveResidents();
        }

        private Refusal MayWake(Guest guest, Body from, Spot feet)
        {
            if (!residents.All.TryGetValue(FigureAt(feet), out ResidentState it) || it.Act != ResidentAct.Stopped || it.Feet != feet
                || !guest.IsOfTheHost && !guest.Has(Chunk.Of(feet)))
                return Refusal.NothingThere;
            if (!guest.Stands || guest.Life.HealsAt.HasValue)
                return Refusal.NotYet;
            if (!WakeThread.Aim(world, from, feet, guest.IsOfTheHost ? null : guest.Has).HasValue)
                return Refusal.HoldsNoThread;
            return guest.Life.Light < 1 ? Refusal.NoLight : Refusal.None;
        }

        private ResidentKind FigureAt(Spot feet) => objects[feet]?.Kind switch
        {
            ObjectKind.Crumb => ResidentKind.Crumb,
            ObjectKind.Peg => ResidentKind.Peg,
            _ => ResidentKind.None
        };

        private void StopWaking(int player, Guest guest)
        {
            if (guest.Thread.IsWake)
                EndThread(player, guest);
        }

        private void TendWakeThreads()
        {
            if (waking.Count == 0)
                return;
            foreach (var hold in waking.ToArray())
            {
                if (!guests.TryGetValue(hold.Player, out Guest guest) || guest.ThreadNumber != hold.Number
                    || !guest.Thread.IsWake)
                    continue;
                Spot feet = guest.Thread.Spot;
                Refusal why = guest.Seen is Body from ? MayWake(guest, from, feet) : Refusal.TooFar;
                if (why != Refusal.None)
                {
                    // Tell the holder why before everybody hears the ending. Their own PC can answer at once.
                    if (why == Refusal.NoLight)
                        TellDone(guest, hold.Number, why);
                    if (guest.ThreadNumber == hold.Number)
                        EndThread(hold.Player, guest);
                    continue;
                }
                if (clock < hold.Due)
                    continue;

                guest.Life.Throw(1);
                var awake = new ResidentState(FigureAt(feet), ResidentAct.ToLamp, feet);
                residents.Set(awake);
                objects.Remove(objects[feet]);
                EndThreadsOn(ThreadEnd.OnObject(feet));
                TellLives();
                TellObjects(Chunk.Of(feet));
                TellEverybody(AboutResident(awake, hold.Player));
                if (residents.All.ContainsKey(ResidentKind.Peg))
                    TellQuests();
                SaveResidents();
            }
        }
    }
}
