using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.Quiz
{
    public class QuizLayoutRegistry : MonoBehaviour
    {
        [Serializable]
        public class LayoutEntry
        {
            public string id;
            public LayoutType layoutType;
            public QuizLayoutBase layoutPrefab;
        }

        [SerializeField]
        private List<LayoutEntry> layoutEntries = new List<LayoutEntry>();

        [SerializeField]
        private QuizLayoutBase fallbackLayout;

        private Dictionary<LayoutType, QuizLayoutBase> layoutCache = new Dictionary<LayoutType, QuizLayoutBase>();
        private bool initialized;

        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (initialized)
                return;

            layoutCache.Clear();
            foreach (var entry in layoutEntries)
            {
                if (entry.layoutPrefab != null && !layoutCache.ContainsKey(entry.layoutType))
                {
                    var instance = Instantiate(entry.layoutPrefab, transform);
                    instance.gameObject.SetActive(false);
                    instance.Initialize();
                    layoutCache[entry.layoutType] = instance;
                }
            }

            initialized = true;
        }

        public QuizLayoutBase GetLayout(LayoutType layoutType)
        {
            if (!initialized)
                Initialize();

            if (layoutCache.TryGetValue(layoutType, out QuizLayoutBase layout))
                return layout;

            Debug.LogWarning($"No layout registered for {layoutType}. Using fallback.");
            return fallbackLayout;
        }

        public QuizLayoutBase[] GetAllLayouts()
        {
            if (!initialized)
                Initialize();

            var layouts = new QuizLayoutBase[layoutCache.Values.Count];
            layoutCache.Values.CopyTo(layouts, 0);
            return layouts;
        }

        public void RegisterLayout(LayoutType layoutType, QuizLayoutBase layoutInstance)
        {
            layoutCache[layoutType] = layoutInstance;
        }
    }
}