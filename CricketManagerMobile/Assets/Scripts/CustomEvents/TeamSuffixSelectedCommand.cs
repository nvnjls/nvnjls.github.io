using CORE.DI;
using CORE.FileIO;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected team suffix to user data when selection is confirmed.
    /// </summary>
    public class TeamSuffixSelectedCommand : ICommand<string>
    {
        private const string UserDataFolder = "UserData";
        private const string UserDataFile = "userdata.json";

        public void Execute(string payload)
        {
            var data = LocalDataIO.DecryptAndLoad<UserDataModel>(UserDataFolder, UserDataFile) ?? new UserDataModel();
            data.SelectedTeamSuffix = payload;
            LocalDataIO.EncryptAndSave(data, UserDataFolder, UserDataFile);
        }
    }
}
