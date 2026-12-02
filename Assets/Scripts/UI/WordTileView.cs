using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WordTileView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image tileImage;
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

    public void PlaySuccessVisual(Color successColor)
    {
        if (tileImage != null)
            tileImage.color = successColor;

        if (letterText != null)
            letterText.color = Color.white;
    }
}