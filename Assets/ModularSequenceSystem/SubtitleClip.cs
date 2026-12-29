using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace ModularSequenceSystem
{
    /// <summary>
    /// PlayableAsset wrapper that instantiates the SubtitleBehaviour on a Timeline track.
    /// </summary>
    [Serializable]
    public class SubtitleClip : PlayableAsset, ITimelineClipAsset
    {
        [TextArea(3, 10)]
        public string subtitleText;

        // Clip capabilities - we don't need blending for subtitles
        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<SubtitleBehaviour>.Create(graph);
            SubtitleBehaviour behaviour = playable.GetBehaviour();
            behaviour.subtitleText = subtitleText;
            return playable;
        }
    }
}
