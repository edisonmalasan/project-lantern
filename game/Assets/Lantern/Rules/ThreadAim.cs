namespace Lantern.Rules
{
    /// <summary>Which Block the thread takes: docs/sandbox/world.md, "Which Block it takes". Not written yet.</summary>
    public static class ThreadAim
    {
        public static ThreadChoice Choose(World world, float x, float y, float aimX, float aimY, bool pointed,
            int facing, ThreadTuning tuning, ThreadHold? held) => default;

        public static ThreadHold? Holds(World world, Spot spot, CellSide side) => null;

        public static bool HookWins(float hook, bool hookIsChosen, float block, bool blockIsChosen, ThreadTuning tuning) =>
            false;
    }
}
