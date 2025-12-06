using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// League tiers ordered from highest to lowest.
    /// </summary>
    public enum LeagueTier
    {
        Elite = 0,
        Premier = 1,
        Professional = 2,
        SemiPro = 3,
        Amateur = 4
    }

    /// <summary>
    /// Represents a domestic league.
    /// </summary>
    [Serializable]
    public class League
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string CountryId { get; set; }
        public LeagueTier Tier { get; set; }
        public int MaxTeams { get; set; }

        // Lifecycle fields
        public int NumericId;
    }
}
