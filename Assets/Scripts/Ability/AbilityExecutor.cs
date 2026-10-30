using System.Collections.Generic;
using UnityEngine;

namespace Ability
{
    public class AbilityExecutor : MonoBehaviour
    {
        [SerializeField] private List<AbilityData> equippedAbilities; // 装備中のスキルリスト
        private Dictionary<AbilityData, float> cooldownTimers = new Dictionary<AbilityData, float>();

        private void Update()
        {
            // 全スキルのクールタイムを減算処理
            var keys = new List<AbilityData>(cooldownTimers.Keys);
            foreach (var key in keys)
            {
                if (cooldownTimers[key] > 0)
                {
                    cooldownTimers[key] -= Time.deltaTime;
                }
            }
        }

        // スキル（または必殺技）を発動する命令
        public void TryExecuteAbility(int index)
        {
            if (index < 0 || index >= equippedAbilities.Count) return;

            AbilityData ability = equippedAbilities[index];

            // クールタイム中かチェック
            if (cooldownTimers.ContainsKey(ability) && cooldownTimers[ability] > 0)
            {
                Debug.Log($"{ability.abilityName} はクールタイム中です。残り: {cooldownTimers[ability]:F1}秒");
                return;
            }

            // スキル発動！
            ability.Execute(gameObject);

            // クールタイムの開始
            cooldownTimers[ability] = ability.cooldownTime;
        }

        public void SetAbility(List<AbilityData> equippedAbilities)
        {
            this.equippedAbilities = equippedAbilities;
        }
    }
}
