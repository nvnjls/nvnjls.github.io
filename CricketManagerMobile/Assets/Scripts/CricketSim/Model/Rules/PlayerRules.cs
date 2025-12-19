using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class PlayerRules
    {
        public string SchemaVersion { get; set; }
        public AgeRules AgeRules { get; set; }
        public RarityRules RarityRules { get; set; }
        public SkillRules SkillRules { get; set; }
        public TraitsRules TraitsRules { get; set; }
        public RetirementRules RetirementRules { get; set; }
        public GenerationContextsRules GenerationContexts { get; set; }
        public VacancyFillPolicyRules VacancyFillPolicy { get; set; }
    }
}
