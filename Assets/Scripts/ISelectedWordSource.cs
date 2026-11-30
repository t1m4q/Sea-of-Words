using System;

public interface ISelectedWordSource
{
    event Action<string> SelectionChanged;
}