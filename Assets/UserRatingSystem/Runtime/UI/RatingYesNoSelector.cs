using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using DesignPatterns.Quiz;

namespace UserRatingSystem
{
    public class RatingYesNoSelector : MonoBehaviour
    {
        [Header("Assign the Yes and No buttons")]
        [SerializeField]
        private Button yesButton;

        [SerializeField]
        private Button noButton;

        [Header("Selection Feel-Good Animation")]
        [Tooltip("How strongly the selected button pops.")]
        [SerializeField]
        private float punchScale = 0.18f;

        [Tooltip("Duration of the pop on the selected button.")]
        [SerializeField]
        private float punchDuration = 0.4f;

        [SerializeField]
        private int punchVibrato = 0;

        [SerializeField]
        private float punchElasticity = 1f;

        [SerializeField]
        private Ease popEase = Ease.OutBack;

        private Image yesImage;
        private Image noImage;
        private RectTransform yesRect;
        private RectTransform noRect;
        private Color yesIdle;
        private Color noIdle;
        private Sequence yesSequence;
        private Sequence noSequence;
        private bool hasValue;
        private bool value;

        public bool? Value => hasValue ? value : (bool?)null;
        public event Action<bool?> OnValueChanged;

        private void Awake()
        {
            yesImage = yesButton != null ? yesButton.targetGraphic as Image : null;
            noImage = noButton != null ? noButton.targetGraphic as Image : null;
            yesRect = yesButton != null ? yesButton.transform as RectTransform : null;
            noRect = noButton != null ? noButton.transform as RectTransform : null;
            yesIdle = yesImage != null ? yesImage.color : new Color(0.16f, 0.55f, 0.25f, 1f);
            noIdle = noImage != null ? noImage.color : new Color(0.6f, 0.25f, 0.2f, 1f);

            if (yesButton != null)
                yesButton.onClick.AddListener(() =>
                {
                    PlayOptionToggleSound();
                    SetValue(true);
                });
            if (noButton != null)
                noButton.onClick.AddListener(() =>
                {
                    PlayOptionToggleSound();
                    SetValue(false);
                });
        }

        public void SetValue(bool newValue)
        {
            hasValue = true;
            value = newValue;

            if (yesImage != null)
                yesImage.color = newValue ? new Color(0.1f, 0.9f, 0.25f, 1f) : yesIdle;
            if (noImage != null)
                noImage.color = !newValue ? new Color(0.9f, 0.2f, 0.15f, 1f) : noIdle;

            AnimateSelection(newValue);

            OnValueChanged?.Invoke(Value);
        }

        private void PlayOptionToggleSound()
        {
            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            if (audioManager != null)
                audioManager.PlaySoundEffect("OptionToggle");
        }

        public void Reset()
        {
            hasValue = false;

            yesSequence?.Kill();
            noSequence?.Kill();
            ResetTransform(yesRect);
            ResetTransform(noRect);

            if (yesImage != null)
                yesImage.color = yesIdle;
            if (noImage != null)
                noImage.color = noIdle;
            OnValueChanged?.Invoke(Value);
        }

        private void AnimateSelection(bool selected)
        {
            RectTransform selectedRect = selected ? yesRect : noRect;
            RectTransform otherRect = selected ? noRect : yesRect;
            Sequence selectedSequence = selected ? yesSequence : noSequence;
            Sequence otherSequence = selected ? noSequence : yesSequence;

            selectedSequence?.Kill();
            otherSequence?.Kill();
            ResetTransform(otherRect);

            if (selectedRect == null)
                return;

            selectedSequence = DOTween.Sequence();
            selectedSequence.Append(selectedRect.DOPunchScale(Vector3.one * punchScale, punchDuration, punchVibrato, punchElasticity));
            selectedSequence.Join(selectedRect.DORotate(new Vector3(0f, 0f, selected ? 6f : -6f), punchDuration * 0.25f).SetEase(Ease.OutQuad));
            selectedSequence.Insert(punchDuration * 0.25f, selectedRect.DORotate(Vector3.zero, punchDuration * 0.35f).SetEase(popEase));

            if (selected)
                yesSequence = selectedSequence;
            else
                noSequence = selectedSequence;
        }

        private static void ResetTransform(RectTransform rect)
        {
            if (rect == null)
                return;

            rect.DOKill();
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
        }
    }
}