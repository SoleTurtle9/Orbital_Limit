using UnityEngine;
using UnityEngine.EventSystems;

public static class PlayerInputController
{
    private static Vector2 touchMovement;
    private static bool touchFire;

    public static Vector2 Movement => Application.isMobilePlatform
        ? touchMovement
        : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

    public static bool FireRequested => Application.isMobilePlatform
        ? touchFire
        : Input.GetKey(KeyCode.Space) ||
          (Input.GetMouseButton(0) && (EventSystem.current == null ||
           !EventSystem.current.IsPointerOverGameObject()));

    public static void SetMovement(Vector2 value) => touchMovement = Vector2.ClampMagnitude(value, 1f);
    public static void SetFire(bool value) => touchFire = value;
    public static void ResetTouch() { touchMovement = Vector2.zero; touchFire = false; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize() => ResetTouch();
}
