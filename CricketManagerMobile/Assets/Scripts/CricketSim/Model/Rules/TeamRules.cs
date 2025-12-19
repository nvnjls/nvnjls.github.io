using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class TeamRules
    {
        public string SchemaVersion { get; set; }
        public TeamGenerationRules TeamGeneration { get; set; }
        public RosterRules RosterRules { get; set; }
    }
}
