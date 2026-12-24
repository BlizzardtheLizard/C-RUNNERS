using UnityEngine;

namespace CRunners
{
    public class CRPlayerSpawner : MonoBehaviour
    {
        public Transform[] SpawnPoints;
        public GameObject PlayerPrefab;

        private GameObject SpawnedPlayer;

        public void SpawnPlayer()
        {
            if (PlayerPrefab == null)
            {
                Debug.LogWarning("No player prefab assigned!");
                return;
            }

            if (SpawnPoints == null || SpawnPoints.Length == 0)
            {
                Debug.LogWarning("No spawn points available!");
                return;
            }

            int index = Random.Range(0, SpawnPoints.Length);

            Transform spawn = SpawnPoints[index];

            SpawnedPlayer = Instantiate(
                PlayerPrefab,
                spawn.position,
                spawn.rotation
            );
        }

        public void DespawnPlayer()
        {
            if (SpawnedPlayer == null)
                return;

            Destroy(SpawnedPlayer);
            SpawnedPlayer = null;
        }
    }
}
