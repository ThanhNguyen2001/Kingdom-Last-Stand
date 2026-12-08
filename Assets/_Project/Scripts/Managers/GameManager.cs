using KingdomLastStand.Core;

namespace KingdomLastStand.Managers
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
    }
}