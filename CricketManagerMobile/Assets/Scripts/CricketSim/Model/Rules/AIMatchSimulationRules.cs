using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    public class AIMatchSimulationRules
    {
        public string version;
        public string description;
        public double no_result_chance;

        public TeamStrengthRules team_strength;
        public InningsRules innings;
        public TaglineRules taglines;
        public OtherLeagueSimulationRules other_league_simulation;
        public PlayerStatsRules player_stats;
        public PerformanceConstraints performance_constraints;

        public class TeamStrengthRules
        {
            public TeamStrengthWeights weights;
            public WinProbabilityRules win_probability;
        }

        public class TeamStrengthWeights
        {
            public double batting;
            public double bowling;
            public double fielding;
        }

        public class WinProbabilityRules
        {
            public double @base;
            public double delta_divisor;
            public double min;
            public double max;
        }

        public class InningsRules
        {
            public FirstInningsRules first_innings;
            public SecondInningsRules second_innings;
        }

        public class FirstInningsRules
        {
            public int[] base_runs_range;
            public FirstInningsAdjustments adjustments;
            public int[] final_runs_clamp;
            public int[] all_out_balls_remaining_range;
            public List<WicketsByRunsRule> wickets_by_runs;
        }

        public class FirstInningsAdjustments
        {
            public double bat_vs_bowl_multiplier;
            public double fielding_multiplier;
            public int[] random_noise;
        }

        public class WicketsByRunsRule
        {
            public int if_runs_below;
            public int[] if_runs_between;
            public int if_runs_above;
            public int[] wickets_range;
        }

        public class SecondInningsRules
        {
            public ChasingWinRules if_chasing_wins;
            public ChasingLoseRules if_chasing_loses;
        }

        public class ChasingWinRules
        {
            public string runs;
            public int[] wickets_range;
            public int[] balls_remaining_range;
        }

        public class ChasingLoseRules
        {
            public int[] runs_deficit_range;
            public int[] wickets_range;
            public int[] balls_remaining_range;
        }

        public class TaglineRules
        {
            public string type;
            public TaglineTextRules rules;
            public TaglineSelectionRules selection;
        }

        public class TaglineTextRules
        {
            public string defended;
            public string chased;
            public string chased_with_balls;
        }

        public class TaglineSelectionRules
        {
            public bool use_balls_remaining_when_chasing;
        }

        public class OtherLeagueSimulationRules
        {
            public int[] win_by_runs_range;
            public int[] win_by_wickets_range;
        }

        public class PlayerStatsRules
        {
            public GlobalRules global_rules;
            public SelectionBiasRules selection_bias;
            public BattingRules batting;
            public BowlingRules bowling;
        }

        public class GlobalRules
        {
            public bool matches_increment_for_all_xi;
            public bool stat_updates_only_for_selected_players;
            public int[] involved_players_per_team_range;
        }

        public class SelectionBiasRules
        {
            public List<string> batting_roles_preference;
            public List<string> bowling_roles_preference;
        }

        public class BattingRules
        {
            public int[] contributors_range;
            public int[] team_run_contribution_percent;
            public TopScorerRules top_scorer;
            public OtherBattersRules other_batters;
            public BoundaryRules boundaries;
            public MilestoneRules milestones;
        }

        public class TopScorerRules
        {
            public int[] run_share_percent;
            public int max_runs_cap;
            public int[] strike_rate_range;
            public double not_out_chance_if_team_wickets_leq_7;
        }

        public class OtherBattersRules
        {
            public int[] run_share_percent;
            public int[] strike_rate_range;
        }

        public class BoundaryRules
        {
            public double[] fours_ratio;
            public double[] sixes_ratio;
        }

        public class MilestoneRules
        {
            public int half_century_runs;
            public int century_runs;
        }

        public class BowlingRules
        {
            public int[] contributors_range;
            public bool ensure_min_contributors_for_wickets;
            public string overflow_strategy;
            public int fixed_overs_per_bowler;
            public WicketDistributionRules wicket_distribution;
            public EconomyRangeRules economy_ranges;
            public FiveWicketHaulRules five_wicket_haul;
        }

        public class WicketDistributionRules
        {
            public int[] strike_bowler_percent;
            public int max_typical_wickets;
        }

        public class EconomyRangeRules
        {
            public double[] good;
            public double[] average;
            public double[] expensive;
        }

        public class FiveWicketHaulRules
        {
            public bool enabled;
            public FiveWicketConditions conditions;
            public double probability;
        }

        public class FiveWicketConditions
        {
            public int opponent_runs_below;
            public bool opponent_all_out;
        }

        public class PerformanceConstraints
        {
            public bool no_ball_by_ball;
            public bool no_scorecard_ui_dependency;
            public bool no_tick_based_execution;
            public bool batch_simulation;
            public string expected_complexity;
        }
    }
}
