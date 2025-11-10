using UnityEngine;

public class DragAndDrop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Vector3 mousePosition;

    bool isDragging = false;

    private Vector3 getmousepos()
    {
        return Camera.main.WorldToScreenPoint(transform.position);
    }

    private void OnMouseDown()
    {
        isDragging = true;
        mousePosition = Input.mousePosition - getmousepos();
    }

    private void OnMouseDrag()
    {
        if (isDragging)
        transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition - mousePosition);
    }

    private void OnMouseUp()
    {
        isDragging = false;
    }

    public void EndDrag()
    {
        isDragging = false;
    }
}
