using UnityEngine;
using UnityEngine.Playables;

namespace ModularSequenceSystem
{
    /// <summary>
    /// Handles interactive segments (minigames).
    /// Tracks attempts, handles hints playing, triggers traversal, and plays the prompt (auto-complete).
    /// </summary>
    public class MinigameState : ISequenceState
    {
        private readonly TimelineStateController controller;
        private int currentAttempts;
        private bool isPlayingTimeline;
        private bool isPlayingPrompt;

        public MinigameState(TimelineStateController controller)
        {
            this.controller = controller;
        }

        public void Enter()
        {
            currentAttempts = 0;
            isPlayingTimeline = false;
            isPlayingPrompt = false;

            StartMinigameInteraction();
        }

        public void Update()
        {
            // Per-frame logic during interactive phase (if any is needed inside the state)
        }

        public void Exit()
        {
            controller.playableDirector.stopped -= OnTimelineStopped;
            StopMinigameInteraction();
        }

        private void StartMinigameInteraction()
        {
            Debug.Log($"Minigame Interactive Session: Interaction has been ENABLED for node: {controller.GetCurrentNode()?.nodeName}");
            // Optional: Dispatch a global Event/C# action so active minigame controllers know they can receive input.
        }

        private void StopMinigameInteraction()
        {
            Debug.Log("Minigame Interactive Session: Interaction has been DISABLED.");
            // Optional: Dispatch event to freeze player input/interaction.
        }

        /// <summary>
        /// Logic triggered when the user successfully solves the minigame activity.
        /// </summary>
        public void HandleSuccess()
        {
            if (isPlayingTimeline || isPlayingPrompt) return;

            Debug.Log("Minigame solved successfully! Moving to next sequence step.");
            controller.NextNode();
        }

        /// <summary>
        /// Logic triggered when the user makes a mistake.
        /// </summary>
        public void HandleFailure(bool triggerTraversal)
        {
            if (isPlayingTimeline || isPlayingPrompt) return;

            SequenceNode currentNode = controller.GetCurrentNode();
            if (currentNode == null || currentNode.minigameConfig == null)
            {
                Debug.LogWarning("MinigameState: Current node configuration is missing! Proceeding.");
                controller.NextNode();
                return;
            }

            MinigameConfig config = currentNode.minigameConfig;
            currentAttempts++;

            Debug.Log($"Minigame attempt failed. Attempt count: {currentAttempts} / {config.maxAttempts}");

            // 1. Process Traversal (Replaying previous reminder cinematic if requested)
            if (triggerTraversal && config.enableTraversal)
            {
                StopMinigameInteraction();
                
                // Configure traversal state and supply a callback to resume here once traversal finishes
                controller.TraversalState.Configure(config, () => {
                    this.ResumeAfterTraversal();
                });

                controller.TransitionTo(controller.TraversalState);
                return;
            }

            // 2. Regular failure resolution (Hints or auto-solve Prompt)
            ExecuteFailureResolution();
        }

        private void ResumeAfterTraversal()
        {
            Debug.Log("Returned from traversal replay. Resuming minigame activity.");
            
            // Re-enable player interaction
            StartMinigameInteraction();

            // After traversing back, we optionally play the current attempt's Hint Timeline to guide them
            PlayHintIfAvailable();
        }

        private void ExecuteFailureResolution()
        {
            SequenceNode currentNode = controller.GetCurrentNode();
            MinigameConfig config = currentNode.minigameConfig;

            if (currentAttempts < config.maxAttempts)
            {
                // Play Hint timeline for this attempt
                PlayHintIfAvailable();
            }
            else
            {
                // Out of attempts: Play Prompt timeline (auto-completes/simulates success)
                PlayPrompt();
            }
        }

        private void PlayHintIfAvailable()
        {
            SequenceNode currentNode = controller.GetCurrentNode();
            MinigameConfig config = currentNode.minigameConfig;

            // Hint index is (currentAttempts - 1)
            int hintIndex = currentAttempts - 1;

            if (config.hintTimelines != null && hintIndex < config.hintTimelines.Count && config.hintTimelines[hintIndex] != null)
            {
                StopMinigameInteraction();
                isPlayingTimeline = true;

                controller.playableDirector.stopped += OnTimelineStopped;
                controller.playableDirector.Play(config.hintTimelines[hintIndex]);
                Debug.Log($"Playing Hint Timeline for failed attempt {currentAttempts}: {config.hintTimelines[hintIndex].name}");
            }
            else
            {
                Debug.Log($"No specific hint timeline set up for attempt {currentAttempts}. Allowing immediate retry.");
                StartMinigameInteraction();
            }
        }

        private void PlayPrompt()
        {
            SequenceNode currentNode = controller.GetCurrentNode();
            MinigameConfig config = currentNode.minigameConfig;

            if (config.promptTimeline != null)
            {
                StopMinigameInteraction();
                isPlayingTimeline = true;
                isPlayingPrompt = true;

                controller.playableDirector.stopped += OnTimelineStopped;
                controller.playableDirector.Play(config.promptTimeline);
                Debug.Log($"Out of attempts! Playing automated Prompt/Auto-Solve Timeline: {config.promptTimeline.name}");
            }
            else
            {
                Debug.LogWarning("Out of attempts but no Prompt/Auto-Solve Timeline configured! Skipping forward.");
                controller.NextNode();
            }
        }

        private void OnTimelineStopped(PlayableDirector director)
        {
            if (director == controller.playableDirector)
            {
                controller.playableDirector.stopped -= OnTimelineStopped;
                isPlayingTimeline = false;

                if (isPlayingPrompt)
                {
                    isPlayingPrompt = false;
                    // Auto-complete timeline is finished; we move to the next sequence node
                    controller.NextNode();
                }
                else
                {
                    // Hint timeline finished; re-enable player interaction for retry
                    StartMinigameInteraction();
                }
            }
        }
    }
}
