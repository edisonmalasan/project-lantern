using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Every number you can tune for the Tether. Distances are in world units (the Lantern Spirit is
    /// 0.8 units tall), times in seconds. Edit the Tether asset, not this file.
    /// </summary>
    [CreateAssetMenu(menuName = "Lantern/Tether Settings", fileName = "Tether")]
    public sealed class TetherSettings : ScriptableObject
    {
        [Header("Reach and aim")]
        [Tooltip("How far away something can be and still be attached to. 5.6 is seven player heights.")]
        [Min(1f)] public float reach = 6f;
        [Tooltip("Help when aiming with the mouse or right stick: a target this many degrees or less " +
                 "from where you point can be chosen.")]
        [Range(1f, 180f)] public float aimHelpDegrees = 40f;
        [Tooltip("The same help when you only hold a movement direction, or nothing (up and forward). " +
                 "Wider, because that aim is rough.")]
        [Range(1f, 180f)] public float looseAimDegrees = 80f;
        [Tooltip("When two targets are near your aim, how much the closer one is preferred. " +
                 "0 only looks at the aim.")]
        [Min(0f)] public float nearnessWeight = 0.5f;
        [Tooltip("You can press this long before a target comes into reach and still attach, " +
                 "as long as you keep holding.")]
        [Min(0f)] public float pressEarlyTime = 0.15f;

        [Header("Swinging")]
        [Tooltip("Gravity while swinging. Higher makes swings quicker and heavier.")]
        [Min(1f)] public float swingGravity = 50f;
        [Tooltip("How hard holding left or right pushes the swing. Speed gained per second. Pushing stops " +
                 "adding once a swing can reach level with the target, so you cannot loop over the top.")]
        [Min(0f)] public float swingPush = 22f;
        [Tooltip("How quickly a swing dies down by itself. 0 swings for ever; 1 is very sticky.")]
        [Range(0f, 2f)] public float swingDrag = 0.1f;
        [Tooltip("When the Tether pulls tight while you are moving, how much of your speed turns into " +
                 "swing speed. 1 keeps the most; 0 keeps only the part already going round.")]
        [Range(0f, 1f)] public float speedKeptWhenCaught = 1f;
        [Tooltip("The shortest Tether. Attaching closer than this leaves it slack.")]
        [Min(0.1f)] public float minLength = 1.5f;
        [Tooltip("The Tether lets go by itself if stretched past its reach times this.")]
        [Min(1f)] public float breakStretch = 1.5f;

        [Header("Speed and letting go")]
        [Tooltip("The fastest you can go while swinging, and the most letting go carries on. Falling afterwards is ordinary falling.")]
        [Min(1f)] public float maxSpeed = 22f;
        [Tooltip("Upward speed added when you press jump to leave a swing.")]
        [Min(0f)] public float releaseJumpSpeed = 13f;
        [Tooltip("After letting go, how much sideways speed you lose per second while still in the air. " +
                 "Normal air slowing is far stronger and would stop the swing at once.")]
        [Min(0f)] public float releaseAirDrag = 6f;

        [Header("Line")]
        [Tooltip("How thick the thread of light is drawn.")]
        [Min(0.01f)] public float lineWidth = 0.1f;
        [Tooltip("The colour of the thread of light.")]
        public Color lineColor = new Color(0.65f, 0.95f, 1f, 0.95f);

        [Header("Swinging from a friend")]
        [Tooltip("How softly the point you swing from follows your friend. Higher is smoother but trails " +
                 "further behind them. Raise it if being towed looks jerky.")]
        [Range(0.01f, 0.3f)] public float friendSmoothing = 0.06f;
        [Tooltip("The most a friend's thread can change your speed, per second. Higher feels stiffer; " +
                 "lower feels like rubber. What it cannot do at once stretches the thread.")]
        [Min(1f)] public float friendPullLimit = 250f;
        [Tooltip("How fast a stretched thread draws you back to its length, in units per second.")]
        [Min(0f)] public float friendCatchUp = 6f;
        [Tooltip("With the mouse or right stick, point this many degrees or less from a friend and they are " +
                 "chosen, even when a hook is nearer. 0 treats friends like hooks.")]
        [Range(0f, 45f)] public float friendPointDegrees = 10f;

        [Header("Pulling a friend")]
        [Tooltip("Let go of the Tether button sooner than this and it is a tap, which pulls your friend to you.")]
        [Min(0.05f)] public float tapTime = 0.18f;
        [Tooltip("How fast a pulled friend flies, in units per second.")]
        [Min(1f)] public float pullSpeed = 18f;
        [Tooltip("The longest a pull lasts.")]
        [Min(0.05f)] public float pullTime = 0.5f;
        [Tooltip("The pull ends this close to the player who tapped.")]
        [Min(0.1f)] public float pullStop = 1.2f;
        [Tooltip("The most speed a friend keeps when the pull ends.")]
        [Min(0f)] public float pullEndSpeed = 8f;
        [Tooltip("A pull aims this far above the player who tapped, so the friend clears the ledge they stand on.")]
        [Min(0f)] public float pullAimHeight = 0.5f;
        [Tooltip("After a Tether to a friend ends, or a pull, nobody can attach to them or pull them for this long.")]
        [Min(0f)] public float reattachDelay = 0.5f;

        [Header("Passing Light")]
        [Tooltip("The most Light moved to a friend by holding heal while your Tether is on them.")]
        [Min(1)] public int lightPassAmount = 3;
        [Tooltip("How long heal has to be held, with the thread unbroken, before the Light moves.")]
        [Min(0.05f)] public float lightPassSeconds = 0.8f;
        [Tooltip("The colour of the thread while Light is on its way.")]
        public Color lightPassColor = new Color(1f, 0.8f, 0.2f, 0.95f);
        [Tooltip("How thick the thread is drawn while Light is on its way, so colour is not the only sign.")]
        [Min(0.01f)] public float lightPassWidth = 0.22f;

        [Header("Sound")]
        [Tooltip("How loud the chime is that you hear when a friend's Tether takes hold of you.")]
        [Range(0f, 1f)] public float attachSoundVolume = 0.5f;
    }
}
