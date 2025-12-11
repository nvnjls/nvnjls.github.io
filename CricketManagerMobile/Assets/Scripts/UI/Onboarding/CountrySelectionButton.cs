using System;
using System.Runtime.CompilerServices;
using CustomEvents;
using UnityEngine;
using UnityEngine.UI;
using Utils.DI;

namespace UI.Onboarding

{
    public class CountrySelectionButton : MonoBehaviour
    {
        [SerializeField]
        private Image _flagImage;

        [SerializeField]
        private TMPro.TextMeshProUGUI _countryNameText;

        [Inject]
        private CountrySelectedEvent _countrySelectedEvent;


        public void Initialize(Sprite flagIcon, string countryID)
        {
            if (_flagImage != null)
                _flagImage.sprite = flagIcon;
            _countryNameText.text = countryID;
            var button = GetComponent<Button>();
            //button.onClick.AddListener(() => onClickAction?.Invoke(countryID));
        }

    }
}

