namespace KingdomLastStand.Enemies
{
    public sealed class EnemyAttackState : IEnemyState
    {
        private bool executed;

        public void Enter(EnemyFSM enemyFSM)
        {
            if (executed)
            {
                return;
            }

            executed = true;
            EnemyBase enemy = enemyFSM.EnemyBase;
            if (enemy != null)
            {
                enemy.AttackCastle();
            }
        }

        public void Update(EnemyFSM enemyFSM)
        {
        }

        public void Exit(EnemyFSM enemyFSM)
        {
        }
    }
}
