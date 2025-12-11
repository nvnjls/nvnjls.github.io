namespace CricketSim.Model
{

    public enum CricketLeagues
    {
        Amateur,
        SemiPro,
        Professional,
        Elite,
        Premier
    }

    public enum PlayerTemperament
    {
        Aggressive,
        Balanced,
        Defensive
    }

    public enum BattingTraits
    {
        SeamHunter,
        SpinDestroyer,
        RunMachine, // chance to convert 1's into 2's
        TheWall, // chance of getting out decreased
        PowerHitter, // chance of hitting boundaries increased
        Opener, // performs better in power play
        MiddleOvers, // performs better in middle overs
        Finisher

    }

    public enum BowlingTraits
    {
        HomePerformer,
        OverseasPerformer,
        UniqueBowlingStyle,
        PartnershipBreaker,
        EconomyMaster,
        PowerplaySpecialist,
        DeathOverSpecialist,
        MiddleOversSpecialist
    }

    public enum CaptaincyTraits
    {
        BornLeader,
        SeamEnhancer,
        SpinEnhancer,
        BattingEnhancer,
        Lucky, // winning toss probability is 70% instead of 50%
        Egoist, // performs better if Captain, team is not effected
        BadInfluence,
        Patriot // Increases performance of same country players
    }

    public enum Specialization
    {
        BatsMan,
        SpinBowler,
        SeamBowler,
        SpinAllrounder,
        SeamAllRounder,
        WicketKeeper
    }

    public enum Weather
    {
        Sunny,
        Cloudy,
        Windy,
        Humid
    }

    public enum PitchType
    {
        Flat,
        Green,
        Dry
    }

    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

}