using DI.Events;
using Utils.FileIO;

namespace CustomEvents
{

    public interface ICountrySelectedEvent : ICustomEvent<string>
    {
    }

    public class CountrySelectedEvent : ICountrySelectedEvent
    {
        public void Fire(string payload)
        {
            var data = LocalDataIO.DecryptAndLoad<UserData>(UserDataFolder, UserDataFile) ?? new UserData();
            data.SelectedCountryId = payload;
            LocalDataIO.EncryptAndSave(data, UserDataFolder, UserDataFile);
        }

        private const string UserDataFolder = "UserData";
        private const string UserDataFile = "userdata.json";
    }
}
