using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DesignPatterns.Quiz;

namespace ModularSequenceSystem
{
    /// <summary>
    /// UI Component that listens to SubtitleBehaviour timeline events and updates text on screen.
    /// Supports TextMeshProUGUI, standard UI Text, QuizTextElement, and optional CanvasGroup alpha toggling.
    /// </summary>
    public class SubtitleReceiver : MonoBehaviour
    {
        [Header("Text UI References")]
        [Tooltip("Optional TextMeshProUGUI component for rendering subtitles.")]
        public TextMeshProUGUI tmpText;

        [Tooltip("Optional standard UnityEngine UI Text component for rendering subtitles.")]
        public Text uiText;

        [Tooltip("Optional QuizTextElement for rendering subtitles via UI Toolkit overlay.")]
        public QuizTextElement quizTextElement;

        [Header("Panel Display Settings")]
        [Tooltip("Optional parent GameObject/Panel containing background graphics to show/hide when subtitles play.")]
        public GameObject subtitlePanel;

        [Tooltip("Optional CanvasGroup to toggle visibility/interactivity smoothly via alpha.")]
        public CanvasGroup canvasGroup;

        private void OnEnable()
        {
            SubtitleBehaviour.OnSubtitleActive += ShowSubtitle;
            SubtitleBehaviour.OnSubtitleCleared += HideSubtitle;

            HideSubtitle();
        }

        private void OnDisable()
        {
            SubtitleBehaviour.OnSubtitleActive -= ShowSubtitle;
            SubtitleBehaviour.OnSubtitleCleared -= HideSubtitle;
        }

        private void ShowSubtitle(string text)
        {
            if (tmpText != null)
            {
                tmpText.text = text;
            }

            if (uiText != null)
            {
                uiText.text = text;
            }

            if (quizTextElement != null)
            {
                quizTextElement.SetText(text);
            }

            if (subtitlePanel != null)
            {
                subtitlePanel.SetActive(true);
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = false;
            }
        }

        private void HideSubtitle()
        {
            if (tmpText != null)
            {
                tmpText.text = string.Empty;
            }

            if (uiText != null)
            {
                uiText.text = string.Empty;
            }

            if (quizTextElement != null)
            {
                quizTextElement.SetText(string.Empty);
            }

            if (subtitlePanel != null)
            {
                subtitlePanel.SetActive(false);
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }
        }
    }
}
