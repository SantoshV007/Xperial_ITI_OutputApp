using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace DesignPatterns.Quiz
{
    public class QuizOptionButton : MonoBehaviour
    {
        [SerializeField]
        private Button button;

        [SerializeField]
        private QuizTextElement optionText;

        [SerializeField]
        private QuizTextElement optionSymbolText;

        [SerializeField]
        private CanvasGroup canvasGroup;

        [SerializeField]
        private Image backgroundImage;

        [SerializeField]
        private GlowPulseEffect glowPulse;

        [SerializeField]
        private Color normalColor = Color.white;

        [SerializeField]
        private Color selectedColor = new Color(0.2f, 0.6f, 1f);

        [SerializeField]
        private Color correctColor = new Color(0.2f, 0.8f, 0.2f);

        [SerializeField]
        private Color incorrectColor = new Color(0.8f, 0.2f, 0.2f);

        private int optionIndex;
        private QuizOptionData optionData;
        private bool isSelected;
        private QuizManager quizManager;
        private Sequence sizeSequence;

        public int Index => optionIndex;

        private void Awake()
        {
            if (button == null)
                button = GetComponent<Button>();

            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            if (button != null)
                button.onClick.AddListener(OnClick);

            quizManager = FindObjectOfType<QuizManager>();
        }

        public void Setup(int index, QuizOptionData data)
        {
            optionIndex = index;
            optionData = data;

            if (optionText != null)
                optionText.SetText(data.OptionText);

            if (optionSymbolText != null)
                optionSymbolText.SetText(data.OptionSymbolText);

            if (backgroundImage != null)
                backgroundImage.color = normalColor;

            if (glowPulse != null)
                glowPulse.Hide();

            isSelected = false;
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;

            if (backgroundImage != null)
                backgroundImage.color = selected ? selectedColor : normalColor;

            if (glowPulse != null)
            {
                if (selected)
                    glowPulse.Show(selectedColor);
                else
                    glowPulse.Hide();
            }
        }

        public void SetSizeScale(Vector3 targetScale, float duration, Ease ease)
        {
            sizeSequence?.Kill();

            if (duration <= 0f)
            {
                transform.localScale = targetScale;
                return;
            }

            sizeSequence = DOTween.Sequence();
            sizeSequence.Append(transform.DOScale(targetScale, duration).SetEase(ease));
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null)
                button.interactable = interactable;

            if (canvasGroup != null)
            {
                canvasGroup.interactable = interactable;
                canvasGroup.blocksRaycasts = interactable;
            }
        }

        public void ShowResult(bool isCorrect)
        {
            if (backgroundImage != null)
                backgroundImage.color = isCorrect ? correctColor : incorrectColor;

            if (glowPulse != null)
                glowPulse.Show(isCorrect ? correctColor : incorrectColor);
        }

        private void OnClick()
        {
            SetSelected(!isSelected);

            if (quizManager != null)
                quizManager.OnOptionToggled(optionIndex, isSelected);
        }

        private void OnDestroy()
        {
            sizeSequence?.Kill();
        }
    }
}
