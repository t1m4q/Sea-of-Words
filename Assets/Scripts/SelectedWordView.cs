
using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SelectedWordView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SelectedLetterView letterPrefab;
    [SerializeField] private Transform lettersContainer;

    [Header("Wrong Word Animation")]
    [SerializeField] private Color wrongColor = Color.red;
    [SerializeField] private float colorDuration = 0.15f;
    [SerializeField] private float shakeDuration = 0.4f;
    [SerializeField] private float shakeStrength = 15f;
    [SerializeField] private int shakeVibrato = 20;

    private ISelectedWordSource selectedWordSource;

    private readonly List<SelectedLetterView> activeLetters =
        new List<SelectedLetterView>();

    private readonly Stack<SelectedLetterView> pooledLetters =
        new Stack<SelectedLetterView>();

    private int maxPoolSize;

    private Sequence wrongWordSequence;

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

    public bool PlayWrongWordAnimation(Action onCompleted)
    {
        if (activeLetters.Count == 0 || wrongWordSequence != null)
            return false;

        RectTransform containerRect =
            lettersContainer as RectTransform;

        if (containerRect == null)
            return false;

        Vector2 originalPosition = containerRect.anchoredPosition;

        List<Image> images = new List<Image>();
        List<Color> originalColors = new List<Color>();

        foreach (SelectedLetterView letter in activeLetters)
        {
            if (letter == null)
                continue;

            Image image = letter.GetComponentInChildren<Image>(true);

            if (image == null)
                continue;

            images.Add(image);
            originalColors.Add(image.color);
        }

        wrongWordSequence = DOTween.Sequence();

        for (int i = 0; i < images.Count; i++)
        {
            wrongWordSequence.Join(
                images[i].DOColor(wrongColor, colorDuration)
            );
        }

        wrongWordSequence.Append(
            containerRect.DOShakeAnchorPos(
                shakeDuration,
                shakeStrength,
                shakeVibrato,
                90f,
                false,
                true
            )
        );

        for (int i = 0; i < images.Count; i++)
        {
            wrongWordSequence.Join(
                images[i].DOColor(
                    originalColors[i],
                    colorDuration
                )
            );
        }

        wrongWordSequence.OnComplete(() =>
        {
            containerRect.anchoredPosition = originalPosition;

            wrongWordSequence = null;

            onCompleted?.Invoke();
        });

        wrongWordSequence.OnKill(() =>
        {
            wrongWordSequence = null;
        });

        wrongWordSequence.SetLink(gameObject);

        return true;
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

    private void OnDestroy()
    {
        wrongWordSequence?.Kill();
    }
}
