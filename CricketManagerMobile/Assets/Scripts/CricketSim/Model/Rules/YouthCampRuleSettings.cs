using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class YouthCampRuleSettings
    {
        public bool OneActiveYouthAtATime { get; set; }
        public bool SpawnOnScoutClickOnly { get; set; }
        public bool ReplaceOnSignOrExpire { get; set; }
        public int ExpireAfterSeasons { get; set; }
        public string ExpireAction { get; set; }
    }
}
