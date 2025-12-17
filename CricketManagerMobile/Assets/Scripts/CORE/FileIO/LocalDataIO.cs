
using System.IO;
using UnityEngine;
using System;
using System.Text;
using CORE.Serialization.Json;
namespace CORE.FileIO
{
    public class LocalDataIO
    {
        public static void EncryptAndSave<T>(T data, string folderName, string fileName)
        {
            string filePath = GetFilePath(folderName, fileName);
            string base64Key = GetSavedKey();

            try
            {
                string json = NavJson.ToJson(data);
                byte[] encryptedData = Cipher.Encrypt(json, base64Key);
                File.WriteAllBytes(filePath, encryptedData);
                Debug.Log($"Data saved to: {filePath}");
            }
            catch (IOException e)
            {
                Debug.LogError($"Failed to save file at {filePath}. Error: {e.Message}");
            }
        }

        public static object DecryptAndLoad(Type type, string folderName, string fileName)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));
            string filePath = GetFilePath(folderName, fileName);
            string base64Key = GetSavedKey();

            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"[LocalDataIO] File not found at {filePath}");
                return null;
            }

            try
            {
                string json = Cipher.Decrypt(File.ReadAllBytes(filePath), base64Key);
                return NavJson.FromJson(json, type);
            }
            catch (IOException e)
            {
                Debug.LogError($"Failed to load file from {filePath}. Error: {e.Message}");
                return null;
            }
            catch (Exception e)
            {
                Debug.LogError($"[LocalDataIO] Failed to decrypt/deserialize file at {filePath}: {e.Message}");
                return null;
            }
        }

        public static T DecryptAndLoad<T>(string folderName, string fileName)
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
                string json = Cipher.Decrypt(File.ReadAllBytes(filePath), base64Key);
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

        public static T LoadDefault<T>(string resourcesPath) where T : class
        {
            var textAsset = Resources.Load<TextAsset>(resourcesPath);
            if (textAsset == null)
            {
                Debug.LogError($"[LocalDataIO] Default resource not found at Resources/{resourcesPath}.json");
                return null;
            }

            try
            {
                return NavJson.FromJson<T>(textAsset.text);
            }
            catch (Exception e)
            {
                Debug.LogError($"[LocalDataIO] Failed to parse default resource at {resourcesPath}: {e.Message}");
                return null;
            }
        }

    }
}
