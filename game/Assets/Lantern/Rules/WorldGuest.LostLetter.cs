using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // The letters that somebody may carry to their door (#96, slice 3). The Host says all of it.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, LostLetter> lostLetters = new Dictionary<int, LostLetter>();
        // Whom this player has seen follow a friend, until that letter is over.
        private readonly HashSet<int> followed = new HashSet<int>();

        /// <summary>
        /// The letters that lie there or are carried, by the number of the Mob who lost them; he may be gone. Draw the letter
        /// and its door from this.
        /// </summary>
        public IReadOnlyDictionary<int, LostLetter> LostLetters => lostLetters;

        /// <summary>
        /// This letter is over: handed in or lost. Never guess that from the clock or from what he does. Whoever got something
        /// for it hears so too, also without having known of it.
        /// </summary>
        public event Action<LostLetter> LetterEnded;

        /// <summary>This Lost Postman follows a friend, told once for each letter: show letter.friend for 5 seconds, and take it away as soon as he stops.</summary>
        public event Action<int> PostmanFollows;

        /// <summary>The letter that E would take now: the Mob who lost it. Null if none is in reach, or they may not.</summary>
        public int? LetterToTake(Body player)
        {
            if (!IsIn || !lives.TryGetValue(Player, out LifeNow life) || life.State != LifeState.Stands)
                return null;
            int? nearest = null;
            float best = 0;
            foreach (LostLetter letter in lostLetters.Values)
            {
                if (letter.Is == LetterPlace.Carried && letter.Carrier == Player)
                    return null;
                float across = letter.At.X + 0.5f - player.X, up = letter.At.Y + 0.5f - player.Y, away = across * across + up * up;
                if (letter.Is != LetterPlace.Lies || !letter.IsInReach(player) || nearest != null && away >= best)
                    continue;
                nearest = letter.Mob;
                best = away;
            }
            return nearest;
        }

        /// <summary>Asks for the letter of LetterToTake. LostLetters shows who has it, or HostRefused says no.</summary>
        public Refusal TakeLetter(int mob, Body player)
        {
            if (!IsIn || !lostLetters.TryGetValue(mob, out LostLetter letter) || letter.Is != LetterPlace.Lies)
                return Refusal.NothingThere;
            if (!letter.IsInReach(player))
                return Refusal.TooFar;
            Ask(MessageKind.TakeLetter, player, writer => writer.Write(mob));
            return Refusal.None;
        }

        private void HearLostLetter(BinaryReader reader)
        {
            LostLetter letter = Messages.ReadAll(reader, LostLetter.Read);
            if (letter.IsOver)
                lostLetters.Remove(letter.Mob);
            else
                lostLetters[letter.Mob] = letter;
            SeesHimFollow(letter.Mob);
            if (letter.IsOver)
                LetterEnded?.Invoke(letter);
        }

        // He and his letter are told apart, in either order.
        private void SeesHimFollow(int mob)
        {
            if (!lostLetters.TryGetValue(mob, out LostLetter letter) || letter.Is != LetterPlace.Carried)
                followed.Remove(mob);
            else if (letter.Carrier != Player && mobs.TryGetValue(mob, out MobState it) && it.Act == MobAct.Follows && followed.Add(mob))
                PostmanFollows?.Invoke(mob);
        }
    }
}
