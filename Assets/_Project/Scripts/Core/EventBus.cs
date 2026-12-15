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
        public static Action<int> OnCastleHpChanged;
        public static Action<int> OnWaveChanged;
        public static Action<EnemyBase> OnEnemyReachedCastle;

        public static void ClearAll()
        {
            OnEnemyDead = null;
            OnWaveComplete = null;
            OnGameOver = null;
            OnLevelWin = null;
            OnGoldChanged = null;
            OnLivesChanged = null;
            OnCastleHpChanged = null;
            OnWaveChanged = null;
            OnEnemyReachedCastle = null;
        }
    }
}


