using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        private readonly List<MothRush> rushes = new List<MothRush>();
        private int nextMoth = 1;

        /// <summary>The Porch Lights that hang.</summary>
        public HungLamps HungLamps { get; } = new HungLamps();

        /// <summary>The moths on their way. The Host steps each, and MothHit says what one does.</summary>
        public IReadOnlyList<MothRush> Rushes => rushes;

        /// <summary>The moths that circle friends.</summary>
        public MothSwarms Swarms { get; } = new MothSwarms();

        /// <summary>
        /// A player's PC says that attack was held after the moth of this use. No lamp hangs: it hangs here now. One does:
        /// it is clicked off, and its moths rush to what nextLight says; if that is nobody, it comes here with its moths.
        /// </summary>
        public HitRefusal HoldPorchLight(int player, int use, float x, float y, Func<HungLamp, MothTarget?> nextLight, double now)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            // Each moth's holding once, and only that of the weapon in the hand.
            if (made.Blow.Weapon != ItemKind.PorchLight || made.Blow.Held != ItemKind.PorchLight || made.Blow.IsBig || made.Planted)
                return HitRefusal.UnknownUse;
            made.Planted = true;
            if (!(HungLamps.Of(player) is HungLamp lamp))
                HungLamps.Hang(new HungLamp(player, x, y, now));
            else if (!(nextLight(lamp) is MothTarget target))
                HungLamps.Hang(new HungLamp(player, x, y, lamp.Since));
            else
            {
                HungLamps.Remove(player);
                int moths = lamp.MothsAt(now);
                if (moths > 0)
                    rushes.Add(new MothRush(lamp, moths, target, now, nextMoth));
                nextMoth += moths;
            }
            return HitRefusal.None;
        }

        /// <summary>
        /// A Big Spark that Use accepted: eight moths fly from the hand to this target, or straight on if there is none. A
        /// lamp that hangs keeps its own.
        /// </summary>
        internal void ThrowMoths(Blow blow, MothTarget? target, double now)
        {
            rushes.Add(new MothRush(blow, target, now, nextMoth));
            nextMoth += PorchLight.MostMoths;
        }

        /// <summary>
        /// What a moth of a rush does to one enemy. The first of them gives the Light of the whole rush, but not of a Big Spark.
        /// </summary>
        public HitAnswer MothHit(MothRush rush, int enemy, double now)
        {
            int light = rush.HasGivenLight || rush.IsBig ? 0 : 1;
            rush.HasGivenLight = true;
            return new HitAnswer(HitRefusal.None, Doors.Raised(enemy, rush.Damage, now), light);
        }

        /// <summary>
        /// Often: this player's lamp goes out if they do not stand, are too far from it, or no longer carry the weapon.
        /// </summary>
        public bool CheckHungLamp(int player, Bag bag, Body? seen, bool stands) => HungLamps.Of(player) is HungLamp lamp
            && !(stands && seen is Body there && there.IsWithin(PorchLight.Within, lamp.X, lamp.Y)
                && Carries(bag, ItemKind.PorchLight, ItemKind.PorchLight))
            && HungLamps.Remove(player);

        internal void ForgetRushesThatAreOver() => rushes.RemoveAll(rush => rush.IsOver);

        private void ForgetPorchLight(int player)
        {
            HungLamps.Remove(player);
            rushes.RemoveAll(rush => rush.Owner == player);
            Swarms.Remove(player);
        }
    }
}
