using UnityEngine;

namespace ModularSequenceSystem
{
    /// <summary>
    /// Helper/Example script demonstrating how a minigame component interacts with the TimelineStateController.
    /// Attach this to a minigame object or UI button to trigger success, failure, or traversal replays.
    /// </summary>
    public class SampleMinigameTrigger : MonoBehaviour
    {
        [ContextMenu("Trigger Minigame Success")]
        public void SolveMinigame()
        {
            Debug.Log("[SampleMinigameTrigger] Player successfully completed the activity.");
            TimelineStateController.Instance.OnMinigameSuccess();
        }

        [ContextMenu("Trigger Minigame Failure (Normal Retry/Hint)")]
        public void MakeMinorMistake()
        {
            Debug.Log("[SampleMinigameTrigger] Player made a minor mistake. Triggering hint/retry.");
            TimelineStateController.Instance.OnMinigameFailure(triggerTraversal: false);
        }

        [ContextMenu("Trigger Minigame Failure (With Traversal Replay)")]
        public void MakeCriticalMistake()
        {
            Debug.Log("[SampleMinigameTrigger] Player made a critical mistake! Triggering traversal replay.");
            TimelineStateController.Instance.OnMinigameFailure(triggerTraversal: true);
        }
    }
}
