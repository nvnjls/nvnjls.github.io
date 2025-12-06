using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Membership of a team in a league for a season.
    /// </summary>
    [Serializable]
    public class LeagueMembership
    {
        public string LeagueId { get; set; }
        public string TeamId { get; set; }
        public int SeasonYear { get; set; }
    }
}
