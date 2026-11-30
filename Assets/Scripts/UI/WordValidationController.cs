
using System;
using System.Collections.Generic;
using UnityEngine;

public class WordValidationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LetterSelectionController selectionController;
    [SerializeField] private WordTilesBuilder wordTilesBuilder;

    private readonly HashSet<string> levelWords =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    private readonly HashSet<string> foundWords =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public event Action LevelCompleted;

    private bool isLevelCompleted;

    public void Setup(string[] words)
    {
        selectionController.WordCompleted -= OnWordCompleted;
        selectionController.WordCompleted += OnWordCompleted;

        levelWords.Clear();
        foundWords.Clear();

        isLevelCompleted = false;

        if (words == null)
            return;

        foreach (string word in words)
        {
            if (!string.IsNullOrWhiteSpace(word))
                levelWords.Add(word.Trim());
        }
    }

    private void OnWordCompleted(string word)
    {
        if (isLevelCompleted)
            return;

        word = word.Trim();

        if (!levelWords.Contains(word))
        {
            Debug.Log($"Слова {word} нет в уровне.");
            return;
        }

        if (!foundWords.Add(word))
        {
            Debug.Log($"Слово {word} уже найдено.");
            return;
        }

        if (!wordTilesBuilder.TryFillWord(word))
        {
            foundWords.Remove(word);
            Debug.LogWarning($"Не удалось заполнить клетки слова {word}.");
            return;
        }

        Debug.Log($"Слово {word} найдено!");

        CheckLevelCompletion();
    }

    private void CheckLevelCompletion()
    {
        if (levelWords.Count == 0)
            return;

        if (foundWords.Count != levelWords.Count)
            return;

        isLevelCompleted = true;

        Debug.Log("Уровень пройден!");

        LevelCompleted?.Invoke();
    }

    private void OnDestroy()
    {
        if (selectionController != null)
            selectionController.WordCompleted -= OnWordCompleted;
    }
}
