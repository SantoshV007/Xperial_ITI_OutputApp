using System;

namespace UserRatingSystem
{
    [Serializable]
    public class RatingAnswerRecord
    {
        public string question_id;
        public string question_text;
        public RatingAnswerType answer_type;
        public int star_value;
        public bool yes_no_value;
        public bool answered;
    }
}