using System.Collections.Generic;
using UnityEngine;

public interface ILetterSelectionLineRenderer
{ 
        void SetSelectedPoints(IReadOnlyList<RectTransform> buttons);
        void SetPointerPosition(Vector2 screenPosition);
        void Clear();
}
