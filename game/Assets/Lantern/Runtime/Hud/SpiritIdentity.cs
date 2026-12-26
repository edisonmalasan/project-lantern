using FishNet.Object;
using Lantern.Rules;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Which Lantern Spirit a player is, the same on every screen: the Host is Wick and the Guest is Reed. For two
    /// players. With more Guests each needs a character of their own, chosen by the Host. The game does not read the
    /// look that a saved character has chosen yet.
    /// </summary>
    public static class SpiritIdentity
    {
        // From docs/design-system/tokens.json.
        private static readonly Color Gold = new Color32(0xff, 0xcf, 0x5c, 0xff);
        private static readonly Color Green = new Color32(0x53, 0xc8, 0x8f, 0xff);

        /// <summary>
        /// Whether this is the Host's Lantern Spirit. On the Host's PC that is the player's own, and on a Guest's
        /// PC the one that is not.
        /// </summary>
        public static bool IsWick(NetworkObject player) =>
            player.IsOwner == player.NetworkManager.IsServerStarted;

        /// <summary>The mask, the fire and its colour that this player is drawn with.</summary>
        public static Face FaceOf(bool wick) => wick
            ? new Face(MaskShape.Wick, FlameShape.Wick, FlameColour.Gold)
            : new Face(MaskShape.Reed, FlameShape.Reed, FlameColour.Green);

        public static string NameOf(bool wick) => wick ? HudText.Wick : HudText.Reed;

        public static Color ColourOf(bool wick) => wick ? Gold : Green;
    }
}
