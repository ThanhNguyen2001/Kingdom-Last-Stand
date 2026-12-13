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
            for (int i = activeBuffs.Count - 1;
     i >= 0;
     i--)
            {
                if (activeBuffs[i].Type !=
                    buff.Type)
                {
                    continue;
                }

                activeBuffs[i].Remove();

                activeBuffs.RemoveAt(i);
            }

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

        public void ClearBuffs()
        {
            foreach (IBuff buff in activeBuffs)
            {
                buff.Remove();
            }

            activeBuffs.Clear();
        }

        public bool HasBuff(
    BuffType type)
        {
            foreach (IBuff buff in activeBuffs)
            {
                if (buff.Type == type)
                {
                    return true;
                }
            }

            return false;
        }
    }
}