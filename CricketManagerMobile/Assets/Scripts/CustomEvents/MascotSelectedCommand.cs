using CORE.DI;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected mascot to user data when mascot event fires.
    /// </summary>
    public class MascotSelectedCommand : ICommand<string>
    {
        [Inject] private UserDataModel _userData;

        public void Execute(string payload)
        {
            var mascotId = payload;
            if (_userData == null)
            {
                return;
            }

            _userData.SelectedMascotId = mascotId;
        }
    }
}
