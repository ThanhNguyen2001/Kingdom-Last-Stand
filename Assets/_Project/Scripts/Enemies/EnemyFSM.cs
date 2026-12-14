using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Enemies
{
    public class EnemyFSM : MonoBehaviour
    {
        [SerializeField] private List<Transform> waypoints = new List<Transform>();
        [SerializeField] private Transform castlePoint;

        private EnemyBase enemyBase;
        private IEnemyState currentState;

        public EnemyBase EnemyBase { get { return enemyBase; } }
        public IReadOnlyList<Transform> Waypoints { get { return waypoints; } }
        public Transform CastlePoint { get { return castlePoint; } }

        private void Awake()
        {
            enemyBase = GetComponent<EnemyBase>();
        }

        private void OnEnable()
        {
            if (enemyBase == null)
            {
                enemyBase = GetComponent<EnemyBase>();
            }

            ChangeState(new EnemyMoveState());
        }

        private void Update()
        {
            if (currentState == null)
            {
                return;
            }

            currentState.Update(this);
        }

        public void Initialize(List<Transform> route, Transform castle)
        {
            waypoints = route != null ? new List<Transform>(route) : new List<Transform>();
            castlePoint = castle;
            ChangeState(new EnemyMoveState());
        }

        public void SetRoute(List<Transform> route, Transform castle)
        {
            Initialize(route, castle);
        }

        public void ChangeState(IEnemyState newState)
        {
            if (newState == null)
            {
                return;
            }

            if (currentState != null)
            {
                currentState.Exit(this);
            }

            currentState = newState;
            currentState.Enter(this);
        }

        public void Die()
        {
            ChangeState(new EnemyDieState());
        }
    }
}
