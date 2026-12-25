namespace Lantern.Rules
{
    public static class ParasolHat
    {
        /// <summary>On the owner's PC, the positive speed limit for falling. Only the bag counts until step 3.</summary>
        public static float FallLimit(Bag bag, float usual, bool up, bool dashing, bool forced) =>
            up && !dashing && !forced && bag.CountOf(ItemKind.ParasolHat) > 0 ? usual / 2 : usual;
    }
}
