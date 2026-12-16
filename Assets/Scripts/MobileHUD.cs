using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MobileHUD : MonoBehaviour
{
    private RectTransform root;
    private Rect lastSafeArea;
    private Vector2Int lastSize;
    private GameObject controls;

    public static void Create(Transform parent)
    {
        var rect = OrbitalUI.Rect("MobileHUD", parent, Vector2.zero, Vector2.zero);
        OrbitalUI.Stretch(rect);
        var hud = rect.gameObject.AddComponent<MobileHUD>();
        hud.root = rect;
        hud.Build();
    }

    private void Build()
    {
        var container = OrbitalUI.Rect("TouchControls", root, Vector2.zero, Vector2.zero);
        OrbitalUI.Stretch(container);
        controls = container.gameObject;
        var joystick = OrbitalUI.Block("Joystick", container, new Vector2(260, 260),
            new Vector2(170, 170), new Color(0.18f, 0.4f, 0.5f, 0.38f), Vector2.zero);
        joystick.raycastTarget = true;
        var handle = OrbitalUI.Block("Handle", joystick.transform, new Vector2(96, 96),
            Vector2.zero, new Color(0.4f, 0.85f, 0.95f, 0.65f));
        joystick.gameObject.AddComponent<MobileJoystick>().Configure(joystick.rectTransform, handle.rectTransform);

        var fire = OrbitalUI.Block("Fire", container, new Vector2(220, 220),
            new Vector2(-150, 150), new Color(0.75f, 0.35f, 0.12f, 0.5f), new Vector2(1, 0));
        fire.raycastTarget = true;
        fire.gameObject.AddComponent<MobileFireButton>();
        OrbitalUI.Label("FireLabel", fire.transform, "ОГОНЬ", 32, OrbitalUI.Text,
            new Vector2(200, 80), Vector2.zero, TextAlignmentOptions.Center);

        var pause = OrbitalUI.Button("MobilePause", container, "ПАУЗА",
            new Vector2(180, 70), Vector2.zero, () =>
            {
                var menu = FindFirstObjectByType<PauseMenuController>();
                if (menu != null) menu.RequestPause();
            });
        OrbitalUI.Place((RectTransform)pause.transform, new Vector2(180, 70),
            new Vector2(0, -130), new Vector2(0.5f, 1));
        UpdateSafeArea();
    }

    private void Update()
    {
        UpdateSafeArea();
        bool active = Time.timeScale > 0f &&
            (GameManager.Instance == null || !GameManager.Instance.IsGameOver);
        if (controls != null && controls.activeSelf != active) controls.SetActive(active);
    }

    private void UpdateSafeArea()
    {
        if (Screen.width <= 0 || Screen.height <= 0) return;
        Rect safe = Screen.safeArea;
        var size = new Vector2Int(Screen.width, Screen.height);
        if (safe == lastSafeArea && size == lastSize) return;
        lastSafeArea = safe;
        lastSize = size;
        root.anchorMin = new Vector2(safe.xMin / size.x, safe.yMin / size.y);
        root.anchorMax = new Vector2(safe.xMax / size.x, safe.yMax / size.y);
        root.offsetMin = root.offsetMax = Vector2.zero;
    }
}
