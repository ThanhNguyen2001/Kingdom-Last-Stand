using UnityEngine;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Towers;

namespace KingdomLastStand.Towers.Strategies
{
    public class NearestTargetStrategy : ITargetStrategy
    {
        public Enemy SelectTarget(Enemy[] enemies, BaseTower tower)
        {
            Enemy result = null;
            float closestDistance = Mathf.Infinity;

            foreach (Enemy enemy in enemies)
            {
                if (enemy == null || enemy.Health == null || !enemy.gameObject.activeInHierarchy)
                {
                    continue;
                }

                float distance = Vector2.Distance(tower.transform.position, enemy.transform.position);

                if (distance > tower.Range)
                {
                    continue;
                }

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    result = enemy;
                }
            }

            return result;
        }
    }
}