using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Felling, picking, breaking, searching, and the World maker's chests, of which everybody has their own contents (#83).
    public sealed partial class WorldHost
    {
        private readonly WorldFinds finds;
        private readonly WorldPlan plan;
        private readonly Guid id;
        private readonly Regrowth regrowth;

        /// <summary>
        /// The Host does not know how quick they truly are, for their own PC counts the time of a cut. So it lets twice as
        /// many through as an honest player makes, out of what digging has saved up too: nobody does both at once.
        /// </summary>
        private const double CutsCount = 0.5;

        private void Gather(Asked asked, Spot spot, ObjectKind saw)
        {
            int axe = asked.Bag.PowerOf(Tool.Axe);
            Refusal refusal = asked.IsFarFromThere ? Refusal.TooFar : Rules.Gather.May(world, objects, spot, saw, asked.There, axe);
            if (refusal == Refusal.None)
            {
                Gather line = Rules.Gather.Of(saw);
                double takes = line.By == GatherBy.Axe ? Rules.Gather.SecondsToCut(axe).Value * CutsCount : 0;
                if (takes > asked.Guest.Digging)
                    refusal = Refusal.TooFast;
                else if (ObjectType.Of(saw).IsForEach)
                    refusal = TakesTheirs(asked, spot, line);
                else
                {
                    asked.Guest.Digging -= takes;
                    UsesUp(asked, spot, line);
                }
            }
            if (refusal == Refusal.None && Rules.Gather.Of(saw).By != GatherBy.Axe)
                TellPush(asked, WorldHand.Deed.Pick, spot);
            Finish(asked, refusal);
        }

        private Refusal TakesTheirs(Asked asked, Spot spot, Gather line)
        {
            Guest guest = asked.Guest;
            var loot = new Loot();
            if (line.Kind == ObjectKind.SpareFlame)
            {
                CharacterFinds theirs = guest.Who.Finds;
                if (theirs.HasTaken(id, spot))
                    return Refusal.TakenAlready;
                if (!theirs.TakeFlame(id, spot))
                    return Refusal.HasEnough;
                // Give tells it. That full health is more from now on, the next Tick says.
                guest.Life.AddHealth(guest.Life.Most);
            }
            else if (finds.TakeOnce(guest.Who.Id, spot))
                loot.Things.Add(line.Gives);
            else
                return Refusal.TakenAlready;
            TellTaken(guest, new[] { spot });
            Give(asked.Player, guest, spot, loot);
            return Refusal.None;
        }

        private void UsesUp(Asked asked, Spot spot, Gather line)
        {
            Spot foot = objects[spot].Spot;
            objects.UseUp(spot, line.Kind, out int down);
            TellObjects(Chunk.Of(foot));
            if (line.Kind == ObjectKind.Pot)
                Breaks(asked, spot);
            else
                foreach (Stack stack in line.Falls(down, spot == foot, Rolls, Luck(asked.Player)))
                    loose.Add(stack, spot);
        }

        private void Breaks(Asked asked, Spot pot)
        {
            FindPlace place = Finds.PlaceAt(world, objects, pot);
            foreach (KeyValuePair<int, Guest> one in guests.Where(one => one.Value.Who != null).ToList())
            {
                Guest guest = one.Value;
                if (guest != asked.Guest && !(guest.Seen is Body there && Finds.SharesAPot(pot, there)))
                    continue;
                // No Light goes to somebody who has fallen: they get the oil.
                bool noLight = !guest.Stands || guest.Life.Light == Vitals.MostLight;
                Give(one.Key, guest, pot, Finds.Pot(place, Finds.LastStep, noLight, Rolls, Luck(one.Key)));
            }
        }

        private void Give(int player, Guest guest, Spot from, Loot loot)
        {
            Takes(guest, loot);
            GiveLight(player, loot.Light);
            guest.Send(Messages.Write(MessageKind.Found, writer =>
            {
                Messages.Write(writer, from);
                writer.Write((byte)loot.Light);
                Messages.Write(writer, loot);
            }));
        }

        // ---- The chests that the World maker set

        private void OpenChest(Asked asked, Spot spot)
        {
            Refusal refusal = MayUseChest(asked, spot);
            if (refusal == Refusal.None && !objects[spot].IsOfTheWorld)
                refusal = Refusal.NothingThere;
            if (refusal == Refusal.None)
            {
                Guest guest = asked.Guest;
                bool isNew = !finds.HasOpened(guest.Who.Id, spot);
                Chest chest = finds.Open(guest.Who.Id, spot, () => Roll(asked.Player, guest.Who, spot), out int coins);
                TellFoundChest(guest, spot, chest);
                // The things stay in the chest. Their bad luck has changed too.
                if (isNew)
                    Give(asked.Player, guest, spot, new Loot { Coins = coins });
                if (named.Opened(guest.Who.Id, spot))
                    TellNamedChest(guest);
            }
            Finish(asked, refusal);
        }

        private Loot Roll(int player, SavedCharacter who, Spot chest, bool ordinary = false)
        {
            FindPlace place = Finds.PlaceAt(world, objects, chest);
            bool isFirstWorld = world.Width == WorldRecipe.First.Width && world.Height == WorldRecipe.First.Height;
            bool Owns(ItemKind kind) => who.Has(kind) || who.Bag.Gear.Any(piece => piece.Value.Kind == kind) || finds.Holds(who.Id, kind)
                || objects.All.Any(it => it.PlacedBy == who.Id && it.Chest.CountOf(kind) > 0);
            ItemKind holds = ordinary || plan == null ? ItemKind.None
                : chest == plan.GrumpyBoxChest ? ItemKind.GrumpyBox
                : chest == plan.LowNoteChest ? ItemKind.LowNote
                : ItemKind.None;
            return holds == ItemKind.None
                ? Finds.Chest(place, Finds.LastStep, isFirstWorld, Owns, who.Finds.BadLuck, Rolls, Luck(player))
                : Finds.FixedChest(holds, place, Finds.LastStep, isFirstWorld, Owns, Rolls, Luck(player));
        }

        // What this player has open there: of a chest of the World maker's their own contents. Null if they have not opened it.
        private Chest ChestFor(Guest guest, WorldObject it) => !it.IsOfTheWorld ? it.Chest
            : finds.HasOpened(guest.Who.Id, it.Spot) ? finds.Open(guest.Who.Id, it.Spot, null, out _)
            : null;

        // ---- What they must know

        /// <summary>For whoever comes in: all that is only for the others now.</summary>
        private void TellAllTaken(Guest guest)
        {
            Spot[] taken = finds.TakenBy(guest.Who.Id).Concat(guest.Who.Finds.TakenIn(id)).ToArray();
            if (taken.Length > 0)
                TellTaken(guest, taken);
            if (named.Of(guest.Who.Id) != null)
                TellNamedChest(guest);
        }

        private static void TellTaken(Guest guest, IReadOnlyCollection<Spot> taken) => guest.Send(Messages.Write(MessageKind.Taken, writer =>
        {
            writer.Write((ushort)taken.Count);
            foreach (Spot spot in taken)
                Messages.Write(writer, spot);
        }));

        private static void TellFoundChest(Guest guest, Spot spot, Chest chest) => guest.Send(Messages.Write(MessageKind.FoundChest, writer =>
        {
            Messages.Write(writer, spot);
            writer.Write(chest.Pack());
        }));

        // A PC that slept, or that began to count late, has not been played on for so long.
        private void LetPlantsGrow(double passed)
        {
            foreach (Chunk chunk in regrowth.Continue(Math.Min(passed, 1), OthersThan(null), Rolls).Select(it => Chunk.Of(it.Spot)).Distinct())
                TellObjects(chunk);
        }
    }
}
