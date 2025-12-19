using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RosterRules
    {
        public RangeRule PlayersPerTeam { get; set; }
        public CompositionRules Composition { get; set; }
        public BattingPositionTargetsRules BattingPositionTargets { get; set; }
        public CaptainSelectionRules CaptainSelection { get; set; }
        public RarityCompositionRules RarityComposition { get; set; }
        public AgeCompositionRules AgeComposition { get; set; }
    }
}
