namespace Lantern.Rules
{
    /// <summary>Why a Block may not be dug or placed. The numbers are sent: never change one.</summary>
    public enum Refusal : byte
    {
        /// <summary>It may.</summary>
        None = 0,
        TooFar = 1,
        /// <summary>The edge of the World, the shell of a handmade place, or a Spot the game keeps as it is.</summary>
        Protected = 2,
        /// <summary>There is no Block to dig.</summary>
        NothingThere = 3,
        PickTooWeak = 4
    }
}
