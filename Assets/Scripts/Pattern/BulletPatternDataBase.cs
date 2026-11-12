using Bullet;
using Common;
using UnityEngine;

namespace Pattern
{
    [System.Serializable] 
    public abstract class BulletPatternBase : ScriptableObject
    {
        public int patternId; // パターンのID
        public string patternName; // パターンの名前
        public float fireRate; // 連射速度

        // 子クラス（NWayなど）で具体的なバラまき計算を実装する
        public abstract void Fire(BulletBase bullet, HitTarget hitTarget, Vector3 origin, Quaternion rotation);
    }
}
