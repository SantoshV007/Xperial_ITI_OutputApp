using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using DesignPatterns.Quiz;

namespace UserRatingSystem
{
    public class RatingStarSelector : MonoBehaviour
    {
        public const int MaxStars = 5;

        [Header("Assign the 5 star buttons in order (star 1 to star 5)")]
        [SerializeField]
        private Button[] starButtons = new Button[MaxStars];

        [Header("Selection Feel-Good Animation")]
        [Tooltip("How strongly the newly selected (clicked) star pops.")]
        [SerializeField]
        private float punchScale = 0.4f;

        [Tooltip("How strongly the other selected stars pulse during the fill-up ripple.")]
        [SerializeField]
        private float rippleScale = 0.12f;

        [Tooltip("Duration of the pop on each star.")]
        [SerializeField]
        private float punchDuration = 0.45f;

        [Tooltip("Stagger between each star as they ripple in when the rating fills up.")]
        [SerializeField]
        private float rippleStagger = 0.065f;

        [SerializeField]
        private int punchVibrato = 0;

        [SerializeField]
        private float punchElasticity = 1f;

        [SerializeField]
        private Ease popEase = Ease.OutBack;

        private readonly Image[] starImages = new Image[MaxStars];
        private readonly RectTransform[] starRects = new RectTransform[MaxStars];
        private readonly Sequence[] starSequences = new Sequence[MaxStars];
        private int value;

        public int Value => value;
        public event Action<int> OnValueChanged;

        private void Awake()
        {
            int count = Mathf.Min(starButtons.Length, MaxStars);
            for (int i = 0; i < count; i++)
            {
                int index = i + 1;
                if (starButtons[i] != null)
                {
                    starButtons[i].onClick.AddListener(() =>
                    {
                        PlayOptionToggleSound();
                        SetValue(index);
                    });
                    starImages[i] = starButtons[i].targetGraphic as Image;
                    starRects[i] = starButtons[i].transform as RectTransform;
                }
            }
            Refresh();
        }

        public void SetValue(int newValue)
        {
            int previous = value;
            value = Mathf.Clamp(newValue, 0, MaxStars);

            for (int i = 0; i < MaxStars; i++)
                starSequences[i]?.Kill();

            ResetStarTransforms();
            Refresh();
            AnimateSelection(previous, value);

            OnValueChanged?.Invoke(value);
        }

        public void Reset()
        {
            SetValue(0);
        }

        private void PlayOptionToggleSound()
        {
            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            if (audioManager != null)
                audioManager.PlaySoundEffect("OptionToggle");
        }

        private void Refresh()
        {
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                    starImages[i].color = i < value ? new Color(1f, 0.84f, 0f, 1f) : new Color(0.45f, 0.45f, 0.45f, 1f);
            }
        }

        private void ResetStarTransforms()
        {
            for (int i = 0; i < MaxStars; i++)
            {
                if (starRects[i] == null)
                    continue;

                starRects[i].DOKill();
                starRects[i].localScale = Vector3.one;
                starRects[i].localRotation = Quaternion.identity;
            }
        }

        private void AnimateSelection(int previous, int current)
        {
            if (current <= 0)
                return;

            int clicked = current - 1;

            for (int i = 0; i < current; i++)
            {
                if (starRects[i] == null)
                    continue;

                bool isClicked = i == clicked;
                float delay = Mathf.Max(0f, i - Mathf.Max(previous, 1) + 1) * rippleStagger;

                Sequence seq = DOTween.Sequence();
                seq.Insert(delay, starRects[i].DOPunchScale(Vector3.one * (isClicked ? punchScale : rippleScale), punchDuration, punchVibrato, punchElasticity));

                if (isClicked)
                {
                    seq.Insert(delay, starRects[i].DORotate(new Vector3(0f, 0f, 8f), punchDuration * 0.25f).SetEase(Ease.OutQuad));
                    seq.Insert(delay + punchDuration * 0.25f, starRects[i].DORotate(Vector3.zero, punchDuration * 0.35f).SetEase(popEase));
                }

                starSequences[i] = seq;
            }
        }
    }
}