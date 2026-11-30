
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetterSelectionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LetterSelectionLineRenderer lineRenderer;

    private LetterSelectionInput[] inputs;

    private readonly Dictionary<LetterSelectionInput, char> letterMap =
        new Dictionary<LetterSelectionInput, char>();

    private readonly Dictionary<LetterSelectionInput, ButtonAnimation> buttonAnimations =
        new Dictionary<LetterSelectionInput, ButtonAnimation>();

    private readonly List<LetterSelectionInput> selectedInputs =
        new List<LetterSelectionInput>();

    private bool isSelecting;

    public event Action<string> SelectionChanged;
    public event Action<string> WordCompleted;

    public void SetupAfterFrame(IReadOnlyList<char> letters)
    {
        StartCoroutine(SetupAfterFrameRoutine(letters));
    }

    private IEnumerator SetupAfterFrameRoutine(
        IReadOnlyList<char> letters)
    {
        yield return null;
        Setup(letters);
    }

    public void Setup(IReadOnlyList<char> letters)
    {
        Unsubscribe();
        ClearSelection();

        letterMap.Clear();
        buttonAnimations.Clear();

        if (letters == null || letters.Count == 0)
        {
            Debug.LogError("Список букв пуст!");
            return;
        }

        inputs = GetComponentsInChildren<LetterSelectionInput>(true);

        if (inputs.Length != letters.Count)
        {
            Debug.LogError(
                "Количество букв не совпадает с количеством кнопок!"
            );

            inputs = null;
            return;
        }

        for (int i = 0; i < inputs.Length; i++)
        {
            LetterSelectionInput input = inputs[i];

            letterMap.Add(input, letters[i]);

            ButtonAnimation animation =
                input.GetComponent<ButtonAnimation>();

            if (animation != null)
                buttonAnimations.Add(input, animation);

            input.Pressed += OnPressed;
            input.Entered += OnEntered;
            input.Dragged += OnDragged;
            input.Released += OnReleased;
        }
    }

    private void OnPressed(
        LetterSelectionInput input,
        Vector2 pointerPosition)
    {
        ClearSelection();

        isSelecting = true;

        lineRenderer.SetPointerPosition(pointerPosition);

        AddLetter(input);
    }

    private void OnEntered(LetterSelectionInput input)
    {
        if (!isSelecting)
            return;

        AddLetter(input);
    }

    private void OnDragged(Vector2 pointerPosition)
    {
        if (!isSelecting)
            return;

        lineRenderer.SetPointerPosition(pointerPosition);
    }

    private void OnReleased()
    {
        if (!isSelecting)
            return;

        string word = GetSelectedWord();

        isSelecting = false;

        if (!string.IsNullOrEmpty(word))
            WordCompleted?.Invoke(word);

        ClearSelection();
    }

    private void AddLetter(LetterSelectionInput input)
    {
        if (!letterMap.ContainsKey(input))
            return;

        int selectedIndex = selectedInputs.IndexOf(input);

        // Возврат только к предпоследней букве.
        if (selectedInputs.Count >= 2 &&
            selectedIndex == selectedInputs.Count - 2)
        {
            RemoveLettersAfter(selectedIndex);
            return;
        }

        // Повторный выбор уже выбранной буквы игнорируется.
        if (selectedIndex >= 0)
            return;

        selectedInputs.Add(input);

        if (buttonAnimations.TryGetValue(
            input,
            out ButtonAnimation animation))
        {
            if (animation != null)
                animation.PlaySelect();
        }

        UpdateLinePoints();

        SelectionChanged?.Invoke(GetSelectedWord());
    }

    private void RemoveLettersAfter(int index)
    {
        for (int i = selectedInputs.Count - 1; i > index; i--)
        {
            LetterSelectionInput input = selectedInputs[i];

            if (buttonAnimations.TryGetValue(
                input,
                out ButtonAnimation animation))
            {
                if (animation != null)
                    animation.PlayDeselect();
            }

            selectedInputs.RemoveAt(i);
        }

        UpdateLinePoints();

        SelectionChanged?.Invoke(GetSelectedWord());
    }

    private void UpdateLinePoints()
    {
        List<RectTransform> points =
            new List<RectTransform>(selectedInputs.Count);

        foreach (LetterSelectionInput input in selectedInputs)
        {
            points.Add(input.GetComponent<RectTransform>());
        }

        lineRenderer.SetSelectedPoints(points);
    }

    private string GetSelectedWord()
    {
        char[] characters = new char[selectedInputs.Count];

        for (int i = 0; i < selectedInputs.Count; i++)
        {
            characters[i] = letterMap[selectedInputs[i]];
        }

        return new string(characters);
    }

    private void ClearSelection()
    {
        isSelecting = false;

        foreach (LetterSelectionInput input in selectedInputs)
        {
            if (buttonAnimations.TryGetValue(
                input,
                out ButtonAnimation animation))
            {
                if (animation != null)
                    animation.PlayDeselect();
            }
        }

        selectedInputs.Clear();

        if (lineRenderer != null)
            lineRenderer.Clear();

        SelectionChanged?.Invoke(string.Empty);
    }

    private void Unsubscribe()
    {
        if (inputs == null)
            return;

        foreach (LetterSelectionInput input in inputs)
        {
            if (input == null)
                continue;

            input.Pressed -= OnPressed;
            input.Entered -= OnEntered;
            input.Dragged -= OnDragged;
            input.Released -= OnReleased;
        }

        inputs = null;
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }
}
