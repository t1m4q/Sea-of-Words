
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SelectedWordView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SelectedLetterView letterPrefab;
    [SerializeField] private Transform lettersContainer;

    private ISelectedWordSource selectedWordSource;

    private readonly List<SelectedLetterView> letterViews =
        new List<SelectedLetterView>();

    private bool isAnimating;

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

    private void UpdateWord(string word)
    {
        if (isAnimating)
            return;

        if (letterPrefab == null || lettersContainer == null)
        {
            Debug.LogError("LetterPrefab или LettersContainer не назначен!", this);
            return;
        }

        int requiredCount = string.IsNullOrEmpty(word) ? 0 : word.Length;

        while (letterViews.Count < requiredCount)
        {
            SelectedLetterView letter = Instantiate(
                letterPrefab,
                lettersContainer
            );

            letterViews.Add(letter);
        }

        for (int i = 0; i < letterViews.Count; i++)
        {
            bool shouldBeActive = i < requiredCount;

            letterViews[i].gameObject.SetActive(shouldBeActive);

            if (shouldBeActive)
                letterViews[i].SetLetter(word[i]);
        }
    }

    public bool TryBeginAnimation(
        int count,
        out SelectedLetterView[] letters)
    {
        letters = null;

        if (isAnimating || count <= 0 || letterViews.Count < count)
            return false;

        letters = new SelectedLetterView[count];

        for (int i = 0; i < count; i++)
        {
            if (letterViews[i] == null ||
                !letterViews[i].gameObject.activeSelf)
            {
                letters = null;
                return false;
            }

            letters[i] = letterViews[i];
        }

        isAnimating = true;

        return true;
    }

    public void FinishAnimation()
    {
        foreach (SelectedLetterView letter in letterViews)
        {
            if (letter == null)
                continue;

            letter.transform.SetParent(lettersContainer, false);
            letter.transform.localScale = Vector3.one;
            letter.gameObject.SetActive(false);
        }

        isAnimating = false;
    }
}
