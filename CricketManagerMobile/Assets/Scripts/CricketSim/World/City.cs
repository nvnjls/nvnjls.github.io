using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Represents a city belonging to a country.
    /// </summary>
    [Serializable]
    public class City
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string CountryId { get; set; }
    }
}
