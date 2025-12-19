using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class WorldScopeRules
    {
        public bool GenerateOnlySelectedCountry { get; set; }
        public string SelectedCountryIdSource { get; set; }
    }
}
