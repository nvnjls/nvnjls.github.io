namespace CustomEvents
{
    public class SimulateBetweenRequest
    {
        public string LeagueId { get; set; }
        public string FromMatchId { get; set; }
        public string ToMatchId { get; set; }
    }
}
