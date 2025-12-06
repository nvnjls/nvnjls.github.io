using CricketSim.Core;

namespace CricketSim.Simulation
{
    public class SimulationEvent
    {
        public SimulationEventType Type { get; }
        public Match Match { get; }
        public int Year { get; }

        public SimulationEvent(SimulationEventType type, Match match, int year)
        {
            Type = type;
            Match = match;
            Year = year;
        }
    }
}
