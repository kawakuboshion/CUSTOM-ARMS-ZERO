using Bullet;
using Common;
using UnityEngine;

namespace Pattern
{
    [System.Serializable] 
    public abstract class BulletPatternBase : ScriptableObject,IUnlockableItem
    {
        public int patternId; // パターンのID
        public string patternName; // パターンの名前
        public float fireRate; // 連射速度

        [Header("アンロック条件")]
        [Tooltip("この装備が使えるようになるステージ番号（1 = 初期装備）")]
        [SerializeField] private int unlockStage = 1;
        public int UnlockStage => unlockStage;

        // 子クラス（NWayなど）で具体的なバラまき計算を実装する
        public abstract void Fire(BulletBase bullet, HitTarget hitTarget, Vector3 origin, Quaternion rotation);
    }
}
