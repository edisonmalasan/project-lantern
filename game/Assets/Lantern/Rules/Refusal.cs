namespace Lantern.Rules
{
    /// <summary>Why a Block or an object may not be dug, placed or taken away. The numbers are sent: never change one.</summary>
    public enum Refusal : byte
    {
        /// <summary>It may.</summary>
        None = 0,
        TooFar = 1,
        /// <summary>The edge of the World, the shell of a handmade place, or a Spot the game keeps as it is.</summary>
        Protected = 2,
        /// <summary>There is no Block to dig.</summary>
        NothingThere = 3,
        PickTooWeak = 4,
        /// <summary>A Block is there already.</summary>
        Taken = 5,
        /// <summary>No Block beside it and no wall behind it.</summary>
        NothingToHoldOn = 6,
        /// <summary>A player or Mob stands where the Block would be.</summary>
        SomebodyThere = 7,
        /// <summary>Air, a Frame, or something this game does not know.</summary>
        CannotBePlaced = 8,
        /// <summary>Another Block is there now than the one the player saw.</summary>
        Changed = 9,
        /// <summary>This request, or a later one of the same player, was answered before.</summary>
        AlreadyAnswered = 10,
        /// <summary>Only an empty chest can be taken away.</summary>
        NotEmpty = 11,
        /// <summary>What should be placed is not in that place of the bag.</summary>
        NotInTheBag = 12,
        /// <summary>More was asked for than a person can do in that time. Ask again.</summary>
        TooFast = 13,
        /// <summary>Whoever threw it cannot pick it up at once.</summary>
        NotYet = 14,
        /// <summary>The bag is full.</summary>
        NoRoom = 15,
        /// <summary>No thread can be tied to it: loose ground, a Platform, something in the way, or a friend who hangs from them.</summary>
        HoldsNoThread = 16,
        /// <summary>It is not used up by hand, such as a Block or a weapon.</summary>
        CannotBeUsedUp = 17,
        /// <summary>It would do nothing now, such as a potion at full health.</summary>
        NotNeeded = 18,
        /// <summary>This character took theirs here before. It is there for the others.</summary>
        TakenAlready = 19,
        /// <summary>This character has as many spare flames as anybody can use.</summary>
        HasEnough = 20,
        /// <summary>A back wall is there already: it has to be taken down first.</summary>
        WallThere = 21,
        /// <summary>Only the Light to wake the stopped baker is missing.</summary>
        NoLight = 22,
        /// <summary>No shop is open.</summary>
        ShopShut = 23,
        TooFewCoins = 24,
        /// <summary>This character has had as many as there are for a day.</summary>
        SoldOut = 25,
        /// <summary>It is not sold, or not taken, or so many cannot be.</summary>
        NotForSale = 26,
        /// <summary>Digging or building in the plot while the Night of Lost Things is open.</summary>
        StallProtected = 27,
        /// <summary>The stall of the Night wants more Claim tickets than are in the bag.</summary>
        TooFewTickets = 28
    }
}
