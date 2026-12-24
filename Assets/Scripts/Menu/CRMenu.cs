using UnityEngine;

namespace CRunners
{
    public class CRMenu : MonoBehaviour
    {
        [Header("Menu Panels")]
        public GameObject MainPanel;
        public GameObject SettingsPanel;
        public GameObject CosmeticsPanel;

        private void Start()
        {
            ShowMainMenu();
        }

        public void ShowMainMenu()
        {
            SetPanels(true, false, false);
        }

        public void ShowSettings()
        {
            SetPanels(false, true, false);
        }

        public void ShowCosmetics()
        {
            SetPanels(false, false, true);
        }

        private void SetPanels(
            bool main,
            bool settings,
            bool cosmetics)
        {
            if (MainPanel != null)
                MainPanel.SetActive(main);

            if (SettingsPanel != null)
                SettingsPanel.SetActive(settings);

            if (CosmeticsPanel != null)
                CosmeticsPanel.SetActive(cosmetics);
        }
    }
}
