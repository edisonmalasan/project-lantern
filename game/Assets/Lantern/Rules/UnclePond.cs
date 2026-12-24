using System.Collections.Generic;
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
        private readonly HashSet<ItemKind> eaten = new HashSet<ItemKind>();
        private long day;
        // The day on which he was beaten.
        private long? isFullOn;

        public UnclePond(World world, LooseItems loose, UncleGreen green)
        {
            this.world = world;
            this.loose = loose;
            this.green = green;
        }

        /// <summary>How many of his eyes are open: one for each different thing he has had today.</summary>
        public int EyesOpen => eaten.Count;

        /// <summary>He has had his three things and is not beaten yet: a blow on the pond wakes him, at any hour.</summary>
        public bool IsFed { get; private set; }

        /// <summary>
        /// In every step while he sleeps, with WorldClock.Day. He eats one of what lies in his pond because somebody threw it.
        /// The rest goes back onto the grass, and so does what he has had already or never eats. True: that wakes him.
        /// </summary>
        public bool Eats(long today)
        {
            if (today != day)
                eaten.Clear();
            day = today;
            if (IsFed || isFullOn == today)
                return false;
            foreach (int id in loose.Ids.Where(id => loose.IsThrown(id) && green.Bed.Contains(loose.At(id))).ToList())
            {
                if (Likes(loose[id].Kind) && eaten.Add(loose[id].Kind))
                    loose.UseUpOne(id);
                loose.MoveTo(id, Beside());
                if (eaten.Count < Uncle.Meals)
                    continue;
                eaten.Clear();
                return IsFed = true;
            }
            return false;
        }

        /// <summary>He is beaten: he wants to be fed anew, from the next Bright on.</summary>
        public void IsBeaten(long today)
        {
            IsFed = false;
            isFullOn = today;
        }

        /// <summary>Not what nobody should lose: weapons, tools, what is worn, and pieces of bosses.</summary>
        public static bool Likes(ItemKind kind) => kind != ItemKind.BellBronze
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
