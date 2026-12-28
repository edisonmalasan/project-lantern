using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Under Glass (#80): the jar over a small Mob, or on the head of whatever is larger, and its rings. The throw is an
    // ordinary shot. Whoever moves the Mobs hears of it here.
    public sealed partial class WorldHost
    {
        private readonly GlassJars jars = new GlassJars();
        private JarState[] jarsTold = Array.Empty<JarState>();

        /// <summary>The jars that sit now.</summary>
        public IReadOnlyList<JarState> Jars => jars.All.Select(jar => jar.State).ToArray();

        /// <summary>
        /// This Mob sits in a jar (MobAct.InJar). Until MobLetGo it neither walks nor flies nor attacks, and what it had begun
        /// is over: the Host keeps it as it is, whatever is said of it, and lets it sink to the ground.
        /// </summary>
        public event Action<int> MobCaught;

        /// <summary>Whether it sits in a jar. Then do not take it away for being far from everybody (MobPatience).</summary>
        public bool IsCaught(int mob) => jars.On(HitTarget.Mob(mob))?.Caught != null;

        // A glass of this player has hit it, and it is hurt already. body: what WhatBurns said before the blow.
        private void LandsJar(HitTarget body, int player)
        {
            if (!jars.MayLand(body, player, clock))
                return;
            if (body.IsBoss)
            {
                if (StillFights(body))
                    jars.Lands(body, player, null, clock);
                return;
            }
            // The glass may have beaten it.
            if (body.On != HitOn.Mob || !MobsThere.Has(body.Number))
                return;
            int mob = body.Number;
            MobState it = MobsThere[mob];
            // Neither the hook nor the open bat can be dragged. A hat leaves its shape alone.
            if (!it.Line.IsSmall || it.Line.Moves == MobMoves.Pipes || it.Line.Moves == MobMoves.Hangs)
            {
                jars.Lands(body, player, null, clock);
                return;
            }
            // These two acts run on the Host's clock. A slide, like a leap, can be interrupted.
            if (it.Act == MobAct.Spins || it.Act == MobAct.BuildsUp)
                return;
            if (!WallJelly.CanBeStopped(world, it) || !MobStops.MayStop(mob, clock))
                return;
            MobState caught = it.Doing(MobAct.InJar, clock);
            jars.Lands(body, player, caught, clock);
            MobStops.Stops(mob, clock + UnderGlass.Sits);
            MobsThere.Set(mob, caught);
            ReleaseCamel(mob);
            MobCaught?.Invoke(mob);
        }

        // Each hit on whoever has a jar, by anybody, hurts it and rings. A ring rings nothing.
        private (int Damage, bool RanApart, bool NewBody) Hurt(HitTarget target, int player, int damage, float? from, bool byHelper = false,
            float? fromY = null, int drivenIn = 0, Body? origin = null)
        {
            HitTarget body = WhatBurns(target);
            GlassJar jar = jars.Ring(body, clock);
            // Before the blow, for that may beat it.
            Body? there = jar == null ? null : BodyOf(body, player) ?? BodyOf(target, player);
            int newest = MobsThere.Newest;
            var done = HurtAlone(target, player, damage, from, byHelper, fromY, drivenIn, origin);
            if (there is Body at)
                RingOut(jar, at, player, byHelper, newest);
            if (jar?.HitsLeft == 0)
                Breaks(jar);
            return done;
        }

        private void RingOut(GlassJar jar, Body at, int player, bool byHelper, int newest)
        {
            int wearer = EnemyOf(jar.On);
            foreach ((HitTarget target, int enemy, Body body) in WhatHelpersSee(at))
            {
                // What this blow made of the wearer, such as the halves of a Camel, has had its share.
                if (target.On == HitOn.Mob && target.Number > newest)
                    continue;
                bool isWearer = enemy == wearer;
                if (isWearer ? jar.Caught != null : !UnderGlass.Reaches(world, at, body))
                    continue;
                // A blow before this one may have beaten it.
                var jarAt = new Body(at.X, at.Y, 0, 0);
                if (BodyOf(target, player) == null || !isWearer && Stopped(target, jarAt))
                    continue;
                HurtAlone(target, player, Weapons.Doors.Raised(enemy, UnderGlass.RingDamage, clock), isWearer ? (float?)null : at.X, byHelper,
                    isWearer ? (float?)null : at.Y, origin: isWearer ? (Body?)null : jarAt);
            }
        }

        private void TendJars(double passed)
        {
            foreach (GlassJar jar in jars.All.ToArray())
            {
                if (GlassJars.IsOver(jar, clock))
                    Breaks(jar);
                // Whoever heard of another may have taken it away.
                else if (jar.Caught is MobState caught && MobsThere.Has(jar.On.Number))
                {
                    caught = caught.With(MobsThere[jar.On.Number].Health);
                    caught = caught.At(caught.X, UnderGlass.SinksTo(world, caught.Room, UnderGlass.Sinks * (float)passed), caught.FacesRight);
                    float side = DraggedTo(jar, caught, passed);
                    if (side != 0)
                    {
                        (float x, float y) = UnderGlass.DragsTo(world, objects, caught.Room, side);
                        side = x - caught.X;
                        caught = caught.At(x, y, caught.FacesRight);
                    }
                    jar.Caught = caught;
                    MobsThere.Set(jar.On.Number, caught);
                    if (side != 0)
                        BumpsIntoFriends(jar, caught.Room, side > 0);
                }
            }
        }

        // How far to the right it is dragged now. A thread that is too long, or goes through a wall, lets go.
        private float DraggedTo(GlassJar jar, MobState caught, double passed)
        {
            var thread = ThreadEnd.OnMob(jar.On.Number);
            foreach (int player in HoldersOf(thread))
                if (guests.TryGetValue(player, out Guest guest) && guest.Seen is Body there
                    && !(caught.Room.IsWithin(UnderGlass.DragFar, there.X, there.Y) && MobSight.IsClear(world, there.X, there.Y, caught.X, caught.Y)))
                    EndThread(player, guest);
            IReadOnlyList<int> holders = HoldersOf(thread);
            if (!(jar.Dragger is int first && holders.Contains(first)))
                jar.Dragger = holders.Count > 0 ? holders[0] : (int?)null;
            if (!(jar.Dragger is int dragger) || !(guests[dragger].Seen is Body holder))
                return 0;
            float across = holder.X - caught.X;
            return Math.Sign(across) * Math.Min(UnderGlass.DragSpeed * (float)passed, Math.Max(0, Math.Abs(across) - UnderGlass.DragNear));
        }

        // It is no ring, whatever sits on whom it meets.
        private void BumpsIntoFriends(GlassJar jar, Body room, bool right)
        {
            int player = jar.Dragger.Value;
            foreach ((HitTarget target, int enemy, Body body) in WhatHelpersSee(room))
            {
                if (target.On != HitOn.Mob || target.Equals(jar.On) || !MobsThere.Has(target.Number)
                    || !body.Overlaps(room.X - room.Width / 2, room.Y - room.Height / 2, room.X + room.Width / 2, room.Y + room.Height / 2)
                    || jar.Bumped.TryGetValue(target.Number, out double last) && clock < last + UnderGlass.BumpEvery)
                    continue;
                // Also what a gate stops: it is not asked again while the jar runs on into it.
                jar.Bumped[target.Number] = clock;
                var runsFrom = new Body(room.X, room.Y, 0, 0);
                if (Stopped(target, runsFrom))
                    continue;
                var hit = HurtAlone(target, player, Weapons.Doors.Raised(enemy, UnderGlass.BumpDamage, clock), room.X, byHelper: false, fromY: null,
                    origin: runsFrom);
                if (!hit.NewBody && !hit.RanApart && MobsThere.Has(target.Number) && !IsCaught(target.Number) && !IsSprung(target.Number)
                    && WallJelly.OrdinaryPush(world, objects, MobsThere[target.Number], right, clock) is MobPush push)
                    MobPushed?.Invoke(target.Number, push);
            }
        }

        // Nothing if it is gone already, with its Mob.
        private void Breaks(GlassJar jar)
        {
            if (!jars.Breaks(jar, clock) || !(jar.Caught is MobState caught))
                return;
            int mob = jar.On.Number;
            MobStops.Stops(mob, clock);
            MobsThere.Set(mob, caught.With(MobsThere[mob].Health).Doing(MobAct.Rests, clock));
            MobLetGo?.Invoke(mob);
        }

        // The whole list, if anything of it changed: there is at most one for each player.
        private void TellJars()
        {
            JarState[] now = jars.All.Select(jar => jar.State).ToArray();
            if (now.SequenceEqual(jarsTold))
                return;
            jarsTold = now;
            TellEverybody(AboutJars());
        }

        private byte[] AboutJars() => Messages.Write(MessageKind.Jars, writer =>
        {
            writer.Write((byte)jars.All.Count);
            foreach (GlassJar jar in jars.All)
                Messages.Write(writer, jar.State);
        });
    }
}
