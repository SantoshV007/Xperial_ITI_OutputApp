using UnityEngine;
using UnityEditor;
using DesignPatterns.Quiz;

namespace DesignPatterns.Quiz.Editor
{
    //[CustomEditor(typeof(MCQQuestionData))]
    public class MCQQuestionDataEditor : UnityEditor.Editor
    {
        private SerializedProperty questionText;
        private SerializedProperty questionVoiceOver;
        private SerializedProperty options;
        private SerializedProperty selectionType;
        private SerializedProperty maxAttempts;
        private SerializedProperty showImage;
        private SerializedProperty questionImage;
        private SerializedProperty layoutType;
        private SerializedProperty imagePosition;
        private SerializedProperty optionsPosition;
        private SerializedProperty attempts;
        private SerializedProperty showFeedbackPage;
        private SerializedProperty feedback;

        private bool showOptionsFoldout = true;
        private bool showAttemptsFoldout = true;
        private bool showLayoutFoldout = true;
        private bool showFeedbackFoldout = true;

        private void OnEnable()
        {
            questionText = serializedObject.FindProperty("questionText");
            questionVoiceOver = serializedObject.FindProperty("questionVoiceOver");
            options = serializedObject.FindProperty("options");
            selectionType = serializedObject.FindProperty("selectionType");
            maxAttempts = serializedObject.FindProperty("maxAttempts");
            showImage = serializedObject.FindProperty("showImage");
            questionImage = serializedObject.FindProperty("questionImage");
            layoutType = serializedObject.FindProperty("layoutType");
            imagePosition = serializedObject.FindProperty("imagePosition");
            optionsPosition = serializedObject.FindProperty("optionsPosition");
            attempts = serializedObject.FindProperty("attempts");
            showFeedbackPage = serializedObject.FindProperty("showFeedbackPage");
            feedback = serializedObject.FindProperty("feedback");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Question", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(questionText, new GUIContent("Question Text"));
            EditorGUILayout.PropertyField(questionVoiceOver, new GUIContent("Voice Over"));

            EditorGUILayout.Space(5);
            EditorGUILayout.PropertyField(selectionType, new GUIContent("Selection Type"));
            EditorGUILayout.PropertyField(maxAttempts, new GUIContent("Max Attempts"));

            EditorGUILayout.Space(5);
            showOptionsFoldout = EditorGUILayout.Foldout(showOptionsFoldout, $"Options ({options.arraySize})", true);
            if (showOptionsFoldout)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(options, new GUIContent("Option List"), true);
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(5);
            showLayoutFoldout = EditorGUILayout.Foldout(showLayoutFoldout, "Layout Settings", true);
            if (showLayoutFoldout)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(layoutType, new GUIContent("Layout Type"));
                EditorGUILayout.PropertyField(showImage, new GUIContent("Show Image"));

                if (showImage.boolValue)
                {
                    EditorGUILayout.PropertyField(questionImage, new GUIContent("Question Image"));
                    EditorGUILayout.PropertyField(imagePosition, new GUIContent("Image Position"));
                }

                EditorGUILayout.PropertyField(optionsPosition, new GUIContent("Options Position"));
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(5);
            showAttemptsFoldout = EditorGUILayout.Foldout(showAttemptsFoldout, $"Attempts / Hints ({attempts.arraySize})", true);
            if (showAttemptsFoldout)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(attempts, new GUIContent("Attempt Configs"), true);

                if (attempts.arraySize > 0 && maxAttempts.intValue > 1)
                {
                    EditorGUILayout.HelpBox(
                        $"Configure {maxAttempts.intValue - 1} hint(s) for attempts 1 to {maxAttempts.intValue - 1}. " +
                        $"Attempt index 0 = first wrong attempt.",
                        MessageType.Info);
                }
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(5);
            showFeedbackFoldout = EditorGUILayout.Foldout(showFeedbackFoldout, "Feedback Page", true);
            if (showFeedbackFoldout)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(showFeedbackPage, new GUIContent("Show Feedback Page"));

                if (showFeedbackPage.boolValue)
                {
                    EditorGUILayout.PropertyField(feedback, new GUIContent("Feedback Settings"), true);
                }
                EditorGUI.indentLevel--;
            }

            serializedObject.ApplyModifiedProperties();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(target);
            }

            EditorGUILayout.Space(10);
            if (GUILayout.Button("Preview in Console", GUILayout.Height(30)))
            {
                var data = (MCQQuestionData)target;
                Debug.Log($"Question: {data.QuestionText}\nOptions: {data.Options.Count}\nLayout: {data.LayoutType}\nAttempts: {data.MaxAttempts}\nFeedback: {data.ShowFeedbackPage}");
            }
        }
    }
}

