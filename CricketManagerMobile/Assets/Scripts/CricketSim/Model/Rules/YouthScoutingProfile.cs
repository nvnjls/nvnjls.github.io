using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class YouthScoutingProfile
    {
        public RoleMixRules RoleMix { get; set; }
        public BowlingStyleMixRules BowlingStyleMix { get; set; }
    }
}
