using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CardGame.UI
{
    /// <summary>
    /// Runtime adaptation for modern iPhone screens (safe area + frame rate policy).
    /// </summary>
    public static class IOSRuntimeAdaptationBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            ApplyFrameRatePolicy();
            ApplySafeAreaToAllCanvases();
            SceneManager.sceneLoaded += (_, __) => ApplySafeAreaToAllCanvases();
        }

        private static void ApplyFrameRatePolicy()
        {
            // Keep frame pacing predictable and allow ProMotion devices to reach 120fps.
            QualitySettings.vSyncCount = 0;
            int refresh;
#if UNITY_2022_2_OR_NEWER
            refresh = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
#else
            refresh = Screen.currentResolution.refreshRate;
#endif
            Application.targetFrameRate = refresh >= 100 ? 120 : 60;
        }

        private static void ApplySafeAreaToAllCanvases()
        {
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Canvas canvas in canvases)
            {
                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay && canvas.renderMode != RenderMode.ScreenSpaceCamera)
                {
                    continue;
                }

                RectTransform rect = canvas.GetComponent<RectTransform>();
                if (rect == null)
                {
                    continue;
                }

                if (rect.GetComponent<SafeAreaAdapter>() == null)
                {
                    rect.gameObject.AddComponent<SafeAreaAdapter>();
                }
            }
        }
    }
}
