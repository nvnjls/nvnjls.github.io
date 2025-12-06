using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Contract link between a player and team.
    /// </summary>
    [Serializable]
    public class Contract
    {
        public string Id { get; set; }
        public string PlayerId { get; set; }
        public string TeamId { get; set; }
        public int StartYear { get; set; }
        public int EndYear { get; set; }
        public bool IsLoan { get; set; }
    }
}
