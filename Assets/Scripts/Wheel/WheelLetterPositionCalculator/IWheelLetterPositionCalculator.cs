using UnityEngine;

public interface IWheelLetterPositionCalculator
{
    Vector2[] CalculatePositions(
        RectTransform container,
        int buttonCount,
        float radiusPercent,
        float startAngle
   );
}
