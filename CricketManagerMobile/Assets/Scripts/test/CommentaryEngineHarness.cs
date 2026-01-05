using System.Collections.Generic;
using Commentary;
using CricketSim.Model;
using UnityEngine;

public class CommentaryEngineHarness : MonoBehaviour
{
    [SerializeField] private string _matchId = "match-001";
    [SerializeField] private bool _runOnStart = true;

    private void Start()
    {
        if (!_runOnStart)
        {
            return;
        }

        var config = CommentaryConfig.LoadFromResources("Json/Commentary/commentary_templates");
        var engine = new CommentaryEngine(config, _matchId);

        var samples = new List<Delivery>
        {
            new Delivery
            {
                Innings = 1,
                Over = 0,
                BallInOver = 0,
                BallType = BallType.Bad,
                ShotType = ShotType.Defensive,
                ErrorType = ContactErrorType.Miss,
                IsWide = true,
                IsWicket = false,
                Runs = 1,
                Dismissal = DismissalType.Bowled,
                BatAggression = 2,
                FieldAggression = 3
            },
            new Delivery
            {
                Innings = 1,
                Over = 1,
                BallInOver = 2,
                BallType = BallType.Perfect,
                ShotType = ShotType.Defensive,
                ErrorType = ContactErrorType.Miss,
                IsWide = false,
                IsWicket = true,
                Runs = 0,
                Dismissal = DismissalType.Bowled,
                BatAggression = 2,
                FieldAggression = 4
            },
            new Delivery
            {
                Innings = 1,
                Over = 2,
                BallInOver = 5,
                BallType = BallType.Good,
                ShotType = ShotType.Loft,
                ErrorType = ContactErrorType.Edge,
                IsWide = false,
                IsWicket = true,
                Runs = 0,
                Dismissal = DismissalType.Caught,
                BatAggression = 5,
                FieldAggression = 5
            },
            new Delivery
            {
                Innings = 1,
                Over = 3,
                BallInOver = 1,
                BallType = BallType.Bad,
                ShotType = ShotType.Loft,
                ErrorType = ContactErrorType.Miss,
                IsWide = false,
                IsWicket = false,
                Runs = 6,
                Dismissal = DismissalType.Bowled,
                BatAggression = 5,
                FieldAggression = 2
            },
            new Delivery
            {
                Innings = 1,
                Over = 4,
                BallInOver = 3,
                BallType = BallType.Good,
                ShotType = ShotType.Ground,
                ErrorType = ContactErrorType.Miss,
                IsWide = false,
                IsWicket = false,
                Runs = 4,
                Dismissal = DismissalType.Bowled,
                BatAggression = 3,
                FieldAggression = 3
            },
            new Delivery
            {
                Innings = 1,
                Over = 6,
                BallInOver = 4,
                BallType = BallType.Perfect,
                ShotType = ShotType.Defensive,
                ErrorType = ContactErrorType.Miss,
                IsWide = false,
                IsWicket = false,
                Runs = 0,
                Dismissal = DismissalType.Bowled,
                BatAggression = 1,
                FieldAggression = 4
            },
            new Delivery
            {
                Innings = 1,
                Over = 7,
                BallInOver = 1,
                BallType = BallType.Good,
                ShotType = ShotType.Loft,
                ErrorType = ContactErrorType.Miss,
                IsWide = false,
                IsWicket = false,
                Runs = 0,
                Dismissal = DismissalType.Bowled,
                BatAggression = 4,
                FieldAggression = 5
            },
            new Delivery
            {
                Innings = 1,
                Over = 8,
                BallInOver = 2,
                BallType = BallType.Good,
                ShotType = ShotType.Ground,
                ErrorType = ContactErrorType.Miss,
                IsWide = false,
                IsWicket = false,
                Runs = 1,
                Dismissal = DismissalType.Bowled,
                BatAggression = 3,
                FieldAggression = 2
            },
            new Delivery
            {
                Innings = 1,
                Over = 8,
                BallInOver = 3,
                BallType = BallType.Good,
                ShotType = ShotType.Ground,
                ErrorType = ContactErrorType.Miss,
                IsWide = false,
                IsWicket = false,
                Runs = 2,
                Dismissal = DismissalType.Bowled,
                BatAggression = 3,
                FieldAggression = 2
            },
            new Delivery
            {
                Innings = 1,
                Over = 8,
                BallInOver = 4,
                BallType = BallType.Good,
                ShotType = ShotType.Ground,
                ErrorType = ContactErrorType.Miss,
                IsWide = false,
                IsWicket = false,
                Runs = 3,
                Dismissal = DismissalType.Bowled,
                BatAggression = 3,
                FieldAggression = 2
            }
        };

        foreach (var delivery in samples)
        {
            var commentary = engine.Generate(delivery);
            Debug.Log(commentary);
        }
    }
}
