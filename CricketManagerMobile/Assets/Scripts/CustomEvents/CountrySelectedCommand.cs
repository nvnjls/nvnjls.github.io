using CORE.DI;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected country to user data when country event fires.
    /// </summary>
    public class CountrySelectedCommand : ICommand<string>
    {
        [Inject] private UserDataModel _userData;

        public void Execute(string payload)
        {
            var countryId = payload;
            if (_userData == null)
            {
                return;
            }

            _userData.SelectedCountryId = countryId;
        }
    }
}
