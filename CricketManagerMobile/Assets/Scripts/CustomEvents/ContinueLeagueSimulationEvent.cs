using CORE.DI.CustomEvents;

namespace CustomEvents
{
    /// <summary>
    /// Fired to start or resume league simulation. Payload is leagueId (null/empty for all).
    /// </summary>
    public class ContinueLeagueSimulationEvent : CoreEvent<string>
    {
    }
}
