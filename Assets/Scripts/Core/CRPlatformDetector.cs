using UnityEngine;

namespace CRunners
{
    public class CRPlatformDetector : MonoBehaviour
    {
        public static bool IsAndroid =>
            Application.platform == RuntimePlatform.Android;

        public static bool IsIOS =>
            Application.platform == RuntimePlatform.IPhonePlayer;

        public static bool IsEditor =>
            Application.isEditor;

        public static string GetPlatformName()
        {
            return Application.platform.ToString();
        }

        private void Start()
        {
            Debug.Log("C RUNNERS running on: " + GetPlatformName());
        }
    }
}
