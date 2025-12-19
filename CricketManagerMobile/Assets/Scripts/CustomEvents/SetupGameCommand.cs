using CORE.DI;
using CricketSim.Model;

namespace CustomEvents
{
    /// <summary>
    /// Persists selected country to user data when country event fires.
    /// </summary>
    public class SetupGameCommand : ICommand<Team>
    {
        [Inject] private UserDataModel _userData;

        public void Execute(Team team)
        {
            if (_userData == null)
            {
                return;
            }
        }
    }
}
