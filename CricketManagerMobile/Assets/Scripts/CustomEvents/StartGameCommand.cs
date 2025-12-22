using CORE.DI;
using UnityEngine;

namespace CustomEvents
{

    /// <summary>
    /// Starts the game by showing onboarding when the game is started.
    /// </summary>
    public class StartGameCommand : ICommand<StartGamePayload>
    {

        public void Execute(StartGamePayload payload)
        {
            Debug.Log("Game Started. user country is: " + payload.UserData.SelectedCountryId + ", team is: " + payload.UserData.SelectedTeamSuffix + ", mascot is: " + payload.UserData.SelectedMascotId);
        }
    }
}

