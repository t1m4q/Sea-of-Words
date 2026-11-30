using TMPro;
using UnityEngine;
using Zenject;

public class SelectedWordView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text wordText;

    private ISelectedWordSource selectedWordSource;

    [Inject]
    private void Construct(ISelectedWordSource selectedWordSource)
    {
        this.selectedWordSource = selectedWordSource;
    }

    private void OnEnable()
    {
        if (selectedWordSource == null)
        {
            Debug.LogError("ISelectedWordSource не внедрён!", this);
            return;
        }

        selectedWordSource.SelectionChanged += UpdateWord;

        UpdateWord(string.Empty);
    }

    private void OnDisable()
    {
        if (selectedWordSource != null)
            selectedWordSource.SelectionChanged -= UpdateWord;
    }

    private void UpdateWord(string word)
    {
        if (wordText != null)
            wordText.text = word;
    }
}