using System;

namespace KingdomLastStand.Core.Events
{
    public static class GameEvents
    {
        public static Action OnLevelWin;
        public static Action OnGameOver;
        public static Action OnWaveComplete;
        public static Action OnWaveStart;
        public static Action<int> OnEnemyDead;
        public static Action<int> OnGoldChanged;
        public static Action OnEnemyRemoved;

        public static Action<int> OnLevelUnlocked;
        public static Action<string> OnTowerUnlocked;
        public static Action OnProgressionChanged;
    }
}