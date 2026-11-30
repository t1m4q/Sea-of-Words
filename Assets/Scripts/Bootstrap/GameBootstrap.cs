
using UnityEngine;
using Zenject;

public class GameBootstrap : IInitializable
{
    private readonly PlayerModel _playerModel;
    private readonly LevelLoader _levelLoader;
    private readonly LevelDataProcessor _processor;
    private readonly WheelLetterPositionManager _wheel;
    private readonly WordTilesBuilder _wordTilesBuilder;
    private readonly LetterSelectionController _letterSelectionController;
    private readonly WordValidationController _wordValidationController;

    public GameBootstrap(
        PlayerModel playerModel,
        LevelLoader levelLoader,
        LevelDataProcessor processor,
        WheelLetterPositionManager wheel,
        WordTilesBuilder wordTilesBuilder,
        LetterSelectionController letterSelectionController,
        WordValidationController wordValidationController)
    {
        _playerModel = playerModel;
        _levelLoader = levelLoader;
        _processor = processor;
        _wheel = wheel;
        _wordTilesBuilder = wordTilesBuilder;
        _letterSelectionController = letterSelectionController;
        _wordValidationController = wordValidationController;
    }

    public void Initialize()
    {
        _wordValidationController.LevelCompleted += OnLevelCompleted;

        LoadLevel(_playerModel.CurrentLevelNumber);
    }

    private void OnLevelCompleted()
    {
        int nextLevel = _playerModel.CurrentLevelNumber + 1;

        LevelData levelData = _levelLoader.Load(nextLevel);

        if (levelData == null)
        {
            Debug.Log("Следующий уровень пока недоступен.");
            return;
        }

        _playerModel.SetCurrentLevel(nextLevel);

        SetupLevel(nextLevel, levelData);
    }

    private void LoadLevel(int levelNumber)
    {
        LevelData levelData = _levelLoader.Load(levelNumber);

        if (levelData == null)
            return;

        SetupLevel(levelNumber, levelData);
    }

    private void SetupLevel(int levelNumber, LevelData levelData)
    {
        ProcessedLevelData processedData =
            _processor.Process(levelNumber, levelData);

        _wheel.Setup(processedData.Characters);

        _letterSelectionController.SetupAfterFrame(processedData.Characters);

        _wordTilesBuilder.Build(processedData.Words);

        _wordValidationController.Setup(processedData.Words);

        Debug.Log($"Загружен уровень {levelNumber}");
    }
}
