using CORE.DI.CustomEvents;

namespace CustomEvents
{
    /// <summary>
    /// Fired to simulate a league between two match ids (exclusive).
    /// </summary>
    public class SimulateLeagueBetweenEvent : CoreEvent<SimulateBetweenRequest>
    {
    }
}
