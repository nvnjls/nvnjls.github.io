using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class AgeBucketRange
    {
        public int Min { get; set; }
        public int Max { get; set; }
        public List<AgeBucket> BucketDistribution { get; set; }
    }
}
