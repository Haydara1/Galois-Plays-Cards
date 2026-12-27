using UnityEngine;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler, 
    IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnDrag(PointerEventData eventData)
    {
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }
}