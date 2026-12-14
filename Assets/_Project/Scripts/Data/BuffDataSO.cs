using UnityEngine;

namespace KingdomLastStand.Data
{
    [CreateAssetMenu(menuName = "KLS/Buff Data")]
    public class BuffDataSO : ScriptableObject
    {
        public enum BuffType
        {
            Burn,
            Freeze,
            Poison,
            Shock
        }

        public BuffType buffType;
        public float duration;
        public float value;
        public float tickInterval;
    }
}
