using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        // A local dash ends this catch even before the answer. Ignore repeated starts until a newer catch.
        private readonly Dictionary<int, (int Player, double Since)> nooses = new Dictionary<int, (int, double)>();
        private readonly Dictionary<int, double> escaped = new Dictionary<int, double>();

        public int? CaughtBy(int mob) => nooses.TryGetValue(mob, out var caught) ? caught.Player : (int?)null;

        private void HearNoose(BinaryReader reader)
        {
            (int mob, int player, double since, bool start) = Messages.ReadAll(reader,
                r => (r.ReadInt32(), r.ReadInt32(), Messages.ReadTime(r), PackedRecord.ReadYesOrNo(r)));
            if (!mobs.TryGetValue(mob, out MobState it) || it.Kind != MobKind.PantomimeCamel
                || it.Act != MobAct.Tight || it.Since != since)
                return;
            if (!start)
                LetOut(mob, since);
            else if (!escaped.TryGetValue(mob, out double ended) || ended < since)
                nooses[mob] = (player, since);
        }

        private void LetOut(int mob, double since)
        {
            nooses.Remove(mob);
            escaped[mob] = since;
        }

        /// <summary>On the owner's PC each movement step, by network time. A jump alone has no effect.</summary>
        public Body StepNoose(Body player, double now, double seconds, bool dash)
        {
            foreach (var pair in nooses.ToArray())
            {
                int id = pair.Key;
                if (pair.Value.Player != Player)
                    continue;
                double since = pair.Value.Since;
                if (now >= since + Camel.TightFor)
                {
                    LetOut(id, since);
                    continue;
                }
                var mouth = Camel.Mouth(mobs[id]);
                bool blocked = !player.IsWithin(mobs[id].Line.Sight, mouth.X, mouth.Y)
                    || Camel.Blocked(World, Objects, mouth, (player.X, player.Y), 0) <= 1;
                if (!dash && !blocked)
                    player = Camel.Move(World, Objects, Ground, player, mouth, Math.Min(seconds, since + Camel.TightFor - now), out blocked);
                if (!dash && !blocked)
                    continue;
                LetOut(id, since);
                Ask(MessageKind.EscapeNoose, player, writer =>
                {
                    writer.Write(id);
                    writer.Write(since);
                });
            }
            return player;
        }
    }
}
