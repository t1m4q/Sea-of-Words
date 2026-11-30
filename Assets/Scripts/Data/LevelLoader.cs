using UnityEngine;

public class LevelLoader
{
    public LevelData Load(int levelNumber)
    {
        string resourcePath = $"Levels/level{levelNumber}";

        TextAsset json = Resources.Load<TextAsset>(resourcePath);

        if (json == null)
        {
            Debug.LogError($"Не удалось загрузить уровень {levelNumber}");
            return null;
        }

        return JsonUtility.FromJson<LevelData>(json.text);
    }
}