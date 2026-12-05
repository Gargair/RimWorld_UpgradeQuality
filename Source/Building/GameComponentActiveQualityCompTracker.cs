using System.Collections.Generic;
using RimWorld;
using Verse;

namespace UpgradeQuality.Building
{
    public class GameComponent_ActiveQualityCompTracker : GameComponent, ISignalReceiver
    {
        private readonly List<Comp_UpgradeQuality_Building> activeQualityComps = new List<Comp_UpgradeQuality_Building>();
        private readonly Game activeGame;
        public GameComponent_ActiveQualityCompTracker(Game game) { this.activeGame = game; }

        public override void LoadedGame()
        {
            activeQualityComps.Clear();
            foreach (Map map in activeGame.Maps)
            {
                foreach (var thing in map.listerBuildings.allBuildingsColonist)
                {
                    if (thing.TryGetComp<Comp_UpgradeQuality_Building>(out var comp))
                    {
                        this.AddComponent(comp);
                    }
                }
            }
            activeGame.signalManager.RegisterReceiver(this);
        }

        public override void StartedNewGame()
        {
            activeQualityComps.Clear();
        }

        public void Notify_SignalReceived(Signal signal)
        {
            if (signal.tag == "UpgradeQuality:AddComponent")
            {
                var comp = signal.args.GetArg<Comp_UpgradeQuality_Building>("comp");
                this.AddComponent(comp);
            }
            else if (signal.tag == "UpgradeQuality:RemoveComponent")
            {
                var comp = signal.args.GetArg<Comp_UpgradeQuality_Building>("comp");
                this.RemoveComponent(comp);
            }
        }

        public override void GameComponentTick()
        {
            for (int i = activeQualityComps.Count - 1; i >= 0; i--)
            {
                var comp = activeQualityComps[i];
                if (comp.parent.IsHashIntervalTick(600))
                {
                    comp.CheckAndDoUpgrade();
                }
            }
        }

        public void AddComponent(Comp_UpgradeQuality_Building comp)
        {
            if (!this.activeQualityComps.Contains(comp) && comp.IsStillActive())
            {
                this.activeQualityComps.Add(comp);
            }
        }

        public void RemoveComponent(Comp_UpgradeQuality_Building comp)
        {
            this.activeQualityComps.Remove(comp);
        }
    }
}
