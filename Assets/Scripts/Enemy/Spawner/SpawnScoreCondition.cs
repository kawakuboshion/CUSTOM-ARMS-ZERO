using UnityEngine;

namespace Enemy
{
    public class SpawnScoreCondition : SpawnCondition
    {
        [SerializeField] private int targetScore;
        public SpawnScoreCondition(int score) => targetScore = score;
        public override bool CanSpawn(float elapsedTime)
        {
            // スコアが目標値以上なら出現許可
            return Systems.GameManager.Instance.CurrentScore >= targetScore;
        }
    }
}
