using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// How big a room is, so that the camera never shows anything outside it. Put one on a room's
    /// prefab. The size is drawn as a box in the Scene view while the room is selected.
    /// </summary>
    public sealed class RoomBounds : MonoBehaviour
    {
        [Tooltip("Bottom left corner of the room, measured from this object.")]
        [SerializeField] private Vector2 min = new Vector2(-12f, -7f);
        [Tooltip("Top right corner of the room, measured from this object.")]
        [SerializeField] private Vector2 max = new Vector2(12f, 7f);

        private static readonly List<RoomBounds> all = new();

        /// <summary>The room's area in the world.</summary>
        public Rect Area
        {
            get
            {
                Vector2 origin = transform.position;
                return Rect.MinMaxRect(origin.x + min.x, origin.y + min.y, origin.x + max.x, origin.y + max.y);
            }
        }

        public void Set(Vector2 bottomLeft, Vector2 topRight)
        {
            min = bottomLeft;
            max = topRight;
        }

        /// <summary>The room around this place, or else any room there is, or none.</summary>
        public static RoomBounds Around(Vector2 place)
        {
            foreach (RoomBounds room in all)
                if (room.Area.Contains(place))
                    return room;
            return all.Count > 0 ? all[0] : null;
        }

        private void OnEnable() => all.Add(this);

        private void OnDisable() => all.Remove(this);

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(Area.center, Area.size);
        }
    }
}
