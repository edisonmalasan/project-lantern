using System;
using System.Collections;
using System.Globalization;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// For trying two copies of a development build on one PC without clicking:
    ///   -lantern-play            start as Host
    ///   -lantern-join ADDRESS    join a Host
    ///   -lantern-leave-after N   leave after N seconds
    /// The log then says how many Lantern Spirits this copy can see.
    /// </summary>
    public sealed class CommandLineStart : MonoBehaviour
    {
        private int seen = -1;
        private SessionEnd told;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ReadOptions()
        {
            if (!Debug.isDebugBuild || Application.isEditor)
                return;

            string[] args = Environment.GetCommandLineArgs();
            bool play = Array.IndexOf(args, "-lantern-play") >= 0;
            string address = ValueAfter(args, "-lantern-join");
            if (!play && address == null)
                return;

            var driver = new GameObject(nameof(CommandLineStart)).AddComponent<CommandLineStart>();
            DontDestroyOnLoad(driver.gameObject);
            if (ValueAfter(args, "-lantern-leave-after") is { } seconds)
                driver.StartCoroutine(LeaveAfter(float.Parse(seconds, CultureInfo.InvariantCulture)));

            // Made before anything asks for Current, so that this start stays on the local network.
            GameSession session = GameSession.Create();
            if (play)
                session.Play();
            else
                session.Join(address);
        }

        private static string ValueAfter(string[] args, string name)
        {
            int at = Array.IndexOf(args, name);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
        }

        private static IEnumerator LeaveAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            GameSession.Current.Leave();
        }

        private void Update()
        {
            int spirits = FindObjectsByType<LanternSpirit>().Length;
            if (spirits != seen)
            {
                seen = spirits;
                Debug.Log($"[Lantern] Lantern Spirits visible: {spirits}");
            }

            SessionEnd end = GameSession.Current.LastEnd;
            if (end != told)
            {
                told = end;
                Debug.Log($"[Lantern] Message on screen: '{UiText.Message(end)}'");
            }
        }
    }
}
