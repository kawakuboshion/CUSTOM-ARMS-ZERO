using UnityEngine;

namespace Enemy
{
    [System.Serializable]
    public abstract class SpawnCondition
    {
        // 条件を満たしているかを毎フレームチェックする関数
        public abstract bool CanSpawn(float elapsedTime);
    }
}
