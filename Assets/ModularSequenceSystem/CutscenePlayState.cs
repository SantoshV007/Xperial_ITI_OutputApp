using UnityEngine;
using UnityEngine.Playables;

namespace ModularSequenceSystem
{
    /// <summary>
    /// Handles playing pure timeline cutscenes and advances automatically upon completion.
    /// </summary>
    public class CutscenePlayState : ISequenceState
    {
        private readonly TimelineStateController controller;

        public CutscenePlayState(TimelineStateController controller)
        {
            this.controller = controller;
        }

        public void Enter()
        {
            SequenceNode node = controller.GetCurrentNode();
            if (node == null || node.cutsceneTimeline == null)
            {
                Debug.LogError($"CutscenePlayState: SequenceNode is null or missing its Cutscene Timeline asset at node index {controller.GetCurrentNodeIndex()}!");
                controller.NextNode();
                return;
            }

            PlayableDirector director = node.playableDirector;
            if (director == null)
            {
                Debug.LogError($"CutscenePlayState: SequenceNode '{node.nodeName}' has no PlayableDirector assigned!");
                controller.NextNode();
                return;
            }

            director.stopped += OnTimelineStopped;
            director.Play(node.cutsceneTimeline);
        }

        public void Update()
        {
            // Optional: You can implement skip mechanics here (e.g., check for a skip input and call controller.NextNode()).
        }

        public void Exit()
        {
            SequenceNode node = controller.GetCurrentNode();
            if (node != null && node.playableDirector != null)
            {
                node.playableDirector.stopped -= OnTimelineStopped;
            }
        }

        private void OnTimelineStopped(PlayableDirector director)
        {
            SequenceNode node = controller.GetCurrentNode();
            if (node != null && director == node.playableDirector)
            {
                Debug.Log($"Cutscene completed: {node.nodeName}");
                controller.NextNode();
            }
        }
    }
}
