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
    /// A connected Host and Guest, the two Lantern Spirits as each side sees them, and training dummies.
    /// The Guest's spirit stands at x = 4 and the Host's at x = -4.
    /// </summary>
    public abstract class CombatTestBase
    {
        protected static readonly Vector2 GuestStart = new Vector2(4f, 0f);
        protected static readonly Vector2 HostStart = new Vector2(-4f, 0f);
        /// <summary>Within reach of a swing to the right by the Guest, and its attack covers only the Guest.</summary>
        protected static readonly Vector2 BesideGuest = new Vector2(5.3f, 0f);
        /// <summary>Far from everyone: its attacks and reach matter to nobody.</summary>
        protected static readonly Vector2 FarAway = new Vector2(40f, 0f);

        protected HostGuestRig rig;
        /// <summary>The Guest's spirit: on the Guest's screen, and the Host's copy of it.</summary>
        protected LanternVitals guest, guestOnHost;
        /// <summary>The Host's spirit: on the Host's screen, and the Guest's copy of it.</summary>
        protected LanternVitals host, hostOnGuest;

        [NUnit.Framework.SetUp]
        public void CreateRig() => rig = new HostGuestRig();

        [UnityTearDown]
        public IEnumerator ShutDownRig()
        {
            yield return rig.Shutdown();
            foreach (TrainingDummy dummy in Object.FindObjectsByType<TrainingDummy>(FindObjectsInactive.Include))
                Object.Destroy(dummy.gameObject);
            yield return null;
        }

        protected IEnumerator Connect(bool badConnection = false)
        {
            if (badConnection)
                rig.SimulateBadConnection(roundTripMs: 150, packetLoss: 0.02);
            yield return rig.Connect();

            guest = Own(rig.Guest);
            host = Own(rig.Host);
            guestOnHost = On(rig.Host, guest);
            hostOnGuest = On(rig.Guest, host);
            Place(guest, GuestStart);
            Place(host, HostStart);
            yield return HostGuestRig.WaitUntil(
                () => guest.Health > 0 && hostOnGuest.Health > 0, "the Guest to learn both players' health");
            yield return new WaitForFixedUpdate();
        }

        /// <summary>Puts a Lantern Spirit somewhere on both screens.</summary>
        protected void Place(LanternVitals spirit, Vector2 position)
        {
            On(rig.Host, spirit).transform.position = position;
            On(rig.Guest, spirit).transform.position = position;
        }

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
