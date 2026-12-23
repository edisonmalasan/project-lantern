using System;
using System.Collections;
using System.Collections.Generic;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Utility.Performance;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;

namespace Lantern.Tests
{
    /// <summary>
    /// The Guest's own physics space: a scene of its own, holding everything FishNet makes for the Guest and the
    /// Guest's copy of the scenery. The Host stays in the space Unity runs by itself. Used through HostGuestRig.
    /// Unity neither steps such a space nor moves its bodies smoothly between steps, so both are done here. A test
    /// of the Guest's smooth movement therefore tests the game with this stand-in; the Host has Unity's own.
    /// </summary>
    [DefaultExecutionOrder(-32000)]
    public sealed class GuestSpace : MonoBehaviour
    {
        // Two scenes may not have the same name, and one may be left over from a test that failed.
        private static int made;

        private readonly List<(GameObject original, GameObject copy)> copies = new();
        private readonly List<Glide> glides = new();
        // Nothing under it wakes up.
        private Transform asleep;

        public static GuestSpace Create()
        {
            Scene scene = SceneManager.CreateScene($"Guest {made++}", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
            var holder = new GameObject("Guest's physics");
            SceneManager.MoveGameObjectToScene(holder, scene);
            var space = holder.AddComponent<GuestSpace>();
            holder.AddComponent<Clock>().Space = space;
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
            network.gameObject.AddComponent<Pool>().Space = this;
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

        private void OnEnable() => ChangeFrame(systems =>
        {
            // Where Unity does it for the common space: after the physics steps, before every Update.
            int place = systems.FindIndex(system => system.type == typeof(PreUpdate.Physics2DUpdate));
            systems.Insert(place + 1, new PlayerLoopSystem { type = typeof(GuestSpace), updateDelegate = ShowGlides });
        });

        private void OnDisable() => ChangeFrame(systems => systems.RemoveAll(system => system.updateDelegate == ShowGlides));

        /// <summary>Changes what Unity does in each frame just before the Updates.</summary>
        private static void ChangeFrame(Action<List<PlayerLoopSystem>> change)
        {
            PlayerLoopSystem frame = PlayerLoop.GetCurrentPlayerLoop();
            int part = Array.FindIndex(frame.subSystemList, system => system.type == typeof(PreUpdate));
            var systems = new List<PlayerLoopSystem>(frame.subSystemList[part].subSystemList);
            change(systems);
            frame.subSystemList[part].subSystemList = systems.ToArray();
            PlayerLoop.SetPlayerLoop(frame);
        }

        private void ShowGlides()
        {
            glides.RemoveAll(glide => glide.IsGone);
            foreach (Glide glide in glides)
                glide.Show();
        }

        private void Add(NetworkObject made)
        {
            if (made.TryGetComponent(out Rigidbody2D body) && !glides.Exists(glide => glide.IsOf(body)))
                glides.Add(new Glide(body));
        }

        private void Step()
        {
            glides.RemoveAll(glide => glide.IsGone);
            foreach (Glide glide in glides)
                glide.BeforeStep();
            gameObject.scene.GetPhysicsScene2D().Simulate(Time.fixedDeltaTime);
            foreach (Glide glide in glides)
                glide.AfterStep();
        }

        // Before anything asks physics in this step.
        private void FixedUpdate()
        {
            glides.RemoveAll(glide => glide.IsGone);
            foreach (Glide glide in glides)
                glide.PutBack();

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
            public GuestSpace Space { get; set; }

            private void FixedUpdate() => Space.Step();
        }

        /// <summary>
        /// Shows a body on its way from where the last step found it to where that step put it, if it asks for that
        /// with its interpolation setting. Only the picture glides: the body is back in its real place for each step.
        /// An instant move cuts. One limit: after Physics2D.SyncTransforms between steps, the body reads as being where
        /// the picture is until the next frame.
        /// </summary>
        private sealed class Glide
        {
            private readonly Rigidbody2D body;
            private Vector2 from, to;
            // Where this left the picture. Found anywhere else, somebody moved it, and it stays there.
            private Vector3 shown;
            private bool gliding, cut;

            public Glide(Rigidbody2D body)
            {
                this.body = body;
                if (body.TryGetComponent(out LanternMovement movement))
                    movement.Teleported += () => cut = true;
            }

            public bool IsGone => body == null;

            public bool IsOf(Rigidbody2D other) => body == other;

            public void BeforeStep()
            {
                from = body.position;
                cut = false;
            }

            // A FallReturn moves a player instantly inside the step itself.
            public void AfterStep()
            {
                if (IsGone)
                    return;
                to = body.position;
                shown = body.transform.position;
                gliding = body.interpolation == RigidbodyInterpolation2D.Interpolate && body.gameObject.activeInHierarchy;
            }

            public void Show()
            {
                if (!IsUntouched())
                    return;
                FreeBody();
                MovePicture(Vector2.Lerp(from, to, (Time.time - Time.fixedTime) / Time.fixedDeltaTime));
            }

            public void PutBack()
            {
                if (!IsUntouched())
                    return;
                FreeBody();
                MovePicture(body.position);
            }

            // Physics2D.SyncTransforms, called while the picture was on its way, takes the body along to it.
            private void FreeBody()
            {
                if (body.position == (Vector2)shown)
                    body.position = to;
            }

            private bool IsUntouched() => gliding = gliding && !cut && body.transform.position == shown;

            private void MovePicture(Vector2 there)
            {
                body.transform.position = new Vector3(there.x, there.y, shown.z);
                shown = body.transform.position;
            }
        }

        private sealed class Pool : DefaultObjectPool
        {
            public GuestSpace Space { get; set; }

            public override NetworkObject RetrieveObject(int prefabId, ushort collectionId, ObjectPoolRetrieveOption options,
                Transform parent = null, Vector3? nullablePosition = null, Quaternion? nullableRotation = null,
                Vector3? nullableScale = null, bool asServer = true)
            {
                NetworkObject made = base.RetrieveObject(prefabId, collectionId, options, parent, nullablePosition,
                    nullableRotation, nullableScale, asServer);
                if (made == null)
                    return null;
                if (made.transform.parent == null)
                    SceneManager.MoveGameObjectToScene(made.gameObject, Space.gameObject.scene);
                Space.Add(made);
                return made;
            }
        }
    }
}
