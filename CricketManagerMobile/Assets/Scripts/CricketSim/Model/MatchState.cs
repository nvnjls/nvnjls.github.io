using System;
using System.Collections.Generic;

namespace CricketSim.Model
{
    [Serializable]
    public class MatchState
    {
        public string MatchId;
        public string BattingTeamId;
        public string BowlingTeamId;
        public int InningsNumber;
        public int Over;
        public int BallInOver;
        public int TotalRuns;
        public int Wickets;
        public int TargetRuns;
        public bool IsInProgress;
        public InningsPhase InningsPhase;
        public BatterState Striker;
        public BatterState NonStriker;
        public BowlerState Bowler;
        public int FieldAggression;
        public int NextBatterIndex;
        public List<Delivery> MatchLog = new List<Delivery>();
    }

    [Serializable]
    public class BatterState
    {
        public string PlayerId;
        public int Aggression;
        public int Runs;
        public int Balls;
    }

    [Serializable]
    public class BowlerState
    {
        public string PlayerId;
        public int Overs;
        public int Wickets;
    }
}
