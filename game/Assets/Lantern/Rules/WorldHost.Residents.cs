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
        private static byte[] AboutResident(ResidentState it, int? rescuer = null, bool sentHome = false) =>
            Messages.Write(MessageKind.Resident, writer =>
            {
                it.Write(writer, step: true);
                if (rescuer.HasValue)
                    writer.Write(rescuer.Value);
                if (sentHome)
                    writer.Write((byte)1);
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
        private bool IsComing(ResidentState it, FoundRoom found) =>
            it.Act == ResidentAct.ToRoom && found.Report.IsRoom && objects[it.Door.Value]?.Kind == ObjectKind.Door
            && found.Has(JustInside(it.Door.Value, it.Right));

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

        private Stack<Spot> WayToLamp(ResidentWays ways)
        {
            Spot? goal = ResidentWays.ByLamp(plan, objects,
                spot => ResidentWays.Stands(world, spot) && ways.Distance(spot).HasValue);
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
                    Go(it, walk);
                if (saveOwed)
                    SaveResidents();
            }
        }

        private void Go(ResidentState it, Walk walk)
        {
            if (!walk.Check && !it.Next.HasValue)
                return;

            Spot at = it.Feet;
            if (ResidentWays.Stands(world, at))
            {
                // A lamp fallback keeps its old room. Never bid for a second one.
                if (it.Act == ResidentAct.Housed || it.Act == ResidentAct.Waiting && rooms.HomeOf(it.Kind).HasValue)
                {
                    walk.Check = false;
                    return;
                }
                if (IsBusy(it.Kind) || ResidentBusy?.Invoke(it.Kind) == true)
                {
                    walk.Check = true;
                    if (it.Next.HasValue)
                        TellBaker(new ResidentState(it.Kind, it.Act, at, it.Door, it.Right));
                    return;
                }
            }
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
                walk.Way = WayToLamp(Ways());
            }

            while (true)
            {
                if (walk.Check || walk.Way != null && walk.Way.Count > 0 && !ResidentWays.CanStep(world, at, walk.Way.Peek()))
                {
                    walk.Check = false;
                    Decide();
                    if (act == ResidentAct.Housed)
                    {
                        TellBaker(new ResidentState(it.Kind, act, at));
                        return;
                    }
                }
                if (walk.Way != null && walk.Way.Count == 0)
                {
                    if (act == ResidentAct.ToRoom)
                    {
                        // Only success moves them in. A room that is refused is given up, and they decide again from here:
                        // it is looked at anew, and what FreeRoom then finds free is never refused.
                        if (rooms.Assign(it.Kind, door.Value, Toward(door.Value, right)) == Refusal.None)
                        {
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

        private void TellBaker(ResidentState now, bool sentHome = false)
        {
            ResidentState was = residents.All[now.Kind];
            residents.Set(now);
            if (sentHome || now.Act == ResidentAct.Fallen)
            {
                CloseShops(now.Kind, sentHome ? ShopClosed.SentHome : ShopClosed.ResidentHit);
                ResidentUnavailable?.Invoke(now.Kind);
            }
            TellEverybody(AboutResident(now, sentHome: sentHome));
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
            if (Crumb is not ResidentState it || it.Act != ResidentAct.Stopped || it.Feet != feet
                || objects[feet]?.Kind != ObjectKind.Crumb || !guest.IsOfTheHost && !guest.Has(Chunk.Of(feet)))
                return Refusal.NothingThere;
            if (!guest.Stands || guest.Life.HealsAt.HasValue)
                return Refusal.NotYet;
            if (!WakeThread.Aim(world, from, feet, guest.IsOfTheHost ? null : guest.Has).HasValue)
                return Refusal.HoldsNoThread;
            return guest.Life.Light < 1 ? Refusal.NoLight : Refusal.None;
        }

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
                var awake = new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, feet);
                residents.Set(awake);
                objects.Remove(objects[feet]);
                EndThreadsOn(ThreadEnd.OnObject(feet));
                TellLives();
                TellObjects(Chunk.Of(feet));
                TellEverybody(AboutResident(awake, hold.Player));
                SaveResidents();
                return;
            }
        }
    }
}
