using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RoleMixRules
    {
        public double BatsManShare { get; set; }
        public double BowlerShare { get; set; }
        public double AllRounderShare { get; set; }
        public double WicketKeeperShare { get; set; }
    }
}
