using System;
using System.Collections.Generic;

namespace CricketSim.Model
{
    [Serializable]
    public class League
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public int NumberOfTeams { get; set; }
        public int NextLeagueSeats { get; set; }
        public string Info { get; set; }
        public List<string> TeamIds { get; set; }
    }
}
