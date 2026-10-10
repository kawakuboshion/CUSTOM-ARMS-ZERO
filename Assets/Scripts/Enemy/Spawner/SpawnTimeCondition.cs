using UnityEngine;

namespace Enemy
{
    public class SpawnTimeCondition : SpawnCondition
    {
        [SerializeField] private float targetTime;
        private float currentTime;

        public override string ConditionText { get; protected set; }

        public SpawnTimeCondition(float time) 
        {
            targetTime = time;
            currentTime = 0;
            ConditionText = "HOLD THE LINE"; 
        }

        public override void UpdateConditon()
        {
            currentTime += Time.deltaTime;
            ConditionText = $"HOLD THE LINE [{currentTime:F0} / {targetTime}]";
        }

        public override bool CanSpawn(float elapsedTime)
        {
            return elapsedTime >= targetTime;
        }
    }
}