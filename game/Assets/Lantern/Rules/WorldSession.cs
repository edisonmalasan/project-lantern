using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum WorldSessionState
    {
        Idle, Starting, Connecting, Joining, Loading, Playing, Over
    }

    public enum WorldSessionEnd
    {
        None, Left, HostLeft, LineLost, Refused, CannotOpen
    }

    public sealed class WorldSession
    {
        public const int TheHost = 0;

        public WorldSession(Saves saves, IPost post, float width, float height)
        {
        }

        public WorldSessionState State { get; private set; }
        public WorldSessionEnd End { get; private set; }
        public bool IsHost { get; private set; }
        public WorldHost Host { get; private set; }
        public WorldGuest Me { get; private set; }
        public SavedWorld Saved { get; private set; }
        public SavedCharacter Character { get; private set; }
        public Body? StartsAt { get; private set; }
        public JoinRefusal Refused { get; private set; }
        public SaveRefusal? SaveRefused { get; private set; }
        public Exception SaveWrong { get; private set; }
        public OpenedAs WorldOpenedAs { get; private set; }
        public OpenedAs CharacterOpenedAs { get; private set; }
        public bool IsSaving { get; private set; }
        public IReadOnlyCollection<int> Here => Array.Empty<int>();

        public string NameOf(int player) => null;

        public void Open(Guid world, Guid character, int me)
        {
        }

        public void OpenNew(SavedWorld made, Guid character, int me)
        {
        }

        public void Join(Guid character)
        {
        }

        public void LineIsUp()
        {
        }

        public bool Connected(int player) => false;

        public void Heard(int from, byte[] message)
        {
        }

        public void Disconnected(int player)
        {
        }

        public void Lost(bool hostSaidGoodbye)
        {
        }

        public void Step(double now, DateTime utc)
        {
        }

        public void Save()
        {
        }

        public bool Leave(bool anyway = false) => false;
    }
}
