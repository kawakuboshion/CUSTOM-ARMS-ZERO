using Systems;
using UnityEngine;

namespace Enemy
{
    public class SpawnScoreCondition : SpawnCondition
    {
        [SerializeField] private int targetScore;
        public override string ConditionText { get; protected set; }

        public SpawnScoreCondition(int score) 
        {
            targetScore = score;
            ConditionText = "ACHIEVE THE DESIRED SCORE"; 
        }

        public override void UpdateConditon()
        {
            ConditionText = $"ACHIEVE THE DESIRED SCORE [{GameManager.Instance.CurrentScore} / {targetScore}]";
        }

        public override bool CanSpawn(float elapsedTime)
        {
            // スコアが目標値以上なら出現許可
            return Systems.GameManager.Instance.CurrentScore >= targetScore;
        }
    }
}
