using System;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>
    /// The first byte of everything WorldHost and WorldGuest say to each other. Never change the numbers of Hello and
    /// Refused, nor what they hold: by them two versions of the game find out that they do not fit. A new kind needs a
    /// number here and one place that reads it. Change Messages.Version with every change to what is said.
    /// </summary>
    internal enum MessageKind : byte
    {
        // From a Guest. All from Dig on are requests, and begin as Messages.WriteRequest says.
        Hello = 1,
        ChunkAgain = 2,
        Dig = 3,
        Place = 4,
        PutObject = 5,
        TakeObject = 6,
        UseDoor = 7,
        MoveInChest = 8,
        SendToOtherSide = 9,
        WholeChest = 10,
        MoveInBag = 11,
        Mark = 12,
        Wear = 13,
        SortBag = 14,
        Make = 15,
        Upgrade = 16,
        Throw = 17,
        PickUp = 18,
        Hold = 19,
        LetGo = 20,
        Pull = 21,
        ShakeOff = 22,
        ChooseCard = 23,
        Use = 24,
        BreakOff = 25,
        Hits = 26,
        Bat = 27,
        Leave = 28,
        PullOut = 29,
        CallBack = 30,
        StartTune = 31,
        BeHit = 32,
        Heal = 33,
        StopHeal = 34,
        ToLamp = 35,
        Shove = 36,
        PassLight = 37,
        StopPassing = 38,
        Here = 39,
        Order = 40,
        Kick = 41,
        TakeOff = 42,
        UseUp = 43,
        HoldLamp = 44,
        StopShot = 45,
        Ring = 46,
        Gather = 47,
        OpenChest = 48,
        HitFlame = 49,
        Cushion = 50,
        TakeShape = 51,
        PlaceWall = 52,
        BreakWall = 53,
        WatchDoor = 54,
        StopWatching = 55,
        EscapeNoose = 56,
        Shop = 57,
        UsePersonal = 58,
        Quest = 59,
        Paint = 60,
        ReturnLetter = 61,
        TakeLetter = 62,
        Sit = 63,

        // From the Host.
        Welcome = 64,
        Refused = 65,
        Chunk = 66,
        Changed = 67,
        BlockAnswer = 68,
        Bag = 69,
        Objects = 70,
        Done = 71,
        Loose = 72,
        VisitSaved = 73,
        Character = 74,
        Mob = 75,
        MobsMoved = 76,
        MobGone = 77,
        Got = 78,
        Thread = 79,
        Pulled = 80,
        PullOver = 81,
        Boss = 82,
        BossAttack = 83,
        BossAttackOver = 84,
        BossPartGone = 85,
        Snared = 86,
        SnareOver = 87,
        BossLost = 88,
        Bee = 89,
        BeeOver = 90,
        Coin = 91,
        CoinGone = 92,
        Used = 93,
        BrokenOff = 94,
        Turned = 95,
        HitAnswers = 96,
        WeaponRefused = 97,
        Flames = 98,
        Lamps = 99,
        Boxes = 100,
        Opened = 101,
        Tune = 102,
        Punch = 103,
        Life = 104,
        LifeGone = 105,
        Hurt = 106,
        Moved = 107,
        Shoved = 108,
        StartsAgain = 109,
        Helpers = 112,
        BossParts = 113,
        Worn = 114,
        PorchLights = 115,
        MothsFly = 116,
        ShotStopped = 117,
        Bells = 118,
        Taken = 119,
        FoundChest = 120,
        Found = 121,
        BossFires = 122,
        FlameLeaps = 123,
        LandedSoft = 124,
        Uncles = 125,
        Rolled = 126,
        Ball = 127,
        Ice = 128,
        Noose = 129,
        Face = 130,
        DoorReport = 131,
        Marks = 132,
        Roller = 133,
        Jars = 134,
        Counter = 135,
        Resident = 136,
        Advice = 137,
        Personal = 138,
        Quests = 139,
        PaintAnswer = 140,
        Painted = 141,
        LetterTurned = 142,
        LostLetter = 143,
        ChestNamed = 144,
        Boot = 145,
        Trap = 146,
        Left = 147,
        MobHit = 148,
        FriendHand = 149,
        WorldCue = 150,
        NightState = 151,
        NightNotice = 152,
        Conker = 153,
        ThighBone = 154,
        HomeAnswer = 155,
        Line = 156,
        LineMarks = 157,
        LooseFall = 158,

        // More requests from a Guest, now that 63 is taken.
        CrossLine = 200,
        SwingHand = 201,
        BuyStall = 202,
        CastConker = 203,
        HideWear = 204,
        Home = 205,
        DashHead = 207,
        Shelf = 208
    }

    /// <summary>What can be done with a whole chest at once. The numbers are sent: never change one.</summary>
    public enum ChestWish : byte
    {
        AddToWhatIsHere = 1,
        PutAllIn = 2,
        TakeAll = 3,
        Sort = 4,
        NotForCrafting = 5,
        ForCrafting = 6
    }

    /// <summary>Why a Guest may not come in. The numbers are sent: never change one.</summary>
    public enum JoinRefusal : byte
    {
        None = 0,
        /// <summary>The two games speak different versions of the messages: one of them must be updated.</summary>
        OtherVersion = 1,
        /// <summary>That character is in this World already.</summary>
        AlreadyHere = 2,
        /// <summary>The character's bytes are damaged, or from a newer game.</summary>
        CharacterUnreadable = 3
    }

    /// <summary>
    /// How messages are written and read. Whoever reads gets InvalidDataException for every message that cannot be, and
    /// does nothing with it before all of it was read.
    /// </summary>
    internal static class Messages
    {
        public const ushort Version = 85;

        public static byte[] Write(MessageKind kind, Action<BinaryWriter> holds)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)kind);
            holds(writer);
            writer.Flush();
            return bytes.ToArray();
        }

        /// <summary>Opens a message behind its kind.</summary>
        public static BinaryReader Open(byte[] message) =>
            new BinaryReader(new MemoryStream(message, 1, message.Length - 1));

        /// <summary>Reads all the rest of a message. More or less than it should hold is no such message.</summary>
        public static T ReadAll<T>(BinaryReader reader, Func<BinaryReader, T> holds)
        {
            T read;
            try
            {
                read = holds(reader);
            }
            catch (EndOfStreamException wrong)
            {
                throw new InvalidDataException("This message is cut off.", wrong);
            }
            catch (ArgumentException wrong)
            {
                throw new InvalidDataException("This message names something this game does not know.", wrong);
            }
            if (reader.BaseStream.Position != reader.BaseStream.Length)
                throw new InvalidDataException("There is more in this message than belongs to it.");
            return read;
        }

        public static byte[] ReadRest(BinaryReader reader) =>
            reader.ReadBytes((int)(reader.BaseStream.Length - reader.BaseStream.Position));

        /// <summary>A Guid. ReadBytes gives fewer at the end, and says nothing.</summary>
        public static Guid ReadId(BinaryReader reader)
        {
            byte[] id = reader.ReadBytes(16);
            return id.Length == 16 ? new Guid(id) : throw new EndOfStreamException();
        }

        /// <summary>What every request begins with: the stay, its number, and where the player was on their own PC.</summary>
        public static byte[] WriteRequest(MessageKind kind, ushort stay, int number, float fromX, float fromY, Action<BinaryWriter> holds) =>
            Write(kind, writer =>
            {
                writer.Write(stay);
                writer.Write(number);
                writer.Write(fromX);
                writer.Write(fromY);
                holds(writer);
            });

        /// <summary>What somebody got: coins and things.</summary>
        public static void Write(BinaryWriter writer, Loot loot)
        {
            writer.Write(loot.Coins);
            writer.Write((byte)loot.Things.Count);
            foreach (Stack stack in loot.Things)
            {
                writer.Write((ushort)stack.Count);
                PackedBag.Write(writer, stack.Thing);
            }
        }

        public static Loot ReadLoot(BinaryReader reader)
        {
            var loot = new Loot { Coins = reader.ReadInt32() };
            if (loot.Coins < 0)
                throw new InvalidDataException("Nobody gets less than nothing.");
            for (int left = reader.ReadByte(); left > 0; left--)
            {
                int count = reader.ReadUInt16();
                loot.Things.Add(new Stack(ReadThing(reader), count));
            }
            return loot;
        }

        /// <summary>One of the first so many. Everything else is another game's.</summary>
        public static byte ReadUpTo(BinaryReader reader, int last)
        {
            byte read = reader.ReadByte();
            return read <= last ? read : throw new InvalidDataException($"{read} is more than {last}.");
        }

        public static void Write(BinaryWriter writer, Place place)
        {
            writer.Write(place.IsInChest);
            writer.Write((byte)place.Number);
        }

        public static Place ReadPlace(BinaryReader reader) =>
            PackedRecord.ReadYesOrNo(reader) ? Place.InChest(reader.ReadByte()) : Place.InBag(reader.ReadByte());

        public static void Write(BinaryWriter writer, WearPlace where)
        {
            writer.Write((byte)where.Kind);
            writer.Write((byte)where.Number);
        }

        /// <summary>Any two numbers: whether there is such a place says WearPlace.</summary>
        public static WearPlace ReadWearPlace(BinaryReader reader) => new WearPlace((WearKind)reader.ReadByte(), reader.ReadByte());

        /// <summary>A Thing, or null for an empty place.</summary>
        public static void WriteSeen(BinaryWriter writer, Thing seen)
        {
            writer.Write(seen != null);
            if (seen != null)
                PackedBag.Write(writer, seen);
        }

        public static Thing ReadSeen(BinaryReader reader) => PackedRecord.ReadYesOrNo(reader) ? ReadThing(reader) : null;

        public static Thing ReadThing(BinaryReader reader)
        {
            int partsLeft = Thing.MostPartsInAll;
            return PackedBag.ReadThing(reader, ref partsLeft);
        }

        // A World is at most 65535 wide and high.
        public static void Write(BinaryWriter writer, Spot spot)
        {
            writer.Write((ushort)spot.X);
            writer.Write((ushort)spot.Y);
        }

        public static int ReadShelfNumber(BinaryReader reader)
        {
            int number = reader.ReadInt32();
            return number > 0 ? number : throw new InvalidDataException("Invalid Shelf number.");
        }

        public static Spot ReadSpot(BinaryReader reader) => new Spot(reader.ReadUInt16(), reader.ReadUInt16());

        public static WallKind ReadWall(BinaryReader reader)
        {
            var wall = (WallKind)reader.ReadUInt16();
            return WallType.IsKnown(wall) ? wall : throw new InvalidDataException("There is no such back wall.");
        }

        public static void Write(BinaryWriter writer, Chunk chunk)
        {
            writer.Write((ushort)chunk.X);
            writer.Write((ushort)chunk.Y);
        }

        public static Chunk ReadChunk(BinaryReader reader) => new Chunk(reader.ReadUInt16(), reader.ReadUInt16());

        public static void Write(BinaryWriter writer, Block block)
        {
            writer.Write((ushort)block.Kind);
            writer.Write((ushort)block.Wall);
            writer.Write((byte)block.Shape);
            writer.Write(block.Marks);
            writer.Write(block.Paint);
            writer.Write(block.WallPaint);
        }

        public static void Write(BinaryWriter writer, ThreadEnd end)
        {
            writer.Write((byte)end.To);
            if (end.To == ThreadTo.Block || end.To == ThreadTo.Object)
                Write(writer, end.Spot);
            if (end.To == ThreadTo.Block)
                writer.Write((byte)end.Side);
            if (end.To == ThreadTo.Player || end.To == ThreadTo.Mob || end.To == ThreadTo.LooseEnd || end.To == ThreadTo.CamelHead || end.To == ThreadTo.Lamp || end.To == ThreadTo.BossPart || end.To == ThreadTo.Helper || end.To == ThreadTo.LostThing)
                writer.Write(end.Id);
            if (end.To == ThreadTo.BossPart || end.To == ThreadTo.Helper)
                writer.Write(end.Part);
        }

        public static ThreadEnd ReadThreadEnd(BinaryReader reader) => (ThreadTo)ReadUpTo(reader, (int)ThreadTo.LostThing) switch
        {
            ThreadTo.Block => ThreadEnd.OnBlock(ReadSpot(reader), (CellSide)ReadUpTo(reader, (int)CellSide.Slope)),
            ThreadTo.Object => ThreadEnd.OnObject(ReadSpot(reader)),
            ThreadTo.Player => ThreadEnd.OnPlayer(reader.ReadInt32()),
            ThreadTo.Mob => ThreadEnd.OnMob(reader.ReadInt32()),
            ThreadTo.CamelHead => ThreadEnd.OnCamelHead(reader.ReadInt32()),
            ThreadTo.LooseEnd => ThreadEnd.OnLooseEnd(reader.ReadInt32()),
            ThreadTo.Lamp => ThreadEnd.OnLamp(reader.ReadInt32()),
            ThreadTo.BossPart => ThreadEnd.OnBossPart(reader.ReadInt32(), reader.ReadByte()),
            ThreadTo.Helper => ThreadEnd.OnHelper(reader.ReadInt32(), reader.ReadByte()),
            ThreadTo.LostThing => ThreadEnd.OnLostThing(reader.ReadInt32()),
            _ => default
        };

        /// <summary>Only a friend, a Mob, a Helper or a lost thing can be pulled.</summary>
        public static ThreadEnd ReadPulled(BinaryReader reader, bool tap = false)
        {
            ThreadEnd end = ReadThreadEnd(reader);
            if (tap && (end.To == ThreadTo.LooseEnd || end.To == ThreadTo.CamelHead))
                return end;
            return end.To == ThreadTo.Player || end.To == ThreadTo.Mob || end.To == ThreadTo.Helper || end.To == ThreadTo.LostThing ? end : throw new InvalidDataException("That cannot be pulled.");
        }

        /// <summary>A number that is one.</summary>
        public static float ReadNumber(BinaryReader reader)
        {
            float read = reader.ReadSingle();
            return float.IsFinite(read) ? read : throw new InvalidDataException("That is no number.");
        }

        /// <summary>By the Host's clock.</summary>
        public static double ReadTime(BinaryReader reader)
        {
            double read = reader.ReadDouble();
            return double.IsFinite(read) ? read : throw new InvalidDataException("That is no time.");
        }

        public static void Write(BinaryWriter writer, BeeState bee)
        {
            writer.Write(bee.Mob);
            writer.Write(bee.Player);
            writer.Write(bee.FromX);
            writer.Write(bee.FromY);
            writer.Write(bee.ToX);
            writer.Write(bee.ToY);
            writer.Write(bee.Leaves);
            writer.Write(bee.Flies);
        }

        public static BeeState ReadBee(BinaryReader reader) => new BeeState(reader.ReadInt32(), reader.ReadInt32(),
            ReadNumber(reader), ReadNumber(reader), ReadNumber(reader), ReadNumber(reader), ReadTime(reader), PackedRecord.ReadYesOrNo(reader));

        public static void Write(BinaryWriter writer, JellyCushion cushion)
        {
            writer.Write(cushion.X);
            writer.Write(cushion.Feet);
            Write(writer, cushion.On);
            writer.Write(cushion.Since);
        }

        public static JellyCushion ReadCushion(BinaryReader reader) =>
            new JellyCushion(ReadNumber(reader), ReadNumber(reader), ReadSpot(reader), ReadTime(reader));

        public static void Write(BinaryWriter writer, SnowBall ball)
        {
            writer.Write((byte)ball.Size);
            writer.Write(ball.FromX);
            writer.Write(ball.FromY);
            writer.Write(ball.ToX);
            writer.Write(ball.ToY);
            writer.Write(ball.LiesY);
            writer.Write(ball.At);
        }

        public static SnowBall ReadBall(BinaryReader reader)
        {
            var size = (BallSize)ReadUpTo(reader, (int)BallSize.Large);
            if (size == BallSize.None)
                throw new InvalidDataException("That is no ball.");
            return new SnowBall(size, ReadNumber(reader), ReadNumber(reader), ReadNumber(reader), ReadNumber(reader), ReadNumber(reader), ReadTime(reader));
        }

        /// <summary>Behind whose they are. All of it, each time.</summary>
        public static void Write(BinaryWriter writer, Boots boots)
        {
            writer.Write(boots.LastUse);
            writer.Write((byte)((boots.Waiting != null ? 1 : 0) + (boots.Falling != null ? 2 : 0)));
            foreach (BootShadow? there in new[] { boots.Waiting, boots.Falling })
                if (there is BootShadow one)
                {
                    writer.Write(one.Use);
                    writer.Write((byte)one.Count);
                    writer.Write(one.Left);
                    writer.Write(one.Right);
                    writer.Write(one.Top);
                    writer.Write(one.Landing);
                    writer.Write(one.Leaves);
                }
        }

        public static Boots ReadBoots(BinaryReader reader)
        {
            int last = reader.ReadInt32();
            byte there = ReadUpTo(reader, 3);
            BootShadow? waiting = (there & 1) != 0 ? ReadBoot(reader) : (BootShadow?)null;
            return new Boots(last, waiting, (there & 2) != 0 ? ReadBoot(reader) : (BootShadow?)null);
        }

        private static BootShadow ReadBoot(BinaryReader reader)
        {
            // A little for the rounding.
            const float More = 0.01f;
            int use = reader.ReadInt32(), count = ReadUpTo(reader, OtherBoot.Most);
            float left = ReadNumber(reader), right = ReadNumber(reader), top = ReadNumber(reader), landing = ReadNumber(reader);
            if (count == 0 || !(left <= right && right - left <= OtherBoot.WidthOf(count) + More) || !(landing <= top && top - landing <= OtherBoot.High + More))
                throw new InvalidDataException("No boot is like that.");
            return new BootShadow(use, count, left, right, top, landing, ReadTime(reader));
        }

        public static void Write(BinaryWriter writer, RollerBall ball)
        {
            writer.Write((ushort)ball.Run);
            writer.Write(ball.At);
            writer.Write(ball.FromX);
            writer.Write(ball.FromFeet);
            writer.Write((ushort)ball.Row);
            writer.Write(ball.Speed);
            writer.Write((byte)ball.StartSteps);
            writer.Write((byte)ball.MostSteps);
            writer.Write(ball.Far);
            writer.Write((byte)ball.Drops.Count);
            foreach (double drop in ball.Drops)
                writer.Write(drop);
            writer.Write((byte)ball.Riders.Count);
            foreach (int mob in ball.Riders)
                writer.Write(mob);
        }

        public static RollerBall ReadRoller(BinaryReader reader, int number, int maker, int use)
        {
            int run = reader.ReadUInt16();
            double at = ReadTime(reader);
            float x = ReadNumber(reader), feet = ReadNumber(reader);
            int row = reader.ReadUInt16();
            float speed = ReadNumber(reader);
            int startSteps = ReadUpTo(reader, RollerBall.Steps), mostSteps = reader.ReadByte();
            double far = ReadTime(reader);
            var drops = new double[reader.ReadByte()];
            for (int i = 0; i < drops.Length; i++)
                drops[i] = ReadTime(reader);
            var riders = new int[reader.ReadByte()];
            for (int i = 0; i < riders.Length; i++)
                riders[i] = reader.ReadInt32();
            if (!(Math.Abs(speed) <= RollerBall.Fastest) || !(far >= 0 && far <= RollerBall.FarOnSnow) || !(feet >= row && feet <= row + 2)
                || !Array.TrueForAll(drops, drop => drop >= 0 && drop <= RollerBall.FarOnSnow))
                throw new InvalidDataException("No ball rolls like that.");
            return new RollerBall(number, maker, use, run, at, x, feet, row, speed, startSteps, mostSteps, far, drops, riders);
        }

        public static void Write(BinaryWriter writer, IceStrip strip)
        {
            writer.Write((ushort)strip.Row);
            writer.Write(strip.Left);
            writer.Write(strip.Right);
            writer.Write(strip.At);
            writer.Write(strip.Lost);
            writer.Write(strip.Maker);
            writer.Write(strip.Duration);
        }

        public static IceStrip ReadIce(BinaryReader reader)
        {
            int row = reader.ReadUInt16();
            float left = ReadNumber(reader), right = ReadNumber(reader);
            if (!(right > left && right - left <= Slide.Far + CellCast.Hair))
                throw new InvalidDataException("No strip of ice is so long.");
            double at = ReadTime(reader);
            byte lost = reader.ReadByte();
            int maker = reader.ReadInt32();
            double duration = ReadTime(reader);
            if (duration <= 0)
                throw new InvalidDataException("Ice must last for a positive time.");
            return new IceStrip(row, left, right, at, lost, maker, duration);
        }

        public static void Write(BinaryWriter writer, LooseFall fall)
        {
            Write(writer, fall.From);
            writer.Write((ushort)fall.Landing);
            writer.Write(fall.Since);
            writer.Write((byte)fall.Blocks.Count);
            foreach (Block block in fall.Blocks)
                Write(writer, block);
        }

        public static LooseFall ReadLooseFall(BinaryReader reader)
        {
            Spot from = ReadSpot(reader);
            int landing = reader.ReadUInt16();
            double since = ReadTime(reader);
            var blocks = new Block[ReadUpTo(reader, LooseGround.Largest)];
            for (int i = 0; i < blocks.Length; i++)
            {
                Block block = blocks[i] = ReadBlock(reader);
                if (!BlockType.Of(block.Kind).Falls || block.IsOff || block.Wall != WallKind.None)
                    throw new InvalidDataException("That does not fall.");
            }
            if (blocks.Length == 0 || landing > from.Y)
                throw new InvalidDataException("Nothing falls like that.");
            return new LooseFall(from, landing, blocks, since);
        }

        public static void Write(BinaryWriter writer, MobState mob)
        {
            writer.Write((byte)mob.Kind);
            writer.Write(mob.X);
            writer.Write(mob.Y);
            writer.Write(mob.FacesRight);
            writer.Write((byte)mob.Act);
            writer.Write(mob.Since);
            writer.Write(mob.AimX);
            writer.Write(mob.AimY);
            writer.Write((ushort)mob.Health);
            writer.Write(mob.Carries);
            writer.Write((byte)mob.Inside);
            writer.Write(mob.FromX);
            writer.Write(mob.FromY);
            Write(writer, mob.Lasting);
            writer.Write((byte)mob.Form);
            if (mob.Inside != Swallowed.GardenGate)
                return;
            writer.Write(mob.GateGuardsRight);
            writer.Write(mob.GateTurnsSince);
        }

        public static MobState ReadMob(BinaryReader reader)
        {
            // Throws if there is no such Mob.
            MobKind kind = Mob.Of((MobKind)reader.ReadByte()).Kind;
            float x = ReadNumber(reader), y = ReadNumber(reader);
            bool facesRight = PackedRecord.ReadYesOrNo(reader);
            var act = (MobAct)ReadUpTo(reader, (int)MobAct.Bows);
            double since = ReadTime(reader);
            float aimX = ReadNumber(reader), aimY = ReadNumber(reader);
            int health = reader.ReadUInt16();
            bool carries = PackedRecord.ReadYesOrNo(reader);
            var inside = (Swallowed)ReadUpTo(reader, (int)Swallowed.WishingWell);
            if (!GulpInside.MayBeIn(kind, inside))
                throw new InvalidDataException("That Mob cannot have swallowed that.");
            float fromX = ReadNumber(reader), fromY = ReadNumber(reader);
            Lasting lasting = ReadLasting(reader);
            MobForm form = (MobForm)reader.ReadByte();
            Mob.Of(kind).InForm(form);
            bool hasGate = inside == Swallowed.GardenGate;
            bool gateRight = hasGate && PackedRecord.ReadYesOrNo(reader);
            return new MobState(kind, x, y, facesRight, act, since, aimX, aimY, health, carries, inside, form, fromX, fromY, lasting,
                gateRight, hasGate ? ReadTime(reader) : 0);
        }

        public static void Write(BinaryWriter writer, Lasting lasting)
        {
            writer.Write(lasting.BurnsUntil);
            writer.Write(lasting.BurnsBy);
            writer.Write(lasting.StuckUntil);
            writer.Write(lasting.SlowedUntil);
            writer.Write(lasting.MisledUntil);
            if (lasting.MisledUntil > 0)
            {
                writer.Write(lasting.Decoy.From);
                writer.Write(lasting.Decoy.Again);
                writer.Write(lasting.Decoy.X);
                writer.Write(lasting.Decoy.Y);
            }
        }

        public static Lasting ReadLasting(BinaryReader reader)
        {
            double fire = ReadTime(reader);
            int by = reader.ReadInt32();
            double stuck = ReadTime(reader), slow = ReadTime(reader), until = ReadTime(reader);
            return new Lasting(fire, by, stuck, slow, until > 0
                ? (ReadTime(reader), until, ReadTime(reader), ReadNumber(reader), ReadNumber(reader)) : default);
        }

        public static void Write(BinaryWriter writer, BossFire fire)
        {
            Write(writer, fire.Target);
            Write(writer, fire.Lasting);
        }

        public static BossFire ReadBossFire(BinaryReader reader)
        {
            HitTarget target = ReadTarget(reader);
            if (!target.IsBoss)
                throw new InvalidDataException("That is no boss.");
            return new BossFire(target, ReadLasting(reader));
        }

        public static void Write(BinaryWriter writer, JarState jar)
        {
            Write(writer, jar.On);
            writer.Write(jar.Player);
            writer.Write((byte)jar.HitsLeft);
            writer.Write(jar.Until);
        }

        public static JarState ReadJar(BinaryReader reader)
        {
            HitTarget on = ReadTarget(reader);
            if (on.On == HitOn.Snare || on.On == HitOn.Roller || on.On == HitOn.LostThing)
                throw new InvalidDataException("No jar sits on that.");
            return new JarState(on, reader.ReadInt32(), ReadUpTo(reader, UnderGlass.Rings), ReadTime(reader));
        }

        public static void Write(BinaryWriter writer, LeapingFlame flame)
        {
            writer.Write(flame.X);
            writer.Write(flame.Y);
            Write(writer, flame.Target);
            writer.Write(flame.Player);
            writer.Write(flame.At);
        }

        public static LeapingFlame ReadLeap(BinaryReader reader) => new LeapingFlame(ReadNumber(reader), ReadNumber(reader),
            ReadTarget(reader), reader.ReadInt32(), ReadTime(reader));

        public static void Write(BinaryWriter writer, BossState boss)
        {
            writer.Write((ushort)boss.Boss);
            writer.Write((ushort)boss.Place.X);
            writer.Write((ushort)boss.Place.Y);
            writer.Write((ushort)boss.Place.Width);
            writer.Write((ushort)boss.Place.Height);
            writer.Write((byte)boss.Phase);
            writer.Write(boss.Since);
            writer.Write((byte)boss.Players);
            writer.Write(boss.Health);
            writer.Write(boss.PartHealth);
        }

        // What these are made of throws for what cannot be, which ReadAll knows.
        public static BossState ReadBoss(BinaryReader reader) => new BossState(reader.ReadUInt16(),
            new Area(reader.ReadUInt16(), reader.ReadUInt16(), reader.ReadUInt16(), reader.ReadUInt16()),
            (BossPhase)reader.ReadByte(), reader.ReadDouble(), reader.ReadByte(), reader.ReadInt32(), reader.ReadInt32());

        public static void Write(BinaryWriter writer, BossPart[] parts)
        {
            writer.Write((byte)parts.Length);
            foreach (BossPart part in parts)
            {
                writer.Write(part.Kind);
                writer.Write(part.Number);
                writer.Write(part.Health);
                writer.Write(part.X);
                writer.Write(part.Y);
            }
        }

        public static BossPart[] ReadBossParts(BinaryReader reader)
        {
            var parts = new BossPart[reader.ReadByte()];
            for (int i = 0; i < parts.Length; i++)
                parts[i] = new BossPart(reader.ReadByte(), reader.ReadByte(), reader.ReadInt32(), reader.ReadSingle(), reader.ReadSingle());
            return BossPart.Checked(parts);
        }

        public static void Write(BinaryWriter writer, BossAttack attack)
        {
            writer.Write(attack.Number);
            writer.Write((byte)attack.Move);
            writer.Write(attack.Target);
            writer.Write(attack.Begins);
            writer.Write(attack.FromX);
            writer.Write((byte)attack.Details.Count);
            foreach (float detail in attack.Details)
                writer.Write(detail);
        }

        public static BossAttack ReadBossAttack(BinaryReader reader)
        {
            int number = reader.ReadInt32(), move = reader.ReadByte(), target = reader.ReadInt32();
            double begins = reader.ReadDouble();
            float fromX = reader.ReadSingle();
            var details = new float[reader.ReadByte()];
            for (int i = 0; i < details.Length; i++)
                details[i] = reader.ReadSingle();
            return new BossAttack(number, move, target, begins, fromX, details);
        }

        public static void Write(BinaryWriter writer, BossLoss loss)
        {
            writer.Write(loss.HitsLeft);
            writer.Write(loss.HealthShareLeft);
            writer.Write((byte)loss.Deed);
            writer.Write(loss.Count);
            writer.Write(loss.Helper);
            writer.Write(loss.Helped);
        }

        public static BossLoss ReadBossLoss(BinaryReader reader) => new BossLoss(reader.ReadInt32(), reader.ReadSingle(),
            reader.ReadByte(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());

        /// <summary>All of a blow but its player, who is told before it or is the one who asks.</summary>
        public static void Write(BinaryWriter writer, Blow blow)
        {
            writer.Write(blow.Use);
            writer.Write((ushort)blow.Held);
            writer.Write((ushort)blow.Weapon);
            writer.Write(blow.X);
            writer.Write(blow.Y);
            writer.Write(blow.DirX);
            writer.Write(blow.DirY);
            writer.Write(blow.Time);
            writer.Write((byte)blow.Strength);
            writer.Write(blow.Size);
            writer.Write(blow.FacesLeft);
            writer.Write(blow.IsBig);
            Write(writer, blow.Thread);
            if (!blow.Thread.IsNothing)
            {
                writer.Write(blow.MovesX);
                writer.Write(blow.MovesY);
            }
            writer.Write((byte)blow.Aims.Count);
            foreach (HitTarget aim in blow.Aims)
            {
                writer.Write(!aim.IsNobody);
                if (!aim.IsNobody)
                    Write(writer, aim);
            }
        }

        public static Blow ReadBlow(BinaryReader reader, int player)
        {
            int use = reader.ReadInt32();
            // Throws for what this game does not know.
            ItemKind held = Item.Of((ItemKind)reader.ReadUInt16()).Kind, weapon = Item.Of((ItemKind)reader.ReadUInt16()).Kind;
            float x = ReadNumber(reader), y = ReadNumber(reader);
            (float dirX, float dirY) = weapon == ItemKind.LongSting ? (ReadNumber(reader), ReadNumber(reader)) : ReadWay(reader);
            double time = ReadTime(reader);
            int strength = reader.ReadByte();
            float size = ReadNumber(reader);
            bool facesLeft = PackedRecord.ReadYesOrNo(reader);
            bool isBig = PackedRecord.ReadYesOrNo(reader);
            ThreadEnd thread = ReadThreadEnd(reader);
            // Whatever numbers these are: with a wrong one it is an ordinary use (ThreadMoves).
            float movesX = thread.IsNothing ? 0 : reader.ReadSingle(), movesY = thread.IsNothing ? 0 : reader.ReadSingle();
            var aims = new HitTarget[ReadUpTo(reader, TenDrops.Count)];
            for (int i = 0; i < aims.Length; i++)
                aims[i] = PackedRecord.ReadYesOrNo(reader) ? ReadTarget(reader) : default;
            return new Blow(player, use, held, weapon, x, y, dirX, dirY, time, strength, size, facesLeft, isBig, aims, thread, movesX, movesY);
        }

        // Whoever makes a flight of it needs one that leads somewhere.
        private static (float X, float Y) ReadWay(BinaryReader reader)
        {
            float x = ReadNumber(reader), y = ReadNumber(reader);
            return ShotPath.Way(x, y) != (0f, 0f) ? (x, y) : throw new InvalidDataException("That leads nowhere.");
        }

        public static void Write(BinaryWriter writer, HelperState helper)
        {
            writer.Write(helper.Owner);
            writer.Write((ushort)helper.Weapon);
            writer.Write(helper.X);
            writer.Write(helper.Y);
            writer.Write(helper.FacesLeft);
            writer.Write((byte)helper.Mood);
            writer.Write(helper.Since);
            writer.Write(helper.Steams);
            writer.Write(helper.SentTo.HasValue);
            if (helper.SentTo is Spot spot)
                Write(writer, spot);
            writer.Write(helper.Number);
            writer.Write((ushort)helper.Carries);
            if (helper.Mood is HelperMood.Hauls or HelperMood.Holds)
                writer.Write(helper.TakenMob);
        }

        public static void Write(BinaryWriter writer, SleepyBell bell)
        {
            writer.Write(bell.X);
            writer.Write(bell.Y);
            writer.Write((byte)bell.Mood);
            writer.Write(bell.Since);
            writer.Write(bell.Floats);
        }

        public static SleepyBell ReadBell(BinaryReader reader) => new SleepyBell(ReadNumber(reader), ReadNumber(reader),
            (BellMood)ReadUpTo(reader, (int)BellMood.Returns), ReadTime(reader), PackedRecord.ReadYesOrNo(reader));

        public static void Write(BinaryWriter writer, HungLamp lamp)
        {
            writer.Write(lamp.Player);
            writer.Write(lamp.X);
            writer.Write(lamp.Y);
            writer.Write(lamp.Since);
        }

        public static HungLamp ReadHungLamp(BinaryReader reader) =>
            new HungLamp(reader.ReadInt32(), ReadNumber(reader), ReadNumber(reader), ReadTime(reader));

        public static void Write(BinaryWriter writer, MothSwarm swarm)
        {
            writer.Write(swarm.Friend);
            writer.Write((byte)swarm.Moths);
            writer.Write((byte)swarm.Stops);
            writer.Write(swarm.Until);
        }

        public static MothSwarm ReadSwarm(BinaryReader reader)
        {
            int friend = reader.ReadInt32();
            byte moths = ReadUpTo(reader, PorchLight.MostMoths), stops = ReadUpTo(reader, PorchLight.MostStopped);
            if (stops == 0 || stops > moths)
                throw new InvalidDataException("No swarm is like that.");
            return new MothSwarm(friend, moths, stops, ReadTime(reader));
        }

        public static HelperState ReadHelper(BinaryReader reader)
        {
            int owner = reader.ReadInt32();
            var weapon = (ItemKind)reader.ReadUInt16();
            HelperKind kind = HelperKind.Find(weapon);
            if (kind == null)
                throw new InvalidDataException("That weapon calls no Helper.");
            float x = ReadNumber(reader), y = ReadNumber(reader);
            bool facesLeft = PackedRecord.ReadYesOrNo(reader);
            var mood = (HelperMood)ReadUpTo(reader, (int)HelperMood.Climbs);
            bool hasMob = mood is HelperMood.Hauls or HelperMood.Holds;
            if ((mood is HelperMood.Hides or HelperMood.Climbs || hasMob) && kind != HelperKind.ColdNose
                || kind == HelperKind.ColdNose && mood is HelperMood.Sits or HelperMood.Whistles or HelperMood.Flies)
                throw new InvalidDataException("This Helper cannot do that.");
            double since = ReadTime(reader);
            byte steams = reader.ReadByte();
            Spot? sentTo = PackedRecord.ReadYesOrNo(reader) ? ReadSpot(reader) : (Spot?)null;
            if (mood == HelperMood.Hides && sentTo.HasValue)
                throw new InvalidDataException("A hidden Helper has no order.");
            byte number = ReadUpTo(reader, kind.Many - 1);
            var carries = (ItemKind)reader.ReadUInt16();
            // Item.Of throws for what this game does not know.
            bool canFetch = kind.Fetches || kind == HelperKind.ColdNose && mood is HelperMood.Walks or HelperMood.Climbs;
            if (carries != ItemKind.None && (!canFetch || Item.Of(carries) == null))
                throw new InvalidDataException("It carries nothing like that.");
            int mob = hasMob ? reader.ReadInt32() : 0;
            if (hasMob && mob <= 0)
                throw new InvalidDataException("It has no such Mob.");
            return new HelperState(owner, weapon, x, y, facesLeft, mood, since, steams, sentTo, number, carries, mob);
        }

        public static void Write(BinaryWriter writer, LittleState uncle)
        {
            writer.Write(uncle.Owner);
            writer.Write((byte)uncle.Shape);
            Write(writer, uncle.From);
            writer.Write((byte)uncle.Wide);
            writer.Write(uncle.X);
            writer.Write(uncle.Y);
            writer.Write(uncle.FacesLeft);
            writer.Write((byte)uncle.Mood);
            writer.Write(uncle.Since);
            writer.Write((byte)uncle.Health);
        }

        public static LittleState ReadUncle(BinaryReader reader)
        {
            int owner = reader.ReadInt32();
            var shape = (LittleShape)ReadUpTo(reader, (int)LittleShape.Bridge);
            Spot from = ReadSpot(reader);
            int wide = ReadUpTo(reader, LittleHole.MostWide);
            float x = ReadNumber(reader), y = ReadNumber(reader);
            bool facesLeft = PackedRecord.ReadYesOrNo(reader);
            var mood = (LittleMood)ReadUpTo(reader, (int)LittleMood.Waits);
            double since = ReadTime(reader);
            return new LittleState(owner, shape, from, wide, x, y, facesLeft, mood, since, ReadUpTo(reader, LittleUncle.GuardHealth));
        }

        /// <summary>All of a bat but its player.</summary>
        public static void Write(BinaryWriter writer, StoneBat bat)
        {
            writer.Write(bat.X);
            writer.Write(bat.Y);
            writer.Write(bat.DirX);
            writer.Write(bat.DirY);
            writer.Write(bat.FacesLeft);
            writer.Write(bat.Leaves);
            writer.Write(bat.Skips);
        }

        public static StoneBat ReadBat(BinaryReader reader, int player)
        {
            float x = ReadNumber(reader), y = ReadNumber(reader);
            (float dirX, float dirY) = ReadWay(reader);
            return new StoneBat(player, x, y, dirX, dirY, PackedRecord.ReadYesOrNo(reader), ReadTime(reader), reader.ReadInt32());
        }

        public static void Write(BinaryWriter writer, HitTarget target)
        {
            writer.Write((byte)target.On);
            writer.Write(target.Number);
            if (target.On == HitOn.BossPart || target.On == HitOn.Mob)
                writer.Write(target.Part);
        }

        public static HitTarget ReadTarget(BinaryReader reader)
        {
            byte on = ReadUpTo(reader, (int)HitOn.LostThing);
            if (on == 0)
                throw new InvalidDataException("A hit is on something.");
            int number = reader.ReadInt32();
            return new HitTarget((HitOn)on, number, on == (byte)HitOn.BossPart || on == (byte)HitOn.Mob ? reader.ReadByte() : (byte)0);
        }

        /// <summary>The body may be nobody.</summary>
        public static void WriteMarks(BinaryWriter writer, HitTarget body, MarksOn marks)
        {
            writer.Write(!body.IsNobody);
            if (!body.IsNobody)
                Write(writer, body);
            writer.Write((ushort)marks.Counts.Count);
            foreach (HitCount one in marks.Counts)
            {
                writer.Write(one.Player);
                writer.Write((ushort)one.Weapon);
                writer.Write((byte)one.Count);
            }
            writer.Write((ushort)marks.Splinters.Count);
            foreach (Splinter one in marks.Splinters)
                WriteLasting(writer, one.Maker, one.Weapon, one.From, one.Until);
            writer.Write((ushort)marks.Growing.Count);
            foreach (GrowingBack one in marks.Growing)
                WriteLasting(writer, one.Player, one.Weapon, one.From, one.Until);
            writer.Write((ushort)marks.Addresses.Count);
            foreach (Address one in marks.Addresses)
            {
                writer.Write(one.Player);
                writer.Write(one.Until);
            }
        }

        public static (HitTarget Body, MarksOn Marks) ReadMarks(BinaryReader reader)
        {
            HitTarget body = PackedRecord.ReadYesOrNo(reader) ? ReadTarget(reader) : default;
            var marks = new MarksOn();
            for (int left = reader.ReadUInt16(); left > 0; left--)
            {
                (int player, ItemKind weapon, byte count) = (reader.ReadInt32(), ReadWeapon(reader), reader.ReadByte());
                if (count == 0)
                    throw new InvalidDataException("No hit is no count.");
                marks.Counts.Add(new HitCount(player, weapon, count));
            }
            for (int left = reader.ReadUInt16(); left > 0; left--)
            {
                (int maker, ItemKind weapon, double from, double until) = ReadLastingOf(reader);
                marks.Splinters.Add(new Splinter(maker, weapon, from, until));
            }
            for (int left = reader.ReadUInt16(); left > 0; left--)
            {
                (int player, ItemKind weapon, double from, double until) = ReadLastingOf(reader);
                marks.Growing.Add(new GrowingBack(player, weapon, from, until));
            }
            for (int left = reader.ReadUInt16(); left > 0; left--)
                marks.Addresses.Add(new Address(reader.ReadInt32(), ReadTime(reader)));
            return (body, marks);
        }

        private static void WriteLasting(BinaryWriter writer, int player, ItemKind weapon, double from, double until)
        {
            writer.Write(player);
            writer.Write((ushort)weapon);
            writer.Write(from);
            writer.Write(until);
        }

        private static (int, ItemKind, double, double) ReadLastingOf(BinaryReader reader) =>
            (reader.ReadInt32(), ReadWeapon(reader), ReadTime(reader), ReadTime(reader));

        private static ItemKind ReadWeapon(BinaryReader reader)
        {
            var weapon = (ItemKind)reader.ReadUInt16();
            return Weapon.Find(weapon) != null ? weapon : throw new InvalidDataException("There is no such weapon.");
        }

        public static void Write(BinaryWriter writer, HurtBy by)
        {
            writer.Write((byte)by.Of);
            writer.Write(by.Number);
            writer.Write(by.Which);
            writer.Write(by.Part);
        }

        public static HurtBy ReadHurtBy(BinaryReader reader)
        {
            byte of = ReadUpTo(reader, (int)HurtOf.Cactus);
            return of > 0 ? new HurtBy((HurtOf)of, reader.ReadInt32(), ReadTime(reader), reader.ReadByte())
                : throw new InvalidDataException("Something hurts.");
        }

        public static void Write(BinaryWriter writer, LifeNow life)
        {
            writer.Write((byte)life.State);
            writer.Write((ushort)life.Health);
            writer.Write((ushort)life.Most);
            writer.Write((byte)life.Light);
            writer.Write(life.Since);
            Write(writer, life.HealsAt);
            Write(writer, life.PassesAt);
            writer.Write(life.Rescue.HasValue);
            if (life.Rescue is Rescue rescue)
            {
                writer.Write(rescue.By);
                writer.Write(rescue.At);
                writer.Write(rescue.Takes);
            }
            Write(writer, life.DrinksAgainAt);
            writer.Write(life.LastCast);
        }

        private static void Write(BinaryWriter writer, double? time)
        {
            writer.Write(time.HasValue);
            if (time.HasValue)
                writer.Write(time.Value);
        }

        private static double? ReadTimeOrNone(BinaryReader reader) => PackedRecord.ReadYesOrNo(reader) ? ReadTime(reader) : (double?)null;

        public static LifeNow ReadLife(BinaryReader reader)
        {
            var state = (LifeState)reader.ReadByte();
            int health = reader.ReadUInt16(), most = reader.ReadUInt16(), light = reader.ReadByte();
            double since = ReadTime(reader);
            double? healsAt = ReadTimeOrNone(reader), passesAt = ReadTimeOrNone(reader);
            Rescue? rescue = PackedRecord.ReadYesOrNo(reader)
                ? new Rescue(reader.ReadInt32(), reader.ReadDouble(), reader.ReadDouble())
                : (Rescue?)null;
            return new LifeNow(state, health, most, light, since, healsAt, passesAt, rescue, ReadTimeOrNone(reader), reader.ReadInt32());
        }

        public static void Write(BinaryWriter writer, Body body)
        {
            writer.Write(body.X);
            writer.Write(body.Y);
            writer.Write(body.Width);
            writer.Write(body.Height);
        }

        public static Body ReadBody(BinaryReader reader) =>
            new Body(ReadNumber(reader), ReadNumber(reader), ReadNumber(reader), ReadNumber(reader));

        public static void Write(BinaryWriter writer, WeaponHit hit)
        {
            writer.Write(hit.Player);
            writer.Write(hit.Use);
            writer.Write(hit.Piece);
            writer.Write(hit.Flight);
            Write(writer, hit.Target);
            writer.Write(hit.Time);
        }

        public static WeaponHit ReadHit(BinaryReader reader)
        {
            int player = reader.ReadInt32(), use = reader.ReadInt32(), piece = reader.ReadInt32(), flight = reader.ReadInt32();
            return new WeaponHit(player, use, ReadTarget(reader), ReadTime(reader), piece, flight);
        }

        public static void Write(BinaryWriter writer, HitAnswer answer)
        {
            writer.Write((byte)answer.Refusal);
            writer.Write(answer.Damage);
            writer.Write((byte)answer.Light);
            writer.Write(answer.Opens);
        }

        public static HitAnswer ReadHitAnswer(BinaryReader reader) =>
            new HitAnswer(ReadHitRefusal(reader), reader.ReadInt32(), reader.ReadByte(), PackedRecord.ReadYesOrNo(reader));

        /// <summary>What is right as eight bits, then the numbers. A Spot that may not be there has a yes or no before it.</summary>
        public static void Write(BinaryWriter writer, RoomReport report)
        {
            bool[] bits = { report.HasDoor, report.HasLight, report.HasTable, report.HasChair, report.WallsClosed, report.BackWallsComplete, report.TooLarge, report.InBossPlace };
            int all = 0;
            for (int i = 0; i < bits.Length; i++)
                all |= bits[i] ? 1 << i : 0;
            writer.Write((byte)all);
            writer.Write((ushort)report.Size);
            writer.Write((ushort)report.Height);
            writer.Write((byte)(report.SickDistance ?? 0));
            Write(writer, report.NearestGap);
            Write(writer, report.NearestMissingBack);
            writer.Write((byte)report.Resident);
            writer.Write(report.MovedInBright);
            writer.Write((byte)report.WaitingResident);
        }

        public static RoomReport ReadReport(BinaryReader reader, Spot door)
        {
            byte bits = reader.ReadByte();
            bool Has(int bit) => (bits & 1 << bit) != 0;
            var report = new RoomReport
            {
                Door = door,
                HasDoor = Has(0),
                HasLight = Has(1),
                HasTable = Has(2),
                HasChair = Has(3),
                WallsClosed = Has(4),
                BackWallsComplete = Has(5),
                TooLarge = Has(6),
                InBossPlace = Has(7),
                Size = reader.ReadUInt16(),
                Height = reader.ReadUInt16()
            };
            byte sick = ReadUpTo(reader, RoomCheck.SickNear);
            report.SickDistance = sick == 0 ? (int?)null : sick;
            report.NearestGap = ReadSpotOrNone(reader);
            report.NearestMissingBack = ReadSpotOrNone(reader);
            report.Resident = ReadResident(reader);
            report.MovedInBright = reader.ReadInt64();
            report.WaitingResident = ReadResident(reader);
            if (report.Size > RoomCheck.Most || report.Height > report.Size || report.MovedInBright < 0
                || report.MovedInBright > 0 != (report.Resident != ResidentKind.None))
                throw new InvalidDataException("There is no such room.");
            return report;
        }

        private static ResidentKind ReadResident(BinaryReader reader) => (ResidentKind)ReadUpTo(reader, (int)ResidentKind.Peg);

        private static void Write(BinaryWriter writer, Spot? spot)
        {
            writer.Write(spot.HasValue);
            if (spot.HasValue)
                Write(writer, spot.Value);
        }

        private static Spot? ReadSpotOrNone(BinaryReader reader) => PackedRecord.ReadYesOrNo(reader) ? ReadSpot(reader) : (Spot?)null;

        public static HitRefusal ReadHitRefusal(BinaryReader reader) => (HitRefusal)ReadUpTo(reader, (int)HitRefusal.HeldFast);

        /// <summary>One or more, and never more than a list may have.</summary>
        public static T[] ReadHits<T>(BinaryReader reader, Func<BinaryReader, T> one)
        {
            int count = reader.ReadByte();
            if (count == 0 || count > WorldGuest.MostHits)
                throw new InvalidDataException("There is no such list of hits.");
            var all = new T[count];
            for (int i = 0; i < count; i++)
                all[i] = one(reader);
            return all;
        }

        public static Block ReadBlock(BinaryReader reader)
        {
            var kind = (BlockKind)reader.ReadUInt16();
            var wall = (WallKind)reader.ReadUInt16();
            var shape = (BlockShape)reader.ReadByte();
            byte marks = reader.ReadByte();
            if (!BlockType.IsKnown(kind) || wall > Block.NewestWall || shape > Block.NewestShape || marks > Block.EveryMark)
                throw new InvalidDataException("There is no such Block.");
            return new Block(kind, shape, wall, marks, ReadUpTo(reader, Block.LastColour), ReadUpTo(reader, Block.LastColour));
        }
    }
}
