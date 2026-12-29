using System;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private const double HaulTime = 2, HoldTime = 2;

        private static Taker MouthOf(Helper helper) => new Taker(TakerKind.Nose, helper.Owner, helper.Number);

        private void Haul(Helper helper, int mob)
        {
            if (!MobsThere.Has(mob))
                return;
            MobState it = MobsThere[mob];
            if (it.Health <= 0 || 4 * it.Health >= it.Line.Health || !TakeAlong(mob, MouthOf(helper), clock + HaulTime))
                return;
            helper.Nose.Mob = mob;
            helper.Nose.Since = clock;
            helper.NoseAt(helper.Body, clock);
        }

        private void DropNose(Helper helper)
        {
            int mob = helper.Nose.Mob;
            helper.Nose.Mob = 0;
            helper.Nose.Holding = false;
            // A blocked return can leave it inside the leash but below the lip. Give it time
            // to follow (or turn to steam if stuck) before it can hide there.
            if (helper.Nose.Mouth != null)
                helper.Nose.Reset();
            helper.Nose.Mouth = null;
            fetches.Remove(helper);
            // On departure ForgetLoads makes the stack public instead.
            if (guests.ContainsKey(helper.Owner) && loads.TryGetValue(helper, out Load load))
            {
                notFetched[(helper.Owner, load.Id)] = clock + Mice.LeftAlone;
                LayDown(helper, SpotOf(helper), helper.Owner);
            }
            if (mob != 0 && TakerOf(mob)?.Equals(MouthOf(helper)) == true)
                LetGoOfTaken(mob);
        }

        private static Body Nearer(Body from, float x, float y, float step)
        {
            float dx = x - from.X, dy = y - from.Y;
            float far = (float)Math.Sqrt(dx * dx + dy * dy);
            if (far > step)
                return new Body(from.X + dx * step / far, from.Y + dy * step / far, from.Width, from.Height);
            return new Body(x, y, from.Width, from.Height);
        }

        private Spot? ShaftFor(Helper helper, Body owner, Spot bottom)
        {
            if (helper.Nose == null)
                return null;
            int feet = (int)Math.Floor(owner.Y - owner.Height / 2 + Body.Touch);
            if (bottom.Y >= feet || feet - bottom.Y > 20 || Math.Abs(bottom.X + 0.5f - owner.X) > helper.Kind.Sight)
                return null;
            // It climbs from the lip on its owner's side. Without one, as in a wide dip, it walks in as the Mice do.
            int lip = owner.X < bottom.X + 0.5f ? bottom.X - 1 : bottom.X + 1;
            if (!world[new Spot(lip, feet - 1)].CarriesFeet)
                return null;
            var mouth = new Spot(bottom.X, feet);
            return OpenShaft(mouth, bottom.Y) ? mouth : (Spot?)null;
        }

        private bool OpenShaft(Spot mouth, int from)
        {
            for (int y = from; y <= mouth.Y; y++)
            {
                var at = new Spot(mouth.X, y);
                if (world[at].IsSolid || objects.IsShutDoor(at))
                    return false;
            }
            return true;
        }

        // From the lip to the centre of the column, then straight down. On the way up the stack stays
        // in LooseItems at every step, even while the leash and the ordinary walk are suspended. An order turns it round
        // only while its mouth is empty; a stack it brings home first.
        private void Climb(Helper helper, Spot mouth, double dt)
        {
            Spot bottom = helper.Nose.Bottom;
            bool loaded = loads.TryGetValue(helper, out Load load);
            bool up = loaded || helper.SentTo != null;
            if (!OpenShaft(mouth, up ? SpotOf(helper).Y : bottom.Y)
                || !up && (!fetches.TryGetValue(helper, out int id) || !loose.MayPickUp(id, helper.Owner, clock) || loose.At(id) != bottom))
            {
                DropNose(helper);
                return;
            }
            float x = mouth.X + 0.5f;
            float y = (up || helper.X != x ? mouth.Y : bottom.Y) + helper.Body.Height / 2;
            Body next = Nearer(helper.Body, x, y, helper.Kind.Speed * (float)dt);
            if (!HasRoomFor(next))
            {
                DropNose(helper);
                return;
            }
            helper.NoseAt(next, clock);
            if (up)
            {
                if (loaded)
                    loose.MoveTo(load.Id, SpotOf(helper));
                if (next.Y == y)
                    helper.Nose.Mouth = null;
            }
            else if (next.X == x && next.Y == bottom.Y + helper.Body.Height / 2)
                Takes(helper, fetches[helper], null);
        }

        private bool StepNose(Helper helper, Body owner, double dt)
        {
            ColdNose nose = helper.Nose;
            if (nose.Mouth is Spot mouth)
            {
                nose.Observe(owner, clock);
                Climb(helper, mouth, dt);
                return true;
            }
            int mob = nose.Mob;
            if (mob == 0)
                return false;
            if (!taken.TryGetValue(mob, out var one) || !one.By.Equals(MouthOf(helper)))
            {
                DropNose(helper);
                return false;
            }

            nose.Observe(owner, clock);
            Body prey = one.Now.Room;
            if (!HasRoomFor(helper.Body) || !HasRoomFor(prey))
                DropNose(helper);
            else if (!nose.Holding)
            {
                // Aim each body at the owner's feet. Check both even where only one fits under a ceiling.
                float feet = owner.Y - owner.Height / 2;
                float left = helper.Kind.Speed * (float)dt;
                while (left > 0)
                {
                    float step = Math.Min(left, AlongPiece);
                    Body next = Nearer(helper.Body, owner.X, feet + helper.Body.Height / 2, step);
                    prey = Nearer(prey, owner.X, feet + prey.Height / 2, step);
                    if (!HasRoomFor(next) || !CarriesTo(mob, one.By, prey.X, prey.Y))
                    {
                        DropNose(helper);
                        break;
                    }
                    helper.NoseAt(next, clock);
                    if (prey.IsWithin(1, owner.X, owner.Y))
                    {
                        nose.Holding = true;
                        nose.Since = clock;
                        taken[mob] = (one.By, clock + HoldTime, taken[mob].Now);
                        MobStops.Stops(mob, clock + HoldTime);
                        break;
                    }
                    left -= step;
                }
            }
            return true;
        }
    }
}
