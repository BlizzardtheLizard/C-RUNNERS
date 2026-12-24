using UnityEngine;
using System;

namespace CRunners
{
    public class CRPlayerCollision : MonoBehaviour
    {
        public event Action<Collider> OnCollisionEntered;
        public event Action<Collider> OnTriggerEntered;

        private void OnCollisionEnter(Collision collision)
        {
            OnCollisionEntered?.Invoke(collision.collider);
        }

        private void OnTriggerEnter(Collider other)
        {
            OnTriggerEntered?.Invoke(other);
        }

        public bool IsTouchingTag(Collider other, string tagName)
        {
            if (other == null)
                return false;

            return other.CompareTag(tagName);
        }
    }
}
