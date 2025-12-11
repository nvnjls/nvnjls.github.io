using System;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Onboarding
{
    public class OnboardingView : View
    {
        [SerializeField]
        CountrySelectionView _countrySelectionView;

        [SerializeField]
        TeamSelectionView _teamSelectionView;

        private void Start()
        {
            _countrySelectionView.Initialize();
        }

    }
}


