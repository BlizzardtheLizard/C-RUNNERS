using UnityEngine;

namespace CRunners
{
    public class CRPlayerColor : MonoBehaviour
    {
        public Renderer[] PlayerRenderers;

        public Color PlayerColor = Color.green;

        private void Start()
        {
            ApplyColor();
        }

        public void SetColor(Color newColor)
        {
            PlayerColor = newColor;
            ApplyColor();
        }

        private void ApplyColor()
        {
            foreach (Renderer playerRenderer in PlayerRenderers)
            {
                if (playerRenderer == null)
                    continue;

                playerRenderer.material.color = PlayerColor;
            }
        }
    }
}
