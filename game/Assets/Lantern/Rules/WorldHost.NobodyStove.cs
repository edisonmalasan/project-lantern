using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Nobody Home's attacks and his stove (#93, docs/sandbox/ticket-nobody-home.md, section 2). One after another: he waits,
    // attacks, stands open and rests.
    public sealed partial class WorldHost
    {
        private NobodyChooser homeChooser;
        // The attack that is on, or null; when it began, and up to when it has broken what it breaks.
        private BossStrike homeStrike;
        private double homeStrikeBegan, homeNextAttack;
        private float homeBrokenTill;
        // The part number of the open stove, or 0. Each opening takes the next one, also in the next fight.
        private byte openStove, lastStove;
        private double stoveShuts;
        private bool isStoveHeld;

        private void BeginsToAttack()
        {
            homeChooser.Begin();
            homeStrike = null;
            openStove = 0;
            homeNextAttack = clock + Boss.FirstAttack;
        }

        private void StepStove(IReadOnlyList<BossPlayer> players)
        {
            if (homeStrike != null)
                StrikeGoesOn();
            else if (openStove != 0)
                StoveStandsOpen();
            else if (clock >= homeNextAttack)
                Attacks(players);
        }

        private void Attacks(IReadOnlyList<BossPlayer> players)
        {
            BossState now = BossNow(NobodyHome.Number).Value;
            int[] inside = players.Where(player => !player.IsDown && home.Holds(player.Body)).Select(player => player.Id).ToArray();
            var next = homeChooser.Next(IsBelowHalf(now), inside);
            if (next == null)
                return;
            (NobodyMove move, int target) = next.Value;
            // The set does not slide yet: it stands at the left.
            BossAttack attack = BossAttacks(NobodyHome.Number, (int)move, target, clock, home.Stove.X, NobodyOrders.Slam(0));
            homeStrike = NobodyOrders.Strike(attack, home);
            homeStrikeBegan = clock;
            homeBrokenTill = 0;
        }

        private void StrikeGoesOn()
        {
            float time = (float)(clock - homeStrikeBegan);
            foreach (Spot spot in homeStrike.Shattered(world, homeBrokenTill, time))
                Shatter(spot);
            homeBrokenTill = time;
            if (time < homeStrike.Length)
                return;
            homeStrike = null;
            OpensTheStove(NobodyHome.OpenAfterSlam);
        }

        // What a player placed there falls as a thing, and what stood on it with it. What carries a chest stays, as under a
        // spade: a chest does not fall.
        private void Shatter(Spot spot)
        {
            if (objects.IsProtected(spot))
                return;
            Block block = world[spot];
            loose.Add(Item.Dug(block), spot);
            world[spot] = block.Dug();
            Changed(spot);
            foreach (Drop drop in objects.LetGo(spot, loose))
                TellObjects(Chunk.Of(drop.Spot));
        }

        private void OpensTheStove(float seconds)
        {
            openStove = lastStove = (byte)(lastStove % byte.MaxValue + 1);
            stoveShuts = clock + seconds;
            isStoveHeld = false;
            Body door = home.Stove;
            SetBossParts(NobodyHome.Number, new[] { new BossPart((byte)NobodyPart.Door, openStove, 0, door.X, door.Y) });
            SeeBossPart(NobodyHome.Number, openStove, door, holdsThread: true);
        }

        // A thread on it holds it open longer, once; then it shuts when the last lets go.
        private void StoveStandsOpen()
        {
            bool isHeld = HoldersOf(ThreadEnd.OnBossPart(NobodyHome.Number, openStove)).Any();
            if (clock >= stoveShuts && isHeld && !isStoveHeld)
            {
                isStoveHeld = true;
                stoveShuts += NobodyHome.HeldOpen;
            }
            else if (clock >= stoveShuts || isStoveHeld && !isHeld)
                ShutsTheStove();
        }

        private void ShutsTheStove()
        {
            openStove = 0;
            SetBossParts(NobodyHome.Number, new BossPart[0]);
            BossState now = BossNow(NobodyHome.Number).Value;
            homeNextAttack = clock + (IsBelowHalf(now) ? Boss.RestBelowHalf : Boss.Rest);
        }

        private static bool IsBelowHalf(BossState now) => now.Health * 2 < Boss.HealthFor(NobodyHome.Health, now.Players);

        // What a blow or a flame on the stove takes. Gives what it did.
        private int HurtsHome(int damage)
        {
            if (!IsHomeFighting)
                return 0;
            BossState now = BossNow(NobodyHome.Number).Value;
            int took = damage < now.Health ? damage : now.Health;
            if (took < now.Health)
                SetBoss(now.With(now.Health - took, 0));
            else
            {
                homeFight.Beat();
                lasting.IsBeaten(NobodyHome.Number);
                // What a win gives and leaves comes with slices 7 and 8. The shutters go back with the ground.
                SetBoss(now.With(0, 0).In(BossPhase.Beaten, clock));
            }
            return took;
        }

        private bool IsHome(HitTarget target) => home != null && target.Number == NobodyHome.Number;
    }
}
