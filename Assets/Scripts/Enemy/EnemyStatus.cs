using Bullet;
using Common;
using Pattern;
using System;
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
        public void ApplyDamage(float damage) 
        {
            CurrentHp = Mathf.Max(0, CurrentHp - damage);

            // ボスであればHPバーの更新イベントを発火
            if (IsBoss)
            {
                OnBossHpChanged?.Invoke(this);
            }

            if (CurrentHp <= 0)
            {
                Die();
            }
        }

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
        public List<Ability.AbilityData> EquippedAbilities { get; set; } = new List<Ability.AbilityData>();
        private int currentBulletIndex = 0;
        private int currentPatternIndex = 0;

        [Header("撃破時の演出設定")]
        [SerializeField] private string explosionSeKey = "Explosion"; // SoundManagerに登録したSE名
        [SerializeField] private int scoreValue = 100; // 撃破時の獲得スコア

        // ボスかどうかをIDの先頭文字（"B001"など）で自動判定
        public bool IsBoss => !string.IsNullOrEmpty(EnemyId) && EnemyId.StartsWith("B");

        // UI（BossHudPresenter）へ送る静的イベント
        public static event Action<EnemyStatus> OnBossSpawned;
        public static event Action<EnemyStatus> OnBossHpChanged;
        public static event Action<EnemyStatus> OnBossDefeated;
        private bool isDead = false; // 二重死亡防止フラグ

        private void Start()
        {
            CurrentHp = MaxHp;
            GameManager.Instance.RegisterEnemy();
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
            if (isDead) return; // すでに死亡処理に入っていたら無視
            isDead = true;

            if (TryGetComponent<SpriteRenderer>(out var sr)) sr.enabled = false;

            try
            {
                // ボスであればHPバー非表示イベントを発火
                if (IsBoss)
                {
                    OnBossDefeated?.Invoke(this);
                }

                // 爆発エフェクトの生成
                ObjectPool.Instance.Spawn(PoolObjectType.SmallExplosion, transform.position, Quaternion.identity);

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

                if (GameManager.Instance != null)
                {
                    // スコアの加算
                    GameManager.Instance.AddScore(scoreValue);
                    // 敵の数を減らす
                    GameManager.Instance.UnregisterEnemy();
                }

                // プールに戻る、または破棄
                Destroy(gameObject);
            }
            catch (System.Exception e)
            {
                // 万が一ドロップ処理等でエラーが出てもログに残し、下のDestroyは必ず実行させる
                Debug.LogError($"[{EnemyName}] 死亡時処理でエラーが発生しました: {e.Message}");
            }
        }


        // マスターデータのセットアップ完了時（EnemyController.SetupFromMasterの最後）に呼ぶ初期化
        public void InitializeBossEventIfNeeded()
        {
            CurrentHp = MaxHp;
            if (IsBoss)
            {
                OnBossSpawned?.Invoke(this);
            }
        }
    }
}
