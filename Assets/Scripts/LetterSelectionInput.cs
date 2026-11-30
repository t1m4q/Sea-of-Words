using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class LetterSelectionInput : MonoBehaviour,
    IPointerDownHandler,
    IPointerEnterHandler,
    IPointerUpHandler,
    IDragHandler
{
    public event Action<LetterSelectionInput, Vector2> Pressed;
    public event Action<LetterSelectionInput> Entered;
    public event Action<Vector2> Dragged;
    public event Action Released;

    public void OnPointerDown(PointerEventData eventData)
    {
        Pressed?.Invoke(this, eventData.position);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Entered?.Invoke(this);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Dragged?.Invoke(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Released?.Invoke();
    }
}