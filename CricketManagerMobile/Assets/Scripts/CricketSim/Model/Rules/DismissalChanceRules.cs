using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class DismissalChanceRules
    {
        public Dictionary<BattingPosition, double> DismissalChanceByBattingOrder { get; set; }
    }
}
