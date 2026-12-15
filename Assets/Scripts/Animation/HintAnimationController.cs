
using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HintAnimationController : MonoBehaviour
{
    [Header("Hint Button")]
    [SerializeField] private RectTransform hintButton;
    [SerializeField] private float buttonPressScale = 0.9f;
    [SerializeField] private float buttonPressDuration = 0.1f;

    [Header("Finger")]
    [SerializeField] private RectTransform fingerPointer;
    [SerializeField] private Image fingerImage;
    [SerializeField] private Vector2 fingerOffset;
    [SerializeField] private float fingerMoveDuration = 0.5f;

    [Header("Letter Animation")]
    [SerializeField] private float tilePressScale = 0.9f;
    [SerializeField] private float tilePressDuration = 0.08f;
    [SerializeField] private float letterAnimationDuration = 0.2f;

    [Header("Hint Colors")]
    [SerializeField] private Color revealedTileColor =
        new Color(1f, 0.55f, 0.1f);

    [SerializeField] private Color revealedLetterColor = Color.white;

    private Sequence hintSequence;

    private Vector3 hintButtonDefaultScale;
    private Vector3 fingerDefaultScale;

    private bool isPlaying;

    public bool IsPlaying => isPlaying;

    private void Awake()
    {
        if (hintButton != null)
            hintButtonDefaultScale = hintButton.localScale;

        if (fingerPointer != null)
            fingerDefaultScale = fingerPointer.localScale;

        if (fingerPointer != null)
            fingerPointer.gameObject.SetActive(false);

        if (fingerImage == null && fingerPointer != null)
            fingerImage = fingerPointer.GetComponent<Image>();
    }

    public bool PlayHint(
        WordTileView targetTile,
        char letter,
        Action onCompleted)
    {
        if (isPlaying || targetTile == null)
            return false;

        if (fingerPointer == null || fingerImage == null)
        {
            Debug.LogError(
                "Не назначены ссылки на палец в HintAnimationController!",
                this
            );

            return false;
        }

        isPlaying = true;

        RectTransform tileTransform =
            targetTile.GetComponent<RectTransform>();

        Image tileImage = targetTile.GetComponent<Image>();

        TMP_Text letterText =
            targetTile.GetComponentInChildren<TMP_Text>(true);

        if (tileTransform == null)
        {
            isPlaying = false;
            return false;
        }

        Vector3 tileDefaultScale = tileTransform.localScale;

        Color fingerColor = fingerImage.color;

        Vector3 letterDefaultScale = Vector3.one;

        if (letterText != null)
        {
            letterDefaultScale = letterText.transform.localScale;

            Color hiddenColor = revealedLetterColor;
            hiddenColor.a = 0f;

            letterText.color = hiddenColor;
            letterText.transform.localScale =
                letterDefaultScale * 0.7f;
        }

        fingerPointer.gameObject.SetActive(true);
        fingerPointer.localScale = fingerDefaultScale;

        fingerImage.color = new Color(
            fingerColor.r,
            fingerColor.g,
            fingerColor.b,
            0f
        );

        if (hintButton != null)
            fingerPointer.position = hintButton.position;

        hintSequence = DOTween.Sequence();

        if (hintButton != null)
        {
            hintSequence.Append(
                hintButton.DOScale(
                    hintButtonDefaultScale * buttonPressScale,
                    buttonPressDuration
                )
            );

            hintSequence.Append(
                hintButton.DOScale(
                    hintButtonDefaultScale,
                    buttonPressDuration
                )
            );
        }

        hintSequence.Append(
            fingerImage.DOFade(fingerColor.a, 0.15f)
        );

        Vector3 targetPosition =
            tileTransform.position +
            new Vector3(fingerOffset.x, fingerOffset.y, 0f);

        hintSequence.Append(
            fingerPointer.DOMove(
                targetPosition,
                fingerMoveDuration
            ).SetEase(Ease.InOutSine)
        );

        hintSequence.Append(
            tileTransform.DOScale(
                tileDefaultScale * tilePressScale,
                tilePressDuration
            )
        );

        hintSequence.Append(
            tileTransform.DOScale(
                tileDefaultScale,
                tilePressDuration
            )
        );

        hintSequence.AppendCallback(() =>
        {
            targetTile.RevealLetter(letter);
        });

        if (letterText != null)
        {
            hintSequence.Append(
                letterText.DOColor(
                    revealedLetterColor,
                    letterAnimationDuration
                )
            );

            hintSequence.Join(
                letterText.transform.DOScale(
                    letterDefaultScale,
                    letterAnimationDuration
                ).SetEase(Ease.OutBack)
            );
        }

        if (tileImage != null)
        {
            hintSequence.Join(
                tileImage.DOColor(
                    revealedTileColor,
                    letterAnimationDuration
                )
            );
        }

        hintSequence.Append(
            fingerImage.DOFade(0f, 0.15f)
        );

        hintSequence.OnComplete(() =>
        {
            fingerPointer.gameObject.SetActive(false);
            fingerImage.color = fingerColor;

            isPlaying = false;

            onCompleted?.Invoke();
        });

        hintSequence.SetLink(gameObject);

        return true;
    }

    private void OnDestroy()
    {
        hintSequence?.Kill();

        if (hintButton != null)
            hintButton.DOKill();

        if (fingerPointer != null)
            fingerPointer.DOKill();
    }
}
