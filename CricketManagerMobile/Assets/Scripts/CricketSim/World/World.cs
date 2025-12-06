using System;
using System.Collections.Generic;
using Utils.Serialization.Json;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Root in-memory world container acting as a lightweight database.
    /// </summary>
    [Serializable]
    public class World
    {
        public int CurrentYear { get; set; }
        public Dictionary<string, Country> Countries { get; } = new();
        public Dictionary<string, City> Cities { get; } = new();
        public Dictionary<string, League> Leagues { get; } = new();
        public Dictionary<string, Team> Teams { get; } = new();
        public Dictionary<string, Player> Players { get; } = new();
        public Dictionary<string, TeamState> TeamStates { get; } = new();
        public Dictionary<string, PlayerState> PlayerStates { get; } = new();
        public List<Contract> Contracts { get; } = new();
        public List<LeagueMembership> LeagueMemberships { get; } = new();
        public List<LeagueQualification> LeagueQualifications { get; } = new();

        [NavJsonIgnore]
        public Dictionary<string, List<string>> PlayerIdsByTeamId { get; } = new();

        [NavJsonIgnore]
        public Dictionary<string, List<string>> TeamIdsByLeagueId { get; } = new();

        [NavJsonIgnore]
        public List<string> FreeAgentPlayerIds { get; } = new();
    }
}
