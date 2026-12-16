using UnityEngine;
using UnityEngine.EventSystems;

public class MobileFireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private int? pointer;
    public void OnPointerDown(PointerEventData e)
    {
        if (pointer.HasValue) return;
        pointer = e.pointerId;
        PlayerInputController.SetFire(true);
    }
    public void OnPointerUp(PointerEventData e) { if (pointer == e.pointerId) Clear(); }
    private void OnDisable() => Clear();
    private void OnApplicationFocus(bool focused) { if (!focused) Clear(); }
    private void OnApplicationPause(bool paused) { if (paused) Clear(); }
    private void Clear() { pointer = null; PlayerInputController.SetFire(false); }
}
