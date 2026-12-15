using UnityEngine;

namespace KingdomLastStand.Towers
{
    public class TowerSpot : MonoBehaviour
    {
        [SerializeField] private TowerController tower;

        public bool IsOccupied { get { return tower != null; } }
        public TowerController Tower { get { return tower; } }

        public bool TryBuild(GameObject towerPrefab)
        {
            if (towerPrefab == null || IsOccupied)
            {
                return false;
            }

            GameObject towerObject = Instantiate(towerPrefab, transform.position, transform.rotation);
            tower = towerObject.GetComponent<TowerController>();
            return tower != null;
        }

        public bool Sell()
        {
            if (tower == null)
            {
                return false;
            }

            Destroy(tower.gameObject);
            tower = null;
            return true;
        }
    }
}
