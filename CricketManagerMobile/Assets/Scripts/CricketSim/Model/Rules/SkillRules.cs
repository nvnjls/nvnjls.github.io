using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class SkillRules
    {
        public RatingScaleRules RatingScale { get; set; }
        public AgeCurveRules AgeCurveMultiplier { get; set; }
        public RoleStatRules RoleStatRules { get; set; }
        public InitialStateRules InitialState { get; set; }
    }
}
