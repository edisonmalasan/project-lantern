using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What the player does with their hand in one step, as the game reads it from the buttons.</summary>
    public struct HandInput
    {
        /// <summary>The button that uses what is in the hand is down: left mouse, or RT.</summary>
        public bool Use;

        /// <summary>Where the mouse points, in Blocks. Null on a controller.</summary>
        public (float X, float Y)? Pointer;

        /// <summary>Where the right stick points, or (0, 0) at rest. While it points somewhere the mouse does not count.</summary>
        public (float X, float Y) Stick;

        /// <summary>A place of the quick bar chosen by its number, 0 to 7, or null.</summary>
        public int? Choose;

        /// <summary>Steps along the quick bar by the wheel or the D-pad: to the right, or below 0 to the left.</summary>
        public int Turn;

        /// <summary>The button that swaps between the weapon and the rest is down: Q, or a tap of LB.</summary>
        public bool Swap;
    }

    /// <summary>
    /// The hand on Blocks, on the player's own PC: where it aims and what the button does with what is in it
    /// (screens-and-controls.md, Aiming a single Block). Holding lays Blocks and back walls. Objects go down once
    /// per press. A weapon hits elsewhere. With the tools, holding digs a column 2 high or cuts a tree, and a press
    /// picks what grows or takes back what a player put down. It asks WorldGuest; it changes nothing itself.
    /// </summary>
    public sealed class WorldHand
    {
        private readonly WorldGuest guest;
        private readonly SavedCharacter character;
        private bool wasDown, wasSwapDown;
        // What a swap goes back to: the weapon that was in the hand last, and the last place that held none.
        private int lastWeapon, lastOther;
        // The tool that comes out for what is aimed at. The first place of the bar shows it.
        private Tool tool = Tool.Pick;
        // The length of one push of the hand (dig-and-place.md).
        private const double PushSeconds = 0.16;
        private double sincePlacement;
        private bool placing;
        // For how long the button has been held on this Spot, and its expected duration.
        private Spot? working;
        private double worked, workingTakes;
        private int lastMove;

        public WorldHand(WorldGuest guest, SavedCharacter character)
        {
            this.guest = guest ?? throw new ArgumentNullException(nameof(guest));
            this.character = character ?? throw new ArgumentNullException(nameof(character));
        }

        /// <summary>The place of the quick bar that is in the hand, 0 to 7. Place 0 is the tools.</summary>
        public int Held { get; private set; }

        /// <summary>The eight places of the quick bar, for the screen. A new array at every call.</summary>
        public QuickPlace[] Bar()
        {
            Bag bag = character.Bag;
            var bar = new QuickPlace[Bag.QuickPlaces];
            Thing worn = bag.Worn(tool);
            bar[Bag.ToolPlace] = new QuickPlace(worn?.Kind ?? ItemKind.None, worn == null ? 0 : 1, Held == Bag.ToolPlace, false, false);
            for (int place = Bag.ToolPlace + 1; place < bar.Length; place++)
                bar[place] = new QuickPlace(bag[place].Kind, bag[place].Count, Held == place, bag.IsFavourite(place), guest.IsMoving(place));
            return bar;
        }

        /// <summary>For the frame: what would be changed now, or null.</summary>
        public Spot? Target { get; private set; }

        /// <summary>The other Spot of the column that a swing cuts, or null.</summary>
        public Spot? Second { get; private set; }

        /// <summary>None: the frame is whole. Else why nothing comes of a press there.</summary>
        public Refusal Why { get; private set; }

        /// <summary>How far the swing or the cut under way has come, 0 to 1.</summary>
        public double Progress { get; private set; }

        /// <summary>What the hand is doing this step, including the last blow at Progress 1.</summary>
        public Deed Action { get; private set; }

        /// <summary>Seconds for the whole dig or cut, zero otherwise.</summary>
        public double Duration { get; private set; }

        /// <summary>Where to start a push, only in the step this PC accepted the request. The Host has the last word.</summary>
        public Spot? Push => Picture.Push;

        /// <summary>The same values the picture reads from a friend's hand.</summary>
        public HandPicture Picture => new HandPicture(Action, Target, Second, Duration, Progress);

        /// <summary>
        /// Call it in every step. seconds: since the step before. others: all other players and Mobs near by, never null.
        /// It gives what this PC said no to at a press or at the end of a swing, for the line on the screen.
        /// </summary>
        public Refusal Step(double seconds, HandInput input, Body player, IEnumerable<Body> others, double now)
        {
            HandPicture before = Picture;
            if (lastMove != guest.LastMove)
            {
                lastMove = guest.LastMove;
                Rest();
                before = default;
            }
            bool starting = working == null;
            Refusal answer = Act(seconds, input, player, others);
            guest.DiggingHand = Action == Deed.Dig && Progress < 1 ? this : null;
            // now is network time at the end of this step. A push travels with the actual request.
            if (Duration > 0)
            {
                if (before.Action != Action || before.Target != Target || before.Second != Second
                    || before.Duration != Duration || before.Progress == 1 || starting)
                    guest.ShowSwing(new HandMotion(Action, Target.Value, Second, now - Duration * Progress, Duration), player);
            }
            else if (before.Duration > 0)
                guest.ShowSwing(null, player);
            return answer;
        }

        private Refusal Act(double seconds, HandInput input, Body player, IEnumerable<Body> others)
        {
            bool pressed = input.Use && !wasDown;
            wasDown = input.Use;
            if (!input.Use && placing)
            {
                guest.EndPlacing();
                placing = false;
            }
            sincePlacement = pressed ? PushSeconds : sincePlacement + seconds;
            Choose(input);
            Target = Second = null;
            Why = Refusal.None;
            tool = Tool.Pick;
            Action = Deed.None;
            Progress = Duration = 0;
            if (!guest.IsIn || guest.Lives.TryGetValue(guest.Player, out LifeNow life) && life.State != LifeState.Stands)
            {
                Rest();
                return Refusal.None;
            }

            Thing thing = Held == Bag.ToolPlace ? null : character.Bag[Held].Thing;
            guest.ReadyDrops(thing?.Kind == ItemKind.TenDrops, player);
            if (thing != null)
            {
                Item item = Item.Of(thing.Kind);
                // A weapon hits, and that is not the hand on Blocks: nothing is aimed here.
                if (item.Group == ItemGroup.Weapon)
                {
                    Rest();
                    return Refusal.None;
                }
                if (item.Block != BlockKind.None)
                    return Build(pressed, input, player, repeat: true,
                        spot => MayPlace(spot, item, player, others),
                        spot => guest.Place(Held, spot, item.Shape, player, others));
                if (item.Wall != WallKind.None)
                    return Build(pressed, input, player, repeat: true,
                        spot => IsUnknown(spot) ? Refusal.Protected
                            : WallPlacing.MayPlace(guest.World, spot, item.Wall, player, guest.Objects.IsWallProtected),
                        spot => guest.PlaceWall(spot, item.Wall, player));
                if (ObjectType.Of(thing.Kind) is ObjectType type)
                    return Build(pressed, input, player, repeat: false,
                        spot => IsUnknown(spot) ? Refusal.Protected : guest.Objects.MayPlace(type.Kind, spot, player, others),
                        spot => guest.PutObject(Held, spot, player, others));
            }
            // Do not take the pick to the last Block as soon as it leaves the bag.
            if (placing && thing == null && Held != Bag.ToolPlace)
                return Refusal.None;
            return Work(seconds, pressed, input, player);
        }

        private void Choose(HandInput input)
        {
            int before = Held;
            if (input.Choose is int chosen && chosen >= 0 && chosen < Bag.QuickPlaces)
                Held = chosen;
            else
                Held = ((Held + input.Turn) % Bag.QuickPlaces + Bag.QuickPlaces) % Bag.QuickPlaces;
            if (input.Swap && !wasSwapDown)
                Held = SwapsTo();
            wasSwapDown = input.Swap;
            // An empty place is not remembered: it is no tool and no Block.
            if (IsWeapon(Held))
                lastWeapon = Held;
            else if (Held == Bag.ToolPlace || !character.Bag[Held].IsNothing)
                lastOther = Held;
            if (Held != before)
                Rest();
        }

        private bool IsWeapon(int place) =>
            character.Bag[place].Thing is Thing thing && Item.Of(thing.Kind).Group == ItemGroup.Weapon;

        // From a weapon to the last tool or Block, and from anything else to the last weapon.
        private int SwapsTo()
        {
            if (IsWeapon(Held))
                return character.Bag[lastOther].IsNothing || IsWeapon(lastOther) ? Bag.ToolPlace : lastOther;
            if (IsWeapon(lastWeapon))
                return lastWeapon;
            for (int place = Bag.ToolPlace + 1; place < Bag.QuickPlaces; place++)
                if (IsWeapon(place))
                    return place;
            return Held;
        }

        private void Rest()
        {
            working = null;
            worked = 0;
        }

        // ---- Putting down

        private Refusal Build(bool pressed, HandInput input, Body player, bool repeat, Func<Spot, Refusal> may, Func<Spot, Refusal> put)
        {
            Rest();
            if (input.Use && !placing)
            {
                placing = true;
                guest.BeginPlacing();
            }
            if (!(FreeSpot(input, player, may) is Spot spot))
                return Refusal.None;
            Target = spot;
            Why = may(spot);
            if (placing && Why == Refusal.None)
                Why = guest.RefusedAt(spot);
            if (!input.Use || (!pressed && !repeat) || sincePlacement < PushSeconds)
                return Refusal.None;
            if (Why == Refusal.None)
                Why = put(spot);
            if (Why == Refusal.None)
            {
                Action = Deed.Place;
                sincePlacement = 0;
            }
            return pressed ? Why : Refusal.None;
        }

        private Refusal MayPlace(Spot spot, Item item, Body player, IEnumerable<Body> others) =>
            IsUnknown(spot) ? Refusal.Protected
            : Placing.MayPlace(guest.World, spot, item.Block, item.Shape, player, others, guest.Objects.IsProtected);

        // With the stick the first free place that way. With the mouse the Spot under it, or else the free place on the
        // way back from there that is nearest to it.
        private Spot? FreeSpot(HandInput input, Body player, Func<Spot, Refusal> may)
        {
            if (IsPushed(input.Stick))
            {
                foreach (Spot spot in Way(player, input.Stick.X, input.Stick.Y, Body.Reach + 1))
                    if (may(spot) == Refusal.None)
                        return spot;
                return null;
            }
            if (!(input.Pointer is (float x, float y)))
                return null;
            Spot at = SpotAt(x, y);
            if (may(at) == Refusal.None)
                return at;
            float far = (float)Math.Sqrt((x - player.X) * (x - player.X) + (y - player.Y) * (y - player.Y));
            var way = new List<Spot>(Way(player, x - player.X, y - player.Y, Math.Min(far, Body.Reach)));
            for (int i = way.Count - 1; i >= 0; i--)
                if (may(way[i]) == Refusal.None)
                    return way[i];
            return at;
        }

        // ---- The tools

        /// <summary>The numbers travel with the picture. Never change one.</summary>
        public enum Deed
        {
            None = 0,
            Place = 1,
            Dig = 2,
            Cut = 3,
            Pick = 4,
            TakeBack = 5
        }

        private Refusal Work(double seconds, bool pressed, HandInput input, Body player)
        {
            if (!(Aimed(input, player) is Spot spot))
            {
                Rest();
                return Refusal.None;
            }
            Target = spot;
            Deed deed = DeedAt(spot, player, out Refusal why);
            if (deed == Deed.Cut)
                tool = Tool.Axe;
            Why = why;
            if (deed == Deed.Dig && Why == Refusal.None)
                Second = Beside(spot, player);

            if (Why != Refusal.None || deed == Deed.Pick || deed == Deed.TakeBack)
            {
                Rest();
                if (!pressed)
                    return Refusal.None;
                if (Why != Refusal.None)
                    return Why;
                Why = deed == Deed.Pick ? guest.Gather(spot, player) : guest.TakeObject(spot, player);
                if (Why == Refusal.None)
                    Action = deed;
                return Why;
            }
            if (!input.Use)
            {
                Rest();
                return Refusal.None;
            }

            double takes = SwingTime(deed, spot);
            if (working != spot || takes != workingTakes)
            {
                working = spot;
                worked = 0;
                workingTakes = takes;
            }
            worked += seconds;
            Action = deed;
            Duration = takes;
            Progress = Math.Min(1, worked / takes);
            if (worked < takes)
                return Refusal.None;

            worked = 0;
            if (deed == Deed.Cut)
                return guest.Gather(spot, player);
            Refusal refusal = guest.Dig(spot, player);
            if (Second is Spot second)
                guest.Dig(second, player);
            return refusal;
        }

        // Check each confirmed exchange. By the next Step the original gear may be back.
        internal void CheckDiggingRate()
        {
            if (working is Spot spot && SwingTime(Deed.Dig, spot) != workingTakes)
            {
                Rest();
                Progress = 0;
            }
        }

        private double SwingTime(Deed deed, Spot spot) =>
            deed == Deed.Cut ? Gather.SecondsToCut(character.Bag.PowerOf(Tool.Axe)).Value
                : Math.Max(SwingAt(spot), Second is Spot other && guest.World[other].Kind != BlockKind.None ? SwingAt(other) : 0);

        // A Spot may no longer be diggable when the gear arrives.
        private double SwingAt(Spot spot) =>
            Digging.SecondsFor(guest.World[spot], character.Bag.PowerOf(Tool.Pick),
                Digging.Faster(character.Bag, guest.World[spot].Kind)) ?? double.PositiveInfinity;

        // The other of the two rows that somebody passes through; above or below them, the next further from them.
        private Spot? Beside(Spot spot, Body player)
        {
            int feet = FeetRow(player);
            var other = new Spot(spot.X, spot.Y == feet ? feet + 1 : spot.Y == feet + 1 ? feet
                : spot.Y > feet ? spot.Y + 1 : spot.Y - 1);
            return DeedAt(other, player, out Refusal why) == Deed.Dig && why == Refusal.None ? other : (Spot?)null;
        }

        // What the tools would do there, and why they may not.
        private Deed DeedAt(Spot spot, Body player, out Refusal why)
        {
            why = Refusal.None;
            if (IsUnknown(spot))
                return Deed.None;
            if (guest.World[spot].Kind != BlockKind.None)
            {
                why = Digging.MayDig(guest.World, spot, character.Bag.PowerOf(Tool.Pick), player, guest.Objects.IsProtected);
                return Deed.Dig;
            }
            WorldObject it = guest.Objects[spot];
            if (it == null)
                return Deed.None;
            if (Gather.Of(it.Kind) is Gather line)
            {
                if (it.Type.IsForEach && guest.HasTaken(spot))
                    return Deed.None;
                why = Gather.May(guest.World, guest.Objects, spot, it.Kind, player, character.Bag.PowerOf(Tool.Axe));
                return line.By == GatherBy.Axe ? Deed.Cut : Deed.Pick;
            }
            if (it.IsOfTheWorld)
                return Deed.None;
            why = guest.Objects.Reaches(player, it, Body.Reach) ? Refusal.None : Refusal.TooFar;
            return Deed.TakeBack;
        }

        // The Spot under the mouse if the tools have something to do there, also if they may not. Else, and with the
        // stick, the first thing that way. Out of reach and with nothing on the way, the Spot under the mouse after all.
        private Spot? Aimed(HandInput input, Body player)
        {
            if (IsPushed(input.Stick))
                return First(player, input.Stick.X, input.Stick.Y);
            if (!(input.Pointer is (float x, float y)))
                return null;
            Spot at = SpotAt(x, y);
            bool isSomething = DeedAt(at, player, out Refusal why) != Deed.None;
            if (isSomething && why != Refusal.TooFar)
                return at;
            return First(player, x - player.X, y - player.Y) ?? (isSomething ? at : (Spot?)null);
        }

        // The first thing within reach that way. What bars only the other row of the two that somebody passes through
        // counts as that way too, so that the way it opens is 2 high.
        private Spot? First(Body player, float x, float y)
        {
            int feet = FeetRow(player);
            foreach (Spot spot in Way(player, x, y, Body.Reach + 1))
            {
                if (IsThing(spot, player))
                    return spot;
                if (spot.Y != feet && spot.Y != feet + 1)
                    continue;
                var other = new Spot(spot.X, spot.Y == feet ? feet + 1 : feet);
                if (IsThing(other, player))
                    return other;
            }
            return null;
        }

        private bool IsThing(Spot spot, Body player) =>
            player.Reaches(spot) && !player.IsIn(spot, BlockShape.Full) && DeedAt(spot, player, out _) != Deed.None;

        // ---- The cells

        private static bool IsPushed((float X, float Y) stick) => stick.X != 0 || stick.Y != 0;

        private static int FeetRow(Body player) => (int)Math.Floor(player.Y - player.Height / 2 + Body.Touch);

        private static Spot SpotAt(float x, float y) => new Spot((int)Math.Floor(x), (int)Math.Floor(y));

        private bool IsUnknown(Spot spot) => guest.Ground != null && guest.Ground.IsUnknown(spot);

        // The Spots that a straight way from the player's middle goes through, in their order, without the one it
        // starts in.
        private static IEnumerable<Spot> Way(Body player, float x, float y, float length)
        {
            double size = Math.Sqrt((double)x * x + (double)y * y);
            if (!(size > 0) || double.IsInfinity(size))
                yield break;
            double dx = x / size, dy = y / size;
            int cx = (int)Math.Floor(player.X), cy = (int)Math.Floor(player.Y);
            int stepX = Math.Sign(dx), stepY = Math.Sign(dy);
            double perX = stepX == 0 ? double.PositiveInfinity : Math.Abs(1 / dx);
            double perY = stepY == 0 ? double.PositiveInfinity : Math.Abs(1 / dy);
            double nextX = stepX == 0 ? double.PositiveInfinity : (stepX > 0 ? cx + 1 - player.X : player.X - cx) * perX;
            double nextY = stepY == 0 ? double.PositiveInfinity : (stepY > 0 ? cy + 1 - player.Y : player.Y - cy) * perY;
            while (true)
            {
                if (nextX <= nextY)
                {
                    if (nextX > length)
                        yield break;
                    cx += stepX;
                    nextX += perX;
                }
                else
                {
                    if (nextY > length)
                        yield break;
                    cy += stepY;
                    nextY += perY;
                }
                yield return new Spot(cx, cy);
            }
        }
    }
}
