using Zenject;

public class LevelInstaller : MonoInstaller
{
    public override void InstallBindings()
    {

        Container.Bind<ILongestWordFinder>()
            .To<LongestWordFinder>()
            .AsSingle();

        Container.Bind<IWordCharacterExtractor>()
            .To<WordCharacterExtractor>()
            .AsSingle();

        Container.Bind<LevelDataProcessor>()
            .AsSingle();
        
        Container.Bind<LevelLoader>()
            .AsSingle();
    }
}