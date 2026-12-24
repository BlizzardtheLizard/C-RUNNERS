using UnityEngine;
using UnityEngine.XR;

namespace CRunners
{
    public class CRXRDetection : MonoBehaviour
    {
        public bool IsXRActive { get; private set; }

        private void Update()
        {
            IsXRActive =
                XRSettings.isDeviceActive;
        }

        public bool IsControllerConnected(
            XRNode hand)
        {
            InputDevice device =
                InputDevices.GetDeviceAtXRNode(hand);

            return device.isValid;
        }
    }
}
