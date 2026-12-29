using System;
using UnityEngine;

namespace UserRatingSystem
{
    [Serializable]
    public class RatingQuestion
    {
        [Tooltip("Unique id for this question in the backend")]
        public string questionId;

        [TextArea(2, 4)]
        public string questionText;

        [Tooltip("Optional symbol shown on the left of the question text.")]
        public Sprite symbolImage;

        public RatingAnswerType answerType = RatingAnswerType.Stars;

        [Tooltip("When true, submit is blocked until this question is answered")]
        public bool isRequired = true;
    }
}