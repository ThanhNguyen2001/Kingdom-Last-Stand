namespace KingdomLastStand.Enemies
{
    public interface IEnemyState
    {
        void Enter(EnemyFSM enemyFSM);
        void Update(EnemyFSM enemyFSM);
        void Exit(EnemyFSM enemyFSM);
    }
}
