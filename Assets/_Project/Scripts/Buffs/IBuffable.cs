using KingdomLastStand.Data;

namespace KingdomLastStand.Buffs
{
    public interface IBuffable
    {
        float TakeDamageValue(float damage);
        float MoveSpeed { get; }
        float Armor { get; }
        float CurrentHP { get; }
        void ApplyBuff(BuffDataSO buffData);
        void RemoveBuff(BuffDataSO buffData);
    }
}
