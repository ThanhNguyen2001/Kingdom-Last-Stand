using KingdomLastStand.Core;
using KingdomLastStand.Core.Events;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Managers
{
    public class GameManager : Singleton<GameManager>
    {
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
        }

        private void OnDisable()
        {
            GameEvents.OnLevelWin -= HandleLevelWin;
            GameEvents.OnGameOver -= HandleGameOver;
        }

        private void HandleLevelWin()
        {
            ChangeState(GameState.Victory);
            Debug.Log("VICTORY");
        }

        private void HandleGameOver()
        {
            ChangeState(GameState.Defeat);
            Debug.Log("GAME OVER");
        }
    }
}