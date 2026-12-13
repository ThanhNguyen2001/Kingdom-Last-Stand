using System;

namespace KingdomLastStand.Gameplay.FSM
{
    public class DieState : IEnemyState
    {
        private readonly Action onDie;

        public DieState(
            Action onDie)
        {
            this.onDie = onDie;
        }

        public void Enter()
        {
            onDie?.Invoke();
        }

        public void Update()
        {
        }

        public void Exit()
        {
        }
    }
}