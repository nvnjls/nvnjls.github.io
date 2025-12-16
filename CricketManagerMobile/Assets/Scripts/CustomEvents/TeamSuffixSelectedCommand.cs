using CORE.DI;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected team suffix to user data when selection is confirmed.
    /// </summary>
    public class TeamSuffixSelectedCommand : ICommand<string>
    {
        [Inject] private UserDataModel _userData;

        public void Execute(string payload)
        {
            if (_userData == null)
            {
                return;
            }

            _userData.SelectedTeamSuffix = payload;
        }
    }
}
