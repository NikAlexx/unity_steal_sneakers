using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;
using CompressionLevel = System.IO.Compression.CompressionLevel;


[System.Serializable]
public partial class GameData
{

}

public static class SaveManager
{
    public static GameData Data { get; private set; }

    private const string SaveKey = "PlayerSaveData";

    public static void Initialize(string overrideBase64 = null)
    {
        Data = new GameData(); // всегда создаём свежий объект

        string base64ToLoad;

        if (!string.IsNullOrEmpty(overrideBase64))
        {
            base64ToLoad = overrideBase64;
        }
        else
        {
            base64ToLoad = PlayerPrefs.GetString(SaveKey, string.Empty);
        }

        if (!string.IsNullOrEmpty(base64ToLoad))
        {
            if (!LoadFromString(base64ToLoad, Data))
            {
                Debug.LogWarning("Не удалось загрузить сохранение — создаём новое");
                Data = new GameData(); // на случай ошибки
            }
        }
    }

    // Обычное сохранение в PlayerPrefs
    public static void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(Data, prettyPrint: false);
            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);

            byte[] compressedBytes;
            using (var memoryStream = new MemoryStream())
            {
                using (var gzip = new GZipStream(memoryStream, CompressionLevel.Optimal))
                {
                    gzip.Write(jsonBytes, 0, jsonBytes.Length);
                }
                compressedBytes = memoryStream.ToArray();
            }

            string base64 = Convert.ToBase64String(compressedBytes);
            PlayerPrefs.SetString(SaveKey, base64);
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogError("Ошибка сохранения: " + e.Message);
        }
    }

    // Внутренний метод загрузки из Base64-строки в существующий объект

    private static bool LoadFromString(string base64, GameData targetData)
    {
        try
        {
            byte[] compressedBytes = Convert.FromBase64String(base64);

            byte[] jsonBytes;
            using (var memoryStream = new MemoryStream(compressedBytes))
            {
                using (var gzip = new GZipStream(memoryStream, CompressionMode.Decompress))
                {
                    using (var output = new MemoryStream())
                    {
                        gzip.CopyTo(output);
                        jsonBytes = output.ToArray();
                    }
                }
            }

            string json = Encoding.UTF8.GetString(jsonBytes);
            JsonUtility.FromJsonOverwrite(json, targetData);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка загрузки: {e.Message}");
            return false;
        }
    }


    // Удобно для отправки на сервер
    public static string GetCurrentSaveBase64()
    {
        string json = JsonUtility.ToJson(Data, prettyPrint: false);
        byte[] jsonBytes = Encoding.UTF8.GetBytes(json);

        using (var memoryStream = new MemoryStream())
        {
            using (var gzip = new GZipStream(memoryStream, CompressionLevel.Optimal))
            {
                gzip.Write(jsonBytes, 0, jsonBytes.Length);
            }
            return Convert.ToBase64String(memoryStream.ToArray());
        }
    }
}