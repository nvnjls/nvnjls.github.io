using CORE.DI.CustomEvents;

namespace CustomEvents
{
    /// <summary>
    /// Fired when a country is chosen in onboarding.
    /// </summary>
    public class CountrySelectedEvent : CoreEvent<string>
    {
    }
}
