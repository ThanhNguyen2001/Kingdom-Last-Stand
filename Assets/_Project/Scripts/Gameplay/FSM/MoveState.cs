using KingdomLastStand.Gameplay.Enemies;

namespace KingdomLastStand.Gameplay.FSM
{
    public class MoveState : IEnemyState
    {
        private readonly EnemyMovement movement;

        public MoveState(
            EnemyMovement movement)
        {
            this.movement = movement;
        }

        public void Enter()
        {
            movement.enabled = true;
        }

        public void Update()
        {
        }

        public void Exit()
        {
            movement.enabled = false;
        }
    }
}