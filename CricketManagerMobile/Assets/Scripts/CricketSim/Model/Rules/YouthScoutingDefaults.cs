using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class YouthScoutingDefaults
    {
        public bool Enabled { get; set; }
        public bool OneActiveYouthAtATime { get; set; }
        public bool SpawnOnScoutClickOnly { get; set; }
        public int AgeMin { get; set; }
        public int AgeMax { get; set; }
        public RoleMixRules RoleMix { get; set; }
        public BowlingStyleMixRules BowlingStyleMix { get; set; }
    }
}
