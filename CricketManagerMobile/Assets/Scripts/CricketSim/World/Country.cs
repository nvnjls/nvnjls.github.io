using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Represents a country in the world model.
    /// </summary>
    [Serializable]
    public class Country
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
