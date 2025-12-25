using System;

namespace CricketSim.Model
{
    [Serializable]
    public class BowlingScore
    {
        public string PlayerId;

        public int Balls;
        public int RunsConceded;
        public int Wickets;

        public int Maidens;
        public int Wides;
        public int NoBalls;
    }
}
