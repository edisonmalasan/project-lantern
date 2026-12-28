namespace Lantern.Rules
{
    public static class ParasolHat
    {
        /// <summary>On the owner's PC, the positive speed limit for falling. The hat works while worn, including when hidden.</summary>
        public static float FallLimit(Bag bag, float usual, bool up, bool dashing, bool forced) =>
            up && !dashing && !forced && bag.IsWearing(ItemKind.ParasolHat) ? usual / 2 : usual;
    }
}
