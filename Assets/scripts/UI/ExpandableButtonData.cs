using System;
using UnityEngine;

namespace DesignPatterns.UI
{
    [Serializable]
    public class ExpandableButtonData
    {
        [Tooltip("The main button GameObject that toggles sub-buttons open/closed.")]
        public GameObject mainButton;

        [Tooltip("RectTransform that holds the sub-buttons. Toggled when the main button is clicked.")]
        public RectTransform subButtonContainer;

        [Tooltip("Individual sub-button GameObjects inside the container.")]
        public GameObject[] subButtons;

        [Tooltip("Scene name to load when each sub-button is clicked. Must match a scene in Build Settings. Leave empty to do nothing.")]
        public string[] sceneNames;

        [Tooltip("Optional label text shown on the main button.")]
        public TMPro.TextMeshProUGUI label;
    }
}
