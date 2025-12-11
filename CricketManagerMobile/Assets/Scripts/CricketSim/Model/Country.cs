
using System.Collections.Generic;
namespace CricketSim.Model
{
    public class Country
    {
        public string Name { get; set; }
        public string Id { get; set; }

        public string FlagIconPath { get; set; }
        public List<string> CityIdList { get; set; }
        public List<string> LeagueIdsList { get; set; }
    }
}

