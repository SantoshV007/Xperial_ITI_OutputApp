using System;
using UnityEngine;

namespace DesignPatterns.Quiz
{
    [Serializable]
    public class QuizOptionData
    {
        [SerializeField]
        private string optionText;

        [SerializeField]
        private string optionSymbolText;

        [SerializeField]
        private Sprite optionImage;

        [SerializeField]
        private AudioClip optionAudioOver;

        [SerializeField]
        private bool isCorrect;

        public string OptionText => optionText;
        public string OptionSymbolText => optionSymbolText;
        public Sprite OptionImage => optionImage;
        public AudioClip OptionVoiceOver => optionAudioOver;
        public bool IsCorrect => isCorrect;
    }
}