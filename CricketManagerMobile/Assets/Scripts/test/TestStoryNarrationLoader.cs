using System.Collections;
using System.Collections.Generic;
using CORE.Serialization.Json;
using UnityEngine;

namespace Test.Story
{
    public static class TestStoryNarrationLoader
    {
        public static List<TestStoryEntry> LoadFromResources(string resourcePath)
        {
            var entries = new List<TestStoryEntry>();
            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                Debug.LogError("[TestStoryNarrationLoader] Resource path is missing.");
                return entries;
            }

            var textAsset = Resources.Load<TextAsset>(resourcePath);
            if (textAsset == null)
            {
                Debug.LogError($"[TestStoryNarrationLoader] Narration not found at Resources/{resourcePath}.");
                return entries;
            }

            var parsed = NavJson.Deserialize<object>(textAsset.text) as Dictionary<string, object>;
            if (parsed == null)
            {
                Debug.LogError("[TestStoryNarrationLoader] Failed to parse narration JSON.");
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
                Debug.LogError("[TestStoryNarrationLoader] No valid story entries found.");
            }

            return entries;
        }

        private static void AppendEntries(IEnumerable items, List<TestStoryEntry> entries)
        {
            foreach (var item in items)
            {
                if (item is Dictionary<string, object> data && TryBuildEntry(data, out var entry))
                {
                    entries.Add(entry);
                }
            }
        }

        private static bool TryBuildEntry(Dictionary<string, object> data, out TestStoryEntry entry)
        {
            var title = GetString(data, "title");
            var description = GetString(data, "description");
            var visual = GetString(data, "visual");

            if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(description))
            {
                entry = null;
                return false;
            }

            entry = new TestStoryEntry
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
    }
}
