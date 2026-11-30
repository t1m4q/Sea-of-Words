using TMPro;
using UnityEngine;

public class SelectedWordView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text wordText;
    [SerializeField] private LetterSelectionController selectionController;

    private void OnEnable()
    {
        if (selectionController == null)
        {
            Debug.LogError("LetterSelectionController не назначен!");
            return;
        }

        selectionController.SelectionChanged += UpdateWord;

        UpdateWord(string.Empty);
    }

    private void OnDisable()
    {
        if (selectionController != null)
            selectionController.SelectionChanged -= UpdateWord;
    }

    private void UpdateWord(string word)
    {
        if (wordText != null)
            wordText.text = word;
    }
}