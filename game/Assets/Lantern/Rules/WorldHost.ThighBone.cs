using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private sealed class Throwing
        {
            public ThighBone Bone;
            public readonly HashSet<int> Struck = new HashSet<int>();
            public bool Paid, Hidden;
            public Body? Next;
            public double Moved;
        }

        private readonly Dictionary<(int Player, int Use), Throwing> bones = new Dictionary<(int, int), Throwing>();

        private void SendBone(Blow blow)
        {
            var key = (blow.Player, blow.Use);
            bones.Add(key, new Throwing { Bone = new ThighBone(blow) });
            TellEverybody(AboutBone(key));
        }

        // Preserve the places of other attacks. At the same instant the closest contact can end this throw.
        private void OrderBoneHits(Asked asked, WeaponHit[] hits)
        {
            if (asked.IsTooFast || hits.Length < 2 || bones.Count == 0)
                return;
            foreach (var group in hits.Select((hit, index) => (hit, index))
                .Where(one => one.hit.Player == asked.Player && bones.ContainsKey((asked.Player, one.hit.Use)))
                .GroupBy(one => one.hit.Use))
            {
                Blow blow = bones[(asked.Player, group.Key)].Bone.Blow;
                float DistanceSquared(WeaponHit hit)
                {
                    if (!(BodyOf(hit.Target, asked.Player) is Body body))
                        return float.PositiveInfinity;
                    float x = body.X - (hit.Time == blow.Time ? blow.X : asked.Seen.X);
                    float y = body.Y - (hit.Time == blow.Time ? blow.Y : asked.Seen.Y);
                    return x * x + y * y;
                }
                WeaponHit[] ordered = group.Select(one => one.hit).OrderBy(hit => hit.Time)
                    .ThenBy(DistanceSquared).ThenBy(hit => hit.Target.Number).ToArray();
                int next = 0;
                foreach (var one in group)
                    hits[one.index] = ordered[next++];
            }
        }

        private HitAnswer BoneHit(Asked asked, WeaponHit hit, Body room, int enemy, Trail trail)
        {
            if (hit.Player != asked.Player || hit.Flight != 0 || hit.Piece != 0
                || !bones.TryGetValue((asked.Player, hit.Use), out Throwing one) || one.Bone.Carrier.HasValue)
                return new HitAnswer(HitRefusal.UnknownUse);
            ThighBone bone = one.Bone;
            if (!(hit.Time >= bone.Blow.Time && hit.Time < bone.Until && hit.Time >= clock - WeaponHost.Late
                && hit.Time <= clock + WeaponHost.Ahead))
                return new HitAnswer(HitRefusal.TooLate);
            if (one.Struck.Contains(enemy))
                return new HitAnswer(HitRefusal.AlreadyHit);
            // Requests can reach the Host just before its step. Do not advance its real path with a claimed time.
            if (!bone.Ended && hit.Time > bone.At)
            {
                bone = new ThighBone(bone.Blow, bone.At, bone.X, bone.Y, bone.Returning, null);
                bone.Step(world, objects, asked.Seen, hit.Time);
            }
            // The release checks cover from the hand. Later contacts use the path clipped by the flight itself.
            bool Meets(Body body) => bone.Meets(world, objects, body, hit.Time, hit.Time).HasValue;
            bool touched = hit.Time == bone.Blow.Time ? WeaponHost.BodiesForCover(room, trail?.Bodies).Any(Meets) : Meets(room);
            if (!touched)
                return new HitAnswer(HitRefusal.TooFar);
            one.Struck.Add(enemy);
            int damage = ThreadMoves.Steel(Weapon.ThighBone.Of(1).Damage, bone.Blow);
            return new HitAnswer(HitRefusal.None, Weapons.Doors.Raised(enemy, damage, clock));
        }

        private HitAnswer AfterBoneHit(Asked asked, WeaponHit hit, int damage, bool small, bool lostBody)
        {
            var key = (asked.Player, hit.Use);
            if (!bones.TryGetValue(key, out Throwing one))
                return new HitAnswer(HitRefusal.None, damage);
            int light = one.Paid ? 0 : 1;
            one.Paid = true;
            if (small)
            {
                // One count per thrower, even when the third dies or cannot carry it.
                int count = (Weapons.Marks.CountOf(default, asked.Player, ItemKind.ThighBone) + 1) % ThighBone.CatchesAt;
                Weapons.Marks.Count(default, asked.Player, ItemKind.ThighBone, count);
                if (count == 0 && !lostBody && MobsThere.Has(hit.Target.Number))
                    FetchBone(one, hit.Target.Number);
            }
            return new HitAnswer(HitRefusal.None, damage, light);
        }

        private void FetchBone(Throwing one, int mob)
        {
            MobState it = MobsThere[mob];
            Blow blow = one.Bone.Blow;
            if (it.Health <= 0 || !(it.Line.Walks || it.Line.Hop != null)
                || !TakeAlong(mob, new Taker(TakerKind.Bone, blow.Player, blow.Use), clock + ThighBone.Fetch))
                return;
            one.Bone = new ThighBone(blow, clock, it.X, it.Y, false, mob);
            one.Moved = clock;
            one.Hidden = false;
            TellEverybody(AboutBone((blow.Player, blow.Use)));
        }

        private void StepBones()
        {
            foreach (var key in bones.Keys.ToArray())
            {
                if (!bones.TryGetValue(key, out Throwing one))
                    continue;
                ThighBone bone = one.Bone;
                if (!guests.TryGetValue(key.Player, out Guest guest) || !guest.Stands || !(guest.Seen is Body hand))
                {
                    RemoveBone(key);
                    continue;
                }
                if (bone.Carrier is int mob)
                {
                    var by = new Taker(TakerKind.Bone, key.Player, key.Use);
                    if (TakerOf(mob)?.Equals(by) != true || clock >= bone.Until || !RunsWithBone(one, mob, by, hand))
                        RemoveBone(key);
                    continue;
                }
                bool back = bone.Returning;
                bone.Step(world, objects, hand, clock);
                if (bone.Ended && clock >= bone.At + WeaponHost.Late)
                    bones.Remove(key);
                // An old flight may still have hits in transit. Hide it now, forget its path later.
                if (!one.Hidden && (bone.Ended || back != bone.Returning))
                {
                    one.Hidden = bone.Ended;
                    TellEverybody(AboutBone(key));
                }
            }
        }

        private bool RunsWithBone(Throwing one, int mob, Taker by, Body hand)
        {
            double left = (clock - one.Moved) * ThighBone.Run;
            one.Moved = clock;
            while (true)
            {
                MobState it = MobsThere[mob];
                if (hand.IsWithin(ThighBone.Delivery, it.X, it.Y))
                {
                    if (Weapons.Doors.TryOpen(mob, ThighBone.Opens, clock))
                        TellOpened(HitTarget.Mob(mob), ThighBone.Opens);
                    return false;
                }
                if (left <= 0)
                    return true;
                if (!one.Next.HasValue)
                {
                    Spot from = MobWalking.PlaceOf(it.Line, it.Room);
                    MobWay way = MobWalking.Way(world, it.Line, from, hand);
                    if (way.Next == from)
                    {
                        // Way stops in a neighbouring cell. Close the last fraction along the ground.
                        if (!way.Reaches || Math.Abs(hand.Y - it.Y) >= ThighBone.Delivery)
                            return false;
                        one.Next = new Body(hand.X, it.Y, it.Line.Width, it.Line.Height);
                    }
                    else
                        one.Next = it.Line.BodyAt(way.Next);
                }
                Body next = one.Next.Value;
                double dx = next.X - it.X, dy = next.Y - it.Y;
                // Rise before crossing a step. Walk off a ledge before descending.
                if (dy > Body.Touch)
                    dx = 0;
                else if (Math.Abs(dx) > Body.Touch && dy < -Body.Touch)
                    dy = 0;
                double distance = Math.Sqrt(dx * dx + dy * dy);
                if (distance == 0)
                    return false;
                double part = Math.Min(1, left / distance);
                float x = (float)(it.X + dx * part), y = (float)(it.Y + dy * part);
                if (!CarriesTo(mob, by, x, y))
                    return false;
                left -= distance;
                if (x == next.X && y == next.Y)
                    one.Next = null;
            }
        }

        private void RemoveBone((int Player, int Use) key)
        {
            if (!bones.TryGetValue(key, out Throwing one))
                return;
            bones.Remove(key);
            if (one.Bone.Carrier is int mob && TakerOf(mob)?.Equals(new Taker(TakerKind.Bone, key.Player, key.Use)) == true)
                LetGoOfTaken(mob);
            if (!one.Hidden)
                TellEverybody(AboutBone(key));
        }

        private void RemoveBonesOf(int player)
        {
            foreach (var key in bones.Keys.Where(key => key.Player == player).ToArray())
                RemoveBone(key);
        }

        private void TellAllBones(Guest guest)
        {
            foreach (var pair in bones)
                if (!pair.Value.Hidden)
                    guest.Send(AboutBone(pair.Key));
        }

        private byte[] AboutBone((int Player, int Use) key) => Messages.Write(MessageKind.ThighBone, writer =>
        {
            writer.Write(key.Player);
            bool present = bones.TryGetValue(key, out Throwing one) && !one.Hidden;
            writer.Write(present);
            if (!present)
            {
                writer.Write(key.Use);
                return;
            }
            ThighBone bone = one.Bone;
            Messages.Write(writer, bone.Blow);
            writer.Write(bone.At);
            writer.Write(bone.X);
            writer.Write(bone.Y);
            writer.Write(bone.Returning);
            writer.Write(bone.Carrier.HasValue);
            if (bone.Carrier is int mob)
                writer.Write(mob);
        });
    }
}
