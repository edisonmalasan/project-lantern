using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // What the player does with weapons, and what the Host says of everybody's. Their own PC shows a use at once.
    public sealed partial class WorldGuest
    {
        /// <summary>So many hits go in one message at most.</summary>
        internal const int MostHits = 32;

        // The first hit after a quiet moment goes at once. Those of the next moment, in seconds, go together.
        private const double HitsEvery = 0.1;

        private readonly Dictionary<int, (int Use, Body Body, bool Right, double At)> pondHeads =
            new Dictionary<int, (int, Body, bool, double)>();

        /// <summary>Rolling Pond heads by player, with the Host time of the last position.</summary>
        public IReadOnlyDictionary<int, (int Use, Body Body, bool Right, double At)> PondHeads => pondHeads;

        private bool dropHand;
        private int dropChange;

        /// <summary>Extra lights round the hand. Give this to TenDrops.Aim at the throw.</summary>
        public int LitDrops { get; private set; }

        /// <summary>Tell the Host when Ten Drops comes into or leaves the hand, even without a swing.</summary>
        public void ReadyDrops(bool ready, Body player)
        {
            if (!IsIn || ready == dropHand)
                return;
            dropHand = ready;
            LitDrops = 0;
            dropChange = NextNumber();
            Send(MessageKind.DropHand, dropChange, player, writer => writer.Write(ready));
        }

        private readonly List<WeaponHit> hits = new List<WeaponHit>();
        private double hitsAgainFrom = double.NegativeInfinity;

        private readonly Dictionary<int, LittleState> uncles = new Dictionary<int, LittleState>();

        /// <summary>The Little Uncles who are out, by their player.</summary>
        public IReadOnlyDictionary<int, LittleState> Uncles => uncles;

        private readonly Dictionary<int, HelperState> helpers = new Dictionary<int, HelperState>();
        private HelperState[] helpersOut = Array.Empty<HelperState>();

        /// <summary>
        /// The Helpers that walk, by their player. Where they are comes ten times a second while they move, and all else at
        /// once.
        /// </summary>
        public IReadOnlyDictionary<int, HelperState> Helpers => helpers;

        /// <summary>All that are out, to draw them: of Button Mice each of the three, while Helpers has only the first.</summary>
        public IReadOnlyList<HelperState> HelpersOut => helpersOut;

        /// <summary>The Host's clock when it said this.</summary>
        public double HelpersAt { get; private set; }

        /// <summary>The candle's flames that are stuck to Blocks. The lamps and boxes that stand are in Objects.</summary>
        public StuckFlames Flames { get; private set; } = new StuckFlames();

        /// <summary>Another player used a weapon: show it, and let what flies fly.</summary>
        public event Action<Blow> WeaponUsed;

        /// <summary>
        /// The Host took the address off this use of the player's own: its shot follows nobody. Give a new Shot of it to
        /// ShotsInTheAir.Add, which flies it from the throw on. Put a shot into the air before Use, for the Host's own player
        /// hears this at once.
        /// </summary>
        public event Action<Blow> ShotFliesStraight;

        /// <summary>That use of that player was broken off before its blow.</summary>
        public event Action<int, int> UseBrokenOff;

        /// <summary>Another player batted the stone of this thrower and this use: give it to SkipStone.Bat.</summary>
        public event Action<int, int, StoneBat> Turned;

        /// <summary>Our own bat began elsewhere. For this thrower and use, give the flight and bat to SkipStone.CorrectBat.</summary>
        public event Action<int, int, int, StoneBat> BatCorrected;

        /// <summary>
        /// What the Host says to a hit of this player: the damage it did, or why it does not count. Its Light comes by itself.
        /// </summary>
        public event Action<WeaponHit, HitAnswer> HitAnswered;

        /// <summary>
        /// The Host did not agree to this, which this PC has shown already. The number is that of the use, or the owner of
        /// the box whose tune it was, or 0 for a lamp that was called back.
        /// </summary>
        public event Action<WeaponAsk, int, HitRefusal> WeaponRefused;

        /// <summary>A knock or a delivered bone opened this until then, for everybody. A boss and its Boss Part are open together.</summary>
        public event Action<HitTarget, double> Opened;

        /// <summary>The box of this player plays its tune since then. Its TuneFrom says so too.</summary>
        public event Action<int, double> TunePlays;

        /// <summary>
        /// The fist of this player's box: up, or to a side, -1 or 1, or 0 for the air. The news comes late. A Guest's own PC
        /// throws its player at the true time, which FiresBy of the box in Objects says.
        /// </summary>
        public event Action<int, bool, int> BoxPunches;

        /// <summary>For the Light display while waiting. The Host sets the actual price.</summary>
        public int SparkDiscount { get; set; }

        /// <summary>
        /// This player used a weapon. For what is wound or held, say it with the shot, and a Big Spark when it leaves the
        /// hand. Its Player is not looked at.
        /// </summary>
        public void Use(Blow blow, Body player)
        {
            if (!IsIn)
                return;
            // First, for the Host's own player has the answer before Ask is over.
            if (blow.IsBig)
                casts.Add((blow.Use, BigSpark.Price(SparkDiscount)));
            GuessBoot(blow);
            if (dropHand && blow.Held != ItemKind.TenDrops)
                ReadyDrops(false, player);
            Ask(MessageKind.Use, player, writer => Messages.Write(writer, blow));
        }

        /// <summary>A dash or a knockback broke this use off before its blow.</summary>
        public void BreakOff(int use, Body player)
        {
            if (IsIn)
                Ask(MessageKind.BreakOff, player, writer => writer.Write(use));
        }

        /// <summary>This player hit something. Call SendHits often after it: some hits wait a moment, to go together.</summary>
        public void Hit(WeaponHit hit, double now, Body player)
        {
            if (!IsIn)
                return;
            hits.Add(hit);
            SendHits(now, player);
        }

        /// <summary>Sends the hits whose time it is. Call it with every step of the game. now is network time.</summary>
        public void SendHits(double now, Body player)
        {
            // The Host's own player has no line to spare.
            if (hits.Count == 0 || Ground != null && now < hitsAgainFrom && hits.Count < MostHits)
                return;
            WeaponHit[] all = hits.ToArray();
            // First, for the Host's own player has the answer before Ask is over.
            hits.Clear();
            hitsAgainFrom = now + HitsEvery;
            Ask(MessageKind.Hits, player, writer =>
            {
                writer.Write((byte)all.Length);
                foreach (WeaponHit hit in all)
                    Messages.Write(writer, hit);
            });
        }

        /// <summary>
        /// This use of this player batted the stone of that thrower, which was in that flight. The bat's Player is not
        /// looked at. Predict with SkipStone.Bat first, since the Host's own player can hear BatCorrected at once.
        /// </summary>
        public void Bat(int use, int thrower, int throwUse, int flight, StoneBat bat, Body player)
        {
            if (IsIn)
                Ask(MessageKind.Bat, player, writer =>
                {
                    writer.Write(use);
                    writer.Write(thrower);
                    writer.Write(throwUse);
                    writer.Write(flight);
                    Messages.Write(writer, bat);
                });
        }

        /// <summary>
        /// This use leaves something there: a flame on that side of a Block, a lamp with its foot there, a box in that
        /// Spot. It is in the lists when the Host has said so.
        /// </summary>
        public void Leave(LeftThing what, int use, Spot spot, Body player, CellSide side = default)
        {
            if (IsIn)
                Ask(MessageKind.Leave, player, writer =>
                {
                    writer.Write((byte)what);
                    writer.Write(use);
                    Messages.Write(writer, spot);
                    writer.Write((byte)side);
                });
        }

        /// <summary>The blow of a pull-out has happened: the lamp leaves the ground.</summary>
        public void PullOut(int use, Body player)
        {
            if (IsIn)
                Ask(MessageKind.PullOut, player, writer => writer.Write(use));
        }

        /// <summary>The lamp comes back to the hand, from however far.</summary>
        public void CallBack(Body player)
        {
            if (IsIn)
                Ask(MessageKind.CallBack, player, writer => { });
        }

        /// <summary>
        /// This player stepped on the lid of that player's box at this time: its tune begins at once. Why not, if it does
        /// not.
        /// </summary>
        public HitRefusal StartTune(int owner, double at, Body player)
        {
            GrumpyBox box = IsIn ? Objects.Boxes.Of(owner) : null;
            if (box == null)
                return HitRefusal.NothingThere;
            // The box of the Host's own player is the true one, and only the Host starts that.
            if (Ground != null && !box.Start(at))
                return HitRefusal.TooOften;
            Ask(MessageKind.StartTune, player, writer =>
            {
                writer.Write(owner);
                writer.Write(at);
            });
            return HitRefusal.None;
        }

        /// <summary>The baton of this use was held: it sends this player's Helper to this Spot.</summary>
        public void Order(int use, Spot spot, Body player)
        {
            if (IsIn)
                Ask(MessageKind.Order, player, writer =>
                {
                    writer.Write(use);
                    Messages.Write(writer, spot);
                });
        }

        /// <summary>
        /// This swing of a Pond on a Stick hit nobody, and this is PondShape.FirstThing of it. If the Host refuses
        /// (WeaponAsk.Shape), call PondShape.Lose.
        /// </summary>
        public void TakeShape(int use, Spot spot, Body player)
        {
            if (IsIn)
                Ask(MessageKind.TakeShape, player, writer =>
                {
                    writer.Write(use);
                    Messages.Write(writer, spot);
                });
        }

        /// <summary>This use of this player hit the Helper of that player while it whistled.</summary>
        public void Kick(int use, int owner, Body player)
        {
            if (IsIn)
                Ask(MessageKind.Kick, player, writer =>
                {
                    writer.Write(use);
                    writer.Write(owner);
                });
        }

        // Whether it was about weapons.
        private bool HearOfWeapons(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.PondRoll:
                {
                    var head = Messages.ReadAll(reader, r =>
                    {
                        int owner = r.ReadInt32();
                        bool present = PackedRecord.ReadYesOrNo(r);
                        return (owner, present, state: present ? (r.ReadInt32(), Messages.ReadBody(r),
                            PackedRecord.ReadYesOrNo(r), Messages.ReadTime(r)) : default);
                    });
                    if (head.present)
                        pondHeads[head.owner] = head.state;
                    else
                        pondHeads.Remove(head.owner);
                    return true;
                }
                case MessageKind.LitDrops:
                {
                    (int request, byte count) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadUpTo(r, TenDrops.Extra)));
                    if (dropHand && request >= dropChange)
                        LitDrops = count;
                    return true;
                }
                case MessageKind.Used:
                    Blow blow = Messages.ReadAll(reader, r => Messages.ReadBlow(r, r.ReadInt32()));
                    (blow.Player == Player ? ShotFliesStraight : WeaponUsed)?.Invoke(blow);
                    return true;
                case MessageKind.BrokenOff:
                {
                    (int player, int use) = Messages.ReadAll(reader, r => (r.ReadInt32(), r.ReadInt32()));
                    UseBrokenOff?.Invoke(player, use);
                    return true;
                }
                case MessageKind.Turned:
                {
                    var (thrower, use, bat, flight) = Messages.ReadAll(reader, r =>
                    {
                        int owner = r.ReadInt32(), thrown = r.ReadInt32();
                        StoneBat accepted = Messages.ReadBat(r, r.ReadInt32());
                        int corrected = accepted.Player == Player ? r.ReadInt32() : 0;
                        if (accepted.Player == Player && corrected <= 0)
                            throw new InvalidDataException("A bat cannot correct the original throw.");
                        return (owner, thrown, accepted, corrected);
                    });
                    if (flight == 0)
                        Turned?.Invoke(thrower, use, bat);
                    else
                        BatCorrected?.Invoke(thrower, use, flight, bat);
                    return true;
                }
                case MessageKind.HitAnswers:
                    foreach ((WeaponHit hit, HitAnswer answer) in Messages.ReadAll(reader, r =>
                        Messages.ReadHits(r, one => (Messages.ReadHit(one), Messages.ReadHitAnswer(one)))))
                        HitAnswered?.Invoke(hit, answer);
                    return true;
                case MessageKind.WeaponRefused:
                {
                    (WeaponAsk what, int number, HitRefusal why) = Messages.ReadAll(reader, r =>
                        ((WeaponAsk)Messages.ReadUpTo(r, (int)WeaponAsk.Shape), r.ReadInt32(), Messages.ReadHitRefusal(r)));
                    if (what == 0 || why == HitRefusal.None)
                        throw new InvalidDataException("They say no, and not to what or why.");
                    if (what == WeaponAsk.Tune && Ground != null)
                        Objects.Boxes.Of(number)?.Silence();
                    if (what == WeaponAsk.Use)
                    {
                        casts.RemoveAll(one => one.Use == number);
                        bootGuesses.RemoveAll(kick => kick.Use == number);
                    }
                    WeaponRefused?.Invoke(what, number, why);
                    return true;
                }
                case MessageKind.Helpers:
                {
                    (double at, HelperState[] all) = Messages.ReadAll(reader, r =>
                    {
                        double clock = Messages.ReadTime(r);
                        var read = new HelperState[r.ReadByte()];
                        for (int i = 0; i < read.Length; i++)
                            read[i] = Messages.ReadHelper(r);
                        if (read.Select(one => (one.Owner, one.Number)).Distinct().Count() < read.Length)
                            throw new InvalidDataException("One of them is there twice.");
                        return (clock, read);
                    });
                    HelpersAt = at;
                    helpers.Clear();
                    helpersOut = all;
                    foreach (HelperState one in all.Where(one => one.Number == 0))
                        helpers[one.Owner] = one;
                    return true;
                }
                case MessageKind.Uncles:
                {
                    LittleState[] all = Messages.ReadAll(reader, r =>
                    {
                        var read = new LittleState[r.ReadByte()];
                        for (int i = 0; i < read.Length; i++)
                            read[i] = Messages.ReadUncle(r);
                        return read;
                    });
                    uncles.Clear();
                    foreach (LittleState one in all)
                        uncles[one.Owner] = one;
                    return true;
                }
                case MessageKind.Lamps:
                    byte[] lamps = Messages.ReadRest(reader);
                    if (Ground != null)
                        Objects.Lamps.Follow(lamps);
                    return true;
                case MessageKind.Boxes:
                {
                    (double at, byte[] boxes) = Messages.ReadAll(reader, r => (Messages.ReadTime(r), Messages.ReadRest(r)));
                    if (Ground != null)
                        Objects.Boxes.Follow(boxes, at);
                    return true;
                }
                case MessageKind.Flames:
                {
                    (double at, byte[] flames) = Messages.ReadAll(reader, r => (Messages.ReadTime(r), Messages.ReadRest(r)));
                    Flames = StuckFlames.Unpack(flames, at);
                    return true;
                }
                case MessageKind.Opened:
                {
                    (HitTarget target, double until) = Messages.ReadAll(reader, r => (Messages.ReadTarget(r), Messages.ReadTime(r)));
                    Opened?.Invoke(target, until);
                    return true;
                }
                case MessageKind.Tune:
                {
                    (int owner, double from) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadTime(r)));
                    if (Ground != null)
                        Objects.Boxes.Of(owner)?.PlaysSince(from);
                    TunePlays?.Invoke(owner, from);
                    return true;
                }
                case MessageKind.Punch:
                {
                    (int owner, double at, bool up, int side) = Messages.ReadAll(reader, r =>
                        (r.ReadInt32(), Messages.ReadTime(r), PackedRecord.ReadYesOrNo(r), (int)r.ReadSByte()));
                    if (side < -1 || side > 1)
                        throw new InvalidDataException("There is no such side.");
                    // If this PC did not look by itself: then it sulks from now on too.
                    if (Ground != null)
                        Objects.Boxes.Of(owner)?.FiresBy(at);
                    BoxPunches?.Invoke(owner, up, side);
                    return true;
                }
                default:
                    return false;
            }
        }
    }
}
