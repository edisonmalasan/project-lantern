using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // The Host's game.
    public sealed partial class WorldSession
    {
        private readonly HashSet<int> connected = new HashSet<int>();
        private int me;
        private bool isNew;
        private bool residentSaveDue;

        /// <summary>Hosts a saved World. player: the Host's own number, of which no connection has the same.</summary>
        public void Open(Guid world, Guid character, int player)
        {
            Begin(isHost: true);
            try
            {
                OpensCharacter(character);
                Opened<SavedWorld> opened = saves.OpenWorld(world);
                Saved = opened.It;
                WorldOpenedAs = opened.As;
                WorldSavedAt = opened.SavedAt;
            }
            catch (Exception wrong) when (IsOfTheFiles(wrong))
            {
                CannotOpen(wrong);
                return;
            }
            me = player;
            State = WorldSessionState.Starting;
        }

        /// <summary>As Open, for a World that was just made and is not on the disk yet.</summary>
        public void OpenNew(SavedWorld made, Guid character, int player)
        {
            if (made == null)
                throw new ArgumentNullException(nameof(made));
            Begin(isHost: true);
            try
            {
                OpensCharacter(character);
            }
            catch (Exception wrong) when (IsOfTheFiles(wrong))
            {
                CannotOpen(wrong);
                return;
            }
            Saved = made;
            isNew = true;
            me = player;
            State = WorldSessionState.Starting;
        }

        /// <summary>A Guest's line is there. False: no World runs here to let them into, so end the line.</summary>
        public bool Connected(int player)
        {
            if (Host == null || player == me || !connected.Add(player))
                return false;
            Host.Connect(player, bytes => post.Send(player, bytes));
            return true;
        }

        /// <summary>A Guest's line has ended, however.</summary>
        public void Disconnected(int player)
        {
            if (Host == null || !connected.Remove(player))
                return;
            Host.Disconnect(player);
            Ask();
        }

        private void StartHost()
        {
            // The first save of a new World is made whole, behind the loading picture.
            if (isNew)
                try
                {
                    saves.Save(Saved, utc);
                }
                catch (Exception wrong) when (IsOfTheFiles(wrong))
                {
                    CannotOpen(wrong);
                    return;
                }
            Host = new WorldHost(Saved);
            Host.Tick(now);
            Body start = Waking.Place(Saved.World, Saved.Objects, Saved.Lamps.Of(Character.Id), width, height);
            Me = Host.JoinHere(me, Character, start);
            StartsAt = start;
            Host.CameIn += Arrived;
            saver = new Saver(saves, Character, Saved);
            Host.ResidentChanged += ResidentChanged;
            Host.HouseChanged += ResidentChanged;
            Host.BedChanged += ResidentChanged;
            State = WorldSessionState.Playing;
            Ask();
        }

        // Somebody from another PC was let in.
        private void Arrived(int player)
        {
            Host.StandsAtItsLamp(player, width, height);
            // Their PC may not save their character before this visit is on the disk.
            Ask();
        }

        // A boss can wake later in this same step. Decide after Tick, when the Saver can take the snapshot.
        private void ResidentChanged() => residentSaveDue = true;

        private void StepHost(double passed)
        {
            // Beds are not wired: nobody lies in one.
            Saved.Clock.Passes(passed);
            Host.Tick(now);
            CountPlay(passed);
            if ((now >= nextSave || residentSaveDue) && !IsSaving && !Host.IsAnyFight)
            {
                residentSaveDue = false;
                Ask();
            }
        }

        private bool LeaveAsHost(bool anyway)
        {
            // The ground of a fight that breaks off goes back, and then nothing hangs in the air.
            Host.GroundGoesBackNow();
            Host.LooseGroundLandsNow();
            // Before anybody is let go: if it fails, the game goes on.
            Ask();
            FinishSaving();
            if (SaveWrong != null && !anyway)
                return false;
            Close(WorldSessionEnd.Left);
            return true;
        }
    }
}
