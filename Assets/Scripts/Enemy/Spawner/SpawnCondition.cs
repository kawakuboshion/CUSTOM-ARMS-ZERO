namespace Enemy
{
    [System.Serializable]
    public abstract class SpawnCondition
    {
        public abstract string ConditionText { get; protected set; }
        public abstract void UpdateConditon(); 
        // 条件を満たしているかを毎フレームチェックする関数
        public abstract bool CanSpawn(float elapsedTime);
    }
}
