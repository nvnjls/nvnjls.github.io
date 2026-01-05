using System;

namespace CricketSim.Model
{
    [Serializable]
    public class LiveMatchControls
    {
        public int BatAggression = 3;
        public int FieldAggression = 3;
        public int BallDelayMs = 0;
    }
}
