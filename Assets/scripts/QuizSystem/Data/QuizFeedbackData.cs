using System;
using UnityEngine;

namespace DesignPatterns.Quiz
{
    [Serializable]
    public class QuizFeedbackData
    {
        [SerializeField]
        private string titleCorrect = "Correct!";

        [SerializeField]
        private string titleIncorrect = "Incorrect";

        [SerializeField]
        [TextArea(3, 5)]
        private string descriptionCorrect;

        [SerializeField]
        [TextArea(3, 5)]
        private string descriptionIncorrect;

        [SerializeField]
        private AudioClip correctVoiceOver;

        [SerializeField]
        private AudioClip incorrectVoiceOver;

        [SerializeField]
        private Sprite correctImage;

        [SerializeField]
        private Sprite incorrectImage;

        public string TitleCorrect => titleCorrect;
        public string TitleIncorrect => titleIncorrect;
        public string DescriptionCorrect => descriptionCorrect;
        public string DescriptionIncorrect => descriptionIncorrect;
        public AudioClip CorrectVoiceOver => correctVoiceOver;
        public AudioClip IncorrectVoiceOver => incorrectVoiceOver;
        public Sprite CorrectImage => correctImage;
        public Sprite IncorrectImage => incorrectImage;
    }
}