using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class AgeRules
    {
        public AgeBucketRange InitialWorldFill { get; set; }
        public TriangularAgeRange YouthCampSpawn { get; set; }
        public AgeBucketRange MarketSpawn { get; set; }
        public AgeBandRange AgeBands { get; set; }
    }
}
