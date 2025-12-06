using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Qualification from one competition to another for a team and season.
    /// </summary>
    [Serializable]
    public class LeagueQualification
    {
        public string FromLeagueId { get; set; }
        public string ToCompetitionId { get; set; }
        public int SeasonYear { get; set; }
        public string TeamId { get; set; }
    }
}
