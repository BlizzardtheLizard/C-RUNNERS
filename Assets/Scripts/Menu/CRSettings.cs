using UnityEngine;

namespace CRunners
{
    public class CRSettings : MonoBehaviour
    {
        public static CRSettings Instance { get; private set; }

        public float Volume = 1f;
        public bool ShowFPS = false;
        public bool LeftHanded = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSettings();
        }

        public void SetVolume(float value)
        {
            Volume = Mathf.Clamp01(value);
            AudioListener.volume = Volume;
            PlayerPrefs.SetFloat("CR_Volume", Volume);
        }

        public void SetFPS(bool value)
        {
            ShowFPS = value;
            PlayerPrefs.SetInt("CR_FPS", value ? 1 : 0);
        }

        public void SetLeftHanded(bool value)
        {
            LeftHanded = value;
            PlayerPrefs.SetInt("CR_LeftHanded", value ? 1 : 0);
        }

        private void LoadSettings()
        {
            Volume = PlayerPrefs.GetFloat("CR_Volume", 1f);
            ShowFPS = PlayerPrefs.GetInt("CR_FPS", 0) == 1;
            LeftHanded = PlayerPrefs.GetInt("CR_LeftHanded", 0) == 1;

            AudioListener.volume = Volume;
        }
    }
}
