using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The Host's end of everything that is said about the World. It hears what Guests ask, decides it by the rules, and
    /// tells everybody what they must know. The bytes it hands out go to that Guest on one reliable way that keeps the
    /// order. Nothing a Guest sends is believed, and nothing they send makes it throw.
    /// Use it from one thread.
    /// </summary>
    public sealed partial class WorldHost
    {
        /// <summary>The longest message a Guest may send. A character with a full bag is far shorter.</summary>
        public const int MostBytes = 65_536;

        // One swing cuts a column of 2 Blocks, and with better picks of 3 (docs/sandbox/world.md, section 1).
        private const int MostInASwing = 3;

        /// <summary>
        /// Allow the best ordinary gear and potions, in percent. Dirty Fingernails adds its own allowance
        /// only on eligible ground while worn. A successful Spot costs a third of a swing.
        /// </summary>
        private const int MostFaster = 75;

        /// <summary>
        /// So many seconds of asking are saved up, for what was asked in good time and comes all at once after the line
        /// stood still. So long the Host remembers where they were, too: they have walked on since.
        /// </summary>
        private const double SavedUp = 1.5;

        // How often a person can ask in a second: to dig, place and pick up, which goes on while a button is held, and
        // for all else, which is a press each time.
        private const double QuickASecond = 45, PressesASecond = 15;

        // The same for weapons, apart from the rest: whoever fights may dig at the same time. The quickest weapon asks
        // four times a second, and its hits go ten times a second at most. WeaponHost knows each weapon's own pace.
        private const double BlowsASecond = 30;

        private sealed class Guest
        {
            /// <summary>The Host's own player. Their World, objects and bag are the true ones, so they are told of none.</summary>
            public bool IsOfTheHost;
            public Guid Visit;
            public bool KnowsVisitIsSaved;
            // The loose Items they were told of.
            public readonly HashSet<int> Loose = new HashSet<int>();
            // What is saved up: seconds of digging, quick requests and presses. And when that was counted last.
            public double Digging = SavedUp, Quick = SavedUp * QuickASecond, Presses = SavedUp * PressesASecond,
                Blows = SavedUp * BlowsASecond, Counted;
            public Action<byte[]> Send;
            // Told apart from every other stay, so that what is still on its way from the last one is not taken for this.
            public ushort Stay;
            public bool WasRefused;
            // Null until they were let in.
            public SavedCharacter Who;
            public ChunkSender Chunks;
            public bool FacesLeft;
            public readonly StillWatch Still = new StillWatch();
            // The Helpers they were told of last, and when they may hear again where those are.
            public HelperState[] Helpers = Array.Empty<HelperState>();
            public double HelpersNext;
            // The same of the Sleepy Bells.
            public (int, SleepyBell)[] Bells = Array.Empty<(int, SleepyBell)>();
            public double BellsNext;
            // The enemy they hit last themselves, and when. How many moths they were shown, and when they may hear again.
            public (int Enemy, double At)? HitLast;
            public int MothsTold;
            public double MothsNext;
            /// <summary>Where the traps saw them at their step before, or null.</summary>
            public Body? TrapFrom;
            // Where the Host has seen them, and from when on. Oldest first.
            private readonly List<(double From, Body Body)> seen = new List<(double, Body)>();
            public int LastRequest;
            public int LastDash = int.MinValue;
            public double LastDashAt = double.NegativeInfinity;
            public double HandChanges = SavedUp * PressesASecond;
            public HomeHold Trip;
            public readonly Dictionary<Guest, HomeSign> HomeWatchers = new Dictionary<Guest, HomeSign>();
            public HandMotion Swing;
            public readonly Dictionary<Guest, HandMotion> WatchingHand = new Dictionary<Guest, HandMotion>();
            // The Version of their bag that they were told of.
            public int BagTold;
            // The Mobs they know, as they were told of them last, and when they may hear again where those are.
            public readonly Dictionary<int, MobState> Mobs = new Dictionary<int, MobState>();
            public double MobsNext;
            public double NightTwinsNext;
            // When the Lost Postman of the Night came to them last.
            public double MetPostman;
            // The bees and coins they know.
            public readonly HashSet<int> Bees = new HashSet<int>(), Coins = new HashSet<int>();
            // Null until they were let in. How everybody was told of it last, and which attacks hit them a moment ago.
            public Vitals Life;
            public LifeNow LifeTold;
            public double? CoatSince;
            // What everybody was told that they wear, and the Version of their bag at that time.
            public readonly SortedDictionary<WearPlace, Thing> WornTold = new SortedDictionary<WearPlace, Thing>();
            public int? WornVersion;
            // A new listener already has ordinary footsteps and an unlit Fuse.
            public (bool Silent, double Until) FeetTold;
            public double FuseUntil;
            public (Body At, double Since)? Breath;
            /// <summary>What they look like during this visit. Null until they were let in.</summary>
            public Face? Face;
            public readonly HashSet<HurtBy> HurtBefore = new HashSet<HurtBy>();
            // How often the Host hurt them by itself.
            public int HurtsByHost;
            // The last of their uses that took their Light.
            public int LastCast = LifeNow.NoCast;
            // See WorldHost.Falling: the Light on its way to a friend, who brings them back, the boss in whose fight they
            // fell, the lamp they wake at whatever they touched last, and from when on they may shove again.
            public double? PassesAt;
            public Rescue? Rescue;
            public int? Fight;
            public Spot? WakesAt;
            public double ShovesFrom;
            // Where they stood on the ground last.
            public Body? SafeGround;
            // The place they were sent to, until their PC says that they are there. 0 if there is none.
            public int SentTo;
            // What their thread is tied to, and by which request.
            public ThreadEnd Thread;
            public bool DropHand;
            public int LitDrops;
            public double? LightingFrom;
            // The door whose card they have open.
            public RoomWatch Watch;
            // Their shop: never saved, and gone with them. CounterDay: of which day they were told last.
            public bool ShopIsOpen;
            public ResidentKind ShopWith;
            public ShopClosed ShopWhy;
            public double? KeepSalesUntil;
            public long CounterDay;
            public readonly JustSold Sold = new JustSold();
            // The last that ended, and when.
            public ThreadEnd ThreadBefore;
            public double ThreadEnded;
            public int ThreadNumber;
            // From when on they may tie one again after a cut, from when on a thread may be tied to them, and until when
            // they are pulled at the longest.
            public double HoldsAgainFrom, HeldAgainFrom, PulledUntil;

            /// <summary>Whether this Chunk is theirs now: they have it, or will before anything sent from now on arrives.</summary>
            public bool Has(Chunk chunk) => !IsOfTheHost && Chunks.HasSent(chunk);

            public bool Stands => Life?.State == LifeState.Stands;

            /// <summary>Where the Host sees them. Null until the game has said so.</summary>
            public Body? Seen => seen.Count == 0 ? (Body?)null : seen[seen.Count - 1].Body;

            public void See(Body body, double now)
            {
                if (seen.Count > 0 && seen[seen.Count - 1].From == now)
                    seen.RemoveAt(seen.Count - 1);
                seen.Add((now, body));
                ForgetWhereTheyWere(now);
            }

            /// <summary>They are somewhere else at once, and were nowhere before: nobody asks from the old place.</summary>
            public void Put(Body body, double now, int number)
            {
                Breath = null;
                seen.Clear();
                See(body, now);
                SafeGround = body;
                Swing = null;
                SentTo = number;
                // They crossed nothing and came into nothing on the way.
                TrapFrom = null;
            }

            /// <summary>
            /// Of all places where the Host saw them a moment ago, the nearest to this one. Before it has seen them at
            /// all they are nowhere, which is too far from everything.
            /// </summary>
            public Body SeenNear(float x, float y, double now)
            {
                ForgetWhereTheyWere(now);
                return seen.Select(one => one.Body).OrderBy(body => (body.X - x) * (body.X - x) + (body.Y - y) * (body.Y - y))
                    .DefaultIfEmpty(new Body(float.NaN, float.NaN, 0, 0)).First();
            }

            // A delayed hit can arrive after the striker has moved again.
            public Body SeenAt(double at)
            {
                for (int i = seen.Count - 1; i > 0; i--)
                    if (seen[i].From <= at)
                        return seen[i].Body;
                return seen[0].Body;
            }

            // They were at each place until they were at the next.
            private void ForgetWhereTheyWere(double now)
            {
                while (seen.Count > 1 && seen[1].From < now - SavedUp)
                    seen.RemoveAt(0);
            }

            public void SaveUp(double now)
            {
                double passed = Math.Max(0, now - Counted);
                Counted = now;
                HandChanges = Math.Min(SavedUp * PressesASecond, HandChanges + passed * PressesASecond);
                Digging = Math.Min(SavedUp, Digging + passed);
                Quick = Math.Min(SavedUp * QuickASecond, Quick + passed * QuickASecond);
                Presses = Math.Min(SavedUp * PressesASecond, Presses + passed * PressesASecond);
                Blows = Math.Min(SavedUp * BlowsASecond, Blows + passed * BlowsASecond);
            }
        }

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly LooseItems loose;
        private readonly Visits visits;
        private readonly BlockHost blocks;
        private readonly ObjectHost things;
        private readonly Dictionary<int, Guest> guests = new Dictionary<int, Guest>();
        private ushort stays;
        private double clock;

        /// <summary>
        /// bosses: SavedWorld.Bosses. Whoever opens a saved World must give it. Without it nothing that a boss leaves is saved,
        /// and the ground of a fight that broke off never goes back. So it is with lamps, SavedWorld.Lamps, with finds,
        /// SavedWorld.Finds, and with plan and id, which say what grows again and what the World maker laid into its chests. And with
        /// rooms, SavedWorld.Rooms, for who lives where.
        /// </summary>
        public WorldHost(World world, WorldObjects objects, LooseItems loose, Visits visits, ThreadTuning threads = null,
            Func<ItemKind, Weapon> weapons = null, LastLamps lamps = null, WorldBosses bosses = null,
            WorldFinds finds = null, WorldPlan plan = null, Guid id = default, WorldRooms rooms = null, WorldResidents residents = null,
            WorldShop shop = null, WorldNight night = null, Area? stallPlot = null)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.loose = loose ?? throw new ArgumentNullException(nameof(loose));
            this.visits = visits ?? throw new ArgumentNullException(nameof(visits));
            this.lamps = lamps ?? new LastLamps();
            lasting = bosses ?? new WorldBosses(new WorldClock());
            this.finds = finds ?? new WorldFinds();
            this.plan = plan;
            this.id = id;
            this.rooms = rooms ?? new WorldRooms(world, objects, new WorldClock());
            this.rooms.IsBossPlace = IsBossPlace;
            this.rooms.Coming = WhoIsComing;
            this.rooms.Moved += () => checkWay = true;
            this.residents = residents ?? WorldResidents.From(plan, world, objects, this.rooms);
            this.shop = shop ?? new WorldShop();
            Counters = ResidentCounter;
            this.night = night ?? new WorldNight();
            this.stallPlot = ValidatePlot(world, stallPlot) ?? FindStallPlot(world, plan);
            objects.Removed += (it, kept) => checkPocket = true;
            objects.Added += it => checkWay = true;
            objects.Removed += (it, kept) => checkWay = true;
            regrowth = new Regrowth(objects, plan);
            blocks = new BlockHost(world, objects, loose) { IsLent = IsLent };
            things = new ObjectHost(objects, loose);
            falls = new LooseFalls(world, objects, loose, IsKept, IsLent);
            falls.Trickle += at => TellCue(WorldCue.Trickle, at);
            falls.Lands += at => TellCue(WorldCue.Lands, at);
            falls.Lands += LiftsLetters;
            falls.ComesThrough += ComesDownOn;
            falls.MakesRoom = MakeRoom;
            threadTuning = threads ?? new ThreadTuning();
            threadsOnBlocks = new ThreadHost(world, threadTuning);
            MobsThere = new MobsThere(MobActs);
            Weapons = new WeaponHost(objects.Lamps, objects.Boxes, weapons);
            Weapons.Helpers.NoseRemoved += DropNose;
            Weapons.Stings.Changed += TellLineMarks;
            // The last game may have ended in the middle of a boss fight, by a crash. Before anybody is here, and before the
            // first save.
            GroundGoesBackNow();
            if (plan != null)
                HushLeavesHisLamp(new HushHall(plan.Belfry));
            FindHome();
            ReturnOnOpening();
        }

        /// <summary>For a World that was opened or made: everything of it that is saved.</summary>
        public WorldHost(SavedWorld saved, ThreadTuning threads = null, Func<ItemKind, Weapon> weapons = null, Area? stallPlot = null)
            : this((saved ?? throw new ArgumentNullException(nameof(saved))).World, saved.Objects, saved.Loose, saved.Visits, threads, weapons,
                saved.Lamps, saved.Bosses, saved.Finds, saved.Plan, saved.Id, saved.Rooms, saved.Residents, saved.Shop)
        {
            personal = saved.Personal;
            traps = saved.Traps;
            quests = saved.Quests;
            been = saved.Been;
            advicePlaces = AdvicePlaces.Of(saved.World, saved.Plan);
            night = saved.Night;
            named = saved.Named;
            beds = saved.Beds;
            this.stallPlot = ValidatePlot(world, stallPlot) ?? FindStallPlot(world, plan);
            // Before anybody comes in and hears of them.
            if (this.stallPlot != null)
                TendCross();
            else
                night.HasNoStall();
        }

        /// <summary>
        /// Somebody's PC is there. player is a number of the caller's choice, and send takes the bytes to that PC. They
        /// are in the World only after their Hello.
        /// </summary>
        public void Connect(int player, Action<byte[]> send)
        {
            if (send == null)
                throw new ArgumentNullException(nameof(send));
            LetGoOfTheLost();
            guests.Add(player, new Guest { Send = Telling(send), Stay = ++stays, Counted = clock });
        }

        // How many messages are being sent just now, one inside the other, and who was lost meanwhile.
        private int telling;
        private readonly Queue<int> lost = new Queue<int>();

        private Action<byte[]> Telling(Action<byte[]> send) => message =>
        {
            telling++;
            try
            {
                send(message);
            }
            finally
            {
                telling--;
            }
        };

        // Until nobody is left: the others hear of it, and one of them may be lost over that. A number that stayed in here
        // would throw out whoever has it next.
        private void LetGoOfTheLost()
        {
            while (lost.Count > 0)
                LetGo(lost.Dequeue());
        }

        /// <summary>
        /// Lets the Host's own player in, who stands there, and gives the end through which they ask, as every Guest does.
        /// Null if that character is here already.
        /// </summary>
        public WorldGuest JoinHere(int player, SavedCharacter character, Body there)
        {
            LetGoOfTheLost();
            if (guests.ContainsKey(player))
                throw new ArgumentException("Somebody has that number.", nameof(player));
            var visit = Guid.NewGuid();
            if (visits.Enter(character, visit) == Entered.AlreadyHere)
                return null;
            var guest = new Guest { IsOfTheHost = true, Who = character, Visit = visit, Stay = ++stays, Counted = clock };
            WorldGuest end = WorldGuest.OfTheHost(player, character, world, objects, guest.Stay, message => Hear(player, message));
            guest.Send = Telling(end.Hear);
            // They have all the ground at once, so they may ask at once.
            guest.See(there, clock);
            guests.Add(player, guest);
            // Entering has settled what they were owed.
            character.LearnBag();
            TellLoose();
            foreach (int id in loose.Ids)
                if (loose.IsThereFor(id, player) && guest.Loose.Add(id))
                    guest.Send(About(id));
            TellAllThatStands(guest);
            TellAllThreads(guest);
            TellAllBosses(guest);
            TellAllTaken(guest);
            TellAllBalls(guest);
            TellAllRollers(guest);
            TellAllConkers(guest);
            TellAllIce(guest);
            TellAllFalls(guest);
            TellAllPersonal(guest);
            ComesToLife(guest);
            TellQuests(guest);
            TellAllTraps(guest);
            TellAdvice(guest);
            TellAllNight(guest);
            CameIn?.Invoke(player);
            return end;
        }

        /// <summary>Somebody was let in. Save the World at once: before that their PC may not save their character.</summary>
        public event Action<int> CameIn;

        /// <summary>
        /// This player threw what is loose under this id now, towards a place. Let it fly there, and say with
        /// LooseItems.MoveTo where it comes to rest.
        /// </summary>
        public event Action<int, int, float, float> Thrown;

        /// <summary>
        /// They left, or the connection broke. The World keeps their bag, and forgets all else. If a message is being sent
        /// just now, it is done with the next Tick: else some would hear first that they are gone, and then something of them.
        /// </summary>
        public void Disconnect(int player)
        {
            if (telling > 0)
                lost.Enqueue(player);
            else
                LetGo(player);
        }

        private void LetGo(int player)
        {
            if (!guests.TryGetValue(player, out Guest guest))
                return;
            bool carriedBun = bunCarrier == player;
            guests.Remove(player);
            guest.Trip = null;
            TellHomeSigns(player, guest);
            foreach (Guest owner in guests.Values)
            {
                owner.HomeWatchers.Remove(guest);
                owner.WatchingHand.Remove(guest);
            }
            StopWatching(guest);
            LeaveCamels(player);
            blocks.Forget(player);
            things.Forget(player);
            threadsOnBlocks.Forget(player);
            runningSpits.RemoveAll(one => one.Player == player);
            ForgetFrost(player);
            Weapons.Forget(player);
            TakingPart.Forget(player);
            foreach ((int Mob, int Player) hit in ownHits.Keys.Where(one => one.Player == player).ToList())
                ownHits.Remove(hit);
            Weapons.Flames.Forget(player);
            fires.Forget(player);
            jars.Forget(player);
            leaps.RemoveAll(leap => leap.Player == player);
            helperTrails.Remove(player);
            ForgetLoads(player);
            LetGoOfTakenBy(player);
            kickers.Remove(player);
            RemoveBonesOf(player);
            RemoveLinesOf(player);
            RemoveRollersOf(player);
            ReturnHead(player);
            RemoveConker(player);
            if (guest.Who == null)
                return;
            LeavesLife(player, guest);
            EndThread(player, guest);
            EndThreadsOn(ThreadEnd.OnPlayer(player));
            EndSnaresOn(player, SnareEnd.Over);
            int? thief = Thefts.ThiefOf(guest.Who.Id);
            visits.Leave(guest.Who.Id);
            EmptyHanded(thief);
            TellWhatStands();
            if (carriedBun)
                DropBunOnDisconnect();
        }

        /// <summary>Whether they were let in.</summary>
        public bool IsIn(int player) => guests.TryGetValue(player, out Guest guest) && guest.Who != null;

        /// <summary>Their character as the Host has it, which is the true one. Null if they were not let in.</summary>
        public SavedCharacter WhoIs(int player) => guests.TryGetValue(player, out Guest guest) ? guest.Who : null;

        /// <summary>Every Mob, so that nobody is built in. Looked through anew each time it is needed.</summary>
        public IEnumerable<Body> Mobs { get; set; } = Array.Empty<Body>();

        /// <summary>
        /// Where the Host sees this player now, and which way they look. Their own movement says it, not these messages.
        /// Whoever was sent to a lamp or beside a friend is there already, until their PC has heard of it.
        /// </summary>
        public void See(int player, Body body, bool facesLeft = false, bool jumped = false)
        {
            if (!guests.TryGetValue(player, out Guest guest) || guest.SentTo != 0)
                return;
            guest.See(body, clock);
            ObserveBreath(player, guest, jumped);
            if (guest.Trip != null && !HomeHold.Still(guest.Trip.Start, body))
                StopHome(guest, HomeResult.Cancelled);
            Weapons.Helpers.Of(player)?.Nose?.Observe(body, clock, jumped);
            guest.FacesLeft = facesLeft;
        }

        /// <summary>Whether they have stood still so long that nothing new comes to them.</summary>
        public bool HasStoodStill(int player) => guests.TryGetValue(player, out Guest guest) && guest.Still.HasStoodStill;

        /// <summary>
        /// Something of this character changed that is not in the bag, such as coins or what a boss gave. Say so at once.
        /// </summary>
        public void CharacterChanged(int player)
        {
            if (guests.TryGetValue(player, out Guest guest) && guest.Who != null)
                TellCharacter(guest);
        }

        /// <summary>
        /// Steps the Helpers, sends the Chunks whose turn it is, and what has changed of bags, loose Items, Mobs, Helpers and
        /// bosses. Call it several times a second. now is the Host's clock in seconds.
        /// </summary>
        public void Tick(double now)
        {
            double passed = Math.Max(0, now - clock);
            if (now > clock)
                clock = now;
            LetGoOfTheLost();
            NightPostmanLeaves();
            StepBoots();
            foreach (Guest guest in Everybody())
                if (guest.Seen is Body stands)
                    guest.Still.Passes(passed, stands.X, stands.Y);
            // First of all, so that nothing more of what they have walked away from goes to them.
            foreach (Guest guest in Everybody())
                LeaveBehind(guest);
            // Before the Chunks: so whatever comes after one is newer than it.
            GroundGoesBack();
            StepHome();
            Tell(falls.Step(clock));
            LetPlantsGrow(passed);
            RetryPocket();
            TellLoose();
            EndThreadsOnWhatIsGone();
            TendWakeThreads();
            WalkHome();
            TakeOldCoins();
            FollowTargets();
            foreach (var pair in guests)
                ObserveBreath(pair.Key, pair.Value);
            StepGates(passed);
            TendWhatStands();
            TendJelly();
            TendSand();
            TendSpins();
            TendTaken();
            StepBones();
            StepSpits();
            StepLines();
            TendJars(passed);
            StepHelpers(passed);
            StepQuests();
            StepUncles();
            StepBells(passed);
            StepMoths();
            StepLetters(passed);
            StepLostLetters(passed);
            FlashLamps();
            StepLeaps();
            StepBalls();
            StepRollers();
            StepPonds();
            StepConkers();
            StepIce();
            StepFires();
            TellMarks();
            TellWhatStands();
            PlayBoxes();
            LetThemLive();
            LetThemGetUp();
            ExpirePersonal(passed);
            StepCaravans(passed);
            StepTraps(passed);
            TendAdvice();
            StepNight(passed);
            StepNightPostman();
            TellBoots();
            TellBossesHealth();
            TellWorn();
            TellDoors();
            TellHands();
            StepGoingHome();
            foreach ((int player, Guest guest) in Players())
            {
                TendDrops(guest);
                TellBag(guest);
                TendCounter(guest);
                TellMobs(guest);
                TellBells(guest);
                TellHelpers(guest);
                TellCoins(guest);
                TellMoths(guest);
                // Saver and Saves say so to the character that entered.
                if (!guest.IsOfTheHost && !guest.KnowsVisitIsSaved && guest.Who.Visit == guest.Visit)
                {
                    guest.KnowsVisitIsSaved = true;
                    guest.Send(Messages.Write(MessageKind.VisitSaved, writer => writer.Write(guest.Visit.ToByteArray())));
                }
                if (!guest.IsOfTheHost && guest.Seen is Body seen)
                    for (byte[] packed; (packed = guest.Chunks.Next(seen, now, out Chunk chunk)) != null;)
                    {
                        guest.Send(Messages.Write(MessageKind.Chunk, writer =>
                        {
                            Messages.Write(writer, chunk);
                            writer.Write(packed);
                        }));
                        foreach (int id in loose.IdsIn(chunk).Where(id => loose.IsThereFor(id, player)))
                        {
                            guest.Loose.Add(id);
                            guest.Send(About(id));
                        }
                    }
            }
        }

        // The Chunks that are no longer near them, and what lies loose there, which comes again with its Chunk.
        private void LeaveBehind(Guest guest)
        {
            // The Host's own player has the World itself.
            if (guest.IsOfTheHost || !(guest.Seen is Body seen))
                return;
            IReadOnlyList<Chunk> left = guest.Chunks.Leave(seen);
            if (left.Count == 0)
                return;
            guest.Send(Messages.Write(MessageKind.Left, writer =>
            {
                writer.Write((ushort)left.Count);
                foreach (Chunk chunk in left)
                    Messages.Write(writer, chunk);
            }));
            foreach (int id in guest.Loose.Where(id => !loose[id].IsNothing && !guest.Has(Chunk.Of(loose.At(id)))).ToList())
            {
                guest.Loose.Remove(id);
                guest.Send(Gone(id));
            }
        }

        /// <summary>Something else than a request changed this Spot, such as an evil. Say so at once, each time.</summary>
        public void Changed(Spot spot) => TellChanged(spot, null);

        /// <summary>What this player's PC sent. A message that cannot be is dropped.</summary>
        public void Hear(int player, byte[] message)
        {
            if (!guests.TryGetValue(player, out Guest guest) || message == null || message.Length == 0 || message.Length > MostBytes)
                return;
            try
            {
                using BinaryReader reader = Messages.Open(message);
                Hear(player, guest, (MessageKind)message[0], reader);
            }
            catch (InvalidDataException)
            {
                // It changed nothing. The game goes on.
            }
        }

        private void Hear(int player, Guest guest, MessageKind kind, BinaryReader reader)
        {
            if (kind == MessageKind.Hello && guest.Who == null && !guest.WasRefused)
                LetIn(player, guest, reader);
            else if (guest.Who == null)
                return;
            else if (kind == MessageKind.ChunkAgain && !guest.IsOfTheHost)
                guest.Chunks.AskAgain(Messages.ReadAll(reader, Messages.ReadChunk));
            else
                Decide(player, guest, kind, reader);
        }

        // ---- Joining

        private void LetIn(int player, Guest guest, BinaryReader reader)
        {
            // Another version may have written everything behind this number in another way.
            ushort version;
            try
            {
                version = reader.ReadUInt16();
            }
            catch (EndOfStreamException)
            {
                return;
            }
            if (version != Messages.Version)
            {
                Refuse(guest, JoinRefusal.OtherVersion);
                return;
            }

            SavedCharacter character;
            try
            {
                character = SavedCharacter.Visitor(Messages.ReadRest(reader));
            }
            catch (SaveRefusedException)
            {
                Refuse(guest, JoinRefusal.CharacterUnreadable);
                return;
            }
            var visit = Guid.NewGuid();
            if (visits.Enter(character, visit) == Entered.AlreadyHere)
            {
                Refuse(guest, JoinRefusal.AlreadyHere);
                return;
            }

            guest.Who = character;
            character.LearnBag();
            guest.Visit = visit;
            guest.Chunks = new ChunkSender(world, objects);
            guest.BagTold = character.Bag.Version;
            guest.Send(Messages.Write(MessageKind.Welcome, writer =>
            {
                writer.Write(guest.Stay);
                writer.Write(player);
                writer.Write(visit.ToByteArray());
                PackedRecord.WritePart(writer, world.PackFacts());
                PackedRecord.WritePart(writer, character.Pack());
            }));
            TellAllThatStands(guest);
            TellAllThreads(guest);
            TellAllBosses(guest);
            TellAllTaken(guest);
            TellAllBalls(guest);
            TellAllRollers(guest);
            TellAllConkers(guest);
            TellAllIce(guest);
            TellAllFalls(guest);
            TellAllPersonal(guest);
            ComesToLife(guest);
            TellQuests(guest);
            TellAllTraps(guest);
            TellAdvice(guest);
            TellAllNight(guest);
            CameIn?.Invoke(player);
        }

        private static void Refuse(Guest guest, JoinRefusal why)
        {
            guest.WasRefused = true;
            guest.Send(Messages.Write(MessageKind.Refused, writer =>
            {
                writer.Write((byte)why);
                writer.Write(Messages.Version);
            }));
        }

        // ---- What they ask for

        // One rising number for all that a player asks, so each thing is done once, and in the order they did it.
        private void Decide(int player, Guest guest, MessageKind kind, BinaryReader reader)
        {
            // The whole message is read before anything is done, also before its number counts.
            (ushort stay, int number, float x, float y, (Action<Asked> does, bool closes)) = Messages.ReadAll(reader, r =>
                (r.ReadUInt16(), r.ReadInt32(), r.ReadSingle(), r.ReadSingle(),
                    kind == MessageKind.Home ? ReadHome(r) : kind == MessageKind.Shop ? ReadShop(r) : (ReadWish(kind, r), false)));
            if (stay != guest.Stay || number <= guest.LastRequest)
                return;
            guest.LastRequest = number;
            guest.SaveUp(clock);
            Body seen = guest.SeenNear(x, y, clock);
            if (kind == MessageKind.SwingHand || kind == MessageKind.DropHand)
            {
                does(new Asked(player, guest, number, seen, x, y, false));
                return;
            }
            bool isBlock = kind == MessageKind.Dig || kind == MessageKind.Place || kind == MessageKind.PlaceWall || kind == MessageKind.BreakWall, isQuick = isBlock || kind == MessageKind.PickUp;
            bool isFree = IsFree(kind) || closes;
            bool isBlow = kind >= MessageKind.Use && kind <= MessageKind.StopHeal || kind == MessageKind.HoldLamp || kind == MessageKind.PassLight || kind == MessageKind.StopPassing
                || kind == MessageKind.ReturnLetter || kind == MessageKind.CrossLine || kind == MessageKind.CastConker
                || kind == MessageKind.TakeShape || kind == MessageKind.Order || kind == MessageKind.Kick || kind == MessageKind.HitFlame;
            bool isTooFast = !isFree && (isQuick ? guest.Quick : isBlow ? guest.Blows : guest.Presses) < 1;
            if (!isTooFast && isQuick)
                guest.Quick--;
            else if (!isTooFast && !isFree && isBlow)
                guest.Blows--;
            else if (!isTooFast && !isFree)
                guest.Presses--;
            // Every request knows how to say no to one that comes too fast. Whoever has fallen gets the same no.
            isTooFast |= !guest.Stands && !MayBeAskedFallen(kind) && !closes;
            var asked = new Asked(player, guest, number, seen, x, y, isTooFast);
            // To a Block belongs what is truly there, a new thread ends the old one, and weapons have answers of their own:
            // those say no themselves.
            bool wears = kind is MessageKind.Wear or MessageKind.TakeOff;
            if (guest.Trip != null && !wears && InterruptsHome(kind))
                StopHome(guest, HomeResult.Cancelled);
            if (isTooFast && !isBlock && !isBlow && kind != MessageKind.Home && kind != MessageKind.Paint
                && kind != MessageKind.Shop && kind != MessageKind.Hold && kind != MessageKind.Pull)
                Finish(asked, Refusal.TooFast);
            else
                does(asked);
            if (wears)
                StopHomeAfterWearing(guest);
            TellWorn();
            TellLoose();
        }

        // Whoever lets go must always be able to.
        private static bool IsFree(MessageKind kind) => kind == MessageKind.LetGo || kind == MessageKind.ShakeOff || kind == MessageKind.EscapeNoose
            || kind == MessageKind.BreakOff || kind == MessageKind.StopHeal || kind == MessageKind.StopPassing || kind == MessageKind.Here
            || kind == MessageKind.StopWatching;

        // A Ghost may tidy its bag and choose a card. What it shot before it fell still hits.
        private static bool MayBeAskedFallen(MessageKind kind) => IsFree(kind) || kind == MessageKind.ToLamp || kind == MessageKind.Shove
            || kind == MessageKind.BeHit || kind == MessageKind.Hits || kind == MessageKind.ChooseCard || kind == MessageKind.MoveInBag
            || kind == MessageKind.Mark || kind == MessageKind.Wear || kind == MessageKind.TakeOff
            || kind == MessageKind.HideWear || kind == MessageKind.SortBag || kind == MessageKind.Sit;

        /// <summary>Who asks, under which number, and from where.</summary>
        private readonly struct Asked
        {
            public readonly int Player, Number;
            public readonly Guest Guest;
            /// <summary>Where the Host saw them when they asked, and where they were on their own PC.</summary>
            public readonly Body Seen, There;
            /// <summary>Or they have fallen, and may not ask for this.</summary>
            public readonly bool IsTooFast;

            public Bag Bag => Guest.Who.Bag;
            public bool IsFarFromThere => !Seen.IsWithin(BlockHost.Behind, There.X, There.Y);

            public Asked(int player, Guest guest, int number, Body seen, float x, float y, bool isTooFast)
            {
                Player = player;
                Guest = guest;
                Number = number;
                Seen = seen;
                IsTooFast = isTooFast;
                There = new Body(x, y, seen.Width, seen.Height);
            }
        }

        // What the rest of the message asks for. A new kind of request needs a line here and what it does.
        private Action<Asked> ReadWish(MessageKind kind, BinaryReader r)
        {
            switch (kind)
            {
                case MessageKind.Paint:
                    return ReadPaint(r);
                case MessageKind.DropHand:
                {
                    bool ready = PackedRecord.ReadYesOrNo(r);
                    return asked =>
                    {
                        asked.Guest.DropHand = ready;
                        TendDrops(asked.Guest, clear: !ready);
                    };
                }
                case MessageKind.SwingHand:
                {
                    HandMotion motion = HandMotion.Read(r);
                    return asked => SwingHand(asked, motion);
                }
                case MessageKind.Dig:
                {
                    Spot spot = Messages.ReadSpot(r);
                    Block saw = Messages.ReadBlock(r);
                    return asked => Dig(asked, spot, saw);
                }
                case MessageKind.Place:
                {
                    Spot spot = Messages.ReadSpot(r);
                    var shape = (BlockShape)Messages.ReadUpTo(r, (int)Block.NewestShape);
                    int place = r.ReadByte();
                    Thing thing = Messages.ReadThing(r);
                    return asked => Place(asked, spot, shape, place, thing);
                }
                case MessageKind.PlaceWall:
                {
                    Spot spot = Messages.ReadSpot(r);
                    WallKind wall = Messages.ReadWall(r);
                    return asked => PlaceWall(asked, spot, wall);
                }
                case MessageKind.BreakWall:
                {
                    Spot spot = Messages.ReadSpot(r);
                    WallKind saw = Messages.ReadWall(r);
                    return asked => BreakWall(asked, spot, saw);
                }
                case MessageKind.BeHit:
                {
                    HurtBy by = Messages.ReadHurtBy(r);
                    double struck = Messages.ReadTime(r);
                    return asked => BeHit(asked, by, struck);
                }
                case MessageKind.CrossLine:
                {
                    int thread = r.ReadInt32();
                    float fromX = r.ReadSingle(), fromY = r.ReadSingle(), toX = r.ReadSingle(), toY = r.ReadSingle();
                    return asked => CrossLine(asked, thread, fromX, fromY, toX, toY);
                }
                case MessageKind.Heal:
                {
                    int hurtsHeard = r.ReadInt32();
                    return asked => Heal(asked, hurtsHeard);
                }
                case MessageKind.StopHeal:
                    return StopHeal;
                case MessageKind.ToLamp:
                    return ToLamp;
                case MessageKind.Shove:
                    return Shove;
                case MessageKind.PassLight:
                    return PassLight;
                case MessageKind.StopPassing:
                    return StopPassing;
                case MessageKind.Here:
                {
                    int place = r.ReadInt32();
                    return asked => IsThere(asked, place);
                }
                case MessageKind.PutObject:
                {
                    Spot spot = Messages.ReadSpot(r);
                    int place = r.ReadByte();
                    Thing thing = Messages.ReadThing(r);
                    return asked => UseObject(asked, ObjectRequest.Place(asked.Number, spot, asked.There.X, asked.There.Y, place, thing));
                }
                case MessageKind.TakeObject:
                {
                    Spot spot = Messages.ReadSpot(r);
                    var saw = (ObjectKind)r.ReadByte();
                    return asked => UseObject(asked, ObjectRequest.Take(asked.Number, spot, asked.There.X, asked.There.Y, saw));
                }
                case MessageKind.Sit:
                {
                    double since = Messages.ReadTime(r);
                    Spot seat = Messages.ReadSpot(r);
                    byte bench = r.ReadByte();
                    return asked => Finish(asked, Sit(asked, since, seat, bench));
                }
                case MessageKind.UseDoor:
                {
                    Spot spot = Messages.ReadSpot(r);
                    bool open = PackedRecord.ReadYesOrNo(r);
                    return asked => UseObject(asked, ObjectRequest.UseDoor(asked.Number, spot, asked.There.X, asked.There.Y, open));
                }
                case MessageKind.BuyStall:
                {
                    ItemKind wanted = Item.Of((ItemKind)r.ReadUInt16()).Kind;
                    return asked => BuyStall(asked, wanted);
                }
                case MessageKind.WatchDoor:
                {
                    Spot spot = Messages.ReadSpot(r);
                    return asked => WatchDoor(asked, spot);
                }
                case MessageKind.StopWatching:
                    return asked =>
                    {
                        StopWatching(asked.Guest);
                        Finish(asked, Refusal.None);
                    };
                case MessageKind.Gather:
                {
                    Spot spot = Messages.ReadSpot(r);
                    var saw = (ObjectKind)r.ReadByte();
                    return asked => Gather(asked, spot, saw);
                }
                case MessageKind.Quest:
                    return ReadQuest(r);
                case MessageKind.UsePersonal:
                {
                    Guid key = Messages.ReadId(r);
                    byte slot = r.ReadByte();
                    Thing saw = slot == byte.MaxValue ? null : Messages.ReadSeen(r);
                    return asked => UsePersonal(asked, key, slot, saw);
                }
                case MessageKind.OpenChest:
                {
                    Spot spot = Messages.ReadSpot(r);
                    return asked => OpenChest(asked, spot);
                }
                case MessageKind.MoveInChest:
                {
                    Spot spot = Messages.ReadSpot(r);
                    Place from = Messages.ReadPlace(r), to = Messages.ReadPlace(r);
                    Thing saw = Messages.ReadSeen(r), sawThere = Messages.ReadSeen(r);
                    bool half = PackedRecord.ReadYesOrNo(r);
                    return asked => UseChest(asked, spot, chest => half
                        ? chest.MoveHalf(asked.Bag, from, saw, to, sawThere)
                        : chest.Move(asked.Bag, from, saw, to, sawThere));
                }
                case MessageKind.SendToOtherSide:
                {
                    Spot spot = Messages.ReadSpot(r);
                    Place from = Messages.ReadPlace(r);
                    Thing saw = Messages.ReadThing(r);
                    return asked => UseChest(asked, spot, chest => chest.Send(asked.Bag, from, saw));
                }
                case MessageKind.WholeChest:
                {
                    Spot spot = Messages.ReadSpot(r);
                    var wish = (ChestWish)Messages.ReadUpTo(r, (int)ChestWish.ForCrafting);
                    return asked => UseChest(asked, spot, chest => Do(chest, wish, asked.Bag));
                }
                case MessageKind.MoveInBag:
                {
                    int from = r.ReadByte(), to = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    bool half = PackedRecord.ReadYesOrNo(r);
                    return asked => UseBag(asked, half ? asked.Bag.MoveHalf(from, to, saw) : asked.Bag.Move(from, to, saw));
                }
                case MessageKind.Mark:
                {
                    int place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    bool favourite = PackedRecord.ReadYesOrNo(r);
                    return asked => UseBag(asked, asked.Bag.Mark(place, saw, favourite));
                }
                case MessageKind.Wear:
                {
                    int place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    WearPlace where = Messages.ReadWearPlace(r);
                    return asked => Wear(asked, place, saw, where);
                }
                case MessageKind.TakeOff:
                {
                    WearPlace where = Messages.ReadWearPlace(r);
                    Thing saw = Messages.ReadThing(r);
                    return asked => TakeOff(asked, where, saw);
                }
                case MessageKind.HideWear:
                {
                    WearPlace where = Messages.ReadWearPlace(r);
                    bool hidden = PackedRecord.ReadYesOrNo(r);
                    return asked => HideWear(asked, where, hidden);
                }
                case MessageKind.UseUp:
                {
                    int place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    return asked => UseUp(asked, place, saw);
                }
                case MessageKind.SortBag:
                    return asked =>
                    {
                        asked.Bag.Sort();
                        UseBag(asked, true);
                    };
                case MessageKind.Make:
                {
                    int recipe = r.ReadUInt16();
                    return asked => Craft(asked, chests =>
                    {
                        CraftAnswer answer = Crafting.Make(recipe, asked.Bag, chests, objects.StationsNear(asked.Seen));
                        // The price is taken: the station that stands there grows in the same step.
                        if (answer.Yes && Recipe.All[recipe].GrowsItsStation)
                            GrowStation(asked.Seen, Recipe.All[recipe]);
                        return answer;
                    });
                }
                case MessageKind.Upgrade:
                {
                    int recipe = r.ReadUInt16(), place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    return asked => Craft(asked, chests => Crafting.Upgrade(recipe, place, saw, asked.Bag, chests, objects.StationsNear(asked.Seen)));
                }
                case MessageKind.Throw:
                {
                    int place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    int count = r.ReadUInt16();
                    float toX = r.ReadSingle(), toY = r.ReadSingle();
                    if (!float.IsFinite(toX) || !float.IsFinite(toY))
                        throw new InvalidDataException("Nobody throws there.");
                    int? friend = PackedRecord.ReadYesOrNo(r) ? r.ReadInt32() : (int?)null;
                    return asked => Throw(asked, place, saw, count, toX, toY, friend);
                }
                case MessageKind.PickUp:
                {
                    int id = r.ReadInt32();
                    return asked => PickUp(asked, id);
                }
                case MessageKind.Hold:
                {
                    ThreadEnd end = Messages.ReadThreadEnd(r);
                    if (end.IsNothing)
                        throw new InvalidDataException("A thread on nothing is none.");
                    return asked => Hold(asked, end);
                }
                case MessageKind.LetGo:
                    return LetGo;
                case MessageKind.Pull:
                {
                    ThreadEnd end = Messages.ReadPulled(r, tap: true);
                    return asked => Pull(asked, end);
                }
                case MessageKind.EscapeNoose:
                {
                    int id = r.ReadInt32();
                    double since = Messages.ReadTime(r);
                    return asked => EscapeNoose(asked, id, since);
                }
                case MessageKind.ShakeOff:
                    return ShakeOff;
                case MessageKind.ChooseCard:
                {
                    // Throws for what this game does not know.
                    ItemKind card = Item.Of((ItemKind)r.ReadUInt16()).Kind;
                    return asked => ChooseCard(asked, card);
                }
                case MessageKind.CastConker:
                case MessageKind.Use:
                {
                    // Whose it is says who asks.
                    Blow blow = Messages.ReadBlow(r, 0);
                    return asked => Use(asked, blow.By(asked.Player), kind == MessageKind.CastConker);
                }
                case MessageKind.BreakOff:
                {
                    int use = r.ReadInt32();
                    return asked => BreakOff(asked, use);
                }
                case MessageKind.Hits:
                {
                    WeaponHit[] hits = Messages.ReadHits(r, Messages.ReadHit);
                    return asked => Hits(asked, hits);
                }
                case MessageKind.Bat:
                {
                    int use = r.ReadInt32(), thrower = r.ReadInt32(), throwUse = r.ReadInt32(), flight = r.ReadInt32();
                    StoneBat bat = Messages.ReadBat(r, 0);
                    return asked => Bat(asked, use, thrower, throwUse, flight, bat);
                }
                case MessageKind.Leave:
                {
                    var what = (LeftThing)Messages.ReadUpTo(r, (int)LeftThing.Uncle);
                    if (what == 0)
                        throw new InvalidDataException("Nothing cannot be left.");
                    int use = r.ReadInt32();
                    Spot spot = Messages.ReadSpot(r);
                    var side = (CellSide)Messages.ReadUpTo(r, (int)CellSide.Slope);
                    return asked => Leave(asked, what, use, spot, side);
                }
                case MessageKind.HitFlame:
                {
                    int use = r.ReadInt32();
                    Spot spot = Messages.ReadSpot(r);
                    var side = (CellSide)Messages.ReadUpTo(r, (int)CellSide.Slope);
                    return asked => HitFlame(asked, use, spot, side);
                }
                case MessageKind.PullOut:
                {
                    int use = r.ReadInt32();
                    return asked => PullOut(asked, use);
                }
                case MessageKind.CallBack:
                    return CallBack;
                case MessageKind.StartTune:
                {
                    int owner = r.ReadInt32();
                    double at = Messages.ReadTime(r);
                    return asked => StartTune(asked, owner, at);
                }
                case MessageKind.Order:
                {
                    int use = r.ReadInt32();
                    Spot spot = Messages.ReadSpot(r);
                    return asked => Order(asked, use, spot);
                }
                case MessageKind.HoldLamp:
                {
                    int use = r.ReadInt32();
                    return asked => HoldLamp(asked, use);
                }
                case MessageKind.ReturnLetter:
                {
                    var by = new HurtBy(HurtOf.Mob, r.ReadInt32(), Messages.ReadTime(r), 0);
                    int use = r.ReadInt32();
                    byte mask = Messages.ReadUpTo(r, 7);
                    double touched = Messages.ReadTime(r);
                    return asked => ReturnLetter(asked, by, use, mask, touched);
                }
                case MessageKind.TakeLetter:
                {
                    int mob = r.ReadInt32();
                    return asked => TakeLetter(asked, mob);
                }
                case MessageKind.StopShot:
                {
                    HurtBy by = Messages.ReadHurtBy(r);
                    byte shot = r.ReadByte();
                    return asked => StopShot(asked, by, shot);
                }
                case MessageKind.Ring:
                {
                    int owner = r.ReadInt32();
                    return asked => Ring(asked, owner);
                }
                case MessageKind.Kick:
                {
                    int use = r.ReadInt32(), owner = r.ReadInt32();
                    return asked => Kick(asked, use, owner);
                }
                case MessageKind.Cushion:
                {
                    JellyCushion cushion = Messages.ReadCushion(r);
                    return asked => LandSoft(asked, cushion);
                }
                case MessageKind.TakeShape:
                {
                    int use = r.ReadInt32();
                    Spot spot = Messages.ReadSpot(r);
                    return asked => TakeShape(asked, use, spot);
                }
                case MessageKind.DashHead:
                {
                    int dash = r.ReadInt32();
                    double start = Messages.ReadTime(r);
                    float dashX = Messages.ReadNumber(r), dashY = Messages.ReadNumber(r);
                    bool facesLeft = PackedRecord.ReadYesOrNo(r);
                    return asked => DashHead(asked, dash, start, dashX, dashY, facesLeft);
                }
                default:
                    throw new InvalidDataException("There is no such request.");
            }
        }

        // ---- Blocks

        private void Dig(Asked asked, Spot spot, Block saw)
        {
            // The message does not say which pick: the Host knows which one they wear.
            int pick = asked.Bag.PowerOf(Tool.Pick);
            // Null if it cannot be dug at all: then the rules say why.
            double takes = (Digging.SecondsFor(world[spot], pick, Digging.Faster(asked.Bag, world[spot].Kind, MostFaster)) ?? 0)
                / MostInASwing;
            BlockAnswer answer = asked.IsTooFast || takes > asked.Guest.Digging
                ? new BlockAnswer(asked.Number, spot, Refusal.TooFast, world[spot])
                : IsStallProtected(spot) ? new BlockAnswer(asked.Number, spot, Refusal.StallProtected, world[spot])
                : IsKept(spot) ? new BlockAnswer(asked.Number, spot, Refusal.Protected, world[spot])
                : blocks.Decide(asked.Player, BlockRequest.Dig(asked.Number, spot, asked.There.X, asked.There.Y, pick, saw),
                    asked.Seen, OthersThan(asked.Guest), asked.Bag.IsWearing(ItemKind.BucketAndSpade));
            if (answer.Refusal == Refusal.None)
                asked.Guest.Digging -= takes;
            Tell(asked.Guest, answer);
            // All but the Block itself are objects that lost their hold.
            foreach (Chunk chunk in answer.Drops.Where(drop => drop.Spot != spot).Select(drop => Chunk.Of(drop.Spot)).Distinct())
                TellObjects(chunk);
        }

        private void Place(Asked asked, Spot spot, BlockShape shape, int place, Thing thing)
        {
            Refusal refusal = asked.IsTooFast ? Refusal.TooFast : IsTaken(spot) ? Refusal.Protected : MayUse(asked.Bag, place, thing, shape);
            if (refusal != Refusal.TooFast && IsStallProtected(spot))
                refusal = Refusal.StallProtected;
            if (refusal == Refusal.None && IsBridged(spot))
                refusal = Refusal.SomebodyThere;
            BlockAnswer answer = refusal == Refusal.None
                ? blocks.Decide(asked.Player, BlockRequest.Place(asked.Number, spot, asked.There.X, asked.There.Y, Item.Of(thing.Kind).Block, shape),
                    asked.Seen, OthersThan(asked.Guest))
                : new BlockAnswer(asked.Number, spot, refusal, world[spot]);
            // In the same step, so the Block is never in both and never in neither.
            if (answer.Refusal == Refusal.None)
                asked.Bag.Use(place, thing);
            TellBag(asked.Guest, answer.Refusal);
            Tell(asked.Guest, answer);
            if (answer.Refusal == Refusal.None)
                TellPush(asked, WorldHand.Deed.Place, spot);
        }

        /// <summary>Whether this lies in that place of the bag, and is a Block that can have this shape.</summary>
        internal static Refusal MayUse(Bag bag, int place, Thing thing, BlockShape shape)
        {
            if (!Bag.CanHold(place) || thing == null || bag[place].Thing != thing)
                return Refusal.NotInTheBag;
            Item item = Item.Of(thing.Kind);
            // That it is a Block at all is Placing's to say.
            return (item.Shape == BlockShape.Platform) != (shape == BlockShape.Platform)
                ? Refusal.CannotBePlaced
                : Refusal.None;
        }

        private IEnumerable<Body> OthersThan(Guest guest) =>
            // A Ghost is in nobody's way.
            Everybody().Where(other => other != guest && other.Stands && other.Seen != null).Select(other => other.Seen.Value).Concat(Mobs)
                .Concat(bosses.Values.SelectMany(boss => boss.Fills));

        // ---- Objects, chests, the bag and crafting: their PC shows nothing of it before the Host has said so

        private void UseObject(Asked asked, ObjectRequest request)
        {
            if (request.What == ObjectRequest.Wish.Place && request.Thing != null && ObjectType.Of(request.Thing.Kind) is ObjectType type)
            {
                if (WorldObject.SpotsOf(request.Spot, type.Width, type.Height).Any(IsStallProtected))
                {
                    Finish(asked, Refusal.StallProtected);
                    return;
                }
                if (WorldObject.SpotsOf(request.Spot, type.Width, type.Height).Any(IsTaken))
                {
                    Finish(asked, Refusal.Protected);
                    return;
                }
            }
            if (request.What == ObjectRequest.Wish.Take && objects[request.Spot] is WorldObject taken && taken.Spots.Any(IsStallProtected))
            {
                Finish(asked, Refusal.StallProtected);
                return;
            }
            if (request.What == ObjectRequest.Wish.Place && request.Thing != null && ObjectType.Of(request.Thing.Kind) is ObjectType wide
                && WorldObject.SpotsOf(request.Spot, wide.Width, wide.Height).Any(one => IsBridged(one)))
            {
                Finish(asked, Refusal.SomebodyThere);
                return;
            }
            // Of a door or a wide thing they may have named any Spot. It belongs to the Chunk of its lowest left one.
            Spot spot = objects[request.Spot]?.Spot ?? request.Spot;
            ObjectAnswer answer = things.Decide(asked.Player, request, asked.Seen, OthersThan(asked.Guest), asked.Bag, asked.Guest.Who.Id);
            if (answer.Refusal == Refusal.None && request.What is ObjectRequest.Wish.Place or ObjectRequest.Wish.Take)
                TellPush(asked, request.What == ObjectRequest.Wish.Place ? WorldHand.Deed.Place : WorldHand.Deed.TakeBack, request.Spot);
            if (answer.Refusal == Refusal.None)
                TellObjects(Chunk.Of(spot));
            Finish(asked, answer.Refusal);
            if (request.What == ObjectRequest.Wish.Place && answer.Refusal == Refusal.None
                && answer.Truth?.Kind == ObjectKind.Door)
                DoorHung(asked.Player, answer.Truth.Spot);
        }

        private void UseChest(Asked asked, Spot spot, Func<Chest, bool> use)
        {
            WorldObject it = objects[spot];
            Refusal refusal = MayUseChest(asked, spot);
            Chest chest = refusal == Refusal.None ? ChestFor(asked.Guest, it) : null;
            if (chest != null)
            {
                int before = chest.Version;
                if (!use(chest))
                    refusal = Refusal.Changed;
                if (chest.Version != before && it.IsOfTheWorld)
                    TellFoundChest(asked.Guest, spot, chest);
                else if (chest.Version != before)
                    TellObjects(Chunk.Of(it.Spot));
            }
            else if (refusal == Refusal.None)
                refusal = Refusal.NothingThere;
            Finish(asked, refusal);
        }

        private Refusal MayUseChest(Asked asked, Spot spot)
        {
            WorldObject it = objects[spot];
            return it?.Chest == null ? Refusal.NothingThere
                : asked.IsFarFromThere || !objects.Reaches(asked.There, it, Body.Reach) ? Refusal.TooFar
                : Refusal.None;
        }

        private static bool Do(Chest chest, ChestWish wish, Bag bag)
        {
            switch (wish)
            {
                case ChestWish.AddToWhatIsHere: return chest.AddToWhatIsHere(bag) > 0;
                case ChestWish.PutAllIn: return chest.PutAllIn(bag) > 0;
                case ChestWish.TakeAll: return chest.TakeAll(bag) > 0;
                case ChestWish.Sort:
                    chest.Sort();
                    return true;
                case ChestWish.NotForCrafting: return chest.SetNotForCrafting(true);
                case ChestWish.ForCrafting: return chest.SetNotForCrafting(false);
                default: return false;
            }
        }

        private void UseBag(Asked asked, bool done) => Finish(asked, done ? Refusal.None : Refusal.Changed);

        // Which of several stations it is says the Host: the nearest one to where it sees them.
        private void GrowStation(Body seen, Recipe recipe)
        {
            WorldObject station = objects.StationNear(seen, recipe.Station);
            objects.Replace(new WorldObject(recipe.Makes[0].Kind, station.Spot));
            TellObjects(Chunk.Of(station.Spot));
        }

        private void Craft(Asked asked, Func<IEnumerable<Chest>, CraftAnswer> craft)
        {
            // Which chests are near says the Host, from where it sees them.
            List<Chest> near = objects.ChestsNear(asked.Seen).ToList();
            int[] before = near.Select(chest => chest.Version).ToArray();
            bool done = craft(near).Yes;
            List<Chest> changed = near.Where((chest, i) => chest.Version != before[i]).ToList();
            if (changed.Count > 0)
                foreach (Chunk chunk in objects.All.Where(it => changed.Contains(it.Chest)).Select(it => Chunk.Of(it.Spot)).Distinct().ToList())
                    TellObjects(chunk);
            Finish(asked, done ? Refusal.None : Refusal.Changed);
        }

        // ---- What lies loose

        private void Throw(Asked asked, int place, Thing saw, int count, float toX, float toY, int? friend)
        {
            if (asked.IsFarFromThere)
            {
                Finish(asked, Refusal.TooFar);
                return;
            }
            var from = new Spot(Math.Max(0, Math.Min(world.Width - 1, (int)asked.There.X)), Math.Max(0, Math.Min(world.Height - 1, (int)asked.There.Y)));
            int id = loose.Throw(asked.Bag, place, saw, count, asked.Player, clock, from);
            // One of their mice brings it. If none can, it flies as always.
            Helper mouse = id != 0 && friend is int to ? MouseTo(asked, to) : null;
            if (mouse != null)
                Takes(mouse, id, friend);
            else if (id != 0 && Item.IsBun(loose[id].Kind))
                SetBunCarrier(null);
            Finish(asked, id == 0 ? Refusal.Changed : Refusal.None);
            if (id != 0 && mouse == null)
                Thrown?.Invoke(asked.Player, id, toX, toY);
        }

        // Where it lies is where it last came to rest. Whoever touches it while it still flies asks again.
        private void PickUp(Asked asked, int id)
        {
            Refusal refusal = Refusal.None;
            ItemKind kind = loose[id].Kind;
            if (!loose.IsThereFor(id, asked.Player))
                refusal = Refusal.NothingThere;
            else if (asked.IsFarFromThere || !asked.There.Reaches(loose.At(id)))
                refusal = Refusal.TooFar;
            else if (!loose.MayPickUp(id, asked.Player, clock))
                refusal = Refusal.NotYet;
            else if (loose.PickUp(id, asked.Bag, asked.Player, clock) == 0)
                refusal = Refusal.NoRoom;
            else if (Item.IsBun(kind))
                SetBunCarrier(asked.Player);
            else if (kind == ItemKind.PaintPot && GivePaintTools(asked.Guest.Who))
                TellCharacter(asked.Guest);
            Finish(asked, refusal);
        }

        // Everybody hears of what lies in a Chunk they have, for them or for all. What has gone from there is gone for them: into a bag, or
        // into a Chunk with which it will come again.
        private void TellLoose()
        {
            IReadOnlyList<int> changed = loose.TakeChanged();
            if (changed.Count == 0)
                return;
            List<(int, Guest)> everybody = Players();
            foreach (int id in changed)
            {
                Chunk chunk = loose[id].IsNothing ? default : Chunk.Of(loose.At(id));
                foreach ((int player, Guest guest) in everybody)
                    if (loose.IsThereFor(id, player) && (guest.IsOfTheHost || guest.Has(chunk)))
                    {
                        guest.Loose.Add(id);
                        guest.Send(About(id));
                    }
                    else if (guest.Loose.Remove(id))
                        guest.Send(Gone(id));
            }
        }

        // Its id, how many, where, and what it is.
        private byte[] About(int id) => Messages.Write(MessageKind.Loose, writer =>
        {
            writer.Write(id);
            writer.Write((ushort)loose[id].Count);
            Messages.Write(writer, loose.At(id));
            PackedBag.Write(writer, loose[id].Thing);
        });

        private static byte[] Gone(int id) => Messages.Write(MessageKind.Loose, writer =>
        {
            writer.Write(id);
            writer.Write((ushort)0);
        });

        private static void Finish(Asked asked, Refusal refusal)
        {
            TellBag(asked.Guest, refusal);
            TellDone(asked.Guest, asked.Number, refusal);
        }

        private static void TellDone(Guest guest, int number, Refusal refusal)
        {
            guest.Send(Messages.Write(MessageKind.Done, writer =>
            {
                writer.Write(number);
                writer.Write((byte)refusal);
            }));
        }

        // ---- What they must know

        private void Tell(Guest guest, BlockAnswer answer)
        {
            guest.Send(Messages.Write(MessageKind.BlockAnswer, writer =>
            {
                writer.Write(answer.Number);
                Messages.Write(writer, answer.Spot);
                writer.Write((byte)answer.Refusal);
                Messages.Write(writer, answer.Truth);
                writer.Write((ushort)answer.CameOut);
                writer.Write((byte)answer.CameOutShape);
                writer.Write((ushort)answer.CameDown);
            }));
            if (answer.Refusal == Refusal.None)
                TellChanged(answer.Spot, guest);
        }

        // refusal is what is said to the request that this comes with.
        private static void TellBag(Guest guest, Refusal refusal = Refusal.None)
        {
            bool gotWhatIsOwed = guest.Who.TakeOwed();
            guest.Who.LearnBag();
            if (guest.IsOfTheHost)
                return;
            if (gotWhatIsOwed)
            {
                TellCharacter(guest);
                return;
            }
            // What they saw in their bag may not have been so.
            if (refusal == Refusal.NotInTheBag || refusal == Refusal.Changed)
                guest.BagTold = 0;
            Bag bag = guest.Who.Bag;
            if (guest.BagTold == bag.Version)
                return;
            guest.BagTold = bag.Version;
            guest.Send(Messages.Write(MessageKind.Bag, writer => writer.Write(bag.Pack())));
        }

        // All of it, in one piece: so nothing is in two places on their PC, or in none.
        private static void TellCharacter(Guest guest)
        {
            guest.Who.LearnBag();
            if (guest.IsOfTheHost)
                return;
            guest.BagTold = guest.Who.Bag.Version;
            guest.Send(Messages.Write(MessageKind.Character, writer => writer.Write(guest.Who.Pack())));
        }

        // ---- What everybody must know

        /// <summary>
        /// Something else than a request changed an object of this Chunk, put one there or took one away. Say so at once,
        /// each time.
        /// </summary>
        public void ObjectsChanged(Chunk chunk) => TellObjects(chunk);

        private void TellObjects(Chunk chunk)
        {
            byte[] message = null;
            foreach (Guest guest in Everybody())
                if (guest.Has(chunk))
                    guest.Send(message ??= Messages.Write(MessageKind.Objects, writer =>
                    {
                        Messages.Write(writer, chunk);
                        writer.Write(objects.Pack(chunk));
                    }));
        }

        // Whoever does not have the Chunk gets the change inside it.
        private void TellChanged(Spot spot, Guest knows)
        {
            falls.Changed(spot, clock);
            // What stood on it goes, and everybody hears at the next step.
            traps.GroundChanged(world, spot);
            rooms.ChangedAt(spot);
            checkPocket = true;
            checkWay = true;
            byte[] message = null;
            foreach (Guest guest in Everybody())
                if (guest != knows && guest.Has(Chunk.Of(spot)))
                    guest.Send(message ??= Messages.Write(MessageKind.Changed, writer =>
                    {
                        Messages.Write(writer, spot);
                        Messages.Write(writer, world[spot]);
                    }));
        }

        // A list of its own, for somebody may be lost while it is sent to them.
        private List<Guest> Everybody() => guests.Values.Where(guest => guest.Who != null).ToList();

        // The same with their numbers.
        private List<(int Player, Guest Guest)> Players() =>
            guests.Where(one => one.Value.Who != null).Select(one => (one.Key, one.Value)).ToList();
    }
}
