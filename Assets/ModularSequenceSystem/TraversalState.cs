using System;
using UnityEngine;
using UnityEngine.Playables;

namespace ModularSequenceSystem
{
    /// <summary>
    /// Temporarily pauses the current sequence step to play a previous cinematic reminder,
    /// then transitions back to resume the active interaction.
    /// </summary>
    public class TraversalState : ISequenceState
    {
        private readonly TimelineStateController controller;
        private MinigameConfig currentMinigameConfig;
        private Action onCompleteCallback;

        public TraversalState(TimelineStateController controller)
        {
            this.controller = controller;
        }

        /// <summary>
        /// Configures the traversal state before entering.
        /// </summary>
        public void Configure(MinigameConfig config, Action onComplete)
        {
            currentMinigameConfig = config;
            onCompleteCallback = onComplete;
        }

        public void Enter()
        {
            if (currentMinigameConfig == null)
            {
                Debug.LogError("TraversalState: No MinigameConfig assigned! Resuming minigame immediately.");
                ReturnToMinigame();
                return;
            }

            PlayableAsset timelineToPlay = null;

            // 1. Check if a custom reminder timeline was directly provided
            if (currentMinigameConfig.customReminderTimeline != null)
            {
                timelineToPlay = currentMinigameConfig.customReminderTimeline;
            }
            // 2. Otherwise, look up the specified node index in the sequence nodes
            else
            {
                int nodeIndex = currentMinigameConfig.traversalNodeIndex;
                if (nodeIndex >= 0 && nodeIndex < controller.sequenceNodes.Count)
                {
                    SequenceNode node = controller.sequenceNodes[nodeIndex];
                    if (node.nodeType == NodeType.Cutscene)
                    {
                        timelineToPlay = node.cutsceneTimeline;
                    }
                    else
                    {
                        Debug.LogWarning($"TraversalState: Target node at index {nodeIndex} is a {node.nodeType}, not a Cutscene. Cannot play as traversal reminder!");
                    }
                }
            }

            // 3. Play the timeline
            if (timelineToPlay != null)
            {
                controller.playableDirector.stopped += OnTimelineStopped;
                controller.playableDirector.Play(timelineToPlay);
                Debug.Log($"Traversal State: Replaying reminder timeline '{timelineToPlay.name}'...");
            }
            else
            {
                Debug.LogWarning("TraversalState: No valid timeline or traversal node index configured. Resuming minigame.");
                ReturnToMinigame();
            }
        }

        public void Update()
        {
            // Optional: Handle skipping of traversal cutscene.
        }

        public void Exit()
        {
            controller.playableDirector.stopped -= OnTimelineStopped;
        }

        private void OnTimelineStopped(PlayableDirector director)
        {
            if (director == controller.playableDirector)
            {
                ReturnToMinigame();
            }
        }

        private void ReturnToMinigame()
        {
            // Return back to Minigame State
            controller.TransitionTo(controller.MinigameState);

            // Execute callback to resume interaction
            onCompleteCallback?.Invoke();
        }
    }
}
