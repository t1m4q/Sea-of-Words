
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SelectedWordView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SelectedLetterView letterPrefab;
    [SerializeField] private Transform lettersContainer;

    private ISelectedWordSource selectedWordSource;

    private readonly List<SelectedLetterView> activeLetters =
        new List<SelectedLetterView>();

    private readonly Stack<SelectedLetterView> pooledLetters =
        new Stack<SelectedLetterView>();

    private int maxPoolSize;

    [Inject]
    private void Construct(ISelectedWordSource selectedWordSource)
    {
        this.selectedWordSource = selectedWordSource;
    }

    private void OnEnable()
    {
        if (selectedWordSource == null)
        {
            Debug.LogError("ISelectedWordSource не внедрён!", this);
            return;
        }

        selectedWordSource.SelectionChanged += UpdateWord;
        UpdateWord(string.Empty);
    }

    private void OnDisable()
    {
        if (selectedWordSource != null)
            selectedWordSource.SelectionChanged -= UpdateWord;
    }

    public void PrepareForLevel(string[] words)
    {
        ClearPool();

        maxPoolSize = GetMaxWordLength(words);

        for (int i = 0; i < maxPoolSize; i++)
        {
            SelectedLetterView letter = CreateLetter();
            ReturnToPool(letter);
        }
    }

    private int GetMaxWordLength(string[] words)
    {
        int maxLength = 0;

        if (words == null)
            return maxLength;

        foreach (string word in words)
        {
            if (!string.IsNullOrWhiteSpace(word))
                maxLength = Mathf.Max(maxLength, word.Length);
        }

        return maxLength;
    }

    private void ClearPool()
    {
        foreach (SelectedLetterView letter in activeLetters)
        {
            if (letter != null)
                Destroy(letter.gameObject);
        }

        activeLetters.Clear();

        foreach (SelectedLetterView letter in pooledLetters)
        {
            if (letter != null)
                Destroy(letter.gameObject);
        }

        pooledLetters.Clear();
    }

    private void UpdateWord(string word)
    {
        if (letterPrefab == null || lettersContainer == null)
        {
            Debug.LogError(
                "LetterPrefab или LettersContainer не назначен!",
                this
            );

            return;
        }

        int requiredCount =
            string.IsNullOrEmpty(word) ? 0 : word.Length;

        while (activeLetters.Count > requiredCount)
        {
            int lastIndex = activeLetters.Count - 1;
            SelectedLetterView letter = activeLetters[lastIndex];

            activeLetters.RemoveAt(lastIndex);
            ReturnToPool(letter);
        }

        while (activeLetters.Count < requiredCount)
        {
            SelectedLetterView letter = GetFromPool();
            activeLetters.Add(letter);
        }

        for (int i = 0; i < requiredCount; i++)
            activeLetters[i].SetLetter(word[i]);
    }

    public bool TryBeginAnimation(
        int count,
        out SelectedLetterView[] letters)
    {
        letters = null;

        if (count <= 0 || activeLetters.Count != count)
            return false;

        letters = activeLetters.ToArray();
        activeLetters.Clear();

        return true;
    }

    public void ReturnFromAnimation(SelectedLetterView[] letters)
    {
        if (letters == null)
            return;

        foreach (SelectedLetterView letter in letters)
            ReturnToPool(letter);
    }

    private SelectedLetterView GetFromPool()
    {
        SelectedLetterView letter;

        if (pooledLetters.Count > 0)
            letter = pooledLetters.Pop();
        else
            letter = CreateLetter();

        RectTransform rectTransform =
            letter.GetComponent<RectTransform>();

        rectTransform.SetParent(lettersContainer, false);
        rectTransform.SetAsLastSibling();

        rectTransform.localPosition = Vector3.zero;
        rectTransform.localRotation = Quaternion.identity;
        rectTransform.localScale = Vector3.one;

        letter.gameObject.SetActive(true);

        return letter;
    }

    private SelectedLetterView CreateLetter()
    {
        return Instantiate(letterPrefab, lettersContainer);
    }

    private void ReturnToPool(SelectedLetterView letter)
    {
        if (letter == null)
            return;

        if (pooledLetters.Count >= maxPoolSize)
        {
            Destroy(letter.gameObject);
            return;
        }

        RectTransform rectTransform =
            letter.GetComponent<RectTransform>();

        rectTransform.SetParent(lettersContainer, false);
        rectTransform.localPosition = Vector3.zero;
        rectTransform.localRotation = Quaternion.identity;
        rectTransform.localScale = Vector3.one;

        letter.ClearLetter();
        letter.gameObject.SetActive(false);

        pooledLetters.Push(letter);
    }
}
