using UnityEngine;
using UnityEditor;
using DesignPatterns.Quiz;

namespace DesignPatterns.Quiz.Editor
{
    //[CustomEditor(typeof(QuizData))]
    public class QuizDataEditor : UnityEditor.Editor
    {
        private SerializedProperty quizTitle;
        private SerializedProperty questions;
        private SerializedProperty showScoreBoard;

        private void OnEnable()
        {
            quizTitle = serializedObject.FindProperty("quizTitle");
            questions = serializedObject.FindProperty("questions");
            showScoreBoard = serializedObject.FindProperty("showScoreBoard");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Quiz Configuration", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(quizTitle, new GUIContent("Quiz Title"));
            EditorGUILayout.PropertyField(showScoreBoard, new GUIContent("Show Score Board"));

            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField($"Questions ({questions.arraySize})", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(questions, new GUIContent("Question List"), true);

            serializedObject.ApplyModifiedProperties();

            if (GUI.changed)
                EditorUtility.SetDirty(target);

            EditorGUILayout.Space(10);
            if (GUILayout.Button("Log Quiz Summary", GUILayout.Height(30)))
            {
                var data = (QuizData)target;
                Debug.Log($"Quiz: {data.QuizTitle}\nQuestions: {data.Questions.Count}\nScoreBoard: {data.ShowScoreBoard}");
            }
        }
    }
}