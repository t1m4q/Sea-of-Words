using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class WheelLetterPositionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button buttonPrefab;
    [SerializeField] private RectTransform buttonsContainer;

    [Header("Settings")]
    [SerializeField, Range(0.1f, 0.5f)]
    private float radiusPercent = 0.35f;

    [SerializeField] private float startAngle = 90f;

    private WheelLetterPositionCalculator positionCalculator;
    private readonly List<Button> buttons = new List<Button>();

    [Inject]
    private void Construct(WheelLetterPositionCalculator calculator)
    {
        positionCalculator = calculator;
    }

    public void Setup(IReadOnlyList<char> letters)
    {
        if (buttonPrefab == null || buttonsContainer == null)
        {
            Debug.LogError("Button Prefab or Container is not assigned!");
            return;
        }

        if (letters == null || letters.Count == 0)
        {
            Debug.LogError("Letters list is empty!");
            return;
        }

        Clear();

        Vector2[] positions = positionCalculator.CalculatePositions(
            buttonsContainer,
            letters.Count,
            radiusPercent,
            startAngle
        );

        for (int i = 0; i < letters.Count; i++)
        {
            Button button = Instantiate(buttonPrefab, buttonsContainer);
            button.GetComponent<RectTransform>().anchoredPosition = positions[i];

            TMP_Text label = button.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = letters[i].ToString();

            buttons.Add(button);
        }
    }

    private void Clear()
    {
        foreach (Button button in buttons)
            Destroy(button.gameObject);

        buttons.Clear();
    }
}