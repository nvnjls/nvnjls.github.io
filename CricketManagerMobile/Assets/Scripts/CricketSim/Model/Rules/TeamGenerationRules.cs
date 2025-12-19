using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class TeamGenerationRules
    {
        public TeamIdentityRules TeamIdentity { get; set; }
        public InitialFansRules InitialFans { get; set; }
    }
}
