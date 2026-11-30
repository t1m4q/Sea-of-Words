public class ProcessedLevelData
{
    public int LevelNumber { get; }
    public string[] Words { get; }
    public string LongestWord { get; }
    public char[] Characters { get; }

    public ProcessedLevelData(
        int levelNumber,
        string[] words,
        string longestWord,
        char[] characters)
    {
        LevelNumber = levelNumber;
        Words = words;
        LongestWord = longestWord;
        Characters = characters;
    }
}