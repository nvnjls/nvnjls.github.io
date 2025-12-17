using CORE.DI;

namespace CustomEvents
{
    /// <summary>
    /// Persists all team selection choices to the user data model.
    /// </summary>
    public class TeamSelectedCommand : ICommand<TeamSelectionPayload>
    {
        [Inject] private UserDataModel _userData;

        public void Execute(TeamSelectionPayload payload)
        {
            if (payload == null || _userData == null)
            {
                return;
            }

            _userData.SelectedCountryId = payload.CountryId;
            _userData.SelectedMascotId = payload.MascotId;
            _userData.SelectedCityId = payload.CityId;
            _userData.SelectedCityName = payload.CityName;
            _userData.SelectedCityFact = payload.CityFact;
            _userData.SelectedTeamSuffix = payload.TeamSuffix;
        }
    }
}
