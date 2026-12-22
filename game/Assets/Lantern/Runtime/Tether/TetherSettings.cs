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
    }
}
