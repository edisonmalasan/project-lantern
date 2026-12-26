using Lantern.Rules;
using UnityEngine;

namespace Lantern
{
    // The same questions for actual movement and a swing's trial move. A ramp can change both coordinates.
    internal interface IMovementGround
    {
        bool StandsOn(Body body, float probe, bool drop);
        Vector2 Travel(Body body, Vector2 change, bool stands, bool drop, out bool wall, out bool floorOrRoof);
    }

    internal sealed class RoomGround : IMovementGround
    {
        private const float Skin = 0.02f;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[8];
        private ContactFilter2D solid;

        public RoomGround()
        {
            solid = new ContactFilter2D { useTriggers = false };
            solid.SetLayerMask(LayerMask.GetMask("Ground"));
        }

        public bool StandsOn(Body body, float probe, bool drop) =>
            Clearance(new Vector2(body.Width, body.Height), new Vector2(body.X, body.Y), Vector2.down, probe) < probe;

        public Vector2 Travel(Body body, Vector2 change, bool stands, bool drop, out bool wall, out bool floorOrRoof)
        {
            var position = new Vector2(body.X, body.Y);
            var size = new Vector2(body.Width, body.Height);
            wall = floorOrRoof = false;
            if (change.x != 0f)
            {
                var direction = new Vector2(Mathf.Sign(change.x), 0f);
                float wanted = Mathf.Abs(change.x);
                float free = Clearance(size, position, direction, wanted);
                position += direction * free;
                wall = free < wanted;
            }

            if (change.y != 0f)
            {
                var direction = new Vector2(0f, Mathf.Sign(change.y));
                float wanted = Mathf.Abs(change.y);
                float free = Clearance(size, position, direction, wanted);
                position += direction * free;
                floorOrRoof = free < wanted;
            }

            return position;
        }

        /// <summary>How far the box can travel that way before touching something solid, up to the distance.</summary>
        private float Clearance(Vector2 size, Vector2 position, Vector2 direction, float distance)
        {
            int count = Physics2D.BoxCast(position, size - Vector2.one * (2f * Skin), 0f, direction, solid,
                hits, distance + Skin);

            for (int i = 0; i < count; i++)
                if (Vector2.Dot(hits[i].normal, direction) < -0.5f)
                    distance = Mathf.Min(distance, Mathf.Max(0f, hits[i].distance - Skin));
            return distance;
        }
    }

    internal sealed class WorldGround : IMovementGround
    {
        internal readonly GridMover Mover;

        public WorldGround(WorldGuest me) => Mover = new GridMover(me.World, me.Objects, me.Ground);

        public bool StandsOn(Body body, float probe, bool drop) => Mover.StandsOn(body, probe, drop);

        public Vector2 Travel(Body body, Vector2 change, bool stands, bool drop, out bool wall, out bool floorOrRoof)
        {
            body = Mover.Across(body, change.x, stands, drop, out wall);
            body = Mover.UpOrDown(body, change.y, drop, out floorOrRoof);
            return new Vector2(body.X, body.Y);
        }
    }
}
