using System.Collections;
using System.Collections.Generic;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Utility.Performance;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lantern.Tests
{
    /// <summary>
    /// The Guest's own physics space: a scene of its own, holding everything FishNet makes for the Guest and the
    /// Guest's copy of the scenery. The Host stays in the space Unity runs by itself. Used through HostGuestRig.
    /// </summary>
    [DefaultExecutionOrder(-32000)]
    public sealed class GuestSpace : MonoBehaviour
    {
        // Two scenes may not have the same name, and one may be left over from a test that failed.
        private static int made;

        private readonly List<(GameObject original, GameObject copy)> copies = new();
        // Nothing under it wakes up.
        private Transform asleep;

        public static GuestSpace Create()
        {
            Scene scene = SceneManager.CreateScene($"Guest {made++}", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
            var holder = new GameObject("Guest's physics");
            SceneManager.MoveGameObjectToScene(holder, scene);
            var space = holder.AddComponent<GuestSpace>();
            holder.AddComponent<Clock>();
            space.asleep = new GameObject("Asleep").transform;
            space.asleep.gameObject.SetActive(false);
            space.asleep.SetParent(holder.transform);
            return space;
        }

        /// <summary>A network whose objects all appear in this space.</summary>
        public NetworkManager CreateNetwork(NetworkManager prefab)
        {
            // It takes the pool it finds on itself as it wakes up.
            NetworkManager network = Instantiate(prefab, asleep);
            network.gameObject.AddComponent<Pool>().Space = gameObject.scene;
            network.transform.SetParent(null);
            return network;
        }

        public void Copy(GameObject original)
        {
            GameObject copy = Instantiate(original, original.transform.position, original.transform.rotation, asleep);
            // Tests look scenery up by its name.
            copy.name = $"{original.name} of the Guest";
            foreach (MonoBehaviour script in copy.GetComponentsInChildren<MonoBehaviour>(true))
                if (script is not FallReturn)
                    DestroyImmediate(script);
            foreach (Renderer picture in copy.GetComponentsInChildren<Renderer>(true))
                DestroyImmediate(picture);
            copy.transform.SetParent(null);
            copies.Add((original, copy));
        }

        public void Take(GameObject scenery) => SceneManager.MoveGameObjectToScene(scenery, gameObject.scene);

        public IEnumerator Remove()
        {
            if (this != null)
                yield return SceneManager.UnloadSceneAsync(gameObject.scene);
        }

        // Before anything asks physics in this step.
        private void FixedUpdate()
        {
            for (int i = copies.Count - 1; i >= 0; i--)
            {
                (GameObject original, GameObject copy) = copies[i];
                copy.SetActive(original != null && original.activeInHierarchy);
                if (original != null)
                    continue;
                Destroy(copy);
                copies.RemoveAt(i);
            }
        }

        /// <summary>
        /// Unity steps only the common physics space by itself, after every FixedUpdate. This is the same moment.
        /// </summary>
        [DefaultExecutionOrder(32000)]
        private sealed class Clock : MonoBehaviour
        {
            private void FixedUpdate() => gameObject.scene.GetPhysicsScene2D().Simulate(Time.fixedDeltaTime);
        }

        private sealed class Pool : DefaultObjectPool
        {
            public Scene Space { get; set; }

            public override NetworkObject RetrieveObject(int prefabId, ushort collectionId, ObjectPoolRetrieveOption options,
                Transform parent = null, Vector3? nullablePosition = null, Quaternion? nullableRotation = null,
                Vector3? nullableScale = null, bool asServer = true)
            {
                NetworkObject made = base.RetrieveObject(prefabId, collectionId, options, parent, nullablePosition,
                    nullableRotation, nullableScale, asServer);
                if (made != null && made.transform.parent == null)
                    SceneManager.MoveGameObjectToScene(made.gameObject, Space);
                return made;
            }
        }
    }
}
