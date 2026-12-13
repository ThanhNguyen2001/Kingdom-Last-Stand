using KingdomLastStand.Gameplay.Buffs;
using KingdomLastStand.Gameplay.Enemies;
using UnityEngine;

public class BurnDebug : MonoBehaviour
{
    [SerializeField]
    private Enemy enemy;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            enemy.BuffController.AddBuff(
                new BurnBuff(
                    enemy.Health,
                    3f,
                    3f));
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            enemy.BuffController.AddBuff(
                new PoisonBuff(
                    enemy.Health,
                    5f,
                    5f));
        }
    }
}