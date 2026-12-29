using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    public class QuizBeadTracker : MonoBehaviour
    {
        [System.Serializable]
        public class StateSprites
        {
            public Sprite pending;
            public Sprite current;
            public Sprite correct;
            public Sprite wrong;
        }

        [SerializeField]
        private RectTransform rowRoot;

        [SerializeField]
        private StateSprites beadSprites = new StateSprites();

        [SerializeField]
        private StateSprites lineSprites = new StateSprites();

        [SerializeField]
        private Vector2 beadSize = new Vector2(48f, 48f);

        [SerializeField]
        private Vector2 lineSize = new Vector2(60f, 12f);

        [SerializeField]
        private float spacing = 0f;

        [Tooltip("Horizontal gap around each connecting line (on both sides). Negative values create overlap.")]
        [SerializeField]
        private float padding = 0f;

        [Header("Appearance Animation")]
        [SerializeField]
        private float appearStagger = 0.1f;

        [SerializeField]
        private float appearDuration = 0.3f;

        [SerializeField]
        private Ease appearEase = Ease.OutBack;

        [SerializeField]
        private float appearStartScale = 0.2f;

        [Header("Result Animation")]
        [Tooltip("How much the bead scales up when its result is shown.")]
        [SerializeField]
        private float resultPunchScale = 1.45f;

        [SerializeField]
        private float resultPunchDuration = 0.3f;

        [SerializeField]
        private Ease resultPunchEase = Ease.OutBack;

        [Tooltip("Alpha the bead blinks down to during the result punch.")]
        [SerializeField]
        [Range(0f, 1f)]
        private float resultBlinkAlpha = 0.35f;

        [SerializeField]
        private bool blinkBeadOnResult = true;

        [Tooltip("Whether the connecting line also pulses when the result is shown.")]
        [SerializeField]
        private bool pulseLineOnResult = true;

        [SerializeField]
        private float linePunchScale = 1.3f;

        [Header("Background Animation")]
        [Tooltip("Optional background image behind the beads that fades/scales in with the appearance animation.")]
        [SerializeField]
        private Image backgroundImage;

        [SerializeField]
        private float backgroundAppearDuration = 0.4f;

        [SerializeField]
        private float backgroundAppearDelay = 0f;

        [SerializeField]
        private Ease backgroundAppearEase = Ease.OutBack;

        [SerializeField]
        private float backgroundAppearStartScale = 0.6f;

        [Header("Disappear Animation")]
        [Tooltip("Stagger between each bead/line when disappearing.")]
        [SerializeField]
        private float disappearStagger = 0.05f;

        [SerializeField]
        private float disappearDuration = 0.3f;

        [SerializeField]
        private Ease disappearEase = Ease.InBack;

        private Sequence appearSequence;
        private Sequence resultSequence;
        private Sequence disappearSequence;
        private readonly List<Image> beads = new List<Image>();
        private readonly List<Image> lines = new List<Image>();
        private int currentIndex = -1;
        private int currentLineIndex = -1;

        public void Initialize(int count)
        {
            ClearRow();
            currentIndex = -1;
            currentLineIndex = -1;

            int questionCount = Mathf.Max(0, count);
            if (rowRoot == null || questionCount == 0)
                return;

            for (int i = 0; i < questionCount; i++)
            {
                Image bead = CreateItem(rowRoot, beadSprites.pending, beadSize, "Bead_" + i);
                beads.Add(bead);

                if (i < questionCount - 1)
                {
                    Image line = CreateItem(rowRoot, lineSprites.pending, lineSize, "Line_" + i);
                    lines.Add(line);
                }
            }

            LayoutRow();
            PrepareItems();
        }

        public void PrepareItems()
        {
            PrepareBackground();

            for (int i = 0; i < beads.Count; i++)
                PrepareItem(beads[i]);

            for (int i = 0; i < lines.Count; i++)
                PrepareItem(lines[i]);
        }

        public void AnimateAppearance()
        {
            appearSequence?.Kill();
            appearSequence = DOTween.Sequence();

            AppendBackgroundAppear();

            float backgroundEnd = backgroundImage != null
                ? backgroundAppearDelay + backgroundAppearDuration
                : 0f;

            float delay = backgroundEnd;
            int lineIndex = 0;

            for (int i = 0; i < beads.Count; i++)
            {
                Image bead = beads[i];
                PrepareItem(bead);
                AppendAppear(bead, delay);
                delay += appearStagger;

                if (i < lines.Count)
                {
                    Image line = lines[lineIndex];
                    PrepareItem(line);
                    AppendAppear(line, delay);
                    delay += appearStagger;
                    lineIndex++;
                }
            }
        }

        public void AnimateDisappear(System.Action onComplete = null)
        {
            disappearSequence?.Kill();
            disappearSequence = DOTween.Sequence();

            float delay = 0f;
            int lineIndex = 0;

            for (int i = 0; i < beads.Count; i++)
            {
                Image bead = beads[i];
                if (bead != null)
                {
                    disappearSequence.Insert(delay, bead.DOFade(0f, disappearDuration).SetEase(disappearEase));
                    disappearSequence.Insert(delay, bead.rectTransform.DOScale(Vector3.one * appearStartScale, disappearDuration).SetEase(disappearEase));
                }
                delay += disappearStagger;

                if (i < lines.Count)
                {
                    Image line = lines[lineIndex];
                    if (line != null)
                    {
                        disappearSequence.Insert(delay, line.DOFade(0f, disappearDuration).SetEase(disappearEase));
                        disappearSequence.Insert(delay, line.rectTransform.DOScale(Vector3.one * appearStartScale, disappearDuration).SetEase(disappearEase));
                    }
                    lineIndex++;
                    delay += disappearStagger;
                }
            }

            if (backgroundImage != null)
            {
                disappearSequence.Insert(0f, backgroundImage.DOFade(0f, disappearDuration).SetEase(disappearEase));
                disappearSequence.Insert(0f, backgroundImage.rectTransform.DOScale(Vector3.one * backgroundAppearStartScale, disappearDuration).SetEase(disappearEase));
            }

            if (onComplete != null)
                disappearSequence.OnComplete(() => onComplete());
        }

        public void SetCurrent(int index)
        {
            if (currentIndex >= 0 && currentIndex < beads.Count &&
                beads[currentIndex].sprite == beadSprites.current)
            {
                beads[currentIndex].sprite = beadSprites.pending;
            }

            if (currentLineIndex >= 0 && currentLineIndex < lines.Count &&
                lines[currentLineIndex].sprite == lineSprites.current)
            {
                lines[currentLineIndex].sprite = lineSprites.pending;
            }

            currentIndex = index;

            if (index >= 0 && index < beads.Count)
                beads[index].sprite = beadSprites.current;

            currentLineIndex = -1;
            if (index >= 0 && index < lines.Count)
            {
                currentLineIndex = index;
                lines[index].sprite = lineSprites.current;
            }
        }

        public void MarkResult(int index, bool isCorrect)
        {
            if (index < 0 || index >= beads.Count)
                return;

            beads[index].sprite = isCorrect ? beadSprites.correct : beadSprites.wrong;
            AnimateBeadResult(beads[index]);

            if (index < lines.Count)
            {
                lines[index].sprite = isCorrect ? lineSprites.correct : lineSprites.wrong;

                if (pulseLineOnResult)
                    AnimateLineResult(lines[index]);
            }
        }

        private void AnimateBeadResult(Image bead)
        {
            if (bead == null)
                return;

            resultSequence?.Kill();

            float punchTime = resultPunchDuration * 0.55f;
            float settleTime = resultPunchDuration * 0.45f;

            resultSequence = DOTween.Sequence();

            if (blinkBeadOnResult)
            {
                resultSequence.Join(bead.DOFade(resultBlinkAlpha, punchTime * 0.5f).SetEase(Ease.OutQuad));
                resultSequence.Join(bead.DOFade(1f, punchTime).SetDelay(punchTime * 0.5f).SetEase(Ease.InQuad));
            }

            resultSequence.Join(bead.rectTransform.DOScale(Vector3.one * resultPunchScale, punchTime).SetEase(resultPunchEase));
            resultSequence.Append(bead.rectTransform.DOScale(Vector3.one, settleTime).SetEase(Ease.OutQuad));
        }

        private void AnimateLineResult(Image line)
        {
            if (line == null)
                return;

            float punchTime = resultPunchDuration * 0.5f;

            resultSequence.Join(line.rectTransform.DOScale(new Vector3(linePunchScale, 1f, 1f), punchTime).SetEase(Ease.OutQuad));
            resultSequence.Join(line.rectTransform.DOScale(Vector3.one, punchTime).SetDelay(punchTime).SetEase(Ease.OutQuad));
        }

        public void ClearRow()
        {
            appearSequence?.Kill();
            resultSequence?.Kill();
            disappearSequence?.Kill();

            for (int i = 0; i < beads.Count; i++)
                if (beads[i] != null)
                    Destroy(beads[i].gameObject);

            for (int i = 0; i < lines.Count; i++)
                if (lines[i] != null)
                    Destroy(lines[i].gameObject);

            beads.Clear();
            lines.Clear();
        }

        private Image CreateItem(RectTransform parent, Sprite sprite, Vector2 size, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;

            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            return img;
        }

        private void LayoutRow()
        {
            float totalWidth = beads.Count * beadSize.x + lines.Count * lineSize.x
                + (beads.Count + lines.Count) * padding + beads.Count * spacing;

            if (rowRoot != null)
            {
                rowRoot.anchorMin = new Vector2(0.5f, 0.5f);
                rowRoot.anchorMax = new Vector2(0.5f, 0.5f);
                rowRoot.sizeDelta = new Vector2(totalWidth, rowRoot.sizeDelta.y);
                rowRoot.anchoredPosition = new Vector2(0f, rowRoot.anchoredPosition.y);
            }

            float cursor = 0f;
            int lineIndex = 0;

            for (int i = 0; i < beads.Count; i++)
            {
                float beadCenter = cursor + beadSize.x * 0.5f;
                SetPosition(beads[i], beadCenter);
                cursor += beadSize.x + padding;

                if (i < lines.Count)
                {
                    float lineCenter = cursor + lineSize.x * 0.5f;
                    SetPosition(lines[lineIndex], lineCenter);
                    lineIndex++;
                    cursor += lineSize.x + padding;
                }

                cursor += spacing;
            }
        }

        private void SetPosition(Image img, float centerX)
        {
            img.rectTransform.anchoredPosition = new Vector2(centerX, 0f);
        }

        private void PrepareBackground()
        {
            if (backgroundImage == null)
                return;

            Color c = backgroundImage.color;
            c.a = 0f;
            backgroundImage.color = c;
            backgroundImage.rectTransform.localScale = Vector3.one * backgroundAppearStartScale;
        }

        private void AppendBackgroundAppear()
        {
            if (backgroundImage == null)
                return;

            appearSequence.Insert(backgroundAppearDelay, backgroundImage.rectTransform.DOScale(Vector3.one, backgroundAppearDuration).SetEase(backgroundAppearEase));
            appearSequence.Insert(backgroundAppearDelay, backgroundImage.DOFade(1f, backgroundAppearDuration).SetEase(backgroundAppearEase));
        }

        private void PrepareItem(Image img)
        {
            if (img == null)
                return;

            Color c = img.color;
            c.a = 0f;
            img.color = c;
            img.rectTransform.localScale = Vector3.one * appearStartScale;
        }

        private void AppendAppear(Image img, float delay)
        {
            if (img == null)
                return;

            appearSequence.Insert(delay, img.rectTransform.DOScale(Vector3.one, appearDuration).SetEase(appearEase));
            appearSequence.Insert(delay, img.DOFade(1f, appearDuration).SetEase(appearEase));
        }

        private void OnDestroy()
        {
            appearSequence?.Kill();
            resultSequence?.Kill();
            disappearSequence?.Kill();
        }
    }
}
