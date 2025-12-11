
using System.IO;
using UnityEngine;
using System;
using System.Text;
using Utils.Serialization.Json;
namespace Utils.FileIO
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
            string ppk = "GameId";
            if (PlayerPrefs.HasKey(ppk))
            {
                return PlayerPrefs.GetString(ppk);
            }

            var key = Cipher.GenerateBase64Key();
            PlayerPrefs.SetString(ppk, key);
            PlayerPrefs.Save();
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



