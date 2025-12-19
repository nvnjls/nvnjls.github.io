using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class StringIdFormatRules
    {
        public string Country { get; set; }
        public string League { get; set; }
        public string Team { get; set; }
        public string Player { get; set; }
        public string Contract { get; set; }
    }
}
