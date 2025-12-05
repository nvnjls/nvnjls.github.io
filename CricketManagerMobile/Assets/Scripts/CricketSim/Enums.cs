namespace CricketSim
{
    public enum LeagueTier
    {
        Amateur = 4,
        SemiPro = 3,
        Professional = 2,
        Premier = 1
    }

    public enum CompetitionType
    {
        DomesticLeague,
        DomesticPlayoffs,
        ChampionsLeague
    }

    public enum MatchStage
    {
        League,
        PlayoffQualifier1,
        PlayoffEliminator,
        PlayoffQualifier2,
        PlayoffFinal,
        ChampionsQuarterfinal,
        ChampionsSemifinal,
        ChampionsFinal
    }
}
