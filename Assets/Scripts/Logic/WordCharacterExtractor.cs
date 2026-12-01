using System.Collections.Generic;

public class WordCharacterExtractor : IWordCharacterExtractor
{
    public char[] Extract(IReadOnlyList<string> words)
    {
        if (words == null || words.Count == 0)
            return new char[0];

        Dictionary<char, int> maxOccurrences = new Dictionary<char, int>();

        foreach (string word in words)
        {
            if (string.IsNullOrEmpty(word))
                continue;

            Dictionary<char, int> wordOccurrences = new Dictionary<char, int>();

            foreach (char character in word.ToUpperInvariant())
            {
                if (!wordOccurrences.ContainsKey(character))
                    wordOccurrences[character] = 0;

                wordOccurrences[character]++;
            }

            foreach (var pair in wordOccurrences)
            {
                if (!maxOccurrences.ContainsKey(pair.Key) ||
                    pair.Value > maxOccurrences[pair.Key])
                {
                    maxOccurrences[pair.Key] = pair.Value;
                }
            }
        }

        List<char> characters = new List<char>();

        foreach (var pair in maxOccurrences)
        {
            for (int i = 0; i < pair.Value; i++)
                characters.Add(pair.Key);
        }

        return characters.ToArray();
    }
}