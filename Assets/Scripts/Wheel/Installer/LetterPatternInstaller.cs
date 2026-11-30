using Zenject;

    public class LetterPatternInstaller : MonoInstaller 
    {
        public override void InstallBindings()
        {
            Container.Bind<ILetterPatternRadiusCalculator>()
                .To<LetterPatternRadiusCalculator>()
                .AsSingle();

            Container.Bind<ILetterPatternAngleCalculator>()
                .To<LetterPatternAngleCalculator>()
                .AsSingle();

            Container.Bind<IWheelLetterPositionCalculator>()
                .To<WheelLetterPositionCalculator>()
                .AsSingle();
        }
    }