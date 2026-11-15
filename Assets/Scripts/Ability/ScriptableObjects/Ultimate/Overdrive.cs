using Buff;
using Common;
using System.Collections.Generic;
using UnityEngine;

namespace Ability
{
    [CreateAssetMenu(fileName = "Overdrive", menuName = "ScriptableObject/Ability/Ultimate/Overdrive")]
    public class OverdriveUltData : AbilityData
    {
        [Header("強化バフ設定")]
        [SerializeField] private List<BuffDefinition> buffs = new List<BuffDefinition>();
        [SerializeField] private float buffMultiplier = 2.0f;
        [SerializeField] private float duration = 6.0f;

        public override void Execute(GameObject user)
        {
            if (user.TryGetComponent<BuffHandler>(out var buffHandler))
            {
                foreach (var buff in buffs)
                {
                    buffHandler.AddBuff(buff, buffMultiplier, duration);
                }
            }
        }
    }
}
