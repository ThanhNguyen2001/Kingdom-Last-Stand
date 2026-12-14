using KingdomLastStand.Gameplay.Enemies;

namespace KingdomLastStand.Gameplay.FSM
{
    public class StunnedState : IEnemyState
    {
        private readonly EnemyMovement movement;
        private readonly float duration;
        private float remainingTime;

        public StunnedState(EnemyMovement movement, float duration)
        {
            this.movement = movement;
            this.duration = duration;
            remainingTime = duration;
        }

        public void Enter()
        {
            remainingTime = duration;

            if (movement != null)
            {
                movement.SetSpeedMultiplier(0f);
            }
        }

        public void Update()
        {
            remainingTime -= UnityEngine.Time.deltaTime;

            if (remainingTime <= 0f)
            {
                if (movement != null)
                {
                    movement.SetSpeedMultiplier(1f);
                }
            }
        }

        public void Exit()
        {
            if (movement != null)
            {
                movement.SetSpeedMultiplier(1f);
            }
        }
    }
}
