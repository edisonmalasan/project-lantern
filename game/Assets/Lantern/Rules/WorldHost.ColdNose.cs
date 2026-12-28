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

        private bool StepNose(Helper helper, Body owner, double dt)
        {
            ColdNose nose = helper.Nose;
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
