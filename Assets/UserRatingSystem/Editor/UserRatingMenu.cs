using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace UserRatingSystem
{
    public static class UserRatingMenu
    {
        [MenuItem("User Rating System/Create Rating Config")]
        public static void CreateConfig()
        {
            UserRatingConfig config = ScriptableObject.CreateInstance<UserRatingConfig>();
            config.pageTitle = "Rate Your Experience";

            AssetDatabase.CreateAsset(config, "Assets/UserRatingSystem/UserRatingConfig.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = config;
        }

        [MenuItem("User Rating System/Create Rating Page Controller (Scene)")]
        public static void CreateRatingPageController()
        {
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGo = new GameObject("UserRatingCanvas");
                canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
                canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            }

            GameObject pageGo = new GameObject("RatingPageController", typeof(RectTransform), typeof(UserRatingPageController));
            RectTransform rt = pageGo.GetComponent<RectTransform>();
            rt.SetParent(canvas.transform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            UserRatingConfig config = AssetDatabase.LoadAssetAtPath<UserRatingConfig>("Assets/UserRatingSystem/UserRatingConfig.asset");
            if (config != null)
                pageGo.GetComponent<UserRatingPageController>().config = config;

            Selection.activeGameObject = pageGo;
            Debug.Log("RatingPageController created. Assign the ScrollRect, Content, title/date/status texts and Submit button in its inspector.");
        }
    }
}
