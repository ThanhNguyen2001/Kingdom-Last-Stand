using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Towers;

namespace KingdomLastStand.Towers.Strategies
{
    public interface ITargetStrategy
    {
        Enemy SelectTarget(
            Enemy[] enemies,
            BaseTower tower);
    }
}