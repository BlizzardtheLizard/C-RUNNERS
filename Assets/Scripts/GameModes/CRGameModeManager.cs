using UnityEngine;

namespace CRunners
{
    public enum CRGameMode
    {
        Casual,
        Tag,
        Infection
    }

    public class CRGameModeManager : MonoBehaviour
    {
        public static CRGameModeManager Instance { get; private set; }

        public CRGameMode CurrentMode { get; private set; }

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
            SetGameMode(CRGameMode.Casual);
        }

        public void SetGameMode(CRGameMode mode)
        {
            CurrentMode = mode;

            Debug.Log("Game mode changed to: " + mode);
        }
    }
}
