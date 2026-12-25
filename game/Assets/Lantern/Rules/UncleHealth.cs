using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What can be pulled out of him, in this order. The numbers will be sent: never change one.</summary>
    public enum UncleThing : byte
    {
        None = 0,
        HayCart = 1,
        Boat = 2,
        AppleTree = 3
    }

    public enum UncleNews
    {
        None,
        /// <summary>The bulge is gone, and what was in it will come again.</summary>
        SuckedIn,
        /// <summary>LastOut is out of him, and he is smaller.</summary>
        CameOut,
        Beaten
    }

    /// <summary>
    /// The Host's: his health, whether he is one or three, and what of the village is still inside him. At each quarter a
    /// thing bulges out of his side, and a thread can pull it out.
    /// </summary>
    public sealed class UncleHealth
    {
        private int back;
        // By the number of the body: what it has, and the most it can have.
        private readonly Dictionary<int, int> left = new Dictionary<int, int>(), most = new Dictionary<int, int>();
        // How many quarters he has lost, though he may have got some health back.
        private int marks;
        private int? holder;
        private bool isBulging, isWave, isAlone, hadHealthBack;
        // The first: until the next bulge comes, and until this one is sucked in. pulled: from 0 to 1.
        private float waits, staysFor, pulled, doubleFor;
        private int threads, hits;

        /// <summary>players: how many are in the fight when he wakes: BossFight.Players.</summary>
        public UncleHealth(int players)
        {
            IsFor(players);
            Is(new[] { Full });
        }

        private void IsFor(int players)
        {
            Full = Boss.HealthFor(Uncle.Health, players);
            back = Boss.HealthFor(Uncle.SucksBack, players);
        }

        public int Full { get; private set; }
        public int Health => left.Values.Sum();

        /// <summary>From here on he bites his own holes, also if he has got some health back.</summary>
        public bool IsBelowHalf => marks >= 2;

        /// <summary>His bodies that are left: 0, or as three little ones up to 0, 1 and 2.</summary>
        public IReadOnlyCollection<int> Bodies => left.Keys;

        public int HealthOf(int body) => left.TryGetValue(body, out int health) ? health : 0;

        /// <summary>
        /// A friend has come into the fight: his health is for so many now, and he keeps his share of it. It never shrinks,
        /// and a quarter that he has lost stays lost.
        /// </summary>
        public void Grows(int players)
        {
            int before = Full;
            if (Boss.HealthFor(Uncle.Health, players) <= before)
                return;
            IsFor(players);
            foreach (int body in left.Keys.ToList())
            {
                left[body] = BossFight.Grown(left[body], before, Full);
                most[body] = BossFight.Grown(most[body], before, Full);
            }
        }

        /// <summary>What is still in him, in the order in which it comes. When he is beaten all of it falls out.</summary>
        public IEnumerable<UncleThing> Inside => Enumerable.Range(ThingsOut + 1, Uncle.Things - ThingsOut).Select(number => (UncleThing)number);

        /// <summary>How many things are out of him: which Uncle.Hill he is, and which Uncle.HopSpeed.</summary>
        public int ThingsOut { get; private set; }
        public UncleThing LastOut => (UncleThing)ThingsOut;

        /// <summary>What bulges out of him now, and of which body. A wave has no bulge.</summary>
        public UncleThing Bulge => isBulging && !isWave && holder != null ? LastOut + 1 : UncleThing.None;
        public int BulgesOutOf => holder ?? 0;

        /// <summary>How far it is out: from 0 to 1.</summary>
        public float Pulled => pulled;

        /// <summary>How long he sets after this wave: longer once somebody has held a thread on the bulge.</summary>
        public float Sets { get; private set; } = Uncle.Sets;

        /// <summary>
        /// He pours himself out: every thread on the bulge lets go. If he was three, he is one again.
        /// </summary>
        public void Pours()
        {
            isWave = true;
            threads = 0;
            pulled = 0;
            Sets = Uncle.Sets;
            RunsTogether();
        }

        /// <summary>The wave stops, and he begins to set.</summary>
        public void Stops() => isWave = false;

        /// <summary>He climbs out as three little ones, each with a third of the health that is left.</summary>
        public void ComesOutAsThree()
        {
            int health = Health;
            Is(Enumerable.Range(0, Uncle.LittleOnes).Select(body => (health + Uncle.LittleOnes - 1 - body) / Uncle.LittleOnes));
        }

        /// <summary>Those that are left run together.</summary>
        public void RunsTogether() => Is(new[] { Health });

        private void Is(IEnumerable<int> healths)
        {
            List<int> each = healths.ToList();
            left.Clear();
            most.Clear();
            for (int body = 0; body < each.Count; body++)
                if (each[body] > 0)
                    left[body] = each[body];
            foreach (KeyValuePair<int, int> body in left)
                most[body.Key] = each.Count == 1 ? Full : body.Value;
            holder = TheOnly();
        }

        // Nobody has to choose between one.
        private int? TheOnly() => left.Count == 1 ? left.Keys.First() : (int?)null;

        /// <summary>
        /// In every step. shape: how he stands there now. held: how many threads are on the bulge. bodies: where each of his
        /// is. players: all who are in the fight.
        /// </summary>
        public UncleNews Passes(float seconds, UncleShape shape, int held, IReadOnlyDictionary<int, float> bodies, IEnumerable<BossPlayer> players)
        {
            List<BossPlayer> standing = players.Where(player => !player.IsDown).ToList();
            isAlone = standing.Count == 1;
            doubleFor = Math.Max(0, doubleFor - seconds);
            if (isWave || Health == 0 || marks <= ThingsOut)
                return UncleNews.None;

            if (holder == null)
            {
                // Which of the three has it, is chosen by who stands nearest. Until somebody stands, all of it waits.
                if (standing.Count == 0)
                    return UncleNews.None;
                holder = UncleChooser.Nearest(bodies, standing).Body;
            }
            if (!isBulging)
            {
                waits -= seconds;
                if (waits > 0)
                    return UncleNews.None;
                isBulging = true;
                staysFor = Uncle.Bulges;
                return UncleNews.None;
            }

            threads = held;
            if (threads == 0)
            {
                pulled = 0;
                staysFor -= seconds;
                return staysFor > 0 ? UncleNews.None : SucksIn();
            }
            Sets = Uncle.SetsHeld;
            pulled += seconds / PullFor(shape);
            return pulled < 1 ? UncleNews.None : ComesOut();
        }

        /// <summary>
        /// A blow of a player, on one of his bodies or on the bulge there. Tell it after Passes of the same step.
        /// isFromInside: whoever strikes is inside him. However many reasons there are, it counts double and no more.
        /// </summary>
        public UncleNews Hurt(int body, int damage, bool isOnBulge, bool isFromInside = false)
        {
            if (!left.ContainsKey(body))
                return UncleNews.None;
            isOnBulge &= Bulge != UncleThing.None && body == holder;
            if (isFromInside)
                damage *= Uncle.BlowFromInside;
            else if (doubleFor > 0 || isOnBulge && threads > 0)
                damage *= Uncle.HeldBlow;
            left[body] -= damage;
            bool isGone = left[body] <= 0;
            if (isGone)
                left.Remove(body);
            if (Health == 0)
                return UncleNews.Beaten;

            while (marks < Uncle.Things && Health * (Uncle.Things + 1) <= Full * (Uncle.Things - marks))
                marks++;
            if (isOnBulge && isAlone)
                hits++;
            return isGone && body == holder || hits == Uncle.HitsOut ? ComesOut() : UncleNews.None;
        }

        private float PullFor(UncleShape shape) =>
            (isAlone ? Uncle.PullAlone : threads > 1 ? Uncle.PullByTwo : Uncle.Pull) / (shape == UncleShape.Tower ? Uncle.TowerFaster : 1);

        private UncleNews SucksIn()
        {
            isBulging = false;
            waits = Uncle.BulgesAgain;
            hits = 0;
            int body = holder.Value;
            if (!hadHealthBack)
                left[body] = Math.Min(most[body], left[body] + back);
            hadHealthBack = true;
            return UncleNews.SuckedIn;
        }

        private UncleNews ComesOut()
        {
            ThingsOut++;
            isBulging = hadHealthBack = false;
            waits = marks > ThingsOut ? Uncle.BulgesNext : 0;
            holder = TheOnly();
            threads = hits = 0;
            pulled = 0;
            if (isAlone)
                doubleFor = Uncle.DoubleAlone;
            return UncleNews.CameOut;
        }
    }
}
