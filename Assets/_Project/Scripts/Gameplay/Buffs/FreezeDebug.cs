using KingdomLastStand.Gameplay.Buffs;
using KingdomLastStand.Gameplay.Enemies;
using UnityEngine;

public class FreezeDebug : MonoBehaviour
{
    [SerializeField]
    private Enemy enemy;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.F))
        {
            return;
        }

        enemy.BuffController.AddBuff(
            new FreezeBuff(
                enemy.Movement,
                3f,
                0.5f));
    }
}