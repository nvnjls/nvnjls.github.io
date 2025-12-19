using System.Collections.Generic;
using System.Linq;
using CORE.Randomness;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public class NationalitySelector
    {
        private readonly IRandomizer _rng;
        private readonly string _homeCountryId;
        private readonly int _minForeign;
        private readonly Dictionary<string, CountryPlayerNames> _namesByCountry;
        private readonly List<string> _foreignCountries;

        public NationalitySelector(IRandomizer rng, CountryRules countryRules, string homeCountryId, CountryPlayerNames homeNames, int minForeign)
        {
            _rng = rng;
            _homeCountryId = homeCountryId;
            _minForeign = minForeign;
            _namesByCountry = BuildNamesByCountry(countryRules, homeCountryId, homeNames);
            _foreignCountries = _namesByCountry.Keys.Where(id => id != homeCountryId).ToList();
        }

        public (string countryId, CountryPlayerNames names) PickPlayerCountry(RosterCounters counters, int currentCount, int rosterSize)
        {
            var foreignCount = counters.ForeignCount;
            var needForeign = foreignCount < _minForeign && _foreignCountries.Count > 0;
            var remainingSlots = rosterSize - currentCount;
            var mustTakeForeign = needForeign && (remainingSlots <= (_minForeign - foreignCount));

            bool IsForbiddenPair(string home, string candidate)
            {
                if (string.IsNullOrWhiteSpace(home) || string.IsNullOrWhiteSpace(candidate)) return false;
                return (home == "IND" && candidate == "PAK") || (home == "PAK" && candidate == "IND");
            }

            var eligibleForeign = _foreignCountries.Where(f => !IsForbiddenPair(_homeCountryId, f)).ToList();

            string pickId;
            if ((mustTakeForeign || needForeign) && eligibleForeign.Count > 0)
            {
                pickId = _rng.PickOne(eligibleForeign);
            }
            else
            {
                pickId = _homeCountryId;
            }

            if (!_namesByCountry.TryGetValue(pickId, out var names) || names == null)
            {
                names = PlayerNameProvider.Load(pickId);
                _namesByCountry[pickId] = names;
            }

            return (pickId, names);
        }

        private static Dictionary<string, CountryPlayerNames> BuildNamesByCountry(CountryRules countryRules, string homeCountryId, CountryPlayerNames homeNames)
        {
            var map = new Dictionary<string, CountryPlayerNames>();
            if (!string.IsNullOrWhiteSpace(homeCountryId))
            {
                map[homeCountryId] = homeNames ?? PlayerNameProvider.Load(homeCountryId);
            }

            foreach (var profile in countryRules?.CountryProfiles ?? new List<CountryProfileRules>())
            {
                if (string.IsNullOrWhiteSpace(profile.CountryId)) continue;
                if (map.ContainsKey(profile.CountryId)) continue;
                map[profile.CountryId] = PlayerNameProvider.Load(profile.CountryId);
            }

            return map;
        }
    }
}
