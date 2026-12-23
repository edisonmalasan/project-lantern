using System;
using System.Collections.Generic;
using System.Linq;
using FishNet.Managing;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// The Host's rules for falling: who is a Ghost, when a Ghost is revived, and when everyone is down and the
    /// fight starts again. Anything in a fight gets it with FightDirector.For(NetworkManager) and listens.
    /// It only does something on the Host, and sits on the game's network object.
    /// </summary>
    public sealed class FightDirector : MonoBehaviour
    {
        private readonly List<LanternGhost> players = new();
        private NetworkManager network;
        private float restartAt;

        /// <summary>Host only: everyone has just been put back. Put the fight back too.</summary>
        public event Action Restarted;

        /// <summary>Host only: everyone has just fallen, and the screens are about to fade.</summary>
        public event Action EveryoneFell;

        /// <summary>Host only: a Ghost shoved from this point, reaching this far. Move or loosen what is in reach.</summary>
        public event Action<Vector2, float> Shoved;

        /// <summary>Host only: the screens are fading and everyone is about to be put back.</summary>
        public bool IsRestarting { get; private set; }

        /// <summary>Host only: what the players did for each other. Whoever starts a fight clears it.</summary>
        internal TeamTally Tally { get; } = new();

        private static FallSettings Settings => FallSettings.Current;

        public static FightDirector For(NetworkManager network) =>
            network.TryGetComponent(out FightDirector director)
                ? director
                : network.gameObject.AddComponent<FightDirector>();

        private void Awake() => network = GetComponent<NetworkManager>();

        /// <summary>Host only: fade out, put everyone back and start the fight again.</summary>
        public void RequestRestart()
        {
            if (IsRestarting || !network.IsServerStarted)
                return;

            IsRestarting = true;
            // Real time, so that nothing which slows or stops the game can leave the screens black.
            restartAt = Time.unscaledTime + Settings.fadeOutSeconds + Settings.blackSeconds;
            foreach (LanternGhost player in players)
                player.FadeOut();
        }

        /// <summary>
        /// Host only: full health and no Light for everyone, at once, and every Ghost stands up where it floats.
        /// No fade, and nobody is moved. For between one fight and the next.
        /// </summary>
        public void MakeEveryoneFresh()
        {
            if (IsRestarting || !network.IsServerStarted)
                return;

            foreach (LanternGhost player in players)
            {
                player.Vitals.StartAgain();
                player.SetGhost(false);
                player.SetReviveProgress(0f);
            }
        }

        internal void Add(LanternGhost player) => players.Add(player);

        internal void Remove(LanternGhost player) => players.Remove(player);

        internal void Shove(Vector2 from) => Shoved?.Invoke(from, Settings.shoveRadius);

        /// <summary>A hit starts again any revive this player was giving.</summary>
        internal void PlayerWasHit(LanternGhost hit)
        {
            foreach (LanternGhost ghost in players)
            {
                if (ghost.IsGhost && IsClose(hit, ghost))
                    ghost.SetReviveProgress(0f);
            }
        }

        private void Update()
        {
            if (!network.IsServerStarted)
            {
                IsRestarting = false;
                return;
            }

            if (IsRestarting)
            {
                if (Time.unscaledTime >= restartAt)
                    Restart();
                return;
            }

            // Looked at every frame, so it also covers the last standing player leaving.
            if (players.Count > 0 && players.All(player => player.IsDown))
            {
                EveryoneFell?.Invoke();
                RequestRestart();
                return;
            }

            foreach (LanternGhost player in players)
            {
                player.SetGhost(player.IsDown);
                if (player.IsGhost)
                    Revive(player);
                else
                    player.SetReviveProgress(0f);
            }
        }

        private void Revive(LanternGhost ghost)
        {
            float seconds = float.MaxValue;
            foreach (LanternGhost friend in players)
            {
                if (!friend.IsDown && IsClose(friend, ghost))
                    seconds = Mathf.Min(seconds, ReviveSeconds(ghost, friend));
            }

            if (seconds == float.MaxValue)
            {
                ghost.SetReviveProgress(0f);
                return;
            }

            // A share of the whole, so a change of speed part of the way keeps what is already done.
            float done = ghost.ReviveProgress + Time.unscaledDeltaTime / seconds;
            if (done < 1f)
            {
                ghost.SetReviveProgress(done);
                return;
            }

            ghost.Vitals.Revive(Settings.reviveHealth, Settings.safeSecondsAfterRevive);
            ghost.SetGhost(false);
            ghost.SetReviveProgress(0f);
            Tally.AddRevive();
        }

        /// <summary>The one place the time of a revive is decided: shorter while the friend's Tether is on the Ghost.</summary>
        private static float ReviveSeconds(LanternGhost ghost, LanternGhost friend) =>
            friend.GetComponent<LanternTether>().HostHolds(ghost.GetComponent<LanternTether>())
                ? Settings.tetheredReviveSeconds
                : Settings.reviveSeconds;

        private static bool IsClose(LanternGhost one, LanternGhost other) =>
            Vector2.Distance(one.transform.position, other.transform.position) <= Settings.reviveDistance;

        private void Restart()
        {
            IsRestarting = false;
            foreach (LanternGhost player in players)
            {
                player.Vitals.StartAgain();
                player.SetGhost(false);
                player.SetReviveProgress(0f);
                player.GetComponent<LanternTether>().EndTethers();
                player.ReturnToStart();
            }
            Restarted?.Invoke();
        }
    }
}
