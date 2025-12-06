using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Represents a team within a city and country.
    /// </summary>
    [Serializable]
    public class Team
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string CountryId { get; set; }
        public string CityId { get; set; }
        public string ShortCode { get; set; }
        public string PrimaryColorHex { get; set; }
        public string SecondaryColorHex { get; set; }

        // Lifecycle fields
        public int NumericId;
        public LeagueTier LeagueTier;
    }
}
