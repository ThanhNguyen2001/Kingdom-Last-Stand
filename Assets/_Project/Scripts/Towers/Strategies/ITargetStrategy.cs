using KingdomLastStand.Enemies;

namespace KingdomLastStand.Towers.Strategies
{
    public interface ITargetStrategy
    {
        Enemy SelectTarget(
            Enemy[] enemies,
            BaseTower tower);
    }
}