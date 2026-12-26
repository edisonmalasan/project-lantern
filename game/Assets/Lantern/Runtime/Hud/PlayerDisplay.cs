using Lantern.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// One player's lamp, name, health and Light. Health is a row of flames in the player's colour; a lost one is
    /// hollow and struck through. Light is a string of beads in groups that each pay for one heal, the last of a group
    /// larger. The picture changes only when a number does.
    /// </summary>
    internal sealed class PlayerDisplay
    {
        public const float Height = 128f;

        private const float Width = 316f, Padding = 8f, TextLeft = 104f;
        private const float FlameStep = 38f, BeadStep = 20f, HealGap = 8f;
        // A friend's is this much smaller, but their name is written larger to stay readable.
        private const float FriendSize = 0.75f;
        private const int NameSize = 24, FriendNameSize = 30;
        // The last flame breathes, slowly enough to be no flash.
        private const float BreathsPerSecond = 0.8f, BreathSize = 0.14f;

        private static readonly Vector2 FlameSize = new(28f, 44f), LampSize = new(84f, 112f);

        private readonly RectTransform root;
        private readonly bool own;
        private readonly Image lamp;
        private readonly Text label;
        private readonly Image[] flames, beads;
        private LanternVitals shown;
        private int health, light;
        private Face face;

        public PlayerDisplay(Transform parent, bool own)
        {
            this.own = own;
            root = HudParts.Part(parent, own ? "Own display" : "Friend's display", HudParts.TopLeft, Vector2.zero,
                new Vector2(Width, Height));
            root.localScale = Vector3.one * Size;
            HudParts.Picture(root, "Backing", HudParts.TopLeft, Vector2.zero, new Vector2(Width, Height),
                HudParts.PlayerBacking);
            lamp = HudParts.Picture(root, "Lamp", HudParts.TopLeft, new Vector2(Padding, -Padding), LampSize,
                Color.white);
            label = HudParts.Words(root, "Name", HudParts.TopLeft, new Vector2(TextLeft, -6f), new Vector2(200f, 32f),
                own ? NameSize : FriendNameSize, TextAnchor.MiddleLeft);

            // Measured from their middles, so that the breathing flame and the larger beads stay in line.
            flames = new Image[CombatSettings.Current.maxHealth];
            for (int i = 0; i < flames.Length; i++)
                flames[i] = Dot("Flame", TextLeft + FlameSize.x / 2f + i * FlameStep, -66f, FlameSize);
            beads = new Image[CombatSettings.Current.maxLight];
            for (int i = 0; i < beads.Length; i++)
                beads[i] = Dot("Bead", TextLeft + 11f + BeadPlace(i), -107f,
                    Vector2.one * (PaysForAHeal(i) ? 22f : 14f));
            HudParts.Show(root, false);
        }

        public string Name => label.text;
        public bool IsWick { get; private set; }
        public Color Colour => SpiritIdentity.ColourOf(IsWick);
        public float Size => own ? 1f : FriendSize;
        public bool IsShown => shown != null;

        /// <summary>The mask and colour its pictures are taken by: this player's, as SpiritIdentity says.</summary>
        internal Face Face
        {
            get => face;
            set
            {
                face = value;
                // So that the next Show puts the new pictures up.
                health = -1;
            }
        }

        /// <summary>What it says at this moment.</summary>
        public int Health => health;
        public int Light => light;

        /// <summary>Whether the lamp is out: this player has fallen.</summary>
        public bool IsDark => health <= 0;

        /// <summary>How far from the top left corner, right and down.</summary>
        public void PutAt(float right, float down) => root.anchoredPosition = new Vector2(right, -down);

        /// <summary>Called every frame with the player to show, or none.</summary>
        public void Show(LanternVitals player)
        {
            if (player != shown)
            {
                shown = player;
                HudParts.Show(root, player != null);
                if (player == null)
                    return;

                IsWick = SpiritIdentity.IsWick(player.NetworkObject);
                label.text = HudText.Label(SpiritIdentity.NameOf(IsWick), own);
                Face = SpiritIdentity.FaceOf(IsWick);
                light = -1;
            }
            if (player == null)
                return;

            if (player.Health != health)
                ShowHealth(player.Health);
            if (player.Light != light)
                ShowLight(player.Light);
            if (own && health == 1)
                flames[0].rectTransform.localScale = Vector3.one
                    * (1f + BreathSize * Mathf.Sin(Time.unscaledTime * BreathsPerSecond * 2f * Mathf.PI));
        }

        private void ShowHealth(int now)
        {
            health = now;
            // The flames have the colour of this player's fire, and the badge the head of its mask.
            string colour = SpiritPictures.Name(face.Colour), mask = SpiritPictures.Name(face.Mask);
            for (int i = 0; i < flames.Length; i++)
            {
                if (i < now)
                    HudPictures.Put(flames[i], "flame-" + colour, HudPictures.Shape.Flame, Colour);
                else
                    HudPictures.Put(flames[i], "flame-out-" + colour, HudPictures.Shape.LostFlame, HudParts.Mist);
            }
            flames[0].rectTransform.localScale = Vector3.one;
            HudPictures.Put(lamp, (IsDark ? "lamp-out-" : "lamp-") + mask,
                IsWick ? HudPictures.Shape.RoundLamp : HudPictures.Shape.TallLamp,
                IsDark ? HudParts.Mist * new Color(1f, 1f, 1f, 0.4f) : Colour);
        }

        private void ShowLight(int now)
        {
            light = now;
            for (int i = 0; i < beads.Length; i++)
            {
                string bead = PaysForAHeal(i) ? "bead-third" : "bead";
                if (i < now)
                    HudPictures.Put(beads[i], bead, HudPictures.Shape.Bead, HudParts.Light);
                else
                    HudPictures.Put(beads[i], bead + "-out", HudPictures.Shape.EmptyBead, HudParts.Mist);
            }
        }

        private static bool PaysForAHeal(int bead) =>
            CombatSettings.Current.healCost > 0 && (bead + 1) % CombatSettings.Current.healCost == 0;

        /// <summary>How far this bead is from the first: each group that pays for a heal stands a little apart.</summary>
        private static float BeadPlace(int bead)
        {
            int cost = CombatSettings.Current.healCost;
            return bead * BeadStep + (cost > 0 ? bead / cost * HealGap : 0f);
        }

        private Image Dot(string name, float middle, float height, Vector2 size)
        {
            Image dot = HudParts.Picture(root, name, HudParts.TopLeft, new Vector2(middle, height), size, Color.white);
            dot.rectTransform.pivot = HudParts.Middle;
            return dot;
        }
    }
}
