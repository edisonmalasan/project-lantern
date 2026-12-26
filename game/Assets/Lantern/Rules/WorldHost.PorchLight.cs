using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The Porch Light's lamp, its moths and those round a friend (#78): the Host has them and tells everybody. The moths of
    // taps are ordinary shots.
    public sealed partial class WorldHost
    {
        private HungLamp[] hungTold = Array.Empty<HungLamp>();
        private MothSwarm[] swarmsTold = Array.Empty<MothSwarm>();

        // What moths have stopped of the attacks that can still hurt. Each thing once, whoever says so.
        private readonly HashSet<(HurtBy By, int Shot)> stoppedShots = new HashSet<(HurtBy, int)>();

        /// <summary>
        /// Moths round a player stopped this shot of this attack of a Mob: take it out of its MothFan (TakeOut). The others
        /// hear of it. A bee is over by itself.
        /// </summary>
        public event Action<HurtBy, int> ShotStopped;

        // ---- What they ask for

        private void HoldLamp(Asked asked, int use)
        {
            // In the air where their middle is on their own PC.
            Body at = asked.IsFarFromThere ? asked.Seen : asked.There;
            HitRefusal refusal = asked.IsTooFast ? HitRefusal.TooOften
                : Weapons.HoldPorchLight(asked.Player, use, at.X, at.Y, lamp => NextLight(asked, lamp), clock);
            if (!IsRefused(asked, WeaponAsk.HoldLamp, use, refusal))
                TellPorchLights();
        }

        private MothTarget? NextLight(Asked asked, HungLamp lamp)
        {
            ThreadEnd thread = asked.Guest.Thread;
            (int, Body)? friend = thread.To == ThreadTo.Player && StandsAt(thread.Id) is Body there ? (thread.Id, there) : ((int, Body)?)null;
            int? hitLast = asked.Guest.HitLast is { } last && clock - last.At <= PorchLight.HitLasts ? last.Enemy : (int?)null;
            return PorchLight.NextLight(world, lamp, friend, hitLast, EnemiesNow(WhatHelpersSee()));
        }

        private void StopShot(Asked asked, HurtBy by, byte shot)
        {
            // Whether it flew at them is not looked at: whoever lies about that only helps a friend, 3 times for each swarm.
            LetterThrow thrown = null;
            bool stops = IsSmallAndThrown(by, shot, asked.Player) &&
                (letters.TryGetValue(by, out thrown) ? thrown.Free(shot) : !stoppedShots.Contains((by, shot)))
                && Weapons.Swarms.Stop(asked.Player, clock);
            if (stops)
            {
                if (thrown != null)
                    thrown.Decide(shot, LetterEnd.Stopped, clock, asked.Player);
                else
                    stoppedShots.Add((by, shot));
                if (by.Of == HurtOf.Bee)
                    BeeStung(by.Number);
                else
                {
                    TellOthers(asked.Guest, ShotRemoved(by, shot));
                    ShotStopped?.Invoke(by, shot);
                }
                // Before the answer, so that their PC never counts one that is stopped twice or not at all.
                TellPorchLights();
            }
            Finish(asked, stops ? Refusal.None : Refusal.NothingThere);
        }

        // "A small thrown thing" (weapons-and-rarity.md): a shot of a Mob that flies by itself, and nothing of a boss.
        private bool IsSmallAndThrown(HurtBy by, byte shot, int player)
        {
            if (by.Of == HurtOf.Bee)
                return beesOut.TryGetValue(by.Number, out Bee bee) && bee.Player == player && shot == 0;
            KeepDangers();
            return by.Of == HurtOf.Mob && by.Part == 0 && dangers.TryGetValue(by, out (Mob Mob, int? Only, double Last, int Takes) danger)
                && danger.Mob.Attack is FanShape fan && fan.Across <= PorchLight.SmallAcross && shot < fan.Shots;
        }

        // ---- The moths on their way

        private Body? StandsAt(int player) => guests.TryGetValue(player, out Guest guest) && guest.Stands ? guest.Seen : null;

        private static IReadOnlyList<(int, Body)> EnemiesNow(List<(HitTarget Target, int Enemy, Body Body)> there) =>
            there.Select(one => (one.Enemy, one.Body)).ToList();

        private void StepMoths()
        {
            foreach (MothRush rush in Weapons.Rushes.ToArray())
            {
                List<(HitTarget Target, int Enemy, Body Body)> there = null;
                rush.Step(world, () => EnemiesNow(there = WhatHelpersSee()), StandsAt, (target, x, y) =>
                {
                    if (target.IsFriend)
                        Weapons.Swarms.Arrives(target.Number, rush.Number, clock);
                    else
                        Arrives(rush, there.Find(one => one.Enemy == target.Number).Target, target.Number, x, y);
                }, clock);
            }
            Weapons.ForgetRushesThatAreOver();
        }

        private void Arrives(MothRush rush, HitTarget target, int enemy, float x, float y)
        {
            // What its gate stops is lost. And what came of the moth before may have sent its player away.
            var mothAt = new Body(x, y, 0, 0);
            if (!guests.TryGetValue(rush.Owner, out Guest owner) || Stopped(target, mothAt))
                return;
            HitAnswer answer = Weapons.MothHit(rush, enemy, clock);
            owner.HitLast = (enemy, clock);
            // A weak back asks where the moth came from, not where its player is.
            Hurt(target, rush.Owner, answer.Damage, x, origin: mothAt);
            if (answer.Light == 0)
                return;
            GiveLight(rush.Owner, answer.Light);
            LightWon?.Invoke(rush.Owner, answer.Light);
        }

        // ---- What goes out, and what they must know

        private void TendPorchLights()
        {
            foreach (KeyValuePair<int, Guest> one in guests)
            {
                if (one.Value.Who == null)
                    continue;
                Weapons.CheckHungLamp(one.Key, one.Value.Who.Bag, one.Value.Seen, one.Value.Stands);
                if (!one.Value.Stands)
                    Weapons.Swarms.Remove(one.Key);
            }
            stoppedShots.RemoveWhere(one => one.By.Of == HurtOf.Mob ? !dangers.ContainsKey(one.By) : !beesOut.ContainsKey(one.By.Number));
        }

        private void TellPorchLights()
        {
            HungLamp[] lamps = Weapons.HungLamps.All.ToArray();
            MothSwarm[] swarms = Weapons.Swarms.At(clock).ToArray();
            if (lamps.SequenceEqual(hungTold) && swarms.SequenceEqual(swarmsTold))
                return;
            hungTold = lamps;
            swarmsTold = swarms;
            TellEverybody(AboutPorchLights());
        }

        private byte[] AboutPorchLights() => Messages.Write(MessageKind.PorchLights, writer =>
        {
            writer.Write((byte)Weapons.HungLamps.All.Count);
            foreach (HungLamp lamp in Weapons.HungLamps.All)
                Messages.Write(writer, lamp);
            MothSwarm[] swarms = Weapons.Swarms.At(clock).ToArray();
            writer.Write((byte)swarms.Length);
            foreach (MothSwarm swarm in swarms)
                Messages.Write(writer, swarm);
        });

        // Where all of them are, ten times a second while any flies; and at once when one has arrived or left.
        private void TellMoths(Guest guest)
        {
            FlyingMoth[] flying = Weapons.Rushes.SelectMany(rush => rush.Flying).ToArray();
            if (flying.Length == guest.MothsTold && (flying.Length == 0 || !guest.IsOfTheHost && clock < guest.MothsNext))
                return;
            guest.MothsTold = flying.Length;
            guest.MothsNext = clock + MobsEvery;
            guest.Send(Messages.Write(MessageKind.MothsFly, writer =>
            {
                writer.Write(clock);
                writer.Write((ushort)flying.Length);
                foreach (FlyingMoth moth in flying)
                {
                    writer.Write(moth.Id);
                    writer.Write(moth.X);
                    writer.Write(moth.Y);
                }
            }));
        }
    }
}
