using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    public class UserMatchSimRules
    {
        public string version;
        public string description;
        public BowlingGateRules bowling;
        public ContactGateRules contact;
        public ResolutionGateRules resolution;

        public class BowlingGateRules
        {
            public CurveSlope bad_curve;
            public CurveSlope perfect_curve;
            public double wide_percent_of_bad;
        }

        public class ContactGateRules
        {
            public double[] base_danger_by_agg;
            public double shield_slope;
            public List<RatingBandBonus> rating_band_bonus;
            public double perfect_ball_risk_bonus;
            public double bad_ball_risk_bonus;
            public double[] risk_floor_by_agg;
            public double risk_cap;
            public double edge_share_of_errors;
            public List<ContactWeightsRule> contact_weights;
        }

        public class ResolutionGateRules
        {
            public CurveStep slip_presence_curve;
            public CurveStep boundary_presence_curve;
            public CurveSlope catch_success_curve;
            public double edge_carry_chance_bat_agg_low;
            public double edge_carry_chance_bat_agg_high;
            public ChoppedOnRules chopped_on;
            public double miss_bowled_chance_perfect;
            public double miss_bowled_chance_other;
            public RunWeights edge_runs;
            public RunWeights defensive_runs;
            public RunWeights ground_packed_runs;
            public RunWeights ground_loose_runs;
            public RunWeights loft_with_boundary_runs;
            public RunWeights loft_no_boundary_runs;
            public RunWeights perfect_timing_with_boundary_runs;
            public RunWeights perfect_timing_no_boundary_runs;
            public double perfect_timing_pick_out_chance;
        }

        public class CurveSlope
        {
            public double base_value;
            public double slope;
            public double min;
            public double max;
        }

        public class CurveStep
        {
            public double base_value;
            public double step;
            public double min;
            public double max;
        }

        public class RatingBandBonus
        {
            public int min;
            public int max;
            public double bonus;
        }

        public class ContactWeightsRule
        {
            public string ball_type;
            public string phase;
            public int bat_agg;
            public ShotTypeWeights weights;
        }

        public class ShotTypeWeights
        {
            public int defensive;
            public int ground;
            public int loft;
            public int perfect_timing;
        }

        public class RunWeights
        {
            public int r0;
            public int r1;
            public int r2;
            public int r3;
            public int r4;
            public int r6;
        }

        public class ChoppedOnRules
        {
            public ChoppedOnBase base_by_ball_type;
            public double[] add_by_bat_agg;
            public double soft_hands_multiplier;
            public double cap;
        }

        public class ChoppedOnBase
        {
            public double bad;
            public double good;
            public double perfect;
        }
    }
}
