using System.Collections.Generic;
using DI;
using UnityEngine;
using Utils.FileIO;

namespace UI.Onboarding
{
    /// <summary>
    /// Populates country buttons from Resources/Json/Countries on enable.
    /// </summary>
    public class CountrySelectionView : View
    {
        [SerializeField] private Transform _countryListContainer;
        [SerializeField] private GameObject _countryItemRef;

        private const string CountriesPath = "Json/Countries.json";
        private List<string> _countries;
        private readonly Queue<CountrySelectionButton> _pool = new Queue<CountrySelectionButton>();
        private readonly List<CountrySelectionButton> _active = new List<CountrySelectionButton>();

        internal void Initialize()
        {
            LoadCountries();
            PopulateButtons();
        }

        private void LoadCountries()
        {
            _countries = LocalDataIO.LoadDefault<List<string>>(CountriesPath) ?? new List<string>();

            if (_countries.Count == 0)
            {
                Debug.LogError("[CountrySelectionView] No countries loaded from local data.");
            }
        }

        private void PopulateButtons()
        {
            if (_countryListContainer == null || _countryItemRef == null)
            {
                Debug.LogError("[CountrySelectionView] List container or item prefab not assigned.");
                return;
            }

            DeactivateAll();

            foreach (var countryId in _countries)
            {
                var button = GetButtonInstance();
                var flag = LoadFlag(countryId);
                button.Initialize(flag, countryId);
                button.gameObject.SetActive(true);
                _active.Add(button);
            }
        }

        private CountrySelectionButton GetButtonInstance()
        {
            if (_pool.Count > 0)
            {
                var pooled = _pool.Dequeue();
                pooled.transform.SetParent(_countryListContainer, false);
                return pooled;
            }

            var go = Instantiate(_countryItemRef, _countryListContainer);
            var button = go.GetComponent<CountrySelectionButton>();
            if (button == null)
            {
                button = go.AddComponent<CountrySelectionButton>();
            }
            return button;
        }

        private void DeactivateAll()
        {
            foreach (var btn in _active)
            {
                btn.gameObject.SetActive(false);
                _pool.Enqueue(btn);
            }
            _active.Clear();
        }

        private Sprite LoadFlag(string countryId)
        {
            if (string.IsNullOrWhiteSpace(countryId))
            {
                return null;
            }

            var sprite = Resources.Load<Sprite>($"Textures/FlagIcons/{countryId}");
            if (sprite == null)
            {
                Debug.LogWarning($"[CountrySelectionView] Flag sprite not found for countryId {countryId} at Resources/Textures/FlagIcons/{countryId}");
            }
            return sprite;
        }

    }
}
