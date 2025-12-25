using CORE.DI.CustomEvents;

namespace CustomEvents
{
    public class LeagueSimulationProgressPayload
    {
        public string LeagueId { get; set; }
        public int Completed { get; set; }
        public int Total { get; set; }
        public double Ratio { get; set; }
    }

    public class LeagueSimulationProgressEvent : CoreEvent<LeagueSimulationProgressPayload>
    {
    }
}
