using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>For the attacks of bosses: what every one of them must keep to, and how a test looks at one.</summary>
    internal static class Strikes
    {
        public const float Close = 0.001f;

        public static void WhatHurtsWasWarnedAndWhatIsWarnedHurts(BossStrike attack)
        {
            // The middle of every piece, if it is wide enough to have one.
            var toHurt = attack.Warned.Where(strip => strip.Right - strip.Left > 0.1f && Middle(strip).High > 0.05f).ToList();
            Assert.IsNotEmpty(toHurt);
            for (float time = 0; time <= attack.Length; time += 1 / 240f)
            {
                List<DangerStrip> now = attack.Hurting(time).ToList();
                if (time < attack.Warning)
                    Assert.IsEmpty(now, "It hurts before the warning is over.");
                foreach (DangerStrip strip in now)
                    Assert.IsTrue(attack.Warned.Any(warned => Covers(warned, strip)), $"{Text(strip)} at {time} was not warned.");
                toHurt.RemoveAll(strip => Meets(now, Point(strip)));
            }
            Assert.IsEmpty(toHurt.Select(Text), "Warned, and never hurts.");
        }

        public static bool Meets(IEnumerable<DangerStrip> strips, Body body) => strips.Any(strip => strip.Meets(body));

        public static (float Left, float Right) Ends(IEnumerable<DangerStrip> strips) =>
            Rounded((strips.Min(strip => strip.Left), strips.Max(strip => strip.Right)), 3);

        public static (float, float) Rounded((float A, float B) pair, int digits = 1) =>
            ((float)Math.Round(pair.A, digits), (float)Math.Round(pair.B, digits));

        public static (float X, float Y, float High) Middle(DangerStrip strip)
        {
            float x = (strip.Left + strip.Right) / 2, low = strip.BottomAt(x), high = strip.TopAt(x);
            return (x, (low + high) / 2, high - low);
        }

        public static Body Point(DangerStrip strip) => new Body(Middle(strip).X, Middle(strip).Y, 0.01f, 0.01f);

        public static bool Covers(DangerStrip warned, DangerStrip strip) =>
            strip.Left >= warned.Left - Close && strip.Right <= warned.Right + Close
            && new[] { strip.Left, strip.Right }.All(x => strip.BottomAt(x) >= warned.BottomAt(x) - Close && strip.TopAt(x) <= warned.TopAt(x) + Close);

        public static string Text(DangerStrip strip) =>
            $"{strip.Left} to {strip.Right}, from {strip.BottomLeft}/{strip.BottomRight} up to {strip.TopLeft}/{strip.TopRight}";
    }
}
