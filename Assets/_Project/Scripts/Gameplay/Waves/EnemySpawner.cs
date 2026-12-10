using UnityEngine;
using KingdomLastStand.Enemies;

namespace KingdomLastStand.Waves
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private PathManager pathManager;

        private void Start()
        {
            SpawnEnemy();
        }

        private void SpawnEnemy()
        {
            Enemy enemy = Instantiate(
                enemyPrefab,
                transform.position,
                Quaternion.identity);

            EnemyMovement movement =
                enemy.GetComponent<EnemyMovement>();

            movement.Initialize(pathManager);
        }
    }
}