using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<WheelLetterPositionManager>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.BindInterfacesTo<GameBootstrap>()
            .AsSingle();

        Container.Bind<PlayerModel>()
            .AsSingle();

        Container.Bind<CoinModel>()
            .AsSingle();

        Container.BindInterfacesAndSelfTo<CoinService>()
            .AsSingle();

        Container.Bind<CoinView>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.Bind<WordTilesBuilder>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.BindInterfacesAndSelfTo<LetterSelectionController>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.BindInterfacesTo<LetterSelectionLineRenderer>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.Bind<WordValidationController>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.Bind<LevelCompleteView>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.Bind<WordHintController>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.Bind<HintAnimationController>()
            .FromComponentInHierarchy()
            .AsSingle();
    }
}