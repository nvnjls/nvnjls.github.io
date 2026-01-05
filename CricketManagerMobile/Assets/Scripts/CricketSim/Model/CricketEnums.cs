namespace CricketSim.Model
{

    public enum CricketLeagues
    {
        Amateur,
        SemiPro,
        Professional,
        Premier
    }

    public enum BattingPosition
    {
        TopOrder,
        MiddleOrder,
        LowerOrder,
    }

    public enum BattingTraits
    {
        SeamHunter,
        SpinDestroyer,
        RunMachine, // chance to convert 1's into 2's
        TheWall, // chance of getting out decreased
        PowerHitter, // chance of hitting boundaries increased       
    }

    public enum BowlingTraits
    {
        HomePerformer,
        OverseasPerformer,
        UniqueBowlingStyle,
        PartnershipBreaker,
        EconomyMaster,

    }

    public enum FieldingTraits
    {
        SafeHands, // reduces chance of dropping catches
        AgileMover, // decrease chance of 2s and 3s
        GunFielder, // increase chance of run outs
        SharpFielder, // decrease chance of 4s
        Diver, // increase chance of taking difficult catches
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
        Bowler,
        AllRounder,
        WicketKeeper
    }

    public enum BowlingStyle
    {
        Spin,
        Pace
    }

    public enum SpinType
    {
        OffSpin,
        LegSpin,
    }

    public enum PaceType
    {
        Fast,
        MediumFast,
        Medium,
        Slow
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

    public enum InningsPhase
    {
        Powerplay,
        Mid,
        Death
    }

    public enum BallType
    {
        Bad,
        Good,
        Perfect
    }

    public enum ShotType
    {
        Defensive,
        Ground,
        Loft,
        PerfectTiming
    }

    public enum ContactErrorType
    {
        Edge,
        Miss
    }

}
