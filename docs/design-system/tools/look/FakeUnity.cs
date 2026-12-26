// A very small stand-in for the parts of Unity that the drawing classes use, so that look.mjs can show what the game's
// own code draws without starting Unity. It is not part of the game and knows only two dimensions.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace UnityEngine
{
    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
        public static Vector2 zero => new(0, 0); public static Vector2 one => new(1, 1); public static Vector2 up => new(0, 1);
        public static Vector2 down => new(0, -1); public static Vector2 left => new(-1, 0); public static Vector2 right => new(1, 0);
        public float magnitude => MathF.Sqrt(x * x + y * y); public float sqrMagnitude => x * x + y * y;
        public Vector2 normalized => magnitude > 1e-5f ? this / magnitude : zero;
        public static float Distance(Vector2 a, Vector2 b) => (a - b).magnitude;
        public static Vector2 Lerp(Vector2 a, Vector2 b, float t) => a + (b - a) * Mathf.Clamp01(t);
        public static Vector2 Max(Vector2 a, Vector2 b) => new(Math.Max(a.x, b.x), Math.Max(a.y, b.y));
        public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.x + b.x, a.y + b.y);
        public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);
        public static Vector2 operator -(Vector2 a) => new(-a.x, -a.y);
        public static Vector2 operator *(Vector2 a, float k) => new(a.x * k, a.y * k);
        public static Vector2 operator *(float k, Vector2 a) => a * k;
        public static Vector2 operator /(Vector2 a, float k) => new(a.x / k, a.y / k);
        public static Vector2 operator /(Vector2 a, Vector2 b) => new(a.x / b.x, a.y / b.y);
        public static implicit operator Vector3(Vector2 v) => new(v.x, v.y, 0);
        public static implicit operator Vector2(Vector3 v) => new(v.x, v.y);
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z = 0) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 zero => new(0, 0); public static Vector3 one => new(1, 1, 1); public static Vector3 up => new(0, 1);
        public static Vector3 right => new(1, 0); public static Vector3 back => new(0, 0, -1);
        public float magnitude => MathF.Sqrt(x * x + y * y + z * z);
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * Mathf.Clamp01(t);
        public static float Distance(Vector3 a, Vector3 b) => (a - b).magnitude;
        public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
        public static Vector3 operator -(Vector3 a) => new(-a.x, -a.y, -a.z);
        public static Vector3 operator *(Vector3 a, float k) => new(a.x * k, a.y * k, a.z * k);
        public static Vector3 operator *(float k, Vector3 a) => a * k;
        public static Vector3 operator /(Vector3 a, float k) => new(a.x / k, a.y / k, a.z / k);
    }

    public struct Vector4 { public float x, y, z, w; public Vector4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } }

    /// <summary>Only a turn in the picture.</summary>
    public struct Quaternion
    {
        public float Degrees;
        public static Quaternion identity => default;
        public Vector3 eulerAngles => new(0, 0, Degrees);
        public static Quaternion Euler(float x, float y, float z) => new() { Degrees = z };
        public static Quaternion operator *(Quaternion a, Quaternion b) => new() { Degrees = a.Degrees + b.Degrees };
        public static Vector3 operator *(Quaternion q, Vector3 v) { var (s, c) = MathF.SinCos(q.Degrees * Mathf.Deg2Rad); return new(c * v.x - s * v.y, s * v.x + c * v.y, v.z); }
    }

    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a = 1) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static Color white => new(1, 1, 1); public static Color clear => new(0, 0, 0, 0); public static Color black => new(0, 0, 0);
        public static Color Lerp(Color p, Color q, float t) { t = Mathf.Clamp01(t); return new(p.r + (q.r - p.r) * t, p.g + (q.g - p.g) * t, p.b + (q.b - p.b) * t, p.a + (q.a - p.a) * t); }
    }

    public struct Color32
    {
        public byte r, g, b, a;
        public Color32(byte r, byte g, byte b, byte a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static implicit operator Color32(Color c) => new((byte)MathF.Round(c.r * 255), (byte)MathF.Round(c.g * 255), (byte)MathF.Round(c.b * 255), (byte)MathF.Round(c.a * 255));
        public static implicit operator Color(Color32 c) => new(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);
    }

    public struct Rect { public float x, y, width, height; public Rect(float x, float y, float width, float height) { this.x = x; this.y = y; this.width = width; this.height = height; } public float yMax => y + height; public Vector2 center => new(x + width / 2, y + height / 2); }

    public struct Bounds
    {
        public Vector3 center, extents;
        public Bounds(Vector3 center, Vector3 size) { this.center = center; extents = size * 0.5f; }
        public Vector3 size => extents * 2; public Vector3 min => center - extents; public Vector3 max => center + extents;
        public void Encapsulate(Bounds o)
        {
            Vector3 low = new(Math.Min(min.x, o.min.x), Math.Min(min.y, o.min.y)), high = new(Math.Max(max.x, o.max.x), Math.Max(max.y, o.max.y));
            center = (low + high) * 0.5f; extents = (high - low) * 0.5f;
        }
    }

    public static class Mathf
    {
        public const float PI = MathF.PI, Deg2Rad = MathF.PI / 180, Rad2Deg = 180 / MathF.PI, Infinity = float.PositiveInfinity;
        public static float Sin(float v) => MathF.Sin(v); public static float Cos(float v) => MathF.Cos(v); public static float Atan2(float y, float x) => MathF.Atan2(y, x);
        public static float Sqrt(float v) => MathF.Sqrt(v); public static float Exp(float v) => MathF.Exp(v); public static float Abs(float v) => MathF.Abs(v);
        public static float Max(float a, float b) => Math.Max(a, b); public static float Min(float a, float b) => Math.Min(a, b); public static int Max(int a, int b) => Math.Max(a, b); public static int Min(int a, int b) => Math.Min(a, b);
        public static float Clamp(float v, float a, float b) => Math.Min(b, Math.Max(a, v)); public static int Clamp(int v, int a, int b) => Math.Min(b, Math.Max(a, v)); public static float Clamp01(float v) => Clamp(v, 0, 1);
        public static float Sign(float v) => v >= 0 ? 1 : -1; public static float Floor(float v) => MathF.Floor(v); public static int CeilToInt(float v) => (int)MathF.Ceiling(v); public static int RoundToInt(float v) => (int)MathF.Round(v); public static int FloorToInt(float v) => (int)MathF.Floor(v);
        public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t); public static float InverseLerp(float a, float b, float v) => a == b ? 0 : Clamp01((v - a) / (b - a));
        public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); t = t * t * (3 - 2 * t); return a + (b - a) * t; }
        public static float MoveTowards(float a, float b, float d) => Abs(b - a) <= d ? b : a + Sign(b - a) * d;
        public static float Repeat(float v, float length) => v - MathF.Floor(v / length) * length;
        public static float DeltaAngle(float a, float b) { float d = Repeat(b - a, 360); return d > 180 ? d - 360 : d; }
        public static float GammaToLinearSpace(float v) => v <= 0.04045f ? v / 12.92f : MathF.Pow((v + 0.055f) / 1.055f, 2.4f);
    }

    public static class Time { public static float time, deltaTime = 1 / 60f, unscaledTime, unscaledDeltaTime = 1 / 60f; public static double realtimeSinceStartupAsDouble => time; }

    public class Object
    {
        public string name;
        public static void Destroy(object thing, float after = 0) { }
        public static T Instantiate<T>(T thing) => thing;
    }

    public class ScriptableObject : Object { }
    public class Texture2D : Object
    {
        public static Texture2D whiteTexture = new(); public int width, height;
        public Texture2D() { }
        public Texture2D(int width, int height) { this.width = width; this.height = height; }
        public void SetPixels32(Color32[] all) { }
        public void Apply() { }
    }
    public static class Debug { public static void LogError(string text) => Console.WriteLine("Error: " + text); }
    public class TextAsset : Object { public string text; }
    public class Shader : Object { }
    public class Material : Object { public float Flash; public Material(Shader shader) { } public Material(Material same) { } public void SetFloat(string what, float value) { if (what == "_Flash") Flash = value; } }
    public class AudioClip : Object { }
    public enum SpriteMeshType { FullRect }

    public class Sprite : Object
    {
        public Texture2D texture; public Rect rect; public Vector2 pivot; public float ppu;
        public Bounds bounds => new(new Vector3((0.5f - pivot.x) * rect.width / ppu, (0.5f - pivot.y) * rect.height / ppu), new Vector3(rect.width / ppu, rect.height / ppu));
        public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float ppu, uint extrude = 0, SpriteMeshType mesh = 0) => new() { texture = texture, rect = rect, pivot = pivot, ppu = ppu };
    }

    public static class Resources
    {
        public static string Folder;
        public static T Load<T>(string path) where T : Object
        {
            object made = typeof(T) == typeof(TextAsset) ? new TextAsset { name = path, text = System.IO.File.ReadAllText($"{Folder}/{path}.json") }
                : typeof(T) == typeof(Texture2D) ? Picture(path) : Activator.CreateInstance<T>();
            return (T)made;
        }

        // A PNG file says its size in its first bytes.
        private static Texture2D Picture(string path)
        {
            byte[] start = new byte[24];
            using (var file = System.IO.File.OpenRead($"{Folder}/{path}.png")) file.Read(start, 0, 24);
            int Number(int at) => start[at] << 24 | start[at + 1] << 16 | start[at + 2] << 8 | start[at + 3];
            return new Texture2D(Number(16), Number(20)) { name = path };
        }
    }

    public static class JsonUtility
    {
        private static readonly System.Text.Json.JsonSerializerOptions Fields = new() { IncludeFields = true };
        public static T FromJson<T>(string text) => System.Text.Json.JsonSerializer.Deserialize<T>(text, Fields);
    }

    public class Component : Object
    {
        public GameObject gameObject;
        public Transform transform => gameObject.transform;
        public bool TryGetComponent<T>(out T found) => gameObject.TryGetComponent(out found);
        public T GetComponent<T>() => gameObject.GetComponent<T>();
        public T GetComponentInParent<T>() { for (Transform t = transform; t != null; t = t.parent) if (t.TryGetComponent(out T found)) return found; return default; }
        public T[] GetComponentsInChildren<T>(bool all = false) => transform.All().SelectMany(t => t.gameObject.Parts.OfType<T>()).ToArray();
        public T GetComponentInChildren<T>() => GetComponentsInChildren<T>().FirstOrDefault();
    }

    public class Behaviour : Component { public bool enabled = true; public bool isActiveAndEnabled => enabled; }
    public class MonoBehaviour : Behaviour { }

    public sealed class GameObject : Object
    {
        public static readonly List<GameObject> Everything = new();
        public readonly List<Component> Parts = new();
        public readonly Transform transform;
        public bool activeSelf = true;
        public GameObject(string name = "") { this.name = name; transform = new Transform { gameObject = this, name = name }; Parts.Add(transform); Everything.Add(this); }
        public void SetActive(bool on) => activeSelf = on;
        public bool IsSeen { get { for (Transform t = transform; t != null; t = t.parent) if (!t.gameObject.activeSelf) return false; return true; } }
        public bool TryGetComponent<T>(out T found) { foreach (Component part in Parts) if (part is T right) { found = right; return true; } found = default; return false; }
        public T GetComponent<T>() => TryGetComponent(out T found) ? found : default;
        public T AddComponent<T>() where T : Component, new()
        {
            var part = new T { gameObject = this, name = name };
            Parts.Add(part);
            Call(part, "Awake");
            return part;
        }

        public static void Call(object part, string method) =>
            part.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(part, null);
    }

    public sealed class Transform : Component
    {
        private readonly List<Transform> children = new();
        public Transform parent { get; private set; }
        public Vector3 localPosition; public Quaternion localRotation; public Vector3 localScale = Vector3.one;

        public IEnumerable<Transform> All() { yield return this; foreach (Transform child in children) foreach (Transform t in child.All()) yield return t; }
        public void SetParent(Transform to, bool stay) { parent?.children.Remove(this); parent = to; to?.children.Add(this); }
        public bool IsChildOf(Transform other) { for (Transform t = this; t != null; t = t.parent) if (t == other) return true; return false; }
        public Transform Find(string path) { Transform at = this; foreach (string step in path.Split('/')) { at = at.children.FirstOrDefault(c => c.name == step); if (at == null) return null; } return at; }
        public void SetLocalPositionAndRotation(Vector3 at, Quaternion turn) { localPosition = at; localRotation = turn; }
        public void SetPositionAndRotation(Vector3 at, Quaternion turn) { position = at; rotation = turn; }

        /// <summary>a, b, c, d, e, f: x' = a x + c y + e, y' = b x + d y + f.</summary>
        public float[] Matrix()
        {
            var (s, c) = MathF.SinCos(localRotation.Degrees * Mathf.Deg2Rad);
            float[] m = { c * localScale.x, s * localScale.x, -s * localScale.y, c * localScale.y, localPosition.x, localPosition.y };
            if (parent == null) return m;
            float[] p = parent.Matrix();
            return new[] { p[0] * m[0] + p[2] * m[1], p[1] * m[0] + p[3] * m[1], p[0] * m[2] + p[2] * m[3], p[1] * m[2] + p[3] * m[3], p[0] * m[4] + p[2] * m[5] + p[4], p[1] * m[4] + p[3] * m[5] + p[5] };
        }

        public Vector3 TransformPoint(float x, float y, float z) { float[] m = Matrix(); return new(m[0] * x + m[2] * y + m[4], m[1] * x + m[3] * y + m[5]); }
        public Vector3 TransformPoint(Vector3 v) => TransformPoint(v.x, v.y, 0);
        public Vector3 InverseTransformPoint(Vector3 v) { float[] m = Matrix(); float k = m[0] * m[3] - m[1] * m[2], x = v.x - m[4], y = v.y - m[5]; return new((m[3] * x - m[2] * y) / k, (m[0] * y - m[1] * x) / k); }
        public Vector3 position { get => TransformPoint(0, 0, 0); set => localPosition = parent == null ? value : parent.InverseTransformPoint(value); }
        public Quaternion rotation { get => parent == null ? localRotation : parent.rotation * localRotation; set => localRotation = Quaternion.Euler(0, 0, value.Degrees - (parent == null ? 0 : parent.rotation.Degrees)); }
        public Vector3 eulerAngles => rotation.eulerAngles;
        public Vector3 lossyScale { get { float[] m = Matrix(); var (s, c) = MathF.SinCos(rotation.Degrees * Mathf.Deg2Rad); return new(c * m[0] + s * m[1], -s * m[2] + c * m[3], 1); } }
    }

    public class Renderer : Component { public bool enabled = true, forceRenderingOff; public int sortingOrder, sortingLayerID; public Material sharedMaterial; }
    public sealed class SpriteRenderer : Renderer { public Sprite sprite; public Color color = Color.white; public bool flipX, flipY; }
    public sealed class LineRenderer : Renderer
    {
        private readonly Vector3[] places = new Vector3[2];
        public float widthMultiplier = 0.1f; public Color startColor = new(0.65f, 0.95f, 1f, 0.95f);
        public void SetPosition(int i, Vector3 at) => places[i] = at;
        public Vector3 GetPosition(int i) => places[i];
    }
    public class Collider2D : Component { public bool enabled = true; }
    public sealed class BoxCollider2D : Collider2D { public Vector2 size = Vector2.one; }
    public struct RaycastHit2D { public Collider2D collider; public float distance; }
    /// <summary>The scenes have no rock: nothing is ever met.</summary>
    public static class Physics2D
    {
        public static Collider2D OverlapBox(Vector2 at, Vector2 size, float turn, int mask) => null;
        public static Collider2D OverlapPoint(Vector2 at, int mask) => null;
        public static RaycastHit2D Raycast(Vector2 from, Vector2 way, float far, int mask) => default;
    }
    public static class LayerMask { public static int GetMask(string name) => 1; public static int NameToLayer(string name) => 6; }
    public sealed class AudioSource : Behaviour { public void PlayOneShot(AudioClip clip, float volume) { } }
    public sealed class Camera : Behaviour { public static Camera main; public float orthographicSize = 7, aspect = 16 / 9f; }

    public enum RuntimeInitializeLoadType { SubsystemRegistration }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class Ignored : Attribute { public Ignored(params object[] any) { } }
    public sealed class RuntimeInitializeOnLoadMethodAttribute : Ignored { public RuntimeInitializeOnLoadMethodAttribute(object any) { } }
    public sealed class RequireComponentAttribute : Ignored { public RequireComponentAttribute(Type a) { } public RequireComponentAttribute(Type a, Type b) { } }
    public sealed class DefaultExecutionOrderAttribute : Attribute { public readonly int Order; public DefaultExecutionOrderAttribute(int order) => Order = order; }
    public sealed class SerializeFieldAttribute : Attribute { }
    public sealed class HeaderAttribute : Attribute { public HeaderAttribute(string text) { } }
    public sealed class TooltipAttribute : Attribute { public TooltipAttribute(string text) { } }
    public sealed class MinAttribute : Attribute { public MinAttribute(float least) { } }
    public sealed class RangeAttribute : Attribute { public RangeAttribute(float least, float most) { } }
    public sealed class CreateAssetMenuAttribute : Attribute { public string menuName, fileName; }
}

namespace UnityEngine.Rendering { public sealed class SortingGroup : UnityEngine.Component { public int sortingOrder; } }
