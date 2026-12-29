using DesignPatterns.Quiz;
using UnityEngine;

namespace RewardSystem
{
    /// <summary>
    /// Runtime configuration for a single reward type (e.g. XP / Coins).
    /// The symbol image, the total area and the total text are all assigned in the inspector.
    /// </summary>
    [System.Serializable]
    public class RewardTypeData
    {
        [Tooltip("Which reward type this is.")]
        public RewardType type = RewardType.XP;

        [Tooltip("Display name shown in the popup (e.g. XP / Coins).")]
        public string displayName = "XP";

        [Tooltip("Symbol image used in the popup and for the scattered reward icons.")]
        public Sprite symbolImage;

        [Tooltip("RectTransform area where scattered singularities of this reward fly to and add up.")]
        public RectTransform totalArea;

        [Tooltip("Text showing the total quantity of this reward the user has. Assigned in the inspector.")]
        public QuizTextElement totalText;

        [Tooltip("Starting total quantity of this reward for the user.")]
        public int startingTotal = 0;
    }
}