using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Mutable financial and fan state for a team.
    /// </summary>
    [Serializable]
    public class TeamState
    {
        public string TeamId { get; set; }
        public int Fans { get; set; }
        public long BankBalance { get; set; }
    }
}
