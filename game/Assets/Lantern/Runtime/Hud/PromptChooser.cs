using System;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Which line of help this player needs at this moment. Each is shown when it is of use, and never again in
    /// this game once the player has done it, whether or not it was showing. It reads the game and decides nothing
    /// in it.
    /// </summary>
    internal sealed class PromptChooser
    {
        private const float LingerSeconds = 1f;
        // Shorter than this on a hook or the weak point was only a try.
        private const float HeldSeconds = 0.4f;
        // The Host's answer to a heal may come this much later.
        private const float HealAnswerSeconds = 1f;
        // How near the hanging Bell the player has to be to be told how to start.
        private const float NearBell = 5f;
        // A Snare that ended with less than this left ran out: nobody was freed.
        private const float SnareRunsOutSeconds = 0.3f;

        private readonly LanternVitals own;
        private readonly LanternTether tether;
        private readonly LanternGhost ghost;
        private readonly GhostView view;
        private readonly bool[] done = new bool[Prompt.All.Length];

        private LanternVitals friend;
        private LanternTether friendTether;
        private LanternGhost friendGhost;

        private float neededAt;
        private float onHook, onWeakPoint;
        private bool friendWasCaught, friendWaited, pulledFriend, snareRanOut;
        private bool friendWasGhost;
        private float revived;
        private int healFrom;
        private float healAnswerBy = float.NegativeInfinity;
        private bool bellWasWaiting;

        public PromptChooser(LanternVitals own)
        {
            this.own = own;
            tether = own.GetComponent<LanternTether>();
            ghost = own.GetComponent<LanternGhost>();
            view = own.GetComponent<GhostView>();
        }

        /// <summary>The line to show, or none.</summary>
        public Prompt Current { get; private set; }

        public bool IsDone(Prompt prompt) => done[Array.IndexOf(Prompt.All, prompt)];

        /// <summary>One physics step's input of the own player.</summary>
        public void OnInput(ref MovementInput input)
        {
            if (own.IsFallen || view.IsFadingOut)
                return;
            if (input.JumpPressed)
                Finish(Prompt.Jump);
            if (input.DashPressed)
                Finish(Prompt.Dash);
        }

        /// <summary>Called every frame.</summary>
        public void Choose(FightFacts facts)
        {
            if (facts.Players.Count == 0)
            {
                Current = null;
                return;
            }

            Meet(facts.Friend);
            Learn(facts.Bell);

            Prompt needed = null;
            // No help while the screen is going black.
            if (!view.IsFadingOut)
                foreach (Prompt prompt in Prompt.All)
                    if (!IsDone(prompt) && IsNeeded(prompt, facts.Bell))
                    {
                        needed = prompt;
                        break;
                    }

            if (needed != null && needed == Current)
                neededAt = Time.unscaledTime;
            else if (!StaysFor(needed, facts.Bell))
            {
                Current = needed;
                neededAt = Time.unscaledTime;
            }
        }

        /// <summary>Whether the current line stays a little longer, instead of this one or none.</summary>
        private bool StaysFor(Prompt next, BellBoss bell) =>
            Current != null && Current.Lingers && !IsDone(Current) && !own.IsFallen && !IsHeld(bell) && !view.IsFadingOut
            && Time.unscaledTime < neededAt + LingerSeconds
            && (next == null || Array.IndexOf(Prompt.All, next) > Array.IndexOf(Prompt.All, Current));

        private void Finish(Prompt prompt) => done[Array.IndexOf(Prompt.All, prompt)] = true;

        private void Meet(LanternVitals other)
        {
            // Not ==: a friend who left has been removed, and that reads the same as none.
            if (ReferenceEquals(other, friend))
                return;

            friend = other;
            friendTether = other != null ? other.GetComponent<LanternTether>() : null;
            friendGhost = other != null ? other.GetComponent<LanternGhost>() : null;
            friendWasCaught = friendWaited = pulledFriend = friendWasGhost = false;
            revived = 0f;
        }

        private bool IsNeeded(Prompt prompt, BellBoss bell)
        {
            if (prompt == Prompt.Shove)
                return ghost.IsGhost;
            // Nothing a player held by the Snare does helps them.
            if (own.IsFallen || IsHeld(bell))
                return false;

            if (prompt == Prompt.FreeFriend)
                return IsCaught(bell);
            if (prompt == Prompt.Revive)
                return friend != null && friendGhost.IsGhost;
            if (prompt == Prompt.HoldOpen)
                return onWeakPoint > 0f
                    || (friend != null && !friend.IsFallen && bell != null && bell.CanPullWeakPoint);
            if (prompt == Prompt.Heal)
                return own.Health < CombatSettings.Current.maxHealth && own.Light >= CombatSettings.Current.healCost;
            if (prompt == Prompt.Swing)
                return onHook > 0f || IsHook(tether.Aimed);
            if (prompt == Prompt.Jump)
                return true;
            // One thing at a time.
            if (prompt == Prompt.Dash)
                return IsDone(Prompt.Jump);
            return bell != null && bell.IsSpawned && bell.Phase == BellPhase.Waiting
                && Mathf.Abs(bell.BellCentre.x - own.transform.position.x) < NearBell;
        }

        private bool IsCaught(BellBoss bell) =>
            friend != null && bell != null && bell.Snared != null && bell.Snared == friend.NetworkObject;

        private bool IsHeld(BellBoss bell) =>
            bell != null && bell.Snared != null && bell.Snared == own.NetworkObject;

        private static bool IsHook(TetherTarget target) =>
            target != null && target is not FriendTarget && target is not BellWeakPoint;

        /// <summary>Notices what the player has just managed to do.</summary>
        private void Learn(BellBoss bell)
        {
            LearnTether();
            LearnSnare(bell);
            LearnHeal();

            if (view.IsShowingShove)
                Finish(Prompt.Shove);

            // Up again without this player down: a restart would have needed both to fall.
            bool isGhost = friend != null && friendGhost.IsGhost;
            if (isGhost)
                revived = friendGhost.ReviveProgress;
            else if (friendWasGhost && revived > 0.5f && !own.IsFallen)
                Finish(Prompt.Revive);
            friendWasGhost = isGhost;

            bool waiting = bell != null && bell.IsSpawned && bell.Phase == BellPhase.Waiting;
            if (bellWasWaiting && bell != null && bell.IsSpawned && bell.Phase == BellPhase.Fighting)
                Finish(Prompt.StartFight);
            bellWasWaiting = waiting;
        }

        private void LearnTether()
        {
            TetherTarget held = tether.Shown;
            onHook = IsHook(held) ? onHook + Time.deltaTime : 0f;
            onWeakPoint = held is BellWeakPoint ? onWeakPoint + Time.deltaTime : 0f;
            if (onHook >= HeldSeconds)
                Finish(Prompt.Swing);
            if (onWeakPoint >= HeldSeconds)
                Finish(Prompt.HoldOpen);
        }

        /// <summary>
        /// Done once this player has pulled at the caught friend and the Snare then ended early. Freeing them with
        /// the blade is good too, but then the thread is still to be learned.
        /// </summary>
        private void LearnSnare(BellBoss bell)
        {
            bool caught = IsCaught(bell);
            // This PC starts such a wait on a friend whenever its own thread has just let go of them.
            bool waits = friend != null && friendTether.MustWaitHere;
            if (caught)
            {
                pulledFriend = friendWasCaught && (pulledFriend || (waits && !friendWaited));
                // The attack may be over on this screen a moment before the player is let go.
                if (bell.Pattern != null)
                    snareRanOut = bell.PatternTime > bell.Pattern.Length - SnareRunsOutSeconds;
            }
            else if (friendWasCaught && pulledFriend && !snareRanOut)
            {
                Finish(Prompt.FreeFriend);
            }
            friendWasCaught = caught;
            friendWaited = waits;
        }

        private void LearnHeal()
        {
            if (own.ShouldStandStill)
            {
                if (Time.time >= healAnswerBy)
                    healFrom = own.Health;
                healAnswerBy = Time.time + HealAnswerSeconds;
            }
            if (Time.time < healAnswerBy && own.Health > healFrom)
                Finish(Prompt.Heal);
        }
    }
}
