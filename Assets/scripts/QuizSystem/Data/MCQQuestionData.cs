using UnityEngine;
using System.Collections.Generic;

namespace DesignPatterns.Quiz
{//
    [CreateAssetMenu(fileName = "NewMCQQuestion", menuName = "Quiz/MCQ Question")]
    public class MCQQuestionData : ScriptableObject
    {

        [TextArea(5, 10)]
        public string questionText;

        [SerializeField]
        public AudioClip questionVoiceOver;

        [SerializeField]
        private List<QuizOptionData> options = new List<QuizOptionData>();

        [SerializeField]
        public SelectionType selectionType = SelectionType.Single;

        [SerializeField]
        public int maxAttempts = 1;

        [SerializeField]
        public bool showImage;

        [SerializeField]
        public Sprite questionImage;

        [SerializeField]
        public LayoutType layoutType = LayoutType.Default;

        [SerializeField]
        public ImagePosition imagePosition = ImagePosition.Left;

        [SerializeField]
        public OptionsPosition optionsPosition = OptionsPosition.BelowQuestion;

        [SerializeField]
        private List<QuizAttemptData> attempts = new List<QuizAttemptData>();

        [SerializeField]
        public bool showFeedbackPage = true;

        [SerializeField]
        private QuizFeedbackData feedback;

        [TextArea(5, 10)]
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