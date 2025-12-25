using System.Collections.Generic;
using CricketSim.Model;

public class UserDataModel
{
    public string SelectedCountryId { get; set; }
    public string SelectedMascotId { get; set; }
    public string SelectedCityId { get; set; }
    public string SelectedCityName { get; set; }
    public string SelectedCityFact { get; set; }
    public string SelectedTeamSuffix { get; set; }
    public string SelectedTeamId { get; set; }
    public List<SimulationConstraint> SimulationConstraints { get; set; }

    public bool IsOnboardingComplete =>
        !string.IsNullOrWhiteSpace(SelectedCountryId) &&
        !string.IsNullOrWhiteSpace(SelectedMascotId) &&
        !string.IsNullOrWhiteSpace(SelectedCityId) &&
        !string.IsNullOrWhiteSpace(SelectedTeamSuffix);
}
