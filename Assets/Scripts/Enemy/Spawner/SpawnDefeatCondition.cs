using UnityEngine;

namespace Enemy
{
    public class SpawnDefeatCondition : SpawnCondition
    {
        public override bool CanSpawn(float elapsedTime)
        {
            // 画面内に "Enemy" タグのついたオブジェクトが0個なら出現許可
            return Systems.GameManager.Instance.ActiveEnemyCount <= 0;
        }
    }
}