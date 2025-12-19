using CORE.FileIO;

namespace Game.Generation
{
    public static class PlayerNameProvider
    {
        public static CountryPlayerNames Load(string countryId)
        {
            var path = $"Json/CountryData/{countryId}/PlayerNames";
            var names = LocalDataIO.LoadDefault<CountryPlayerNames>(path);
            if (names == null)
            {
                names = new CountryPlayerNames
                {
                    FirstNames = new() { "Alex", "Jamie", "Sam", "Chris" },
                    LastNames = new() { "Smith", "Patel", "Khan", "Brown" }
                };
            }
            return names;
        }
    }
}
