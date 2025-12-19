using CORE.DI;
using UnityEngine;

namespace CustomEvents
{

    /// <summary>
    /// Starts the game by showing onboarding when the game is started.
    /// </summary>
    public class StartGameCommand : ICommand<UserDataModel>
    {

        public void Execute(UserDataModel userData)
        {
            Debug.Log("Game Started. user country is: " + userData.SelectedCountryId + ", team is: " + userData.SelectedTeamSuffix + ", mascot is: " + userData.SelectedMascotId);
        }
    }
}

