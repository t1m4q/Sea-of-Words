using Zenject;

namespace Wheel
{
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

            Container.Bind<WheelLetterPositionCalculator>()
                .AsSingle(); // добавить интерфейс
        }
    }
}