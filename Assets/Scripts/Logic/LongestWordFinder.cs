using System.Linq;

public class LongestWordFinder : ILongestWordFinder
{
    public string Find(string[] words)
    {
        if (words == null || words.Length == 0)
            return null;

        return words
            .OrderByDescending(word => word.Length)
            .First();
    }
}