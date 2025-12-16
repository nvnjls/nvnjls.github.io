using CORE.DI;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected city to user data when city selection is confirmed.
    /// </summary>
    public class CitySelectedCommand : ICommand<CitySelectionPayload>
    {
        [Inject] private UserDataModel _userData;

        public void Execute(CitySelectionPayload payload)
        {
            if (payload == null || _userData == null)
            {
                return;
            }

            _userData.SelectedCityId = payload.CityId;
            _userData.SelectedCityName = payload.CityName;
            _userData.SelectedCityFact = payload.CityFact;
        }
    }
}
