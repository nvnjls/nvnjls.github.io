

namespace CricketSim.Model
{
    public class PlayerStats
    {
        public string PlayerId;
        public int Matches;

        // Batting stats
        public int BattingInnings;

        public int ballsFaced;
        public int RunsScored;
        public int NotOuts;
        public int Outs;
        public int HighScore;
        public int Centuries;
        public int HalfCenturies;
        public int Fours;
        public int Sixes;

        // Bowling stats
        public int BowlingInnings;
        public int BowlingStrikeRate;

        public int ballsBowled;
        public int BowlingEconomy;
        public int BowlingAverage;
        public int Overs;
        public int Wickets;
        public int MaidenOvers;
        public string BestBowling;
        public int RunsConceded;
        public int FiveWickets;

        // Derived batting stats
        public double CalculateBattingAverage()
        {
            var dismissals = Outs > 0 ? Outs : BattingInnings - NotOuts;
            if (dismissals <= 0)
            {
                return 0d;
            }

            return (double)RunsScored / dismissals;
        }

        public double CalculateBattingStrikeRate()
        {
            if (ballsFaced <= 0)
            {
                return 0d;
            }

            return RunsScored * 100d / ballsFaced;
        }

        public double CalculateBoundaryPercentage()
        {
            var runsFromBoundaries = (Fours * 4) + (Sixes * 6);
            if (RunsScored <= 0)
            {
                return 0d;
            }

            return runsFromBoundaries * 100d / RunsScored;
        }

        // Derived bowling stats
        public double CalculateBowlingAverage()
        {
            if (Wickets <= 0)
            {
                return 0d;
            }

            return (double)RunsConceded / Wickets;
        }

        public double CalculateBowlingEconomy()
        {
            if (Overs <= 0)
            {
                return 0d;
            }

            return (double)RunsConceded / Overs;
        }

        public double CalculateBowlingStrikeRate()
        {
            var totalBalls = ballsBowled > 0 ? ballsBowled : Overs * 6;
            if (Wickets <= 0 || totalBalls <= 0)
            {
                return 0d;
            }

            return (double)totalBalls / Wickets;
        }

    }
}
