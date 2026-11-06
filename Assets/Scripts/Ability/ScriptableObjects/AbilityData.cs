using UnityEngine;

namespace Ability
{
    public abstract class AbilityData : ScriptableObject
    {
        [Header("基本情報")]
        public string abilityName;        // スキル・必殺技名
        public string description;        // スキル説明文（UI用）
        public Sprite icon;               // スキルアイコン（UI用）
        public GameObject effectPrefab;      // スキル発動時のエフェクトPrefab

        [Header("コスト・制限")]
        public float cooldownTime = 5f;   // クールタイム（秒）
        public int epCost = 0;            // 必殺技ゲージやEPの消費量

        // 実際に発動した時の具体的な効果は、子クラスで書き分ける
        public abstract void Execute(GameObject user);
    }
}