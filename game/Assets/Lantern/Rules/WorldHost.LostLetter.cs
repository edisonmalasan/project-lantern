using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // A letter of the Lost Postman lies there, is carried, and is handed in or lost (#96, slice 3).
    public sealed partial class WorldHost
    {
        /// <summary>How fast he follows, and how near he comes, in Blocks. How long he bows, in seconds.</summary>
        private const float FollowSpeed = 8, FollowNear = 2;
        private const double BowsFor = 1.5;

        // So long he stands before he looks for a way again, where he found none.
        private const double LooksAgain = 0.1;

        private sealed class Lost
        {
            public LostLetter Letter;
            // Whoever comes later under the carrier's number is somebody else.
            public Guest Carrier;
            // By whether it was thrown in the Night. The gift goes by that, also after the morning.
            public bool IsOfTheNight;
            // What each was told last.
            public readonly Dictionary<Guest, LostLetter> Told = new Dictionary<Guest, LostLetter>();
            // Where he goes next, where this code left him, and from when on he looks for a way again.
            public Spot? Next;
            public (float X, float Y) LeftAt;
            public double LooksFrom;
        }

        // By the number of the Mob who lost it. A carried one outlives him.
        private readonly SortedDictionary<int, Lost> lostLetters = new SortedDictionary<int, Lost>();
        // How many each has lost. As many as he may: he loses no more.
        private readonly Dictionary<int, int> lettersLost = new Dictionary<int, int>();
        private readonly Dictionary<int, double> bows = new Dictionary<int, double>();

        /// <summary>The letters that lie there or are carried.</summary>
        public IReadOnlyList<LostLetter> LostLetters => lostLetters.Values.Select(one => one.Letter).ToList();

        /// <summary>Whether this player carries a letter to its door.</summary>
        public bool CarriesLetter(int player) => guests.TryGetValue(player, out Guest guest)
            && lostLetters.Values.Any(one => one.Carrier == guest);

        // The peace of the Lost Postman goes by his letter and not by his act, which is another one while something holds him.
        private bool IsAtPeace(int mob) => lostLetters.TryGetValue(mob, out Lost lost) && lost.Letter.Is == LetterPlace.Carried;

        // Whether nothing that fights by itself attacks it, as a Helper.
        private bool IsLeftAlone(int mob) => MobsThere[mob].Line.IsLeftAlone || IsAtPeace(mob);

        /// <summary>This player brought the letter of that Mob to its door. Everybody has their gift already.</summary>
        public event Action<int, int> LetterHandedIn;

        // Nothing if he may lose none now, or there is no place for it or its door.
        private void LosesLetter(int mob, float x, float y, bool isOfTheNight)
        {
            lettersLost.TryGetValue(mob, out int before);
            if (before >= LostLetter.AtMost || lostLetters.ContainsKey(mob) || bows.ContainsKey(mob)
                || !(LostLetter.GroundUnder(world, x, y) is Spot at)
                || !(LostLetter.PlaceDoor(world, objects, stallPlot, at, Rolls) is Spot door))
                return;
            lettersLost[mob] = before + 1;
            var lost = new Lost
            {
                Letter = new LostLetter(mob, LetterPlace.Lies, at, 0, door, clock + LostLetter.LiesFor),
                IsOfTheNight = isOfTheNight
            };
            lostLetters.Add(mob, lost);
            Tell(lost);
        }

        private void TakeLetter(Asked asked, int mob) => Finish(asked, TakesLetter(asked, mob));

        private Refusal TakesLetter(Asked asked, int mob)
        {
            if (!lostLetters.TryGetValue(mob, out Lost lost) || lost.Letter.Is != LetterPlace.Lies)
                return Refusal.NothingThere;
            if (asked.IsFarFromThere || !lost.Letter.IsInReach(asked.There, Hair))
                return Refusal.TooFar;
            if (CarriesLetter(asked.Player))
                return Refusal.NotNeeded;
            lost.Carrier = asked.Guest;
            lost.Letter = new LostLetter(mob, LetterPlace.Carried, lost.Letter.At, asked.Player, lost.Letter.Door, clock + LostLetter.CarriedFor);
            Tell(lost);
            Follows(lost, 0);
            return Refusal.None;
        }

        private void StepLostLetters(double passed)
        {
            foreach (int mob in bows.Keys.ToList())
                Bows(mob);
            foreach (Lost lost in lostLetters.Values.ToList())
            {
                // Whoever heard of another may have ended this one.
                if (!lostLetters.TryGetValue(lost.Letter.Mob, out Lost still) || still != lost)
                    continue;
                if (lost.Letter.Is == LetterPlace.Lies)
                    Lies(lost);
                else
                    IsCarried(lost, passed);
                if (!lost.Letter.IsOver)
                    Tell(lost);
            }
        }

        // It falls with the ground under it.
        private void Lies(Lost lost)
        {
            LostLetter it = lost.Letter;
            Spot? at = LostLetter.GroundUnder(world, it.At.X + 0.5f, it.At.Y + 0.5f);
            if (clock >= it.Until || at == null || !LostLetter.DoorStands(world, objects, it.Door))
                Ends(lost, LetterPlace.Lost);
            else if (at != it.At)
                lost.Letter = new LostLetter(it.Mob, it.Is, at.Value, 0, it.Door, it.Until);
        }

        // Loose ground has landed from this Spot upwards. What lay there lies on top, as every loose thing.
        private void LiftsLetters(Spot foot)
        {
            foreach (Lost lost in lostLetters.Values)
            {
                LostLetter it = lost.Letter;
                Spot at = it.At;
                if (it.Is != LetterPlace.Lies || at.X != foot.X || at.Y < foot.Y)
                    continue;
                while (world.Contains(at) && world[at].IsSolid)
                    at = new Spot(at.X, at.Y + 1);
                lost.Letter = new LostLetter(it.Mob, it.Is, at, 0, it.Door, it.Until);
            }
        }

        private void IsCarried(Lost lost, double passed)
        {
            LostLetter it = lost.Letter;
            if (!guests.TryGetValue(it.Carrier, out Guest carrier) || carrier != lost.Carrier || !carrier.Stands
                || !LostLetter.DoorStands(world, objects, it.Door))
                Ends(lost, LetterPlace.Lost);
            else if (carrier.Seen is Body seen && IsInTheDoor(seen, it.DoorRoom))
                IsHandedIn(lost);
            else if (clock >= it.Until)
                Ends(lost, LetterPlace.Lost);
            else
                Follows(lost, Math.Min(passed, LongestStep));
        }

        private static bool IsInTheDoor(Body body, Body door) => body.Overlaps(door.X - door.Width / 2, door.Y - door.Height / 2,
            door.X + door.Width / 2, door.Y + door.Height / 2);

        // also: they hear how it ended, whether they knew of it or not.
        private void Ends(Lost lost, LetterPlace how, ICollection<Guest> also = null)
        {
            LostLetter it = lost.Letter;
            lostLetters.Remove(it.Mob);
            lost.Letter = new LostLetter(it.Mob, how, it.At, how == LetterPlace.HandedIn ? it.Carrier : 0, it.Door, clock);
            if (MobsThere.Has(it.Mob) && MobsThere[it.Mob].Act == MobAct.Follows)
                MobsThere.Set(it.Mob, MobsThere[it.Mob].Doing(MobAct.Goes, clock));
            foreach (Guest guest in Everybody())
                if (lost.Told.ContainsKey(guest) || also != null && also.Contains(guest))
                    guest.Send(About(lost.Letter));
        }

        // A player struck him while he followed: he has his letter back, and loses no other.
        private void SnatchesLetter(int mob)
        {
            if (!lostLetters.TryGetValue(mob, out Lost lost) || lost.Letter.Is != LetterPlace.Carried)
                return;
            lettersLost[mob] = LostLetter.AtMost;
            Ends(lost, LetterPlace.Lost);
        }

        // He is no longer there. What is carried counts on, unless he was beaten.
        private void PostmanGone(int mob, MobEnd how)
        {
            lettersLost.Remove(mob);
            bows.Remove(mob);
            if (lostLetters.TryGetValue(mob, out Lost lost) && (how == MobEnd.Beaten || lost.Letter.Is == LetterPlace.Lies))
                Ends(lost, LetterPlace.Lost);
        }

        private void IsHandedIn(Lost lost)
        {
            LostLetter it = lost.Letter;
            Body door = it.DoorRoom;
            List<(int Player, Guest Guest)> thanked = Players().Where(one => one.Guest == lost.Carrier
                || one.Guest.Seen is Body seen && seen.IsWithin(Finds.PotReach, door.X, door.Y)).OrderBy(one => one.Player).ToList();
            foreach ((int player, Guest guest) in thanked)
            {
                Loot loot = MobDrops.Thanks(guest.Who.Finds.BadLuck, Rolls, Luck(player), lost.IsOfTheNight);
                guest.Who.Met.Add(MobKind.LostPostman);
                Takes(guest, loot);
                guest.Send(Messages.Write(MessageKind.Got, writer =>
                {
                    writer.Write(it.Mob);
                    Messages.Write(writer, loot);
                }));
            }
            Ends(lost, LetterPlace.HandedIn, thanked.Select(one => one.Guest).ToList());
            if (MobsThere.Has(it.Mob))
            {
                // Else what burns on him could still beat him.
                PutOut(HitTarget.Mob(it.Mob));
                // Else whatever holds him would drag him along, or give him another act in every step.
                if (jars.On(HitTarget.Mob(it.Mob)) is GlassJar jar)
                    Breaks(jar);
                LetGoOfSpring(it.Mob);
                LetGoOfWall(it.Mob);
                LetGoOfTaken(it.Mob);
            }
            // Whoever heard of that may have taken him away.
            if (MobsThere.Has(it.Mob))
            {
                bows[it.Mob] = clock + BowsFor;
                Bows(it.Mob);
            }
            LetterHandedIn?.Invoke(it.Mob, it.Carrier);
        }

        // Whoever moves the Mobs may not have heard of it yet.
        private void Bows(int mob)
        {
            if (clock >= bows[mob])
                Remove(mob, MobEnd.Thanked);
            else if (MobsThere[mob].Act != MobAct.Bows)
                MobsThere.Set(mob, MobsThere[mob].Doing(MobAct.Bows, clock));
        }

        // After the carrier, no nearer than FollowNear, and without a throw. Whoever moves the Mobs leaves him alone meanwhile.
        private void Follows(Lost lost, double passed)
        {
            int mob = lost.Letter.Mob;
            if (!MobsThere.Has(mob))
                return;
            MobState it = MobsThere[mob];
            // The Host keeps him as he is, or a spring has him.
            if (it.Act is MobAct.OnWall or MobAct.InJar or MobAct.Along || IsSprung(mob))
            {
                lost.Next = null;
                return;
            }
            if (it.Act != MobAct.Follows)
                it = it.Doing(MobAct.Follows, clock);
            if (lost.LeftAt != (it.X, it.Y))
                lost.Next = null;
            if (!it.IsStuck(clock) && lost.Carrier.Seen is Body carrier)
                it = Walks(lost, it, carrier, (float)(FollowSpeed * passed));
            lost.LeftAt = (it.X, it.Y);
            MobsThere.Set(mob, it);
        }

        private MobState Walks(Lost lost, MobState it, Body carrier, float left)
        {
            Mob line = it.Line;
            while (left > 0)
            {
                if (lost.Next == null)
                {
                    if (clock < lost.LooksFrom)
                        break;
                    lost.Next = NextTo(line, it, carrier);
                }
                if (!(lost.Next is Spot next) || !MobWalking.HasRoom(world, line, next))
                {
                    lost.Next = null;
                    lost.LooksFrom = clock + LooksAgain;
                    break;
                }
                Body to = line.BodyAt(next);
                float across = to.X - it.X, up = to.Y - it.Y, away = (float)Math.Sqrt(across * across + up * up);
                bool arrives = away <= left;
                it = arrives ? it.At(to.X, to.Y, it.FacesRight) : it.At(it.X + across * left / away, it.Y + up * left / away, it.FacesRight);
                left -= away;
                if (arrives)
                    lost.Next = null;
            }
            return it.At(it.X, it.Y, carrier.X == it.X ? it.FacesRight : carrier.X > it.X);
        }

        // Null while he had better stand.
        private Spot? NextTo(Mob line, MobState it, Body carrier)
        {
            Spot at = MobWalking.PlaceOf(line, it.Room);
            bool stands = MobWalking.CanStand(world, line, at);
            if (stands && carrier.IsWithin(FollowNear, it.X, it.Y))
                return null;
            Spot next = MobWalking.Way(world, line, at, carrier).Next;
            Body there = line.BodyAt(next);
            return next == at || stands && carrier.IsWithin(FollowNear, there.X, there.Y) ? (Spot?)null : next;
        }

        // ---- Telling

        private static byte[] About(LostLetter letter) => Messages.Write(MessageKind.LostLetter, letter.Write);

        // Whoever knows him, is near its door, or has heard of it before, as whoever carries it has.
        private void Tell(Lost lost)
        {
            LostLetter it = lost.Letter;
            Body door = it.DoorRoom;
            foreach (Guest guest in Everybody())
            {
                bool knows = lost.Told.TryGetValue(guest, out LostLetter told);
                if (knows && told.Equals(it) || !knows && !guest.Mobs.ContainsKey(it.Mob)
                    && !(guest.Seen is Body seen && IsNear(seen, door.X, door.Y, 0)))
                    continue;
                lost.Told[guest] = it;
                guest.Send(About(it));
            }
        }
    }
}
