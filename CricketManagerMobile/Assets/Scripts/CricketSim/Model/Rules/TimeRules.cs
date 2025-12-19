using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class TimeRules
    {
        public DateTime WorldStartDate { get; set; }
        public CalendarRules Calendar { get; set; }
    }
}
