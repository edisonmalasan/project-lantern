using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Lantern.Rules;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    // Real FishNet, separate save folders and networks, without loading a scene in the other PC's game.
    public sealed class WorldSessionViewTests
    {
        private readonly List<GameSession> copies = new();
        private string root;
        private ushort port;

        [SetUp]
        public void SetUp()
        {
            root = Path.Combine(Application.temporaryCachePath, "LanternTests", Guid.NewGuid().ToString("N"));
            using var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            port = (ushort)((IPEndPoint)socket.Client.LocalEndPoint).Port;
        }

        private GameSession Copy()
        {
            GameSession copy = GameSession.Create(false, port);
            copy.WorldRoot = root;
            copies.Add(copy);
            return copy;
        }

        [UnityTearDown]
        public IEnumerator Close()
        {
            for (int i = copies.Count - 1; i >= 0; i--)
            {
                GameSession copy = copies[i];
                copy.Leave();
                yield return HostGuestRig.WaitUntil(() => copy.State == SessionState.Idle, "World to close");
                UnityEngine.Object.Destroy(copy.gameObject);
            }
            copies.Clear();
            yield return null;
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }

        [UnityTest]
        public IEnumerator AGuestLoadsTheHostsWorldAndBothSeeTheSameTwoPlayers()
        {
            GameSession host = Copy(), guest = Copy();
            host.PlayWorld();
            yield return HostGuestRig.WaitUntil(() => host.State == SessionState.Playing, "Host to enter");
            Guid id = host.World.Session.Saved.Id;
            guest.Join(GameSession.DefaultAddress);
            yield return HostGuestRig.WaitUntil(() => guest.State == SessionState.Playing &&
                guest.World.Players.Count == 2 && host.World.Players.Count == 2, "both copies to see both players");
            WorldGuest me = guest.World.Session.Me;
            Guid visitor = guest.World.Session.Character.Id;
            Assert.AreNotEqual(host.World.Session.Character.Id, visitor);
            Assert.AreEqual(Path.Combine(root, "FirstEvening"), host.WorldFolder);
            Assert.AreEqual(Path.Combine(root, "FirstEvening-second"), guest.WorldFolder);
            Assert.IsTrue(me.Ground.Has(guest.World.Session.StartsAt.Value));
            foreach (GameSession copy in copies)
                foreach (var pair in copy.World.Players)
                {
                    LanternSpirit spirit = pair.Value;
                    Assert.AreSame(copy.Network, spirit.NetworkManager);
                    Assert.AreEqual(pair.Key == copy.World.Session.Me.Player, spirit.Movement.enabled);
                    Assert.IsTrue(spirit.GetComponent<LanternTether>().enabled);
                    int expected = spirit.IsOwner ? 1 : 0;
                    Assert.AreEqual(expected, spirit.GetComponents<WorldView>().Length);
                    Assert.AreEqual(expected, spirit.GetComponents<WorldControls>().Length);
                    Assert.AreEqual(expected, spirit.GetComponents<WorldSound>().Length);
                    if (spirit.IsOwner)
                    {
                        Assert.NotNull(spirit.GetComponent<WorldControls>().Hand);
                        Assert.IsFalse(spirit.GetComponent<CombatControls>().enabled);
                    }
                }
            guest.Leave();
            yield return HostGuestRig.WaitUntil(() => guest.State == SessionState.Idle && host.World.Players.Count == 1, "Guest to leave");
            guest.Join(GameSession.DefaultAddress);
            yield return HostGuestRig.WaitUntil(() => guest.State == SessionState.Playing, "Guest to return");
            Assert.AreEqual(visitor, guest.World.Session.Character.Id);
            host.Leave();
            yield return HostGuestRig.WaitUntil(() => host.State == SessionState.Idle && guest.State == SessionState.Idle, "both to leave");
            Assert.AreEqual(SessionEnd.HostLeft, guest.LastEnd);
            guest.PlayWorld();
            yield return HostGuestRig.WaitUntil(() => guest.State == SessionState.Playing, "former Guest to host");
            Assert.AreEqual(id, guest.World.Session.Saved.Id);
            Assert.AreNotEqual(visitor, guest.World.Session.Character.Id);
            guest.Leave();
            yield return HostGuestRig.WaitUntil(() => guest.State == SessionState.Idle, "former Guest to close");
            host.PlayWorld();
            yield return HostGuestRig.WaitUntil(() => host.State == SessionState.Playing, "Host to reopen");
            Assert.AreEqual(id, host.World.Session.Saved.Id);
        }

        [UnityTest]
        public IEnumerator AnOpenCharacterInAnotherCopyDoesNotGetOverwritten()
        {
            GameSession host = Copy(), guest = Copy();
            host.PlayWorld();
            yield return HostGuestRig.WaitUntil(() => host.State == SessionState.Playing, "Host to enter");
            guest.WorldFolder = host.WorldFolder;
            guest.Join(GameSession.DefaultAddress);
            yield return HostGuestRig.WaitUntil(() => guest.State == SessionState.Idle, "Guest to learn why it cannot enter");
            Assert.AreEqual(SessionEnd.SaveInUse, guest.LastEnd);
            Assert.AreEqual("This character is already open in another game.\nClose it there, then try again.",
                guest.EndMessage);
            Assert.AreEqual(SessionState.Playing, host.State);
        }

        [UnityTest]
        public IEnumerator AFailedLastSaveKeepsTheHostInPlaceUntilTheyRetry()
        {
            GameSession host = Copy();
            host.PlayWorld();
            yield return HostGuestRig.WaitUntil(() => host.State == SessionState.Playing &&
                !host.World.Session.IsSaving, "the first save");
            WorldSession session = host.World.Session;
            LanternSpirit owner = host.World.Players[session.Me.Player];
            Vector3 position = owner.transform.position;
            // A directory where the next temporary file belongs makes the write fail on either OS.
            string obstacle = Path.Combine(host.WorldFolder, session.Saved.Id.ToString("N") + ".world.new");
            Directory.CreateDirectory(obstacle);
            try
            {
                host.Leave();
                Assert.AreEqual(SessionState.Playing, host.State);
                Assert.IsTrue(host.RetrySave);
                Assert.AreEqual(UiText.RetrySave, host.Notice);
                Assert.AreSame(session, host.World.Session);
                Assert.AreSame(owner, host.World.Players[session.Me.Player]);
                Assert.AreEqual(position, owner.transform.position);
            }
            finally
            {
                Directory.Delete(obstacle);
            }
            host.Leave();
            yield return HostGuestRig.WaitUntil(() => host.State == SessionState.Idle, "retry to save and close");
            Assert.AreEqual(SessionEnd.Left, host.LastEnd);
        }

        [UnityTest]
        public IEnumerator AFailedCharacterSaveIsReportedEvenWhenTheHostSaysGoodbye([Values] bool closeWindow)
        {
            GameSession host = Copy(), guest = Copy();
            host.PlayWorld();
            yield return HostGuestRig.WaitUntil(() => host.State == SessionState.Playing, "Host to enter");
            guest.Join(GameSession.DefaultAddress);
            yield return HostGuestRig.WaitUntil(() => guest.State == SessionState.Playing &&
                guest.World.Session.Character.Visit != Guid.Empty && !guest.World.Session.IsSaving,
                "Guest's first visit to reach disk");
            string obstacle = Path.Combine(guest.WorldFolder, guest.World.Session.Character.Id.ToString("N") + ".character.new");
            Directory.CreateDirectory(obstacle);
            try
            {
                if (closeWindow)
                    Assert.IsFalse(guest.OnWantsToQuit());
                else
                    host.Leave();
                yield return HostGuestRig.WaitUntil(() => guest.State == SessionState.Idle, "Guest to finish saving");
                Assert.AreEqual(SessionEnd.SaveFailed, guest.LastEnd);
                Assert.IsNotEmpty(UiText.Message(guest.LastEnd));
            }
            finally
            {
                Directory.Delete(obstacle);
            }
        }

        [TestCase(SessionEnd.OtherVersion)]
        [TestCase(SessionEnd.CharacterUnreadable)]
        [TestCase(SessionEnd.AlreadyHere)]
        [TestCase(SessionEnd.SaveFailed)]
        [TestCase(SessionEnd.GameFull)]
        [TestCase(SessionEnd.CannotOpenWorld)]
        public void TheStartScreenCanSayWhyItEnded(SessionEnd why) =>
            StringAssert.Contains("\n", UiText.Message(why));

        [Test]
        public void DepartureOnlyPromisesTheBagIfTheSaveWasConfirmed()
        {
            StringAssert.DoesNotContain("safe", UiText.Message(SessionEnd.HostLeft, world: true));
            StringAssert.Contains("safe", UiText.Message(SessionEnd.HostLeft, world: true, saved: true));
            StringAssert.Contains("safe", UiText.Message(SessionEnd.ConnectionLost, world: true, saved: true));
            StringAssert.DoesNotContain("again", UiText.Message(SessionEnd.SaveFailed));
        }
    }
}
