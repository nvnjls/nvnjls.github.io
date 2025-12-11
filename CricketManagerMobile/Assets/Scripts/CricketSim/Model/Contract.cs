using System;

namespace CricketSim.Model
{
    public sealed class Contract
    {
        public int Id;
        public int PlayerId;
        public int TeamId;
        public DateTime From;
        public DateTime To;   // inclusive
        public int WagesPerSeason;

        // You can add clauses later (release, minimum fee, etc.)

        // Season dates are treated as inclusive.
        public bool IsActive(DateTime onDate)
        {
            return onDate >= From && onDate <= To;
        }

        public bool IsActive()
        {
            return IsActive(DateTime.UtcNow);
        }
    }
}
