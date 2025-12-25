using CORE.DI.CustomEvents;
using CricketSim.Model;

namespace CustomEvents
{
    /// <summary>
    /// Fired to simulate a single match.
    /// </summary>
    public class StartMatchSimulationEvent : CoreEvent<MatchDetails>
    {
    }
}
