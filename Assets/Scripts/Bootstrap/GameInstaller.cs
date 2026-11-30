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
        
        Container.Bind<WordTilesBuilder>()
            .FromComponentInHierarchy()
            .AsSingle();
        
        Container.Bind<LetterSelectionController>()
            .FromComponentInHierarchy()
            .AsSingle();
        
        Container.Bind<WordValidationController>()
            .FromComponentInHierarchy()
            .AsSingle();
    }
}