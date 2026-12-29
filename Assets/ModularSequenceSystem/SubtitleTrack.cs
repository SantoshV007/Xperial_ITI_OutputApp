using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace ModularSequenceSystem
{
    /// <summary>
    /// Custom Timeline track that displays editable subtitles synchronized with audio.
    /// </summary>
    [TrackColor(0.0f, 0.6f, 0.9f)]
    [TrackClipType(typeof(SubtitleClip))]
    public class SubtitleTrack : TrackAsset
    {
        // Custom track wrapper used inside the Unity Timeline editor window.
    }
}
