using System.Collections.Generic;
using CORE.Serialization.Json;
using UnityEngine;

namespace Commentary
{
    public class CommentaryConfig
    {
        public float addon_probability = 0.25f;
        public List<string> reaction_phrases = new List<string>();
        public List<string> context_phrases = new List<string>();

        public BallDescPool ball_desc = new BallDescPool();
        public ShotDescPool shot_desc = new ShotDescPool();
        public AggressionPool bat_style = new AggressionPool();
        public AggressionPool field_style = new AggressionPool();

        public List<TemplateGroup> wicket_templates = new List<TemplateGroup>();
        public List<string> six_templates = new List<string>();
        public List<string> four_templates = new List<string>();
        public List<string> wide_templates = new List<string>();
        public List<TemplateGroup> run_templates = new List<TemplateGroup>();
        public List<TemplateGroup> dot_templates = new List<TemplateGroup>();

        public static CommentaryConfig LoadFromResources(string resourcesPath)
        {
            if (string.IsNullOrWhiteSpace(resourcesPath))
            {
                return new CommentaryConfig();
            }

            var path = NormalizeResourcesPath(resourcesPath);
            var asset = Resources.Load<TextAsset>(path);
            if (asset == null)
            {
                Debug.LogWarning($"[CommentaryConfig] Commentary templates not found at Resources/{path}.json.");
                return new CommentaryConfig();
            }

            try
            {
                return NavJson.FromJson<CommentaryConfig>(asset.text) ?? new CommentaryConfig();
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[CommentaryConfig] Failed to parse commentary config: {ex.Message}");
                return new CommentaryConfig();
            }
        }

        private static string NormalizeResourcesPath(string resourcesPath)
        {
            var path = resourcesPath.Replace("\\", "/").TrimStart('/');
            const string resourcesPrefix = "Resources/";
            if (path.StartsWith(resourcesPrefix, System.StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring(resourcesPrefix.Length);
            }

            return path;
        }
    }

    public class BallDescPool
    {
        public List<string> bad = new List<string>();
        public List<string> good = new List<string>();
        public List<string> perfect = new List<string>();
    }

    public class ShotDescPool
    {
        public List<string> defensive = new List<string>();
        public List<string> ground = new List<string>();
        public List<string> loft = new List<string>();
        public List<string> perfect_timing = new List<string>();
    }

    public class AggressionPool
    {
        public List<string> cautious = new List<string>();
        public List<string> neutral = new List<string>();
        public List<string> attacking = new List<string>();
        public List<string> deep = new List<string>();
    }

    public class TemplateGroup
    {
        public string key;
        public List<string> templates = new List<string>();
    }
}
