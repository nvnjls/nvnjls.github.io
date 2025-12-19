using System.Collections.Generic;

namespace Game.Generation
{
    public class CountryPlayerNames
    {
        public List<string> FirstNames { get; set; } = new();
        public List<string> LastNames { get; set; } = new();

        // Support camelCase keys from JSON.
        public List<string> firstNames { get => FirstNames; set => FirstNames = value; }
        public List<string> lastNames { get => LastNames; set => LastNames = value; }
    }
}
