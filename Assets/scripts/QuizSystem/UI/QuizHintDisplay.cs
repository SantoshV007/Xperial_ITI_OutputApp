using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    public class QuizHintDisplay : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup hintCanvasGroup;

        [SerializeField]
        private QuizTextElement hintText;

        [SerializeField]
        private Image hintBackground;

        [SerializeField]
        private float showDuration = 0.4f;

        [SerializeField]
        private Ease showEase = Ease.OutCubic;

        [SerializeField]
        private Color hintColor = new Color(1f, 0.92f, 0.6f, 0.9f);

        private void Awake()
        {
            if (hintCanvasGroup == null)
                hintCanvasGroup = GetComponent<CanvasGroup>();

            if (hintCanvasGroup != null)
            {
                hintCanvasGroup.alpha = 0f;
                hintCanvasGroup.interactable = false;
                hintCanvasGroup.blocksRaycasts = false;
            }
        }

        public void ShowHint(string text)
        {
            if (hintText != null)
            {
                hintText.SetText(text);
                hintText.SetFadeSource(hintCanvasGroup);
            }

            if (hintBackground != null)
                hintBackground.color = hintColor;

            if (hintCanvasGroup != null)
            {
                hintCanvasGroup.alpha = 0f;
                hintCanvasGroup.DOFade(1f, showDuration).SetEase(showEase);
            }
        }

        public void HideHint()
        {
            if (hintCanvasGroup != null)
            {
                hintCanvasGroup.DOFade(0f, showDuration * 0.5f).SetEase(showEase);
            }
        }
    }
}