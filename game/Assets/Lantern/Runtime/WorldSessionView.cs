using System;
using System.Collections.Generic;
using System.IO;
using FishNet.Component.Transforming;
using FishNet.Managing;
using FishNet.Object;
using Lantern.Rules;
using UnityEngine;

namespace Lantern
{
    /// <summary>Connects one PC's WorldSession to its own FishNet objects. GameSession owns its lifetime.</summary>
    internal sealed class WorldSessionView : IDisposable
    {
        private readonly NetworkManager network;
        private readonly WorldPost post;
        private readonly Dictionary<int, LanternSpirit> players = new();
        private readonly List<MonoBehaviour> views = new();
        private Folder folder;
        private WorldGuest watching;
        private LanternSpirit owner;

        internal WorldSession Session { get; private set; }
        internal IReadOnlyDictionary<int, LanternSpirit> Players => players;
        internal bool Playing => owner != null && Session.State == WorldSessionState.Playing;

        internal WorldSessionView(NetworkManager network, bool host)
        {
            this.network = network;
            post = new WorldPost(network, host);
        }

        internal SessionEnd Open(bool host, string path)
        {
            try
            {
                folder = new Folder(path);
                var saves = new Saves(folder);
                Session = new WorldSession(saves, post, 0.8f, 0.8f);
                var characters = saves.ListCharacters();
                Guid id;
                if (characters.Count == 0)
                {
                    id = Guid.NewGuid();
                    var character = new SavedCharacter(id, "Wick", Bag.ToStartWith());
                    saves.Save(character, DateTime.UtcNow);
                    saves.Close(character);
                }
                else
                    id = characters[0].Id;
                if (host)
                {
                    int local = network.ClientManager.Connection.ClientId;
                    var worlds = saves.ListWorlds();
                    if (worlds.Count == 0)
                        Session.OpenNew(FeelWorld.New(Guid.NewGuid(), "First evening"), id, local);
                    else
                        Session.Open(worlds[0].Id, id, local);
                }
                else
                    Session.Join(id);
                StepClock();
                if (Session.State == WorldSessionState.Over)
                    return Reason();
                post.Start(Session);
                network.ClientManager.Objects.OnSpawnedRemove += Removed;
                network.TimeManager.OnPostTick += HoldWhileLoading;
                return SessionEnd.None;
            }
            catch (SaveRefusedException wrong)
            {
                return CannotOpen(wrong.Why);
            }
            catch (Exception wrong) when (wrong is IOException || wrong is UnauthorizedAccessException)
            {
                return SessionEnd.CannotOpenWorld;
            }
        }

        private static SessionEnd CannotOpen(SaveRefusal? why) =>
            why == SaveRefusal.OpenElsewhere ? SessionEnd.SaveInUse : SessionEnd.CannotOpenWorld;

        private SessionEnd Reason() => Session.Refused switch
        {
            JoinRefusal.OtherVersion => SessionEnd.OtherVersion,
            JoinRefusal.AlreadyHere => SessionEnd.AlreadyHere,
            JoinRefusal.CharacterUnreadable => SessionEnd.CharacterUnreadable,
            _ => CannotOpen(Session.SaveRefused)
        };

        private void StepClock()
        {
            var time = network.TimeManager;
            Session.Step(time.TicksToTime(time.Tick), DateTime.UtcNow);
        }

        // FishNet can spawn after GameSession.Update. Stop a new player before its first physics step.
        private void HoldWhileLoading()
        {
            foreach (NetworkObject spawned in network.ClientManager.Objects.Spawned.Values)
                if (spawned.TryGetComponent(out LanternSpirit spirit) && spirit.OnStartClientCalled &&
                    !players.ContainsKey(spirit.OwnerId))
                    Hold(spirit);
        }

        private static void Hold(LanternSpirit spirit)
        {
            if (spirit.TryGetComponent(out CombatControls controls))
                controls.enabled = false;
            if (spirit.TryGetComponent(out CombatHud hud))
                hud.enabled = false;
            spirit.Movement.enabled = spirit.GetComponent<LanternTether>().enabled = false;
        }

