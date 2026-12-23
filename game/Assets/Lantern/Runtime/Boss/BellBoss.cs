using System;
using System.Collections.Generic;
using System.Linq;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Lantern
{
    public enum BellPhase
    {
        /// <summary>Not started, or reset.</summary>
        Waiting,
        Fighting,
        /// <summary>The short pause while the Clapper breaks.</summary>
        Breaking,
        Defeated
    }

    /// <summary>
    /// The boss, "the Bell". The Host owns its health, its Clapper, its weak point and the choice of attacks,
    /// and announces each attack once. Every PC then plays that attack from the same start time and decides
    /// for itself whether it touched its own Lantern Spirit (ADR 0001).
    ///
    /// The object stays at the middle of the arena floor; the bell inside it moves. It is not moved over the
    /// network: every PC works out where it is from the attack it is playing.
    ///
    /// The Host's state is a small state machine (BellPhase). Changes are queued and applied in one place, so
    /// that one change never starts in the middle of another.
    /// </summary>
    // After LanternMovement, so that a dash pressed on the step an attack arrives already counts.
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(BellHealth))]
    public sealed class BellBoss : AttackSource
    {
        // How fast the bell drifts back to the rail when an attack is cut short.
        private const float ReturnSpeed = 12f;

        [SerializeField] private Transform bell;
        [SerializeField] private Damageable clapper;

        private readonly SyncVar<BellPhase> phase = new();
        private readonly SyncVar<bool> clapperBroken = new();
        private readonly SyncVar<bool> weakPointOpen = new();
        private readonly SyncVar<float> restX = new();
        private readonly SyncVar<int> fullHealth = new();
        // The number of the last Slam whose pull has been used up: there is one for each.
        private readonly SyncVar<int> spentSlam = new();
        private readonly SyncVar<NetworkObject> snared = new();

        private readonly BellChooser chooser = new();
        private BellHealth health;
        private FightDirector director;

        // Host only.
        private readonly Queue<BellPhase> queued = new();
        private bool applying;
        private int lastAttack, cancelledUpTo, lastDamage, damageBeforeThat;
        private float nextAttackAt, breakEndsAt;
        private float opensAt, shutsAt, heldUntil, lastOpenAt, defeatResetAt;
        private LanternVitals holder;
        // The player whose thread is holding the weak point open, and during which Slam.
        private LanternTether puller;
        private int pulledSlam;
        // Kept apart from puller, which reads as none once that player is destroyed.
        private bool pulling;
        private BellWeakPoint weakPoint;
        // The Tether of the player this PC, as Host, has snared: a friend's pull frees them.
        private LanternTether snaredTether;
        private float fightStartedAt, lastSnareAt;
        private SnareHealth snare;
        // Owning player only: what holds them, and the player it is holding.
        private readonly SnareHold snareHold = new();
        private LanternTether heldFast;

        // Every PC: the attack being played.
        private BellPattern pattern;
        private float patternStartsAt;
        private Vector2 rim;
        private float tilt;
        private float lastDashAt;
        // The attack that was under way when this PC came in: it was never warned of it, so it cannot hurt it.
        private int joinedDuring;

        /// <summary>Every PC: the boss was defeated. Raised once.</summary>
        public event Action Defeated;

        /// <summary>Every PC: an attack is over, whether it ran out or was cut short. Raised once for each.</summary>
        public event Action<BellPattern> AttackEnded;

        /// <summary>
        /// Every PC: everyone fell and this attempt is lost. Raised once, just before the screen fades and the
        /// fight starts again. Not raised when the boss is beaten in the same moment.
        /// </summary>
        public event Action<FightLoss> Lost;

        public BellPhase Phase => phase.Value;
        public int Health => health.Health;
        /// <summary>The health this fight began with, which depends on how many were playing.</summary>
        public int FullHealth => fullHealth.Value;
        public Damageable Clapper => clapper;
        public bool IsClapperBroken => clapperBroken.Value;

        /// <summary>The weak point is open and the boss can be hurt through it.</summary>
        public bool IsWeakPointOpen => weakPointOpen.Value;

        /// <summary>
        /// The bell is down with its inside showing: the moment at which something can get hold of the weak
        /// point. WeakPointPosition says where it is.
        /// </summary>
        public bool IsWeakPointExposed => IsClapperBroken && Phase == BellPhase.Fighting
            && (IsWeakPointOpen || pattern is SlamPattern slam && slam.IsStuck(PatternTime));

        public Vector2 WeakPointPosition => bell.TransformPoint(0f, -BellSettings.Current.bellSize.y / 4f, 0f);

        /// <summary>Every PC: a Tether could take hold of the weak point now and pull it open.</summary>
        public bool CanPullWeakPoint => IsSpawned && IsWeakPointExposed
            && pattern is SlamPattern slam && slam.IsStuck(PatternTime) && spentSlam.Value != slam.Order.Number;

        /// <summary>The attack this PC is playing, or nothing.</summary>
        public BellPattern Pattern => pattern;

        /// <summary>Seconds since the warning of that attack began. Below zero just before it begins.</summary>
        public float PatternTime => Time.time - patternStartsAt;

        /// <summary>The middle of the bell on this screen.</summary>
        public Vector2 BellCentre => bell.position;

        /// <summary>Every PC: the player held by the Snare, or none.</summary>
        public NetworkObject Snared => snared.Value;

        /// <summary>The thing the friend hits to break the Snare.</summary>
        public Damageable Snare => snare;

        /// <summary>Every PC: the player marked by a Snare that has not caught them yet, or none.</summary>
        public Transform MarkedForSnare => IsRunning && pattern is SnarePattern && PatternTime < pattern.Warning
            && ClientManager.Objects.Spawned.TryGetValue(pattern.Order.TargetId, out NetworkObject marked)
                ? marked.transform
                : null;

        private bool IsRunning => pattern != null && PatternTime >= 0f;

        private static BellSettings Settings => BellSettings.Current;

        private void Awake()
        {
            health = GetComponent<BellHealth>();
            weakPoint = GetComponentInChildren<BellWeakPoint>(true);
            snare = GetComponentInChildren<SnareHealth>(true);
            snare.Hurt += OnSnareHurt;
            clapper.PartOf = health;
            gameObject.AddComponent<BellShake>();
            phase.OnChange += OnPhaseChanged;
        }

        public override void OnStartNetwork()
        {
            // lastAttack keeps counting up: players remember which numbers have hurt them.
            pattern = null;
            joinedDuring = 0;
            lastDashAt = float.NegativeInfinity;
        }

        public override void OnStartServer()
        {
            health.Broken += OnBeaten;
            clapper.Broken += OnClapperBroken;
            clapper.Hurt += OnClapperHurt;
            director = FightDirector.For(NetworkManager);
            director.Restarted += OnRestarted;
            director.Shoved += OnShoved;
            director.EveryoneFell += OnEveryoneFell;
            snare.SetShielded(true);
            ResetFight();
        }

        public override void OnStopServer()
        {
            health.Broken -= OnBeaten;
            clapper.Broken -= OnClapperBroken;
            clapper.Hurt -= OnClapperHurt;
            director.Restarted -= OnRestarted;
            director.Shoved -= OnShoved;
            director.EveryoneFell -= OnEveryoneFell;
            StopWatchingSnared();
            queued.Clear();
        }

        public override void OnStartClient()
        {
            rim = new Vector2(restX.Value, Settings.hangHeight);
            tilt = 0f;
        }

        public override void OnStopClient() => LetOwnPlayerGo();

        /// <summary>Host only: begin a fresh fight. Health depends on how many players are in the game now.</summary>
        public void StartFight()
        {
            if (!IsServerInitialized)
                return;

            queued.Clear();
            queued.Enqueue(BellPhase.Waiting);
            queued.Enqueue(BellPhase.Fighting);
            ApplyQueued();
        }

        /// <summary>
        /// Host only: stop whatever is happening and put everything back as before the fight: health, Clapper,
        /// weak point, attack and position. Safe at any moment. StartFight begins again.
        /// </summary>
        public void ResetFight()
        {
            if (!IsServerInitialized)
                return;

            // Anything still waiting to happen belongs to the fight being thrown away.
            queued.Clear();
            queued.Enqueue(BellPhase.Waiting);
            ApplyQueued();
        }

        /// <summary>
        /// Host only: hold the weak point open, so that everyone except that player does more damage. For the
        /// Tether, when a player pulls it open. A bell stuck in the floor stays there meanwhile.
        /// False if there is no weak point to hold: the Clapper is still on, or no fight is running.
        /// </summary>
        public bool HoldWeakPointOpen(float seconds, LanternVitals except)
        {
            if (!IsServerInitialized || Phase != BellPhase.Fighting || !IsClapperBroken || seconds <= 0f)
                return false;

            heldUntil = Time.time + seconds;
            holder = except;
            nextAttackAt = Mathf.Max(nextAttackAt, heldUntil);
            HoldBellDown(PatternTime + seconds);
            UpdateWeakPoint();
            return true;
        }

        /// <summary>Host only: end a hold early, for when the Tether lets go.</summary>
        public void LetGoOfWeakPoint()
        {
            if (!IsServerInitialized || Time.time >= heldUntil)
                return;

            heldUntil = Time.time;
            HoldBellDown(PatternTime);
            UpdateWeakPoint();
        }

        /// <summary>Host only: change how long a stuck bell stays down, on every PC.</summary>
        private void HoldBellDown(float until)
        {
            if (pattern is not SlamPattern slam || !slam.IsStuck(PatternTime))
                return;

            slam.HoldDownUntil(until);
            nextAttackAt = patternStartsAt + slam.Length + Settings.restSeconds;
            KeepDown(slam.Order.Number, until);
        }

        /// <summary>
        /// Host only: make this attack now, whatever the rules would have chosen. For tests and for trying
        /// attacks out. Gaps are for Toll; left out, they are random. Returns the attack's number.
        /// </summary>
        internal int ForceAttack(BellMove move, LanternVitals target, float[] gaps = null)
        {
            if (!IsServerInitialized || Phase != BellPhase.Fighting)
                return 0;

            chooser.Remember(move);
            Announce(move, target, gaps);
            return lastAttack;
        }

        public override bool TryGetDamage(int attack, out int damage)
        {
            damage = attack == lastAttack ? lastDamage : damageBeforeThat;
            // The one before the newest counts too: its report may still be on the way.
            return attack > cancelledUpTo && attack <= lastAttack && attack >= lastAttack - 1;
        }

        /// <summary>Host only: how much a hit by this attacker is multiplied by at this moment.</summary>
        internal int DamageMultiplier(LanternBlade attacker)
        {
            if (!IsClapperBroken)
                return 1;

            if (Time.time < heldUntil + Settings.hostGraceSeconds)
            {
                bool isHolder = attacker != null && holder != null && attacker.gameObject == holder.gameObject;
                if (!isHolder)
                    return Settings.heldDamageMultiplier;
            }
            return Time.time < lastOpenAt + Settings.hostGraceSeconds ? Settings.openDamageMultiplier : 1;
        }

        private void Update()
        {
            if (!IsSpawned)
                return;

            if (IsServerInitialized)
                RunOnHost();
            if (pattern != null && PatternTime > pattern.Length)
                EndAttack();
            PlaceBell();
            // The same on every PC: on the held player, so that the friend's blade finds it there.
            snare.transform.position = Snared != null ? Snared.transform.position : transform.position;
        }

        private void FixedUpdate()
        {
            if (!IsClientInitialized)
                return;

            HoldOwnPlayer();
            // The Host's own player is not even knocked back by an attack that no longer counts.
            if (IsRunning && pattern.Order.Number != joinedDuring
                && !(IsServerInitialized && pattern.Order.Number <= cancelledUpTo))
                TouchOwnPlayer();
        }

        /// <summary>This PC holds its own player still while they are snared.</summary>
        private void HoldOwnPlayer()
        {
            NetworkObject held = Snared;
            if (held == null || !held.IsOwner)
            {
                LetOwnPlayerGo();
                return;
            }

            heldFast = held.GetComponent<LanternTether>();
            // Jumping or dashing must not shake off the friend who has come to pull.
            heldFast.HeldFast = true;
            snareHold.Movement = held.GetComponent<LanternMovement>();
            if (!heldFast.IsPulled)
                snareHold.Movement.TakeControl(snareHold);
        }

        private void LetOwnPlayerGo()
        {
            if (heldFast == null)
                return;

            heldFast.HeldFast = false;
            snareHold.Movement.ReleaseControl(snareHold);
            heldFast = null;
        }

        private void RunOnHost()
        {
            if (Phase == BellPhase.Breaking && Time.time >= breakEndsAt && queued.Count == 0)
                queued.Enqueue(BellPhase.Fighting);
            else if (Phase == BellPhase.Fighting && Time.time >= nextAttackAt && queued.Count == 0)
                ChooseAttack();
            // A beaten Bell hangs again after a while, for another go.
            else if (Phase == BellPhase.Defeated && Time.time >= defeatResetAt && queued.Count == 0)
            {
                director.MakeEveryoneFresh();
                queued.Enqueue(BellPhase.Waiting);
            }

            ApplyQueued();
            // After the changes, so that a Snare cancelled by the blow that beat the boss or broke the Clapper
            // is gone before it could hurt anyone.
            if (pattern is SnarePattern)
                RunSnare();
            WatchWeakPoint();
            UpdateWeakPoint();
        }

        /// <summary>
        /// Holds the weak point open while a standing player's Tether is on it, for a short while at most.
        /// </summary>
        private void WatchWeakPoint()
        {
            if (pulling)
            {
                // A holder who has left may be destroyed already.
                if (Time.time < heldUntil && puller != null && HasWeakPoint(puller))
                    return;

                LetGoOfWeakPoint();
                spentSlam.Value = pulledSlam;
                pulling = false;
                puller = null;
                return;
            }

            // Asked here too: the Host's own Tether stays on a spent weak point until its next physics step.
            if (!CanPullWeakPoint || pattern is not SlamPattern slam)
                return;

            foreach (LanternVitals player in Players())
            {
                LanternTether tether = player.GetComponent<LanternTether>();
                if (HasWeakPoint(tether) && HoldWeakPointOpen(Settings.weakPointHeldSeconds, player))
                {
                    pulling = true;
                    puller = tether;
                    pulledSlam = slam.Order.Number;
                    return;
                }
            }
        }

        private bool HasWeakPoint(LanternTether tether) =>
            tether.IsSpawned && !tether.GetComponent<LanternVitals>().IsFallen && tether.Shown == weakPoint;

        /// <summary>
        /// Marks, then holds, then hurts. The Snare ends early, without harm, if the player or everyone who
        /// could free them is gone or down.
        /// </summary>
        private void RunSnare()
        {
            NetworkObject held = snared.Value;
            LanternVitals target = held != null
                ? held.GetComponent<LanternVitals>()
                : Players().FirstOrDefault(player => player.ObjectId == pattern.Order.TargetId);
            if (target == null || !target.IsSpawned || target.IsFallen
                || !Players().Any(player => player != target && !player.IsFallen))
            {
                EndSnare();
            }
            else if (held == null)
            {
                if (PatternTime >= pattern.Warning)
                    Catch(target);
            }
            else if (PatternTime >= pattern.Length)
            {
                EndSnare();
                target.Hurt(Settings.snareDamage);
            }
        }

        private void Catch(LanternVitals target)
        {
            snaredTether = target.GetComponent<LanternTether>();
            snaredTether.PulledByFriend += OnSnaredPulled;
            snared.Value = target.NetworkObject;
            snare.ResetHealth(Settings.snareHits * CombatSettings.Current.bladeDamage);
            snare.SetShielded(false);
        }

        /// <summary>Host only: stop the Snare here, and give the players the usual rest.</summary>
        private void EndSnare()
        {
            CancelAttack(rim.x);
            nextAttackAt = Time.time + Settings.restSeconds;
        }

        // A friend's Tether pulled the held player, or their blade broke the Snare.
        private void OnSnaredPulled(LanternTether friend) => FreedBy(friend.NetworkObject);

        private void OnSnareHurt(int damage, LanternBlade attacker)
        {
            if (snare.Health == 0)
                FreedBy(attacker != null ? attacker.NetworkObject : null);
        }

        private void FreedBy(NetworkObject friend)
        {
            if (friend != null && Snared != null)
                director.Tally.AddFree(friend, Snared);
            EndSnare();
        }

        private void StopWatchingSnared()
        {
            if (snaredTether != null)
                snaredTether.PulledByFriend -= OnSnaredPulled;
            snaredTether = null;
        }

        private void ApplyQueued()
        {
            // Something that reacts to a change may ask for another; the loop below takes it next.
            if (applying)
                return;

            applying = true;
            while (queued.Count > 0)
            {
                BellPhase next = queued.Dequeue();
                if (CanEnter(next))
                    Enter(next);
            }
            applying = false;
        }

        private bool CanEnter(BellPhase next) => next switch
        {
            BellPhase.Waiting => true,
            BellPhase.Fighting => Phase == BellPhase.Waiting || Phase == BellPhase.Breaking,
            BellPhase.Breaking => Phase == BellPhase.Fighting,
            // A defeated boss stays defeated even if its Clapper broke in the same moment.
            _ => Phase == BellPhase.Fighting || Phase == BellPhase.Breaking
        };

        private void Enter(BellPhase next)
        {
            switch (next)
            {
                case BellPhase.Waiting:
                    Restore();
                    break;
                case BellPhase.Fighting:
                    if (Phase == BellPhase.Waiting)
                    {
                        fightStartedAt = Time.time;
                        director.Tally.Clear();
                    }
                    // After the Clapper's pause the bell gets a rest to climb back up, as after an attack.
                    nextAttackAt = Time.time
                        + (Phase == BellPhase.Waiting ? Settings.firstAttackSeconds : Settings.restSeconds);
                    break;
                case BellPhase.Breaking:
                    breakEndsAt = Time.time + Settings.clapperBreakSeconds;
                    CancelAttack(rim.x);
                    break;
                case BellPhase.Defeated:
                    heldUntil = 0f;
                    CancelAttack(rim.x);
                    defeatResetAt = Time.time + Settings.defeatResetSeconds;
                    break;
            }
            phase.Value = next;
            UpdateWeakPoint();
        }

        private void Restore()
        {
            cancelledUpTo = lastAttack;
            chooser.Reset();
            heldUntil = 0f;
            lastOpenAt = float.NegativeInfinity;
            lastSnareAt = float.NegativeInfinity;
            holder = null;

            bool alone = Players().Count() < 2;
            clapperBroken.Value = false;
            fullHealth.Value = alone ? Settings.soloHealth : Settings.pairHealth;
            health.ResetHealth(fullHealth.Value);
            clapper.ResetHealth(alone ? Settings.soloClapperHealth : Settings.pairClapperHealth);
            CancelAttack(0f);
        }

        private void UpdateWeakPoint()
        {
            bool fighting = Phase == BellPhase.Fighting;
            bool open = fighting && IsClapperBroken
                && (Time.time >= opensAt && Time.time < shutsAt || Time.time < heldUntil);
            if (open)
                lastOpenAt = Time.time;
            weakPointOpen.Value = open;

            health.SetShielded(!fighting);
            // Hitting the Clapper of a waiting Bell is how the fight is started.
            clapper.SetShielded(!fighting && Phase != BellPhase.Waiting);
        }

        private IEnumerable<LanternVitals> Players() => ServerManager.Objects.Spawned.Values
            .Select(spawned => spawned.GetComponent<LanternVitals>())
            .Where(player => player != null);

        private void ChooseAttack()
        {
            List<LanternVitals> everyone = Players().ToList();
            List<LanternVitals> living = everyone.Where(player => !player.IsFallen).ToList();
            if (living.Count == 0)
            {
                nextAttackAt = Time.time + Settings.restSeconds;
                return;
            }

            var allowed = new List<BellMove> { BellMove.Slam, BellMove.Sweep };
            if (!IsClapperBroken)
                allowed.Add(BellMove.Toll);
            // The teamwork test: only with a friend standing who can free the one caught.
            if (living.Count >= 2 && living.Count == everyone.Count
                && Time.time >= fightStartedAt + Settings.firstSnareSeconds
                && Time.time >= lastSnareAt + Settings.snareCooldownSeconds)
                allowed.Add(BellMove.Snare);

            BellMove move = chooser.NextMove(allowed, count => Random.Range(0, count));
            int targetId = chooser.NextTarget(living.Select(player => player.ObjectId).ToList());
            Announce(move, living.First(player => player.ObjectId == targetId), null);
        }

        /// <summary>Host only: fix everything about an attack, play it here and tell the others.</summary>
        private void Announce(BellMove move, LanternVitals target, float[] gaps)
        {
            float edge = Settings.arenaHalfWidth - Settings.bellSize.x / 2f;
            // Where the target is now. The attack never follows them after this.
            float targetX = target != null ? target.transform.position.x - transform.position.x : 0f;
            var order = new BellOrder
            {
                Number = ++lastAttack,
                Move = move,
                TargetId = target != null ? target.ObjectId : -1,
                StartTick = TimeManager.Tick + TimeManager.TimeToTicks(Settings.announceSeconds),
                FromX = rim.x,
                Speed = 1f
            };

            switch (move)
            {
                case BellMove.Slam:
                    order.ToX = Mathf.Clamp(targetX, -edge, edge);
                    break;
                case BellMove.Sweep:
                    // Comes from the far side, so the target has the longest to see it coming.
                    order.ToX = targetX >= 0f ? edge : -edge;
                    order.Speed = IsClapperBroken ? Settings.sweepSpeedAfterClapper : 1f;
                    break;
                case BellMove.Snare:
                    order.ToX = rim.x;
                    lastSnareAt = Time.time;
                    break;
                default:
                    order.ToX = 0f;
                    order.Gaps = gaps ?? Enumerable.Range(0, Settings.ringCount)
                        .Select(_ => Random.Range(Settings.ringGapRange.x, Settings.ringGapRange.y))
                        .ToArray();
                    break;
            }

            damageBeforeThat = lastDamage;
            lastDamage = move switch
            {
                BellMove.Slam => Settings.slamDamage,
                BellMove.Sweep => Settings.sweepDamage,
                // The Snare hurts through BellBoss itself, not by touching.
                BellMove.Snare => 0,
                _ => Settings.tollDamage
            };
            restX.Value = order.ToX;
            Play(order, Settings.announceSeconds);
            nextAttackAt = patternStartsAt + pattern.Length + Settings.restSeconds;

            opensAt = shutsAt = 0f;
            pulling = false;
            puller = null;
            // Alone, or with the friend a Ghost, there is nobody to pull it open.
            bool byItself = Settings.weakPointOpensByItselfForTwo || Players().Count(player => !player.IsFallen) < 2;
            if (pattern is SlamPattern slam && IsClapperBroken && byItself)
            {
                opensAt = patternStartsAt + slam.Lands;
                shutsAt = opensAt + Settings.weakPointOpensSeconds;
            }

            ShowAttack(order);
        }

        private void Play(BellOrder order, float wait)
        {
            EndAttack();
            pattern = BellPattern.For(order, Settings);
            patternStartsAt = Time.time + wait;
        }

        /// <summary>The one place an attack ends on a PC.</summary>
        private void EndAttack()
        {
            if (pattern == null)
                return;

            BellPattern over = pattern;
            pattern = null;
            // However a Snare ends, nobody stays held.
            if (IsServerInitialized && over is SnarePattern)
            {
                StopWatchingSnared();
                snared.Value = null;
                snare.SetShielded(true);
            }
            AttackEnded?.Invoke(over);
        }

        [ObserversRpc(ExcludeServer = true)]
        private void ShowAttack(BellOrder order)
        {
            // Never earlier than now, so the warning is always whole, however late this arrives. Never more
            // than the announced time from now, in case this PC's estimate of the Host's clock is behind.
            float wait = (float)(((long)order.StartTick - TimeManager.Tick) * TimeManager.TickDelta);
            Play(order, Mathf.Clamp(wait, 0f, Settings.announceSeconds));
        }

        public override void OnSpawnServer(NetworkConnection connection)
        {
            // A Guest who comes in during an attack has missed its announcement.
            if (!connection.IsLocalClient && pattern != null)
                ShowRunningAttack(connection, pattern.Order, PatternTime,
                    pattern is SlamPattern slam ? slam.StuckUntil : 0f);
        }

        [TargetRpc]
        private void ShowRunningAttack(NetworkConnection guest, BellOrder order, float age, float stuckUntil)
        {
            Play(order, -age);
            // A bell held down by a Tether stays down longer than usual.
            if (pattern is SlamPattern slam)
                slam.HoldDownUntil(stuckUntil);
            joinedDuring = order.Number;
        }

        /// <summary>Host only: drop the attack being played, on every PC.</summary>
        private void CancelAttack(float backTo)
        {
            EndAttack();
            opensAt = shutsAt = 0f;
            pulling = false;
            puller = null;
            restX.Value = backTo;
            ShowCancel();
        }

        [ObserversRpc(ExcludeServer = true)]
        private void ShowCancel() => EndAttack();

        [ObserversRpc(ExcludeServer = true)]
        private void KeepDown(int attack, float until)
        {
            if (pattern is SlamPattern slam && slam.Order.Number == attack)
                slam.HoldDownUntil(until);
        }

        // These three happen in the middle of a hit, so they only ask for the change. A running attack stops
        // counting at once, though: it must not hurt anyone while the change waits.
        private void OnClapperHurt(int damage, LanternBlade attacker)
        {
            if (Phase != BellPhase.Waiting)
                return;
            if (queued.Count > 0)
                return;

            // The first puts the Clapper's health back, counting who is playing now.
            queued.Enqueue(BellPhase.Waiting);
            queued.Enqueue(BellPhase.Fighting);
        }

        private void OnClapperBroken()
        {
            // A waiting Bell's Clapper does not break: that hit starts the fight instead.
            if (Phase == BellPhase.Waiting)
                return;

            cancelledUpTo = lastAttack;
            clapperBroken.Value = true;
            queued.Enqueue(BellPhase.Breaking);
        }

        private void OnBeaten()
        {
            cancelledUpTo = lastAttack;
            queued.Enqueue(BellPhase.Defeated);
        }

        /// <summary>Host only: tells every PC how close this attempt came.</summary>
        private void OnEveryoneFell()
        {
            if (Phase != BellPhase.Fighting && Phase != BellPhase.Breaking || Health <= 0)
                return;

            int hitsLeft = Mathf.CeilToInt((float)Health / Mathf.Max(1, CombatSettings.Current.bladeDamage));
            (TeamDeed deed, int count, NetworkObject helper, NetworkObject helped) = director.Tally.Best();
            ShowLoss(hitsLeft, (float)Health / FullHealth, deed, count, helper, helped);
        }

        [ObserversRpc]
        private void ShowLoss(int hitsLeft, float share, TeamDeed deed, int count, NetworkObject helper,
            NetworkObject helped) => Lost?.Invoke(new FightLoss(hitsLeft, share, deed, count, helper, helped));

        /// <summary>Host only: everyone was down and has been put back, so the fight begins again.</summary>
        private void OnRestarted()
        {
            if (Phase == BellPhase.Fighting || Phase == BellPhase.Breaking)
                StartFight();
        }

        /// <summary>
        /// Host only: a Ghost shoved from here. Takes away the rings or waves in reach, on every PC. A Guest's
        /// shove arrives a little late, so what has only just passed counts too.
        /// </summary>
        private void OnShoved(Vector2 from, float reach)
        {
            if (Phase != BellPhase.Fighting || !IsRunning)
                return;

            Vector2 place = from - (Vector2)transform.position;
            float now = PatternTime;
            foreach (int part in pattern.Within(place, reach, now - Settings.hostGraceSeconds, now).ToList())
            {
                pattern.Remove(part);
                ShoveAway(pattern.Order.Number, part);
            }
        }

        [ObserversRpc(ExcludeServer = true)]
        private void ShoveAway(int attack, int part)
        {
            if (pattern != null && pattern.Order.Number == attack)
                pattern.Remove(part);
        }

        private void OnPhaseChanged(BellPhase previous, BellPhase next, bool asServer)
        {
            // The Host is told twice, as server and as player.
            if (next == BellPhase.Defeated && (asServer || !IsServerStarted))
                Defeated?.Invoke();
        }

        private void PlaceBell()
        {
            if (IsRunning)
            {
                rim = pattern.Rim(PatternTime);
                tilt = pattern.Tilt(PatternTime);
            }
            else if (Phase == BellPhase.Defeated)
            {
                rim = Vector2.MoveTowards(rim, new Vector2(rim.x, 0f), ReturnSpeed * Time.deltaTime);
                tilt = Mathf.MoveTowards(tilt, 70f, 180f * Time.deltaTime);
            }
            // While the Clapper breaks, the bell stays where it was.
            else if (Phase != BellPhase.Breaking)
            {
                // Between attacks, and just before one, it goes back to where the next one starts.
                var home = new Vector2(pattern != null ? pattern.Order.FromX : restX.Value, Settings.hangHeight);
                rim = Phase == BellPhase.Waiting
                    ? home
                    : Vector2.MoveTowards(rim, home, ReturnSpeed * Time.deltaTime);
                tilt = 0f;
            }

            // It leans around the middle of its lower edge.
            Quaternion lean = Quaternion.Euler(0f, 0f, tilt);
            Vector3 centre = (Vector3)rim + lean * new Vector3(0f, Settings.bellSize.y / 2f);
            bell.SetPositionAndRotation(transform.position + centre, lean);
        }

        /// <summary>This PC decides whether the attack touched its own Lantern Spirit.</summary>
        private void TouchOwnPlayer()
        {
            foreach (NetworkObject owned in ClientManager.Connection.Objects)
            {
                if (!owned.TryGetComponent(out LanternVitals player))
                    continue;

                if (player.TryGetComponent(out LanternMovement movement) && movement.IsDashing)
                    lastDashAt = Time.time;

                Bounds body = player.Body;
                body.center -= transform.position;
                if (pattern.Touches(PatternTime, body, Time.time - lastDashAt <= Settings.dashForgivenessSeconds))
                    player.Touched(this, pattern.Order.Number, BellCentre);
            }
        }
    }
}
