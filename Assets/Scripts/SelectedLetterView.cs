using TMPro;
using UnityEngine;

public class SelectedLetterView : MonoBehaviour
{
    [SerializeField] private TMP_Text letterText;

    public void SetLetter(char letter)
    {
        if (letterText == null)
        {
            Debug.LogError("LetterText не назначен!", this);
            return;
        }

        letterText.text = letter.ToString();
    }

    public char GetLetter()
    {
        if (letterText == null || string.IsNullOrEmpty(letterText.text))
            return '\0';

        return letterText.text[0];
    }

    public void ClearLetter()
    {
        if (letterText != null)
            letterText.text = string.Empty;
    }
}