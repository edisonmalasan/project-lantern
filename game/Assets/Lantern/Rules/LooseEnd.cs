namespace Lantern.Rules
{
    /// <summary>What both PCs see of the bandage and the lizard.</summary>
    public static class LooseEnd
    {
        public const double SpinFor = 1.5, Again = 3;
        public const int Cost = 10;
        public const float Behind = 1.5f;

        /// <summary>A tap can take the tip. Holding takes the body as usual.</summary>
        public static Body? Tip(World world, MobState it)
        {
            if (it.Kind != MobKind.LooseEnd || it.Act == MobAct.WoundPot)
                return null;
            float x = it.X + (it.FacesRight ? -1 : 1) * (it.Line.Width / 2 + Behind);
            float y = it.Y - it.Line.Height / 2 + 0.5f;
            return MobSight.IsClear(world, it.X, y, x, y) ? new Body(x, y, 0.5f, 0.5f) : (Body?)null;
        }
    }
}
