using System;
using System.Collections.Generic;

namespace UserRatingSystem
{
    [Serializable]
    public class UserRatingSubmission
    {
        public string user_id;
        public string level;
        public string submitted_at;
        public List<RatingAnswerRecord> answers = new List<RatingAnswerRecord>();
    }
}