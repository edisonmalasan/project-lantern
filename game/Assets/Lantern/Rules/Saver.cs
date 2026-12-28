using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lantern.Rules
{
    /// <summary>What becomes of one request to save. It changes only while the game calls Continue or Finish.</summary>
    public sealed class Saving
    {
        public bool IsOver { get; internal set; }

        /// <summary>Why it failed, or null: a SaveRefusedException, or the disk's IOException or UnauthorizedAccessException.</summary>
        public Exception Wrong { get; internal set; }

        /// <summary>
        /// The visits that are on the disk with the World now. Tell each of these Guests: their PC may save the
        /// character from now on. It can hold some even if Wrong says that something failed after the World.
        /// </summary>
        public IReadOnlyCollection<Guid> VisitsSaved { get; internal set; } = Array.Empty<Guid>();
    }

    /// <summary>
    /// Saves one evening's character and World without stopping the game. What is saved is one moment, however much
    /// changes meanwhile: the World is copied a little in each picture, and another thread packs and writes the copy.
    /// The first save of a brand new World is better made with Saves, behind the loading picture: here it would have to
    /// copy all of it, 36 MB for the largest.
    /// Call it from the game's own thread. While it works, the same Saves refuse everybody else.
    /// </summary>
    public sealed class Saver
    {
        /// <summary>
        /// How many Chunks are copied in one picture. On the development PC, without Unity, that takes 0.6 ms. To be
        /// measured again in Unity.
        /// </summary>
        public const int ChunksAtOnce = 128;

        private readonly Saves saves;
        private readonly SavedCharacter character;
        private readonly SavedWorld world;

        private Saving running, waiting;
        private DateTime moment;
        private byte[] bag, start, rest;
        private Guid[] ids, whoLeft;
        private bool worldIsSaved, tooEarly;
        private WorldMoment blocks;
        private Task<Exception> writing;

        /// <summary>
        /// The Host's character must have entered the World. A Guest's PC saves only the character: no World then.
        /// </summary>
        public Saver(Saves saves, SavedCharacter character, SavedWorld world = null)
        {
            this.saves = saves ?? throw new ArgumentNullException(nameof(saves));
            this.character = character ?? throw new ArgumentNullException(nameof(character));
            this.world = world;
            Saves.RefuseVisitor(character);
            if (world != null)
                Saves.RefuseStranger(character, world);
        }

        /// <summary>How many Chunks the running save must still copy. At 0 the game's thread has done its part.</summary>
        public int ChunksLeft => blocks?.Left ?? 0;

        // Whether the next Continue takes the moment that is saved.
        internal bool WillBegin => writing == null && running == null && waiting != null;

        /// <summary>
        /// Asks for a save. It begins with the next Continue, or when the one that runs is over. If it goes well,
        /// everything up to now is on the disk. Whoever asks before it has begun gets the same one.
        /// </summary>
        public Saving Ask() => waiting ??= new Saving();

        /// <summary>
        /// Once in every picture. Ends the save that is written, or begins the one that waits, or goes on copying.
        /// </summary>
        public void Continue(DateTime now, int chunks = ChunksAtOnce)
        {
            Saves.RefuseLocalTime(now);
            if (chunks < 1)
                throw new ArgumentOutOfRangeException(nameof(chunks), chunks, "It would never end.");

            if (writing != null)
            {
                if (writing.IsCompleted)
                    End();
                return;
            }
            if (running == null)
            {
                if (waiting == null)
                    return;
                Begin(now);
            }
            blocks?.Copy(chunks);
            if (ChunksLeft == 0)
                writing = Task.Run(Write);
        }

        /// <summary>For leaving: comes back when every save that was asked for is over, well or not.</summary>
        public void Finish(DateTime now)
        {
            Saves.RefuseLocalTime(now);
            while (running != null || waiting != null)
            {
                Continue(now, int.MaxValue);
                writing?.Wait();
            }
        }

        private void Begin(DateTime now)
        {
            saves.RefuseWhileInUse();
            if (character.IsBeingSaved || world != null && world.IsBeingSaved)
                throw new InvalidOperationException("Another Saver is saving the same.");
            if (world != null)
            {
                Saves.RefuseStranger(character, world);
                rest = SaveFile.RestOf(world);
                ids = world.Visits.Ids();
                whoLeft = world.Visits.WhoLeft();
                blocks = new WorldMoment(world.Packed);
                start = SaveFile.StartOf(world);
                world.IsBeingSaved = true;
            }
            character.IsBeingSaved = true;
            saves.AreInUse = true;
            bag = SaveFile.BodyOf(character);
            tooEarly = world == null && character.Coming != Guid.Empty;
            moment = now;
            running = waiting;
            waiting = null;
        }

        // On another thread. It uses only what was copied.
        private Exception Write()
        {
            try
            {
                if (world != null)
                {
                    saves.WriteDown(world, SaveFile.BodyOf(start, blocks.Pack(), rest), moment);
                    worldIsSaved = true;
                }
                if (tooEarly)
                    throw Saves.TooEarly();
                saves.WriteDown(character, bag, moment);
                return null;
            }
            // Whatever it is, the game must hear of it, and on its own thread.
            catch (Exception wrong)
            {
                return wrong;
            }
        }

        private void End()
        {
            running.Wrong = writing.Result;
            if (worldIsSaved)
            {
                world.Visits.WereSaved(ids, whoLeft);
                running.VisitsSaved = ids;
            }
            running.IsOver = true;
            character.IsBeingSaved = false;
            saves.AreInUse = false;
            if (world != null)
                world.IsBeingSaved = false;
            running = null;
            writing = null;
            blocks = null;
            bag = start = rest = null;
            ids = whoLeft = null;
            worldIsSaved = false;
        }
    }
}
