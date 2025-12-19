using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class IdPolicyRules
    {
        public string WorldId { get; set; }
        public StringIdFormatRules StringIdFormat { get; set; }
    }
}
