using System.IO;
using System.Text.RegularExpressions;

public class LevelNumberExtractor : ILevelNumberExtractor
{
    public int Extract(string fileName)
    {
        string name = Path.GetFileNameWithoutExtension(fileName);

        Match match = Regex.Match(name, @"^level(\d+)$");

        if (!match.Success)
            throw new System.ArgumentException("Invalid level name");

        return int.Parse(match.Groups[1].Value);
    }
}