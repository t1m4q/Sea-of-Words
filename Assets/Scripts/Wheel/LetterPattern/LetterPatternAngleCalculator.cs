using UnityEngine;

public class LetterPatternAngleCalculator :  ILetterPatternAngleCalculator
{
    private const float FullAngle = 360; 
    
    public float CalculateAngleStep(int buttonCount)
    {
        
        if (buttonCount <= 0)
            return 0f;

        return FullAngle / buttonCount;
    }
}
