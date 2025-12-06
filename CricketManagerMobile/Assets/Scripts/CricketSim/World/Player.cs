using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Player rarity tiers.
    /// </summary>
    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    /// <summary>
    /// Player primary role.
    /// </summary>
    public enum PlayerRole
    {
        Batsman,
        Bowler,
        AllRounder,
        WicketKeeper
    }

    /// <summary>
    /// Represents player identity and lifetime statistics.
    /// </summary>
    [Serializable]
    public class Player
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string NationalityCountryId { get; set; }
        public int BirthYear { get; set; }
        public string BirthCityId { get; set; }
        public Rarity Rarity { get; set; }
        public int TotalRuns { get; set; }
        public int TotalWickets { get; set; }
        public int MatchesPlayed { get; set; }
        public string PortraitId { get; set; }
        public DateTime DateOfBirth { get; set; }

        // Lifecycle fields (coexist alongside string-based identifiers already used elsewhere).
        public int NumericId;
        public string CountryId;
        public PlayerRole Role;
        public BatsmanSubrole? BatsmanSubrole;
        public BowlerSubrole? BowlerSubrole;
        public AllRounderSubrole? AllRounderSubrole;
        public bool IsWicketKeeper;
        public int Age;
        public int PeakAge;
        public float DeclineFloor;
        public bool IsFreeAgent;
        public int SeasonsUnemployed;
    }
}
