using CORE.DI.CustomEvents;
using CricketSim.Model;

namespace CustomEvents
{
    /// <summary>
    /// Fired when a user match completes and results are ready.
    /// </summary>
    public class UserMatchCompletedEvent : CoreEvent<MatchDetails>
    {
    }
}
