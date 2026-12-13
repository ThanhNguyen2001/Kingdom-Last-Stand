using KingdomLastStand.Core;

namespace KingdomLastStand.Gameplay.Buffs
{
    public class PoisonBuff : BaseBuff
    {
        private readonly Health health;

        private readonly float damagePerSecond;

        public override BuffType Type =>
            BuffType.Poison;

        public PoisonBuff(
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