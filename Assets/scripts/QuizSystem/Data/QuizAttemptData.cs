using System;
using UnityEngine;

namespace DesignPatterns.Quiz
{
    [Serializable]
    public class QuizAttemptData
    {
        [SerializeField]
        [Tooltip("Which attempt number this hint applies to (1-based)")]
        private int attemptNumber;

        [SerializeField]
        [TextArea(3, 5)]
        private string hintText;

        [SerializeField]
        private AudioClip hintVoiceOver;

        [SerializeField]
        private bool adjustImagePosition;

        [SerializeField]
        private Vector2 adjustedImagePosition;

        [SerializeField]
        private Vector2 adjustedImageSize = Vector2.one;

        [SerializeField]
        private bool adjustOptionsPosition;

        [SerializeField]
        private Vector2 adjustedOptionsPosition;

        public int AttemptNumber => attemptNumber;
        public string HintText => hintText;
        public AudioClip HintVoiceOver => hintVoiceOver;
        public bool AdjustImagePosition => adjustImagePosition;
        public Vector2 AdjustedImagePosition => adjustedImagePosition;
        public Vector2 AdjustedImageSize => adjustedImageSize;
        public bool AdjustOptionsPosition => adjustOptionsPosition;
        public Vector2 AdjustedOptionsPosition => adjustedOptionsPosition;
    }
}