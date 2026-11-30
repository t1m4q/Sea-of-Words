using TMPro;
using UnityEngine;

public class LetterButtonView : MonoBehaviour
{
    [SerializeField] private TMP_Text letterText;

    private int _letterId;

    public void Initialize(int id, char character)
    {
        _letterId = id;
        letterText.text = character.ToString();
    }
}