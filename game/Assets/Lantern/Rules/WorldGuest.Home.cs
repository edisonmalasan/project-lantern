using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        private readonly HealPress healPress = new HealPress();
        private readonly Dictionary<int, HomeSign> homeSigns = new Dictionary<int, HomeSign>();
        private int homeNumber, restNumber;
        private Body? homeArrival;
        private bool sentHeld;

        public IReadOnlyDictionary<int, HomeSign> HomeSigns => homeSigns;
        public HomeResult HomeAnswer { get; private set; }
        public int HomeSecondsLeft { get; private set; }
        public bool HomeRing => homeNumber != 0;
        /// <summary>They wear the Latchkey: until the preview comes, say that they go home and not where to.</summary>
        public bool HomeKey => character.Bag.IsWearing(ItemKind.Latchkey);
        public bool HomeLowLight => healPress.LowLight;
        public double HomeProgress(double now) => !HomeRing ? 0 : sentHeld ? 1 : healPress.Progress(now);
        public event Action<HomeResult> HomeChanged;

        /// <summary>What became of the last Rest: Rested, NoBed, or Retry if it came too fast.</summary>
        public event Action<HomeResult> RestAnswered;

        /// <summary>The bed that they can rest in where they stand, by either half, or null. For the prompt.</summary>
        public Spot? BedAt(Body player) => IsIn ? OwnBeds.At(Objects, player)?.Spot : null;

        /// <summary>
        /// Interact, while they stand still at a bed: it is theirs from now on, and they get straight up. False if there is
        /// none. The Host decides (RestAnswered).
        /// </summary>
        public bool Rest(Body player)
        {
            if (!(BedAt(player) is Spot bed))
                return false;
            // First, for the Host's own player has the answer before Send is over.
            restNumber = NextNumber();
            Send(MessageKind.Home, restNumber, player, writer =>
            {
                writer.Write((byte)HomeAction.Rest);
                Messages.Write(writer, bed);
            });
            return true;
        }

        /// <summary>Gate movement and input until the new ground arrives. Keep receiving Chunks meanwhile.</summary>
        public bool WaitingForGround
        {
            get
            {
                if (homeArrival is Body body && Ground != null && !Ground.Has(body))
                    return true;
                homeArrival = null;
                return false;
            }
        }

        /// <summary>
        /// Read once per frame, including release. Supply a monotonic time and any interruptions since last frame.
        /// This sends the chosen request itself except for Spark, which belongs to the Hand.
        /// </summary>
        public HealUse ReadHeal(bool down, double now, Body player, bool spark = false, HomeStop stop = HomeStop.None)
        {
            if (!IsIn || !lives.TryGetValue(Player, out LifeNow life) || WaitingForGround)
                return HealUse.None;
            if (Held.To != ThreadTo.Player && !Held.IsNothing)
                stop |= HomeStop.Thread;
            // The thread has ended, but its player still swings.
            if (knot is { } point && now < point.Until)
                stop |= HomeStop.Thread;
            if (isPulled)
                stop |= HomeStop.Pull;
            HealUse use = healPress.Read(down, now, player, life, LightLeft, HealCosts(player),
                Held.To == ThreadTo.Player, spark, stop);
            if (use is HealUse.Heal or HealUse.Give or HealUse.Spark)
                HomeAnswer = HomeResult.None;
            switch (use)
            {
                case HealUse.Heal: Heal(player); break;
                case HealUse.StopHeal: StopHeal(player); break;
                case HealUse.Give: PassLight(player); break;
                case HealUse.StopGiving: StopPassing(player); break;
                case HealUse.ToLamp: ToLamp(player); break;
                case HealUse.Begin:
                    if (HomeRing)
                    {
                        healPress.Refused();
                        return HealUse.None;
                    }
                    homeNumber = NextNumber();
                    sentHeld = false;
                    HomeSecondsLeft = 0;
                    HomeAnswer = HomeResult.None;
                    Send(MessageKind.Home, homeNumber, player, writer => writer.Write((byte)HomeAction.Begin));
                    break;
                case HealUse.Held:
                case HealUse.Cancel:
                    int number = homeNumber;
                    sentHeld = use == HealUse.Held;
                    if (!sentHeld)
                        homeNumber = 0;
                    Ask(MessageKind.Home, player, writer =>
                    {
                        writer.Write((byte)(use == HealUse.Held ? HomeAction.Held : HomeAction.Cancel));
                        writer.Write(number);
                    });
                    if (!sentHeld)
                        ShowHome(HomeResult.Cancelled);
                    break;
            }
            return use;
        }

        private void ShowHome(HomeResult result)
        {
            HomeAnswer = result;
            HomeChanged?.Invoke(result);
        }

        private void HearHome(BinaryReader reader)
        {
            HomeMessage message = Messages.ReadAll(reader, HomeMessage.Read);
            if (message.Sign is HomeSign sign)
            {
                if (sign == HomeSign.Clear)
                    homeSigns.Remove(message.Number);
                else if (message.Number != Player && lives.ContainsKey(message.Number))
                    homeSigns[message.Number] = sign;
                return;
            }
            if (message.Stay == stay && message.Number == restNumber)
            {
                restNumber = 0;
                RestAnswered?.Invoke(message.Result);
                return;
            }
            if (message.Stay != stay || message.Number != homeNumber || HomeAnswer == message.Result)
                return;
            if (!message.IsPreview)
            {
                homeNumber = 0;
                healPress.Refused();
            }
            HomeSecondsLeft = message.Seconds;
            ShowHome(message.Result);
        }
    }
}
