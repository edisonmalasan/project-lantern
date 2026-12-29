using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What becomes of the fallen: docs/sandbox/modes-and-together.md, section 2. They wake at their lamp, or a friend brings
    // them back. Until then a Ghost shoves. And Light that goes along a thread.
    public sealed partial class WorldHost
    {
        // News from a Guest does not always take equally long: so much too early is not too early.
        private const double EarlyAsk = 0.1;

        private readonly LastLamps lamps;
        // Told apart from every other place that anybody was sent to.
        private int lastPlace;

        /// <summary>This player is somewhere else at once: at a lamp, or beside a friend.</summary>
        public event Action<int, Body, MovedWhy> Moved;

        /// <summary>This Ghost was brought back by that friend.</summary>
        public event Action<int, int> BroughtBack;

        /// <summary>This player passed that friend so much Light.</summary>
        public event Action<int, int, int> LightPassed;

        /// <summary>This Ghost shoved from there: loosen what is in reach, such as a ring of a boss (BossPartGone).</summary>
        public event Action<int, Body> Shoved;

        /// <summary>
        /// All who were in a fight have fallen, or left it, and it is lost: say so once, with who was in it. Whoever of them has
        /// fallen wakes in 3 s at that lamp, such as the one at the boss's door, also if they never touched it, and
        /// else at their own. What stands of their weapons is back in their hands. The boss himself is SetBoss's matter.
        /// </summary>
        public void StartAgain(IEnumerable<int> players, Spot? lamp = null)
        {
            if (players == null)
                throw new ArgumentNullException(nameof(players));
            int[] fallen = players.Distinct().Where(player => guests.TryGetValue(player, out Guest guest) && guest.Life != null && !guest.Stands).ToArray();
            if (fallen.Length == 0)
                return;
            foreach (int player in fallen)
            {
                GoToLamp(player, guests[player]);
                guests[player].WakesAt = lamp;
                guests[player].Life.WaitsNoMore();
                Weapons.StartAgain(player);
                jars.Forget(player);
                RemoveRollersOf(player);
                ReturnHead(player);
                RemoveBonesOf(player);
                RemoveLinesOf(player);
                RemoveConker(player);
                // Their uses may be counted from the start again.
                guests[player].LastCast = LifeNow.NoCast;
            }
            TellWhatStands();
            TellLives();
            TellEverybody(Messages.Write(MessageKind.StartsAgain, writer =>
            {
                writer.Write((byte)fallen.Length);
                foreach (int player in fallen)
                    writer.Write(player);
            }));
        }

        // ---- What they ask for

        // Jump, while they wait. Or a Ghost that has held Heal for a second, as its own PC says: it waits from now on.
        private void ToLamp(Asked asked)
        {
            Vitals life = asked.Guest.Life;
            bool may = life.State == LifeState.Ghost ? !IsInAFight(asked.Guest)
                : life.State == LifeState.Waits && Falling.PlaysAgain(clock - life.Since + EarlyAsk, true);
            if (may && life.State == LifeState.Ghost)
                GoToLamp(asked.Player, asked.Guest);
            else if (may)
                Wake(asked.Player, asked.Guest);
            TellLives();
            Finish(asked, may ? Refusal.None : Refusal.NotYet);
        }

        private void Shove(Asked asked)
        {
            bool may = asked.Guest.Life.State == LifeState.Ghost && clock >= asked.Guest.ShovesFrom;
            if (may)
            {
                asked.Guest.ShovesFrom = clock + GhostFloat.ShovesEvery - EarlyAsk;
                TellOthers(asked.Guest, Messages.Write(MessageKind.Shoved, writer => writer.Write(asked.Player)));
            }
            Finish(asked, may ? Refusal.None : Refusal.NotYet);
            if (may)
                Shoved?.Invoke(asked.Player, asked.IsFarFromThere ? asked.Seen : asked.There);
        }

        private void PassLight(Asked asked)
        {
            if (!asked.IsTooFast && asked.Guest.PassesAt == null && LightToPass(asked.Guest) > 0)
            {
                asked.Guest.PassesAt = clock + Vitals.PassingTakes;
                TellLives();
            }
            else
                // Their PC shows it already.
                asked.Guest.Send(AboutLife(asked.Player, asked.Guest));
        }

        private void StopPassing(Asked asked)
        {
            asked.Guest.PassesAt = null;
            TellLives();
        }

        // Their PC has put them where they were sent. From now on their own movement says where they are.
        private static void IsThere(Asked asked, int place)
        {
            if (place == asked.Guest.SentTo)
                asked.Guest.SentTo = 0;
        }

        // ---- What the Host does by itself

        private void LetThemGetUp()
        {
            foreach (KeyValuePair<int, Guest> one in guests.ToList())
            {
                // Somebody may be lost while the others hear of it.
                if (one.Value.Life == null || !guests.ContainsKey(one.Key))
                    continue;
                if (one.Value.PassesAt <= clock)
                    LightArrives(one.Key, one.Value);
                if (!(one.Value.Seen is Body seen))
                    continue;
                if (one.Value.Stands)
                {
                    TouchLamps(one.Key, one.Value, seen);
                    TouchMemory(one.Value, seen);
                    StandOnGround(one.Value, seen);
                }
                else if (one.Value.Life.State == LifeState.Waits)
                {
                    if (Falling.PlaysAgain(clock - one.Value.Life.Since, false))
                        Wake(one.Key, one.Value);
                }
                else if (Falling.GhostGoesToItsLamp(seen, IsInAFight(one.Value), StandingFriendsOf(one.Key, seen)))
                    GoToLamp(one.Key, one.Value);
                else
                    BringBack(one.Key, one.Value, seen);
            }
            TellLives();
        }

        // Of the fight in which they fell, wherever they have floated since.
        private bool IsInAFight(Guest guest) =>
            guest.Fight is int boss && bosses.TryGetValue(boss, out BossThere there) && there.Now.Phase == BossPhase.Fighting;

        private void GoToLamp(int player, Guest guest)
        {
            EndThreads(player);
            guest.Life.GoesToItsLamp(clock);
            guest.Rescue = null;
        }

        private void Wake(int player, Guest guest)
        {
            // Of somebody who was never seen nobody knows how much room they need.
            if (!(guest.Seen is Body body))
                return;
            var newest = new List<Spot>();
            if (guest.WakesAt is Spot lamp)
                newest.Add(lamp);
            // While a house fights, nobody wakes inside it: its lamps and beds count again afterwards.
            newest.AddRange(lamps.Of(guest.Who.Id).Where(spot => !(IsHomeFighting && home.Whole.Contains(spot))));
            Body place = Waking.Place(world, objects, newest, body.Width, body.Height);
            guest.Life.Wakes(clock);
            KeepCoat(guest);
            Put(player, guest, place, MovedWhy.Woke);
        }

        // The quickest friend beside it counts. When the pace changes, what is done already stays done.
        private void BringBack(int player, Guest ghost, Body seen)
        {
            int friend = 0;
            double takes = double.PositiveInfinity;
            foreach (KeyValuePair<int, Guest> one in guests.OrderBy(one => one.Key))
            {
                if (!one.Value.Stands || !(one.Value.Seen is Body near) || !near.IsWithin(GettingUp.Near, seen.X, seen.Y))
                    continue;
                double itTakes = one.Value.Thread.Equals(ThreadEnd.OnPlayer(player)) ? GettingUp.TakesOnThread : GettingUp.Takes;
                if (itTakes < takes || itTakes == takes && one.Key == ghost.Rescue?.By)
                    (friend, takes) = (one.Key, itTakes);
            }
            if (double.IsPositiveInfinity(takes))
            {
                ghost.Rescue = null;
                return;
            }
            double left = ghost.Rescue is Rescue was ? (was.At - clock) / was.Takes : 1;
            if (!(ghost.Rescue is Rescue same && same.By == friend && same.Takes == takes))
                ghost.Rescue = new Rescue(friend, clock + left * takes, takes);
            if (left > 0)
                return;

            ghost.Rescue = null;
            Body beside = guests[friend].Seen.Value;
            Body place = GettingUp.Place(world, objects, beside, guests[friend].SafeGround ?? beside, seen.Width, seen.Height);
            ghost.Life.GetsUp(clock);
            KeepCoat(ghost);
            Put(player, ghost, place, MovedWhy.GotUp);
            BroughtBack?.Invoke(player, friend);
        }

        // Whoever is hit while they bring somebody back begins again.
        private void StopsHelping(int player)
        {
            foreach (Guest guest in guests.Values)
                if (guest.Rescue?.By == player)
                    guest.Rescue = null;
        }

        // An order: the owner's PC moves its player there at once and answers. Until then nothing counts that they say of
        // the place where they were.
        private void Put(int player, Guest guest, Body place, MovedWhy why)
        {
            guest.WakesAt = null;
            guest.PulledUntil = 0;
            EndThreads(player);
            guest.Put(place, clock, ++lastPlace);
            int number = lastPlace;
            // Before the news that they stand: so nobody sees them standing where they fell.
            TellEverybody(Messages.Write(MessageKind.Moved, writer =>
            {
                writer.Write(player);
                writer.Write(number);
                writer.Write((byte)why);
                Messages.Write(writer, place);
            }));
            TellLives();
            Moved?.Invoke(player, place, why);
        }

        // Walking past is enough. Of two that they touch at once, the one they touched before stays the last.
        private void TouchLamps(int player, Guest guest, Body seen)
        {
            IReadOnlyList<Spot> touched = lamps.Of(guest.Who.Id);
            WorldObject touches = null;
            foreach (Spot spot in TouchedBy(seen))
            {
                LightLamp(spot);
                if (objects[spot] is WorldObject it && LastLamps.Counts(world, it))
                {
                    if (touched.Count > 0 && touched[0] == it.Spot)
                        return;
                    touches = it;
                }
            }
            if (touches != null)
            {
                lamps.Touch(guest.Who.Id, world, touches);
                if (touches.Kind != ObjectKind.Bed)
                    TellCue(WorldCue.Lamp, touches.Spot, player);
            }
        }

        /// <summary>
        /// For the boss whose door it is at: his lamp lights itself after a lost fight, and then all can wake there. False
        /// if no unlit lamp is there.
        /// </summary>
        public bool LightLamp(Spot spot)
        {
            if (!objects.LightUp(spot))
                return false;
            TellObjects(Chunk.Of(spot));
            return true;
        }

        // Old Hush's memory lamp gives the Reel, as he does. Not while he fights.
        private void TouchMemory(Guest guest, Body seen)
        {
            if (guest.Who.HasReel || BossNow(Hush.Number)?.Phase == BossPhase.Fighting
                || TouchedBy(seen).All(spot => objects[spot]?.Kind != ObjectKind.MemoryLamp))
                return;
            guest.Who.Gifts.GivesOnce(ItemKind.Reel);
            TellCharacter(guest);
        }

        private IEnumerable<Spot> TouchedBy(Body seen)
        {
            for (int y = Cell(seen.Y - seen.Height / 2 + Body.Touch); y <= Cell(seen.Y + seen.Height / 2 - Body.Touch); y++)
                for (int x = Cell(seen.X - seen.Width / 2 + Body.Touch); x <= Cell(seen.X + seen.Width / 2 - Body.Touch); x++)
                    yield return new Spot(x, y);
        }

        private static int Cell(float place) => (int)Math.Floor(place);

        private void StandOnGround(Guest guest, Body seen)
        {
            Spot feet = Footing.FeetOf(seen);
            if (world[new Spot(feet.X, feet.Y - 1)].CarriesFeet)
                guest.SafeGround = seen;
        }

        // Everything that ends the thread has ended this too.
        private int LightToPass(Guest giver) =>
            giver.Thread.To == ThreadTo.Player && guests.TryGetValue(giver.Thread.Id, out Guest friend) && friend.Stands
                ? Math.Min(Math.Min(Vitals.PassesAtMost, giver.Life.Light), Vitals.MostLight - friend.Life.Light)
                : 0;

        private void LightArrives(int player, Guest giver)
        {
            int many = LightToPass(giver), friend = giver.Thread.Id;
            giver.PassesAt = null;
            if (many <= 0)
                return;
            giver.Life.AddLight(-many);
            guests[friend].Life.AddLight(many);
            LightPassed?.Invoke(player, friend, many);
        }
    }
}
