using CORE.DI.CustomEvents;

namespace CustomEvents
{
    public class MatchSimulationProgressPayload
    {
        public string MatchId { get; set; }
        public int Completed { get; set; }
        public int Total { get; set; }
        public double Ratio { get; set; }
    }

    public class MatchSimulationProgressEvent : CoreEvent<MatchSimulationProgressPayload>
    {
    }
}
