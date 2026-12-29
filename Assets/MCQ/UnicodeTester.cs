using UnityEngine;
using System.Collections.Generic;

namespace DesignPatterns.Quiz
{
    [CreateAssetMenu]
    public class UnicodeTester : ScriptableObject
    {
        [TextArea(5, 10)]
        public string questionText;

        [SerializeField]
        private AudioClip questionVoiceOver;

        [SerializeField]
        private List<QuizOptionData> options = new List<QuizOptionData>();

        [SerializeField]
        private SelectionType selectionType = SelectionType.Single;

        [SerializeField]
        private int maxAttempts = 1;

        [SerializeField]
        private bool showImage;

        [SerializeField]
        private Sprite questionImage;

        [SerializeField]
        private LayoutType layoutType = LayoutType.Default;

        [SerializeField]
        private ImagePosition imagePosition = ImagePosition.Left;

        [SerializeField]
        private OptionsPosition optionsPosition = OptionsPosition.BelowQuestion;

        [SerializeField]
        private List<QuizAttemptData> attempts = new List<QuizAttemptData>();

        [SerializeField]
        private bool showFeedbackPage = true;

        [SerializeField]
        private QuizFeedbackData feedback;

        public string QuestionText => questionText;
        public AudioClip QuestionVoiceOver => questionVoiceOver;
        public List<QuizOptionData> Options => options;
        public SelectionType SelectionType => selectionType;
        public int MaxAttempts => Mathf.Max(1, maxAttempts);
        public bool ShowImage => showImage;
        public Sprite QuestionImage => questionImage;
        public LayoutType LayoutType => layoutType;
        public ImagePosition ImagePosition => imagePosition;
        public OptionsPosition OptionsPosition => optionsPosition;
        public List<QuizAttemptData> Attempts => attempts;
        public bool ShowFeedbackPage => showFeedbackPage;
        public QuizFeedbackData Feedback => feedback;
    }
}