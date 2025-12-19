using System.Collections.Generic;
using System.Windows.Input;
using CORE.DI.CustomEvents;
using CricketSim.Model;

namespace CustomEvents
{
    /// <summary>
    /// Fired when a country is chosen in onboarding.
    /// </summary>
    public class SetupGameEvent : CoreEvent<Team>
    {
    }
}
