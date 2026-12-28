using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        // Keep recent turns so that a hit in a batch can still belong to the preceding turn.
        private sealed class DirectTurn
        {
            public Conker Nut;
            public double Until;
            public readonly HashSet<int> Hit = new HashSet<int>();
        }

        private sealed class Turning
        {
            public Conker Now;
            public bool Held => !Now.Flying && !Now.Anchor.HasValue;
            public bool Paid, Hidden;
            public readonly List<DirectTurn> Direct = new List<DirectTurn>();
            public ObjectKind Around;
            public double Looked;
            public int Completed;
            public readonly HashSet<int> Struck = new HashSet<int>();
        }

        private readonly Dictionary<int, Turning> conkers = new Dictionary<int, Turning>();

        private HitRefusal TryWeapon(Asked asked, Blow said, bool cast, int discount, out Blow accepted)
        {
            accepted = said;
            var history = new ThreadHistory(asked.Guest.Thread, asked.Guest.ThreadBefore, asked.Guest.ThreadEnded);
            if (said.Weapon == ItemKind.LongSting && (said.DirX, said.DirY) == (0f, 0f)
                && said.Thread.To == ThreadTo.Mob && history.IsLive(said.Thread, said.Time) && WhereIs(said.Thread) is Body aim)
                said = said.Towards(aim.X - said.X, aim.Y - said.Y);
            bool nut = said.Weapon == ItemKind.Conker;
            if (cast && !nut || nut && !(said.Time <= clock + WeaponHost.Ahead && said.Time >= clock - WeaponHost.Late))
                return HitRefusal.UnknownUse;
            if (conkers.TryGetValue(asked.Player, out Turning current))
            {
                Conker last = current.Now;
                if (last.Flying && !(Math.Min(said.Time, clock + WeaponHost.Ahead) >= last.At + Conker.Lock))
                    return HitRefusal.TooOften;
                if (nut && last.Anchor.HasValue && clock < last.Until)
                    return HitRefusal.TooOften;
                if (nut && current.Held)
                {
                    if (last.Blow.Use != said.Use || said.Time < last.At || !cast && Math.Abs(said.Time - last.Until) > 0.00001)
                        return HitRefusal.TooOften;
                    // Turning never re-aims. The throw always does.
                    if (!cast)
                        said = said.Towards(last.Blow.DirX, last.Blow.DirY);
                    return Weapons.ContinueConker(said, asked.Bag, asked.Seen, clock, history, out accepted);
                }
            }
            return Weapons.UseWithDrops(said, asked.Bag, asked.Seen, clock, out accepted, asked.Guest.Life.Light,
                history, discount, asked.Guest.LitDrops);
        }

        private void StartConker(Blow blow, bool cast)
        {
            if (!conkers.TryGetValue(blow.Player, out Turning one) || !one.Held)
                conkers[blow.Player] = one = new Turning();
            else
                one.Direct.Last().Until = Math.Min(blow.Time, one.Now.Until);
            one.Direct.RemoveAll(turn => turn.Until < clock - WeaponHost.Late);
            one.Now = cast ? Conker.Thrown(blow) : Conker.Held(blow);
            one.Direct.Add(new DirectTurn { Nut = one.Now, Until = one.Now.Until });
            if (cast)
                Fly(one, blow.Time);
            TellEverybody(AboutConker(blow.Player));
        }

        private HitAnswer ConkerHit(Asked asked, WeaponHit hit, Body room, int enemy)
        {
            if (hit.Player != asked.Player || hit.Piece != 0 || hit.Flight != 0
                || !conkers.TryGetValue(asked.Player, out Turning one) || one.Now.Blow.Use != hit.Use)
                return new HitAnswer(HitRefusal.UnknownUse);
            DirectTurn turn = one.Direct.FindLast(entry => hit.Time >= entry.Nut.At && hit.Time < entry.Until);
            if (turn == null || hit.Time > clock + WeaponHost.Ahead || hit.Time < clock - WeaponHost.Late)
                return new HitAnswer(HitRefusal.TooLate);
            if (turn.Hit.Contains(enemy))
                return new HitAnswer(HitRefusal.AlreadyHit);
            Conker nut = turn.Nut;
            if (nut.Flying && hit.Time >= nut.Flight(world, objects).Stops)
                return new HitAnswer(HitRefusal.TooLate);
            var point = nut.PlaceAt(hit.Time, asked.Seen);
            float x = nut.Flying ? nut.Blow.X : asked.Seen.X, y = nut.Flying ? nut.Blow.Y : asked.Seen.Y;
            if (WeaponHost.Gap(room, point.X, point.Y) > Conker.Radius + CellCast.Hair
                || CellCast.First(world, x, y, point.X, point.Y, nut.Flying ? Conker.Radius : 0,
                    platformsStop: false, objects: objects) != null)
                return new HitAnswer(HitRefusal.TooFar);
            turn.Hit.Add(enemy);
            int damage = ThreadMoves.Steel(Weapon.Conker.Of(1).Damage, nut.Blow);
            return new HitAnswer(HitRefusal.None, Weapons.Doors.Raised(enemy, damage, clock));
        }

        private void StepConkers()
        {
            foreach (var pair in conkers.ToArray())
            {
                int player = pair.Key;
                Turning one = pair.Value;
                if (one.Now.Flying && !one.Hidden && Fly(one, clock))
                    TellEverybody(AboutConker(player));
                Conker nut = one.Now;
                if (nut.Anchor is Spot row)
                {
                    if (objects[row]?.Kind != one.Around)
                    {
                        RemoveConker(player);
                        continue;
                    }
                    WoundHits(one);
                    if (clock >= nut.Until)
                        RemoveConker(player);
                }
                else if (clock >= (nut.Flying ? nut.At + Conker.Lock : nut.Until + WeaponHost.Late))
                    RemoveConker(player);
            }
        }

        // A collision hides the nut, but only winding releases the hand early.
        private bool Fly(Turning one, double through)
        {
            (double stop, Conker wound) = one.Now.Flight(world, objects);
            if (through < stop)
                return false;
            one.Direct.Last().Until = stop;
            if (wound == null)
                one.Hidden = true;
            else
            {
                one.Now = wound;
                one.Looked = wound.At;
                one.Around = objects[wound.Anchor.Value].Kind;
            }
            return true;
        }

        private void WoundHits(Turning one)
        {
            Conker nut = one.Now;
            var pivot = new Body(nut.Blow.X, nut.Blow.Y, 0, 0);
            double end = Math.Min(clock, nut.Until);
            // Split a long step at every turn boundary. A linked part and its boss share the enemy number.
            while (one.Looked < end)
            {
                double boundary = nut.At + (one.Completed + 1) * Conker.Turn;
                double to = Math.Min(end, boundary);
                foreach ((HitTarget target, int enemy, Body body) in WhatHelpersSee(pivot))
                {
                    if (one.Struck.Contains(enemy) || !(nut.Meets(world, objects, body, one.Looked, to) is double at)
                        || at >= boundary || Stopped(target, pivot))
                        continue;
                    one.Struck.Add(enemy);
                    Hurt(target, nut.Blow.Player, Weapons.Doors.Raised(enemy, Weapon.Conker.Of(1).Damage, clock),
                        pivot.X, fromY: pivot.Y, origin: pivot);
                }
                if (to == boundary)
                {
                    one.Completed++;
                    one.Struck.Clear();
                }
                one.Looked = to;
            }
        }

        private void RemoveConker(int player)
        {
            if (conkers.Remove(player))
                TellEverybody(AboutConker(player));
        }

        private void TellAllConkers(Guest guest)
        {
            foreach (int player in conkers.Keys)
                guest.Send(AboutConker(player));
        }

        private byte[] AboutConker(int player) => Messages.Write(MessageKind.Conker, writer =>
        {
            writer.Write(player);
            bool present = conkers.TryGetValue(player, out Turning one) && !one.Hidden;
            writer.Write(present);
            if (!present)
                return;
            Messages.Write(writer, one.Now.Blow);
            writer.Write(one.Now.Flying);
            writer.Write(one.Now.Anchor.HasValue);
            if (one.Now.Anchor is Spot row)
                Messages.Write(writer, row);
        });
    }
}
