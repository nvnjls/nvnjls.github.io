namespace CustomEvents
{
    /// <summary>
    /// Aggregates all selections made in team setup.
    /// </summary>
    public class TeamSelectionPayload
    {
        public string CountryId { get; set; }
        public string MascotId { get; set; }
        public string CityId { get; set; }
        public string CityName { get; set; }
        public string CityFact { get; set; }
        public string TeamSuffix { get; set; }
        public string TeamId { get; set; }
    }
}
