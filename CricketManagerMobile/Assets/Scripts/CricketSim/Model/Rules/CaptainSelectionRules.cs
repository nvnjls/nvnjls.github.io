using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class CaptainSelectionRules
    {
        public string ChooseFrom { get; set; }
        public string Fallback { get; set; }
    }
}
