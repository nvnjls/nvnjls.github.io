using System.Collections.Generic;
using CORE.DI.CustomEvents;
using CricketSim.Model;

namespace CustomEvents
{
    public class StartUserMatchSimulationPayload
    {
        public MatchDetails Match;
        public List<string> TeamAPlayingXIIds;
        public List<string> TeamBPlayingXIIds;
    }

    /// <summary>
    /// Fired to simulate a user-controlled match ball-by-ball.
    /// </summary>
    public class StartUserMatchSimulationEvent : CoreEvent<StartUserMatchSimulationPayload>
    {
    }
}
