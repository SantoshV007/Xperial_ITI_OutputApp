using System;
using System.Collections.Generic;

namespace DesignPatterns.Quiz
{
    [Serializable]
    public class UserAnswerData
    {
        public MCQQuestionData question;
        public List<int> selectedOptionIndices = new List<int>();
        public List<int> correctOptionIndices = new List<int>();
        public int attemptsUsed;
        public bool isCorrect;
        public AnswerResult result;

        public UserAnswerData(MCQQuestionData question)
        {
            this.question = question;
            for (int i = 0; i < question.Options.Count; i++)
            {
                if (question.Options[i].IsCorrect)
                    correctOptionIndices.Add(i);
            }
        }
    }
}