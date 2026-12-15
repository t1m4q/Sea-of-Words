
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LetterSelectionController : MonoBehaviour, ISelectedWordSource
{
    private ILetterSelectionLineRenderer lineRenderer;

    private LetterSelectionInput[] inputs;

    private readonly Dictionary<LetterSelectionInput, char> letterMap =
        new Dictionary<LetterSelectionInput, char>();

    private readonly Dictionary<LetterSelectionInput, IButtonAnimation> buttonAnimations =
        new Dictionary<LetterSelectionInput, IButtonAnimation>();

    private readonly List<LetterSelectionInput> selectedInputs =
        new List<LetterSelectionInput>();

    private bool isSelecting;
    private bool isInputEnabled = true;

    public event Action<string> SelectionChanged;
    public event Action<string> WordCompleted;

    [Inject]
    private void Construct(ILetterSelectionLineRenderer lineRenderer)
    {
        this.lineRenderer = lineRenderer;
    }

    public void SetInputEnabled(bool enabled)
    {
        isInputEnabled = enabled;
    }

    public void SetupAfterFrame(IReadOnlyList<char> letters)
    {
        StartCoroutine(SetupAfterFrameRoutine(letters));
    }

    private IEnumerator SetupAfterFrameRoutine(IReadOnlyList<char> letters)
    {
        yield return null;
        Setup(letters);
    }

    public void Setup(IReadOnlyList<char> letters)
    {
        Unsubscribe();
        ClearSelection();

        isInputEnabled = true;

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
            Debug.LogError("Количество букв не совпадает с количеством кнопок!");

            inputs = null;
            return;
        }

        for (int i = 0; i < inputs.Length; i++)
        {
            LetterSelectionInput input = inputs[i];

            letterMap.Add(input, letters[i]);

            IButtonAnimation animation = input.GetComponent<IButtonAnimation>();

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
        if (!isInputEnabled)
            return;

        ClearSelection();

        isSelecting = true;

        lineRenderer.SetPointerPosition(pointerPosition);

        AddLetter(input);
    }

    private void OnEntered(LetterSelectionInput input)
    {
        if (!isInputEnabled || !isSelecting)
            return;

        AddLetter(input);
    }

    private void OnDragged(Vector2 pointerPosition)
    {
        if (!isInputEnabled || !isSelecting)
            return;

        lineRenderer.SetPointerPosition(pointerPosition);
    }

    private void ClearSelectedButtons()
    {
        foreach (LetterSelectionInput input in selectedInputs)
        {
            if (buttonAnimations.TryGetValue(input, out IButtonAnimation animation))
                animation.PlayDeselect();
        }

        selectedInputs.Clear();
    }
    
    private void OnReleased()
    {
        if (!isInputEnabled || !isSelecting)
            return;

        string word = GetSelectedWord();
        isSelecting = false;

        if (lineRenderer != null)
            lineRenderer.Clear();

        if (!string.IsNullOrEmpty(word))
        {
            WordCompleted?.Invoke(word);
            ClearSelectedButtons();
            return;
        }

        ClearSelection();
    }

    private void AddLetter(LetterSelectionInput input)
    {
        if (!letterMap.ContainsKey(input))
            return;

        int selectedIndex = selectedInputs.IndexOf(input);

        if (selectedInputs.Count >= 2 &&
            selectedIndex == selectedInputs.Count - 2)
        {
            RemoveLettersAfter(selectedIndex);
            return;
        }

        if (selectedIndex >= 0)
            return;

        selectedInputs.Add(input);

        if (buttonAnimations.TryGetValue(input, out IButtonAnimation animation))
            animation.PlaySelect();

        UpdateLinePoints();

        SelectionChanged?.Invoke(GetSelectedWord());
    }

    private void RemoveLettersAfter(int index)
    {
        for (int i = selectedInputs.Count - 1; i > index; i--)
        {
            LetterSelectionInput input = selectedInputs[i];

            if (buttonAnimations.TryGetValue(input, out IButtonAnimation animation))
                animation.PlayDeselect();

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
            points.Add(input.GetComponent<RectTransform>());

        lineRenderer.SetSelectedPoints(points);
    }

    private string GetSelectedWord()
    {
        char[] characters = new char[selectedInputs.Count];

        for (int i = 0; i < selectedInputs.Count; i++)
            characters[i] = letterMap[selectedInputs[i]];

        return new string(characters);
    }

    public void ClearSelection()
    {
        isSelecting = false;

        foreach (LetterSelectionInput input in selectedInputs)
        {
            if (buttonAnimations.TryGetValue(input, out IButtonAnimation animation))
                animation.PlayDeselect();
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
