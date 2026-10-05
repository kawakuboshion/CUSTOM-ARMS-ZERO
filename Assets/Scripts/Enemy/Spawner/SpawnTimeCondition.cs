using UnityEngine;

namespace Enemy
{
    public class SpawnTimeCondition : SpawnCondition
    {
        [SerializeField] private float targetTime;

        public SpawnTimeCondition(float time) => targetTime = time;

        public override bool CanSpawn(float elapsedTime)
        {
            return elapsedTime >= targetTime;
        }
    }
}