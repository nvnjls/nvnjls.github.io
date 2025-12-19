using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class VacancyFillPolicyRules
    {
        public bool Enabled { get; set; }
        public string Method { get; set; }
        public string PickBand { get; set; }
        public List<string> TieBreakOrder { get; set; }
        public Dictionary<string, TriangularAgeRange> BandToAgeDistribution { get; set; }
    }
}
