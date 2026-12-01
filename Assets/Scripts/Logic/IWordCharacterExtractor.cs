using System.Collections.Generic;

public interface IWordCharacterExtractor
{
    char[] Extract(IReadOnlyList<string> words);
}   