using UnityEngine;

namespace CRunners
{
    public class CRNameManager : MonoBehaviour
    {
        public static CRNameManager Instance { get; private set; }

        public string PlayerName { get; private set; }

        private const string NameKey = "CR_PlayerName";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadName();
        }

        public void SetPlayerName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                return;

            PlayerName = newName.Trim();

            PlayerPrefs.SetString(NameKey, PlayerName);
            PlayerPrefs.Save();
        }

        private void LoadName()
        {
            PlayerName = PlayerPrefs.GetString(
                NameKey, "Runner"
            );
        }
    }
}
