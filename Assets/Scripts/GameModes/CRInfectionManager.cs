using UnityEngine;
using System.Collections.Generic;

namespace CRunners
{
    public class CRInfectionManager : MonoBehaviour
    {
        public static CRInfectionManager Instance { get; private set; }

        public List<string> InfectedPlayers = new List<string>();

        public int InfectedCount => InfectedPlayers.Count;

        public bool IsInfected(string playerId)
        {
            return InfectedPlayers.Contains(playerId);
        }

        public void InfectPlayer(string playerId)
        {
            if (string.IsNullOrEmpty(playerId))
                return;

            if (!InfectedPlayers.Contains(playerId))
            {
                InfectedPlayers.Add(playerId);
                Debug.Log(playerId + " is infected!");
            }
        }

        public void CurePlayer(string playerId)
        {
            InfectedPlayers.Remove(playerId);
        }

        public void ResetInfection()
        {
            InfectedPlayers.Clear();
        }
    }
}
