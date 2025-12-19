using System.Collections.Generic;

namespace CricketSim.Model
{
    public class WorldState
    {
        public World World { get; set; }
        public List<Country> Countries { get; set; }
        public List<League> Leagues { get; set; }
        public List<Team> Teams { get; set; }
    }
}
