using CORE.DI.CustomEvents;
using CricketSim.Model;

namespace CustomEvents
{
    /// <summary>
    /// Fired to generate round-robin schedules for all leagues.
    /// </summary>
    public class GenerateScheduleEvent : CoreEvent<WorldState>
    {
    }
}
