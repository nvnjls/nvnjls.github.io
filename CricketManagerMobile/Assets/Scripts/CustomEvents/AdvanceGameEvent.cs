using CORE.DI.CustomEvents;

namespace CustomEvents
{
    /// <summary>
    /// Fired to advance the game flow (season + schedules + simulation).
    /// </summary>
    public class AdvanceGameEvent : CoreEvent
    {
    }
}
