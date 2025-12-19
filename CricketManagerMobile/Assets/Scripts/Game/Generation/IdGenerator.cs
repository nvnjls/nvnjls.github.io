using System.Globalization;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public sealed class IdGenerator
    {
        private readonly StringIdFormatRules _format;
        private int _leagueSeq;
        private int _teamSeq;

        public IdGenerator(StringIdFormatRules format)
        {
            _format = format;
        }

        public string LeagueId(string countryId, CricketLeagues tier)
        {
            _leagueSeq++;
            return Apply(_format.League, countryId, tier, _leagueSeq);
        }

        public string TeamId(string countryId, CricketLeagues tier)
        {
            _teamSeq++;
            return Apply(_format.Team, countryId, tier, _teamSeq);
        }

        public string PlayerId(string countryId, int seq)
        {
            return Apply(_format.Player, countryId, CricketLeagues.Amateur, seq);
        }

        private static string Apply(string fmt, string countryId, CricketLeagues tier, int seq)
        {
            if (string.IsNullOrWhiteSpace(fmt))
            {
                return string.Empty;
            }

            var result = fmt.Replace("{countryId}", countryId);
            result = result.Replace("{tier}", tier.ToString());
            result = result.Replace("{seq:00000000}", seq.ToString("D8", CultureInfo.InvariantCulture));
            result = result.Replace("{seq:0000000}", seq.ToString("D7", CultureInfo.InvariantCulture));
            result = result.Replace("{seq:000}", seq.ToString("D3", CultureInfo.InvariantCulture));
            return result;
        }
    }
}
