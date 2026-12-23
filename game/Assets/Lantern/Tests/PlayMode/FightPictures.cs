using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using FishNet.Object;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// Plays the important moments of the fight and saves a picture of each, as the Host and as the Guest see it,
    /// for people to look at. It has the game scene's own camera and light. It runs only if LANTERN_PICTURES names
    /// a folder, and it must run without -nographics. Not in the pictures: words drawn with OnGUI (the line after
    /// a loss). The far city stands where the Host's camera puts it, also in the Guest's pictures.
    /// </summary>
    public sealed class FightPictures : BellTestBase
    {
        private const int Wide = 1920, High = 1080;

        private string folder;
        private Camera hostView, guestView;
        private ScriptedTether hostThread, guestThread;
        private Photographer photographer;
        private int taken;

        [UnitySetUp]
        public IEnumerator OpenTheGameScene()
        {
            folder = System.Environment.GetEnvironmentVariable("LANTERN_PICTURES");
            if (string.IsNullOrEmpty(folder))
                Assert.Ignore("Only on request: set LANTERN_PICTURES to a folder.");
            Directory.CreateDirectory(folder);

            // Only its camera and light are wanted: the rig makes the game, and the test its own room.
            SceneManager.sceneLoaded += KeepCameraAndLight;
            yield return SceneManager.LoadSceneAsync("Playable", LoadSceneMode.Additive);
            SceneManager.sceneLoaded -= KeepCameraAndLight;

            hostView = Camera.main;
            guestView = Object.Instantiate(hostView.gameObject, hostView.transform.parent).GetComponent<Camera>();
            guestView.tag = "Untagged";
            guestView.enabled = false;
            Object.DestroyImmediate(guestView.GetComponent<AudioListener>());
            hostView.targetTexture = new RenderTexture(Wide, High, 24);
            guestView.targetTexture = new RenderTexture(Wide, High, 24);
            photographer = new GameObject("Photographer").AddComponent<Photographer>();
        }

        [UnityTearDown]
        public IEnumerator CloseTheGameScene()
        {
            if (photographer == null)
                yield break;
            Object.Destroy(photographer.gameObject);
            foreach (Camera view in new[] { hostView, guestView })
            {
                RenderTexture film = view.targetTexture;
                view.targetTexture = null;
                Object.Destroy(film);
            }
            yield return SceneManager.UnloadSceneAsync("Playable");
        }

        private static void KeepCameraAndLight(Scene scene, LoadSceneMode mode)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.GetComponent<GameSceneStart>() != null || root.GetComponentInChildren<BossArena>() != null)
                    Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator A_WaitingMovingAndSwinging()
        {
            yield return Begin("a");
            yield return new WaitForSeconds(0.5f);
            yield return Both("waiting");

            hostInput.Move = 1f;
            guestInput.Move = -1f;
            yield return new WaitForSeconds(0.2f);
            yield return Both("running");
            hostInput.PressJump();
            guestInput.PressDash();
            yield return new WaitForSeconds(0.12f);
            yield return Both("jump-and-dash");
            hostInput.JumpHeld = false;
            hostInput.Move = guestInput.Move = 0f;
            yield return new WaitForSeconds(1f);

            TetherTarget hook = arena.GetComponentsInChildren<TetherTarget>()
                .OrderBy(found => found.transform.position.x).First();
            Vector2 at = hook.transform.position;
            Place(host, at + new Vector2(-2.5f, -3f));
            hostThread.Aim = new Vector2(2.5f, 3f).normalized;
            yield return new WaitForSeconds(0.05f);
            yield return Both("hook-glows");
            // Saving a picture takes long enough to fall out of place.
            Place(host, at + new Vector2(-2.5f, -3f));
            yield return new WaitForFixedUpdate();
            hostThread.Press();
            hostInput.Move = 1f;
            yield return new WaitForSeconds(0.3f);
            yield return Both("swing-1");
            yield return new WaitForSeconds(0.3f);
            yield return Both("swing-2");
            Debug.Log($"PICTURES swinging: attached {host.GetComponent<LanternTether>().IsAttached}");
            hostThread.LetGo();
            hostInput.Move = 0f;
        }

        [UnityTest]
        public IEnumerator A_BothEndsOfTheRoom()
        {
            yield return Begin("a-ends");
            foreach (float x in new[] { -11f, 11f })
            {
                Place(host, new Vector2(x, 0f));
                yield return new WaitForSeconds(0.5f);
                yield return Shot(x < 0f ? "left" : "right", hostView);
            }
        }

        [UnityTest]
        public IEnumerator B_TheFightStarts()
        {
            yield return Begin("b");
            Vector2 clapper = bell.Clapper.transform.position;
            Place(host, new Vector2(clapper.x, clapper.y - 1.6f));
            hostInput.Vertical = 1f;
            hostInput.PressAttack();
            yield return new WaitForSeconds(0.08f);
            yield return Both("first-hit");
            hostInput.Vertical = 0f;
            Debug.Log($"PICTURES after the first hit the phase is {bell.Phase}");
            if (bell.Phase != BellPhase.Fighting)
                yield return StartFight();
            yield return new WaitForSeconds(1.5f);
            yield return Both("fighting");
        }

        [UnityTest]
        public IEnumerator C_Attack([Values] BellMove move, [Values] bool secondPhase)
        {
            yield return Begin($"c-{move}-{(secondPhase ? 2 : 1)}".ToLowerInvariant());
            yield return StartFight();
            if (secondPhase)
                yield return BreakClapper();
            yield return new WaitForSeconds(0.3f);
            yield return Attack(move, move == BellMove.Snare ? guestOnHost : host);
            float warning = bell.Pattern.Warning;
            yield return HostGuestRig.WaitUntil(
                () => bell.Pattern == null || bell.PatternTime >= warning * 0.7f, "the warning");
            yield return Both("warning");
            foreach (float after in new[] { 0.15f, 0.6f, 1.2f })
            {
                yield return HostGuestRig.WaitUntil(
                    () => bell.Pattern == null || bell.PatternTime >= warning + after, "the attack");
                yield return Both($"after-{after:0.00}");
            }
        }

        [UnityTest]
        public IEnumerator D_ThreadsBetweenFriends()
        {
            yield return Begin("d");
            Place(host, new Vector2(-2f, 0f));
            yield return new WaitForSeconds(0.3f);
            Place(guest, new Vector2(1.5f, 3f));
            yield return new WaitForFixedUpdate();
            guestThread.Aim = ((Vector2)(hostOnGuest.transform.position - guest.transform.position)).normalized;
            guestThread.Press();
            yield return new WaitForSeconds(0.35f);
            yield return Both("guest-holds-host");
            Debug.Log($"PICTURES friend held: {guest.GetComponent<LanternTether>().IsAttached}");
            guestThread.LetGo();
        }

        [UnityTest]
        public IEnumerator E_PullingTheWeakPoint()
        {
            yield return Begin("e");
            yield return StartFight();
            yield return BreakClapper();
            Place(guest, new Vector2(-5f, 0f));
            Place(host, new Vector2(-2f, 0f));
            yield return new WaitForSeconds(0.3f);
            yield return Attack(BellMove.Slam, guestOnHost);
            yield return new WaitForSeconds(0.4f);
            Place(guest, new Vector2(2f, 0f));
            yield return HostGuestRig.WaitUntil(() => bell.CanPullWeakPoint, "the Bell to be stuck");
            yield return Both("can-be-pulled");
            // Over the wave, and back in place after the time the picture took.
            Place(host, new Vector2(-2f, 2.5f));
            yield return new WaitForFixedUpdate();
            hostThread.Aim = (bell.WeakPointPosition - Movement(host).Position).normalized;
            hostThread.Press();
            yield return HostGuestRig.WaitUntil(() => bell.IsWeakPointOpen, "the pull", 2f);
            yield return Both("pulled-open");
            Debug.Log($"PICTURES weak point open: {bell.IsWeakPointOpen}");
            hostThread.LetGo();
        }

        [UnityTest]
        public IEnumerator F_FallingAndGettingUp()
        {
            yield return Begin("f");
            yield return StartFight();
            Assert.IsTrue(guestOnHost.Hurt(1));
            yield return new WaitForSeconds(0.1f);
            yield return Both("hurt");
            yield return new WaitForSeconds(2f);
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return new WaitForSeconds(0.15f);
            yield return Both("falling");
            var ghost = guest.GetComponent<LanternGhost>();
            yield return HostGuestRig.WaitUntil(() => ghost.IsGhost, "the Ghost");
            yield return new WaitForSeconds(0.6f);
            yield return Both("ghost");
            Place(host, (Vector2)guestOnHost.transform.position + Vector2.left * 0.8f);
            yield return new WaitForSeconds(1f);
            yield return Both("getting-up");
            yield return HostGuestRig.WaitUntil(() => !ghost.IsGhost, "the revive");
            yield return new WaitForSeconds(0.1f);
            yield return Both("up-again");
        }

        [UnityTest]
        public IEnumerator G_EveryoneFalls()
        {
            yield return Begin("g");
            yield return StartFight();
            bell.GetComponent<Damageable>().TakeHit(5, host.GetComponent<LanternBlade>());
            Assert.IsTrue(guestOnHost.Hurt(99));
            Assert.IsTrue(host.Hurt(99));
            yield return new WaitForSeconds(0.3f);
            yield return Both("both-down");
            yield return new WaitForSeconds(0.7f);
            yield return Both("fading");
            yield return HostGuestRig.WaitUntil(
                () => guest.Health == 5 && host.Health == 5 && host.GetComponent<GhostView>().Black <= 0f
                    && guest.GetComponent<GhostView>().Black <= 0f, "both to be back", 15f);
            yield return new WaitForSeconds(0.3f);
            yield return Both("back");
        }

        [UnityTest]
        public IEnumerator H_TheBellIsBeaten()
        {
            yield return Begin("h");
            yield return StartFight();
            yield return BreakClapper();
            yield return new WaitForSeconds(0.3f);
            bell.GetComponent<Damageable>().TakeHit(bell.Health, host.GetComponent<LanternBlade>());
            yield return new WaitForSeconds(0.2f);
            yield return Both("beaten-0.2");
            yield return new WaitForSeconds(1.5f);
            yield return Both("beaten-1.7");
            Debug.Log($"PICTURES beaten: {bell.Phase}");
            yield return HostGuestRig.WaitUntil(() => bell.Phase == BellPhase.Waiting, "it to hang again", 15f);
            yield return new WaitForSeconds(0.5f);
            yield return Both("hangs-again");
        }

        [UnityTest]
        public IEnumerator I_TheGuestLeavesAndComesBack()
        {
            yield return Begin("i");
            yield return StartFight();
            yield return GuestLeaves();
            yield return new WaitForSeconds(0.3f);
            yield return Shot("alone", hostView);
            rig.Guest.ClientManager.StartConnection("127.0.0.1");
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 2 && HostGuestRig.SpiritsSeenBy(rig.Guest).Length == 2,
                "the Guest to be back");
            yield return new WaitForSeconds(1f);
            yield return Both("together-again");
        }

        private string scene;

        private IEnumerator Begin(string name)
        {
            scene = name;
            taken = 0;
            // Not while the scene opens: the rig is made after that.
            hostView.GetComponent<FollowCamera>().Network = rig.Host;
            guestView.GetComponent<FollowCamera>().Network = rig.Guest;
            yield return EnterArena(badConnection: true);
            host.GetComponent<LanternTether>().InputSource = hostThread = new ScriptedTether();
            guest.GetComponent<LanternTether>().InputSource = guestThread = new ScriptedTether();
            yield return new WaitForSeconds(0.3f);
        }

        /// <summary>The same moment on both screens. The Guest's is one frame later.</summary>
        private IEnumerator Both(string what)
        {
            taken++;
            yield return Shot(what, hostView);
            yield return Shot(what, guestView);
        }

        private IEnumerator Shot(string what, Camera view)
        {
            bool isHost = view == hostView;
            photographer.Take(view, isHost ? rig.Host : rig.Guest, isHost ? rig.Guest : rig.Host,
                Path.Combine(folder, $"{scene}-{taken:00}-{what}-{(isHost ? "host" : "guest")}.png"));
            while (photographer.IsBusy)
                yield return null;
        }

        /// <summary>Draws one side's screen at the end of a frame, after everything has moved.</summary>
        [DefaultExecutionOrder(32001)]
        private sealed class Photographer : MonoBehaviour
        {
            // Only pictures need it, so the game does not show it to anybody.
            private static readonly FieldInfo Curtain =
                typeof(GhostView).GetField("curtain", BindingFlags.Instance | BindingFlags.NonPublic);

            private Camera view;
            private FishNet.Managing.NetworkManager mine, other;
            private string file;

            public bool IsBusy => file != null;

            public void Take(Camera from, FishNet.Managing.NetworkManager side, FishNet.Managing.NetworkManager otherSide,
                string path) => (view, mine, other, file) = (from, side, otherSide, path);

            private void LateUpdate()
            {
                if (file == null)
                    return;

                // Everything of the other side: its networked things, and its layers over the screen.
                var hidden = new List<Renderer>();
                HashSet<Transform> loose = LoosePartsOf(other);
                foreach (Renderer drawn in FindObjectsByType<Renderer>())
                {
                    var owner = drawn.GetComponentInParent<NetworkObject>();
                    bool isOther = owner != null ? owner.NetworkManager == other : loose.Contains(drawn.transform.root);
                    if (!isOther || drawn.forceRenderingOff)
                        continue;
                    drawn.forceRenderingOff = true;
                    hidden.Add(drawn);
                }
                HashSet<Canvas> notMine = LayersOf(other);
                var layers = new List<(Canvas layer, bool was)>();
                foreach (Canvas layer in FindObjectsByType<Canvas>())
                {
                    if (!layer.isRootCanvas)
                        continue;
                    layers.Add((layer, layer.enabled));
                    layer.enabled &= !notMine.Contains(layer);
                    layer.renderMode = RenderMode.ScreenSpaceCamera;
                    layer.worldCamera = view;
                    layer.planeDistance = 1f;
                }
                Canvas.ForceUpdateCanvases();
                view.Render();

                RenderTexture before = RenderTexture.active;
                RenderTexture.active = view.targetTexture;
                var picture = new Texture2D(Wide, High, TextureFormat.RGB24, false);
                picture.ReadPixels(new Rect(0, 0, Wide, High), 0, 0);
                RenderTexture.active = before;
                File.WriteAllBytes(file, picture.EncodeToPNG());
                Destroy(picture);

                foreach (Renderer drawn in hidden)
                    drawn.forceRenderingOff = false;
                foreach ((Canvas layer, bool was) in layers)
                {
                    layer.renderMode = RenderMode.ScreenSpaceOverlay;
                    layer.enabled = was;
                }
                file = null;
            }

            /// <summary>Threads and sparks, which do not hang under the thing they belong to but in a "holder".</summary>
            private static HashSet<Transform> LoosePartsOf(FishNet.Managing.NetworkManager side)
            {
                var found = new HashSet<Transform>();
                foreach (NetworkObject thing in FindObjectsByType<NetworkObject>())
                    if (thing.NetworkManager == side)
                        foreach (MonoBehaviour part in thing.GetComponentsInChildren<MonoBehaviour>())
                            if (part.GetType().GetField("holder", BindingFlags.Instance | BindingFlags.NonPublic)
                                    ?.GetValue(part) is Transform holder && holder != null)
                                found.Add(holder.root);
                return found;
            }

            private static HashSet<Canvas> LayersOf(FishNet.Managing.NetworkManager side)
            {
                var found = new HashSet<Canvas>();
                foreach (LanternSpirit spirit in HostGuestRig.SpiritsSeenBy(side))
                {
                    if (spirit.TryGetComponent(out CombatHud hud) && hud.Layer != null)
                        found.Add(hud.Layer);
                    if (spirit.TryGetComponent(out GhostView ghost)
                        && Curtain.GetValue(ghost) is Component black && black != null)
                        found.Add(black.GetComponent<Canvas>());
                }
                return found;
            }
        }
    }
}
