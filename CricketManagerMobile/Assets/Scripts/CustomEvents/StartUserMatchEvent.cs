using CORE.DI.CustomEvents;
using CricketSim.Model;

namespace CustomEvents
{
    /// <summary>
    /// Fired to enter the user-controlled match flow.
    /// </summary>
    public class StartUserMatchEvent : CoreEvent<MatchDetails>
    {
    }
}
