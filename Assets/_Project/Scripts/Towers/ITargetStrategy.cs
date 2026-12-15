using System.Collections.Generic;
using KingdomLastStand.Enemies;

namespace KingdomLastStand.Towers
{
    public interface ITargetStrategy
    {
        EnemyBase SelectTarget(IReadOnlyList<EnemyBase> targets, TowerController tower);
    }
}
