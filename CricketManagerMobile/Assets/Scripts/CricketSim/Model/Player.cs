using System.Collections.Generic;

namespace CricketSim.Model
{
    public class Player
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public string Country { get; set; }
        public BowlingStyle BowlingStyle { get; set; }
        public bool Gender { get; set; }
        public bool IsRightHanded { get; set; }
        public int Age { get; set; }
        public Rarity Rarity { get; set; }
        public int Morale { get; set; }
        public int Stamina { get; set; }
        public int Form { get; set; }
        public bool IsInjured { get; set; }
        public sbyte BattingRating { get; set; }
        public sbyte BowlingRating { get; set; }
        public sbyte FieldingRating { get; set; }
        public sbyte BattingPotential { get; set; }
        public sbyte BowlingPotential { get; set; }
        public sbyte FieldingPotential { get; set; }
        public string ProfileImageId { get; set; }
        public string Info { get; set; }
        public Dictionary<BattingTraits, int> BattingTradeOffsLevels { get; set; }
        public Dictionary<BowlingTraits, int> BowlingTradeOffsLevels { get; set; }
        public Dictionary<CaptaincyTraits, int> CaptaincyTradeOffsLevels { get; set; }
        public Dictionary<FieldingTraits, int> FieldingTradeOffsLevels { get; set; }
        public BattingPosition BattingPosition { get; set; }
        public Specialization Specialization { get; set; }
    }
}

