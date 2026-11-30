
using System.Collections.Generic;
using UnityEngine;

public class LetterSelectionLineView : MonoBehaviour  // old
{
    [Header("References")]
    [SerializeField] private LineRenderer fixedLine;
    [SerializeField] private LineRenderer pointerLine;

    private readonly List<Vector3> fixedPoints =
        new List<Vector3>();

    private RectTransform canvasRect;
    private Camera canvasCamera;

    private Vector3 pointerWorldPosition;
    private bool hasPointerPosition;

    private void Awake()
    {
        if (fixedLine == null || pointerLine == null)
        {
            Debug.LogError(
                "FixedLine или PointerLine не назначен!"
            );
            return;
        }

        Canvas canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
        {
            Debug.LogError("Canvas не найден!");
            return;
        }

        canvasRect = canvas.transform as RectTransform;

        canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        ConfigureLine(fixedLine);
        ConfigureLine(pointerLine);

        Clear();
    }

    private void ConfigureLine(LineRenderer line)
    {
        line.useWorldSpace = true;
        line.positionCount = 0;

        line.numCapVertices = 8;
        line.numCornerVertices = 8;
    }

    public void SetSelectedPoints(
        IReadOnlyList<RectTransform> buttons)
    {
        fixedPoints.Clear();

        if (buttons != null)
        {
            foreach (RectTransform button in buttons)
            {
                if (button != null)
                    fixedPoints.Add(button.position);
            }
        }

        UpdateFixedLine();
        UpdatePointerLine();
    }

    public void SetPointerPosition(Vector2 screenPosition)
    {
        if (canvasRect == null || pointerLine == null)
            return;

        if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect,
            screenPosition,
            canvasCamera,
            out Vector3 worldPosition))
        {
            return;
        }

        pointerWorldPosition = worldPosition;
        hasPointerPosition = true;

        UpdatePointerLine();
    }

    private void UpdateFixedLine()
    {
        if (fixedLine == null)
            return;

        fixedLine.positionCount = fixedPoints.Count;

        for (int i = 0; i < fixedPoints.Count; i++)
        {
            fixedLine.SetPosition(i, fixedPoints[i]);
        }
    }

    private void UpdatePointerLine()
    {
        if (pointerLine == null)
            return;

        if (fixedPoints.Count == 0 || !hasPointerPosition)
        {
            pointerLine.positionCount = 0;
            return;
        }

        pointerLine.positionCount = 2;

        pointerLine.SetPosition(
            0,
            fixedPoints[fixedPoints.Count - 1]
        );

        pointerLine.SetPosition(
            1,
            pointerWorldPosition
        );
    }

    public void Clear()
    {
        fixedPoints.Clear();
        hasPointerPosition = false;

        if (fixedLine != null)
            fixedLine.positionCount = 0;

        if (pointerLine != null)
            pointerLine.positionCount = 0;
    }
}
