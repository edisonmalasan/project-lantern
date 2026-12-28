using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // How the players are: health, Light and healing. Each PC says itself when its own player was hit.
    public sealed partial class WorldHost
    {
        // News of a hit may be so late, or so far ahead, in seconds, after the attack is over: a Downpipe's water flies on for 2.
        private const double HurtsBehind = 3, HurtsAhead = 0.1;

        // Of each character that was here since the World was opened: leaving is no way to heal. In no file.
        private readonly Dictionary<Guid, Vitals> lives = new Dictionary<Guid, Vitals>();

        // The attacks that can have hurt somebody a moment ago: whose, the only one a bee is after, when it was last under way,
        // and what a ball takes.
        private readonly Dictionary<HurtBy, (Mob Mob, int? Only, double Last, int Takes)> dangers =
            new Dictionary<HurtBy, (Mob, int?, double, int)>();

        /// <summary>What this hit of a boss takes. The boss's own code says so.</summary>
        public Func<HurtBy, int> BossHurts { get; set; } = by => 0;

        /// <summary>How this player is. Null if they are not here.</summary>
        public LifeNow? LifeOf(int player) => guests.TryGetValue(player, out Guest guest) && guest.Life != null ? NowOf(guest) : (LifeNow?)null;

        private const double CoatAfterSeconds = 20;

        /// <summary>
        /// The Host hurts this player by itself, such as when the time in a Snare is up. False if it does nothing, because
        /// they have fallen or nothing hurts them yet. damage: before Armour.
        /// </summary>
        public bool Hurt(int player, int damage, HurtFrom from)
        {
            if (!guests.TryGetValue(player, out Guest guest) || guest.Life == null)
                return false;
            damage = AfterArmour(guest, damage, from);
            damage = WithCoat(guest, damage, clock);
            if (!guest.Life.Hurt(damage, clock))
                return false;
            if (guest.CoatSince.HasValue)
                guest.CoatSince = clock;
            // A heal that they began before they heard of it does not count.
            TendDrops(guest, clear: true);
            guest.HurtsByHost++;
            StopsHelping(player);
            StopWaking(player, guest);
            TellHurt(guest, HurtBy.Host, damage);
            FallsWithoutHealth(player, guest);
            TellLives();
            return true;
        }

        /// <summary>This player finds Light, or it is taken from them. How much it was.</summary>
        public int GiveLight(int player, int many)
        {
            if (!guests.TryGetValue(player, out Guest guest) || guest.Life == null || guest.Life.State != LifeState.Stands)
                return 0;
            int light = guest.Life.AddLight(many);
            TellLives();
            return light;
        }

        /// <summary>This player eats something that gives so much health. How much it was: nothing for whoever has fallen.</summary>
        public int GiveHealth(int player, int many)
        {
            if (!guests.TryGetValue(player, out Guest guest) || guest.Life == null)
                return 0;
            int health = guest.Life.AddHealth(many);
            TellLives();
            return health;
        }

        // ---- What they ask for

        private void BeHit(Asked asked, HurtBy by, double struck)
        {
            Vitals life = asked.Guest.Life;
            int damage = asked.IsTooFast ? 0 : AcceptHit(by, asked, struck);
            // A pin's damage has the Armour in it already. A cactus never takes the last of your health.
            damage = AfterArmour(asked.Guest, damage, by.Of == HurtOf.Trap ? HurtFrom.NoArmourHelps
                : by.Of == HurtOf.Boss ? HurtFrom.Boss : HurtFrom.Mob);
            if (by.Of == HurtOf.Cactus)
                damage = life.Health > 1 ? Math.Min(damage, life.Health - 1) : 0;
            damage = WithCoat(asked.Guest, damage, clock);
            // Also if it takes nothing: their own PC has ended their heal.
            bool hurts = life.Hurt(damage, clock, Math.Min(clock, struck));
            if (hurts)
            {
                if (asked.Guest.CoatSince.HasValue)
                    asked.Guest.CoatSince = clock;
                if (by.Of == HurtOf.Trap)
                {
                    traps.Hits(by.Number, by.Which, by.Part, asked.Guest.Who.Id, struck);
                    TellTraps();
                }
                if (letters.TryGetValue(by.Whole, out LetterThrow thrown) && thrown.Free(by.LetterShot))
                {
                    thrown.Decide(by.LetterShot, LetterEnd.Hurt, clock, asked.Player);
                    TellOthers(asked.Guest, ShotRemoved(by.Whole, by.LetterShot));
                }
                TendDrops(asked.Guest, clear: true);
                StopsHelping(asked.Player);
                StopWaking(asked.Player, asked.Guest);
            }
            // Their own PC has put them out.
            else if (asked.Guest.LitDrops > 0)
                TellDrops(asked.Guest);
            // It is over, also if nothing hurts them yet. It stings only whom it is after, and nobody who has fallen.
            if (by.Of == HurtOf.Bee && !asked.IsTooFast && life.State == LifeState.Stands
                && beesOut.TryGetValue(by.Number, out Bee bee) && bee.Player == asked.Player)
                BeeStung(by.Number);
            TellHurt(asked.Guest, by, hurts ? damage : 0);
            FallsWithoutHealth(asked.Player, asked.Guest);
            TellLives();
        }

        private static int WithCoat(Guest guest, int damage, double now) =>
            damage > 0 && guest.CoatSince is double since && now - since >= CoatAfterSeconds - 1e-6
                ? (damage + 1) / 2
                : damage;

        private void KeepCoat(Guest guest)
        {
            if (!guest.Stands || !guest.Who.Bag.IsWearing(ItemKind.OneMoreCoat))
                guest.CoatSince = null;
            else if (guest.CoatSince == null)
                guest.CoatSince = clock;
        }

        // What they wear now counts, not what they wore when it hit them.
        private static int AfterArmour(Guest guest, int damage, HurtFrom from) => from == HurtFrom.NoArmourHelps
            ? damage
            : Armour.Leaves(damage, guest.Who.Bag.ArmourPoints, guest.Life.Most, from == HurtFrom.Boss);

        /// <summary>This player fell. How is in LifeOf.</summary>
        public event Action<int> Fell;

        private void FallsWithoutHealth(int player, Guest guest)
        {
            if (guest.Life.Health > 0 || guest.Life.State != LifeState.Stands)
                return;
            guest.CoatSince = null;
            guest.Fight = guest.Seen is Body there ? FightAt(there) : null;
            guest.Life.Falls(guest.Seen is Body fallen && Falling.BecomesGhost(fallen, StandingFriendsOf(player, fallen)), clock);
            Weapons.Marks.Falls(player);
            if (Weapons.Helpers.Of(player)?.Nose != null)
                Weapons.Helpers.Remove(player);
            RemoveConker(player);
            EndBoots(player);
            LetGoOfTakenBy(player);
            RemoveBonesOf(player);
            RemoveLinesOf(player);
            Weapons.Stings.Forget(player);
            LeaveCamels(player);
            EndThreads(player);
            EndSnaresOn(player, SnareEnd.Over);
            Fell?.Invoke(player);
        }

        private IEnumerable<StandingFriend> StandingFriendsOf(int player, Body body) => guests
            .Where(one => one.Key != player && one.Value.Stands && one.Value.Seen != null)
            .Select(one => new StandingFriend(one.Value.Seen.Value, FightAt(body) is int fight && FightAt(one.Value.Seen.Value) == fight));

        // The boss who fights in whose place this body is.
        private int? FightAt(Body body)
        {
            var middle = new Spot((int)Math.Floor(body.X), (int)Math.Floor(body.Y));
            foreach (KeyValuePair<int, BossThere> one in bosses)
                if (one.Value.Now.Phase == BossPhase.Fighting && one.Value.Now.Place.Contains(middle))
                    return one.Key;
            return null;
        }

        // 0 if there was no such attack a moment ago, or not on this player.
        private int AcceptHit(HurtBy by, Asked asked, double struck)
        {
            // A trap keeps its own count of whom its pins have hit; a cactus checks where it stands and where they are.
            if (by.Of == HurtOf.Trap)
                return PinTakes(by, asked, struck);
            if (by.Of == HurtOf.Cactus)
                return CactusTakes(by, asked, struck);
            KeepDangers();
            int player = asked.Player;
            if (!dangers.TryGetValue(by.Whole, out (Mob Mob, int? Only, double Last, int Takes) danger) || (danger.Only ?? player) != player)
                return 0;
            // A letter must belong to this throw. Count the throw once for this player, but tell them which letter hit.
            bool letter = by.Of == HurtOf.Mob && danger.Mob.Kind == MobKind.LostPostman;
            if (letter && !LostPostman.HasLetter(by.LetterShot))
                return 0;
            if (letter && (!letters.TryGetValue(by.Whole, out LetterThrow thrown) || struck < by.Which
                || clock - struck > HurtsBehind || !thrown.CanHurt(by.LetterShot, struck)))
                return 0;
            if (!asked.Guest.HurtBefore.Add(letter ? by.Whole : by) || IsInside(asked.Player, struck))
                return 0;
            return DamageOf(by, danger, letter);
        }

        private int CactusTakes(HurtBy by, Asked asked, double struck)
        {
            if (IsInside(asked.Player, struck))
                return 0;
            // Whether they still stand is asked by Vitals.Hurt.
            if (asked.IsFarFromThere || !(struck <= clock + HurtsAhead && clock - struck <= HurtsBehind))
                return 0;
            if (by.Part != 0 || !(by.Which >= 0 && by.Which <= int.MaxValue) || Math.Floor(by.Which) != by.Which)
                return 0;
            var spot = new Spot(by.Number, (int)by.Which);
            return world.Contains(spot) && objects[spot] is WorldObject it && it.Kind == ObjectKind.Cactus
                && it.Spot == spot && Cactus.Overlaps(asked.There, it.Spot, it.Height)
                ? Cactus.Damage
                : 0;
        }

        private int DamageOf(HurtBy by, (Mob Mob, int? Only, double Last, int Takes) danger, bool letter)
        {
            return by.Of switch
            {
                HurtOf.Mob when letter => danger.Mob.Hit,
                HurtOf.Mob => by.Part == 1 ? danger.Mob.HeavyHit : by.Part == 0 ? danger.Mob.Hit : 0,
                // Nobody Home is the Host's own: KeepDangers says what each of his attacks takes. Each hits once, whatever part is
                // named.
                HurtOf.Boss when by.Number == NobodyHome.Number && home != null => by.Part == 0 ? danger.Takes : 0,
                HurtOf.Boss => BossHurts(by),
                HurtOf.Bee => Bee.Hurt,
                HurtOf.Ball => by.Part == 0 ? danger.Takes : 0,
                _ => 0
            };
        }

        private void Heal(Asked asked, int hurtsHeard)
        {
            if (!asked.IsTooFast && hurtsHeard == asked.Guest.HurtsByHost && asked.Guest.Life.StartHeal(clock, Armour.HealCosts(asked.Bag, objects, asked.Seen)))
            {
                StopWaking(asked.Player, asked.Guest);
                TellLives();
            }
            else
                // Their PC shows one already.
                asked.Guest.Send(AboutLife(asked.Player, asked.Guest));
        }

        private void StopHeal(Asked asked)
        {
            asked.Guest.Life.StopHeal(clock);
            TellLives();
        }

        // ---- What can hurt

        private void MobStrikes(int mob)
        {
            MobState it = MobsThere[mob];
            if (it.Act == MobAct.Strikes || it.Act == MobAct.Slides || it.Act == MobAct.Hops)
            {
                HurtBy by = HurtBy.Mob(mob, it);
                dangers[by] = (it.Line, null, clock, 0);
                if (it.Kind == MobKind.LostPostman && it.Act == MobAct.Strikes && !letters.ContainsKey(by))
                    letters.Add(by, new LetterThrow(it, IsNightRunning));
            }
        }

        private void KeepDangers()
        {
            foreach (int mob in MobsThere.Ids)
                MobStrikes(mob);
            foreach (KeyValuePair<int, BossThere> one in bosses)
                if (one.Value.Attack is BossAttack attack)
                    dangers[HurtBy.Boss(one.Key, attack.Number)] = (null, null, clock, 0);
            if (home != null && bosses[NobodyHome.Number].Attack is BossAttack his)
                dangers[HurtBy.Boss(NobodyHome.Number, his.Number)] = (null, null, clock,
                    (NobodyMove)his.Move switch
                    {
                        NobodyMove.Gust => NobodyHome.GustDamage,
                        NobodyMove.Cough => NobodyHome.CoughDamage,
                        NobodyMove.Fetch => NobodyHome.FetchDamage,
                        NobodyMove.Calm or NobodyMove.Tilt => 0,
                        _ => NobodyHome.SlamDamage
                    });
            foreach (KeyValuePair<int, Bee> one in beesOut)
                dangers[HurtBy.Bee(one.Key)] = (null, one.Value.Player, clock, 0);
            foreach (KeyValuePair<int, (int Mob, float AimX, float AimY, SnowBall Ball)> one in balls)
                if (clock < one.Value.Ball.Falls)
                    BallHurts(one.Key, one.Value.Ball);
            foreach (HurtBy old in dangers.Where(one => one.Value.Last < clock - HurtsBehind).Select(one => one.Key).ToList())
            {
                // A throw can still be flying when the Postman starts walking. Keep its hit history together.
                if (letters.TryGetValue(old, out LetterThrow thrown) && clock <= thrown.Closes + HurtsBehind)
                    continue;
                letters.Remove(old);
                dangers.Remove(old);
            }
        }

        private void LetThemLive()
        {
            KeepDangers();
            foreach (Guest guest in Everybody())
            {
                guest.Life.Tend(clock);
                guest.Life.Grow(guest.Who.Finds.Health);
                guest.HurtBefore.RemoveWhere(by => !dangers.ContainsKey(by.Whole));
            }
            TellLives();
        }

        // ---- Coming and going

        // Everybody hears of them, and they of everybody.
        private void ComesToLife(Guest guest)
        {
            if (!lives.TryGetValue(guest.Who.Id, out Vitals life))
                lives.Add(guest.Who.Id, life = new Vitals(guest.Who.Finds.Health));
            guest.Life = life;
            life.PaidHeal = () =>
            {
                if (guest.Who.Bag.IsWearing(ItemKind.SpareFuse))
                    guest.FuseUntil = clock + 5;
            };
            ShowsFace(guest);
            foreach (KeyValuePair<int, Guest> one in guests)
                if (one.Value != guest && one.Value.Life != null)
                {
                    guest.Send(AboutLife(one.Key, one.Value));
                    var state = FeetAndLightOf(one.Value);
                    if (state.Silent || state.Until > 0)
                        guest.Send(AboutFeet(one.Key, state));
                }
            TellLives();
            TellWornTo(guest);
            TellWorn();
        }

        private void LeavesLife(int player, Guest guest)
        {
            guest.Life.PaidHeal = null;
            guest.Life.StopHeal(clock);
            // Nobody waits for them. When they come back they wake, but not sooner than if they had stayed.
            guest.Life.GoesToItsLamp(clock);
            TellEverybody(Messages.Write(MessageKind.LifeGone, writer => writer.Write(player)));
        }

        // ---- Telling

        // Of whom anything has changed.
        private void TellLives()
        {
            foreach (KeyValuePair<int, Guest> one in guests.ToList())
            {
                if (one.Value.Life == null)
                    continue;
                var now = NowOf(one.Value);
                if (now.Equals(one.Value.LifeTold))
                    continue;
                one.Value.LifeTold = now;
                TellEverybody(AboutLife(one.Key, one.Value));
                TellFeet(one.Key, one.Value);
            }
        }

        private static LifeNow NowOf(Guest guest) => new LifeNow(guest.Life.State, guest.Life.Health, guest.Life.Most, guest.Life.Light,
            guest.Life.Since, guest.Life.HealsAt, guest.PassesAt, guest.Rescue, guest.Life.DrinksAgainAt, guest.LastCast);

        private static byte[] AboutLife(int player, Guest guest) => Messages.Write(MessageKind.Life, writer =>
        {
            writer.Write(player);
            Messages.Write(writer, NowOf(guest));
        });

        private void TellHurt(Guest guest, HurtBy by, int damage)
        {
            if (damage > 0 && Shut(guest, guest.Life.Health == 0 ? ShopClosed.Fell : ShopClosed.Hit))
                TellCounter(guest);
            guest.Send(Messages.Write(MessageKind.Hurt, writer =>
            {
                Messages.Write(writer, by);
                writer.Write(damage);
            }));
        }
    }
}
