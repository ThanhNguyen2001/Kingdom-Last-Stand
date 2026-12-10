using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Towers;

namespace KingdomLastStand.Towers.Strategies
{
    public class HighestHpTargetStrategy : ITargetStrategy
    {
        public Enemy SelectTarget(
            Enemy[] enemies,
            BaseTower tower)
        {
            Enemy result = null;

            float highestHp = 0f;

            foreach (Enemy enemy in enemies)
            {
                if (!tower.IsInRange(enemy))
                {
                    continue;
                }

                float hp =
                    enemy.Health.CurrentHealth;

                if (hp > highestHp)
                {
                    highestHp = hp;
                    result = enemy;
                }
            }

            return result;
        }
    }
}