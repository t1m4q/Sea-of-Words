
using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class WordCompletionAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SelectedWordView selectedWordView;
    [SerializeField] private RectTransform animationContainer;

    [Header("Flight Animation")]
    [SerializeField] private float flightDuration = 0.35f;
    [SerializeField] private float flightStagger = 0.05f;

    [Header("Success Animation")]
    [SerializeField] private float scaleMultiplier = 1.2f;
    [SerializeField] private float scaleDuration = 0.15f;
    [SerializeField] private float holdDuration = 1f;
    [SerializeField] private Color successColor = Color.green;

    private readonly HashSet<Sequence> activeSequences =
        new HashSet<Sequence>();

    public void PrepareForLevel(string[] words)
    {
        if (selectedWordView == null)
        {
            Debug.LogError("SelectedWordView не назначен!", this);
            return;
        }

        selectedWordView.PrepareForLevel(words);
    }

    // Анимация обычного отгадывания слова.
    public bool Play(
        WordTileView[] targetTiles,
        Action onComplete)
    {
        if (targetTiles == null || targetTiles.Length == 0)
            return false;

        if (selectedWordView == null || animationContainer == null)
        {
            Debug.LogError(
                "Не назначены ссылки в WordCompletionAnimationController!",
                this
            );

            return false;
        }

        foreach (WordTileView tile in targetTiles)
        {
            if (tile == null)
                return false;
        }

        if (!selectedWordView.TryBeginAnimation(
            targetTiles.Length,
            out SelectedLetterView[] letters))
        {
            Debug.LogError(
                "Не удалось получить буквы для анимации.",
                this
            );

            return false;
        }

        RectTransform[] letterTransforms =
            new RectTransform[letters.Length];

        RectTransform[] targetTransforms =
            new RectTransform[targetTiles.Length];

        for (int i = 0; i < letters.Length; i++)
        {
            letterTransforms[i] =
                letters[i].GetComponent<RectTransform>();

            targetTransforms[i] =
                targetTiles[i].GetComponent<RectTransform>();

            if (letterTransforms[i] == null ||
                targetTransforms[i] == null)
            {
                selectedWordView.ReturnFromAnimation(letters);
                return false;
            }
        }

        Sequence sequence = DOTween.Sequence();

        activeSequences.Add(sequence);

        bool lettersReturned = false;

        void ReturnLetters()
        {
            if (lettersReturned)
                return;

            lettersReturned = true;
            selectedWordView.ReturnFromAnimation(letters);
        }

        for (int i = 0; i < letters.Length; i++)
        {
            RectTransform letterTransform = letterTransforms[i];

            letterTransform.SetParent(animationContainer, true);
            letterTransform.SetAsLastSibling();

            sequence.Insert(
                i * flightStagger,
                letterTransform.DOMove(
                    targetTransforms[i].position,
                    flightDuration
                ).SetEase(Ease.InOutQuad)
            );
        }

        Vector3[] originalScales =
            new Vector3[targetTiles.Length];

        for (int i = 0; i < targetTiles.Length; i++)
            originalScales[i] = targetTiles[i].transform.localScale;

        sequence.AppendCallback(() =>
        {
            for (int i = 0; i < targetTiles.Length; i++)
            {
                targetTiles[i].SetLetter(letters[i].GetLetter());
                targetTiles[i].PlaySuccessVisual(successColor);
            }

            ReturnLetters();
        });

        AppendScaleAnimation(sequence, targetTiles, originalScales);

        sequence.OnComplete(() =>
        {
            onComplete?.Invoke();
        });

        sequence.OnKill(() =>
        {
            ReturnLetters();
            activeSequences.Remove(sequence);
        });

        return true;
    }

    // Анимация слова, полностью открытого подсказками.
    public bool PlayHintSuccess(
        WordTileView[] targetTiles,
        Action onComplete)
    {
        if (targetTiles == null || targetTiles.Length == 0)
            return false;

        foreach (WordTileView tile in targetTiles)
        {
            if (tile == null)
                return false;
        }

        Vector3[] originalScales =
            new Vector3[targetTiles.Length];

        for (int i = 0; i < targetTiles.Length; i++)
        {
            originalScales[i] = targetTiles[i].transform.localScale;

            targetTiles[i].PlaySuccessVisual(successColor);
        }

        Sequence sequence = DOTween.Sequence();

        activeSequences.Add(sequence);

        AppendScaleAnimation(sequence, targetTiles, originalScales);

        sequence.OnComplete(() =>
        {
            onComplete?.Invoke();
        });

        sequence.OnKill(() =>
        {
            activeSequences.Remove(sequence);
        });

        return true;
    }

    // Общая анимация увеличения и возвращения масштаба.
    private void AppendScaleAnimation(
        Sequence sequence,
        WordTileView[] targetTiles,
        Vector3[] originalScales)
    {
        for (int i = 0; i < targetTiles.Length; i++)
        {
            Tween scaleUp = targetTiles[i].transform
                .DOScale(
                    originalScales[i] * scaleMultiplier,
                    scaleDuration
                )
                .SetEase(Ease.OutBack);

            if (i == 0)
                sequence.Append(scaleUp);
            else
                sequence.Join(scaleUp);
        }

        sequence.AppendInterval(holdDuration);

        for (int i = 0; i < targetTiles.Length; i++)
        {
            Tween scaleDown = targetTiles[i].transform
                .DOScale(originalScales[i], scaleDuration)
                .SetEase(Ease.OutQuad);

            if (i == 0)
                sequence.Append(scaleDown);
            else
                sequence.Join(scaleDown);
        }
    }

    private void OnDestroy()
    {
        Sequence[] sequences =
            new Sequence[activeSequences.Count];

        activeSequences.CopyTo(sequences);

        foreach (Sequence sequence in sequences)
        {
            if (sequence != null && sequence.IsActive())
                sequence.Kill();
        }

        activeSequences.Clear();
    }
}
