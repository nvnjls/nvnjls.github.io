using System;
using CORE.DI;
using CustomEvents;
using UI.Onboarding;
using UnityEngine;

namespace UI.Menu
{
    public class MenuView : View
    {
        [SerializeField] GameObject PopupContainer;

        [Inject] private StartGameEvent _startGameEvent;

        public override void BindEvents()
        {
            BindEvent(_startGameEvent, OnStartGame);
        }

        private void OnStartGame(UserDataModel userData)
        {
            if (PopupContainer == null)
            {
                Debug.LogError("[MenuView] PopupContainer reference is missing.");
            }

            if (!userData.IsOnboardingComplete)
            {
                OnboardingView obv = CoreCreator.Instantiate<OnboardingView>(Resources.Load<GameObject>("UI/OnboardingScreenView"), PopupContainer.transform);
                obv.gameObject.SetActive(true);
            }
        }


    }
}


