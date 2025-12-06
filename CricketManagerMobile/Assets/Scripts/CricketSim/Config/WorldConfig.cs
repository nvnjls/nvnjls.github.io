using System;
using System.Collections.Generic;
using CricketSim.GameWorld;

namespace CricketSim.Config
{
    public class WorldConfig
    {
        public float RetirementRatePerYear;
        public float EmergenceRatePerYear;
        public Dictionary<int, float> EmergenceAgeWeights = new Dictionary<int, float>();
        public Dictionary<int, float> BaseRetirementChanceByAge = new Dictionary<int, float>();
        public Dictionary<Rarity, float> RetirementRarityModifier = new Dictionary<Rarity, float>();
        public float RetirementChanceGlobalTuner;
        public Dictionary<Rarity, float> EmergenceRarityWeights = new Dictionary<Rarity, float>();
        public Dictionary<Rarity, Tuple<float, float>> DeclineFloorRanges = new Dictionary<Rarity, Tuple<float, float>>();
        public float FreeAgentTargetRatioPerCountry;
        public int MaxUnemployedSeasonsBeforeRetire;
        public Dictionary<string, CountryConfig> CountryConfigs = new Dictionary<string, CountryConfig>();
        public List<string> CountryIds = new List<string>();

        public static readonly List<string> DefaultCountryIds = new List<string>
        {
            "India",
            "Australia",
            "England",
            "Pakistan",
            "NewZealand",
            "SouthAfrica",
            "SriLanka",
            "Bangladesh",
            "WestIndies",
            "Afghanistan",
            "Ireland",
            "Zimbabwe"
        };

        public static WorldConfig CreateDefault()
        {
            var config = new WorldConfig();
            config.CountryIds = new List<string>(DefaultCountryIds);

            config.RetirementRatePerYear = 0.06f;
            config.EmergenceRatePerYear = 0.06f;

            config.EmergenceAgeWeights[18] = 0.40f;
            config.EmergenceAgeWeights[19] = 0.25f;
            config.EmergenceAgeWeights[20] = 0.20f;
            config.EmergenceAgeWeights[21] = 0.10f;
            config.EmergenceAgeWeights[22] = 0.05f;

            config.BaseRetirementChanceByAge[34] = 0.20f;
            config.BaseRetirementChanceByAge[35] = 0.40f;
            config.BaseRetirementChanceByAge[36] = 1.00f;

            config.RetirementRarityModifier[Rarity.Common] = 0.10f;
            config.RetirementRarityModifier[Rarity.Rare] = 0.00f;
            config.RetirementRarityModifier[Rarity.Epic] = -0.05f;
            config.RetirementRarityModifier[Rarity.Legendary] = -0.10f;

            config.RetirementChanceGlobalTuner = 1.0f;

            config.EmergenceRarityWeights[Rarity.Common] = 0.70f;
            config.EmergenceRarityWeights[Rarity.Rare] = 0.20f;
            config.EmergenceRarityWeights[Rarity.Epic] = 0.09f;
            config.EmergenceRarityWeights[Rarity.Legendary] = 0.01f;

            config.DeclineFloorRanges[Rarity.Common] = new Tuple<float, float>(0.60f, 0.70f);
            config.DeclineFloorRanges[Rarity.Rare] = new Tuple<float, float>(0.65f, 0.75f);
            config.DeclineFloorRanges[Rarity.Epic] = new Tuple<float, float>(0.70f, 0.80f);
            config.DeclineFloorRanges[Rarity.Legendary] = new Tuple<float, float>(0.80f, 0.85f);

            config.FreeAgentTargetRatioPerCountry = 0.08f;
            config.MaxUnemployedSeasonsBeforeRetire = 3;

            AddCountryConfigs(config);

            return config;
        }

