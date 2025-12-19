using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class PlayingXIRules
    {
        public string SchemaVersion { get; set; }
        public PlayingXISection PlayingXI { get; set; }
        public SelectionRules SelectionRules { get; set; }
        public BattingOrderRules BattingOrderRules { get; set; }
        public FallbackRules FallbackRules { get; set; }
    }

    [Serializable]
    public class PlayingXISection
    {
        public int TotalPlayers { get; set; }
        public int MaxForeignPlayers { get; set; }
        public Dictionary<Specialization, RangeRule> RoleRequirements { get; set; }
        public BowlingStyleRequirements BowlingStyleRequirements { get; set; }
    }

    [Serializable]
    public class BowlingStyleRequirements
    {
        public int MinPaceBowlers { get; set; }
        public int MinSpinBowlers { get; set; }
    }

    [Serializable]
    public class SelectionRules
    {
        public string PrimaryMetric { get; set; }
        public string WhenMultipleValidPlayers { get; set; }
    }

    [Serializable]
    public class BattingOrderRules
    {
        public int TopOrderSlots { get; set; }
        public int MiddleOrderSlots { get; set; }
        public int LowerOrderSlots { get; set; }
        public Dictionary<BattingPosition, List<Specialization>> RolePriority { get; set; }
    }

    [Serializable]
    public class FallbackRules
    {
        public string IfRoleUnavailable { get; set; }
        public string IfBowlingStyleUnavailable { get; set; }
        public bool EnsurePlayingXI { get; set; }
    }
}
