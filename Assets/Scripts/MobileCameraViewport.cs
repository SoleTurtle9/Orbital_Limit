using UnityEngine;
using UnityEngine.SceneManagement;

// Preserve the desktop playfield and spawn balance on mobile screens.
public class MobileCameraViewport : MonoBehaviour
{
    private Camera target;
    private const float ReferenceAspect = 16f / 9f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!Application.isMobilePlatform || scene.name != "Game") return;
        Camera camera = Camera.main;
        if (camera != null && camera.GetComponent<MobileCameraViewport>() == null)
            camera.gameObject.AddComponent<MobileCameraViewport>();
    }

    private void Awake() => target = GetComponent<Camera>();

    private void LateUpdate()
    {
        if (target == null || Screen.width <= 0 || Screen.height <= 0) return;
        float aspect = (float)Screen.width / Screen.height;
        // Keep the entire reference playfield visible, without expanding gameplay bounds.
        float height = Mathf.Max(5f, 5f * ReferenceAspect / aspect);
        if (target.orthographic) target.orthographicSize = height;
    }
}
