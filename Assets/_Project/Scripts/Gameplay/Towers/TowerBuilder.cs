using UnityEngine;

namespace KingdomLastStand.Gameplay.Towers
{
    public class TowerBuilder : MonoBehaviour
    {
        private Camera mainCamera;

        private void Awake()
        {
            mainCamera = Camera.main;
        }

        private void Update()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            if (mainCamera == null || !Input.GetMouseButtonDown(0))
            {
                return;
            }

            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(mousePosition);

            if (hit == null)
            {
                return;
            }

            TowerSlot slot = hit.GetComponent<TowerSlot>();

            if (slot != null)
            {
                slot.OnClicked();
            }
        }
    }
}