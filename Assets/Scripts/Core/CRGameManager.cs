using UnityEngine;

namespace CRunners
{
    public class CRGameManager : MonoBehaviour
    {
        public static CRGameManager Instance { get; private set; }

        public bool IsGameRunning { get; private set; }

        public int PlayersInRoom { get; private set; }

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
            IsGameRunning = false;
            PlayersInRoom = 0;

            Debug.Log("C RUNNERS Initialized!");
        }

        public void StartGame()
        {
            IsGameRunning = true;
        }

        public void StopGame()
        {
            IsGameRunning = false;
        }

        public void SetPlayerCount(int count)
        {
            PlayersInRoom = Mathf.Max(0, count);
        }
    }
}
