using KingdomLastStand.Gameplay.Enemies;
using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Buffs
{
    public class BuffController : MonoBehaviour
    {
        private readonly List<IBuff> activeBuffs = new();

        private void OnDisable()
        {
            ClearBuffs();
        }

        public void AddBuff(IBuff buff)
        {
            if (buff == null)
            {
                return;
            }

            for (int i = activeBuffs.Count - 1; i >= 0; i--)
            {
                if (activeBuffs[i].Type != buff.Type)
                {
                    continue;
                }

                activeBuffs[i].Remove();
                activeBuffs.RemoveAt(i);
            }

            buff.Apply();
            activeBuffs.Add(buff);
            RecalculateMovementSpeed();
        }

        private void Update()
        {
            for (int i = activeBuffs.Count - 1; i >= 0; i--)
            {
                IBuff buff = activeBuffs[i];

                if (buff == null)
                {
                    activeBuffs.RemoveAt(i);
                    continue;
                }

                buff.Tick(Time.deltaTime);

                if (!buff.IsFinished)
                {
                    continue;
                }

                buff.Remove();
                activeBuffs.RemoveAt(i);
            }

            RecalculateMovementSpeed();
        }

        public void ClearBuffs()
        {
            foreach (IBuff buff in activeBuffs)
            {
                buff?.Remove();
            }

            activeBuffs.Clear();

            EnemyMovement movement = GetComponent<EnemyMovement>();
            movement?.SetSpeedMultiplier(1f);
        }

        private void RecalculateMovementSpeed()
        {
            EnemyMovement movement = GetComponent<EnemyMovement>();

            if (movement == null)
            {
                return;
            }

            float speedMultiplier = 1f;

            foreach (IBuff buff in activeBuffs)
            {
                if (buff != null && buff.SpeedMultiplier < speedMultiplier)
                {
                    speedMultiplier = Mathf.Clamp01(buff.SpeedMultiplier);
                }
            }

            movement.SetSpeedMultiplier(speedMultiplier);
        }
    }
}