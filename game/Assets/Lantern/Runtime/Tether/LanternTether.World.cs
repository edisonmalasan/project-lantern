using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    // A World has one source of thread messages, WorldGuest. Never send the room's RPCs for these holds.
    public sealed partial class LanternTether
    {
        private Rules.WorldGuest world;
        private int worldPlayer;
        private IReadOnlyDictionary<int, LanternSpirit> spirits;
        private readonly List<Rules.ThreadFriend> friends = new();
        private Rules.ThreadHand worldHand;
        private int? pulledBy;
        private SpriteRenderer worldAim;

        /// <summary>On the owner only. The point to light up, what refused and what was taken.</summary>
        public Rules.ThreadHand WorldThread => worldHand;

        internal event System.Action<Rules.ThreadStep, Rules.ThreadRefusal> WorldThreadStepped;

        internal void EnterWorld(Rules.WorldGuest me, int player, IReadOnlyDictionary<int, LanternSpirit> playersHere)
        {
            LeaveWorld();
            ShowAim(null);
            world = me;
            worldPlayer = player;
            spirits = playersHere;
            if (player == me.Player)
                worldHand = new Rules.ThreadHand(me, new Rules.ThreadTuning());
            me.Pulled += WorldPull;
            me.PullOver += WorldPullOver;
        }

        internal void LeaveWorld(bool disconnected = false)
        {
            if (world == null)
                return;
            world.Pulled -= WorldPull;
            world.PullOver -= WorldPullOver;
            if (!disconnected && worldHand != null)
            {
                worldHand.Drop(movement.WorldBody);
                world.ShakeOff(movement.WorldBody);
            }
            if (pull != null)
                movement.ReleaseControl(pull);
            Release(keepSpeed: false, share: false);
            ShowAim(null);
            ForgetThreads();
            if (worldAim != null)
                worldAim.enabled = false;
            pulledBy = null;
            worldHand = null;
            world = null;
            spirits = null;
            friends.Clear();
            movement.UseGround(null);
        }

        private LanternSpirit Spirit(int player) =>
            spirits.TryGetValue(player, out LanternSpirit spirit) && spirit != null && !Gone(spirit.transform) ? spirit : null;

        private Rules.ThreadEnd WorldEnd => worldHand != null ? world.Held :
            world.Threads.TryGetValue(worldPlayer, out Rules.ThreadEnd end) ? end : default;

        internal bool ShowsThread => world == null ? Shown != null : WorldPoint(out _);

        private bool WorldPoint(out Vector3 point)
        {
            Rules.ThreadEnd end = WorldEnd;
            point = default;
            if (end.To == Rules.ThreadTo.Player && Spirit(end.Id) is LanternSpirit friend)
            {
                point = Heart(friend.transform);
                return true;
            }
            if (end.IsNothing || world.Ground != null && world.Ground.IsUnknown(end.Spot))
                return false;
            if (end.To == Rules.ThreadTo.Block &&
                Rules.ThreadAim.Holds(world.World, end.Spot, end.Side) is Rules.ThreadHold hold)
                point = new Vector2(hold.X, hold.Y);
            else if (end.To == Rules.ThreadTo.Object && world.Objects[end.Spot] is Rules.WorldObject hook && hook.Type.HoldsThread)
                point = new Vector2(hook.ThreadX, hook.ThreadY);
            else
                return false;
            return true;
        }

        // On the Host an answer may arrive inside a request. Start the pull on the next movement step,
        // where the player's controls are known and a new request is safe.
        private void WorldPull(Rules.ThreadEnd end, int by)
        {
            if (!end.Equals(Rules.ThreadEnd.OnPlayer(worldPlayer)))
                return;
            if (worldHand != null)
                pulledBy = by;
            else if (Spirit(by) is LanternSpirit holder)
                StartPull(holder.transform);
        }

        private void WorldPullOver(int player)
        {
            if (player == worldPlayer)
            {
                pulledBy = null;
                pullThread = null;
            }
        }

        private void ReadWorldLight(ref MovementInput input)
        {
            if (worldHand == null)
                return;
            if (!input.HealHeld && lightPress)
            {
                world.StopPassing(movement.WorldBody);
                lightPress = false;
            }
            if (input.HealHeld && !lightPress && worldHand.Swings && worldHand.End.To == Rules.ThreadTo.Player)
            {
                lightPress = true;
                world.PassLight(movement.WorldBody);
            }
            if (lightPress)
                input.HealHeld = false;
        }

        private void StepWorldThread(ref MovementInput move)
        {
            if (worldHand == null || !IsSpawned || !IsOwner)
                return;
            TetherInput input = InputSource?.Read(movement.Position) ?? default;
            controlsOff = input.Off || (TryGetComponent(out GhostView fade) && fade.IsFadingOut);
            if (pulledBy is int by)
            {
                pulledBy = null;
                if (Spirit(by) is LanternSpirit holder)
                    StartPull(holder.transform);
                if (pull == null)
                    world.ShakeOff(movement.WorldBody);
            }
            if (pull != null && (controlsOff || Gone(pullHolder) || move.JumpPressed || move.DashPressed))
                EndPull(keepSpeed: true);

            friends.Clear();
            LanternTether holding = null;
            foreach (var pair in spirits)
            {
                int id = pair.Key;
                if (id == worldPlayer || pair.Value == null || Gone(pair.Value.transform))
                    continue;
                world.Lives.TryGetValue(id, out Rules.LifeNow life);
                if (life.State == Rules.LifeState.Waits)
                    continue;
                friends.Add(new Rules.ThreadFriend(id, pair.Value.Movement.WorldBody, life.State == Rules.LifeState.Ghost));
                if (world.Threads.TryGetValue(id, out Rules.ThreadEnd end) && end.Equals(Rules.ThreadEnd.OnPlayer(worldPlayer)))
                    holding = pair.Value.GetComponent<LanternTether>();
            }
            if (holding != null && holding != heldBy)
                Chime();
            heldBy = holding;

            world.Lives.TryGetValue(worldPlayer, out Rules.LifeNow own);
            var buttons = new Rules.ThreadInput
            {
                Pressed = input.Pressed, Held = input.Held, Pointed = input.Aim != Vector2.zero,
                AimX = input.Aim.x, AimY = input.Aim.y, MoveX = input.Steer.x, MoveY = input.Steer.y,
                Facing = (int)movement.Facing, Jump = move.JumpPressed, Dash = move.DashPressed,
                Off = controlsOff, Controlled = movement.IsControlled && !worldHand.Swings,
                Unable = IsFallen || vitals.ShouldStandStill || own.HealsAt.HasValue ||
                    own.State == Rules.LifeState.Ghost || own.State == Rules.LifeState.Waits
            };
            Rules.ThreadStep result = worldHand.Step(buttons, movement.WorldBody, friends);
            if (result.Event != Rules.ThreadEvent.None)
                WorldThreadStepped?.Invoke(result, worldHand.Refusal);
            if (result.Event == Rules.ThreadEvent.TookHold)
            {
                IsAttached = true;
                Length = worldHand.Length;
                wasTight = false;
                if (worldHand.End.To == Rules.ThreadTo.Player && Spirit(worldHand.End.Id) is LanternSpirit friend)
                {
                    heldFriend = friend.GetComponent<LanternTether>();
                    heldAsGhost = !worldHand.Swings;
                    tie = new Vector2(worldHand.X, worldHand.Y);
                    tieSpeed = Vector2.zero;
                }
                if (worldHand.Swings)
                {
                    movement.TakeControl(this);
                    movement.RefreshAirDash();
                }
            }
            else if (IsAttached && !worldHand.IsTied)
            {
                bool jump = result.Event == Rules.ThreadEvent.Jumped && result.Swung && !movement.IsGrounded;
                Release(keepSpeed: !jump && !buttons.Unable && !buttons.Controlled, share: false);
                if (jump)
                {
                    movement.KeepMomentum(settings.releaseAirDrag, settings.maxSpeed, settings.releaseJumpSpeed);
                    move.JumpPressed = false;
                }
            }
        }

        private void ShowWorldAim()
        {
            Rules.ThreadEnd next = worldHand.Aimed;
            ShowAim(next.To == Rules.ThreadTo.Player && Spirit(next.Id) is LanternSpirit friend
                ? friend.GetComponent<FriendTarget>() : null);
            bool show = next.To == Rules.ThreadTo.Block || next.To == Rules.ThreadTo.Object;
            if (show && worldAim == null)
            {
                worldAim = new GameObject("Thread aim").AddComponent<SpriteRenderer>();
                worldAim.transform.SetParent(transform, false);
                worldAim.sprite = PictureSheet.For("signs")["hook-ring"];
                worldAim.sharedMaterial = line.sharedMaterial;
                worldAim.sortingOrder = 4;
            }
            if (worldAim != null)
                worldAim.enabled = show;
            if (show)
                worldAim.transform.position = new Vector2(worldHand.AimedX, worldHand.AimedY);
        }
    }
}
