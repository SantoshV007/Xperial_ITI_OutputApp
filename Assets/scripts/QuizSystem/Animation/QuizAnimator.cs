using DG.Tweening;
using UnityEngine;

namespace DesignPatterns.Quiz
{
    public class QuizAnimator : MonoBehaviour
    {
        [SerializeField]
        private float defaultDuration = 0.5f;

        [SerializeField]
        private Ease defaultEase = Ease.OutCubic;

        public void FadeIn(CanvasGroup canvasGroup, float delay = 0f, System.Action onComplete = null)
        {
            if (canvasGroup == null)
            {
                onComplete?.Invoke();
                return;
            }

            canvasGroup.alpha = 0f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;

            canvasGroup.DOFade(1f, defaultDuration)
                .SetDelay(delay)
                .SetEase(defaultEase)
                .OnComplete(() => onComplete?.Invoke());
        }

        public void FadeOut(CanvasGroup canvasGroup, float delay = 0f, System.Action onComplete = null)
        {
            if (canvasGroup == null)
            {
                onComplete?.Invoke();
                return;
            }

            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            canvasGroup.DOFade(0f, defaultDuration * 0.5f)
                .SetDelay(delay)
                .SetEase(defaultEase)
                .OnComplete(() => onComplete?.Invoke());
        }

        public void ScaleIn(RectTransform rect, float delay = 0f, System.Action onComplete = null)
        {
            if (rect == null)
            {
                onComplete?.Invoke();
                return;
            }

            rect.localScale = Vector3.zero;

            rect.DOScale(Vector3.one, defaultDuration)
                .SetDelay(delay)
                .SetEase(Ease.OutBack)
                .OnComplete(() => onComplete?.Invoke());
        }

        public Tween SlideIn(RectTransform rect, Vector2 fromOffset, float delay = 0f, System.Action onComplete = null)
        {
            if (rect == null)
            {
                onComplete?.Invoke();
                return null;
            }

            Vector2 originalPos = rect.anchoredPosition;
            rect.anchoredPosition = originalPos + fromOffset;

            return rect.DOAnchorPos(originalPos, defaultDuration)
                .SetDelay(delay)
                .SetEase(defaultEase)
                .OnComplete(() => onComplete?.Invoke());
        }

        public Tween SlideOut(RectTransform rect, Vector2 toOffset, float delay = 0f, System.Action onComplete = null)
        {
            if (rect == null)
            {
                onComplete?.Invoke();
                return null;
            }

            Vector2 originalPos = rect.anchoredPosition;

            return rect.DOAnchorPos(originalPos + toOffset, defaultDuration * 0.5f)
                .SetDelay(delay)
                .SetEase(defaultEase)
                .OnComplete(() => onComplete?.Invoke());
        }

        public void Pulse(Transform target, float scaleMultiplier = 1.1f, int loopCount = 1)
        {
            if (target == null)
                return;

            target.DOScale(Vector3.one * scaleMultiplier, 0.15f)
                .SetEase(Ease.OutQuad)
                .SetLoops(loopCount * 2, LoopType.Yoyo);
        }

        public SequenceBuilder CreateSequence()
        {
            return new SequenceBuilder(this);
        }

        public class SequenceBuilder
        {
            private QuizAnimator animator;
            private Sequence sequence;

            public SequenceBuilder(QuizAnimator animator)
            {
                this.animator = animator;
                sequence = DOTween.Sequence();
            }

            public SequenceBuilder ThenFadeIn(CanvasGroup cg, float duration = -1f)
            {
                if (cg != null)
                {
                    float dur = duration > 0 ? duration : animator.defaultDuration;
                    cg.alpha = 0f;
                    sequence.Append(cg.DOFade(1f, dur).SetEase(animator.defaultEase));
                }
                return this;
            }

            public SequenceBuilder ThenFadeOut(CanvasGroup cg, float duration = -1f)
            {
                if (cg != null)
                {
                    float dur = duration > 0 ? duration : animator.defaultDuration * 0.5f;
                    sequence.Append(cg.DOFade(0f, dur).SetEase(animator.defaultEase));
                }
                return this;
            }

            public SequenceBuilder ThenDelay(float seconds)
            {
                sequence.AppendInterval(seconds);
                return this;
            }

            public void Play(System.Action onComplete = null)
            {
                if (onComplete != null)
                    sequence.OnComplete(() => onComplete());
            }
        }
    }
}