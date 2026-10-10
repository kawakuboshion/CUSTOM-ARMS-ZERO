using Systems;
using UnityEngine;

namespace Enemy
{
    public class SpawnDefeatCondition : SpawnCondition
    {
        public override string ConditionText { get; protected set; }

        public SpawnDefeatCondition() { ConditionText = "DEFEAT ALL ENEMIES"; }
        public override bool CanSpawn(float elapsedTime)
        {
            // 画面内に "Enemy" タグのついたオブジェクトが0個なら出現許可
            return Systems.GameManager.Instance.ActiveEnemyCount <= 0;
        }

        public override void UpdateConditon()
        {
            int count = GameManager.Instance != null ? GameManager.Instance.ActiveEnemyCount : 0;
            ConditionText = $"DEFEAT ALL ENEMIES [{count} / 0]";
        }
    }
}