
using System;
using System.Collections.Generic;
using UnityEngine;

public class WordValidationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LetterSelectionController selectionController;
    [SerializeField] private SelectedWordView selectedWordView;
    [SerializeField] private WordTilesBuilder wordTilesBuilder;
    [SerializeField] private WordCompletionAnimationController completionAnimation;

    private readonly HashSet<string> levelWords =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    private readonly HashSet<string> foundWords =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public event Action LevelCompleted;
    public event Action<WordTileView[]> WordFound;

    private bool isLevelCompleted;
    private int pendingAnimations;

    public void PrepareLetterPool(string[] words)
    {
        completionAnimation.PrepareForLevel(words);
    }

    public void Setup(string[] words)
    {
        selectionController.WordCompleted -= OnWordCompleted;
        selectionController.WordCompleted += OnWordCompleted;

        levelWords.Clear();
        foundWords.Clear();

        pendingAnimations = 0;
        isLevelCompleted = false;

        selectionController.SetInputEnabled(true);

        if (words == null)
            return;

        foreach (string word in words)
        {
            if (!string.IsNullOrWhiteSpace(word))
                levelWords.Add(word.Trim().ToUpperInvariant());
        }
    }

    public bool IsWordFound(string sourceWord)
    {
        if (string.IsNullOrWhiteSpace(sourceWord))
            return false;

        return foundWords.Contains(
            sourceWord.Trim().ToUpperInvariant()
        );
    }

    // Завершение слова с помощью подсказок.
    public bool CompleteWordFromHint(string sourceWord)
    {
        if (isLevelCompleted || string.IsNullOrWhiteSpace(sourceWord))
            return false;

        string word = sourceWord.Trim().ToUpperInvariant();

        if (!levelWords.Contains(word) || foundWords.Contains(word))
            return false;

        if (!wordTilesBuilder.TryGetTiles(
            word,
            out WordTileView[] tiles))
            return false;

        foreach (WordTileView tile in tiles)
        {
            if (tile == null || !tile.IsLetterRevealed)
                return false;
        }

        if (!wordTilesBuilder.TryMarkFilled(word))
            return false;

        foundWords.Add(word);
        pendingAnimations++;

        bool animationStarted = completionAnimation.PlayHintSuccess(
            tiles,
            () => OnWordAnimationCompleted(tiles)
        );

        if (!animationStarted)
        {
            foundWords.Remove(word);
            pendingAnimations--;

            wordTilesBuilder.UnmarkFilled(word);

            return false;
        }

        Debug.Log($"Слово {word} разгадано подсказками!");

        return true;
    }

    // Завершение слова пользователем.
    private void OnWordCompleted(string word)
    {
        if (isLevelCompleted || string.IsNullOrWhiteSpace(word))
            return;

        word = word.Trim().ToUpperInvariant();

        if (!levelWords.Contains(word))
        {
            Debug.Log($"Слова {word} нет в уровне.");
            PlayWrongWordAnimation();
            return;
        }

        if (foundWords.Contains(word))
        {
            Debug.Log($"Слово {word} уже найдено.");
            PlayWrongWordAnimation();
            return;
        }

        if (!wordTilesBuilder.TryGetTiles(
            word,
            out WordTileView[] tiles))
        {
            Debug.LogWarning($"Не найдены клетки слова {word}.");
            PlayWrongWordAnimation();
            return;
        }

        if (!wordTilesBuilder.TryMarkFilled(word))
        {
            PlayWrongWordAnimation();
            return;
        }

        foundWords.Add(word);
        pendingAnimations++;

        bool animationStarted = completionAnimation.Play(
            tiles,
            () => OnWordAnimationCompleted(tiles)
        );

        if (!animationStarted)
        {
            foundWords.Remove(word);
            pendingAnimations--;

            wordTilesBuilder.UnmarkFilled(word);

            selectionController.ClearSelection();

            return;
        }

        Debug.Log($"Слово {word} найдено!");
    }

    private void PlayWrongWordAnimation()
    {
        selectionController.SetInputEnabled(false);

        bool animationStarted = selectedWordView != null &&
            selectedWordView.PlayWrongWordAnimation(() =>
            {
                selectionController.ClearSelection();
                selectionController.SetInputEnabled(true);
            });

        if (!animationStarted)
        {
            selectionController.ClearSelection();
            selectionController.SetInputEnabled(true);
        }
    }

    // Вызывается после полного завершения анимации слова.
    private void OnWordAnimationCompleted(WordTileView[] tiles)
    {
        WordFound?.Invoke(tiles);

        if (pendingAnimations > 0)
            pendingAnimations--;

        CheckLevelCompletion();
    }

    private void CheckLevelCompletion()
    {
        if (levelWords.Count == 0)
            return;

        if (foundWords.Count != levelWords.Count)
            return;

        if (pendingAnimations > 0)
            return;

        if (isLevelCompleted)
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
