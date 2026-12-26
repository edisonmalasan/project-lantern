using System;

namespace Lantern.Rules
{
    // A Guest's game.
    public sealed partial class WorldSession
    {
        // The Host has the visit on its disk, so the character may be saved here.
        private bool maySave;

        /// <summary>Opens the character. Then connect to the Host, and call LineIsUp.</summary>
        public void Join(Guid character)
        {
            Begin(isHost: false);
            try
            {
                OpensCharacter(character);
            }
            catch (Exception wrong) when (IsOfTheFiles(wrong))
            {
                CannotOpen(wrong);
                return;
            }
            State = WorldSessionState.Connecting;
        }

        /// <summary>The line to the Host is there.</summary>
        public void LineIsUp()
        {
            if (State != WorldSessionState.Connecting)
                return;
            var guest = new WorldGuest(Character, bytes => post.Send(TheHost, bytes));
            guest.Moved += (player, place, why) =>
            {
                if (player == guest.Player && StartsAt == null)
                    StartsAt = place;
            };
            Me = guest;
            saver = new Saver(saves, Character);
            State = WorldSessionState.Joining;
            guest.Join();
        }

        /// <summary>
        /// The line to the Host has ended, or never came up. hostSaidGoodbye: the Host left, rather than the line failing.
        /// </summary>
        public void Lost(bool hostSaidGoodbye)
        {
            if (IsHost || State == WorldSessionState.Idle || State == WorldSessionState.Over)
                return;
            EndGuest(hostSaidGoodbye ? WorldSessionEnd.HostLeft : WorldSessionEnd.LineLost);
        }

        private void GuestGoesOn()
        {
            if (State == WorldSessionState.Joining && Me.Refused != JoinRefusal.None)
            {
                Refused = Me.Refused;
                EndGuest(WorldSessionEnd.Refused);
                return;
            }
            if (State == WorldSessionState.Joining && Me.IsIn)
                State = WorldSessionState.Loading;
            if (State == WorldSessionState.Loading && StartsAt is Body start && Me.Ground.Has(start))
                State = WorldSessionState.Playing;
        }

        private void StepGuest(double passed)
        {
            if (State == WorldSessionState.Playing)
                CountPlay(passed);
            if (!maySave && Me.IsIn && Character.Coming == Guid.Empty)
            {
                maySave = true;
                Ask();
            }
            else if (maySave && now >= nextSave)
                Ask();
        }

        // If the Host never saved the visit, the file stays as it was before: the World remembers both.
        private void EndGuest(WorldSessionEnd end)
        {
            if (maySave)
            {
                Ask();
                FinishSaving();
            }
            Close(end);
        }
    }
}
