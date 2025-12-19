using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RarityGuarantees
    {
        public bool OneEpicAge18PerTeam { get; set; }
        public Dictionary<Specialization, double> EpicAge18RoleBias { get; set; }
    }
}
