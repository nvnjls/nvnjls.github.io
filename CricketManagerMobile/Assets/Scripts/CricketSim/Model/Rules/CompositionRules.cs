using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class CompositionRules
    {
        public RangeRule WicketKeepers { get; set; }
        public RangeRule SpecialistBatsmen { get; set; }
        public RangeRule SpecialistBowlers { get; set; }
        public RangeRule AllRounders { get; set; }
    }
}
