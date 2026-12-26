using System;
using System.Collections.Generic;
using Lantern.Rules;
using UnityEngine;
using UnityEngine.Scripting;

namespace Lantern
{
    /// <summary>One view of this PC's ground. Read the camera after FollowCamera has moved it.</summary>
    [Preserve, DefaultExecutionOrder(100)]
    public sealed class WorldView : MonoBehaviour
    {
        private const int DrawsPerFrame = 2;
        private readonly Dictionary<Chunk, ChunkMesh> meshes = new();
        private readonly List<Chunk> draw = new(), free = new();
        private readonly ChunkShapes shapes = new();
        private readonly ChunkMesh.Buffer buffer = new();
        private readonly List<ShiningPlayer> shining = new();
        private WorldGuest me;
        private LanternSpirit owner;
        private IReadOnlyDictionary<int, LanternSpirit> players;
        private ChunkViews views;
        private ChunkPainter painter;
        private WorldLight light;
        private FollowCamera follow;
        private Camera eye;

        [Preserve]
        public void Bind(WorldSession session, LanternSpirit owner, IReadOnlyDictionary<int, LanternSpirit> players)
        {
            me = session.Me;
            this.owner = owner;
            this.players = players;
            Func<Chunk, bool> has = me.Ground == null ? null : me.Ground.Has;
            var look = PlainLook.Read(Resources.Load<TextAsset>("PlainBlocks").text);
            views = new ChunkViews(me.World, me.Objects, has);
            painter = new ChunkPainter(look, me.World, me.Objects, has);
            light = new WorldLight(look, me.World, has);
        }

        private void LateUpdate()
        {
            if (me == null || owner == null)
                return;
            if (follow == null || follow.Target != owner || !follow.isActiveAndEnabled)
            {
                eye = null;
                foreach (FollowCamera camera in FollowCamera.All)
                    if (camera.Target == owner)
                    {
                        follow = camera;
                        eye = camera.GetComponent<Camera>();
                        break;
                    }
            }
            if (eye == null)
                return;

            Vector3 at = eye.transform.position;
            float height = 2 * eye.orthographicSize;
            var picture = new Picture(at.x, at.y, height * eye.aspect, height, eye.pixelWidth, eye.pixelHeight);
            shining.Clear();
            foreach (var pair in players)
            {
                if (pair.Value == null || !me.Lives.TryGetValue(pair.Key, out LifeNow life) || life.State != LifeState.Stands)
                    continue;
                int held = pair.Key == me.Player ? me.LightLeft : life.Light;
                shining.Add(new ShiningPlayer(pair.Key, pair.Value.Movement.WorldBody, held, Vitals.MostLight));
            }
            light.Update(picture, shining, LightPicture.Lamps(me.World, me.Objects, me.Flames, me.HungLamps));
            views.Look(picture, DrawsPerFrame, draw, free);
            foreach (Chunk chunk in free)
            {
                meshes[chunk].Dispose();
                meshes.Remove(chunk);
            }
            foreach (Chunk chunk in draw)
            {
                if (!meshes.TryGetValue(chunk, out ChunkMesh mesh))
                    meshes.Add(chunk, mesh = new ChunkMesh(chunk, light));
                painter.Paint(chunk, shapes);
                mesh.Draw(shapes, buffer);
            }
        }

        private void OnDisable()
        {
            foreach (ChunkMesh mesh in meshes.Values)
                mesh.Dispose();
            meshes.Clear();
            light?.Dispose();
            light = null;
            me = null;
        }
    }
}
