using System;
using KingdomLastStand.Enemies;

namespace KingdomLastStand.Core
{
    public static class EventBus
    {
        public static Action<EnemyBase> OnEnemyDead;
        public static Action<int> OnWaveComplete;
        public static Action OnGameOver;
        public static Action OnLevelWin;
        public static Action<int> OnGoldChanged;
        public static Action<int> OnLivesChanged;

        public static void ClearAll()
        {
            OnEnemyDead = null;
            OnWaveComplete = null;
            OnGameOver = null;
            OnLevelWin = null;
            OnGoldChanged = null;
            OnLivesChanged = null;
        }
    }
}
