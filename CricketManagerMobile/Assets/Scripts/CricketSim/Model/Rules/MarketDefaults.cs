using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class MarketDefaults
    {
        public bool ApplyCountryBias { get; set; }
        public double BiasStrength { get; set; }
    }
}
