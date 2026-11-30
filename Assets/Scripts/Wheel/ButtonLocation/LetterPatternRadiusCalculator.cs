using UnityEngine;

public class LetterPatternRadiusCalculator : ILetterPatternRadiusCalculator
{
    public float CalculateRadius(Rect rect, float radiusPercent)
    {
        float minSize = Mathf.Min(
            rect.width,
            rect.height
        );

        return minSize * radiusPercent;
    }
}
