using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    public enum WorldSessionState
    {
        /// <summary>No game yet.</summary>
        Idle,
        /// <summary>The Host's files are open; the World starts with the next Step.</summary>
        Starting,
        /// <summary>A Guest waits for the line to the Host: call LineIsUp when it is there.</summary>
        Connecting,
        /// <summary>A Guest has said hello and waits to be let in.</summary>
        Joining,
        /// <summary>A Guest is in and waits for the ground where they stand. Hold them still.</summary>
        Loading,
        Playing,
        /// <summary>The game has ended: End says why. A new one may be started.</summary>
        Over
    }

    public enum WorldSessionEnd
    {
        None,
        Left,
        HostLeft,
        LineLost,
        /// <summary>The Host said no: Refused says why.</summary>
        Refused,
        /// <summary>The World or the character was not opened: SaveRefused or SaveWrong says why.</summary>
        CannotOpen
    }

    /// <summary>
    /// One game of one PC, as Host or as Guest: it opens the files, lets the players in, steps, saves and ends. A game
    /// program calls Step in every picture, carries the bytes (IPost) and says what happens to the lines. Use it from one
    /// thread.
    ///
    /// Who decides what. This class: what is opened, who is let into the World and why not, when a Guest may play, when
    /// and what is saved, and why the game ended where the World knows it. The program around it (GameSession): how the
    /// lines are made (LAN or Steam), how long to wait for one, how many may connect (its door says "full"), saying
    /// goodbye before the Host leaves, noticing a lost line, the scenes, and where the players move. Rules stay in
    /// WorldHost, WorldGuest, Saves and Visits: screens read Me for everything about the own player.
    /// </summary>
    public sealed partial class WorldSession
    {
        /// <summary>Where a Guest's messages go.</summary>
        public const int TheHost = 0;

        /// <summary>Seconds between saves; the Host's wait while a boss is fought (docs/plan-saves.md).</summary>
        public const double SavesEvery = 300;

        private readonly Saves saves;
        private readonly IPost post;
        private readonly float width, height;
        // Asked for and not over.
        private readonly List<Saving> savings = new List<Saving>();
        private Saver saver;
        private double now, nextSave, played;
        private DateTime utc;
        private bool hasStepped;

        /// <summary>width and height: a player's body.</summary>
        public WorldSession(Saves saves, IPost post, float width, float height)
        {
            this.saves = saves ?? throw new ArgumentNullException(nameof(saves));
            this.post = post ?? throw new ArgumentNullException(nameof(post));
            this.width = width;
            this.height = height;
        }

        public WorldSessionState State { get; private set; }
        public WorldSessionEnd End { get; private set; }
        public bool IsHost { get; private set; }

        /// <summary>The World as it runs, on the Host's PC only. Say there where each player is (See).</summary>
        public WorldHost Host { get; private set; }

        /// <summary>This PC's own player. Null before the line is up or the World runs, and when the game is over.</summary>
        public WorldGuest Me { get; private set; }

        /// <summary>The World that is open, on the Host's PC only.</summary>
        public SavedWorld Saved { get; private set; }

        /// <summary>This PC's own character.</summary>
        public SavedCharacter Character { get; private set; }

        /// <summary>
        /// Where to put the own player when they begin to play: by their last lamp. Me.Moved says where they go later.
        /// </summary>
        public Body? StartsAt { get; private set; }

        /// <summary>Why the Host did not let them in.</summary>
        public JoinRefusal Refused { get; private set; }

        /// <summary>Why a file was not opened, if Saves said so.</summary>
        public SaveRefusal? SaveRefused { get; private set; }

        /// <summary>What went wrong with the last save, or with opening. Null: nothing did.</summary>
        public Exception SaveWrong { get; private set; }

        /// <summary>EndGuest finishes a character save only after the Host has saved the visit.</summary>
        public bool GuestSavedOnExit => State == WorldSessionState.Over && maySave && SaveWrong == null;

        /// <summary>Tell the player if it is not Fine, and from when it is (WorldSavedAt, CharacterSavedAt).</summary>
        public OpenedAs WorldOpenedAs { get; private set; }

        public OpenedAs CharacterOpenedAs { get; private set; }
        public DateTime WorldSavedAt { get; private set; }
        public DateTime CharacterSavedAt { get; private set; }

        /// <summary>For "Saving...".</summary>
        public bool IsSaving => savings.Count > 0;

        /// <summary>The players in the World, by their numbers, the own one too.</summary>
        public IReadOnlyCollection<int> Here =>
            Host != null ? connected.Append(me).Where(Host.IsIn).ToList()
            : State == WorldSessionState.Playing ? Me.Lives.Keys.ToList()
            : (IReadOnlyCollection<int>)Array.Empty<int>();

        /// <summary>The name of that player's character. A Guest's PC does not hear names: null there but for its own.</summary>
        public string NameOf(int player) =>
            Host != null ? Host.WhoIs(player)?.Name : Me != null && Me.IsIn && player == Me.Player ? Character.Name : null;

        /// <summary>The lines' bytes come in here, at both ends.</summary>
        public void Heard(int from, byte[] message)
        {
            if (Host != null)
            {
                if (connected.Contains(from))
                    Host.Hear(from, message);
            }
            else if (Me != null)
            {
                Me.Hear(message);
                GuestGoesOn();
            }
        }

        /// <summary>
        /// In every picture, also between games. now: seconds on the clock that the Host's World and the Guests share,
        /// which began near 0 when this game's lines did. utcNow: for the files.
        /// </summary>
        public void Step(double now, DateTime utcNow)
        {
            double passed = hasStepped ? Math.Max(0, now - this.now) : 0;
            this.now = now;
            utc = utcNow;
            hasStepped = true;
            if (State == WorldSessionState.Starting)
                StartHost();
            else if (Host != null)
                StepHost(passed);
            else if (Me != null)
                StepGuest(passed);
            ContinueSaving();
        }

        /// <summary>Now is a good moment to save, as after a boss, crafting or resting. It does nothing if it cannot yet.</summary>
        public void Save()
        {
            if (State == WorldSessionState.Playing && (IsHost || maySave))
                Ask();
        }

        /// <summary>
        /// Saves and ends the game. A Host says goodbye to the Guests before. False: the Host could not save, and all is
        /// still open: tell the player (SaveWrong), and call it again, with anyway to lose what is not saved.
        /// </summary>
        public bool Leave(bool anyway = false)
        {
            if (State == WorldSessionState.Idle || State == WorldSessionState.Over)
                return true;
            if (!IsHost)
                EndGuest(WorldSessionEnd.Left);
            else if (Host == null)
                Close(WorldSessionEnd.Left);
            else
                return LeaveAsHost(anyway);
            return true;
        }

        private void Begin(bool isHost)
        {
            if (State != WorldSessionState.Idle && State != WorldSessionState.Over)
                throw new InvalidOperationException("Leave this game first.");
            IsHost = isHost;
            End = WorldSessionEnd.None;
            Refused = JoinRefusal.None;
            SaveRefused = null;
            SaveWrong = null;
            StartsAt = null;
            WorldOpenedAs = CharacterOpenedAs = OpenedAs.Fine;
            maySave = false;
            played = 0;
        }

        private bool OpensCharacter(Guid id)
        {
            Opened<SavedCharacter> opened = saves.OpenCharacter(id);
            Character = opened.It;
            CharacterOpenedAs = opened.As;
            CharacterSavedAt = opened.SavedAt;
            return true;
        }

        private static bool IsOfTheFiles(Exception wrong) =>
            wrong is SaveRefusedException || wrong is IOException || wrong is UnauthorizedAccessException;

        private void CannotOpen(Exception wrong)
        {
            SaveRefused = (wrong as SaveRefusedException)?.Why;
            SaveWrong = wrong;
            Close(WorldSessionEnd.CannotOpen);
        }

        private void Ask()
        {
            Saving asked = saver.Ask();
            if (!savings.Contains(asked))
                savings.Add(asked);
            nextSave = now + SavesEvery;
        }

        private void ContinueSaving()
        {
            if (saver == null)
                return;
            // What is in the air is in no file.
            if (Host != null && saver.WillBegin)
                Host.LooseGroundLandsNow();
            saver.Continue(utc);
            HearOfSaves();
        }

        private void HearOfSaves()
        {
            foreach (Saving over in savings.Where(one => one.IsOver).ToList())
            {
                SaveWrong = over.Wrong;
                savings.Remove(over);
            }
        }

        // Comes back when all that was asked for is over.
        private void FinishSaving()
        {
            saver.Finish(utc);
            HearOfSaves();
        }

        private void CountPlay(double passed)
        {
            played += passed;
            long whole = (long)played;
            played -= whole;
            Character.SecondsPlayed += whole;
            if (Saved != null)
                Saved.SecondsPlayed += whole;
        }

        // Lets the files go, after the last save.
        private void Close(WorldSessionEnd end)
        {
            if (Host != null)
            {
                Host.ResidentChanged -= ResidentChanged;
                Host.CameIn -= Arrived;
            }
            residentSaveDue = false;
            if (Saved != null)
                saves.Close(Saved);
            if (Character != null)
                saves.Close(Character);
            saver = null;
            savings.Clear();
            connected.Clear();
            Host = null;
            Me = null;
            Saved = null;
            Character = null;
            isNew = false;
            State = WorldSessionState.Over;
            End = end;
        }
    }
}
