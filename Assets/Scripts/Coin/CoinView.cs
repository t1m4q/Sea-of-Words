
using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class CoinView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private Image targetCoinImage;

    [Header("Animation References")]
    [SerializeField] private Image coinPrefab;
    [SerializeField] private RectTransform effectsContainer;

    [Header("Flying Coins")]
    [SerializeField] private float flightDuration = 0.55f;
    [SerializeField] private float coinScale = 0.5f;
    [SerializeField] private float startOffsetY = 0f;
    [SerializeField] private float arcHeight = 35f;
    [SerializeField] private float coinDelay = 0.08f;
    [SerializeField] private float rotationAmount = 360f;

    [Header("Trail")]
    [SerializeField] private float trailInterval = 0.06f;
    [SerializeField] private float trailScale = 0.12f;
    [SerializeField] private float trailFadeDuration = 0.25f;

    [Header("Arrival Effect")]
    [SerializeField] private int burstCoinCount = 10;
    [SerializeField] private float burstScale = 0.2f;
    [SerializeField] private float burstDuration = 0.45f;
    [SerializeField] private float burstRange = 65f;

    [Header("Target Animation")]
    [SerializeField] private float targetPunchScale = 1.25f;
    [SerializeField] private float balancePunchScale = 1.2f;

    private CoinModel coinModel;
    private Canvas targetCanvas;

    private readonly List<Image> activeEffects =
        new List<Image>();

    private int completedCoins;
    private int totalCoins;

    private Action rewardCompleted;

    private bool isAnimating;

    [Inject]
    private void Construct(CoinModel model)
    {
        coinModel = model;

        coinModel.BalanceChanged += UpdateBalance;

        UpdateBalance(coinModel.Balance);
    }

    private void Awake()
    {
        if (effectsContainer != null)
            targetCanvas = effectsContainer.GetComponentInParent<Canvas>();
    }

    private void UpdateBalance(int balance)
    {
        if (balanceText == null)
            return;

        balanceText.text = balance.ToString();

        balanceText.transform.DOKill();
        balanceText.transform.localScale = Vector3.one;

        balanceText.transform
            .DOScale(balancePunchScale, 0.12f)
            .SetLoops(2, LoopType.Yoyo);
    }

    public bool PlayRewardAnimation(
        WordTileView[] tiles,
        Action onCoinArrived)
    {
        if (isAnimating)
            return false;

        if (tiles == null ||
            coinPrefab == null ||
            targetCoinImage == null ||
            effectsContainer == null ||
            targetCanvas == null)
        {
            Debug.LogError(
                "CoinView: не назначены ссылки для анимации.",
                this
            );

            return false;
        }

        List<WordTileView> validTiles = new List<WordTileView>();

        foreach (WordTileView tile in tiles)
        {
            if (tile != null)
                validTiles.Add(tile);
        }

        if (validTiles.Count == 0)
            return false;

        isAnimating = true;

        completedCoins = 0;
        totalCoins = validTiles.Count;

        rewardCompleted = onCoinArrived;

        Vector2 targetPosition = WorldToLocalPosition(
            targetCoinImage.rectTransform.position
        );

        for (int i = 0; i < validTiles.Count; i++)
        {
            WordTileView tile = validTiles[i];

            Vector2 startPosition = WorldToLocalPosition(
                tile.transform.position
            );

            startPosition.y += startOffsetY;

            float delay = i * coinDelay;

            CreateFlyingCoin(
                startPosition,
                targetPosition,
                delay
            );
        }

        return true;
    }

    private void CreateFlyingCoin(
        Vector2 startPosition,
        Vector2 targetPosition,
        float delay)
    {
        Image coin = Instantiate(
            coinPrefab,
            effectsContainer
        );

        SetupCoin(coin, startPosition, coinScale);

        RectTransform coinRect = coin.rectTransform;

        float randomArc = UnityEngine.Random.Range(
            -arcHeight,
            arcHeight
        );

        Vector2 controlPoint = Vector2.Lerp(
            startPosition,
            targetPosition,
            0.5f
        );

        controlPoint.y += randomArc;

        float rotationDirection =
            UnityEngine.Random.value > 0.5f ? 1f : -1f;

        float progress = 0f;
        float trailTimer = 0f;

        Sequence sequence = DOTween.Sequence();

        sequence.AppendInterval(delay);

        sequence.Append(
            DOTween.To(
                () => progress,
                value =>
                {
                    progress = value;

                    float inverse = 1f - progress;

                    Vector2 position =
                        inverse * inverse * startPosition +
                        2f * inverse * progress * controlPoint +
                        progress * progress * targetPosition;

                    coinRect.anchoredPosition = position;

                    coinRect.localRotation = Quaternion.Euler(
                        0f,
                        0f,
                        rotationDirection * rotationAmount * progress
                    );

                    trailTimer += Time.deltaTime;

                    if (trailTimer >= trailInterval)
                    {
                        trailTimer = 0f;
                        SpawnTrailCoin(position);
                    }
                },
                1f,
                flightDuration
            ).SetEase(Ease.InOutQuad)
        );

        sequence.OnComplete(() =>
        {
            if (coin != null)
                Destroy(coin.gameObject);

            OnFlyingCoinArrived();
        });
    }

    private void OnFlyingCoinArrived()
    {
        completedCoins++;

        if (completedCoins < totalCoins)
            return;

        PlayTargetEffect();

        SpawnArrivalBurst(
            WorldToLocalPosition(targetCoinImage.rectTransform.position)
        );

        isAnimating = false;

        Action callback = rewardCompleted;
        rewardCompleted = null;

        callback?.Invoke();
    }

    private void PlayTargetEffect()
    {
        if (targetCoinImage == null)
            return;

        Transform target = targetCoinImage.transform;

        target.DOKill();
        target.localScale = Vector3.one;

        target.DOScale(targetPunchScale, 0.12f)
            .SetLoops(2, LoopType.Yoyo);
    }

    private void SpawnTrailCoin(Vector2 position)
    {
        Image trailCoin = Instantiate(
            coinPrefab,
            effectsContainer
        );

        SetupCoin(trailCoin, position, trailScale);

        activeEffects.Add(trailCoin);

        trailCoin.DOFade(0f, trailFadeDuration)
            .OnComplete(() =>
            {
                if (trailCoin != null)
                    Destroy(trailCoin.gameObject);

                activeEffects.Remove(trailCoin);
            });
    }

    private void SpawnArrivalBurst(Vector2 position)
    {
        for (int i = 0; i < burstCoinCount; i++)
        {
            Image burstCoin = Instantiate(
                coinPrefab,
                effectsContainer
            );

            Vector2 offset = UnityEngine.Random.insideUnitCircle * 12f;

            Vector2 startPosition = position + offset;

            SetupCoin(burstCoin, startPosition, burstScale);

            Vector2 direction = UnityEngine.Random.insideUnitCircle.normalized;

            float distance = UnityEngine.Random.Range(
                burstRange * 0.5f,
                burstRange
            );

            Vector2 endPosition = startPosition + direction * distance;

            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                burstCoin.rectTransform
                    .DOAnchorPos(endPosition, burstDuration)
                    .SetEase(Ease.OutQuad)
            );

            sequence.Join(
                burstCoin.DOFade(0f, burstDuration)
            );

            sequence.Join(
                burstCoin.rectTransform
                    .DORotate(
                        new Vector3(0f, 0f, UnityEngine.Random.Range(-180f, 180f)),
                        burstDuration,
                        RotateMode.FastBeyond360
                    )
            );

            sequence.OnComplete(() =>
            {
                if (burstCoin != null)
                    Destroy(burstCoin.gameObject);
            });
        }
    }

    private void SetupCoin(
        Image coin,
        Vector2 position,
        float scale)
    {
        RectTransform rect = coin.rectTransform;

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.localScale = Vector3.one * scale;

        coin.raycastTarget = false;
        coin.color = Color.white;
    }

    private Vector2 WorldToLocalPosition(Vector3 worldPosition)
    {
        Camera camera =
            targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : targetCanvas.worldCamera;

        Vector2 screenPosition =
            RectTransformUtility.WorldToScreenPoint(
                camera,
                worldPosition
            );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            effectsContainer,
            screenPosition,
            camera,
            out Vector2 localPosition
        );

        return localPosition;
    }

    private void OnDestroy()
    {
        if (coinModel != null)
            coinModel.BalanceChanged -= UpdateBalance;

        foreach (Image effect in activeEffects)
        {
            if (effect != null)
                Destroy(effect.gameObject);
        }

        activeEffects.Clear();
    }
}
