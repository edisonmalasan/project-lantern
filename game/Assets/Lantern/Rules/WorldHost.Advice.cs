using System;
using System.Linq;

namespace Lantern.Rules
{
    // Crumb's "What now?" (#100, docs/sandbox/ticket-ask-crumb.md, section 8): the Guests do not know enough for it.
    public sealed partial class WorldHost
    {
        // The Host looks so often whether something of it has changed, in seconds.
        private const double LooksForAdvice = 1;

        private AdvicePlaces advicePlaces = new AdvicePlaces();
        private readonly WorldBeen been = new WorldBeen();
        // What everybody was told last. Null until the first look.
        private Advice advice;
        private double adviceNext;

        /// <summary>
        /// Which places Crumb may speak of. A Host that has the whole SavedWorld reads them from its Plan. Set it only for a World
        /// that was not made by the World maker, and before anybody comes in.
        /// </summary>
        public AdvicePlaces AdvicePlaces
        {
            get => advicePlaces;
            set => advicePlaces = value ?? throw new ArgumentNullException(nameof(value));
        }

        private void TendAdvice()
        {
            // At every step, for whoever is quick may be through in less than a second.
            foreach (Guest guest in Everybody())
                if (guest.Stands && guest.Seen is Body body)
                    VisitWhereTheyAre(new Spot((int)Math.Floor(body.X), (int)Math.Floor(body.Y)));
            if (clock < adviceNext)
                return;
            adviceNext = clock + LooksForAdvice;
            Advice now = AdviceNow();
            if (now.Equals(advice))
                return;
            advice = now;
            TellEverybody(AboutAdvice());
        }

        private void VisitWhereTheyAre(Spot at)
        {
            if (advicePlaces.RingingWood is Area wood && wood.Contains(at))
                been.Visit(AdviceLine.RingingWood);
            if (advicePlaces.Sandglass is Area hill && hill.Contains(at))
                been.Visit(AdviceLine.Sandglass);
            if (advicePlaces.GreatCave is Area cave && cave.Contains(at))
                been.Visit(advicePlaces.CaveLine);
        }

        private Advice AdviceNow() => Advice.Of(rooms.HomeOf(ResidentKind.Crumb) != null,
            objects.All.Any(it => it.Type.IsStation && ObjectType.DoesTheWorkOf(it.Type.Item, ItemKind.Forge2)), lasting, been, advicePlaces,
            lasting.Clock);

        // To whoever comes in: what all the others have. If it is no longer so, they all hear it together at the next look.
        private void TellAdvice(Guest guest)
        {
            advice ??= AdviceNow();
            guest.Send(AboutAdvice());
        }

        private byte[] AboutAdvice() => Messages.Write(MessageKind.Advice, writer =>
        {
            writer.Write((byte)advice.Line);
            writer.Write((byte)advice.Rumours.Count);
            foreach (Rumour rumour in advice.Rumours)
                writer.Write((byte)rumour);
        });
    }
}
