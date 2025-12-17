using System;
using System.Collections.Generic;

namespace CricketSim.Model
{
    public class World
    {
        public DateTime CurrentDate { get; set; }
        public DateTime WorldStartDate { get; set; }
        public List<string> CountryIdList { get; set; }
        public List<Contract> Contracts { get; set; }

        public int GetSeasonForDate(DateTime date)
        {
            if (WorldStartDate == default)
            {
                return 0;
            }

            var seasonNumber = (date.Year - WorldStartDate.Year) + 1;
            return seasonNumber < 0 ? 0 : seasonNumber;
        }

        public int GetCurrentSeason()
        {
            return GetSeasonForDate(CurrentDate);
        }
    }
}

