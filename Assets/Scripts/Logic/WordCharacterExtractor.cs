public class WordCharacterExtractor : IWordCharacterExtractor
{
    public char[] Extract(string word)
    {
        if (string.IsNullOrEmpty(word))
            return new char[0];

        return word.ToCharArray();
    }
}