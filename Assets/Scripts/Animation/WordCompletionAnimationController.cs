
using System;
using DG.Tweening;
using UnityEngine;

public class WordCompletionAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SelectedWordView selectedWordView;
    [SerializeField] private LetterSelectionController selectionController;
    [SerializeField] private RectTransform animationContainer;

    [Header("Flight Animation")]
    [SerializeField] private float flightDuration = 0.35f;
    [SerializeField] private float flightStagger = 0.05f;

    [Header("Success Animation")]
    [SerializeField] private float scaleMultiplier = 1.2f;
    [SerializeField] private float scaleDuration = 0.15f;
    [SerializeField] private float holdDuration = 1f;
    [SerializeField] private Color successColor = Color.green;

    private Sequence animationSequence;

    public bool Play(
        WordTileView[] targetTiles,
        Action onComplete)
    {
        if (targetTiles == null || targetTiles.Length == 0)
            return false;

        if (selectedWordView == null ||
            selectionController == null ||
            animationContainer == null)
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
            Debug.LogError("Не удалось получить буквы для анимации.", this);
            return false;
        }

        selectionController.SetInputEnabled(false);

        animationSequence?.Kill();

        animationSequence = DOTween.Sequence();

        Vector3[] originalScales = new Vector3[targetTiles.Length];
        
        for (int i = 0; i < letters.Length; i++)
        {
            RectTransform letterTransform =
                letters[i].GetComponent<RectTransform>();

            RectTransform targetTransform =
                targetTiles[i].GetComponent<RectTransform>();

            letterTransform.SetParent(animationContainer, true);
            letterTransform.SetAsLastSibling();

            animationSequence.Insert(
                i * flightStagger,
                letterTransform.DOMove(
                    targetTransform.position,
                    flightDuration
                ).SetEase(Ease.InOutQuad)
            );
        }
        
        animationSequence.AppendCallback(() =>
        {
            for (int i = 0; i < targetTiles.Length; i++)
            {
                targetTiles[i].SetLetter(letters[i].GetLetter());
                targetTiles[i].PlaySuccessVisual(successColor);
            }

            selectedWordView.FinishAnimation();
        });
        
        for (int i = 0; i < targetTiles.Length; i++)
            originalScales[i] = targetTiles[i].transform.localScale;

        for (int i = 0; i < targetTiles.Length; i++)
        {
            Tween scaleUp = targetTiles[i].transform
                .DOScale(
                    originalScales[i] * scaleMultiplier,
                    scaleDuration
                )
                .SetEase(Ease.OutBack);

            if (i == 0)
                animationSequence.Append(scaleUp);
            else
                animationSequence.Join(scaleUp);
        }
        
        animationSequence.AppendInterval(holdDuration);
        
        for (int i = 0; i < targetTiles.Length; i++)
        {
            Tween scaleDown = targetTiles[i].transform
                .DOScale(originalScales[i], scaleDuration)
                .SetEase(Ease.OutQuad);

            if (i == 0)
                animationSequence.Append(scaleDown);
            else
                animationSequence.Join(scaleDown);
        }

        animationSequence.OnComplete(() =>
        {
            selectionController.SetInputEnabled(true);
            onComplete?.Invoke();
        });

        return true;
    }

    private void OnDestroy()
    {
        animationSequence?.Kill();
    }
}
