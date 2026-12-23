using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Component.Transforming;
using FishNet.Managing;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// A Host and a Guest on a bad connection (150 ms round trip, 2% loss), one of them the holder and the
    /// other the friend, with pretend controllers for both.
    /// </summary>
    public abstract class FriendTetherRig
    {
        protected const float FloorTop = -1f;
        protected const float RestingY = FloorTop + 0.4f;

        private readonly List<GameObject> scenery = new List<GameObject>();

        protected HostGuestRig rig;
        protected TetherSettings settings;
        private string originalSettings;
        private int nextNumber;

        protected LanternMovement holder, friend;
        protected LanternTether holderTether, friendTether;
        protected ScriptedInput holderInput, friendInput;
        protected ScriptedTether holderThread, friendThread;
        /// <summary>The friend's copy on the holder's screen, and the holder's copy on the friend's.</summary>
        protected LanternTether friendOnHolder, holderOnFriend;
        /// <summary>The Host's copy of each.</summary>
        protected LanternTether holderOnHost, friendOnHost;
        /// <summary>Physics steps since the test began.</summary>
        protected int now;

        [SetUp]
        public void CreateRig()
        {
            rig = new HostGuestRig();
            nextNumber = 100;
            now = 0;
        }

        [UnityTearDown]
        public IEnumerator ShutDownRig()
        {
            // Some tests change the tuning numbers; put the real ones back.
            if (originalSettings != null)
                JsonUtility.FromJsonOverwrite(originalSettings, settings);
            originalSettings = null;
            foreach (GameObject thing in scenery)
                Object.Destroy(thing);
            scenery.Clear();
            yield return rig.Shutdown();
        }

        /// <summary>Connects and stands both on the floor. The holder is the Host or the Guest.</summary>
        protected IEnumerator Play(bool hostHolds, float holderX = 0f, float friendX = 4f, float floorTop = FloorTop)
        {
            Block(-200f, floorTop - 2f, 200f, floorTop);
            rig.SimulateBadConnection(roundTripMs: 150, packetLoss: 0.02);
            yield return rig.Connect();

            NetworkManager holderSide = hostHolds ? rig.Host : rig.Guest;
            NetworkManager friendSide = hostHolds ? rig.Guest : rig.Host;
            holder = Own(holderSide).Movement;
            friend = Own(friendSide).Movement;
            holderTether = holder.GetComponent<LanternTether>();
            friendTether = friend.GetComponent<LanternTether>();
            friendOnHolder = Other(holderSide).GetComponent<LanternTether>();
            holderOnFriend = Other(friendSide).GetComponent<LanternTether>();
            holderOnHost = hostHolds ? holderTether : holderOnFriend;
            friendOnHost = hostHolds ? friendOnHolder : friendTether;

            holder.InputSource = holderInput = new ScriptedInput();
            friend.InputSource = friendInput = new ScriptedInput();
            holderTether.InputSource = holderThread = new ScriptedTether();
            friendTether.InputSource = friendThread = new ScriptedTether();
            settings = holderTether.Settings;

            var holderAt = new Vector2(holderX, floorTop + 0.4f);
            var friendAt = new Vector2(friendX, floorTop + 0.4f);
            Put(holder, holderAt);
            Put(friend, friendAt);
            yield return HostGuestRig.WaitUntil(
                () => Near(friendOnHolder, friendAt) && Near(holderOnFriend, holderAt), "each to see the other");
            yield return Steps(10);
        }

        protected static bool Near(Component seen, Vector2 position) =>
            Vector2.Distance(seen.transform.position, position) < 0.1f;

        /// <summary>Moves a player instantly, for every screen.</summary>
        protected static void Put(LanternMovement who, Vector2 position)
        {
            who.Teleport(position);
            who.GetComponent<NetworkTransform>().Teleport();
        }

        protected void Change(System.Action<TetherSettings> change)
        {
            originalSettings ??= JsonUtility.ToJson(settings);
            change(settings);
        }

        protected void AimAtFriend() =>
            holderThread.Aim = ((Vector2)friendOnHolder.transform.position - holder.Position).normalized;

        /// <summary>The holder presses on the friend and holds.</summary>
        protected IEnumerator Hold()
        {
            AimAtFriend();
            holderThread.Press();
            yield return Steps(2);
            Assert.IsTrue(holderTether.IsAttached, "the Tether did not attach to the friend");
        }

        /// <summary>The holder presses on the friend and lets go at once.</summary>
        protected IEnumerator Tap()
        {
            AimAtFriend();
            holderThread.Press();
            yield return Steps(3);
            holderThread.LetGo();
            yield return Steps(1);
        }

        protected IEnumerator Steps(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return new WaitForFixedUpdate();
                now++;
            }
        }

        protected IEnumerator Until(System.Func<bool> condition, string what, int steps = 500)
        {
            for (int i = 0; i < steps && !condition(); i++)
                yield return Steps(1);
            Assert.IsTrue(condition(), $"Waited {steps} steps for {what}.");
        }

        /// <summary>True when neither screen draws a thread of either player.</summary>
        protected bool NothingShown() =>
            new[] { holderTether, friendOnHolder, friendTether, holderOnFriend }
                .All(tether => tether.Shown == null && !tether.Line.enabled);

        protected TetherTarget Hook(float x, float y)
        {
            var hook = new GameObject("Hook");
            hook.transform.position = new Vector2(x, y);
            var target = hook.AddComponent<TetherTarget>();
            target.Number = nextNumber++;
            scenery.Add(hook);
            return target;
        }

        protected GameObject Block(float left, float bottom, float right, float top)
        {
            var block = new GameObject("Block") { layer = LayerMask.NameToLayer("Ground") };
            block.transform.position = new Vector2((left + right) / 2f, (bottom + top) / 2f);
            block.AddComponent<BoxCollider2D>().size = new Vector2(right - left, top - bottom);
            rig.AlsoForGuest(block);
            Physics2D.SyncTransforms();
            scenery.Add(block);
            return block;
        }

        protected static LanternSpirit Own(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(spirit => spirit.IsOwner);

        protected static LanternSpirit Other(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(spirit => !spirit.IsOwner);
    }
}
