
using System;
using UnityEngine;
using Zenject;

public class GameBootstrap : IInitializable, IDisposable
{
    private readonly PlayerModel _playerModel;
    private readonly LevelLoader _levelLoader;
    private readonly LevelDataProcessor _processor;
    private readonly WheelLetterPositionManager _wheel;
    private readonly WordTilesBuilder _wordTilesBuilder;
    private readonly LetterSelectionController _letterSelectionController;
    private readonly WordValidationController _wordValidationController;
    private readonly WordHintController _wordHintController;
    private readonly LevelCompleteView _levelCompleteView;

    private LevelData pendingLevelData;
    private int pendingLevelNumber;

    public GameBootstrap(
        PlayerModel playerModel,
        LevelLoader levelLoader,
        LevelDataProcessor processor,
        WheelLetterPositionManager wheel,
        WordTilesBuilder wordTilesBuilder,
        LetterSelectionController letterSelectionController,
        WordValidationController wordValidationController,
        WordHintController wordHintController,
        LevelCompleteView levelCompleteView)
    {
        _playerModel = playerModel;
        _levelLoader = levelLoader;
        _processor = processor;
        _wheel = wheel;
        _wordTilesBuilder = wordTilesBuilder;
        _letterSelectionController = letterSelectionController;
        _wordValidationController = wordValidationController;
        _wordHintController = wordHintController;
        _levelCompleteView = levelCompleteView;
    }

    public void Initialize()
    {
        _wordValidationController.LevelCompleted += OnLevelCompleted;
        _levelCompleteView.NextLevelRequested += OnNextLevelRequested;

        _levelCompleteView.Hide();

        LoadLevel(_playerModel.CurrentLevelNumber);
    }

    private void OnLevelCompleted()
    {
        if (pendingLevelData != null)
            return;

        int nextLevel = _playerModel.CurrentLevelNumber + 1;

        LevelData levelData = _levelLoader.Load(nextLevel);

        if (levelData == null)
        {
            Debug.Log("Следующий уровень пока недоступен.");
            return;
        }

        pendingLevelNumber = nextLevel;
        pendingLevelData = levelData;

        _levelCompleteView.Show(nextLevel);
    }

    private void OnNextLevelRequested()
    {
        if (pendingLevelData == null)
            return;

        LevelData levelData = pendingLevelData;
        int levelNumber = pendingLevelNumber;

        pendingLevelData = null;
        pendingLevelNumber = 0;

        _levelCompleteView.Hide();

        _playerModel.SetCurrentLevel(levelNumber);

        SetupLevel(levelNumber, levelData);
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

        _wordValidationController.PrepareLetterPool(processedData.Words);

        _wheel.Setup(processedData.Characters);

        _letterSelectionController.SetupAfterFrame(
            processedData.Characters
        );

        _wordTilesBuilder.Build(processedData.Words);

        _wordValidationController.Setup(processedData.Words);

        _wordHintController.Setup(processedData.Words);

        Debug.Log($"Загружен уровень {levelNumber}");
    }

    public void Dispose()
    {
        _wordValidationController.LevelCompleted -= OnLevelCompleted;
        _levelCompleteView.NextLevelRequested -= OnNextLevelRequested;
    }
}
