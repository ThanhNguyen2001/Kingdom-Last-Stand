namespace KingdomLastStand.Enemies
{
    public sealed class EnemyDieState : IEnemyState
    {
        public void Enter(EnemyFSM enemyFSM)
        {
            EnemyBase enemy = enemyFSM.EnemyBase;
            if (enemy != null)
            {
                enemy.Die();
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
