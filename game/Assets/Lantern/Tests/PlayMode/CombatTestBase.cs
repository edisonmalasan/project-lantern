using System.Collections;
using System.Linq;
using FishNet.Managing;
using FishNet.Object;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>
    /// A connected Host and Guest on a flat floor, the two Lantern Spirits as each side sees them, pretend
    /// controllers, and training dummies. The Guest's spirit stands at x = 4 and the Host's at x = -4.
    /// </summary>
    public abstract class CombatTestBase
    {
        protected static readonly Vector2 GuestStart = new Vector2(4f, 0f);
        protected static readonly Vector2 HostStart = new Vector2(-4f, 0f);
        /// <summary>Within reach of a swing to the right by the Guest, and its attack covers only the Guest.</summary>
        protected static readonly Vector2 BesideGuest = new Vector2(5.3f, 0f);
        /// <summary>The same beside the Host: within its reach, and its attack covers only the Host.</summary>
        protected static readonly Vector2 BesideHost = new Vector2(-2.7f, 0f);
        /// <summary>Far from everyone: its attacks and reach matter to nobody.</summary>
        protected static readonly Vector2 FarAway = new Vector2(40f, 0f);

        protected HostGuestRig rig;
        /// <summary>What each player is holding and pressing.</summary>
        protected ScriptedInput guestInput, hostInput;
        /// <summary>The Guest's spirit: on the Guest's screen, and the Host's copy of it.</summary>
        protected LanternVitals guest, guestOnHost;
        /// <summary>The Host's spirit: on the Host's screen, and the Guest's copy of it.</summary>
        protected LanternVitals host, hostOnGuest;

        private GameObject floor;

        [NUnit.Framework.SetUp]
        public void CreateRig()
        {
            rig = new HostGuestRig();
            guestInput = new ScriptedInput();
            hostInput = new ScriptedInput();
        }

        [UnityTearDown]
        public IEnumerator ShutDownRig()
        {
            yield return rig.Shutdown();
            Object.Destroy(floor);
            foreach (TrainingDummy dummy in Object.FindObjectsByType<TrainingDummy>(FindObjectsInactive.Include))
                Object.Destroy(dummy.gameObject);
            yield return null;
        }

        protected IEnumerator Connect(bool badConnection = false)
        {
            if (badConnection)
                rig.SimulateBadConnection(roundTripMs: 150, packetLoss: 0.02);
            // Its top is half a Lantern Spirit below zero, so they stand at height zero.
            floor = new GameObject("Floor") { layer = LayerMask.NameToLayer("Ground") };
            floor.transform.position = new Vector2(0f, -1.4f);
            floor.AddComponent<BoxCollider2D>().size = new Vector2(400f, 2f);
            rig.AlsoForGuest(floor);
            Physics2D.SyncTransforms();
            yield return rig.Connect();

            guest = Own(rig.Guest);
            host = Own(rig.Host);
            guestOnHost = On(rig.Host, guest);
            hostOnGuest = On(rig.Guest, host);
            Movement(guest).InputSource = guestInput;
            Movement(host).InputSource = hostInput;
            Place(guest, GuestStart);
            Place(host, HostStart);
            yield return HostGuestRig.WaitUntil(
                () => guest.Health > 0 && hostOnGuest.Health > 0, "the Guest to learn both players' health");
            yield return HostGuestRig.WaitUntil(
                () => Movement(guest).IsGrounded && Movement(host).IsGrounded
                    && Near(guestOnHost, GuestStart) && Near(hostOnGuest, HostStart),
                "both players to stand where they were put, on both screens");
            yield return new WaitForFixedUpdate();
        }

        protected static LanternMovement Movement(LanternVitals spirit) => spirit.GetComponent<LanternMovement>();

        /// <summary>Puts a Lantern Spirit somewhere on every screen still connected, standing still.</summary>
        protected void Place(LanternVitals spirit, Vector2 position)
        {
            foreach (NetworkManager side in new[] { rig.Host, rig.Guest })
            {
                if (!side.ClientManager.Objects.Spawned.TryGetValue(spirit.ObjectId, out NetworkObject spawned))
                    continue;

                var copy = spawned.GetComponent<LanternVitals>();
                if (copy.IsOwner)
                    Movement(copy).Teleport(position);
                else
                    copy.transform.position = position;
            }
        }

        protected static IEnumerator Steps(int count)
        {
            for (int i = 0; i < count; i++)
                yield return new WaitForFixedUpdate();
        }

        private static bool Near(LanternVitals spirit, Vector2 position) =>
            Vector2.Distance(spirit.transform.position, position) < 0.1f;

        /// <summary>The same networked thing on another side's screen.</summary>
        protected static T On<T>(NetworkManager side, T thing) where T : NetworkBehaviour =>
            side.ClientManager.Objects.Spawned[thing.ObjectId].GetComponent<T>();

        /// <summary>Spawns a dummy from the Host and waits until the Guest sees it, healthy.</summary>
        protected IEnumerator SpawnDummy(Vector2 position, System.Action<TrainingDummy, TrainingDummy> spawned)
        {
            var prefab = Resources.Load<NetworkObject>("TrainingDummy");
            NetworkObject instance = Object.Instantiate(prefab, position, Quaternion.identity);
            rig.Host.ServerManager.Spawn(instance);
            yield return HostGuestRig.WaitUntil(
                () => rig.Guest.ClientManager.Objects.Spawned.ContainsKey(instance.ObjectId)
                    && rig.Guest.ClientManager.Objects.Spawned[instance.ObjectId].GetComponent<Damageable>().Health > 0,
                "both sides to have the training dummy");
            yield return new WaitForFixedUpdate();
            var onHost = instance.GetComponent<TrainingDummy>();
            spawned(onHost, On(rig.Guest, onHost));
        }

        private static LanternVitals Own(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(spirit => spirit.IsOwner).GetComponent<LanternVitals>();
    }
}
