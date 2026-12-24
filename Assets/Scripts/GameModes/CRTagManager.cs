using UnityEngine;
using System.Collections.Generic;

namespace CRunners
{
    public class CRTagManager : MonoBehaviour
    {
        public static CRTagManager Instance { get; private set; }

        public List<string> TaggedPlayers = new List<string>();

        public int TaggedCount => TaggedPlayers.Count;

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

        public bool IsTagged(string playerId)
        {
            return TaggedPlayers.Contains(playerId);
        }

        public void TagPlayer(string playerId)
        {
            if (string.IsNullOrEmpty(playerId))
                return;

            if (!TaggedPlayers.Contains(playerId))
            {
                TaggedPlayers.Add(playerId);
                Debug.Log(playerId + " was tagged!");
            }
        }

        public void UntagPlayer(string playerId)
        {
            TaggedPlayers.Remove(playerId);
        }

        public void ClearTags()
        {
            TaggedPlayers.Clear();
        }
    }
}
