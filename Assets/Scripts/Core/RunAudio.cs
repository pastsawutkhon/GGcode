using UnityEngine;

namespace ATM.Gameplay
{
    internal enum Cue
    {
        Shot, Impact, Hurt, Defeat, Blast, Dash, Coin, Card, Roll, Clear,
        Escape, Loss, BossWarn, Rush, Stomp, Volley, Laser
    }

    // Use one source per cue. Shots can overlap so their tails can finish.
    internal sealed class RunAudio : MonoBehaviour
    {
        private static RunAudio current;
        private AudioSource[] voices;
        private double[] nextAllowed;
        private AudioSource music;
        private double nextCharge;

        internal static void Attach(GameObject host)
        {
            current = host.AddComponent<RunAudio>();
            current.Initialize();
        }

        private void Initialize()
        {
            var cues = (Cue[])System.Enum.GetValues(typeof(Cue));
            voices = new AudioSource[cues.Length];
            nextAllowed = new double[cues.Length];
            foreach (Cue cue in cues)
            {
                var voice = CreateSource(cue.ToString());
                voice.ignoreListenerPause = cue == Cue.Loss || cue == Cue.Escape;
                voices[(int)cue] = voice;
            }
            music = CreateSource("Patrol");
            music.loop = true;
            music.volume = .14f;
        }

        private AudioSource CreateSource(string name)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.clip = Resources.Load<AudioClip>("RunAudio/" + name);
            return source;
        }

        internal static void Play(Cue cue, float volume, float interval = .08f)
        {
            if (current == null) return;
            int i = (int)cue;
            double now = Time.unscaledTimeAsDouble;
            if (now < current.nextAllowed[i]) return;
            current.nextAllowed[i] = now + interval;
            var source = current.voices[i];
            if (cue == Cue.Shot)
            {
                source.PlayOneShot(source.clip, volume);
                return;
            }
            source.volume = volume;
            source.Play();
        }

        internal static void Charge(AudioSource source)
        {
            if (source == null || current == null || Time.unscaledTimeAsDouble < current.nextCharge) return;
            current.nextCharge = Time.unscaledTimeAsDouble + .24;
            source.Play();
        }

        internal static void Patrol(float volume)
        {
            if (current == null) return;
            var source = current.music;
            source.volume = volume;
            if (volume <= 0) source.Stop();
            else if (!source.isPlaying) source.Play();
        }

        private void OnDestroy()
        {
            if (current == this) current = null;
        }
    }
}
