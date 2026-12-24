using UnityEngine;
using System.Collections.Generic;

namespace CRunners
{
    public class CRCosmetics : MonoBehaviour
    {
        public static CRCosmetics Instance { get; private set; }

        public List<string> UnlockedCosmetics = new List<string>();

        public string EquippedCosmetic { get; private set; }

        private const string EquippedKey = "CR_EquippedCosmetic";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadCosmetics();
        }

        public void UnlockCosmetic(string cosmeticId)
        {
            if (string.IsNullOrEmpty(cosmeticId))
                return;

            if (!UnlockedCosmetics.Contains(cosmeticId))
            {
                UnlockedCosmetics.Add(cosmeticId);
                SaveCosmetics();
            }
        }

        public bool EquipCosmetic(string cosmeticId)
        {
            if (!UnlockedCosmetics.Contains(cosmeticId))
                return false;

            EquippedCosmetic = cosmeticId;
            PlayerPrefs.SetString(EquippedKey, cosmeticId);

            return true;
        }

        public void UnequipCosmetic()
        {
            EquippedCosmetic = null;
            PlayerPrefs.DeleteKey(EquippedKey);
        }

        private void SaveCosmetics()
        {
            PlayerPrefs.SetString(
                "CR_UnlockedCosmetics",
                string.Join(",", UnlockedCosmetics)
            );

            PlayerPrefs.Save();
        }

        private void LoadCosmetics()
        {
            string saved = PlayerPrefs.GetString(
                "CR_UnlockedCosmetics", ""
            );

            UnlockedCosmetics.Clear();

            if (!string.IsNullOrEmpty(saved))
                UnlockedCosmetics.AddRange(saved.Split(','));

            EquippedCosmetic = PlayerPrefs.GetString(
                EquippedKey, null
            );
        }
    }
}
