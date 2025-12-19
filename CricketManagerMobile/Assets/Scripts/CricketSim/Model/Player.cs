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
        public Rarity Rarity;
        public int Morale { get; set; }
        public int Stamina { get; set; }
        public int Form { get; set; }
        public bool IsInjured { get; set; }
        public sbyte BattingRating;
        public sbyte BowlingRating;
        public sbyte FieldingRating;
        public sbyte BattingPotential;
        public sbyte BowlingPotential;
        public sbyte FieldingPotential;
        public string ProfileImageId;
        public string Info;
        public Dictionary<BattingTraits, int> BattingTradeOffsLevels;
        public Dictionary<BowlingTraits, int> BowlingTradeOffsLevels;
        public Dictionary<CaptaincyTraits, int> CaptaincyTradeOffsLevels;
        public Dictionary<FieldingTraits, int> FieldingTradeOffsLevels;
        public BattingPosition BattingPosition;
        public Specialization Specialization;
    }
}

