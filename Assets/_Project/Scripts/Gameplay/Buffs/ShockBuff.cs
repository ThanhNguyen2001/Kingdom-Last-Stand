using KingdomLastStand.Gameplay.Enemies;

namespace KingdomLastStand.Gameplay.Buffs
{
    public class ShockBuff : BaseBuff
    {
        private readonly EnemyMovement movement;
        public override BuffType Type => BuffType.Shock;

        public override float SpeedMultiplier => 0f;

        public ShockBuff(EnemyMovement movement, float duration) : base(duration)
        {
            this.movement = movement;
        }

        public override void Apply()
        {
            movement.SetSpeedMultiplier(0f);
        }

        public override void Remove()
        {
            movement.SetSpeedMultiplier(1f);
        }
    }
}