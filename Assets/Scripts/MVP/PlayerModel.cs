public class PlayerModel
{
    public int CurrentLevelNumber { get; private set; } = 1;

    public void SetCurrentLevel(int levelNumber)
    {
        if (levelNumber <= 0)
            throw new System.ArgumentException("Некорректный номер уровня");

        CurrentLevelNumber = levelNumber;
    }
}