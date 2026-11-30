using UnityEngine;
using Zenject;

public class WheelLetterPositionCalculator : IWheelLetterPositionCalculator
{
    private readonly ILetterPatternRadiusCalculator _radiusCalculator;
    private readonly ILetterPatternAngleCalculator _angleCalculator; 
    
    public WheelLetterPositionCalculator(
        ILetterPatternRadiusCalculator radiusCalculator,
        ILetterPatternAngleCalculator angleCalculator)
    {
        _radiusCalculator = radiusCalculator;  
        _angleCalculator = angleCalculator;
    }

    public Vector2[] CalculatePositions(
        RectTransform container,
        int buttonCount,
        float radiusPercent,
        float startAngle)
    {
        float radius = _radiusCalculator.CalculateRadius(
            container.rect,
            radiusPercent
        );

        float angleStep = _angleCalculator.CalculateAngleStep(buttonCount);

        Vector2[] positions = new Vector2[buttonCount];

        for (int i = 0; i < buttonCount; i++)
        {
            float angle = startAngle + angleStep * i;
            float radians = angle * Mathf.Deg2Rad;

            float x = radius * Mathf.Cos(radians);
            float y = radius * Mathf.Sin(radians);

            positions[i] = new Vector2(x, y);
        }

        return positions;
    }
}