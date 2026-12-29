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
        // The sliding set: its part number in this fight, the column it rests in and the way it goes next.
        private byte setPart;
        private float setLeft;
        private bool isSetGoingRight;

        private void BeginsToAttack()
        {
            homeChooser.Begin();
            homeStrike = null;
            openStove = 0;
            homeNextAttack = clock + Boss.FirstAttack;
            setLeft = 0;
            isSetGoingRight = true;
            setPart = 0;
            seats.Clear();
            fetched.Clear();
            fetchStep = 0;
            ClearFurniture();
            setPart = NextPart();
            BeginFurniture();
            TellHomeParts();
        }

        private void StepStove(IReadOnlyList<BossPlayer> players)
        {
            if (IsCalm)
            {
                if (clock >= homeNextAttack)
                {
                    EndCalm();
                    EndAttack(bosses[NobodyHome.Number]);
                    TellHomeParts();
                    RestAfterOrder();
                }
            }
            else if (homeStrike != null)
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
            BossAttack attack = BossAttacks(NobodyHome.Number, (int)move, target, clock, home.Stove.X,
                move switch
                {
                    NobodyMove.Gust => NobodyOrders.Gust(setLeft, isSetGoingRight),
                    NobodyMove.Cough => NobodyOrders.Cough(),
                    NobodyMove.Fetch => FetchOrder(target, inside, now.Players >= 3),
                    _ => NobodyOrders.Slam(setLeft)
                });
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
            float open = homeStrike is NobodyCough ? NobodyHome.OpenAfterCough : NobodyHome.OpenAfterSlam;
            if (homeStrike is NobodyGust gust)
            {
                // It rests at the other end, and goes back from there.
                setLeft = gust.ToTheRight ? NobodyHouse.SetFurthest : 0;
                isSetGoingRight = !gust.ToTheRight;
                open = NobodyHome.OpenAfterGust;
            }
            else if (homeStrike is NobodyFetch fetch)
            {
                Land(fetch);
                open = NobodyHome.OpenAfterFetch;
            }
            homeStrike = null;
            OpensTheStove(open);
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
            foreach (Chunk chunk in objects.LetGo(spot, loose).Select(drop => Chunk.Of(drop.Spot)).Distinct())
                TellObjects(chunk);
        }

        private void OpensTheStove(float seconds)
        {
            openStove = NextPart();
            stoveShuts = clock + seconds;
            isStoveHeld = false;
            TellHomeParts();
            SeeBossPart(NobodyHome.Number, openStove, home.Stove, holdsThread: true);
        }

        // Keep all live numbers distinct, also after wrapping past 255.
        private byte NextPart()
        {
            do
                lastStove = NobodyHouse.NextPart(lastStove, setPart);
            while (lastStove == openStove || furnitureSigns.Any(part => part.Number == lastStove)
                || seats.Any(part => part.Number == lastStove)
                || fetched.Any(piece => piece.Prop.Number == lastStove));
            return lastStove;
        }

        // The set, where it rests, and the stove while it is open. Nothing ever hits the set: the Host has no body for it.
        private void TellHomeParts()
        {
            Body set = home.Set(setLeft), door = home.Stove;
            var parts = new List<BossPart> { new BossPart((byte)NobodyPart.Set, setPart, 0, set.X, set.Y) };
            if (openStove != 0)
                parts.Add(new BossPart((byte)NobodyPart.Door, openStove, 0, door.X, door.Y));
            foreach (BossPart sign in furnitureSigns)
                if (sign.Number != 0)
                    parts.Add(sign);
            parts.AddRange(fetched.Select(piece => piece.Prop));
            parts.AddRange(seats);
            SetBossParts(NobodyHome.Number, parts);
            foreach (HomePiece piece in fetched)
            {
                bool safe = HasTurn(piece) || piece.Tipped;
                Body? body = safe ? (Body?)null : new Body(piece.Middle, piece.Floor + 1, 2, 2);
                SeeBossPart(NobodyHome.Number, piece.Prop.Number, body);
            }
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
            TellHomeParts();
            RestAfterOrder();
        }

        private void RestAfterOrder()
        {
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
            else if (homeFight.Beat() && lasting.IsBeaten(NobodyHome.Number))
            {
                var newlyOwed = new HashSet<int>();
                GivePrize(NobodyHome.Prize, guests.Keys.Where(homeFight.IsIn), Rolls, newlyOwed);
                BossKeeps(NobodyHome.Number, home.Whole);
                SetBoss(now.With(0, 1).In(BossPhase.Beaten, clock), newlyOwed);
                HouseChanged?.Invoke();
            }
            return took;
        }

        private bool IsHome(HitTarget target) => home != null && target.Number == NobodyHome.Number;
    }
}
