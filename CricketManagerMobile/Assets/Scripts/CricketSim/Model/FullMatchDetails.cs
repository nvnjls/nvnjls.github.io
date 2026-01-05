using System;
using System.Collections.Generic;

namespace CricketSim.Model
{
    [Serializable]
    public class FullMatchDetails
    {
        public MatchDetails Match;
        public List<Delivery> Deliveries;
        public List<string> Commentary;
    }
}
