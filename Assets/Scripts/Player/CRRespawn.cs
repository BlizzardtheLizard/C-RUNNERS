using UnityEngine;

namespace CRunners
{
    public class CRRespawn : MonoBehaviour
    {
        [Header("Respawn Settings")]
        public Transform SpawnPoint;
        public float FallHeight = -20f;

        private Rigidbody PlayerRigidbody;

        private void Awake()
        {
            PlayerRigidbody = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (transform.position.y < FallHeight)
            {
                Respawn();
            }
        }

        public void Respawn()
        {
            if (SpawnPoint == null)
                return;

            if (PlayerRigidbody != null)
            {
                PlayerRigidbody.linearVelocity = Vector3.zero;
                PlayerRigidbody.angularVelocity = Vector3.zero;
            }

            transform.position = SpawnPoint.position;
            transform.rotation = SpawnPoint.rotation;
        }
    }
}
