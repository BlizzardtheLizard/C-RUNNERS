using UnityEngine;
using UnityEngine.SceneManagement;

namespace CRunners
{
    public class CRMapManager : MonoBehaviour
    {
        public static CRMapManager Instance { get; private set; }

        public string CurrentMap { get; private set; }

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

        public void LoadMap(string mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName))
                return;

            CurrentMap = mapName;

            SceneManager.LoadScene(mapName);
        }

        public void ReloadMap()
        {
            if (string.IsNullOrEmpty(CurrentMap))
                return;

            SceneManager.LoadScene(CurrentMap);
        }

        public void ReturnToMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
