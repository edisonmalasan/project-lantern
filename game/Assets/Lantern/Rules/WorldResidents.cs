using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Who has been found and where they stopped. The rooms alone keep the homes and dates.</summary>
    public sealed class WorldResidents
    {
        private readonly SortedDictionary<ResidentKind, ResidentState> all = new SortedDictionary<ResidentKind, ResidentState>();

        public IReadOnlyDictionary<ResidentKind, ResidentState> All => all;
        public ResidentState? Crumb => all.TryGetValue(ResidentKind.Crumb, out ResidentState it) ? it : (ResidentState?)null;

        internal void Set(ResidentState it) => all[it.Kind] = it;

        private static Spot? Pocket(WorldPlan plan, World world, FindKind kind = FindKind.Crumb)
        {
            Spot? pocket = null;
            if (plan != null)
                foreach (Find find in plan.Finds)
                    if (find.Kind == kind)
                    {
                        if (pocket != null || !world.Contains(find.Spot) || find.Spot.Y + 1 >= world.Height)
                            throw new InvalidDataException("Invalid Resident find.");
                        pocket = find.Spot;
                    }
            return pocket;
        }

        // A new World or a file without the Resident section. A home takes precedence over an old stopped figure.
        internal static WorldResidents From(WorldPlan plan, World world, WorldObjects objects, WorldRooms rooms)
        {
            var residents = new WorldResidents();
            residents.CheckPeg(plan, world, objects, false);
            WorldObject figure = Figure(objects);
            Spot? find = Pocket(plan, world);
            Spot? assigned = rooms.HomeOf(ResidentKind.Crumb);
            if (figure != null && (find == null || assigned != null))
                objects.Remove(figure);
            if (find is not Spot pocket)
                return residents;
            if (assigned is Spot home)
                residents.Set(new ResidentState(ResidentKind.Crumb, ResidentAct.ReturnPending, home));
            else if (figure != null)
                residents.Set(new ResidentState(ResidentKind.Crumb, ResidentAct.Stopped, figure.Spot));
            else
            {
                residents.Set(new ResidentState(ResidentKind.Crumb, ResidentAct.RestorePending, pocket));
                residents.Restore(world, objects);
            }
            return residents;
        }

        private void CheckPeg(WorldPlan plan, World world, WorldObjects objects, bool inFile)
        {
            Spot? cellar = Pocket(plan, world, FindKind.Peg);
            WorldObject figure = Figure(objects, ObjectKind.Peg);
            bool read = all.TryGetValue(ResidentKind.Peg, out ResidentState peg);
            if (!inFile && !read && cellar.HasValue && figure != null)
            {
                Set(new ResidentState(ResidentKind.Peg, ResidentAct.Stopped, figure.Spot));
                return;
            }
            if (read != cellar.HasValue || read && !inFile || (read && peg.Act == ResidentAct.Stopped) != (figure != null)
                || figure != null && figure.Spot != peg.Feet)
                throw new InvalidDataException("Peg does not match this World.");
        }

        private static WorldObject Figure(WorldObjects objects, ObjectKind kind = ObjectKind.Crumb)
        {
            WorldObject[] figures = objects.All.Where(it => it.Kind == kind).Take(2).ToArray();
            if (figures.Length > 1)
                throw new InvalidDataException("Two of one Resident.");
            return figures.FirstOrDefault();
        }

        // A legacy pocket may have been built over. Only on loading or when a change opens a place.
        internal bool Restore(World world, WorldObjects objects)
        {
            if (Crumb is not ResidentState it || it.Act != ResidentAct.RestorePending)
                return false;
            Spot? found = null;
            int best = int.MaxValue;
            for (int y = 1; y + 1 < world.Height; y++)
                for (int x = 0; x < world.Width; x++)
                {
                    int distance = Math.Abs(x - it.Feet.X) + Math.Abs(y - it.Feet.Y);
                    if (distance >= best || !world[new Spot(x, y - 1)].CarriesFeet)
                        continue;
                    var spot = new Spot(x, y);
                    if (!objects.HasRoomFor(ObjectType.Of(ObjectKind.Crumb), spot))
                        continue;
                    best = distance;
                    found = spot;
                }
            if (found is not Spot feet)
                return false;
            objects.Put(new WorldObject(ObjectKind.Crumb, feet));
            Set(new ResidentState(ResidentKind.Crumb, ResidentAct.Stopped, feet));
            return true;
        }

        public byte[] Pack()
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)all.Count);
            foreach (ResidentState it in all.Values)
                it.Write(writer, step: false);
            return bytes.ToArray();
        }

        internal static WorldResidents Open(SavedWorld saved, byte[] part, bool withPeg)
        {
            using var reader = new BinaryReader(new MemoryStream(part));
            var residents = Messages.ReadAll(reader, r =>
            {
                var result = new WorldResidents();
                int count = r.ReadByte();
                for (int i = 0; i < count; i++)
                {
                    ResidentState it = ResidentState.Read(r, saved.World, step: false);
                    if (result.all.ContainsKey(it.Kind) || it.FellOn > saved.Clock.Day)
                        throw new InvalidDataException("Duplicate Resident.");
                    result.Set(it);
                }
                return result;
            });
            residents.CheckPeg(saved.Plan, saved.World, saved.Objects, withPeg);
            ResidentState? read = residents.Crumb;
            Spot? pocket = Pocket(saved.Plan, saved.World);
            WorldObject figure = Figure(saved.Objects);
            if (read.HasValue != pocket.HasValue || read?.Act == ResidentAct.Stopped != (figure != null)
                || figure != null && figure.Spot != read?.Feet || read?.FellOn > saved.Clock.Day
                || read?.Act == ResidentAct.RestorePending && read?.Feet != pocket)
                throw new InvalidDataException("The Resident does not match this World.");
            residents.Restore(saved.World, saved.Objects);
            return residents;
        }
    }
}
