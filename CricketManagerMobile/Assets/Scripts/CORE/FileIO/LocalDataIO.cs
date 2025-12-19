
using System.IO;
using UnityEngine;
using System;
using System.Text;
using CORE.Serialization.Json;
namespace CORE.FileIO
{
    public class LocalDataIO
    {

        public static void Save<T>(T data, string folderName, string fileName)
        {
            EncryptAndSave(data, folderName, fileName);
            SavePlainJsonDebug(data, folderName, fileName);
        }

        public static T Load<T>(string folderName, string fileName) where T : class
        {
            return DecryptAndLoad<T>(folderName, fileName);
        }

        private static void EncryptAndSave<T>(T data, string folderName, string fileName)
        {
            string filePath = GetFilePath(folderName, fileName);
            string base64Key = GetSavedKey();

            try
            {
                string json = NavJson.ToJson(data);
                Debug.Log("data to be saved: " + json);
                var bytes = Cipher.Encrypt(json, base64Key);
                File.WriteAllBytes(filePath, bytes);
            }
            catch (IOException e)
            {
                Debug.LogError($"Failed to save file at {filePath}. Error: {e.Message}");
            }
        }

        private static T DecryptAndLoad<T>(string folderName, string fileName)
        {
            string filePath = GetFilePath(folderName, fileName);
            string base64Key = GetSavedKey();

            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"File not found at {filePath}");
                return default;
            }

            try
            {
                var raw = File.ReadAllBytes(filePath);
                string json = Cipher.Decrypt(raw, base64Key);
                T data = NavJson.FromJson<T>(json);
                Debug.Log($"Data loaded from: {filePath}");
                return data;
            }
            catch (IOException e)
            {
                Debug.LogError($"Failed to load file from {filePath}. Error: {e.Message}");
                return default;
            }
        }

        private static string GetSavedKey()
        {
            const string ppk = "GameId";
            const string keyFileName = ".encryption.key";

            // Prefer PlayerPrefs, but also persist to disk as a backup so the same key survives prefs resets.
            if (PlayerPrefs.HasKey(ppk))
            {
                return PlayerPrefs.GetString(ppk);
            }

            // Attempt to read a previously saved key file if PlayerPrefs were cleared.
            var keyFilePath = Path.Combine(Application.persistentDataPath, keyFileName);
            if (File.Exists(keyFilePath))
            {
                try
                {
                    var fileKey = File.ReadAllText(keyFilePath);
                    PlayerPrefs.SetString(ppk, fileKey);
                    PlayerPrefs.Save();
                    return fileKey;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[LocalDataIO] Failed reading key file at {keyFilePath}: {e.Message}");
                }
            }

            // Generate and persist a new key.
            var key = Cipher.GenerateBase64Key();
            PlayerPrefs.SetString(ppk, key);
            PlayerPrefs.Save();
            try
            {
                File.WriteAllText(keyFilePath, key);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[LocalDataIO] Failed writing key file at {keyFilePath}: {e.Message}");
            }
            return key;
        }

        private static string GetFilePath(string folderName, string fileName)
        {
            // converting folder and file names to non readable strings using base64 strings
            string folderPath = Path.Combine(Application.persistentDataPath, Convert.ToBase64String(Encoding.UTF8.GetBytes(folderName)));
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                Debug.Log($"Folder created at: {folderPath}");
            }
            return Path.Combine(folderPath, Convert.ToBase64String(Encoding.UTF8.GetBytes(fileName)));

        }

        public static T LoadDefault<T>(string resourcesPath) where T : class, new()
        {
            var normalizedPath = NormalizeResourcesPath(resourcesPath);
            var textAsset = Resources.Load<TextAsset>(normalizedPath);
            if (textAsset == null)
            {
                Debug.LogWarning($"[LocalDataIO] Default resource not found at Resources/{normalizedPath}.json, returning new {typeof(T).Name}.");
                return new T();
            }

            try
            {
                return NavJson.FromJson<T>(textAsset.text);
            }
            catch (Exception e)
            {
                Debug.LogError($"[LocalDataIO] Failed to parse default resource at {normalizedPath}: {e.Message}");
                return new T();
            }
        }

        private static string NormalizeResourcesPath(string resourcesPath)
        {
            if (string.IsNullOrWhiteSpace(resourcesPath))
            {
                return resourcesPath;
            }

            var path = resourcesPath.Replace("\\", "/").TrimStart('/');
            const string resourcesPrefix = "Resources/";
            if (path.StartsWith(resourcesPrefix, StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring(resourcesPrefix.Length);
            }

            return path;
        }
        /// <summary>
        /// Writes a human-readable JSON copy to disk without encryption for debugging.
        /// Stored under persistentDataPath/Debug/{folderName}/{fileName}.json
        /// </summary>
        private static void SavePlainJsonDebug<T>(T data, string folderName, string fileName)
        {
            if (data == null)
            {
                return;
            }

            var folderPath = Path.Combine(Application.persistentDataPath, "Debug", folderName);
            Directory.CreateDirectory(folderPath);
            var path = Path.Combine(folderPath, $"{fileName}.json");
            try
            {
                var json = NavJson.ToJson(data);
                File.WriteAllText(path, json, Encoding.UTF8);
                Debug.Log($"[LocalDataIO] Debug plain JSON saved to: {path}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[LocalDataIO] Failed writing debug JSON at {path}: {e.Message}");
            }
        }

    }
}
