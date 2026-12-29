using System.Collections.Generic;
using UnityEngine;

namespace UserRatingSystem
{
    [CreateAssetMenu(fileName = "UserRatingConfig", menuName = "User Rating System/Rating Config")]
    public class UserRatingConfig : ScriptableObject
    {
        public string pageTitle = "Rate Your Experience";

        [Header("Row Prefabs (must contain a RatingRowController)")]
        public GameObject starRowPrefab;
        public GameObject yesNoRowPrefab;

        public List<RatingQuestion> questions = new List<RatingQuestion>();
    }
}