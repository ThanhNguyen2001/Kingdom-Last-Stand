using KingdomLastStand.Core;

namespace KingdomLastStand.Gameplay.Buffs
{
    public class BurnBuff : BaseBuff
    {
        private readonly Health health;

        private readonly float damagePerSecond;

        public override BuffType Type =>
            BuffType.Burn;

        public BurnBuff(
            Health health,
            float duration,
            float damagePerSecond)
            : base(duration)
        {
            this.health = health;
            this.damagePerSecond =
                damagePerSecond;
        }

        public override void Tick(
            float deltaTime)
        {
            base.Tick(deltaTime);

            health.TakeDamage(
                damagePerSecond * deltaTime);
        }
    }
}