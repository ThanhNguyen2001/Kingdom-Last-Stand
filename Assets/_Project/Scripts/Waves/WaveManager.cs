using System.Collections;
using UnityEngine;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;

namespace KingdomLastStand.Waves
{
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private WaveData[] waves;

        [SerializeField] private PathManager pathManager;

        [SerializeField] private Transform spawnPoint;

        private void Start()
        {
            StartCoroutine(RunWave(waves[0]));
        }

        private IEnumerator RunWave(WaveData wave)
        {
            for (int i = 0; i < wave.enemyCount; i++)
            {
                SpawnEnemy(wave.enemyData);

                yield return new WaitForSeconds(
                    wave.spawnInterval);
            }
        }

        private void SpawnEnemy(EnemyData data)
        {
            Enemy enemy = Instantiate(
                data.Prefab,
                spawnPoint.position,
                Quaternion.identity);

            EnemyMovement movement =
                enemy.GetComponent<EnemyMovement>();

            movement.Initialize(pathManager);
        }
    }
}