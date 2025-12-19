using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class TeamIdentityRules
    {
        public string NameFormat { get; set; }
        public string DescriptionFormat { get; set; }
        public string CitySource { get; set; }
        public string SuffixSource { get; set; }
        public bool EnsureUniqueNames { get; set; }
        public int MaxNameCollisionRetries { get; set; }
    }
}
