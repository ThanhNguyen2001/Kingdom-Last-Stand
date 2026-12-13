using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Buffs
{
    public class BuffController : MonoBehaviour
    {
        private readonly List<IBuff> activeBuffs = new();

        public void AddBuff(IBuff buff)
        {
            buff.Apply();

            activeBuffs.Add(buff);
        }

        private void Update()
        {
            for (int i = activeBuffs.Count - 1;
                 i >= 0;
                 i--)
            {
                IBuff buff = activeBuffs[i];

                buff.Tick(Time.deltaTime);

                if (!buff.IsFinished)
                {
                    continue;
                }

                buff.Remove();

                activeBuffs.RemoveAt(i);
            }
        }
    }
}