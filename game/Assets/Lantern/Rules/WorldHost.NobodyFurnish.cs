using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Nobody Home, section 5. The first piece has the turn. The others keep their order even when tipped.
    public sealed partial class WorldHost
    {
        private sealed class HomePiece
        {
            public WorldObject Thing;
            public int Slot;
            public bool Tipped;
            // A Fetch never creates a WorldObject. Its part gives the lower left corner.
            public BossPart Prop;
            public float Middle => Thing == null ? Prop.X + 1 : Thing.Spot.X + Thing.Type.Width / 2f;
            public float Floor => Thing == null ? Prop.Y : Thing.Spot.Y;
        }

        private readonly List<HomePiece> furniture = new List<HomePiece>();
        // Light, table, chair. A counted sign stays after the object goes away.
        private readonly BossPart[] furnitureSigns = new BossPart[3];
        private double turnBegan;

        private void ClearFurniture()
        {
            furniture.Clear();
            Array.Clear(furnitureSigns, 0, furnitureSigns.Length);
        }

        private HomePiece PieceOf(WorldObject it)
        {
            ObjectType type = it.Type;
            int slot = type.IsRoomLight ? 0 : type.IsRoomTable ? 1 : type.IsRoomChair ? 2 : -1;
            if (slot < 0 || !home.Inside.Contains(it.Spot)
                || !home.Inside.Contains(new Spot(it.Spot.X + type.Width - 1, it.Spot.Y + it.Height - 1)))
                return null;
            return new HomePiece { Thing = it, Slot = slot };
        }

        private void BeginFurniture()
        {
            // One look at the room when the fight begins. Later only changes matter.
            furniture.AddRange(SpotsOf(home.Inside).Select(spot => objects[spot]).Where(it => it != null)
                .Distinct().Select(PieceOf).Where(piece => piece != null)
                .OrderBy(piece => piece.Slot).ThenBy(piece => piece.Middle).ThenBy(piece => piece.Floor));
            BeginTurn(clock);
        }

        private bool Counted(int slot) => furnitureSigns[slot].Kind == (byte)NobodyPart.CountedLight + slot;

        private void FurnitureAdded(WorldObject it)
        {
            if (!IsHomeFighting || PieceOf(it) is not HomePiece piece || Counted(piece.Slot))
                return;
            furniture.Add(piece);
            if (furniture.Count == 1)
            {
                BeginTurn(clock);
                TellHomeParts();
            }
        }

        private void FurnitureRemoved(WorldObject it)
        {
            if (!IsHomeFighting)
                return;
            int index = furniture.FindIndex(piece => piece.Thing == it);
            if (index < 0)
                return;
            HomePiece gone = furniture[index];
            furniture.RemoveAt(index);
            if (index != 0 && !gone.Tipped)
                return;
            furnitureSigns[gone.Slot] = default;
            if (index == 0)
                BeginTurn(clock);
            TellHomeParts();
        }

        private void MarkPiece(HomePiece piece, NobodyPart light)
        {
            furnitureSigns[piece.Slot] = new BossPart((byte)((int)light + piece.Slot), NextPart(), 0, piece.Middle, piece.Floor);
        }

        private void BeginTurn(double when)
        {
            turnBegan = when;
            if (furniture.Count > 0)
                MarkPiece(furniture[0], furniture[0].Tipped ? NobodyPart.TippedTurnLight : NobodyPart.GlowLight);
        }

        private void CountUntil(double until)
        {
            // Carry over the remainder of a long step, never time spent waiting for a turn.
            while (furniture.Count > 0 && !furniture[0].Tipped && until >= turnBegan + NobodySigns.Seconds)
            {
                HomePiece won = furniture[0];
                MarkPiece(won, NobodyPart.CountedLight);
                furniture.RemoveAll(piece => piece.Slot == won.Slot);
                BeginTurn(turnBegan + NobodySigns.Seconds);
                TellHomeParts();
                BossState now = BossNow(NobodyHome.Number).Value;
                int share = (Boss.HealthFor(NobodyHome.Health, now.Players) + 2) / 3;
                HurtsHome(Counted(0) && Counted(1) && Counted(2) ? now.Health : share);
                if (!IsHomeFighting)
                    return;
            }
        }

        private void StepFurniture()
        {
            if (furniture.Count == 0)
                return;
            if (homeStrike is NobodyGust gust)
            {
                // Only the oldest of each unearned kind. Process contacts in time order even across a long step.
                float through = (float)(clock - homeStrikeBegan);
                List<(float Time, HomePiece Piece)> met = null;
                int watched = 0;
                foreach (HomePiece piece in furniture)
                {
                    int bit = 1 << piece.Slot;
                    if ((watched & bit) != 0)
                        continue;
                    watched |= bit;
                    if (gust.Contact(piece.Middle, homeBrokenTill, through) is float time)
                    {
                        met ??= new List<(float, HomePiece)>(3);
                        met.Add((time, piece));
                    }
                    if (watched == 7)
                        break;
                }
                if (met != null)
                    TipUnguarded(met);
                if (IsHomeFighting && through >= gust.Length)
                {
                    // A single step can span the end of the Gust and part or all of the fresh turn.
                    double end = homeStrikeBegan + gust.Length;
                    CountUntil(end);
                    if (!IsHomeFighting)
                        return;
                    StandFurnitureUp(end);
                }
            }
            if (IsHomeFighting)
                CountUntil(clock);
        }

        private void TipUnguarded(List<(float Time, HomePiece Piece)> met)
        {
            foreach (var contact in met.OrderBy(one => one.Time))
            {
                CountUntil(homeStrikeBegan + contact.Time);
                if (!IsHomeFighting)
                    return;
                HomePiece piece = contact.Piece;
                if (Counted(piece.Slot) || guests.Values.Any(guest => GuardsFurniture(guest, piece)))
                    continue;
                piece.Tipped = true;
                MarkPiece(piece, piece == furniture[0] ? NobodyPart.TippedTurnLight : NobodyPart.TippedLight);
                TellHomeParts();
            }
        }

        private static bool GuardsFurniture(Guest guest, HomePiece piece)
        {
            if (guest.Seen is not Body body || !(guest.Stands || guest.Life?.State == LifeState.Ghost))
                return false;
            float dx = body.X - piece.Middle, dy = body.Y - body.Height / 2 - piece.Floor;
            return dx * dx + dy * dy <= NobodySigns.GuardReach * NobodySigns.GuardReach;
        }

        private void StandFurnitureUp(double when)
        {
            foreach (HomePiece piece in furniture)
            {
                if (!piece.Tipped)
                    continue;
                piece.Tipped = false;
                furnitureSigns[piece.Slot] = default;
                if (piece == furniture[0])
                    BeginTurn(when);
            }
        }
    }
}
