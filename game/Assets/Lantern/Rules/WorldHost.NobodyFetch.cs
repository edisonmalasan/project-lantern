using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private readonly List<HomePiece> fetched = new List<HomePiece>();
        private int fetchStep;

        private bool HasTurn(HomePiece piece) => furniture.Count > 0 && furniture[0] == piece;

        private float[] FetchOrder(int target, int[] inside, bool pair)
        {
            float Column(int id) => guests[id].Seen.Value.X - home.Whole.X;
            int next = inside.OrderBy(id => id <= target).ThenBy(id => id).First();
            int[] columns = NobodyFetch.Columns(Column(target), pair ? Column(next) : (float?)null, ClearForFetch);
            float[] details = new float[columns.Length * 2];
            for (int i = 0; i < columns.Length; i++)
            {
                details[2 * i] = (byte)FetchKind(i);
                details[2 * i + 1] = columns[i];
            }
            return details;
        }

        private bool ClearForFetch(int column)
        {
            int left = home.Whole.X + column;
            for (int x = left; x < left + 2; x++)
                for (int y = home.Inside.Y; y < home.Inside.Y + 2; y++)
                {
                    var at = new Spot(x, y);
                    if (objects[at] != null || world[at].IsSolid)
                        return false;
                }
            return !fetched.Any(piece => Math.Abs(piece.Prop.X - left) < 2);
        }

        // Advance only on landing. A seat or table already supplied by a player can be skipped.
        private NobodyPart FetchKind(int index)
        {
            if (fetchStep == 0 && index-- == 0)
                return NobodyPart.HenHouse;
            if (!Counted(2) && !fetched.Any(piece => piece.Slot == 2) && index-- == 0)
                return NobodyPart.Bench;
            if (!Counted(1) && !fetched.Any(piece => piece.Slot == 1) && index-- == 0)
                return NobodyPart.Barrel;
            return (Math.Max(0, fetchStep - 1) + index) % 2 == 0 ? NobodyPart.LetterBox : NobodyPart.HenHouse;
        }

        private void Land(NobodyFetch fetch)
        {
            foreach ((NobodyPart kind, int column) in fetch.Drops)
            {
                if (fetchStep == 0 || kind == NobodyPart.LetterBox || kind == NobodyPart.HenHouse)
                    fetchStep++;
                if (fetched.Count == 2)
                    RemoveFetched(fetched.First(piece => !HasTurn(piece)));
                var piece = new HomePiece
                {
                    Prop = new BossPart((byte)kind, NextPart(), 0, home.Whole.X + column, home.Inside.Y),
                    Slot = kind == NobodyPart.Bench ? 2 : kind == NobodyPart.Barrel ? 1 : -1
                };
                fetched.Add(piece);
                if (piece.Slot < 0 || Counted(piece.Slot))
                    continue;
                furniture.Add(piece);
                if (furniture.Count == 1)
                    BeginTurn(clock);
            }
        }

        private void RemoveFetched(HomePiece piece)
        {
            fetched.Remove(piece);
            furniture.Remove(piece);
            if (piece.Tipped)
                furnitureSigns[piece.Slot] = default;
        }

        private bool HitFetched(byte part, int player)
        {
            HomePiece piece = fetched.Find(one => one.Prop.Number == part);
            if (piece == null)
                return false;
            RemoveFetched(piece);
            InterruptHouse();
            BossAttacks(NobodyHome.Number, (int)NobodyMove.Tilt, player, clock, home.Stove.X);
            OpensTheStove(NobodyHome.TiltSeconds);
            return true;
        }
    }
}
