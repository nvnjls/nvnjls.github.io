using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        private BowlingStyle ResolveBowlingStyle(Specialization role, BowlingMix mix)
        {
            if (role != Specialization.Bowler && role != Specialization.AllRounder)
            {
                return BowlingStyle.Pace;
            }

            var pace = mix.PaceShare;
            return _rng.NextDouble(0, 1) < pace ? BowlingStyle.Pace : BowlingStyle.Spin;
        }

        private void EnsureBowlingStyleMix(List<Player> xi, List<Player> pool, PlayingXIRules rules)
        {
            var neededPace = rules.PlayingXI.BowlingStyleRequirements?.MinPaceBowlers ?? 0;
            var neededSpin = rules.PlayingXI.BowlingStyleRequirements?.MinSpinBowlers ?? 0;

            int CountStyle(BowlingStyle style) => xi.Count(p => p.BowlingStyle == style);

            void SwapIn(BowlingStyle styleNeeded, BowlingStyle styleToReplace)
            {
                if (CountStyle(styleNeeded) >= (styleNeeded == BowlingStyle.Pace ? neededPace : neededSpin))
                {
                    return;
                }

                var candidate = pool.FirstOrDefault(p => p.BowlingStyle == styleNeeded && !xi.Contains(p));
                var replace = xi.LastOrDefault(p => p.BowlingStyle == styleToReplace);
                if (candidate != null && replace != null)
                {
                    xi.Remove(replace);
                    xi.Add(candidate);
                }
            }

            SwapIn(BowlingStyle.Pace, BowlingStyle.Spin);
            SwapIn(BowlingStyle.Spin, BowlingStyle.Pace);
        }

        private struct BowlingMix
        {
            public double PaceShare;
            public double SpinShare;
        }
    }
}
