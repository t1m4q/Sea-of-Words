using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompleteView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private TMP_Text nextLevelText;

    public event Action NextLevelRequested;

    private void Awake()
    {
        if (panel == null ||
            nextLevelButton == null ||
            nextLevelText == null)
        {
            Debug.LogError(
                "Не все ссылки LevelCompleteView назначены!",
                this
            );

            return;
        }

        panel.SetActive(false);

        nextLevelButton.onClick.AddListener(
            OnNextLevelButtonClicked
        );
    }

    public void Show(int nextLevelNumber)
    {
        if (panel == null || nextLevelText == null)
            return;

        nextLevelText.text = $"Уровень {nextLevelNumber}";

        panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    private void OnNextLevelButtonClicked()
    {
        NextLevelRequested?.Invoke();
    }

    private void OnDestroy()
    {
        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveListener(
                OnNextLevelButtonClicked
            );
        }
    }
}