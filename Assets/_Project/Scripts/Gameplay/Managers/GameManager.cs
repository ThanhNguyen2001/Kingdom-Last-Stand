using KingdomLastStand.Core;
using KingdomLastStand.Core.Events;
using KingdomLastStand.Core.SaveSystem;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Managers
{
    public class GameManager : Singleton<GameManager>
    {
        [SerializeField]
        private int levelIndex;

        [SerializeField]
        private bool unlockNextLevelOnVictory = true;

        [SerializeField]
        private string[] unlockedTowerIdsOnVictory;

        public GameState CurrentState { get; private set; }

        private void Start()
        {
            ChangeState(GameState.Menu);
        }

        public void ChangeState(GameState state)
        {
            CurrentState = state;
        }

        private void OnEnable()
        {
            GameEvents.OnLevelWin += HandleLevelWin;
            GameEvents.OnGameOver += HandleGameOver;
            GameEvents.OnWaveStart += HandleWaveStart;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelWin -= HandleLevelWin;
            GameEvents.OnGameOver -= HandleGameOver;
            GameEvents.OnWaveStart -= HandleWaveStart;
        }

        private void HandleLevelWin()
        {
            ChangeState(GameState.Victory);

            if (unlockNextLevelOnVictory)
            {
                SaveManager save = SaveManager.GetOrCreate();

                if (save != null)
                {
                    save.UnlockNextLevel(levelIndex);

                    if (unlockedTowerIdsOnVictory != null)
                    {
                        foreach (string towerId in unlockedTowerIdsOnVictory)
                        {
                            save.UnlockTower(towerId);
                        }
                    }
                }
            }

            Debug.Log("VICTORY");
        }

        private void HandleGameOver()
        {
            ChangeState(GameState.Defeat);
            Debug.Log("GAME OVER");
        }

        private void HandleWaveStart()
        {
            ChangeState(GameState.Playing);
        }
    }
}