        private static void AddCountryConfigs(WorldConfig config)
        {
            config.CountryConfigs["India"] = CreateCountryConfig(
                "India",
                0.36f, 0.24f, 0.24f, 0.16f,
                0.35f, 0.45f, 0.20f,
                0.40f, 0.60f,
                0.40f, 0.60f);

            config.CountryConfigs["Australia"] = CreateCountryConfig(
                "Australia",
                0.34f, 0.30f, 0.22f, 0.14f,
                0.36f, 0.44f, 0.20f,
                0.65f, 0.35f,
                0.65f, 0.35f);

            config.CountryConfigs["England"] = CreateCountryConfig(
                "England",
                0.33f, 0.29f, 0.23f, 0.15f,
                0.34f, 0.46f, 0.20f,
                0.60f, 0.40f,
                0.60f, 0.40f);

            config.CountryConfigs["Pakistan"] = CreateCountryConfig(
                "Pakistan",
                0.32f, 0.30f, 0.24f, 0.14f,
                0.34f, 0.46f, 0.20f,
                0.55f, 0.45f,
                0.55f, 0.45f);

            config.CountryConfigs["NewZealand"] = CreateCountryConfig(
                "NewZealand",
                0.34f, 0.28f, 0.24f, 0.14f,
                0.35f, 0.45f, 0.20f,
                0.60f, 0.40f,
                0.60f, 0.40f);

            config.CountryConfigs["SouthAfrica"] = CreateCountryConfig(
                "SouthAfrica",
                0.33f, 0.31f, 0.22f, 0.14f,
                0.34f, 0.46f, 0.20f,
                0.68f, 0.32f,
                0.68f, 0.32f);

            config.CountryConfigs["SriLanka"] = CreateCountryConfig(
                "SriLanka",
                0.35f, 0.26f, 0.24f, 0.15f,
                0.36f, 0.44f, 0.20f,
                0.40f, 0.60f,
                0.42f, 0.58f);

            config.CountryConfigs["Bangladesh"] = CreateCountryConfig(
                "Bangladesh",
                0.35f, 0.25f, 0.25f, 0.15f,
                0.36f, 0.44f, 0.20f,
                0.35f, 0.65f,
                0.40f, 0.60f);

            config.CountryConfigs["WestIndies"] = CreateCountryConfig(
                "WestIndies",
                0.33f, 0.31f, 0.22f, 0.14f,
                0.35f, 0.45f, 0.20f,
                0.70f, 0.30f,
                0.70f, 0.30f);

            config.CountryConfigs["Afghanistan"] = CreateCountryConfig(
                "Afghanistan",
                0.32f, 0.27f, 0.26f, 0.15f,
                0.34f, 0.46f, 0.20f,
                0.30f, 0.70f,
                0.35f, 0.65f);

            config.CountryConfigs["Ireland"] = CreateCountryConfig(
                "Ireland",
                0.34f, 0.28f, 0.24f, 0.14f,
                0.35f, 0.45f, 0.20f,
                0.55f, 0.45f,
                0.55f, 0.45f);

            config.CountryConfigs["Zimbabwe"] = CreateCountryConfig(
                "Zimbabwe",
                0.34f, 0.27f, 0.25f, 0.14f,
                0.35f, 0.45f, 0.20f,
                0.45f, 0.55f,
                0.45f, 0.55f);
        }

        private static CountryConfig CreateCountryConfig(
            string country,
            float batsmanWeight,
            float bowlerWeight,
            float allRounderWeight,
            float wicketKeeperWeight,
            float openerWeight,
            float middleOrderWeight,
            float finisherWeight,
            float fastBowlingWeight,
            float spinBowlingWeight,
            float fastAllRounderWeight,
            float spinAllRounderWeight)
        {
            var config = new CountryConfig();
            config.CountryId = country;

            config.RoleWeights[PlayerRole.Batsman] = batsmanWeight;
            config.RoleWeights[PlayerRole.Bowler] = bowlerWeight;
            config.RoleWeights[PlayerRole.AllRounder] = allRounderWeight;
            config.RoleWeights[PlayerRole.WicketKeeper] = wicketKeeperWeight;

            config.BatsmanSubroleWeights[BatsmanSubrole.Opener] = openerWeight;
            config.BatsmanSubroleWeights[BatsmanSubrole.MiddleOrder] = middleOrderWeight;
            config.BatsmanSubroleWeights[BatsmanSubrole.Finisher] = finisherWeight;

            config.BowlerSubroleWeights[BowlerSubrole.Fast] = fastBowlingWeight;
            config.BowlerSubroleWeights[BowlerSubrole.Spin] = spinBowlingWeight;

            config.AllRounderSubroleWeights[AllRounderSubrole.FastAR] = fastAllRounderWeight;
            config.AllRounderSubroleWeights[AllRounderSubrole.SpinAR] = spinAllRounderWeight;

            return config;
        }
    }
}
