using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace ModularSequenceSystem
{
    public enum NodeType
    {
        Cutscene,
        Minigame
    }

    [Serializable]
    public class SequenceNode
    {
        [Tooltip("A recognizable name for this sequence step in the editor.")]
        public string nodeName;
        
        [Tooltip("The type of step: Cutscene (pure playback) or Minigame (interactive).")]
        public NodeType nodeType;

        [Header("Cutscene Configuration")]
        [Tooltip("The PlayableDirector assigned to this cutscene's GameObject.")]
        public PlayableDirector playableDirector;

        [Tooltip("The Playable Timeline Asset to play for this cutscene.")]
        public PlayableAsset cutsceneTimeline;

        [Header("Minigame Configuration")]
        [Tooltip("Configuration for this minigame's attempts, hints, automated prompts, and traversal rules.")]
        public MinigameConfig minigameConfig;
    }

    [Serializable]
    public class MinigameConfig
    {
        [Tooltip("The maximum attempts allowed before automatic resolution (the prompt) triggers.")]
        public int maxAttempts = 3;

        [Tooltip("Playable Timelines with custom VO and subtitles to play sequentially for each attempt failed.")]
        public List<PlayableAsset> hintTimelines;

        [Tooltip("The Playable Timeline showing the auto-solve/success animation when attempts are depleted.")]
        public PlayableAsset promptTimeline;

        [Header("Traversal (Mistake Replay) Settings")]
        [Tooltip("Enables replaying a previous cinematic/cutscene if the user makes a specific severe mistake.")]
        public bool enableTraversal;

        [Tooltip("The index of the SequenceNode (which must be a Cutscene) to replay as a traversal reminder.")]
        public int traversalNodeIndex;

        [Tooltip("Alternatively, provide a specific custom reminder timeline directly instead of re-using a sequence node.")]
        public PlayableAsset customReminderTimeline;
    }
}
