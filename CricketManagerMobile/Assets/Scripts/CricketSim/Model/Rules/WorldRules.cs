using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class WorldRules
    {
        public string SchemaVersion { get; set; }
        public TimeRules Time { get; set; }
        public IdPolicyRules IdPolicy { get; set; }
    }
}
