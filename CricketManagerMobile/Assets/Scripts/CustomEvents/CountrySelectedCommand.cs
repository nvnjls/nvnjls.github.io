using CORE.DI;
using CORE.FileIO;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected country to user data when country event fires.
    /// </summary>
    public class CountrySelectedCommand : ICommand<string>
    {
        private const string UserDataFolder = "UserData";
        private const string UserDataFile = "userdata.json";

        public void Execute(string payload)
        {
            var countryId = payload;
            var data = LocalDataIO.DecryptAndLoad<UserDataModel>(UserDataFolder, UserDataFile) ?? new UserDataModel();
            data.SelectedCountryId = countryId;
            LocalDataIO.EncryptAndSave(data, UserDataFolder, UserDataFile);
        }
    }
}
