using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // The Porch Lights that hang, their moths, and what those round this player stop (#78).
    public sealed partial class WorldGuest
    {
        private HungLamp[] hungLamps = Array.Empty<HungLamp>();
        private MothSwarm[] swarms = Array.Empty<MothSwarm>();
        private FlyingMoth[] moths = Array.Empty<FlyingMoth>();

        /// <summary>The Porch Lights that hang. MothsAt with network time says how many moths each has.</summary>
        public IReadOnlyList<HungLamp> HungLamps => hungLamps;

        /// <summary>The moths that circle friends. They fly off at Until, by network time, without a word.</summary>
        public IReadOnlyList<MothSwarm> Swarms => swarms;

        /// <summary>The moths on their way to the next light, ten times a second. One that is no longer here has arrived or is lost.</summary>
        public IReadOnlyList<FlyingMoth> Moths => moths;

        /// <summary>The Host's clock when it said where they are.</summary>
        public double MothsAt { get; private set; }

        /// <summary>The moths round somebody else stopped this shot of this attack of a Mob: take it out of its MothFan.</summary>
        public event Action<HurtBy, int> ShotStopped;

        /// <summary>
        /// Attack was held after the moth of this use: the lamp hangs where this player is, or is clicked off. What became
        /// of it is in HungLamps, and WeaponRefused says a no.
        /// </summary>
        public void HoldLamp(int use, Body player)
        {
            if (IsIn)
                Ask(MessageKind.HoldLamp, player, writer => writer.Write(use));
        }

        /// <summary>How many small thrown things the moths round this player can still stop now, by network time.</summary>
        public int StopsLeft(double now) => Math.Max(0, swarms.Where(one => one.Friend == Player && now < one.Until).Sum(one => one.Stops)
            - moving.Values.Count(one => one.StopsShot));

        /// <summary>
        /// The moths round this player stopped this shot, which would have hit them: MothFan.Stops says which, and a bee's
        /// is 0. False if they cannot any more: then it hits.
        /// </summary>
        public bool StopShot(HurtBy by, int shot, double now, Body player)
        {
            if (!IsIn || StopsLeft(now) == 0)
                return false;
            Ask(MessageKind.StopShot, player, writer =>
            {
                Messages.Write(writer, by);
                writer.Write((byte)shot);
            }, new Moving { StopsShot = true });
            return true;
        }

        // Whether it was about these.
        private bool HearOfPorchLights(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.PorchLights:
                    (hungLamps, swarms) = Messages.ReadAll(reader, r => (ReadSome(r, r.ReadByte(), Messages.ReadHungLamp), ReadSome(r, r.ReadByte(), Messages.ReadSwarm)));
                    return true;
                case MessageKind.MothsFly:
                    (MothsAt, moths) = Messages.ReadAll(reader, r => (Messages.ReadTime(r), ReadSome(r, r.ReadUInt16(),
                        one => new FlyingMoth(one.ReadInt32(), Messages.ReadNumber(one), Messages.ReadNumber(one)))));
                    return true;
                case MessageKind.ShotStopped:
                {
                    (HurtBy by, byte shot) = Messages.ReadAll(reader, r => (Messages.ReadHurtBy(r), r.ReadByte()));
                    ShotStopped?.Invoke(by, shot);
                    return true;
                }
                default:
                    return false;
            }
        }

        private static T[] ReadSome<T>(BinaryReader reader, int many, Func<BinaryReader, T> one)
        {
            var read = new T[many];
            for (int i = 0; i < many; i++)
                read[i] = one(reader);
            return read;
        }
    }
}
