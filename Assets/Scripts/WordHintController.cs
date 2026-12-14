
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class WordHintController : MonoBehaviour
{
    private WordTilesBuilder wordTilesBuilder;
    private WordValidationController wordValidationController;
    private HintAnimationController hintAnimationController;

    private string[] levelWords;

    [Inject]
    private void Construct(
        WordTilesBuilder wordTilesBuilder,
        WordValidationController wordValidationController,
        HintAnimationController hintAnimationController)
    {
        this.wordTilesBuilder = wordTilesBuilder;
        this.wordValidationController = wordValidationController;
        this.hintAnimationController = hintAnimationController;
    }

    public void Setup(string[] words)
    {
        levelWords = words;
    }

    public void UseHint()
    {
        if (hintAnimationController.IsPlaying)
            return;

        if (levelWords == null || levelWords.Length == 0)
            return;

        List<HintTarget> availableTargets =
            new List<HintTarget>();

        foreach (string sourceWord in levelWords)
        {
            if (string.IsNullOrWhiteSpace(sourceWord))
                continue;

            string word = sourceWord.Trim().ToUpperInvariant();

            if (wordTilesBuilder.IsFilled(word))
                continue;

            if (!wordTilesBuilder.TryGetTiles(
                word,
                out WordTileView[] tiles))
                continue;

            for (int i = 0; i < tiles.Length; i++)
            {
                WordTileView tile = tiles[i];

                if (tile == null || tile.IsLetterRevealed)
                    continue;

                availableTargets.Add(
                    new HintTarget(word, i, tile)
                );
            }
        }

        if (availableTargets.Count == 0)
        {
            Debug.Log("Больше нет доступных подсказок.");
            return;
        }

        int randomIndex = Random.Range(
            0,
            availableTargets.Count
        );

        HintTarget target = availableTargets[randomIndex];

        char letter = target.Word[target.Index];

        bool animationStarted = hintAnimationController.PlayHint(
            target.Tile,
            letter,
            () => OnHintCompleted(target.Word)
        );

        if (!animationStarted)
            return;

        Debug.Log(
            $"Подсказка открывает букву {letter} в слове {target.Word}"
        );
    }

    private void OnHintCompleted(string word)
    {
        if (!wordTilesBuilder.TryGetTiles(
            word,
            out WordTileView[] wordTiles))
            return;

        bool isFullyRevealed = true;

        foreach (WordTileView tile in wordTiles)
        {
            if (tile == null || !tile.IsLetterRevealed)
            {
                isFullyRevealed = false;
                break;
            }
        }

        if (isFullyRevealed)
        {
            wordValidationController.CompleteWordFromHint(word);
        }
    }

    private struct HintTarget
    {
        public string Word { get; }
        public int Index { get; }
        public WordTileView Tile { get; }

        public HintTarget(
            string word,
            int index,
            WordTileView tile)
        {
            Word = word;
            Index = index;
            Tile = tile;
        }
    }
}
