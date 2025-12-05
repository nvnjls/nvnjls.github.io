using System.Collections.Generic;

namespace CricketSim
{
    public class Country
    {
        public string Id { get; }
        public string Name { get; }
        public List<Team> Teams { get; }

        public Country(string id, string name, List<Team> teams)
        {
            Id = id;
            Name = name;
            Teams = teams ?? new List<Team>();
        }
    }
}
