using UnityEngine;

namespace CRunners
{
    public class CRAudioManager : MonoBehaviour
    {
        public static CRAudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        public AudioSource MusicSource;
        public AudioSource SFXSource;

        [Header("Volume")]
        [Range(0f, 1f)]
        public float MusicVolume = 1f;

        [Range(0f, 1f)]
        public float SFXVolume = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            UpdateVolumes();
        }

        public void PlayMusic(AudioClip clip)
        {
            if (MusicSource == null || clip == null)
                return;

            MusicSource.clip = clip;
            MusicSource.loop = true;
            MusicSource.Play();
        }

        public void StopMusic()
        {
            if (MusicSource != null)
                MusicSource.Stop();
        }

        public void PlaySFX(AudioClip clip)
        {
            if (SFXSource == null || clip == null)
                return;

            SFXSource.PlayOneShot(clip);
        }

        public void SetMusicVolume(float volume)
        {
            MusicVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void SetSFXVolume(float volume)
        {
            SFXVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        private void UpdateVolumes()
        {
            if (MusicSource != null)
                MusicSource.volume = MusicVolume;

            if (SFXSource != null)
                SFXSource.volume = SFXVolume;
        }
    }
}
