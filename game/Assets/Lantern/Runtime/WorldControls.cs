using System;
using System.Collections.Generic;
using Lantern.Rules;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lantern
{
    /// <summary>The owning player's hand, eight places and automatic pickups. S1 binds one per playing session.</summary>
    public sealed class WorldControls : MonoBehaviour
    {
        private WorldSession session;
        private WorldGuest me;
        private LanternSpirit owner;
        private IReadOnlyDictionary<int, LanternSpirit> players;
        private readonly List<Body> others = new();
        private readonly Dictionary<ItemKind, int> collecting = new();
        private readonly List<ItemKind> finished = new();
        private DeviceInput walk;
        private TetherDeviceInput thread;
        private LanternTether tether;
        private WorldButtons buttons;
        private WorldBarView bar;
        private WorldAimView aim;
        private PickingUp picking;

        public WorldHand Hand { get; private set; }
        public event Action<Refusal> Refused;
        public event Action<ItemKind, int> PickedUp;

        public void Bind(WorldSession session, LanternSpirit owner, IReadOnlyDictionary<int, LanternSpirit> players)
        {
            Release();
            this.session = session;
            this.owner = owner;
            this.players = players;
            me = session.Me;
            Hand = new WorldHand(me, session.Character);
            picking = new PickingUp(me, session.Character);
            walk = owner.Movement.InputSource as DeviceInput;
            tether = owner.GetComponent<LanternTether>();
            thread = tether.InputSource as TetherDeviceInput;
            tether.WorldThreadStepped += ThreadStepped;
            if (walk != null)
                walk.InWorld = true;
            if (thread != null)
                thread.InWorld = true;
            buttons = new WorldButtons(InputSystem.actions);
            bar = new WorldBarView(Hand, session.Character.Bag);
            aim = new WorldAimView();
            me.HostRefused += Say;
            bar.Show(buttons.Device, Stands(me.Player));
        }

        private void Update()
        {
            if (me == null)
                return;
            if (owner == null || session.State != WorldSessionState.Playing || session.Me != me)
            {
                Release();
                return;
            }

            var time = owner.TimeManager;
            double now = time.TicksToTime(time.Tick);
            me.StepHands(now);
            Body body = owner.Movement.WorldBody;
            others.Clear();
            foreach (var friend in players)
                if (friend.Key != me.Player && friend.Value != null && Stands(friend.Key))
                    others.Add(friend.Value.Movement.WorldBody);

            HandInput input = buttons.Read();
            bool standing = Stands(me.Player);
            Refusal local = Hand.Step(Time.deltaTime, standing ? input : default, body, others, now);
            if (local != Refusal.None)
                Explain(local, Hand.Target);
            foreach (var player in players)
                ShowHand(player.Key, player.Value, player.Key == me.Player ? Hand.Picture : me.HandOf(player.Key));
            aim.Show(Hand.Target, Hand.Second, Hand.Why);
            PickUp(body);
            bar.Show(buttons.Device, standing);
        }

        private bool Stands(int player) => me.Lives.TryGetValue(player, out LifeNow life) && life.State == LifeState.Stands;

        private void ShowHand(int player, LanternSpirit spirit, HandPicture hand)
        {
            if (!(hand.Target is Spot target) || hand.Duration <= 0 && hand.Push == null
                || spirit == null || !Stands(player) || !spirit.TryGetComponent(out SpiritFigure figure))
                return;
            string tool = null;
            if (hand.Duration > 0)
            {
                Tool kind = hand.Action == WorldHand.Deed.Cut ? Tool.Axe : Tool.Pick;
                Thing worn;
                if (player == me.Player)
                    worn = session.Character.Bag.Worn(kind);
                else
                    me.WornBy(player).TryGetValue(WearPlace.Of(kind), out worn);
                tool = kind == Tool.Axe
                    ? (worn?.Kind == ItemKind.SnipperAxe ? "hand-snipper-axe" : "hand-axe")
                    : (worn?.Kind == ItemKind.BellPick ? "hand-bell-pick" : "hand-scrap-pick");
            }
            figure.UseHand(new Vector2(target.X + 0.5f, target.Y + 0.5f), tool, hand.Duration, hand.Progress);
        }

        // On the Host a pickup may be answered before Step returns. On a Guest keep the old count
        // until the answer, and show only what reached this bag, even in a race for the same thing.
        private void PickUp(Body body)
        {
            Bag bag = session.Character.Bag;
            foreach (var entry in me.Loose)
            {
                ItemKind kind = entry.Value.Stack.Kind;
                if (body.Reaches(entry.Value.Spot) && !collecting.ContainsKey(kind))
                    collecting.Add(kind, bag.CountOf(kind));
            }
            Say(picking.Step(Time.deltaTime, body));
            finished.Clear();
            foreach (var pair in collecting)
            {
                int count = bag.CountOf(pair.Key) - pair.Value;
                if (count > 0)
                {
                    bar.Found(pair.Key, count);
                    PickedUp?.Invoke(pair.Key, count);
                }
                else if (OnTheWay(pair.Key))
                    continue;
                finished.Add(pair.Key);
            }
            foreach (ItemKind kind in finished)
                collecting.Remove(kind);
        }

        private bool OnTheWay(ItemKind kind)
        {
            foreach (var entry in me.Loose)
                if (entry.Value.Stack.Kind == kind && me.IsPickingUp(entry.Key))
                    return true;
            return false;
        }

        private void ThreadStepped(ThreadStep step, ThreadRefusal why)
        {
            // WorldSound hears this same event directly.
            if (step.Event == ThreadEvent.Refused && UiText.ThreadReason(why) is string key)
                bar.Say(key);
        }

        private void Say(Refusal why) => Explain(why, null);

        private void Explain(Refusal why, Spot? localTarget)
        {
            string key = UiText.Reason(why, me, localTarget);
            if (key == null)
                return;
            int? power = null;
            if (why == Refusal.PickTooWeak && localTarget is Spot at && me.World.Contains(at)
                && me.Ground?.IsUnknown(at) != true && me.World[at].Kind != BlockKind.None)
            {
                power = Digging.HardnessOf(me.World[at].Kind);
                if (power.HasValue)
                    key = "refuse.pick_too_weak";
            }
            bar.Say(key, power);
            Refused?.Invoke(why);
        }

        private void OnDestroy() => Release();

        private void Release()
        {
            if (me == null)
                return;
            me.HostRefused -= Say;
            if (tether != null)
                tether.WorldThreadStepped -= ThreadStepped;
            if (walk != null)
                walk.InWorld = false;
            if (thread != null)
                thread.InWorld = false;
            buttons.Dispose();
            bar.Dispose();
            aim.Dispose();
            collecting.Clear();
            me = null;
            Hand = null;
        }
    }

    // Keep the room's Player map intact. Short taps survive until the hand reads them.
    internal sealed class WorldButtons : IDisposable
    {
        // Remove shared controls before the Input System chooses between equally strong presses.
        // Only the copies are ours. Their readers still obey the pause menu's Player map.
        internal static InputAction Without(InputAction original, string path)
        {
            InputAction copy = original.Clone();
            for (int i = 0; i < copy.bindings.Count; i++)
                if (copy.bindings[i].effectivePath == path)
                    copy.ApplyBindingOverride(i, string.Empty);
            copy.Enable();
            return copy;
        }

        private readonly InputAction aim, use;
        private readonly LastDevice device = new();
        internal DeviceKind Device => device.Kind;
        private readonly List<InputAction> owned = new();
        private HandInput pending;
        private bool mouseAim = true, waitForRelease;
        private Vector2? lastMouse;

        public WorldButtons(InputActionAsset actions)
        {
            aim = actions.FindActionMap("Player", true).FindAction("Aim", true);
            device.Listen();
            use = new InputAction(Prompt.WorldUse.Action, InputActionType.Button, Prompt.WorldUse.KeyboardPath);
            use.AddBinding("<Keyboard>/h");
            use.AddBinding(Prompt.WorldUse.ControllerPath);
            use.canceled += _ => waitForRelease = false;
            use.performed += context =>
            {
                // Pause can end between this event and Read, even in the same frame.
                waitForRelease = !aim.enabled || PauseMenu.IsCovering;
                pending.Use = !waitForRelease;
                if (!waitForRelease)
                {
                    device.Use(context.control.device);
                    mouseAim = !(context.control.device is Gamepad);
                }
            };
            owned.Add(use);
            use.Enable();
            Listen(new InputAction("Swap", InputActionType.Button, "<Keyboard>/q"), _ => pending.Swap = true);
            Listen(new InputAction("Swap on tap", InputActionType.Button, "<Gamepad>/leftShoulder", "tap"), _ => pending.Swap = true);
            Listen(new InputAction("Previous place", InputActionType.Button, "<Gamepad>/dpad/left"), _ => pending.Turn--);
            Listen(new InputAction("Next place", InputActionType.Button, "<Gamepad>/dpad/right"), _ => pending.Turn++);
            Listen(new InputAction("Wheel", InputActionType.Value, "<Mouse>/scroll/y"),
                context => pending.Turn -= Math.Sign(context.ReadValue<float>()));
            for (int i = 0; i < Bag.QuickPlaces; i++)
            {
                int place = i;
                Listen(new InputAction($"Place {i + 1}", InputActionType.Button, $"<Keyboard>/{i + 1}"),
                    _ => pending.Choose = place);
            }
        }

        private void Listen(InputAction action, Action<InputAction.CallbackContext> pressed)
        {
            action.performed += context =>
            {
                if (aim.enabled && !PauseMenu.IsCovering)
                {
                    device.Use(context.control.device);
                    pressed(context);
                }
            };
            owned.Add(action);
            action.Enable();
        }

        public HandInput Read()
        {
            HandInput input = pending;
            pending = default;
            if (!aim.enabled || PauseMenu.IsCovering)
            {
                waitForRelease = use.IsPressed();
                return default;
            }

            input.Use = !waitForRelease && (input.Use || use.IsPressed());
            Vector2 stick = aim.ReadValue<Vector2>();
            Vector2? mouse = Mouse.current?.position.ReadValue();
            if (mouse.HasValue && lastMouse.HasValue && (mouse.Value - lastMouse.Value).magnitude > 3f)
            {
                device.Use(Mouse.current);
                mouseAim = true;
            }
            lastMouse = mouse;
            if (stick.magnitude > 0.3f)
            {
                mouseAim = false;
                input.Stick = (stick.x, stick.y);
            }
            else if (mouseAim && mouse.HasValue && Camera.main != null)
            {
                Vector2 point = Camera.main.ScreenToWorldPoint(mouse.Value);
                input.Pointer = (point.x, point.y);
            }
            return input;
        }

        public void Dispose()
        {
            device.Stop();
            foreach (InputAction action in owned)
                action.Dispose();
        }
    }
}
