using CORE.DI;
using CORE.FileIO;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected mascot to user data when mascot event fires.
    /// </summary>
    public class MascotSelectedCommand : ICommand<string>
    {
        private const string UserDataFolder = "UserData";
        private const string UserDataFile = "userdata.json";

        public void Execute(string payload)
        {
            var mascotId = payload;
            var data = LocalDataIO.DecryptAndLoad<UserDataModel>(UserDataFolder, UserDataFile) ?? new UserDataModel();
            data.SelectedMascotId = mascotId;
            LocalDataIO.EncryptAndSave(data, UserDataFolder, UserDataFile);
        }
    }
}
