using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.Quiz
{
    [CreateAssetMenu(fileName = "NewQuiz", menuName = "Quiz/Quiz Data")]
    public class QuizData : ScriptableObject
    {
        [SerializeField]
        private string quizTitle;

        [SerializeField]
        private List<MCQQuestionData> questions = new List<MCQQuestionData>();

        [SerializeField]
        private bool showScoreBoard = true;

        public string QuizTitle => quizTitle;
        public List<MCQQuestionData> Questions => questions;
        public bool ShowScoreBoard => showScoreBoard;
    }
}