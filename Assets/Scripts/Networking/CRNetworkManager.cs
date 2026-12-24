using UnityEngine;
using System;

namespace CRunners
{
    public class CRNetworkManager : MonoBehaviour
    {
        public static CRNetworkManager Instance { get; private set; }

        public bool IsConnected { get; private set; }

        public string RoomCode { get; private set; }

        public event Action OnConnected;
        public event Action OnDisconnected;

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

        public void Connect()
        {
            Debug.Log("Network connection needs a networking provider.");
        }

        public void Disconnect()
        {
            IsConnected = false;
            RoomCode = null;

            OnDisconnected?.Invoke();
        }

        public void SetConnectionState(bool connected)
        {
            IsConnected = connected;

            if (connected)
                OnConnected?.Invoke();
            else
                OnDisconnected?.Invoke();
        }

        public void SetRoomCode(string code)
        {
            RoomCode = code;
        }
    }
}
