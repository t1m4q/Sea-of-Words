using System;
using UnityEngine;
using Zenject;

public class CoinService : IInitializable, IDisposable
{
    private const int CoinsPerWord = 5;

    private readonly CoinModel coinModel;
    private readonly CoinView coinView;
    private readonly WordValidationController wordValidationController;

    public CoinService(
        CoinModel coinModel,
        CoinView coinView,
        WordValidationController wordValidationController)
    {
        this.coinModel = coinModel;
        this.coinView = coinView;
        this.wordValidationController = wordValidationController;
    }

    public void Initialize()
    {
        wordValidationController.WordFound += OnWordFound;
    }

    private void OnWordFound(WordTileView[] tiles)
    {
        bool animationStarted = coinView.PlayRewardAnimation(
            tiles,
            () => coinModel.AddCoins(CoinsPerWord)
        );

        if (!animationStarted)
        {
            coinModel.AddCoins(CoinsPerWord);

            Debug.LogWarning(
                "Анимация монет не запущена. Монеты начислены без анимации."
            );
        }
    }

    public void Dispose()
    {
        wordValidationController.WordFound -= OnWordFound;
    }
}