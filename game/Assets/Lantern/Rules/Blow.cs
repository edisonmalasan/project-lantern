namespace Lantern.Rules
{
    /// <summary>
    /// Everything a blow is told: who, from where, which way, how strong, how large, which use, and whose numbers. It
    /// is also what the Use message says. A blow never asks what is in the player's hand, and keeps nothing there.
    /// </summary>
    public readonly struct Blow
    {
        public readonly int Player, Use;
        /// <summary>The weapon in the hand, and the one whose blow this is: the same, unless it is a part of the first.</summary>
        public readonly ItemKind Held, Weapon;
        public readonly float X, Y, DirX, DirY, Size;
        /// <summary>Network time, in seconds.</summary>
        public readonly double Time;
        public readonly int Strength;
        /// <summary>Which way the player faced. It matters only where the direction is straight up or down.</summary>
        public readonly bool FacesLeft;
        /// <summary>Its player threw their Light: this is the weapon's Big Spark.</summary>
        public readonly bool IsBig;

        public Blow(int player, int use, ItemKind held, ItemKind weapon, float x, float y, float dirX, float dirY, double time,
            int strength = 1, float size = 1f, bool facesLeft = false, bool isBig = false)
        {
            IsBig = isBig;
            FacesLeft = facesLeft;
            Player = player;
            Use = use;
            Held = held;
            Weapon = weapon;
            X = x;
            Y = y;
            DirX = dirX;
            DirY = dirY;
            Time = time;
            Strength = strength;
            Size = size;
        }

        internal Blow By(int player) => new Blow(player, Use, Held, Weapon, X, Y, DirX, DirY, Time, Strength, Size, FacesLeft, IsBig);

        internal Blow Towards(float dirX, float dirY) =>
            new Blow(Player, Use, Held, Weapon, X, Y, dirX, dirY, Time, Strength, Size, FacesLeft, IsBig);
    }
}
