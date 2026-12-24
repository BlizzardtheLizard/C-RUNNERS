using UnityEngine;
using UnityEngine.XR;

namespace CRunners
{
    public class CRHand : MonoBehaviour
    {
        public XRNode HandNode = XRNode.LeftHand;

        public Vector3 HandPosition { get; private set; }

        public Quaternion HandRotation { get; private set; }

        public bool IsTracked { get; private set; }

        private void Update()
        {
            InputDevice device =
                InputDevices.GetDeviceAtXRNode(HandNode);

            IsTracked = device.isValid &&
                device.TryGetFeatureValue(
                    CommonUsages.isTracked,
                    out bool tracked
                ) && tracked;

            if (!IsTracked)
                return;

            device.TryGetFeatureValue(
                CommonUsages.devicePosition,
                out HandPosition
            );

            device.TryGetFeatureValue(
                CommonUsages.deviceRotation,
                out HandRotation
            );
        }
    }
}
