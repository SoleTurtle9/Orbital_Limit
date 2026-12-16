using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform area;
    [SerializeField] private RectTransform handle;
    private int? pointer;

    public void Configure(RectTransform inputArea, RectTransform inputHandle)
    {
        area = inputArea;
        handle = inputHandle;
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (pointer.HasValue) return;
        pointer = e.pointerId;
        OnDrag(e);
    }

    public void OnDrag(PointerEventData e)
    {
        if (pointer != e.pointerId || area == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out Vector2 local)) return;
        float radius = Mathf.Max(1f, Mathf.Min(area.rect.width, area.rect.height) * 0.5f);
        Vector2 value = Vector2.ClampMagnitude((local - area.rect.center) / radius, 1f);
        PlayerInputController.SetMovement(value);
        if (handle != null) handle.anchoredPosition = value * radius * 0.65f;
    }

    public void OnPointerUp(PointerEventData e) { if (pointer == e.pointerId) Clear(); }
    private void OnDisable() => Clear();
    private void OnApplicationFocus(bool focused) { if (!focused) Clear(); }
    private void OnApplicationPause(bool paused) { if (paused) Clear(); }
    private void Clear()
    {
        pointer = null;
        PlayerInputController.SetMovement(Vector2.zero);
        if (handle != null) handle.anchoredPosition = Vector2.zero;
    }
}
