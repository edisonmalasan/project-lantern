using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>In the order in which Crumb gives them.</summary>
    public enum CrumbSays : byte
    {
        Nothing = 0, Hint = 1, Plain = 2, Help = 3, Rumour = 4
    }

    /// <summary>
    /// One answer to "What now?", as kinds and never words. The hint is the text now.(Line), the others are now.(Line).plain,
    /// now.(Line).help and rumour.(Rumour).
    /// </summary>
    public readonly struct CrumbAnswer : IEquatable<CrumbAnswer>
    {
        public readonly CrumbSays Says;
        public readonly AdviceLine Line;
        /// <summary>Only when Says is Rumour, otherwise 0.</summary>
        public readonly Rumour Rumour;

        internal CrumbAnswer(CrumbSays says, AdviceLine line, Rumour rumour = 0)
        {
            Says = says;
            Line = line;
            Rumour = rumour;
        }

        // Rumours come last, by their numbers. The first whose place in Advice.Of is another needs an order of its own here.
        internal int Place => (int)Says + (int)Rumour;

        public bool Equals(CrumbAnswer other) => Says == other.Says && Line == other.Line && Rumour == other.Rumour;
        public override bool Equals(object other) => other is CrumbAnswer answer && Equals(answer);
        public override int GetHashCode() => HashCode.Combine(Says, Line, Rumour);
        public override string ToString() => Says == CrumbSays.Rumour ? $"{Says} {Rumour}" : $"{Says} {Line}";
    }

    /// <summary>
    /// This player's conversation with Crumb: docs/sandbox/ticket-ask-crumb.md, sections 7 and 9. It lives on this PC alone:
    /// nothing of it is sent or saved. One is made with each WorldGuest, so that it hears of every fight lost since they came in.
    /// </summary>
    public sealed class CrumbTalk
    {
        /// <summary>From the player's middle to Crumb's.</summary>
        public const float Reach = 3, Leaves = 5;
        /// <summary>After so many lost fights with Old Hush Crumb helps.</summary>
        public const int LostBeforeHelp = 3;

        private readonly WorldGuest guest;

        internal CrumbTalk(WorldGuest guest) => this.guest = guest;

        /// <summary>Crumb's list, an answer or a card is on the screen.</summary>
        public bool IsOpen { get; private set; }

        /// <summary>What Crumb said last in this conversation.</summary>
        public CrumbAnswer Heard { get; private set; }

        /// <summary>Which of the answers Heard is, from 1. 0 before the first question.</summary>
        public int Number { get; private set; }

        /// <summary>
        /// How many answers there were when they asked last; it stays until they ask again. Before the first question, how many
        /// there are now.
        /// </summary>
        public int Count => 0;

        /// <summary>Whether the list would open for this body now. Show help.talk exactly while this is so.</summary>
        public bool MayOpen(Body player) => false;

        /// <summary>Opens the list: a new conversation. False if it may not.</summary>
        public bool Open(Body player) => false;

        /// <summary>The player shuts it. Nothing if it is shut.</summary>
        public void Close()
        {
        }

        /// <summary>In every picture while it is open, with the Host's time. It shuts by itself when they are too far away or have fallen.</summary>
        public void Step(Body player, double now)
        {
        }

        /// <summary>They ask "What now?". Heard, Number and Count then say the answer. False if no list is open.</summary>
        public bool Ask() => false;
    }
}
