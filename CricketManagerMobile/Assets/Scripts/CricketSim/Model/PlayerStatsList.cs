using System.Collections.Generic;

namespace CricketSim.Model
{
    public class PlayerStatsList
    {
        public Dictionary<string, PlayerStats> StatsByPlayerId { get; set; } = new();
    }
}
