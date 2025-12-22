using System.Collections;
using System.Collections.Generic;
using CORE.Serialization.Json;
using UnityEngine;

namespace UI.Story
{
    public static class StoryNarrationLoader
    {
        public static List<StoryEntry> LoadFromResources(string resourcePath)
        {
            var entries = new List<StoryEntry>();
            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                Debug.LogError("[StoryNarrationLoader] Resource path is missing.");
                return entries;
            }

            var textAsset = Resources.Load<TextAsset>(resourcePath);
            if (textAsset == null)
            {
                Debug.LogError($"[StoryNarrationLoader] Narration not found at Resources/{resourcePath}.");
                return entries;
            }

            var parsed = NavJson.Deserialize<object>(textAsset.text) as Dictionary<string, object>;
            if (parsed == null)
            {
                Debug.LogError("[StoryNarrationLoader] Failed to parse narration JSON.");
                return entries;
            }

            if (parsed.TryGetValue("stories", out var listObj) && listObj is IEnumerable enumerable)
            {
                AppendEntries(enumerable, entries);
            }
            else if (TryBuildEntry(parsed, out var entry))
            {
                entries.Add(entry);
            }
            else
            {
                Debug.LogError("[StoryNarrationLoader] No valid story entries found.");
            }

            return entries;
        }

        private static void AppendEntries(IEnumerable items, List<StoryEntry> entries)
        {
            foreach (var item in items)
            {
                if (item is Dictionary<string, object> data && TryBuildEntry(data, out var entry))
                {
                    entries.Add(entry);
                }
            }
        }

        private static bool TryBuildEntry(Dictionary<string, object> data, out StoryEntry entry)
        {
            var title = GetString(data, "title");
            var description = GetString(data, "description");
            var visual = GetInt(data, "visual");

            if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(description))
            {
                entry = null;
                return false;
            }

            entry = new StoryEntry
            {
                Title = title ?? string.Empty,
                Description = description ?? string.Empty,
                VisualKey = visual
            };
            return true;
        }

        private static string GetString(Dictionary<string, object> data, string key)
        {
            if (data == null || string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            return data.TryGetValue(key, out var value) ? value?.ToString() : null;
        }

        private static int GetInt(Dictionary<string, object> data, string key)
        {
            if (data == null || string.IsNullOrWhiteSpace(key))
            {
                return -1;
            }

            if (data.TryGetValue(key, out var value) && int.TryParse(value?.ToString(), out var intValue))
            {
                return intValue;
            }

            return -1;
        }
    }
}
