using UnityEngine;

namespace CRunners
{
    public class CRLocomotion : MonoBehaviour
    {
        [Header("Movement")]
        public float MoveSpeed = 4f;
        public float RotationSpeed = 120f;

        [Header("References")]
        public Transform PlayerCamera;

        public bool MovementEnabled = true;

        private void Update()
        {
            if (!MovementEnabled)
                return;

            HandleDesktopMovement();
        }

        private void HandleDesktopMovement()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 direction =
                transform.forward * vertical +
                transform.right * horizontal;

            direction = Vector3.ClampMagnitude(direction, 1f);

            transform.position +=
                direction * MoveSpeed * Time.deltaTime;

            float mouseTurn =
                Input.GetAxis("Mouse X") * RotationSpeed * Time.deltaTime;

            transform.Rotate(0f, mouseTurn, 0f);
        }

        public void EnableMovement(bool enabled)
        {
            MovementEnabled = enabled;
        }
    }
}
