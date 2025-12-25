using System;
using System.Collections.Generic;

namespace CricketSim.Model
{
    /// <summary>
    /// Compact innings data with real-world feel.
    /// No ball-by-ball.
    /// </summary>
    [Serializable]
    public class InningsDetails
    {
        public string BattingTeamId;
        public string BowlingTeamId;

        public int Runs;
        public int Wickets;
        public int Balls;
        public int Extras;

        public List<BattingScore> BattingCard;
        public List<BowlingScore> BowlingCard;
    }
}
