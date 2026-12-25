using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Who has been found and where they stopped. The rooms alone keep the homes and dates.</summary>
    public sealed class WorldResidents
    {
        public ResidentState? Crumb { get; internal set; }

        private static Spot? Pocket(WorldPlan plan, World world)
        {
            Spot? pocket = null;
            if (plan != null)
                foreach (Find find in plan.Finds)
                    if (find.Kind == FindKind.Crumb)
                    {
                        if (pocket != null || !world.Contains(find.Spot) || find.Spot.Y + 1 >= world.Height)
                            throw new InvalidDataException("Invalid Crumb pocket.");
                        pocket = find.Spot;
                    }
            return pocket;
        }

        // A new World or a file without the Resident section. A home takes precedence over an old stopped figure.
        internal static WorldResidents From(WorldPlan plan, World world, WorldObjects objects, WorldRooms rooms)
        {
            var residents = new WorldResidents();
            if (Pocket(plan, world) is not Spot pocket)
                return residents;
            WorldObject figure = Figure(objects);
            if (rooms.HomeOf(ResidentKind.Crumb) is Spot home)
            {
                if (figure != null)
                    objects.Remove(figure);
                residents.Crumb = new ResidentState(ResidentKind.Crumb, ResidentAct.ReturnPending, home);
            }
            else if (figure != null)
                residents.Crumb = new ResidentState(ResidentKind.Crumb, ResidentAct.Stopped, figure.Spot);
            else
            {
                residents.Crumb = new ResidentState(ResidentKind.Crumb, ResidentAct.RestorePending, pocket);
                residents.Restore(world, objects);
            }
            return residents;
        }

        private static WorldObject Figure(WorldObjects objects)
        {
            WorldObject[] figures = objects.All.Where(it => it.Kind == ObjectKind.Crumb).Take(2).ToArray();
            if (figures.Length > 1)
                throw new InvalidDataException("Two bakers.");
            return figures.SingleOrDefault();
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
            Crumb = new ResidentState(ResidentKind.Crumb, ResidentAct.Stopped, feet);
            return true;
        }

        public byte[] Pack()
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)(Crumb.HasValue ? 1 : 0));
            Crumb?.Write(writer, step: false);
            return bytes.ToArray();
        }

        internal static WorldResidents Open(SavedWorld saved, byte[] part)
        {
            using var reader = new BinaryReader(new MemoryStream(part));
            ResidentState? read = Messages.ReadAll<ResidentState?>(reader, r => PackedRecord.ReadYesOrNo(r)
                ? ResidentState.Read(r, saved.World, step: false) : null);
            Spot? pocket = Pocket(saved.Plan, saved.World);
            WorldObject figure = Figure(saved.Objects);
            if (read.HasValue != pocket.HasValue || read?.Act == ResidentAct.Stopped != (figure != null)
                || figure != null && figure.Spot != read?.Feet || read?.FellOn > saved.Clock.Day
                || read?.Act == ResidentAct.RestorePending && read?.Feet != pocket)
                throw new InvalidDataException("The Resident does not match this World.");
            var residents = new WorldResidents { Crumb = read };
            residents.Restore(saved.World, saved.Objects);
            return residents;
        }
    }
}
