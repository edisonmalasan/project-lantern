// THROWAWAY (ticket #26). Never merged: it only measures whether digging together works.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using FishNet.Broadcast;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Lantern.Trial
{
    public struct WorldAsk : IBroadcast { public int Nothing; }
    public struct ChunkSay : IBroadcast { public int Chunk; public byte[] Packed; }
    public struct DigAsk : IBroadcast { public uint Id; public int Cell; public byte Kind; }
    /// <summary>Ask is the Guest's own request this answers, or 0.</summary>
    public struct DigSay : IBroadcast { public int Cell; public byte Kind; public uint Ask; }

    public enum ColliderWay { Shapes, Tiles }

    public sealed class DigWorld : MonoBehaviour, IMovementControl
    {
        public const int C = 32;
        public const byte Air = 0, Solid = 1, SlopeRight = 2, SlopeLeft = 3;   // SlopeRight rises to the right.
        public const float Reach = 6f, HostSlack = 3f;                         // the Host sees a Guest a little late

        public NetworkManager Net { get; private set; }
        public int W { get; private set; }
        public int H { get; private set; }
        public ColliderWay Way { get; private set; }
        public bool IsHost => Net == null || Net.IsServerStarted;
        public int LayerNumber { get; private set; }

        // What the measurements read.
        public readonly List<double> RebuildMs = new();
        public int Asked, Refused, SaidCount;
        public long BytesOfChunks;
        public int ChunksHere => arrived.Count(here => here);
        public int ChunkCount => cw * ch;
        public bool Smooth;

        private byte[] cells;
        private bool[] arrived;
        private int cw, ch;
        private readonly Dictionary<int, Piece> pieces = new();
        private readonly HashSet<int> dirty = new();
        private readonly Dictionary<int, (uint id, byte truth)> waiting = new();
        private readonly Dictionary<NetworkConnection, Sending> guests = new();
        private uint lastAsk;
        private LanternMovement own;
        private Tile tile;
        private Sprite square;

        private sealed class Piece { public GameObject Thing; public CustomCollider2D Shapes; public Tilemap Map; public CompositeCollider2D Joined; public TilemapCollider2D Raw; }
        private sealed class Sending { public List<int> Left; public readonly HashSet<int> Sent = new(); public float Budget; }

        public static DigWorld Make(NetworkManager net, int w, int h, int layer, ColliderWay way)
        {
            var world = new GameObject($"World of {(net != null ? net.name : "nobody")}").AddComponent<DigWorld>();
            world.Net = net; world.W = w; world.H = h; world.LayerNumber = layer; world.Way = way;
            world.cw = (w + C - 1) / C; world.ch = (h + C - 1) / C;
            world.cells = new byte[w * h]; world.arrived = new bool[world.cw * world.ch];
            world.square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(.5f, .5f), 4f);
            world.tile = ScriptableObject.CreateInstance<Tile>();
            world.tile.sprite = world.square; world.tile.color = new Color(.45f, .42f, .5f); world.tile.colliderType = Tile.ColliderType.Grid;
            return world;
        }

        /// <summary>Called once Net has started, on both sides.</summary>
        public void Open()
        {
            if (Net == null) return;
            if (Net.IsServerStarted)
            {
                Net.ServerManager.RegisterBroadcast<WorldAsk>(OnWorldAsk);
                Net.ServerManager.RegisterBroadcast<DigAsk>(OnDigAsk);
            }
            else
            {
                Net.ClientManager.RegisterBroadcast<ChunkSay>(OnChunk);
                Net.ClientManager.RegisterBroadcast<DigSay>(OnSay);
                Net.ClientManager.Broadcast(new WorldAsk());
            }
        }

        // ---- numbers

        public int Cell(Vector2 at) => Cell(Mathf.FloorToInt(at.x), Mathf.FloorToInt(at.y));
        public int Cell(int x, int y) => x < 0 || y < 0 || x >= W || y >= H ? -1 : y * W + x;
        public byte Kind(int cell) => cell < 0 ? Solid : cells[cell];
        public byte Kind(int x, int y) => Kind(Cell(x, y));
        public Vector2 Middle(int cell) => new(cell % W + .5f, cell / W + .5f);
        private int ChunkOf(int cell) => cell / W / C * cw + cell % W / C;
        public bool Here(Vector2 at) { int cell = Cell(at); return cell < 0 || arrived[ChunkOf(cell)]; }
        public byte[] Copy() => (byte[])cells.Clone();
        public byte[] Truth() { byte[] copy = Copy(); foreach (var w in waiting) copy[w.Key] = w.Value.truth; return copy; }
        public int Waiting => waiting.Count;

        public void Fill(Func<int, int, byte> maker)
        {
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) cells[y * W + x] = maker(x, y);
            Array.Fill(arrived, true);
        }

        private void Put(int cell, byte kind)
        {
            if (cells[cell] == kind) return;
            cells[cell] = kind;
            dirty.Add(ChunkOf(cell));
        }

        // ---- digging and placing

        /// <summary>By this PC's player. False if this PC itself already knows it cannot be.</summary>
        public bool Try(int cell, byte kind)
        {
            if (cell < 0 || !arrived[ChunkOf(cell)] || !Allowed(cell, kind, own != null ? own.Position : Middle(cell), Reach)) return false;
            if (IsHost) { Put(cell, kind); Tell(cell, kind, null, 0); return true; }
            byte truth = waiting.TryGetValue(cell, out var old) ? old.truth : cells[cell];
            waiting[cell] = (++lastAsk, truth);
            Put(cell, kind);
            Asked++;
            Net.ClientManager.Broadcast(new DigAsk { Id = lastAsk, Cell = cell, Kind = kind });
            return true;
        }

        private bool Allowed(int cell, byte kind, Vector2 by, float reach)
        {
            if (Vector2.Distance(by, Middle(cell)) > reach) return false;
            if (kind == Air) return cells[cell] != Air;
            if (cells[cell] != Air) return false;
            foreach (LanternSpirit spirit in Players())
            {
                Vector2 off = (Vector2)spirit.transform.position - Middle(cell);
                if (Mathf.Abs(off.x) < .9f && Mathf.Abs(off.y) < .9f) return false;
            }
            return true;
        }

        private IEnumerable<LanternSpirit> Players() => Net == null || !Net.IsClientStarted ? Enumerable.Empty<LanternSpirit>()
            : Net.ClientManager.Objects.Spawned.Values.Select(o => o != null ? o.GetComponent<LanternSpirit>() : null).Where(s => s != null);

        private void OnDigAsk(NetworkConnection from, DigAsk ask, Channel _)
        {
            if (ask.Cell < 0 || ask.Cell >= cells.Length) return;
            LanternSpirit who = Players().FirstOrDefault(spirit => spirit.Owner == from);
            if (who != null && Allowed(ask.Cell, ask.Kind, who.transform.position, Reach + HostSlack)) Put(ask.Cell, ask.Kind);
            // Yes or no, the answer is the true cell. Nobody else hears of a no.
            bool yes = cells[ask.Cell] == ask.Kind;
            if (yes) Tell(ask.Cell, ask.Kind, from, ask.Id);
            else Net.ServerManager.Broadcast(from, new DigSay { Cell = ask.Cell, Kind = cells[ask.Cell], Ask = ask.Id });
        }

        private void Tell(int cell, byte kind, NetworkConnection asker, uint ask)
        {
            foreach (var guest in guests)
                // A chunk not sent yet will carry the change itself.
                if (guest.Value.Sent.Contains(ChunkOf(cell)))
                    Net.ServerManager.Broadcast(guest.Key, new DigSay { Cell = cell, Kind = kind, Ask = guest.Key == asker ? ask : 0 });
        }

        private void OnSay(DigSay say, Channel _)
        {
            SaidCount++;
            if (!waiting.TryGetValue(say.Cell, out var mine)) { Put(say.Cell, say.Kind); return; }
            if (say.Ask != mine.id) { waiting[say.Cell] = (mine.id, say.Kind); return; }  // keep showing our own newer wish
            waiting.Remove(say.Cell);
            if (cells[say.Cell] != say.Kind) Refused++;
            Put(say.Cell, say.Kind);
        }

        // ---- the first sending

        private void OnWorldAsk(NetworkConnection from, WorldAsk ask, Channel _) =>
            guests[from] = new Sending { Left = Enumerable.Range(0, ChunkCount).ToList() };

        private void SendChunks()
        {
            foreach (NetworkConnection gone in guests.Keys.Where(k => !k.IsActive).ToArray()) guests.Remove(gone);
            foreach (var guest in guests)
            {
                Sending s = guest.Value;
                if (s.Left.Count == 0) continue;
                s.Budget = Mathf.Min(s.Budget + 32000f * Time.unscaledDeltaTime, 8000f);
                LanternSpirit who = Players().FirstOrDefault(spirit => spirit.Owner == guest.Key);
                if (who == null) continue;
                Vector2 at = who.transform.position;
                while (s.Budget > 0f && s.Left.Count > 0)
                {
                    int next = s.Left.OrderBy(c => ((new Vector2(c % cw + .5f, c / cw + .5f)) * C - at).sqrMagnitude).First();
                    s.Left.Remove(next); s.Sent.Add(next);
                    byte[] packed = Pack(next);
                    s.Budget -= packed.Length; BytesOfChunks += packed.Length;
                    Net.ServerManager.Broadcast(guest.Key, new ChunkSay { Chunk = next, Packed = packed });
                }
            }
        }

        private void OnChunk(ChunkSay say, Channel _)
        {
            Unpack(say.Chunk, say.Packed);
            arrived[say.Chunk] = true;
            dirty.Add(say.Chunk);
        }

        private byte[] Pack(int chunk)
        {
            var raw = new byte[C * C]; int i = 0;
            foreach (int cell in CellsOf(chunk)) raw[i++] = cells[cell];
            using var into = new MemoryStream();
            using (var zip = new DeflateStream(into, System.IO.Compression.CompressionLevel.Fastest, true)) zip.Write(raw, 0, i);
            return into.ToArray();
        }

        private void Unpack(int chunk, byte[] packed)
        {
            using var zip = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress);
            using var into = new MemoryStream(); zip.CopyTo(into);
            byte[] raw = into.ToArray(); int i = 0;
            foreach (int cell in CellsOf(chunk)) cells[cell] = raw[i++];
        }

        private IEnumerable<int> CellsOf(int chunk)
        {
            int left = chunk % cw * C, low = chunk / cw * C;
            for (int y = low; y < Mathf.Min(low + C, H); y++) for (int x = left; x < Mathf.Min(left + C, W); x++) yield return y * W + x;
        }

        // ---- saving

        public void Save(string path)
        {
            using (var file = new BinaryWriter(File.Create(path + ".new")))
            {
                file.Write(1); file.Write(W); file.Write(H);
                for (int c = 0; c < ChunkCount; c++) { byte[] p = Pack(c); file.Write(p.Length); file.Write(p); }
            }
            if (File.Exists(path)) File.Replace(path + ".new", path, path + ".bak"); else File.Move(path + ".new", path);
        }

        public void Load(string path)
        {
            using var file = new BinaryReader(File.OpenRead(path));
            if (file.ReadInt32() != 1 || file.ReadInt32() != W || file.ReadInt32() != H) throw new InvalidDataException(path);
            for (int c = 0; c < ChunkCount; c++) Unpack(c, file.ReadBytes(file.ReadInt32()));
            Array.Fill(arrived, true);
            foreach (int c in pieces.Keys) dirty.Add(c);
        }

        // ---- what Unity sees

        /// <summary>Chunks to keep solid round these places. Empty: round every player this side must move.</summary>
        public readonly List<Vector2> AlsoRound = new();

        private void Update()
        {
            if (Net != null && Net.IsServerStarted) SendChunks();
            if (own == null)
            {
                LanternSpirit mine = Players().FirstOrDefault(s => s.IsOwner);
                if (mine != null) { own = mine.GetComponent<LanternMovement>(); own.SolidMask = 1 << LayerNumber; own.WalksSlopes = Smooth; }
            }
            var places = new List<Vector2>(AlsoRound);
            foreach (LanternSpirit s in Players()) if (s.IsOwner || IsHost) places.Add(s.transform.position);
            foreach (Vector2 at in places)
                for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++)
                {
                    int x = Mathf.FloorToInt(at.x / C) + dx, y = Mathf.FloorToInt(at.y / C) + dy;
                    if (x < 0 || y < 0 || x >= cw || y >= ch) continue;
                    int c = y * cw + x;
                    if (arrived[c] && !pieces.ContainsKey(c)) dirty.Add(c);
                }
            Rebuild();
            if (own != null && !Here(own.Position) && !own.IsControlled) own.TakeControl(this);
        }

        bool IMovementControl.Step(ref Vector2 velocity, in MovementInput input, float deltaTime)
        {
            velocity = Vector2.zero;                     // the ground has not arrived yet
            return !Here(own.Position) || dirty.Count > 0;
        }

        public void Rebuild()
        {
            foreach (int c in dirty)
            {
                if (!arrived[c]) continue;
                var clock = Stopwatch.StartNew();
                Build(c);
                RebuildMs.Add(clock.Elapsed.TotalMilliseconds);
            }
            dirty.Clear();
        }

        private void Build(int c)
        {
            bool first = !pieces.TryGetValue(c, out Piece p);
            if (first)
            {
                p = pieces[c] = new Piece { Thing = new GameObject($"Chunk {c}") { layer = LayerNumber } };
                p.Thing.transform.SetParent(transform, false);
                p.Thing.AddComponent<Grid>();
                var body = p.Thing.AddComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Static;
                p.Map = p.Thing.AddComponent<Tilemap>();
                p.Thing.AddComponent<TilemapRenderer>().sortingOrder = -5;
                if (Way == ColliderWay.Shapes) p.Shapes = p.Thing.AddComponent<CustomCollider2D>();
                else
                {
                    p.Raw = p.Thing.AddComponent<TilemapCollider2D>(); p.Raw.compositeOperation = Collider2D.CompositeOperation.Merge;
                    p.Joined = p.Thing.AddComponent<CompositeCollider2D>(); p.Joined.geometryType = CompositeCollider2D.GeometryType.Polygons;
                    p.Joined.generationType = CompositeCollider2D.GenerationType.Manual;
                }
            }
            int left = c % cw * C, low = c / cw * C;
            foreach (int cell in CellsOf(c))
            {
                var at = new Vector3Int(cell % W, cell / W, 0);
                TileBase want = cells[cell] == Solid ? tile : null;
                if (p.Map.GetTile(at) != want) p.Map.SetTile(at, want);
            }
            if (Way == ColliderWay.Tiles) { p.Raw.ProcessTilemapChanges(); p.Joined.GenerateGeometry(); return; }

            var shapes = new PhysicsShapeGroup2D();
            var used = new bool[C, C]; int right = Mathf.Min(C, W - left), top = Mathf.Min(C, H - low);
            bool Full(int x, int y) => cells[(low + y) * W + left + x] == Solid && !used[x, y];
            for (int y = 0; y < top; y++) for (int x = 0; x < right; x++)
            {
                byte kind = cells[(low + y) * W + left + x];
                var corner = new Vector2(left + x, low + y);
                if (kind == SlopeRight) shapes.AddPolygon(new List<Vector2> { corner, corner + Vector2.right, corner + Vector2.one });
                if (kind == SlopeLeft) shapes.AddPolygon(new List<Vector2> { corner, corner + Vector2.right, corner + Vector2.up });
                if (!Full(x, y)) continue;
                int w = 1, h = 1;
                while (x + w < right && Full(x + w, y)) w++;
                bool more = true;
                while (more && y + h < top) { for (int i = 0; i < w && more; i++) more = Full(x + i, y + h); if (more) h++; }
                for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) used[x + i, y + j] = true;
                shapes.AddBox(corner + new Vector2(w, h) / 2f, new Vector2(w, h));
            }
            p.Shapes.SetCustomShapes(shapes);
        }

        private void OnDestroy()
        {
            foreach (CellTarget target in targets.Values) if (target != null) Destroy(target.gameObject);
            if (Net == null) return;
            Net.ServerManager.UnregisterBroadcast<WorldAsk>(OnWorldAsk);
            Net.ServerManager.UnregisterBroadcast<DigAsk>(OnDigAsk);
            Net.ClientManager.UnregisterBroadcast<ChunkSay>(OnChunk);
            Net.ClientManager.UnregisterBroadcast<DigSay>(OnSay);
        }

        // ---- the thread

        private readonly Dictionary<int, CellTarget> targets = new();

        /// <summary>The underside of a Block, made when somebody asks for it. The same number on every PC.</summary>
        public CellTarget Target(int cell)
        {
            if (targets.TryGetValue(cell, out CellTarget old)) return old;
            var target = new GameObject($"Block {cell}").AddComponent<CellTarget>();
            target.transform.position = Middle(cell) + new Vector2(0f, -.52f);
            target.World = this; target.CellNumber = cell; target.Number = CellTarget.First + cell;
            return targets[cell] = target;
        }
    }

    public sealed class CellTarget : TetherTarget
    {
        public const int First = 100000;
        public DigWorld World;
        public int CellNumber;
        public override bool CanTether => base.CanTether && World != null && World.Kind(CellNumber) == DigWorld.Solid;
        public override bool IsFor(NetworkManager side) => World != null && World.Net == side;
    }
}
