using KingdomLastStand.Gameplay.Enemies;

namespace KingdomLastStand.Gameplay.Buffs
{
    public class FreezeBuff : BaseBuff
    {
        private readonly EnemyMovement movement;

        private readonly float slowMultiplier;

        public override BuffType Type =>
            BuffType.Freeze;

        public FreezeBuff(
            EnemyMovement movement,
            float duration,
            float slowMultiplier)
            : base(duration)
        {
            this.movement = movement;
            this.slowMultiplier =
                slowMultiplier;
        }

        public override void Apply()
        {
            movement.SetSpeedMultiplier(
                slowMultiplier);
        }

        public override void Remove()
        {
            movement.SetSpeedMultiplier(1f);
        }
    }
}