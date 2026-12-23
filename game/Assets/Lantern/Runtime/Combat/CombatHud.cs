using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Everything drawn over the fight on this PC: every player's health and Light in the top left corner, this
    /// player's own first and largest, the boss bar, one line of help, and the words after a loss. It is added to the owning player's own Lantern Spirit.
    /// It only reads the game and changes nothing in it. The parts are in Runtime/Hud.
    /// </summary>
    public sealed class CombatHud : MonoBehaviour
    {
        // From the edges of a screen of 1920 by 1080, and between two displays.
        private const float Edge = 48f, Gap = 24f;

        private readonly List<PlayerDisplay> displays = new();
        private FightFacts facts;
        private Canvas layer;
        private BossBar bossBar;
        private PromptChooser chooser;
        private PromptLine promptLine;
        private readonly LastDevice device = new();
        private LossLine lossLine;
        private BellBoss heard;
        private LanternMovement movement;

        /// <summary>Hidden while the pause menu is open.</summary>
        public bool IsShown => !PauseMenu.IsCovering;

        /// <summary>Whether anything is on the screen at this moment.</summary>
        internal bool IsDrawn => layer != null && layer.isActiveAndEnabled;

        /// <summary>The layer all of it is on.</summary>
        internal Canvas Layer => layer;

        /// <summary>The displays in use, this PC's own player first.</summary>
        internal IEnumerable<PlayerDisplay> Displays => displays.Where(display => display.IsShown);

        internal BossBar BossBar => bossBar;
        internal LossLine LossLine => lossLine;
        internal PromptLine PromptLine => promptLine;
        internal PromptChooser Prompts => chooser;
        internal LastDevice Device => device;

        /// <summary>What the displays say, one line for each player. For tests: it makes garbage.</summary>
        public string[] Lines()
        {
            Refresh();
            return Displays.Select(display => $"{display.Name}: " +
                $"Health {display.Health}/{CombatSettings.Current.maxHealth}, " +
                $"Light {display.Light}/{CombatSettings.Current.maxLight}").ToArray();
        }

        private void Awake()
        {
            var own = GetComponent<LanternVitals>();
            facts = new FightFacts(own);
            chooser = new PromptChooser(own);
            movement = GetComponent<LanternMovement>();
            lossLine = gameObject.AddComponent<LossLine>();
            Build();
        }

        private void Build()
        {
            layer = HudParts.Layer("Fight display");
            displays.Clear();
            bossBar = new BossBar(layer.transform);
            promptLine = new PromptLine(layer.transform);
        }

        private void OnEnable()
        {
            movement.InputRead += chooser.OnInput;
            device.Listen();
            if (layer != null)
                layer.gameObject.SetActive(true);
        }

        // A Lantern Spirit that leaves may be kept, switched off, for reuse. The layer may be gone already.
        private void OnDisable()
        {
            movement.InputRead -= chooser.OnInput;
            device.Stop();
            Hear(null);
            lossLine.enabled = false;
            if (layer != null)
                layer.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (layer != null)
                Destroy(layer.gameObject);
        }

        // After everything has moved and every message of this frame has been read.
        private void LateUpdate() => Refresh();

        /// <summary>Called every frame, so it must make no garbage while nothing changes.</summary>
        internal void Refresh()
        {
            // It belongs to the scene it was made in, which the Lantern Spirit may outlive.
            if (layer == null)
                Build();
            facts.Read();
            layer.enabled = IsShown && facts.Players.Count > 0;

            while (displays.Count < facts.Players.Count)
                AddDisplay();
            for (int i = 0; i < displays.Count; i++)
                displays[i].Show(i < facts.Players.Count ? facts.Players[i] : null);
            bossBar.Show(facts.Bell);
            chooser.Choose(facts);
            promptLine.Show(chooser.Current, device.Kind);
            // Not !=: a boss that was removed reads the same as none, and would never be let go of.
            if (!ReferenceEquals(facts.Bell, heard))
                Hear(facts.Bell);
            lossLine.Watch(facts.Bell);
        }

        /// <summary>Listens to this boss, or none, and no longer to the last one.</summary>
        private void Hear(BellBoss bell)
        {
            // Also when it has been destroyed, which reads as null: the event is still there to let go of.
            if (heard is not null)
                heard.Lost -= OnLost;
            heard = bell;
            if (bell != null)
                bell.Lost += OnLost;
        }

        private void OnLost(FightLoss loss) => lossLine.Show(HudText.AfterLoss(loss));

        /// <summary>For tests: look for the players and the boss at the next Refresh.</summary>
        internal void SearchAgain() => facts.Forget();

        private void AddDisplay()
        {
            float down = Edge;
            foreach (PlayerDisplay above in displays)
                down += PlayerDisplay.Height * above.Size + Gap;
            var display = new PlayerDisplay(layer.transform, own: displays.Count == 0);
            display.PutAt(Edge, down);
            displays.Add(display);
        }
    }
}
