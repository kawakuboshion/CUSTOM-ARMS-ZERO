using Common;
using UnityEngine;

namespace Ability
{
    public abstract class AbilityData : ScriptableObject, IUnlockableItem
    {
        [Header("基本情報")]
        public string abilityName;        // スキル・必殺技名
        public string description;        // スキル説明文（UI用）
        public Sprite icon;               // スキルアイコン（UI用）

        [Header("コスト・制限")]
        public float cooldownTime = 5f;   // クールタイム（秒）

        [Header("アンロック条件")]
        [Tooltip("この装備が使えるようになるステージ番号（1 = 初期装備）")]
        [SerializeField] private int unlockStage = 1;
        public int UnlockStage => unlockStage;

        // 実際に発動した時の具体的な効果は、子クラスで書き分ける
        public abstract void Execute(GameObject user);
    }
}