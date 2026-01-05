using System;

namespace CricketSim.Model
{
    [Serializable]
    public class Delivery
    {
        public int Innings;
        public int Over;
        public int BallInOver;
        public string StrikerId;
        public string BowlerId;
        public InningsPhase Phase;
        public int BatAggression;
        public int FieldAggression;
        public BallType BallType;
        public ShotType ShotType;
        public ContactErrorType ErrorType;
        public bool IsWide;
        public bool IsWicket;
        public int Runs;
        public DismissalType Dismissal;
    }
}
