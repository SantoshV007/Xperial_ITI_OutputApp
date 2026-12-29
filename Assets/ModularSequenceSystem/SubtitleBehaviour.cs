using System;
using UnityEngine;
using UnityEngine.Playables;

namespace ModularSequenceSystem
{
    /// <summary>
    /// PlayableBehaviour that triggers subtitle display on the UI when active in Timeline.
    /// </summary>
    [Serializable]
    public class SubtitleBehaviour : PlayableBehaviour
    {
        [TextArea(3, 10)]
        public string subtitleText;

        // Static events so the SubtitleReceiver UI script can listen globally without manual slot bindings
        public static event Action<string> OnSubtitleActive;
        public static event Action OnSubtitleCleared;

        private bool isActive;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            float weight = info.weight;

            // If the clip is currently playing (evaluated weight is above zero)
            if (weight > 0.01f)
            {
                OnSubtitleActive?.Invoke(subtitleText);
                isActive = true;
            }
            else if (isActive)
            {
                OnSubtitleCleared?.Invoke();
                isActive = false;
            }
        }

        public override void OnBehaviourPause(Playable playable, FrameData info)
        {
            if (isActive)
            {
                OnSubtitleCleared?.Invoke();
                isActive = false;
            }
        }
    }
}
