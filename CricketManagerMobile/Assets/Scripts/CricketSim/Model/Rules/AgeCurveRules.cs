using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    /// <summary>
    /// Wrapper to support both flat lists and nested { "Brackets": [] } JSON for age curves.
    /// </summary>
    [Serializable]
    public class AgeCurveRules
    {
        public List<AgeCurveBracket> Brackets { get; set; }

        // Allow alternate naming if a flat list is provided directly.
        public List<AgeCurveBracket> Items { get; set; }
    }
}
