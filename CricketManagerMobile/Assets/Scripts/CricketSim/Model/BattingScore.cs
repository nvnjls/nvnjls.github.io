using System;

namespace CricketSim.Model
{
    [Serializable]
    public class BattingScore
    {
        public string PlayerId;

        public int Runs;
        public int Balls;
        public int Fours;
        public int Sixes;

        public bool NotOut;

        public DismissalType Dismissal;
        public string BowlerId;
        public string FielderId;
    }
}
