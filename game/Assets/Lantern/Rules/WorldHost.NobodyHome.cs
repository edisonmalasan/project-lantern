using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Nobody Home (#93, docs/sandbox/ticket-nobody-home.md). The Host drives him by itself: nobody has to wake him.
    public sealed partial class WorldHost
    {
        // Null in a World without his house.
        private NobodyHouse home;
        private BossFight homeFight;
        // For each doorway, whether its shutter is down in the fight that is on.
        private readonly bool[] isShut = new bool[2];

        /// <summary>
        /// Whether no new Mob may appear with this body, because a house that fights keeps them out. Ask it beside
        /// MobSpawning.MayAppear. One that is inside already stays.
        /// </summary>
        public bool KeepsMobsOut(Body mob) => IsHomeFighting && home.Holds(mob);

        /// <summary>Those of these Spots where such a Mob may appear as far as KeepsMobsOut goes.</summary>
        public IReadOnlyList<Spot> LeftByTheHouse(Mob mob, IEnumerable<Spot> places) =>
            places.Where(at => !KeepsMobsOut(mob.BodyAt(at))).ToList();

        private bool IsHomeFighting => home != null && homeFight.Phase == BossPhase.Fighting;

        private void FindHome()
        {
            bool isWon = lasting.WasBeaten(NobodyHome.Number);
            home = NobodyHouse.Find(world, plan, isWon && !lasting.IsStillToLeave(NobodyHome.Number));
            if (home == null)
                return;
            homeFight = new BossFight(home.Holds, NobodyHome.HealsAfter);
            objects.Added += FurnitureAdded;
            objects.Removed += (it, kept) => FurnitureRemoved(it);
            homeChooser = new NobodyChooser(n => Rolls.Pick(n), NobodyMove.Slam, NobodyMove.Gust, NobodyMove.Cough, NobodyMove.Fetch);
            bool pending = lasting.IsStillToLeave(NobodyHome.Number);
            SetBoss(isWon ? new BossState(NobodyHome.Number, home.Whole, BossPhase.Beaten, clock, 1, 0, pending ? 1 : 0)
                : Whole(BossPhase.Waiting, 1));
            if (pending)
                BossKeeps(NobodyHome.Number, home.Whole);
        }

        private void StepHome()
        {
            if (home == null)
                return;
            if (lasting.WasBeaten(NobodyHome.Number))
            {
                if (lasting.IsStillToLeave(NobodyHome.Number))
                    SettleHome();
                return;
            }
            List<BossPlayer> players = guests.Where(one => one.Value.Who != null && one.Value.Seen != null)
                .Select(one => new BossPlayer(one.Key, one.Value.Seen.Value, !one.Value.Stands)).ToList();
            if (homeFight.Phase == BossPhase.Waiting)
            {
                // In the Dim; and at any hour once somebody has met him.
                if ((lasting.Clock.IsDim || lasting.HasMet(NobodyHome.Number))
                    && players.Any(player => !player.IsDown && home.Wakes(player.Body)) && homeFight.Begin(players))
                    HomeShuts();
            }
            else
                HomeGoesOn(homeFight.Look(clock, players));
            if (IsHomeFighting)
            {
                ShutWhatIsClear();
                StepFurniture();
                if (IsHomeFighting)
                    StepStove(players);
            }
        }

        private void HomeShuts()
        {
            lasting.Met(NobodyHome.Number);
            // Before the ground is remembered, or what is given back now would come back a second time after the fight.
            for (int side = 0; side < isShut.Length; side++)
                ClearOut(side);
            for (int side = 0; side < isShut.Length; side++)
            {
                isShut[side] = false;
                // The back wall and the air: all that goes back after the fight.
                BossFightsOn(NobodyHome.Number, home.Gaps[side]);
            }
            SetBoss(Whole(BossPhase.Fighting, homeFight.Players));
            BossFills(NobodyHome.Number, home.Inside);
            BeginsToAttack();
        }

        // With all of his health for so many.
        private BossState Whole(BossPhase phase, int players) => new BossState(NobodyHome.Number, home.Whole, phase, clock,
            players, Boss.HealthFor(NobodyHome.Health, players), 0);

        private void HomeGoesOn(BossNews news)
        {
            BossState now = BossNow(NobodyHome.Number).Value;
            if (news == BossNews.Joined)
                // The same share of the larger health.
                SetBoss(now.For(homeFight.Players).With(BossFight.Grown(now.Health, Boss.HealthFor(NobodyHome.Health, now.Players),
                    Boss.HealthFor(NobodyHome.Health, homeFight.Players)), 0));
            else if (news == BossNews.Healed || news == BossNews.CanBeWoken)
                SetBoss(Whole(BossPhase.Waiting, 1));
            else if (news == BossNews.Lost)
            {
                SetBoss(now.In(BossPhase.Lost, clock));
                StartAgain(guests.Keys.Where(homeFight.IsIn).ToList(), LampNearHome());
            }
        }

        // The lit lamp that is nearest to the house, and outside it: whoever woke inside would be shut in again at once.
        // No bed: null if there is no such lamp, and each wakes at their own.
        private Spot? LampNearHome()
        {
            float x = home.Whole.X + home.Whole.Width / 2f, y = home.Inside.Y;
            float Far(Spot at) => (at.X - x) * (at.X - x) + (at.Y - y) * (at.Y - y);
            return objects.All.Where(it => it.Kind != ObjectKind.Bed && !home.Whole.Contains(it.Spot) && LastLamps.Counts(world, it))
                .OrderBy(it => Far(it.Spot)).Select(it => (Spot?)it.Spot).FirstOrDefault();
        }

        // What players have put into a doorway comes back to them: each Block as a thing, and whatever stands there as
        // itself, a chest without what was in it. All of it lands on the floor inside, also what began outside the doorway.
        // The back wall stays.
        private void ClearOut(int side)
        {
            Spot inside = FloorInside(side);
            var changed = new HashSet<Chunk>();
            foreach (Spot spot in SpotsOf(home.Gaps[side]))
            {
                Block block = world[spot];
                if (block.IsPlaced)
                {
                    loose.Add(Item.Dug(block), inside);
                    world[spot] = block.Dug();
                    TellChanged(spot, null);
                    foreach (Drop drop in objects.LetGo(spot, loose))
                    {
                        loose.MoveTo(drop.Id, inside);
                        changed.Add(Chunk.Of(drop.Spot));
                    }
                }
                if (!(objects[spot] is WorldObject it) || it.IsOfTheWorld)
                    continue;
                ReturnHomeObject(it, inside);
                // A shutter is a Block and says nothing of objects. It belongs to the Chunk of its lowest left Spot,
                // which may not be that of the doorway.
                changed.Add(Chunk.Of(it.Spot));
            }
            foreach (Chunk chunk in changed)
                TellObjects(chunk);
        }

        private void ReturnHomeObject(WorldObject it, Spot inside)
        {
            for (int place = 0; it.Chest != null && place < Chest.Places; place++)
                if (!it.Chest[place].IsNothing)
                {
                    loose.Add(it.Chest[place], inside);
                    it.Chest.Put(place, default);
                }
            it.Chest?.TakeAway();
            foreach (Drop drop in objects.Fall(it, loose))
                loose.MoveTo(drop.Id, inside);
        }

        private static IEnumerable<Spot> SpotsOf(Area area)
        {
            for (int x = area.X; x <= area.Right; x++)
                for (int y = area.Y; y <= area.Top; y++)
                    yield return new Spot(x, y);
        }

        // The nearest free Spot inside, from that doorway: on the floor, or on the lowest row above that has room. If
        // somebody has filled it all, the floor beside the doorway.
        private Spot FloorInside(int side)
        {
            Spot InColumn(int i, int row) => new Spot(side == 0 ? home.Inside.X + i : home.Inside.Right - i, home.Inside.Y + row);
            for (int row = 0; row < home.Inside.Height; row++)
                for (int i = 0; i < home.Inside.Width; i++)
                    if (!world[InColumn(i, row)].IsSolid)
                        return InColumn(i, row);
            return InColumn(0, 0);
        }

        // Whatever lies where the shutter comes down is moved in front of it, onto the floor inside, and not buried.
        private void MoveOutOfTheWay(int side)
        {
            Area gap = home.Gaps[side];
            foreach (int id in loose.Ids.Where(id => gap.Contains(loose.At(id))).ToList())
                loose.MoveTo(id, FloorInside(side));
        }

        // Each doorway by itself, as soon as nobody is in it.
        private void ShutWhatIsClear()
        {
            List<Body> bodies = Everybody().Where(guest => guest.Stands && guest.Seen != null).Select(guest => guest.Seen.Value)
                .Concat(Mobs).ToList();
            for (int side = 0; side < isShut.Length; side++)
            {
                Area gap = home.Gaps[side];
                if (isShut[side] || bodies.Any(body => NobodyHouse.IsInTheWayOf(body, gap)))
                    continue;
                SendResidentsHome(NobodyHome.Number, gap);
                isShut[side] = true;
                MoveOutOfTheWay(side);
                foreach (Spot spot in SpotsOf(gap))
                {
                    // Ground for a while, so without the placed mark: it gives nothing when it goes again.
                    world[spot] = new Block(BlockKind.Frame).InFrontOf(world[spot]);
                    Changed(spot);
                }
            }
        }

        // Nobody lives in his house before he is beaten and it has sat down for good. BossKeeps is not for that: until then players
        // may furnish it. Whoever lets it sit down calls rooms.AllChanged and sets checkWay.
        private bool IsStillHis(Spot spot) => home != null && home.Whole.Contains(spot)
            && (!lasting.WasBeaten(NobodyHome.Number) || lasting.IsStillToLeave(NobodyHome.Number));

        // The doorways, from the closing step on, and after the fight until their ground is back: what was built there
        // before that would be torn down again, also in a doorway that never shut.
        private bool IsKeptByHome(Spot spot) => home != null && home.Gaps.Any(gap => gap.Contains(spot))
            && (IsHomeFighting || lasting.Grounds.TryGetValue(NobodyHome.Number, out BossGround ground) && ground.IsLent(spot));
    }
}
