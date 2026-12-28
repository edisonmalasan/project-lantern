using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The Host's: how Great-Uncle Gulp is woken, docs/sandbox/boss-fights.md, section 8. Three different things thrown into
    /// his pond on one day wake him. Once he has had them, a blow on the pond does, until he is beaten.
    /// </summary>
    public sealed class UnclePond
    {
        private readonly World world;
        private readonly LooseItems loose;
        private readonly UncleGreen green;
        private readonly WorldBosses bosses;
        private readonly WorldClock clock;

        /// <summary>saved: the World that is open. What he has eaten is saved with it.</summary>
        public UnclePond(SavedWorld saved, UncleGreen green)
        {
            world = saved.World;
            loose = saved.Loose;
            bosses = saved.Bosses;
            clock = saved.Clock;
            this.green = green;
        }

        private UncleMeals Meals => bosses.Meals;

        /// <summary>How many of his eyes are open: one for each different thing he has had today.</summary>
        public int EyesOpen => Meals.Eaten.Count;

        /// <summary>He has had his three things and is not beaten yet: a blow on the pond wakes him, at any hour.</summary>
        public bool IsFed => Meals.IsFed;

        /// <summary>
        /// In every step while he sleeps. He eats one of what lies in his pond because somebody threw it.
        /// The rest goes back onto the grass, and so does what he has had already or never eats. True: that wakes him.
        /// </summary>
        public bool Eats()
        {
            if (clock.Day != Meals.Day)
                Meals.Eaten.Clear();
            Meals.Day = clock.Day;
            if (IsFed || bosses.BeatenOn(Uncle.Number) == clock.Day)
                return false;
            foreach (int id in loose.Ids.Where(id => loose.IsThrown(id) && green.Bed.Contains(loose.At(id))).ToList())
            {
                if (Likes(loose[id].Kind) && Meals.Eaten.Add(loose[id].Kind))
                    loose.UseUpOne(id);
                loose.MoveTo(id, Beside());
                if (Meals.Eaten.Count < Uncle.Meals)
                    continue;
                Meals.Eaten.Clear();
                return Meals.IsFed = true;
            }
            return false;
        }

        /// <summary>
        /// He is beaten: he wants to be fed anew, from the next Bright on. True if it is the first time in this World.
        /// </summary>
        public bool IsBeaten()
        {
            Meals.IsFed = false;
            return bosses.IsBeaten(Uncle.Number);
        }

        /// <summary>Not what nobody should lose: weapons, tools, what is worn, pieces of bosses, and his own boat and tree.</summary>
        public static bool Likes(ItemKind kind) => kind != ItemKind.BellBronze
            && kind != ItemKind.HouseNail
            && !Uncle.Swallows.Contains(kind)
            && Item.Of(kind).Group is ItemGroup.Block or ItemGroup.Material or ItemGroup.Potion;

        // On the green, not on the side of the wall, and on top of what somebody has built there.
        private Spot Beside()
        {
            var beside = new Spot(green.Bed.X == green.Inside.X ? green.Bed.Right + 1 : green.Bed.X - 1, green.Floor);
            while (world.Contains(beside) && world[beside].IsSolid)
                beside = new Spot(beside.X, beside.Y + 1);
            return beside;
        }
    }
}
