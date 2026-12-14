using UnityEngine;

namespace KingdomLastStand.Data
{
    [CreateAssetMenu(menuName = "KLS/Tower Data")]
    public class TowerDataSO : ScriptableObject
    {
        public string towerID;
        public string towerName;
        public Sprite icon;
        public int buildCost;
        public float baseDamage;
        public float baseFireRate;
        public float baseRange;
        public LayerMask targetLayer;
        public string projectilePoolTag;
        public BuffDataSO applyBuff;
    }
}
