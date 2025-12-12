using CORE.DI;
using CORE.FileIO;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected city to user data when city selection is confirmed.
    /// </summary>
    public class CitySelectedCommand : ICommand<CitySelectionPayload>
    {
        private const string UserDataFolder = "UserData";
        private const string UserDataFile = "userdata.json";

        public void Execute(CitySelectionPayload payload)
        {
            var data = LocalDataIO.DecryptAndLoad<UserDataModel>(UserDataFolder, UserDataFile) ?? new UserDataModel();
            data.SelectedCityId = payload.CityId;
            data.SelectedCityName = payload.CityName;
            data.SelectedCityFact = payload.CityFact;
            LocalDataIO.EncryptAndSave(data, UserDataFolder, UserDataFile);
        }
    }
}