        internal SessionEnd Step()
        {
            StepClock();
            if (Session.State == WorldSessionState.Over)
                return Reason();
            foreach (NetworkObject spawned in network.ClientManager.Objects.Spawned.Values)
            {
                if (!spawned.TryGetComponent(out LanternSpirit spirit) || !spirit.OnStartClientCalled)
                    continue;
                int player = spirit.OwnerId;
                if (!players.ContainsKey(player))
                {
                    Hold(spirit);
                    if (Session.State != WorldSessionState.Playing || !Session.Me.Lives.ContainsKey(player))
                        continue;
                    players.Add(player, spirit);
                    spirit.Movement.enabled = spirit.IsOwner;
                    spirit.GetComponent<LanternTether>().enabled = true;
                    spirit.EnterWorld(Session.Me, player, players);
                    if (spirit.IsOwner)
                    {
                        owner = spirit;
                        watching = Session.Me;
                        watching.Moved += Moved;
                        Teleport(Session.StartsAt.Value);
                    }
                }
                if (spirit == owner && watching.Ground != null)
                    spirit.Movement.enabled = watching.Ground.Has(spirit.Movement.WorldBody);
                if (Session.Host != null && Session.Host.IsIn(player))
                    Session.Host.See(player, spirit.Movement.WorldBody);
            }
            if (owner != null && !bound)
            {
                bound = true;
                Bind("WorldView");
                Bind("WorldControls");
                Bind("WorldSound");
            }
            return SessionEnd.None;
        }

        private bool bound;

        // S3, S4 and S5 can arrive independently. Each lives on the owner and has the same Bind signature.
        private void Bind(string name)
        {
            Type type = typeof(GameSession).Assembly.GetType("Lantern." + name);
            if (type == null)
                return;
            var view = (MonoBehaviour)owner.gameObject.AddComponent(type);
            views.Add(view);
            type.GetMethod("Bind", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic).Invoke(view, new object[] { Session, owner, players });
        }

        private void Moved(int player, Body body, MovedWhy why)
        {
            if (owner != null && player == watching.Player)
                Teleport(body);
        }

        private void Teleport(Body body)
        {
            owner.Movement.Teleport(new Vector2(body.X, body.Y));
            owner.Movement.enabled = watching.Ground == null || watching.Ground.Has(body);
            owner.GetComponent<NetworkTransform>().Teleport();
        }

        private void Removed(int id, NetworkObject spawned)
        {
            if (!spawned.TryGetComponent(out LanternSpirit spirit))
                return;
            foreach (var pair in players)
                if (pair.Value == spirit)
                {
                    if (spirit == owner)
                        Unbind();
                    spirit.LeaveWorld();
                    players.Remove(pair.Key);
                    return;
                }
        }

        private void Unbind()
        {
            if (watching != null)
                watching.Moved -= Moved;
            watching = null;
            for (int i = views.Count - 1; i >= 0; i--)
                if (views[i] != null)
                {
                    views[i].enabled = false;
                    UnityEngine.Object.Destroy(views[i]);
                }
            views.Clear();
            bound = false;
            owner = null;
        }

        private void ReleasePlayers(bool dropped = false)
        {
            Unbind();
            foreach (var spirit in players.Values)
                if (spirit != null)
                {
                    if (!dropped)
                        spirit.LeaveWorld();
                    spirit.Movement.enabled = spirit.GetComponent<LanternTether>().enabled = false;
                }
            players.Clear();
        }

        internal bool Leave(bool anyway)
        {
            foreach (var spirit in players.Values)
                if (spirit != null)
                    spirit.LeaveWorld();
            if (Session.Leave(anyway))
            {
                ReleasePlayers(dropped: true);
                return true;
            }
            // The Host still has the very same game, bodies, camera and controls after a failed save.
            foreach (var pair in players)
                if (pair.Value != null)
                    pair.Value.EnterWorld(Session.Me, pair.Key, players);
            return false;
        }

        internal void Lost(bool goodbye)
        {
            ReleasePlayers();
            Session?.Lost(goodbye);
        }

        public void Dispose()
        {
            if (network != null)
            {
                network.ClientManager.Objects.OnSpawnedRemove -= Removed;
                network.TimeManager.OnPostTick -= HoldWhileLoading;
            }
            ReleasePlayers();
            Session?.Leave(anyway: true);
            post.Dispose();
            folder?.Dispose();
        }
    }
}
