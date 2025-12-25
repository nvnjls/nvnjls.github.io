using System.Collections.Generic;

namespace CricketSim.Model
{
    public class WorldState
    {
        public World World { get; set; }
        public List<Country> Countries { get; set; }
        public List<League> Leagues { get; set; }
        public List<Team> Teams { get; set; }

        public Team GetTeamById(string teamID)
        {
            return Teams.Find(team => team.Id == teamID);
        }

        public void UpdateWorldStateFrom(WorldState source)
        {
            this.World = source.World;
            this.Countries = source.Countries;
            this.Leagues = source.Leagues;
            this.Teams = source.Teams;
        }
    }
}
