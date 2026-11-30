using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Линия выделения букв: гладкая кривая (кубические Безье) через центры букв
/// и до пальца. Поворот размазан по многим точкам, поэтому стыки LineRenderer
/// не раздуваются на острых углах.
/// </summary>
public class LetterSelectionLineRenderer : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private int pointsPerSegment = 20;
    [Tooltip("Насколько сильно скругляется линия в буквах (длина касательной).")]
    [SerializeField, Range(0f, 0.5f)] private float smoothness = 0.2f;

    private readonly List<RectTransform> selectedButtons = new List<RectTransform>();
    private readonly List<Vector3> path = new List<Vector3>();
    private readonly List<Vector3> linePoints = new List<Vector3>();

    private RectTransform canvasRect;
    private Camera canvasCamera;
    private Vector3 pointerWorldPosition;
    private bool hasPointerPosition;

    private void Awake()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        canvasRect = (RectTransform)canvas.transform;
        canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        lineRenderer.useWorldSpace = true;
        lineRenderer.alignment = LineAlignment.TransformZ;
        lineRenderer.transform.rotation = canvasRect.rotation;
        lineRenderer.numCapVertices = 8;
        lineRenderer.numCornerVertices = 0;
        lineRenderer.positionCount = 0;
    }

    public void SetSelectedPoints(IReadOnlyList<RectTransform> buttons)
    {
        selectedButtons.Clear();
        if (buttons != null)
            selectedButtons.AddRange(buttons);
        UpdateLine();
    }

    public void SetPointerPosition(Vector2 screenPosition)
    {
        hasPointerPosition = RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect, screenPosition, canvasCamera, out pointerWorldPosition);
        UpdateLine();
    }

    public void Clear()
    {
        selectedButtons.Clear();
        hasPointerPosition = false;
        lineRenderer.positionCount = 0;
    }

    private void UpdateLine()
    {
        path.Clear();
        foreach (RectTransform button in selectedButtons)
            path.Add(button.position);

        // Хвост к пальцу не добавляем, пока палец почти на последней букве:
        // нулевой отрезок не имеет направления и ломает линию.
        float halfWidth = lineRenderer.widthMultiplier * lineRenderer.transform.lossyScale.x * 0.5f;
        if (hasPointerPosition && path.Count > 0 &&
            Vector3.Distance(path[path.Count - 1], pointerWorldPosition) > halfWidth)
        {
            path.Add(pointerWorldPosition);
        }

        linePoints.Clear();
        for (int i = 0; i < path.Count - 1; i++)
        {
            Vector3 a = path[i];
            Vector3 b = path[i + 1];
            // Касательная в точке = направление от предыдущей точки к следующей
            // (на концах пути касательная нулевая).
            Vector3 c1 = a + Tangent(i) * smoothness;
            Vector3 c2 = b - Tangent(i + 1) * smoothness;

            // У следующих кривых первая точка совпадает с последней предыдущей — пропускаем.
            for (int s = i == 0 ? 0 : 1; s <= pointsPerSegment; s++)
                linePoints.Add(Bezier(a, c1, c2, b, s / (float)pointsPerSegment));
        }

        lineRenderer.positionCount = linePoints.Count;
        lineRenderer.SetPositions(linePoints.ToArray());
    }

    private Vector3 Tangent(int i)
    {
        if (i <= 0 || i >= path.Count - 1)
            return Vector3.zero;
        return path[i + 1] - path[i - 1];
    }

    private static Vector3 Bezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1f - t;
        return u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;
    }
}