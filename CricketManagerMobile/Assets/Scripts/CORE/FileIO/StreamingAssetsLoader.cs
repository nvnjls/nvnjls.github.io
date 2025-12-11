using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using CORE.Serialization.Json;

namespace CORE.FileIO
{
    public class StreamingAssetsLoader
    {

        public static async Task<T> LoadObject<T>(string fileName)
        {
            string filePath = Path.Combine(Application.streamingAssetsPath, fileName);
            try
            {
                // Attempt to load JSON asynchronously
                string json = await LoadJsonAsync(filePath);

                // Check if the JSON string is null or empty
                if (string.IsNullOrEmpty(json))
                {
                    throw new Exception($"JSON file at path '{filePath}' is empty or could not be loaded.");
                }

                // Attempt to deserialize the JSON into the specified type
                T t = NavJson.FromJson<T>(json);
                return t;
            }
            catch (Exception ex)
            {
                // Handle general errors
                throw new Exception($"An error occurred while loading or deserializing the file '{filePath}': {ex.Message}", ex);
            }
        }
        public static async Task<string> LoadJsonAsync(string fileName)
        {
            string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

            // Check the current platform
            switch (Application.platform)
            {
                case RuntimePlatform.Android:
                case RuntimePlatform.WebGLPlayer:
                case RuntimePlatform.IPhonePlayer: // Handle iOS
                    return await LoadWithUnityWebRequest(filePath);

                default: // Handle platforms with direct file access
                    return await LoadWithDirectAccess(filePath);
            }
        }

        private static async Task<string> LoadWithUnityWebRequest(string filePath)
        {
            using (UnityWebRequest request = UnityWebRequest.Get(filePath))
            {
                var operation = request.SendWebRequest();

                while (!operation.isDone)
                    await Task.Yield(); // Await until the request is complete

                if (request.result == UnityWebRequest.Result.Success)
                {
                    return request.downloadHandler.text;
                }
                else
                {
                    Debug.LogError($"Error loading file from StreamingAssets: {request.error}");
                    return null;
                }
            }
        }

        private static async Task<string> LoadWithDirectAccess(string filePath)
        {
            if (File.Exists(filePath))
            {
                return await File.ReadAllTextAsync(filePath);
            }
            else
            {
                Debug.LogError($"File not found at path: {filePath}");
                return null;
            }
        }
    }
}
