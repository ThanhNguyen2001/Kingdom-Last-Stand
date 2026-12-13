using KingdomLastStand.Gameplay.Castles;

namespace KingdomLastStand.Gameplay.FSM
{
    public class AttackState : IEnemyState
    {
        private readonly Castle castle;

        private readonly float damage;

        private bool attacked;

        public AttackState(
            Castle castle,
            float damage)
        {
            this.castle = castle;
            this.damage = damage;
        }

        public void Enter()
        {
            if (attacked)
            {
                return;
            }

            castle.TakeDamage(damage);

            attacked = true;
        }

        public void Update()
        {
        }

        public void Exit()
        {
        }
    }
}