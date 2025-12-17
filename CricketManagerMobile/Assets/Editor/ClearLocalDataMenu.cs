using System.IO;
using UnityEditor;
using UnityEngine;

public static class ClearLocalDataMenu
{
    [MenuItem("Game/Clear Player Pref Data", false, 0)]
    private static void ClearPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("[ClearLocalDataMenu] PlayerPrefs cleared.");
    }

    [MenuItem("Game/Clear Persistent Data Path", false, 1)]
    private static void ClearPersistentDataPath()
    {
        var path = Application.persistentDataPath;
        if (Directory.Exists(path))
        {
            try
            {
                Directory.Delete(path, true);
                Debug.Log($"[ClearLocalDataMenu] Deleted persistent data path: {path}");
            }
            catch (IOException e)
            {
                Debug.LogError($"[ClearLocalDataMenu] Failed to delete persistent data path {path}: {e.Message}");
            }
        }
        else
        {
            Debug.Log($"[ClearLocalDataMenu] Persistent data path not found: {path}");
        }
    }
}
