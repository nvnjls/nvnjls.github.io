using System;
using System.IO;
using Utils.Serialization.Json;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Provides JSON persistence helpers for the world model.
    /// </summary>
    public static class WorldSerializer
    {
        /// <summary>
        /// Saves the world to disk at the provided path using NavJson.
        /// </summary>
        public static void Save(World world, string path, bool prettyPrint = true, string indent = "  ")
        {
            if (world == null) throw new ArgumentNullException(nameof(world));
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Path must be provided.", nameof(path));

            var json = NavJson.ToJson(world);
            File.WriteAllText(path, json);
        }

        /// <summary>
        /// Loads a world from disk and rebuilds cached indexes.
        /// </summary>
        public static World Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Path must be provided.", nameof(path));

            var json = File.ReadAllText(path);
            World world = NavJson.FromJson<World>(json) ?? new World();
            WorldIndexBuilder.Rebuild(world);
            return world;
        }
    }
}
