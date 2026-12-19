using System;
using System.Collections.Generic;
using UnityEngine;

namespace Production
{
    [CreateAssetMenu(fileName = "GamePhases", menuName = "Cricket Manager/Production/Game Phases")]
    public sealed class GamePhases : ScriptableObject
    {
        [TextArea(2, 5)] public string Direction;
        public List<GamePhase> Phases = new();

        public int FeatureCount
        {
            get
            {
                var count = 0;
                foreach (var phase in Phases)
                {
                    count += phase?.Features?.Count ?? 0;
                }

                return count;
            }
        }

        public int CompletedFeatureCount
        {
            get
            {
                var count = 0;
                foreach (var phase in Phases)
                {
                    if (phase?.Features == null)
                    {
                        continue;
                    }

                    foreach (var feature in phase.Features)
                    {
                        if (feature != null && feature.Completed)
                        {
                            count++;
                        }
                    }
                }

                return count;
            }
        }
    }

    [Serializable]
    public sealed class GamePhase
    {
        public string Name;
        public PhasePriority Priority;
        [TextArea(2, 5)] public string Goal;
        public List<PhaseFeature> Features = new();
    }

    [Serializable]
    public sealed class PhaseFeature
    {
        public string Name;
        [TextArea(1, 4)] public string AcceptanceCriteria;
        public bool Completed;
    }

    public enum PhasePriority
    {
        Critical,
        High,
        Medium,
        Low,
        PostLaunch
    }
}
