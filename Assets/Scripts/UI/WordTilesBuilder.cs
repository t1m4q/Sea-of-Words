
using System.Collections.Generic;
using UnityEngine;

public class WordTilesBuilder : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform rowsContainer;
    [SerializeField] private RectTransform rowPrefab;
    [SerializeField] private WordTileView tilePrefab;

    private readonly Dictionary<string, WordTileView[]> wordTiles =
        new Dictionary<string, WordTileView[]>();

    private readonly HashSet<string> filledWords =
        new HashSet<string>();

    public void Build(string[] words)
    {
        Clear();

        if (words == null)
            return;

        foreach (string sourceWord in words)
        {
            if (string.IsNullOrWhiteSpace(sourceWord))
                continue;

            string word = sourceWord.Trim().ToUpperInvariant();

            if (wordTiles.ContainsKey(word))
            {
                Debug.LogWarning($"Слово {word} повторяется в уровне!");
                continue;
            }

            RectTransform row = Instantiate(rowPrefab, rowsContainer);

            WordTileView[] tiles = new WordTileView[word.Length];

            for (int i = 0; i < word.Length; i++)
                tiles[i] = Instantiate(tilePrefab, row);

            wordTiles.Add(word, tiles);
        }
    }

    public bool TryGetTiles(
        string sourceWord,
        out WordTileView[] tiles)
    {
        tiles = null;

        if (string.IsNullOrWhiteSpace(sourceWord))
            return false;

        string word = sourceWord.Trim().ToUpperInvariant();

        return wordTiles.TryGetValue(word, out tiles);
    }

    public bool TryMarkFilled(string sourceWord)
    {
        if (string.IsNullOrWhiteSpace(sourceWord))
            return false;

        return filledWords.Add(sourceWord.Trim().ToUpperInvariant());
    }
    
    
    public bool IsFilled(string sourceWord)
    {
        if (string.IsNullOrWhiteSpace(sourceWord))
            return false;

        return filledWords.Contains(
            sourceWord.Trim().ToUpperInvariant()
        );
    }


    public void UnmarkFilled(string sourceWord)
    {
        if (!string.IsNullOrWhiteSpace(sourceWord))
            filledWords.Remove(sourceWord.Trim().ToUpperInvariant());
    }

    private void Clear()
    {
        foreach (Transform child in rowsContainer)
            Destroy(child.gameObject);

        wordTiles.Clear();
        filledWords.Clear();
    }
}
