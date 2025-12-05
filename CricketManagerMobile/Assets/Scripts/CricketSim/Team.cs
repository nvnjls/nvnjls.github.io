namespace CricketSim
{
    public class Team
    {
        public string Id { get; }
        public string Name { get; }
        public LeagueTier Tier { get; }
        public int Strength { get; }

        public Team(string id, string name, LeagueTier tier, int strength)
        {
            Id = id;
            Name = name;
            Tier = tier;
            Strength = strength;
        }

        public override string ToString()
        {
            return $"{Name} ({Id})";
        }
    }
}
