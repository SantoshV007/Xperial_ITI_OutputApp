using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.Quiz
{
    public class QuizAudioManager : MonoBehaviour
    {
        [System.Serializable]
        public class SoundEffectEntry
        {
            public string id;
            public AudioClip clip;
        }

        [SerializeField]
        private AudioSource sfxSource;

        [SerializeField]
        private AudioSource voiceOverSource;

        [SerializeField]
        private List<SoundEffectEntry> soundEffects = new List<SoundEffectEntry>();

        [SerializeField]
        private float sfxVolume = 1f;

        [SerializeField]
        private float voiceOverVolume = 1f;

        [Header("Procedural SFX")]
        [Tooltip("When a sound effect ID has no audio clip assigned, a simple tone is synthesized at runtime instead.")]
        [SerializeField]
        private bool generateProceduralSounds = true;

        [SerializeField]
        [Range(0f, 1f)]
        private float proceduralVolume = 0.6f;

        private const int ProceduralSampleRate = 44100;

        private readonly Dictionary<string, AudioClip> sfxDictionary = new Dictionary<string, AudioClip>();
        private readonly Dictionary<string, AudioClip> proceduralClips = new Dictionary<string, AudioClip>();

        private struct SoundNote
        {
            public float frequency;
            public float duration;

            public SoundNote(float frequency, float duration)
            {
                this.frequency = frequency;
                this.duration = duration;
            }
        }

        private void Awake()
        {
            foreach (var entry in soundEffects)
            {
                if (!string.IsNullOrEmpty(entry.id) && entry.clip != null)
                    sfxDictionary[entry.id] = entry.clip;
            }

            if (sfxSource == null)
                sfxSource = gameObject.AddComponent<AudioSource>();

            if (voiceOverSource == null)
                voiceOverSource = gameObject.AddComponent<AudioSource>();

            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
            voiceOverSource.playOnAwake = false;
            voiceOverSource.spatialBlend = 0f;

            if (generateProceduralSounds)
                GenerateProceduralSounds();
        }

        public void PlaySoundEffect(string id)
        {
            if (sfxSource == null)
                return;

            AudioClip clip = null;
            if (sfxDictionary.TryGetValue(id, out AudioClip realClip) && realClip != null)
                clip = realClip;
            else if (proceduralClips.TryGetValue(id, out AudioClip proceduralClip) && proceduralClip != null)
                clip = proceduralClip;

            if (clip != null)
            {
                sfxSource.volume = sfxVolume;
                sfxSource.PlayOneShot(clip);
            }
        }

        public void PlayVoiceOver(AudioClip clip)
        {
            if (voiceOverSource == null || clip == null)
                return;

            voiceOverSource.volume = voiceOverVolume;
            voiceOverSource.clip = clip;
            voiceOverSource.Play();
        }

        public void StopVoiceOver()
        {
            if (voiceOverSource != null)
                voiceOverSource.Stop();
        }

        public bool IsVoiceOverPlaying()
        {
            return voiceOverSource != null && voiceOverSource.isPlaying;
        }

        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
        }

        public void SetVoiceOverVolume(float volume)
        {
            voiceOverVolume = Mathf.Clamp01(volume);
        }

        private void GenerateProceduralSounds()
        {
            proceduralClips.Clear();

            AddProceduralClip("Click", new SoundNote[] { new SoundNote(1200f, 0.07f) });
            AddProceduralClip("OptionToggle", new SoundNote[] { new SoundNote(850f, 0.09f) });
            AddProceduralClip("Submit", new SoundNote[] { new SoundNote(620f, 0.06f), new SoundNote(930f, 0.14f) });
            AddProceduralClip("Correct", new SoundNote[]
            {
                new SoundNote(523.25f, 0.12f),
                new SoundNote(659.25f, 0.12f),
                new SoundNote(783.99f, 0.22f)
            });
            AddProceduralClip("Incorrect", new SoundNote[]
            {
                new SoundNote(349.23f, 0.15f),
                new SoundNote(261.63f, 0.25f)
            });
            AddProceduralClip("QuizComplete", new SoundNote[]
            {
                new SoundNote(523.25f, 0.12f),
                new SoundNote(659.25f, 0.12f),
                new SoundNote(783.99f, 0.12f),
                new SoundNote(1046.5f, 0.3f)
            });
            AddProceduralSweepClip("Transition", 300f, 900f, 0.25f);
        }

        private void AddProceduralClip(string id, SoundNote[] notes)
        {
            if (sfxDictionary.ContainsKey(id) || proceduralClips.ContainsKey(id))
                return;

            float totalDuration = 0f;
            for (int i = 0; i < notes.Length; i++)
                totalDuration += notes[i].duration;

            int sampleCount = Mathf.CeilToInt(totalDuration * ProceduralSampleRate);
            if (sampleCount <= 0)
                return;

            float[] data = new float[sampleCount];
            int index = 0;

            for (int n = 0; n < notes.Length && index < sampleCount; n++)
            {
                float frequency = notes[n].frequency;
                float duration = notes[n].duration;
                int noteSamples = Mathf.CeilToInt(duration * ProceduralSampleRate);

                for (int i = 0; i < noteSamples && index < sampleCount; i++)
                {
                    float time = i / (float)ProceduralSampleRate;
                    data[index] = Mathf.Sin(2f * Mathf.PI * frequency * time) * proceduralVolume * Envelope(time, duration);
                    index++;
                }
            }

            AudioClip clip = AudioClip.Create(id, sampleCount, 1, ProceduralSampleRate, false);
            clip.SetData(data, 0);
            proceduralClips[id] = clip;
        }

        private void AddProceduralSweepClip(string id, float startFrequency, float endFrequency, float duration)
        {
            if (sfxDictionary.ContainsKey(id) || proceduralClips.ContainsKey(id))
                return;

            int sampleCount = Mathf.CeilToInt(duration * ProceduralSampleRate);
            if (sampleCount <= 0)
                return;

            float[] data = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)ProceduralSampleRate;
                float progress = i / (float)sampleCount;
                float frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * time) * proceduralVolume * Envelope(time, duration);
            }

            AudioClip clip = AudioClip.Create(id, sampleCount, 1, ProceduralSampleRate, false);
            clip.SetData(data, 0);
            proceduralClips[id] = clip;
        }

        private static float Envelope(float time, float duration)
        {
            const float attack = 0.01f;
            const float release = 0.05f;

            float env = 1f;
            if (time < attack)
                env = time / attack;

            float remaining = duration - time;
            if (remaining < release)
                env = Mathf.Min(env, remaining / release);

            return Mathf.Clamp01(env);
        }
    }
}
