using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        // The uninterrupted paths answer where a letter was on a player's PC. Only Decisions says what became of it.
        private enum LetterEnd { Free, Turned, Down, Stopped, Hurt, Laid }

        private sealed class LetterThrow
        {
            public readonly MothFan Fan;
            public readonly (LetterEnd End, double When, int Player)[] Decisions;
            public double AdvancedTo;
            public double Closes = double.PositiveInfinity;
            public bool Closed;
            public readonly bool IsOfTheNight;

            public LetterThrow(MobState it, bool isOfTheNight)
            {
                IsOfTheNight = isOfTheNight;
                Fan = LostPostman.Letters(it);
                AdvancedTo = it.Since;
                Decisions = new (LetterEnd, double, int)[Fan.Count];
            }

            public bool Free(int shot) => !Closed && Decisions[shot].End == LetterEnd.Free;

            public bool CanHurt(int shot, double struck) => struck < Closes
                && (Decisions[shot].End == LetterEnd.Free || struck < Decisions[shot].When);

            public void Decide(int shot, LetterEnd end, double when, int player = 0)
            {
                if (Free(shot))
                    Decisions[shot] = (end, when, player);
            }
        }

        private sealed class FlyingBack
        {
            public int Mob, Player;
            public Guest Owner;
            public float X, Y;
        }

        private readonly Dictionary<HurtBy, LetterThrow> letters = new Dictionary<HurtBy, LetterThrow>();
        private readonly List<FlyingBack> returning = new List<FlyingBack>();

        /// <summary>The lowest unclaimed letter at closure, and the point it reached. LostLetters says whether it lies there now.</summary>
        public event Action<HurtBy, int, float, float> LetterLaid;

        private void ReturnLetter(Asked asked, HurtBy by, int use, byte mask, double touched)
        {
            letters.TryGetValue(by, out LetterThrow thrown);
            for (int shot = 0; shot < 3; shot++)
            {
                if ((mask & (1 << shot)) == 0)
                    continue;
                LetterAction action = LetterAction.Refused;
                if (!asked.IsTooFast && thrown != null && thrown.Free(shot)
                    && thrown.Fan.AtTime(shot, touched - by.Which) is Body at)
                {
                    action = Weapons.MeetsLetter(asked.Player, use, at, touched, clock, world, objects);
                    if (action == LetterAction.Turned)
                    {
                        thrown.Decide(shot, LetterEnd.Turned, clock, asked.Player);
                        returning.Add(new FlyingBack { Mob = by.Number, Player = asked.Player, Owner = asked.Guest, X = at.X, Y = at.Y });
                    }
                    else if (action == LetterAction.Down)
                        thrown.Decide(shot, LetterEnd.Down, clock, asked.Player);
                }
                byte[] message = new LetterTurn(by, shot, asked.Player, action).Message();
                if (action == LetterAction.Refused)
                    asked.Guest.Send(message);
                else
                    TellEverybody(message);
            }
        }

        private void StepLetters(double passed)
        {
            for (int i = returning.Count - 1; i >= 0; i--)
                if (Arrived(returning[i], passed))
                    returning.RemoveAt(i);

            if (letters.Count == 0)
                return;
            foreach (var one in letters.ToArray())
            {
                HurtBy by = one.Key;
                LetterThrow thrown = one.Value;
                if (thrown.Closed)
                    continue;
                MothFan fan = thrown.Fan;
                if (!fan.IsOver && clock > thrown.AdvancedTo)
                {
                    fan.Passes(world, clock - thrown.AdvancedTo, objects);
                    thrown.AdvancedTo = clock;
                    if (fan.IsOver)
                    {
                        double last = 0;
                        for (int shot = 0; shot < fan.Count; shot++)
                            last = Math.Max(last, fan.FlewFor(shot));
                        thrown.Closes = by.Which + last + 0.5;
                    }
                }
                if (clock >= thrown.Closes)
                    CloseLetters(by, thrown);
            }
        }

        private void CloseLetters(HurtBy by, LetterThrow thrown)
        {
            int lowest = -1;
            MothFan fan = thrown.Fan;
            for (int shot = 0; shot < fan.Count; shot++)
                if (thrown.Free(shot) && (lowest < 0 || fan.At(shot).Y < fan.At(lowest).Y))
                    lowest = shot;
            bool lay = lowest >= 0 && MobsThere.Has(by.Number);
            if (lay)
                thrown.Decide(lowest, LetterEnd.Laid, thrown.Closes);
            thrown.Closed = true;
            if (lay)
            {
                var (x, y) = fan.At(lowest);
                LetterLaid?.Invoke(by, lowest, x, y);
                // Whoever heard of it may have taken him away.
                if (MobsThere.Has(by.Number))
                    LosesLetter(by.Number, x, y, thrown.IsOfTheNight);
            }
        }

        private bool Arrived(FlyingBack letter, double passed)
        {
            if (!MobsThere.Has(letter.Mob) || !guests.TryGetValue(letter.Player, out Guest owner) || owner != letter.Owner)
                return true;
            MobState sender = MobsThere[letter.Mob];
            float dx = sender.X - letter.X, dy = sender.Y - letter.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            double step = 20 * passed;
            float part = distance <= step ? 1 : (float)(step / distance);
            float x = letter.X + part * dx, y = letter.Y + part * dy;
            if (CellCast.First(world, letter.X, letter.Y, x, y, LostPostman.Width / 2, platformsStop: false, objects: objects) != null)
                return true;
            letter.X = x;
            letter.Y = y;
            if (distance > step)
                return false;
            Hurt(HitTarget.Mob(letter.Mob), letter.Player, 35, x, origin: new Body(x, y, 0, 0));
            return true;
        }

        // When a player first sees a throw in progress, remove shots already claimed before they arrived.
        private void TellLetters(Guest guest, int mob)
        {
            MobState it = MobsThere[mob];
            if (it.Kind != MobKind.LostPostman || it.Act != MobAct.Strikes)
                return;
            HurtBy by = HurtBy.Mob(mob, it);
            if (!letters.TryGetValue(by, out LetterThrow thrown) || thrown.Fan.IsOver)
                return;
            for (int shot = 0; shot < thrown.Fan.Count; shot++)
            {
                var decision = thrown.Decisions[shot];
                if (decision.End == LetterEnd.Turned || decision.End == LetterEnd.Down)
                    guest.Send(new LetterTurn(by, shot, decision.Player,
                        decision.End == LetterEnd.Turned ? LetterAction.Turned : LetterAction.Down).Message());
                else if (decision.End == LetterEnd.Stopped || decision.End == LetterEnd.Hurt)
                    guest.Send(ShotRemoved(by, shot));
            }
        }

        private static byte[] ShotRemoved(HurtBy by, int shot) => Messages.Write(MessageKind.ShotStopped, writer =>
        {
            Messages.Write(writer, by);
            writer.Write((byte)shot);
        });
    }
}
