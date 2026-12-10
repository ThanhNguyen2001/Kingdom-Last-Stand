using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Towers;

namespace KingdomLastStand.Towers.Strategies
{
    public class FirstTargetStrategy : ITargetStrategy
    {
        public Enemy SelectTarget(
            Enemy[] enemies,
            BaseTower tower)
        {
            Enemy result = null;

            int furthestWaypoint = -1;

            foreach (Enemy enemy in enemies)
            {
                if (!tower.IsInRange(enemy))
                {
                    continue;
                }

                if (enemy.CurrentWaypointIndex >
                    furthestWaypoint)
                {
                    furthestWaypoint =
                        enemy.CurrentWaypointIndex;

                    result = enemy;
                }
            }

            return result;
        }
    }
}