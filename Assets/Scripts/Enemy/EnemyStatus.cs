using Common;
using Bullet;
using Pattern;
using System.Collections.Generic;
using Systems;
using UnityEngine;

namespace Enemy
{
    public class EnemyStatus : MonoBehaviour, IStatus
    {
        public ActorType ActorType { get; set; } = ActorType.Enemy;
        public float MaxHp { get { return maxHp; } set { maxHp = value; } }
        public float CurrentHp { get; set; }
        public float MaxEp { get { return maxEp; } set { maxEp = value; } }
        public float CurrentEp { get; set; }
        public float AttackPower { get { return attackPower; } set { attackPower = value; } }
        public float MoveSpeed { get { return moveSpeed; } set { moveSpeed = value; } }
        public float RotateSpeed { get { return rotateSpeed; } set { rotateSpeed = value; } }
        public float FireRate { get; set; } // 連射速度
        public bool GetIsDied() { return CurrentHp <= 0; }
        public void ApplyDamage(float damage) { CurrentHp -= damage; }
        public List<BulletBase> EquippedBullets { get => equippedBullets; set => equippedBullets = value; }
        public List<BulletPatternBase> CurrentPattern { get => currentPattern; set => currentPattern = value; }

        public string EnemyId; // 敵の識別ID（マスターデータから取得）
        public string EnemyName; // 敵の名前（マスターデータから取得）
        [SerializeField] private float maxHp = 100;
        [SerializeField] private float maxEp = 100;
        [SerializeField] private float attackPower = 100;
        [SerializeField] private float moveSpeed = 100;
        [SerializeField] private float rotateSpeed = 100;
        [SerializeField] private List<BulletBase> equippedBullets;
        [SerializeField] private List<BulletPatternBase> currentPattern;
        private int currentBulletIndex = 0;
        private int currentPatternIndex = 0;

        [Header("撃破時の演出設定")]
        [SerializeField] private GameObject explosionPrefab; // 爆発エフェクトのプレハブ
        [SerializeField] private string explosionSeKey = "Explosion"; // SoundManagerに登録したSE名
        [SerializeField] private int scoreValue = 100; // 撃破時の獲得スコア

        private void Start()
        {
            CurrentHp = MaxHp;
            GameManager.Instance.RegisterEnemy();
        }

        private void Update()
        {
            if (CurrentHp <= 0)
            {
                Die();
            }
        }

        public (BulletBase, BulletPatternBase) GetCurrentBulletAndPattern()
        {
            if (EquippedBullets.Count == 0 || CurrentPattern.Count == 0)
            {
                Debug.LogWarning("装備されている弾またはパターンがありません。");
                return (default, default);
            }
            BulletBase currentBullet = EquippedBullets[currentBulletIndex];
            BulletPatternBase currentPattern = CurrentPattern[currentPatternIndex];
            return (currentBullet, currentPattern);
        }

        public void SetBulletIndex(int index)
        {
            if (index >= 0 && index < EquippedBullets.Count)
            {
                currentBulletIndex = index;
            }
            else
            {
                Debug.LogWarning("弾のインデックスが範囲外です。");
            }
        }

        public void SetPatternIndex(int index)
        {
            if (index >= 0 && index < CurrentPattern.Count)
            {
                currentPatternIndex = index;
            }
            else
            {
                Debug.LogWarning("パターンのインデックスが範囲外です。");
            }
        }

        // 敵のHPが0になって消滅する関数内
        public void Die()
        {
            // 爆発エフェクトの生成
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            // 効果音（SE）の再生
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySE(explosionSeKey);
            }


            if (Item.ItemDropManager.Instance != null)
            {
                // 敵の現在位置にアイテムをドロップ（例：ボスなら確率100%(=1.0f)にするなどの個別設定も可能）
                Item.ItemDropManager.Instance.TryDropItem(transform.position);
            }

            if(GameManager.Instance != null)
            {
                // スコアの加算
                GameManager.Instance.AddScore(scoreValue);
                // 敵の数を減らす
                GameManager.Instance.UnregisterEnemy();
            }

            // プールに戻る、または破棄
            Destroy(gameObject);
        }
    }
}
