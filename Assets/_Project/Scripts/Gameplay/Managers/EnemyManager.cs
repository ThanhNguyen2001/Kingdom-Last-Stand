using System.Collections.Generic;
using UnityEngine;
using KingdomLastStand.Gameplay.Enemies;

namespace KingdomLastStand.Gameplay.Managers
{
    public class EnemyManager : MonoBehaviour
    {
        private readonly List<Enemy> enemies = new();

        public IReadOnlyList<Enemy> Enemies => enemies;

        public void Register(Enemy enemy)
        {
            if (!enemies.Contains(enemy))
            {
                enemies.Add(enemy);
            }
        }

        public void Unregister(Enemy enemy)
        {
            enemies.Remove(enemy);
        }
    }
}