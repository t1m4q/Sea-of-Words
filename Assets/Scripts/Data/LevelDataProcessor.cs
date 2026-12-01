public class LevelDataProcessor
{
    private readonly ILongestWordFinder _longestWordFinder;
    private readonly IWordCharacterExtractor _wordCharacterExtractor;

    public LevelDataProcessor(
        ILongestWordFinder longestWordFinder,
        IWordCharacterExtractor wordCharacterExtractor)
    {
        _longestWordFinder = longestWordFinder;
        _wordCharacterExtractor = wordCharacterExtractor;
    }

    public ProcessedLevelData Process(int levelNumber, LevelData levelData)
    {
        string longestWord = _longestWordFinder.Find(levelData.words);

        char[] characters = _wordCharacterExtractor.Extract(levelData.words);

        return new ProcessedLevelData(
            levelNumber,
            levelData.words,
            longestWord,
            characters
        );
    }
}